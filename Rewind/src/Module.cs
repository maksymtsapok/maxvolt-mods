using System;
using BepInEx.Configuration;
using HarmonyLib;
using MaxVolt;
using UnityEngine;

namespace Rewind
{
    // Rewind by MaxVolt — save and load a career at any moment. A module of the MaxVolt Mods hub (1.1.0+).
    public sealed class RewindModule : IModule
    {
        public void Load(ModuleContext ctx)
        {
            Module.Ctx = ctx;
            Saves.L = ctx.Log;
            Module.Keep = ctx.Choice("ManualSavesToKeep", 5, new[] { 3, 5, 10, 20 }, Loc.SetKeep, Loc.SetKeepHint);
            Module.BeforeMatch = ctx.Toggle("SaveBeforeLiveMatch", true, Loc.SetMatch, Loc.SetMatchHint);
            Module.UndoCopy = ctx.Toggle("CopyBeforeLoad", true, Loc.SetUndo, Loc.SetUndoHint);
            Module.ShowButton = ctx.Toggle("TopBarButton", true, Loc.SetButton);
            ctx.Hotkey("QuickSave", KeyCode.F5, "Save the career now.", () => Module.SaveNow(""));
            ctx.Hotkey("Window", KeyCode.F9, "Open or close the Rewind window.", Window.Toggle);

            ctx.Harmony.PatchAll(typeof(RewindModule).Assembly);
            Il2CppInterop.Runtime.Injection.ClassInjector.RegisterTypeInIl2Cpp<RewindRunner>();
            var go = new GameObject("MaxVoltRewind");
            UnityEngine.Object.DontDestroyOnLoad(go);
            go.hideFlags = HideFlags.HideAndDontSave;
            go.AddComponent<RewindRunner>();
            ctx.Log.LogInfo("Rewind ready");
        }
    }

    internal static class Module
    {
        internal static ModuleContext Ctx;
        internal static ConfigEntry<int> Keep;
        internal static ConfigEntry<bool> BeforeMatch, UndoCopy, ShowButton;
        internal static bool Busy;

        internal static void Toast(string text) => Ctx.Toast(text);

        static string _lastCopiedMatch;
        static float _lastCopiedAt;

        /// <summary>A "Before match" copy for the player's own match (live or quick result). Returns its id, or null when skipped.</summary>
        internal static string CopyBeforeMatch(DataMatch m, string how)
        {
            if (Busy || !Ctx.Enabled.Value || !BeforeMatch.Value) return null;
            var slot = Saves.Slot;
            if (string.IsNullOrEmpty(slot)) return null;
            if (!IsOurMatch(m, out var opponent)) return null;
            // the game may pass the same match through two hooks in a row: one copy is enough
            var key = slot + "|" + (m == null ? "?" : m.Pointer.ToString());
            if (key == _lastCopiedMatch && UnityEngine.Time.realtimeSinceStartup - _lastCopiedAt < 30f) return null;
            _lastCopiedMatch = key; _lastCopiedAt = UnityEngine.Time.realtimeSinceStartup;
            var name = Saves.AutoName(Kind.Match) + (string.IsNullOrEmpty(opponent) ? "" : " · vs " + opponent);
            var id = Saves.Save(Kind.Match, name, false);
            Saves.L.LogInfo($"pre-match copy ({how}) {id}");
            return id;
        }

        /// <summary>Is this match played by the player's team (or its academy)? Unknown match = treat as ours.</summary>
        internal static bool IsOurMatch(DataMatch m, out string opponent)
        {
            opponent = null;
            try
            {
                if (m == null) return true;
                var me = GlobalValues.DataTeam;
                if (me == null) return true;
                DataTeam t1 = m.Team1, t2 = m.Team2;
                bool Is(DataTeam t) => t != null && (t.Pointer == me.Pointer || t.Name == me.Name ||
                                                     (!string.IsNullOrEmpty(me.AcademyTeamName) && t.Name == me.AcademyTeamName));
                if (Is(t1)) { opponent = t2?.Name; return true; }
                if (Is(t2)) { opponent = t1?.Name; return true; }
                return false;
            }
            catch (Exception e) { Saves.L.LogWarning("match check failed: " + e.Message); return true; }
        }

        /// <summary>Manual save (F5 or the window). Returns true when saved.</summary>
        internal static bool SaveNow(string name)
        {
            var why = Saves.CannotSave();
            if (why != null) { Toast(why); return false; }
            Busy = true;
            try
            {
                bool unnamed = string.IsNullOrEmpty(name);
                Saves.Save(Kind.Manual, unnamed ? Saves.AutoName(Kind.Manual) : name, true);
                var date = Saves.GameDateText(new DateTime(GlobalValues.CurrentDate.Ticks));
                Toast(string.Format(Loc.Get(Loc.Saved), unnamed ? date : $"{name} ({date})"));
                return true;
            }
            catch (NoSpaceException e) { Saves.L.LogWarning("no disk space, need " + e.NeedMb + " MB"); Toast(string.Format(Loc.Get(Loc.NoSpace), e.NeedMb)); return false; }
            catch (Exception e) { Saves.L.LogError(e); Toast(string.Format(Loc.Get(Loc.Failed), e.GetBaseException().Message)); return false; }
            finally { Busy = false; Window.Refresh(); }
        }
    }

    public class RewindRunner : MonoBehaviour
    {
        public RewindRunner(IntPtr p) : base(p) { }
        GameState _last = GameState.Intro;

        void Update()
        {
            try
            {
                Loader.Tick();
#if DEVTEST
                DevTests.Tick();
#endif
                Window.TickBarButton();
                var st = Saves.State;
                if (st != _last)
                {
                    // a live match that ends the normal way (back to the career or to the menu) is no longer "in progress"
                    if (_last == GameState.Simulating && (st == GameState.Managing || st == GameState.MainMenu)) CrashGuard.MatchLeft(Saves.Slot);
                    // the career is open (any way: Continue, Load, F9): an old "match in progress" mark must never act later
                    if (st == GameState.Managing) CrashGuard.MatchLeft(Saves.Slot);
                    _last = st;
                    if (Window.Open && st != GameState.Managing && st != GameState.MainMenu) Window.Close();
                }
            }
            catch (Exception e) { Saves.L.LogError(e); }
        }
    }

    // A copy right before every live match: the game wrote the career at the start of the day (and scrims save on start),
    // so the copy is that state. If the game crashes mid-match, loading it gives the match back instead of a forfeit.
    [HarmonyPatch(typeof(SceneController), nameof(SceneController.LoadScene))]
    static class BeforeLiveMatch
    {
        static void Prefix(GameState gameState)
        {
            try
            {
                if (gameState != GameState.Simulating || Module.Busy || !Module.Ctx.Enabled.Value || !Module.BeforeMatch.Value) return;
                var id = Module.CopyBeforeMatch(GlobalValues.CurrentMatch, "live");
                if (id != null) CrashGuard.MatchStarted(Saves.Slot, id);
            }
            catch (Exception e) { Saves.L.LogError("pre-match copy failed: " + e); }
        }
    }

    // Quick result from the match start window.
    [HarmonyPatch(typeof(MatchesEngine), nameof(MatchesEngine.FastSimulation))]
    static class BeforeQuickResult
    {
        static void Prefix()
        {
            try { Module.CopyBeforeMatch(GlobalValues.CurrentMatch, "quick result"); }
            catch (Exception e) { Saves.L.LogError("pre-match copy failed: " + e); }
        }
    }

    // The player's match resolved by the calendar without the start window (day skipped through).
    [HarmonyPatch(typeof(MatchesEngine), nameof(MatchesEngine.ResolveSeries))]
    static class BeforeCalendarResult
    {
        static void Prefix(DataMatch match)
        {
            try { if (match != null) Module.CopyBeforeMatch(match, "calendar"); }
            catch (Exception e) { Saves.L.LogError("pre-match copy failed: " + e); }
        }
    }
}
