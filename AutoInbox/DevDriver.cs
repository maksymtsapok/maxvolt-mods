#if DEVTEST
using System;
using System.Linq;
using UnityEngine;

namespace AutoInbox
{
    // DEV build only (-p:DefineConstants=DEVTEST): F12 plays up to N in-game days by itself so the mod can be watched
    // over weeks: presses Continue, takes the quick result of our matches, and stops (with the reason in the log)
    // when the day is blocked by something the mod does not handle. Never part of a release.
    public class DevDriver : MonoBehaviour
    {
        public DevDriver(IntPtr p) : base(p) { }
        static bool _on; static int _days, _target = 30; static long _lastDay = -1; static float _next, _blockedSince;
        static string _lastBlock = "";

        public static void Start() { _on = false; Toggle(); }

        // test: the game's own manual trigger sends a lawsuit letter now
        public static void Lawsuit() { LawsuitEventEngine.Instance?.TriggerManual(); AutoInboxModule.Ctx.Log.LogInfo("[dev] lawsuit triggered"); }

        // test: the same with a weak lawyer (legal knowledge set to 5 for this one letter, then put back)
        static float _savedLegal = -1;
        public static void LawsuitWeak()
        {
            var l = DataStaffs.GetMyStaffByRole(StaffRole.Lawyer);
            if (l == null) { AutoInboxModule.Ctx.Log.LogInfo("[dev] no lawyer"); return; }
            _savedLegal = l.Attributes.GetValue(AttributeType.Legalknowledge);
            l.Attributes.SetValue(AttributeType.Legalknowledge, 5f);
            AutoInboxModule.Ctx.Log.LogInfo($"[dev] lawyer legal {_savedLegal} -> 5");
            Lawsuit();
        }
        public static void LawyerBack()
        {
            var l = DataStaffs.GetMyStaffByRole(StaffRole.Lawyer);
            if (l != null && _savedLegal >= 0) { l.Attributes.SetValue(AttributeType.Legalknowledge, _savedLegal); AutoInboxModule.Ctx.Log.LogInfo($"[dev] lawyer legal back to {_savedLegal}"); }
        }

        public static void Toggle()
        {
            _on = !_on; _days = 0; _lastDay = -1; _blockedSince = 0;
            AutoInboxModule.Ctx.Log.LogInfo(_on ? $"[dev] autoplay ON for {_target} days" : "[dev] autoplay OFF");
            AutoInboxModule.Ctx.Toast(_on ? "DEV autoplay ON" : "DEV autoplay OFF");
        }

        void Update()
        {
            if (!_on || Time.realtimeSinceStartup < _next) return;
            _next = Time.realtimeSinceStartup + 0.5f;
            try { Step(); } catch (Exception e) { AutoInboxModule.Ctx.Log.LogWarning("[dev] " + e.Message); }
        }

        static void Step()
        {
            // a match start window: take the quick result
            var pop = UnityEngine.Object.FindObjectOfType<PopupStartDebugMatch>();
            if (pop != null && pop.gameObject.activeInHierarchy) { AutoInboxModule.Ctx.Log.LogInfo("[dev] match: quick result"); pop.FastResult(); _blockedSince = 0; return; }

            var cal = CalendarController.Instance;
            if (cal == null) return;
            long day = GlobalValues.CurrentDate.Ticks / TimeSpan.TicksPerDay;
            if (day != _lastDay)
            {
                if (_lastDay >= 0) _days++;
                _lastDay = day; _blockedSince = 0;
                AutoInboxModule.Ctx.Log.LogInfo($"[dev] day {_days}: {GlobalValues.CurrentDate.ToString("yyyy-MM-dd")}");
                if (_days >= _target) { _on = false; AutoInboxModule.Ctx.Log.LogInfo("[dev] autoplay finished"); AutoInboxModule.Ctx.Toast("DEV autoplay finished"); return; }
            }
            if (CalendarController.IsDayBeingComputed || cal.IsDayInProgress) return;
            if (cal._isInteractable && !cal._isRestricted) { cal.ClickContinue(false); _blockedSince = 0; return; }
            if (DeclineInvites()) return;
            if (IgnoreTalks()) return;

            // blocked: say once what is waiting, stop after 15 s so a person can look
            if (_blockedSince == 0) _blockedSince = Time.realtimeSinceStartup;
            var why = Pending();
            if (why != _lastBlock) { _lastBlock = why; AutoInboxModule.Ctx.Log.LogInfo("[dev] Continue blocked: " + why); }
            if (Time.realtimeSinceStartup - _blockedSince > 15f)
            {
                _on = false;
                AutoInboxModule.Ctx.Log.LogInfo($"[dev] autoplay STOPPED after {_days} day(s): {why}");
                AutoInboxModule.Ctx.Toast("DEV autoplay stopped: " + why);
            }
        }

        // test only: tournament invitations are a real decision, the test career just declines them to keep going
        static bool DeclineInvites()
        {
            var mails = DataEmails.Emails;
            for (int i = 0; mails != null && i < mails.Count; i++)
            {
                var e = mails[i];
                if (e == null || !e.IsActive) continue;
                string cn = "";
                try { cn = e.Content?.GetIl2CppType().Name ?? ""; } catch { }
                if (cn != "TournamentRegistrationContent") continue;
                var acts = e.Content.Actions ?? e.Content.CreateActions();
                acts?.Cancel();
                AutoInboxModule.Ctx.Log.LogInfo($"[dev] declined invitation '{e.Subject}' (still active: {e.IsActive})");
                return true;
            }
            return false;
        }

        // test only: questions the mod leaves to the player (sick, contracts...) are ignored so the month can go on;
        // each one is logged, that list is what still reaches a real player
        static bool IgnoreTalks()
        {
            if (!DataTalks.IsHaveUnAnswerDialog()) return false;
            var talks = DataTalks.Talks; bool any = false;
            for (int i = 0; talks != null && i < talks.Count; i++)
            {
                var t = talks[i];
                if (t == null || t.IsEnd || t.Messages == null || t.Messages.Count == 0) continue;
                var subj = t.Messages[t.Messages.Count - 1].Message?.Subject;
                bool done = DataTalks.IgnoreTalk(t);
                AutoInboxModule.Ctx.Log.LogInfo($"[dev] player question ignored for the test: {subj} (ok {done})");
                any |= done;
            }
            return any;
        }

        static string Pending()
        {
            var parts = new System.Collections.Generic.List<string>();
            try
            {
                var talks = DataTalks.Talks;
                for (int i = 0; talks != null && i < talks.Count; i++)
                {
                    var t = talks[i];
                    if (t == null || t.IsEnd || t.Messages == null || t.Messages.Count == 0) continue;
                    var m = t.Messages[t.Messages.Count - 1];
                    parts.Add($"talk {m.Message?.Subject} ({t.UserId})");
                }
            }
            catch (Exception e) { parts.Add("talks? " + e.Message); }
            try
            {
                var mails = DataEmails.Emails;
                int active = 0;
                for (int i = 0; mails != null && i < mails.Count; i++) if (mails[i] != null && mails[i].IsActive) active++;
                if (active > 0) parts.Add($"{active} email(s) waiting for an answer");
            }
            catch (Exception e) { parts.Add("mail? " + e.Message); }
            // the day's task list (what the game itself shows next to Continue)
            try
            {
                var vc = UnityEngine.Object.FindObjectOfType<DayTaskVC>();
                if (vc != null)
                {
                    void Task(string name, DayTaskView v)
                    {
                        if (v == null || !v.gameObject.activeInHierarchy) return;
                        var cg = v._cg; parts.Add($"task:{name}(alpha {(cg != null ? cg.alpha : -1):0.0})");
                    }
                    Task("budget", vc._budgetTaskView); Task("email", vc._emailTaskView); Task("match", vc._matchTaskView);
                    Task("sponsor", vc._sponsorTaskView); Task("talk", vc._talkTaskView);
                }
                else parts.Add("no DayTaskVC");
            }
            catch (Exception e) { parts.Add("tasks? " + e.Message); }
            try { parts.Add($"unanswered={DataTalks.IsHaveUnAnswerDialog()}"); } catch { }
            try { var c = CalendarController.Instance; parts.Add($"cal interactable={c._isInteractable} restricted={c._isRestricted}"); } catch { }
            return parts.Count == 0 ? "unknown" : string.Join("; ", parts.Distinct().Take(12));
        }
    }
}
#endif
