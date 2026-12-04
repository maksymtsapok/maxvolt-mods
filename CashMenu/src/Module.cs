using System;
using System.Collections.Generic;
using System.Globalization;
using BepInEx.Configuration;
using HarmonyLib;
using MaxVolt;
using UnityEngine;

namespace CashMenu
{
    // Cash Menu by MaxVolt — a cheat menu for the money of the player's team and academy. A module of the MaxVolt Mods hub.
    // Money is changed in the running game (DataFinances.Club / .Academy); the game writes it to the save on its own.
    public sealed class CashMenuModule : IModule
    {
        public void Load(ModuleContext ctx)
        {
            Module.Ctx = ctx;

            // A cheat must never switch itself on: the hub turns every new module on, so on the very first run we turn it off.
            var firstRun = ctx.Config.Bind("Internal", "FirstRunDone", false, "Set after the first start; the mod starts switched off once.");
            if (!firstRun.Value)
            {
                ctx.Enabled.Value = false;
                firstRun.Value = true;
                ctx.Log.LogInfo("first run: switched off until the player turns it on");
            }

            Module.AllowAchievements = ctx.Toggle("AllowSteamAchievements", false, Loc.SetAch, Loc.SetAchHint);
            ctx.Hotkey("Window", KeyCode.F2, "Open or close the Cash Menu window.", Window.Toggle);

            ctx.Harmony.PatchAll(typeof(CashMenuModule).Assembly);
            Il2CppInterop.Runtime.Injection.ClassInjector.RegisterTypeInIl2Cpp<CashMenuRunner>();
            var go = new GameObject("MaxVoltCashMenu");
            UnityEngine.Object.DontDestroyOnLoad(go);
            go.hideFlags = HideFlags.HideAndDontSave;
            go.AddComponent<CashMenuRunner>();
            ctx.Log.LogInfo($"Cash Menu ready (enabled {ctx.Enabled.Value}, achievements allowed {Module.AllowAchievements.Value})");
        }
    }

    internal static class Module
    {
        internal static ModuleContext Ctx;
        internal static ConfigEntry<bool> AllowAchievements;

        internal static bool On => Ctx != null && Ctx.Enabled.Value;
        internal static void Toast(string text) => Ctx.Toast(text);

        /// <summary>Null when the money can be changed now, otherwise the reason for the player.</summary>
        internal static string CannotEdit()
        {
            var sc = SceneController.Instance;
            if (sc == null || sc.CurrentState != GameState.Managing || GlobalValues.DataTeam == null) return Loc.Get(Loc.NoCareer);
            if (CalendarController.IsDayBeingComputed) return Loc.Get(Loc.DayRunning);
            if (DataFinances.Club == null) return Loc.Get(Loc.NoCareer);
            return null;
        }
    }

    // Purses, budgets, the limit and the journal of changes.
    internal static class Money
    {
        // The game keeps money in int and adds the budgets up into an int total (BudgetLedger.TotalBudget):
        // one purse must stay below int.MaxValue in total, with room left for income.
        internal const long Cap = 2_000_000_000;

        internal static readonly BudgetType[] Order =
            { BudgetType.UNALLOCATED, BudgetType.TRANSFER, BudgetType.WAGE, BudgetType.OPERATIONAL, BudgetType.MARKETING };

        internal sealed class Change
        {
            public bool Academy;
            public BudgetType Type;
            public long From, To;
            public string Time;
            public bool Undone;
        }

        /// <summary>Changes made since the game started (not saved anywhere).</summary>
        internal static readonly List<Change> Journal = new();

        internal static bool HasAcademy()
        {
            try { return DataFinances.Academy != null && GlobalValues.DataTeam?.GetAcademyTeam() != null; }
            catch { return false; }
        }

        internal static BudgetLedger Ledger(bool academy) => academy ? DataFinances.Academy : DataFinances.Club;

        internal static long Get(bool academy, BudgetType t)
        {
            var l = Ledger(academy);
            if (l == null) return 0;
            return t switch
            {
                BudgetType.UNALLOCATED => l.UnlocatedBudget,
                BudgetType.TRANSFER => l.TransferBudget,
                BudgetType.WAGE => l.WageBudget,
                BudgetType.OPERATIONAL => l.OperationalBudget,
                BudgetType.MARKETING => l.MarketingBudget,
                _ => 0,
            };
        }

        static void Set(BudgetLedger l, BudgetType t, int v)
        {
            switch (t)
            {
                case BudgetType.UNALLOCATED: l.UnlocatedBudget = v; break;
                case BudgetType.TRANSFER: l.TransferBudget = v; break;
                case BudgetType.WAGE: l.WageBudget = v; break;
                case BudgetType.OPERATIONAL: l.OperationalBudget = v; break;
                case BudgetType.MARKETING: l.MarketingBudget = v; break;
            }
        }

        /// <summary>Sum of the five budgets, counted in long (the game's own int total can overflow).</summary>
        internal static long Total(bool academy)
        {
            long s = 0;
            foreach (var t in Order) s += Get(academy, t);
            return s;
        }

        /// <summary>What a budget becomes: add or set, kept within the purse limit. capped = the amount was cut.</summary>
        internal static long Result(bool academy, BudgetType t, bool add, long amount, out bool capped)
        {
            long cur = Get(academy, t);
            long others = Total(academy) - cur;
            long max = Math.Max(0, Cap - others);
            long want = add ? cur + Math.Max(0, amount) : Math.Max(0, amount);
            long next = Math.Min(want, add ? Math.Max(cur, max) : max);
            capped = next < want;
            return next;
        }

        /// <summary>The largest value this budget can have (for the "Maximum" chip).</summary>
        internal static long Max(bool academy, BudgetType t)
        {
            long cur = Get(academy, t);
            return Math.Max(cur, Cap - (Total(academy) - cur));
        }

        internal static bool Apply(bool academy, BudgetType t, long next)
        {
            var l = Ledger(academy);
            if (l == null) return false;
            long cur = Get(academy, t);
            if (next == cur) return false;
            Set(l, t, (int)Math.Clamp(next, 0, int.MaxValue));
            Journal.Add(new Change { Academy = academy, Type = t, From = cur, To = next, Time = DateTime.Now.ToString("HH:mm:ss") });
            Module.Ctx.Log.LogInfo($"[cash] {(academy ? "academy" : "club")} {t}: {cur} -> {next} (purse total now {Total(academy)})");
            Changed();
            return true;
        }

        /// <summary>Takes back the last change. The difference is undone, so money the game moved since then stays.</summary>
        internal static Change Undo()
        {
            for (int i = Journal.Count - 1; i >= 0; i--)
            {
                var c = Journal[i];
                if (c.Undone) continue;
                var l = Ledger(c.Academy);
                if (l == null) return null;
                long cur = Get(c.Academy, c.Type);
                long next = Math.Clamp(cur - (c.To - c.From), 0, int.MaxValue);
                Set(l, c.Type, (int)next);
                c.Undone = true;
                Module.Ctx.Log.LogInfo($"[cash] undo {(c.Academy ? "academy" : "club")} {c.Type}: {cur} -> {next}");
                Changed();
                return c;
            }
            return null;
        }

        internal static bool CanUndo => Journal.Exists(c => !c.Undone);

        static void Changed()
        {
            try { DataFinances.OnChangeBudget?.Invoke(); } catch (Exception e) { Module.Ctx.Log.LogWarning("OnChangeBudget: " + e.Message); }
        }

        internal static string Fmt(long v) => (v < 0 ? "−$" : "$") + Math.Abs(v).ToString("N0", CultureInfo.InvariantCulture);
    }

    public class CashMenuRunner : MonoBehaviour
    {
        public CashMenuRunner(IntPtr p) : base(p) { }

        void Update()
        {
            try
            {
                if (Window.Open && (!Module.On || Module.CannotEdit() != null)) Window.Close();
            }
            catch (Exception e) { Module.Ctx.Log.LogError(e); }
        }
    }

    // Steam achievements: while Cash Menu is on, the game does not hand them out unless the player allowed it.
    [HarmonyPatch(typeof(SteamPlatform), nameof(SteamPlatform.UnlockAchievement))]
    static class BlockAchievements
    {
        static bool Prefix(string id)
        {
            try
            {
                if (!Module.On || Module.AllowAchievements.Value) return true;
                Module.Ctx.Log.LogInfo($"[achievements] '{id}' not unlocked: Cash Menu is on and achievements are not allowed");
                return false;
            }
            catch (Exception e) { Module.Ctx.Log.LogError(e); return true; }
        }
    }
}
