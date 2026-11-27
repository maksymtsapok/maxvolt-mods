using System;
using System.Collections.Generic;
using UnityEngine;

namespace AutoInbox
{
    // Free (unallocated) money is a daily to-do that blocks Continue. Auto Inbox moves it on its own, at data level
    // (no Finances window): first the wage budget is topped up to cover N months of salaries, the rest goes to transfers.
    // Club and academy have separate purses (DataFinances.Club / .Academy), each is handled with its own payroll.
    internal static class Budget
    {
        static float _next;

        internal static void Tick()
        {
            if (!AutoInboxModule.On || !AutoInboxModule.AutoBudget.Value) return;
            if (Time.realtimeSinceStartup < _next) return;
            _next = Time.realtimeSinceStartup + 2f;
            var sc = SceneController.Instance;
            if (sc == null || sc.CurrentState != GameState.Managing || GlobalValues.DataTeam == null) return;
            if (CalendarController.IsDayBeingComputed) return;

            bool moved = Handle(DataFinances.Club, GlobalValues.DataTeam, "club");
            DataTeam academy = null;
            try { academy = GlobalValues.DataTeam.GetAcademyTeam(); } catch { }
            if (academy != null) moved |= Handle(DataFinances.Academy, academy, "academy");
            if (moved) try { DataFinances.OnChangeBudget?.Invoke(); } catch { }
        }

        static bool Handle(BudgetLedger purse, DataTeam team, string label)
        {
            if (purse == null || team == null) return false;
            int free = purse.UnlocatedBudget;
            if (free <= 0) return false;

            int payroll = Payroll(team);
            int months = AutoInboxModule.WageReserveMonths.Value;
            int needWages = Math.Max(0, payroll * months - purse.WageBudget);
            int toWages = Math.Min(free, needWages);
            int toTransfers = free - toWages;

            if (toWages > 0) purse.Add(BudgetType.WAGE, toWages);
            if (toTransfers > 0) purse.Add(BudgetType.TRANSFER, toTransfers);
            purse.UnlocatedBudget = 0;

            Journal.Add(string.Format(T.Get(T.BudgetDone), Money(free), Money(toWages), Money(toTransfers)));
            AutoInboxModule.Ctx.Log.LogInfo($"[budget] {label}: {free} free -> wages {toWages}, transfers {toTransfers} (payroll {payroll}/month x{months}, wage budget now {purse.WageBudget})");
            return true;
        }

        // monthly salaries of everyone paid from this purse: players of the team (main + reserve) and its staff
        static int Payroll(DataTeam team)
        {
            long sum = 0;
            try
            {
                var players = ((Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase)(object)DataPlayers.List).Cast<Il2CppSystem.Collections.Generic.List<DataPlayer>>();
                for (int i = 0; i < players.Count; i++) { var p = players[i]; if (p != null && p.TeamId == team.Id) sum += Math.Max(0, p.Salary); }
            }
            catch (Exception e) { AutoInboxModule.Ctx.Log.LogWarning("[budget] players: " + e.Message); }
            try
            {
                var staff = team.GetAllStaffs();
                for (int i = 0; staff != null && i < staff.Count; i++) { var s = staff[i]; if (s != null) sum += Math.Max(0, s.Salary); }
            }
            catch (Exception e) { AutoInboxModule.Ctx.Log.LogWarning("[budget] staff: " + e.Message); }
            return (int)Math.Min(int.MaxValue, sum);
        }

        static string Money(int v) => "$" + v.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
    }
}
