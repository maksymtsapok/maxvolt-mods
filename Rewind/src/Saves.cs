using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Logging;
using UnityEngine;

namespace Rewind
{
    internal enum Kind { Manual, Match, Undo }

    internal sealed class NoSpaceException : Exception
    {
        public readonly long NeedMb;
        public NoSpaceException(long needMb) : base("not enough disk space") { NeedMb = needMb; }
    }

    internal sealed class Entry
    {
        public string Id, Name;
        public Kind Kind;
        public DateTime GameDate;   // in-game date
        public DateTime SavedLocal; // real time, local clock
    }

    // Rewind keeps its saves inside the game's own backup system (BackupStorage, type Manual), so they also show up in the
    // game's "Backups" window and travel with Steam Cloud. Our ids start with "rewind-" plus a kind letter.
    //
    // Game facts this relies on (checked in game 1.1.4.1):
    //   * SlotController.AutoSave() + SaveWriter.WaitForPendingSave() writes the career synchronously (~0.4 s).
    //   * SlotController.Backup(id, Manual, date, name) copies the slot folder (~20 MB, ~15 ms); the game never prunes Manual backups.
    //   * A career is loaded only through MainMenuInitializer.LoadSave(slot). SceneController.LoadScene(Managing) alone
    //     opens an empty placeholder career, so we never do that.
    //   * BackToMainMenuBtn.OnClick() saves the career and returns to the title screen.
    internal static class Saves
    {
        internal static ManualLogSource L;
        const string Prefix = "rewind-";
        public const int MatchKeep = 3, UndoKeep = 1;
        /// <summary>The copy being loaded right now: never pruned, even if a new copy of the same kind pushes it out.</summary>
        internal static string Protected;

        static char Letter(Kind k) => k == Kind.Manual ? 'm' : k == Kind.Match ? 'p' : 'u';

        public static string Slot => SlotController.CurrentSlot ?? "";

        public static GameState State
        {
            get { try { var sc = SceneController.Instance; return sc != null ? sc.CurrentState : GameState.Loading; } catch { return GameState.Loading; } }
        }

        // ---------- listing ----------
        public static List<Entry> List(string slot)
        {
            var res = new List<Entry>();
            if (string.IsNullOrEmpty(slot)) return res;
            var all = BackupStorage.GetBackups(slot);
            if (all == null) return res;
            for (int i = 0; i < all.Count; i++)
            {
                var m = all[i];
                var id = m.Id ?? "";
                if (!id.StartsWith(Prefix, StringComparison.Ordinal) || id.Length < Prefix.Length + 2) continue;
                var c = id[Prefix.Length];
                res.Add(new Entry
                {
                    Id = id,
                    Name = m.DisplayName ?? "",
                    Kind = c == 'p' ? Kind.Match : c == 'u' ? Kind.Undo : Kind.Manual,
                    GameDate = ToSys(m.InGameTime),
                    SavedLocal = DateTime.SpecifyKind(ToSys(m.SaveTimeUTC), DateTimeKind.Utc).ToLocalTime(),
                });
            }
            return res.OrderByDescending(e => e.SavedLocal).ToList();
        }

        static DateTime ToSys(Il2CppSystem.DateTime d)
        {
            try { return new DateTime(d.Ticks); } catch { return DateTime.MinValue; }
        }

        // ---------- saving ----------
        /// <summary>Null when a save is possible now, otherwise the reason to show.</summary>
        public static string CannotSave()
        {
            if (Module.Busy) return Loc.Get(Loc.Busy);
            var st = State;
            if (st == GameState.Simulating) return Loc.Get(Loc.NoMatchSave);
            if (st != GameState.Managing || string.IsNullOrEmpty(Slot)) return Loc.Get(Loc.NoCareer);
            var cal = CalendarController.Instance;
            if (cal == null) return Loc.Get(Loc.NoCareer);
            if (cal.IsDayInProgress) return Loc.Get(Loc.NoDaySave);
            return null;
        }

        /// <summary>Writes the career now and keeps a copy of it. Returns the new id.</summary>
        public static string Save(Kind kind, string name, bool writeFirst)
        {
            var slot = Slot;
            CheckSpace(slot);
            if (writeFirst) SlotController.AutoSave();
            SaveWriter.WaitForPendingSave();
            var id = Prefix + Letter(kind) + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
            SlotController.Backup(id, BackupType.Manual, GlobalValues.CurrentDate, name);
            L.LogInfo($"saved {kind} '{name}' as {id} in slot {slot}");
            Prune(slot, kind);
            return id;
        }

        /// <summary>From the title screen: the career is closed and already on disk, so the slot folder is copied as it is.
        /// The game's own BackupStorage.Create takes the slot explicitly, unlike SlotController.Backup (current career only).</summary>
        public static string SaveClosed(string slot, Kind kind, string name)
        {
            CheckSpace(slot);
            SaveWriter.WaitForPendingSave();
            var id = Prefix + Letter(kind) + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
            BackupStorage.Create(id, BackupType.Manual, slot, new Il2CppSystem.DateTime(LatestGameDate(slot).Ticks), name);
            L.LogInfo($"saved {kind} '{name}' as {id} in closed slot {slot}");
            Prune(slot, kind);
            return id;
        }

        // The closed career's in-game date is not known without opening it; the newest copy of any kind is the closest guess.
        static DateTime LatestGameDate(string slot)
        {
            var best = DateTime.MinValue;
            try
            {
                var all = BackupStorage.GetBackups(slot);
                if (all != null) for (int i = 0; i < all.Count; i++) { var d = ToSys(all[i].InGameTime); if (d > best) best = d; }
            }
            catch (Exception e) { L.LogWarning("backup dates unreadable: " + e.Message); }
            return best;
        }

        // A copy is about the size of the career folder. Keep a margin so neither the copy nor the game's own save runs out of room.
        static void CheckSpace(string slot)
        {
            long size = 0, free = long.MaxValue;
            try
            {
                var dir = new System.IO.DirectoryInfo(BackupStorage.GetSlotPath(slot));
                foreach (var f in dir.GetFiles("*", System.IO.SearchOption.AllDirectories))
                    if (f.FullName.IndexOf("Backups", StringComparison.OrdinalIgnoreCase) < 0) size += f.Length;
                free = new System.IO.DriveInfo(System.IO.Path.GetPathRoot(dir.FullName)).AvailableFreeSpace;
            }
            catch (Exception e) { L.LogWarning("disk space check skipped: " + e.Message); return; }
            long need = size * 3 + 200L * 1024 * 1024;
            if (free < need) throw new NoSpaceException(need / (1024 * 1024));
        }

        static void Prune(string slot, Kind kind)
        {
            int keep = kind == Kind.Manual ? Module.Keep.Value : kind == Kind.Match ? MatchKeep : UndoKeep;
            foreach (var e in List(slot).Where(e => e.Kind == kind && e.Id != Protected).Skip(Math.Max(1, keep)))
            {
                if (!IsOurs(e.Id)) continue;
                try { BackupStorage.Delete(e.Id, slot); L.LogInfo($"removed old {kind} save {e.Id}"); }
                catch (Exception ex) { L.LogWarning($"could not remove {e.Id}: {ex.Message}"); }
            }
        }

        /// <summary>Rewind only ever deletes its own copies: an id like "rewind-m2026...". Never the game's backups, never a slot.</summary>
        static bool IsOurs(string id) => !string.IsNullOrEmpty(id) && id.StartsWith(Prefix, StringComparison.Ordinal) && id.Length > Prefix.Length + 1
                                         && id.IndexOfAny(new[] { '/', '\\', '.' }) < 0;

        public static void Delete(string slot, string id)
        {
            if (string.IsNullOrEmpty(slot) || !IsOurs(id)) { L.LogWarning($"refused to delete '{id}' in '{slot}': not a Rewind copy"); return; }
            BackupStorage.Delete(id, slot);
            L.LogInfo($"deleted {id} by the player");
        }

        /// <summary>Name stored in the game's backup list when the player typed none, so the game's own Backups window shows "REWIND".</summary>
        public static string AutoName(Kind k) => k == Kind.Manual ? "Rewind" : "Rewind · " + Loc.Get(k == Kind.Match ? Loc.KindMatch : Loc.KindUndo);
        public static bool IsUnnamed(string name) => string.IsNullOrEmpty(name) || name.StartsWith("Rewind", StringComparison.Ordinal);

        public static string GameDateText(DateTime d)
        {
            var l = MaxVolt.Hub.Lang;
            return l == "zh" || l == "ja" || l == "ko" ? d.ToString("yyyy/MM/dd") : d.ToString("dd.MM.yyyy");
        }
    }

    // Loading runs over several frames: leave the career (the game saves it), restore the copy, open the career again.
    internal static class Loader
    {
        enum Phase { Idle, LeaveCareer, WaitMenu, WaitCareer }
        static Phase _phase;
        static string _slot, _id, _label;
        static bool _crash;
        static float _since, _menuSeen;

        public static bool Running => _phase != Phase.Idle;

        public static void Start(string slot, Entry e, bool crashRecovery = false)
        {
            if (Running) return;
            _crash = crashRecovery;
            _slot = slot; _id = e.Id; Saves.Protected = e.Id;
            _label = Saves.IsUnnamed(e.Name) ? Saves.GameDateText(e.GameDate) : e.Name;
            _since = Time.realtimeSinceStartup; _menuSeen = -1;
            bool canCopy = Module.UndoCopy.Value && Saves.CannotSave() == null; // checked before we mark ourselves busy
            Module.Busy = true;
            Saves.L.LogInfo($"load {_id} into slot {_slot} from {Saves.State}");
            if (!crashRecovery) Module.Toast(Loc.Get(Loc.Loading));

            if (Saves.State == GameState.MainMenu)
            {
                // Same promise from the title screen (and after a crash): what is on disk now gets a «Before load» copy first.
                if (Module.UndoCopy.Value && !string.IsNullOrEmpty(slot))
                {
                    try { Saves.SaveClosed(slot, Kind.Undo, Saves.AutoName(Kind.Undo)); }
                    catch (Exception ex) when (!crashRecovery)
                    {
                        if (ex is NoSpaceException ns) { Saves.L.LogWarning("undo copy impossible (disk space): load cancelled, career untouched"); Done(); Module.Toast(string.Format(Loc.Get(Loc.NoSpace), ns.NeedMb)); }
                        else Fail("undo copy failed: " + ex.GetBaseException().Message);
                        return;
                    }
                    // After a crash the career on disk holds a forfeit-to-be: getting the match back matters more than the copy.
                    catch (Exception ex) { Saves.L.LogWarning("undo copy before crash recovery failed, recovering anyway: " + ex.GetBaseException().Message); }
                }
                _phase = Phase.WaitMenu; return;
            }

            // A copy of the current moment, so a wrong load can be undone.
            // Without that copy the current progress could not be brought back, so the load does not go ahead.
            if (canCopy)
            {
                try { Saves.Save(Kind.Undo, Saves.AutoName(Kind.Undo), true); }
                catch (NoSpaceException ns)
                {
                    Saves.L.LogWarning("undo copy impossible (disk space): load cancelled, career untouched");
                    Done(); Module.Toast(string.Format(Loc.Get(Loc.NoSpace), ns.NeedMb)); return;
                }
                catch (Exception ex) { Fail("undo copy failed: " + ex.GetBaseException().Message); return; }
            }
            _phase = Phase.LeaveCareer;
        }

        public static void Tick()
        {
            if (_phase == Phase.Idle) return;
            float now = Time.realtimeSinceStartup;
            try
            {
                switch (_phase)
                {
                    case Phase.LeaveCareer:
                        {
                            BackToMainMenuBtn btn = null;
                            foreach (var b in Resources.FindObjectsOfTypeAll<BackToMainMenuBtn>())
                                if (b != null) { btn = b; if (b.gameObject.activeInHierarchy) break; }
                            if (btn == null) { Fail("no exit button"); return; }
                            btn.OnClick();
                            _phase = Phase.WaitMenu; _since = now;
                            break;
                        }
                    case Phase.WaitMenu:
                        {
                            if (now - _since > 60) { Fail("menu timeout"); return; }
                            var mmi = Saves.State == GameState.MainMenu ? UnityEngine.Object.FindObjectOfType<MainMenuInitializer>() : null;
                            if (mmi == null) { _menuSeen = -1; return; }
                            if (_menuSeen < 0) { _menuSeen = now; return; }
                            if (now - _menuSeen < 0.7f) return; // let the title screen finish its own start-up
                            SaveWriter.WaitForPendingSave();
                            if (!SlotController.Restore(_slot, _id)) { Fail("restore refused"); Reopen(mmi); return; }
                            Saves.L.LogInfo($"restored {_id}, opening the career");
                            mmi.LoadSave(_slot);
                            _phase = Phase.WaitCareer; _since = now;
                            break;
                        }
                    case Phase.WaitCareer:
                        if (Saves.State == GameState.Managing && SlotController.CurrentSlot == _slot && CalendarController.Instance != null)
                        {
                            Saves.L.LogInfo("career open again");
                            Done();
                            Module.Toast(_crash ? Loc.Get(Loc.CrashBack) : string.Format(Loc.Get(Loc.Loaded), _label));
                        }
                        else if (now - _since > 120) { Done(); Saves.L.LogWarning("career did not open in 120 s"); }
                        break;
                }
            }
            catch (Exception ex) { Fail(ex.GetBaseException().Message); Saves.L.LogError(ex); }
        }

        static void Fail(string why)
        {
            Saves.L.LogWarning("load failed: " + why);
            Done();
            Module.Toast(string.Format(Loc.Get(Loc.Failed), why));
        }

        // We already left the career: open it again as it was (the game saved it on the way out).
        static void Reopen(MainMenuInitializer mmi)
        {
            try { if (mmi != null && !string.IsNullOrEmpty(_slot)) { Saves.L.LogInfo("reopening the career unchanged"); mmi.LoadSave(_slot); } }
            catch (Exception ex) { Saves.L.LogError("reopen failed: " + ex); }
        }

        static void Done() { _phase = Phase.Idle; Module.Busy = false; Saves.Protected = null; }
    }
}
