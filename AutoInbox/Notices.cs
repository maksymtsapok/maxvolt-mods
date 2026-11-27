using System;
using System.Collections.Generic;
using UnityEngine;

namespace AutoInbox
{
    // Letters that only wait for an OK (bonuses, reports...) block Continue. A letter is confirmed for the player when
    // its only visible button is Confirm; letters with a real choice (two buttons) and the important kinds below
    // are always left to the player.
    internal static class Notices
    {
        static float _next;
        static readonly HashSet<string> NeverTouch = new()
        {
            "ContractOfferContent", "TransferOfferContent", "RosterBuyoutContent", "TournamentRegistrationContent",
            "LawsuitEmailContent", "BankruptcyWarningContent", "InactivityWarningContent",
        };
        static readonly HashSet<IntPtr> Tried = new();

        internal static void Tick()
        {
            if (!AutoInboxModule.On || (!AutoInboxModule.AutoConfirm.Value && !AutoInboxModule.AutoLawsuits.Value)) return;
            if (Time.realtimeSinceStartup < _next) return;
            _next = Time.realtimeSinceStartup + 1.5f;
            var sc = SceneController.Instance;
            if (sc == null || sc.CurrentState != GameState.Managing || CalendarController.IsDayBeingComputed) return;
            var mails = DataEmails.Emails;
            for (int i = 0; mails != null && i < mails.Count; i++)
            {
                var e = mails[i];
                if (e == null || !e.IsActive || Tried.Contains(e.Pointer)) continue;
                string cn = "";
                try { cn = e.Content?.GetIl2CppType().Name ?? ""; } catch { }
                if (cn == "LawsuitEmailContent")
                {
                    Tried.Add(e.Pointer);
                    try { Lawsuits.Handle(e); } catch (Exception ex) { AutoInboxModule.Ctx.Log.LogWarning("[lawsuit] " + ex.Message); }
                    continue;
                }
                if (cn.Length == 0 || NeverTouch.Contains(cn)) continue;
                if (!AutoInboxModule.AutoConfirm.Value) continue;
                Tried.Add(e.Pointer);   // one try per letter: never loop on a letter the game refuses
                try
                {
                    var acts = e.Content.Actions ?? e.Content.CreateActions();
                    if (acts == null) continue;
                    var ok = acts.GetConfirmState(); var no = acts.GetCancelState();
                    bool onlyOk = ok != null && ok.Visible && ok.Interactable && (no == null || !no.Visible);
                    if (!onlyOk) { AutoInboxModule.Ctx.Log.LogInfo($"[notice] left to the player: {cn} '{e.Subject}' (has a real choice)"); continue; }
                    acts.Confirm();
                    try { if (!e.IsRead) DataEmails.MarkAsRead(e); } catch { }
                    AutoInboxModule.Ctx.Log.LogInfo($"[notice] confirmed {cn} '{e.Subject}' (still active: {e.IsActive})");
                    Journal.Add(string.Format(T.Get(T.NoticeDone), Clean(e.Subject)));
                }
                catch (Exception ex) { AutoInboxModule.Ctx.Log.LogWarning($"[notice] {cn}: {ex.Message}"); }
            }
            if (Tried.Count > 5000) Tried.Clear();
        }

        // subjects carry TMP link/colour tags (tournament names): keep only the text
        static string Clean(string s) => System.Text.RegularExpressions.Regex.Replace(s ?? "", "<[^>]+>", "");
    }
}
