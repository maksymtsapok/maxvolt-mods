using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoSponsors
{
    internal static class AutoSponsor
    {
        // Daily: claim finished rewards -> rotate fully used sponsors -> fill free slots.
        public static void Tick(bool manual)
        {
            var team = GlobalValues.DataTeam;
            var eng = SponsorsEventEngine.Instance;
            if (team == null || eng == null) { if (manual) Overlay.Show(Loc.F("nocareer")); return; }
            if (!Plugin.On) return;

            if (Plugin.AutoEquip.Value) CatchUpDevices(team);
            if (Plugin.AutoClaim.Value) ClaimRewards(eng);
            if (Plugin.Rotate.Value) RotateUsedUp(eng, team);
            Fill(eng, team, manual);
        }

        static string _caughtUpFor;

        // Once per loaded career: sponsor devices claimed earlier (by hand, or before the mod was installed)
        // may still be lying in the inventory. Equip the ones that beat what is in use. Only once, so a manual
        // choice made afterwards is not overridden every day.
        static void CatchUpDevices(DataTeam team)
        {
            string key = team.Id + "|" + GlobalValues.StartGameDate.Ticks;
            if (_caughtUpFor == key) return;
            _caughtUpFor = key;
            try
            {
                var owned = new HashSet<string>();
                var ol = DataShopItems.Owned;
                if (ol != null) for (int i = 0; i < ol.Count; i++) if (ol[i] != null) owned.Add(ol[i].Id);
                int n = 0;
                foreach (var s in Sponsors.All())
                    foreach (var q in Sponsors.Quests(s))
                    {
                        if (!q.IsClaimed) continue;
                        string id = null;
                        try { id = q.Reward?.TryCast<ItemReward>()?.DeviceId; } catch { }
                        if (id == null || !owned.Contains(id)) continue;
                        n++;
                        EquipIfBetter(id);
                    }
                Plugin.L.LogInfo($"[equip] catch-up checked {n} sponsor devices already in the inventory");
            }
            catch (Exception e) { Plugin.L.LogError("[equip] catch-up " + e); }
        }

        static List<DataSponsor> Mine(SponsorsEventEngine eng, List<DataSponsor> all) => all.Where(s => eng.IsMySponsor(s)).ToList();

        public static void ClaimRewards(SponsorsEventEngine eng)
        {
            foreach (var s in Mine(eng, Sponsors.All()))
                foreach (var q in Sponsors.Quests(s))
                {
                    if (q.IsClaimed) continue;
                    bool inner = false;
                    try { inner = q.Quest != null && q.Quest.IsCompleted; } catch { }
                    if (!q.IsCompleted && inner)
                    {
                        // the sponsor-quest flag is set by its OnCompleted handler; the screen shows "Claim" from the
                        // inner quest alone, so sync the flag the same way the game does before claiming
                        try { q.OnQuestCompleted(); } catch (Exception e) { Plugin.L.LogWarning("[claim] sync " + e.Message); }
                        Plugin.L.LogInfo($"[claim] {s.Name}: inner quest done, flag synced -> {q.IsCompleted}");
                    }
                    if (!q.IsCompleted) continue;
                    string what = "";
                    try { var m = q.Reward?.TryCast<MoneyReward>(); what = m != null ? "$" + m.Amount.ToString("N0", System.Globalization.CultureInfo.InvariantCulture) : Loc.F("device"); } catch { }
                    string deviceId = null;
                    try { deviceId = q.Reward?.TryCast<ItemReward>()?.DeviceId; } catch { }
                    q.ClaimReward();
                    Plugin.L.LogInfo($"[claim] {s.Name}: {what} claimed={q.IsClaimed}");
                    Overlay.Show(Loc.F("claimed", s.Name, what));
                    if (deviceId != null && q.IsClaimed && Plugin.AutoEquip.Value) EquipIfBetter(deviceId);
                }
        }

        // Sponsor devices only land in the inventory (ItemReward.Claim -> DataShopItems.AddToOwned).
        // Equip one when it beats the device of the same type that is in use now, like the inventory screen does.
        static void EquipIfBetter(string deviceId)
        {
            try
            {
                var item = DataShopItems.GetById(deviceId);
                if (item == null) return;
                DataShopItem current = null;
                var eq = DataShopItems.Equipped;
                if (eq != null)
                    for (int i = 0; i < eq.Count; i++)
                        if (eq[i] != null && eq[i].Type == item.Type) { current = eq[i]; break; }
                if (current != null && current.Id == item.Id)
                {
                    Plugin.L.LogInfo($"[equip] {item.Brand} {item.Model} already in use");
                    return;
                }
                if (current != null && current.RatingItem >= item.RatingItem)
                {
                    Plugin.L.LogInfo($"[equip] kept {current.Brand} {current.Model} ({current.RatingItem:0.0}) over {item.Brand} {item.Model} ({item.RatingItem:0.0})");
                    return;
                }
                DataShopItems.Equip(item);
                int sameType = 0;
                eq = DataShopItems.Equipped;
                if (eq != null) for (int i = 0; i < eq.Count; i++) if (eq[i] != null && eq[i].Type == item.Type) sameType++;
                string from = current == null ? "-" : current.RatingItem.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
                Plugin.L.LogInfo($"[equip] {item.Brand} {item.Model} [{item.Type}] {from} -> {item.RatingItem:0.0}; equipped of this type now: {sameType}");
                Overlay.Show(Loc.F("equipped", $"{item.Brand} {item.Model}", from,
                    item.RatingItem.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)));
            }
            catch (Exception e) { Plugin.L.LogError("[equip] " + e); }
        }

        // A sponsor with all quests completed and claimed only pays monthly income. A fresh sponsor of the same
        // or higher tier brings new quest rewards worth much more, so swap — but only if a fresh one is available.
        static void RotateUsedUp(SponsorsEventEngine eng, DataTeam team)
        {
            var all = Sponsors.All();
            var best = Sponsors.BestTier(team);
            if (best == null) return;
            var today = GlobalValues.CurrentDate;
            var mine = Mine(eng, all);
            foreach (var s in mine)
            {
                if (!Sponsors.AllClaimed(s)) continue;
                // categories held by my other sponsors stay taken; the freed category may change if a higher tier is found
                var taken = new HashSet<SponsorType>(mine.Where(o => o != s && eng.IsMySponsor(o)).Select(o => o.Type));
                var replacement = Candidates(eng, team, all, best.Value, today, taken)
                    .FirstOrDefault(c => c.s.Tier >= s.Tier);
                if (replacement.s == null) continue;
                eng.FireSponsor(s);
                Plugin.L.LogInfo($"[rotate] released {s.Name} [{s.Tier},{s.Type}] (all quests done); next: {replacement.s.Name} [{replacement.s.Tier}]");
                Overlay.Show(Loc.F("rotate", s.Name));
            }
        }

        static void Fill(SponsorsEventEngine eng, DataTeam team, bool manual)
        {
            var all = Sponsors.All();
            var today = GlobalValues.CurrentDate;
            var mine = Mine(eng, all);
            var awaiting = all.Where(s => s.Status == SponsorStatus.AwaitingResponse && !eng.IsMySponsor(s)).ToList();
            var usedTypes = new HashSet<SponsorType>(mine.Concat(awaiting).Select(s => s.Type));
            int free = SponsorsEventEngine.MaxSponsors - mine.Count - awaiting.Count;
            var best = Sponsors.BestTier(team);
            int chance = Sponsors.AcceptChancePercent();

            if (manual)
            {
                int eo = Sponsors.EventOrganization(out bool hasEm);
                int done = mine.Count(Sponsors.AllDone);
                Overlay.Show(Loc.F("status", mine.Count, SponsorsEventEngine.MaxSponsors, done, awaiting.Count));
                Overlay.Show(Loc.F("status2", best?.ToString() ?? "-", Sponsors.TeamRating(team)));
                Overlay.Show(hasEm ? Loc.F("em", Loc.RoleEventManager(), Loc.AttrEventOrganization(), eo, chance)
                                   : Loc.F("noem", Loc.RoleEventManager(), chance));
            }
            if (free <= 0 || best == null) return;

            foreach (var (s, score, value, hard) in Candidates(eng, team, all, best.Value, today, usedTypes))
            {
                if (free <= 0) break;
                if (usedTypes.Contains(s.Type)) continue;
                DataSponsor conflict = null;
                try { conflict = eng.GetConflictingSponsor(s); } catch { }
                if (conflict != null) continue;

                eng.SendOffer(s);
                usedTypes.Add(s.Type);
                free--;
                Plugin.L.LogInfo($"[offer] {s.Name} [{s.Tier}, {s.Type}] quests=${value:N0} hard={hard} score={score} chance {chance}%");
                Overlay.Show(Loc.F("offer", s.Name, s.Tier, Loc.Category(s.Type), value / 1000, chance));
            }
        }

        // Eligible, fresh sponsors ordered: highest tier first, then best quest score.
        static List<(DataSponsor s, int score, int value, int hard)> Candidates(SponsorsEventEngine eng, DataTeam team,
            List<DataSponsor> all, Tier best, Il2CppSystem.DateTime today, HashSet<SponsorType> usedTypes)
        {
            return all.Where(s =>
                    s.Status == SponsorStatus.Available &&
                    !eng.IsMySponsor(s) &&
                    s.NextDateAvailable <= today &&
                    s.Tier <= best &&
                    (Plugin.LowerTierFallback.Value || s.Tier == best) &&
                    !usedTypes.Contains(s.Type) &&
                    Sponsors.IsFresh(s))
                .Select(s => { int sc = Sponsors.Score(s, team, out int v, out int h); return (s, sc, v, h); })
                .OrderByDescending(x => (int)x.s.Tier)
                .ThenByDescending(x => x.sc)
                .ToList();
        }
    }
}
