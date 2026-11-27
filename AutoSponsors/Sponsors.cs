using System.Collections.Generic;
using UnityEngine;

namespace AutoSponsors
{
    internal static class Sponsors
    {
        public static readonly Tier[] Tiers = { Tier.D, Tier.C, Tier.B, Tier.A, Tier.S };

        // Monthly passive income per tier (SponsorsEventEngine._sponsorPasiveIncome; fallback = values seen in 1.0.x)
        static readonly Dictionary<Tier, int> PassiveFallback = new()
            { { Tier.D, 2500 }, { Tier.C, 5000 }, { Tier.B, 10000 }, { Tier.A, 18000 }, { Tier.S, 30000 } };

        public static List<DataSponsor> All()
        {
            var res = new List<DataSponsor>();
            var obj = DataSponsors.List;
            if (obj == null) return res;
            var list = obj.TryCast<Il2CppSystem.Collections.Generic.List<DataSponsor>>();
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++) if (list[i] != null) res.Add(list[i]);
                return res;
            }
            var en = obj.TryCast<Il2CppSystem.Collections.Generic.IEnumerable<DataSponsor>>();
            var it = en.GetEnumerator();
            var nit = it.TryCast<Il2CppSystem.Collections.IEnumerator>();
            while (nit.MoveNext()) if (it.Current != null) res.Add(it.Current);
            return res;
        }

        public static List<SponsorQuest> Quests(DataSponsor s)
        {
            var res = new List<SponsorQuest>();
            var q = s?.SponsorQuests;
            if (q == null) return res;
            for (int i = 0; i < q.Count; i++) if (q[i] != null) res.Add(q[i]);
            return res;
        }

        public static int TeamRating(DataTeam t) => (int)t.Rating;

        public static Tier? BestTier(DataTeam team)
        {
            int r = TeamRating(team);
            for (int i = Tiers.Length - 1; i >= 0; i--)
                if (SponsorsEventEngine.CanSign(Tiers[i], r)) return Tiers[i];
            return null;
        }

        public static int Passive(Tier t)
        {
            try
            {
                var d = SponsorsEventEngine.Instance?._sponsorPasiveIncome;
                if (d != null && d.ContainsKey(t)) return d[t];
            }
            catch { }
            return PassiveFallback[t];
        }

        public static int EventOrganization(out bool hasManager)
        {
            hasManager = false;
            try
            {
                var em = DataStaffs.GetMyStaffByRole(StaffRole.EventManager, false);
                if (em == null) return 0;
                hasManager = true;
                return em.GetAttributeLevel(AttributeType.Eventorganization);
            }
            catch { return 0; }
        }

        // Same formula as the game: refusal = 0.4 - Eventorganization / 50
        public static int AcceptChancePercent()
        {
            int eo = EventOrganization(out _);
            float refuse = Mathf.Clamp01(0.4f - eo / 50f);
            return Mathf.RoundToInt((1f - refuse) * 100f);
        }

        // ---- quest evaluation ----

        public static bool AllDone(DataSponsor s)
        {
            var q = Quests(s);
            return q.Count > 0 && q.TrueForAll(x => x.IsCompleted);
        }

        public static bool AllClaimed(DataSponsor s)
        {
            var q = Quests(s);
            return q.Count > 0 && q.TrueForAll(x => x.IsCompleted && x.IsClaimed);
        }

        // A sponsor is "fresh" when none of its quests has progress yet (already-used sponsors give nothing new).
        public static bool IsFresh(DataSponsor s)
        {
            foreach (var q in Quests(s))
                if (q.IsCompleted || q.IsClaimed) return false;
            return true;
        }

        public static int RewardValue(SponsorQuest q, Tier tier)
        {
            var r = q.Reward;
            if (r == null) return 0;
            var money = r.TryCast<MoneyReward>();
            if (money != null) return money.Amount;
            // Device: valued at roughly half of a typical money reward of the same tier.
            return Passive(tier) * 2;
        }

        // Quests a weak team is likely to never finish (and then the sponsor never pays monthly income).
        public static bool IsHard(SponsorQuest q)
        {
            var quest = q.Quest;
            if (quest == null) return false;
            if (quest.TryCast<TournamentMVPQuest>() != null) return true;
            if (quest.TryCast<WinMajorOnDifficultyQuest>() != null) return true;
            if (quest.TryCast<AdvanceToStageQuest>() != null) return true;
            if (quest.TryCast<FinishAtPlaceStreakQuest>() != null) return true;
            var fp = quest.TryCast<FinishAtPlaceQuest>();
            if (fp != null && fp._place <= 2) return true;
            var fw = quest.TryCast<FinishAtPlaceWithinCountQuest>();
            if (fw != null && fw._place <= 2) return true;
            return false;
        }

        // Score = total quest rewards, minus a risk penalty for quests the team may not complete.
        // Penalty grows as the team gets weaker (rating 20 = no penalty, rating 0 = full year of income per hard quest).
        public static int Score(DataSponsor s, DataTeam team, out int value, out int hard)
        {
            value = 0; hard = 0;
            foreach (var q in Quests(s))
            {
                value += RewardValue(q, s.Tier);
                if (IsHard(q)) hard++;
            }
            float weakness = Mathf.Clamp01((20f - TeamRating(team)) / 20f);
            int penalty = Mathf.RoundToInt(hard * weakness * Passive(s.Tier) * 12f);
            return value - penalty;
        }
    }
}
