using System;
using System.IO;
using System.Linq;
using HarmonyLib;

namespace Rewind
{
    // If the game closes during a live match (crash, Task Manager, power cut), opening the career afterwards makes the
    // game finish the abandoned match as a forfeit. Rewind marks "a live match is running" next to its pre-match copy;
    // when the player then presses Continue (or loads that career), Rewind opens the pre-match copy instead, so the
    // player is simply back before the match. No question asked.
    internal static class CrashGuard
    {
        // The note lives inside the career's own folder (next to Rewind's copies in Backups\), so it travels with the
        // save: copies of the save folder, Steam Cloud to another PC, a reinstalled mod or BepInEx. The game's restore
        // does not touch the Backups folder.
        const string NoteName = "rewind-livematch.txt";
        static string NotePath(string slot) => Path.Combine(BackupStorage.GetSlotPath(slot), "Backups", NoteName);

        public static void MatchStarted(string slot, string backupId)
        {
            try
            {
                var path = NotePath(slot);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, backupId + "|" + DateTime.UtcNow.ToString("o"));
            }
            catch (Exception e) { Saves.L.LogWarning("live match note write failed: " + e.Message); }
        }

        public static void MatchLeft(string slot)
        {
            if (string.IsNullOrEmpty(slot)) return;
            try { var path = NotePath(slot); if (File.Exists(path)) { File.Delete(path); Saves.L.LogInfo($"live match note cleared (slot {slot})"); } } catch { }
        }

        // A note is only trusted if nobody played the career after it was written. The career file is rewritten by the
        // game during a match too, so allow a few hours; if the career was saved much later (the career went on without
        // Rewind, e.g. the mod was off or uninstalled for a while), the note is stale and must never roll anything back.
        static readonly TimeSpan NoteTrust = TimeSpan.FromHours(6);

        static string ReadNote(string slot)
        {
            try
            {
                var path = NotePath(slot);
                if (!File.Exists(path)) return null;
                var parts = File.ReadAllText(path).Split('|');
                var id = parts[0].Trim();
                if (id.Length == 0) return null;
                if (parts.Length < 2 || !DateTime.TryParse(parts[1].Trim(), null, System.Globalization.DateTimeStyles.RoundtripKind, out var noted))
                { Saves.L.LogWarning("live match note without a time: ignored"); return null; }
                var career = Path.Combine(BackupStorage.GetSlotPath(slot), "SlotData.mpack");
                if (File.Exists(career))
                {
                    var written = File.GetLastWriteTimeUtc(career);
                    if (written > noted.ToUniversalTime() + NoteTrust)
                    { Saves.L.LogWarning($"live match note from {noted:u} is older than the career ({written:u}): ignored"); return null; }
                }
                return id;
            }
            catch (Exception e) { Saves.L.LogWarning("live match note unreadable: " + e.Message); return null; }
        }

        /// <summary>The career is being opened from the title screen. True = Rewind took over and opens the pre-match copy.</summary>
        public static bool Redirect(string slotId)
        {
            if (Loader.Running || !Module.Ctx.Enabled.Value) return false;
            if (string.IsNullOrEmpty(slotId)) slotId = SlotController.LastPlayerSlot;
            if (string.IsNullOrEmpty(slotId)) return false;
            var id = ReadNote(slotId);
            if (id == null) { MatchLeft(slotId); return false; } // a stale or broken note goes away

            var entry = Saves.List(slotId).FirstOrDefault(e => e.Id == id);
            MatchLeft(slotId);
            if (entry == null) { Saves.L.LogWarning($"pre-match copy {id} is gone, opening the career as the game left it"); return false; }
            Saves.L.LogInfo($"the game closed during a live match (slot {slotId}): opening the pre-match copy {id}");
            Loader.Start(slotId, entry, crashRecovery: true);
            return true;
        }
    }

    [HarmonyPatch(typeof(MainMenuInitializer), nameof(MainMenuInitializer.LoadSave))]
    static class RedirectLoadSave
    {
        static bool Prefix(string slotId)
        {
            try { return !CrashGuard.Redirect(slotId); }
            catch (Exception e) { Saves.L.LogError(e); return true; }
        }
    }

    [HarmonyPatch(typeof(MainMenuInitializer), nameof(MainMenuInitializer.LoadLastPlayedSave))]
    static class RedirectContinue
    {
        static bool Prefix()
        {
            try { return !CrashGuard.Redirect(null); }
            catch (Exception e) { Saves.L.LogError(e); return true; }
        }
    }
}
