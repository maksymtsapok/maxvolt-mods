using System;

namespace AutoInbox
{
    // Lawsuit letters (LawsuitEventEngine, read from GameAssembly 2026-11-24):
    //   PayFine   -> half of the claim is paid at once.
    //   GoToCourt -> with a Lawyer on staff (Legal knowledge x, 1..20): won outright with chance 2x %, otherwise
    //                the claim x (1 - 4x/100) is paid. Without a lawyer the full claim is paid.
    // Court is chosen only when its WORST case is not above the settlement: 1 - 4x/100 <= 0.5  <=>  x >= 12.5.
    // The setting's hint promises "13+" (whole numbers as the game shows them), so the threshold is 13: worst case 48% of the claim.
    internal static class Lawsuits
    {
        const float CourtFrom = 13f;

        internal static bool Handle(DataEmail e)
        {
            if (!AutoInboxModule.AutoLawsuits.Value) return false;
            var content = e.Content?.TryCast<LawsuitEmailContent>();
            var engine = LawsuitEventEngine.Instance;
            if (content == null || engine == null) return false;
            int claim = 0;
            try { claim = content.LawsuitData?.FineAmount ?? 0; } catch { }

            float skill = 0;
            DataStaff lawyer = null;
            try { lawyer = DataStaffs.GetMyStaffByRole(StaffRole.Lawyer); } catch { }
            if (lawyer != null) try { skill = lawyer.Attributes.GetValue(AttributeType.Legalknowledge); } catch { }

            string subject = System.Text.RegularExpressions.Regex.Replace(e.Subject ?? "", "<[^>]+>", "");
            if (lawyer != null && skill >= CourtFrom)
            {
                engine.GoToCourt(content);
                AutoInboxModule.Ctx.Log.LogInfo($"[lawsuit] '{subject}' claim {claim}: court (lawyer {Who(lawyer)} legal {skill:0.#}; worst case {(int)(claim * (1 - 4 * skill / 100))}; letter still active: {e.IsActive})");
                Journal.Add(string.Format(T.Get(T.LawsuitCourt), subject, skill.ToString("0.#")));
            }
            else
            {
                engine.PayFine(content);
                AutoInboxModule.Ctx.Log.LogInfo($"[lawsuit] '{subject}' claim {claim}: settled for half ({claim / 2}); lawyer {(lawyer == null ? "none" : $"{Who(lawyer)} legal {skill:0.#}")}; letter still active: {e.IsActive}; club money {DataFinances.TotalBudget}");
                Journal.Add(string.Format(T.Get(T.LawsuitSettle), subject, Money(claim / 2)));
            }
            return true;
        }

        static string Who(DataStaff s) { try { var n = $"{s.Name} {s.Surname}".Trim(); return n.Length > 0 ? n : s.Id; } catch { return "?"; } }

        static string Money(int v) => "$" + v.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
    }
}
