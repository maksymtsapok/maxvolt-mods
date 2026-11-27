#if DEVTEST
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoInbox
{
    // DEV build only: once a career is open, runs the arrival filter over every incoming letter already in the mailbox
    // (as if each one arrived now) and writes to the log which ones would be quieted and why, grouped by content type.
    // Checks that negotiation rounds and other letters that need an answer are never quieted. Never part of a release.
    internal static class DevSelfTest
    {
        static string _doneFor;

        internal static void Tick()
        {
            var sc = SceneController.Instance;
            if (sc == null || sc.CurrentState != GameState.Managing || GlobalValues.DataTeam == null) return;
            var slot = SlotController.CurrentSlot ?? "";
            if (slot == _doneFor) return;
            _doneFor = slot;
            var log = AutoInboxModule.Ctx.Log;
            try
            {
                var mails = DataEmails.Emails;
                var byType = new Dictionary<string, (int total, int quiet)>();
                int incoming = 0, important = 0, importantQuiet = 0;
                for (int i = 0; mails != null && i < mails.Count; i++)
                {
                    var e = mails[i];
                    if (e == null || !e.IsIncoming) continue;
                    incoming++;
                    string cn = "";
                    try { cn = e.Content?.GetIl2CppType().Name ?? ""; } catch { }
                    if (cn.Length == 0) cn = "(no content)";
                    string why = null;
                    try { why = Mail.QuietReason(e); } catch (Exception ex) { why = "ERROR " + ex.Message; }
                    byType.TryGetValue(cn, out var c);
                    byType[cn] = (c.total + 1, c.quiet + (why != null ? 1 : 0));
                    bool needsAnswer = false;
                    try { needsAnswer = e.IsActive; } catch { }
                    if (needsAnswer) { important++; if (why != null) importantQuiet++; }
                    if (why != null) log.LogInfo($"[selftest] quiet: {cn} '{e.Subject}' ({why}) active={needsAnswer}");
                }
                foreach (var kv in byType.OrderByDescending(k => k.Value.total))
                    log.LogInfo($"[selftest] type {kv.Key}: {kv.Value.total} letters, {kv.Value.quiet} would be quieted");
                log.LogInfo($"[selftest] slot {slot}: {incoming} incoming, {important} waiting for an answer, {importantQuiet} of them would be quieted -> {(importantQuiet == 0 ? "PASS" : "FAIL")}");
            }
            catch (Exception ex) { log.LogError("[selftest] " + ex); }
        }
    }
}
#endif
