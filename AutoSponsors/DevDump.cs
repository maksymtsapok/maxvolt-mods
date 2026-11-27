using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace AutoSponsors
{
#if DEVDUMP
    // Dev-only: RVA of every interop method in EsportsManager.dll -> BepInEx\AutoSponsors_rva_all.txt
    internal static class DevDump
    {
        [System.Runtime.InteropServices.DllImport("kernel32", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        static extern IntPtr GetModuleHandle(string name);

        public static unsafe void AllRvas()
        {
            long b = GetModuleHandle("GameAssembly.dll").ToInt64();
            var sb = new System.Text.StringBuilder();
            const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static;
            foreach (var type in typeof(SponsorsEventEngine).Assembly.GetTypes())
            {
                System.Reflection.FieldInfo[] fields;
                try { fields = type.GetFields(F); } catch { continue; }
                foreach (var fi in fields)
                {
                    if (!fi.Name.StartsWith("NativeMethodInfoPtr_")) continue;
                    IntPtr mi;
                    try { mi = (IntPtr)fi.GetValue(null); } catch { continue; }
                    if (mi == IntPtr.Zero) continue;
                    long fp = (*(IntPtr*)mi).ToInt64();
                    if (fp == 0) continue;
                    sb.Append(type.FullName).Append('.').Append(fi.Name.Substring(20)).Append(" rva=0x").AppendLine((fp - b).ToString("X"));
                }
            }
            var path = System.IO.Path.Combine(BepInEx.Paths.BepInExRootPath, "AutoSponsors_rva_all.txt");
            System.IO.File.WriteAllText(path, sb.ToString());
            Plugin.L.LogInfo("[rva] all methods written " + path);
        }

        // TEST ONLY: mark every quest of my sponsors as completed.
        public static void CompleteAllQuests()
        {
            var eng = SponsorsEventEngine.Instance;
            if (eng == null || GlobalValues.DataTeam == null) return;
            int n = 0;
            foreach (var s in Sponsors.All().Where(x => eng.IsMySponsor(x)))
                foreach (var q in Sponsors.Quests(s))
                {
                    if (q.IsCompleted) continue;
                    try { q.Quest?.Complete(); } catch (Exception ex) { Plugin.L.LogWarning("[dev] Quest.Complete: " + ex.Message); }
                    if (!q.IsCompleted) { try { q.OnQuestCompleted(); } catch (Exception ex) { Plugin.L.LogWarning("[dev] OnQuestCompleted: " + ex.Message); } }
                    Plugin.L.LogInfo($"[dev] {s.Name}: quest completed={q.IsCompleted}");
                    n++;
                }
            Overlay.Show($"[TEST] completed {n} sponsor quests");
        }

        // Sponsor economy + my sponsors' quests -> BepInEx\AutoSponsors_economy.txt
        public static void Economy()
        {
            var sb = new System.Text.StringBuilder();
            var eng = SponsorsEventEngine.Instance;
            var team = GlobalValues.DataTeam;
            sb.AppendLine($"date={GlobalValues.CurrentDate} team={team?.Name} rating={team?.Rating}");
            if (eng != null)
            {
                var d = eng._sponsorPasiveIncome;
                var diff = eng._sponorIncomeDiffPercent;
                sb.AppendLine($"passive income diff% = {diff.Min}..{diff.Max}");
                foreach (var t in Sponsors.Tiers)
                    sb.AppendLine($"  passive {t}: {(d != null && d.ContainsKey(t) ? d[t].ToString() : "?")}");
            }
            var fac = Resources.FindObjectsOfTypeAll<SponsorQuestFactorySO>();
            sb.AppendLine($"quest factories: {fac.Length}");
            if (fac.Length > 0 && fac[0]._configs != null)
            {
                foreach (var t in Sponsors.Tiers)
                {
                    if (!fac[0]._configs.ContainsKey(t)) continue;
                    var c = fac[0]._configs[t];
                    var m = c.MoneyRewardRange; var md = c.MoneyRewardPercentDiff; var dv = c.DeviceRatingRange;
                    sb.AppendLine($"  quests {t}: count={c.QuestCount} money={m.Min}..{m.Max} moneyDiff%={md.Min}..{md.Max} device={dv.Min}..{dv.Max} pool={c.QuestPool?.Count}");
                }
            }
            if (eng != null && team != null)
            {
                foreach (var s in Sponsors.All().Where(x => eng.IsMySponsor(x)))
                {
                    int inc = 0; try { inc = eng.CalculateIncome(s); } catch { }
                    sb.AppendLine($"* {s.Name} [{s.Tier},{s.Type}] income={inc} allDone={s.HasAllCompletedQuests()} initialized={s._isQuestsInitialized}");
                    var q = s.SponsorQuests;
                    if (q == null) continue;
                    for (int i = 0; i < q.Count; i++)
                    {
                        var sq = q[i];
                        string main = "", rew = "";
                        try { main = sq.Quest?.GetMainText(); } catch { }
                        try { rew = sq.Reward?.RewardType + " " + sq.Reward?.GetDescription(); } catch { }
                        sb.AppendLine($"    - {main} {sq.Quest?.Current}/{sq.Quest?.Target} done={sq.IsCompleted} claimed={sq.IsClaimed} reward={rew}");
                    }
                }
            }
            var path = System.IO.Path.Combine(BepInEx.Paths.BepInExRootPath, "AutoSponsors_economy.txt");
            System.IO.File.WriteAllText(path, sb.ToString());
            Plugin.L.LogInfo("[economy] written " + path);
        }
    }
#endif
}
