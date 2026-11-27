#if DEVTEST
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using BepInEx;
using MaxVolt;
using UnityEngine;

namespace Rewind
{
    // Dev-only automated checks (build with -p:DefineConstants=DEVTEST). Never shipped.
    // Start from the probe: "invoke Rewind.DevTests Run" while a TEST career is open. Results: BepInEx\RewindTests.txt
    public static class DevTests
    {
        static readonly List<(string name, Func<bool> step)> Steps = new();
        static int _i = -1;
        static float _wait;
        static string Out => Path.Combine(Paths.BepInExRootPath, "RewindTests.txt");
        static int _pass, _fail;
        static readonly string[] OtherCareers = { "55200", "92338", "77605" };
        static Dictionary<string, string> _otherHashes;

        static void W(string s) { File.AppendAllText(Out, $"[{DateTime.Now:HH:mm:ss}] {s}\n"); Saves.L.LogInfo("[test] " + s); }
        static void Check(string what, bool ok, string detail = "") { if (ok) _pass++; else _fail++; W($"{(ok ? "PASS" : "FAIL")}  {what}{(detail.Length > 0 ? "  — " + detail : "")}"); }

        // ---------- helpers ----------
        static string HashDir(string root, bool skipBackups)
        {
            var sb = new StringBuilder();
            foreach (var f in Directory.GetFiles(root, "*", SearchOption.AllDirectories).OrderBy(x => x, StringComparer.Ordinal))
            {
                var rel = f.Substring(root.Length).TrimStart('\\', '/').Replace('\\', '/');
                if (skipBackups && rel.StartsWith("Backups/", StringComparison.OrdinalIgnoreCase)) continue;
                if (!skipBackups && rel == "meta.mpack") continue; // the backup's own label file
                using var sha = SHA1.Create();
                sb.Append(rel).Append('=').Append(Convert.ToHexString(sha.ComputeHash(File.ReadAllBytes(f)))).Append(';');
            }
            return sb.ToString();
        }
        static string SlotDir(string slot) => BackupStorage.GetSlotPath(slot);
        static string BackupDir(string slot, string id) => BackupStorage.GetBackupPath(slot, id);
        static int Count(Kind k) => Saves.List(Saves.Slot).Count(e => e.Kind == k);
        static string Diff(string a, string b)
        {
            var A = a.Split(';').ToHashSet(); var B = b.Split(';').ToHashSet();
            return "slot-only: " + string.Join(",", A.Except(B).Select(x => x.Split('=')[0])) + " | copy-only: " + string.Join(",", B.Except(A).Select(x => x.Split('=')[0]));
        }

        static string _slot, _idA, _idUndo, _extra;
        static int _budgetA;

        public static void Run()
        {
            File.WriteAllText(Out, $"Rewind dev tests {DateTime.Now:s}\n");
            _pass = _fail = 0; Steps.Clear();
            _slot = Saves.Slot;
            if (Saves.State != GameState.Managing || string.IsNullOrEmpty(_slot) || OtherCareers.Contains(_slot)) { W("ABORT: open a TEST career first"); return; }
            W($"career slot {_slot}, team {GlobalValues.DataTeam?.Name}");
            _otherHashes = OtherCareers.Where(s => Directory.Exists(SlotDir(s))).ToDictionary(s => s, s => HashDir(SlotDir(s), false));

            Steps.Add(("texts", () =>
            {
                foreach (var f in typeof(Loc).GetFields(BindingFlags.Static | BindingFlags.Public).Where(f => f.FieldType == typeof(L10n)))
                {
                    var l = (L10n)f.GetValue(null);
                    int ph = l["en"].Split("{0}").Length - 1;
                    var missing = Hub.Languages.Where(x => !l.ContainsKey(x) || string.IsNullOrWhiteSpace(l[x])).ToList();
                    var badPh = Hub.Languages.Where(x => l.ContainsKey(x) && l[x].Split("{0}").Length - 1 != ph).ToList();
                    Check($"text {f.Name}: 20 languages, same placeholders", missing.Count == 0 && badPh.Count == 0,
                        (missing.Count > 0 ? "missing " + string.Join(",", missing) : "") + (badPh.Count > 0 ? " placeholder " + string.Join(",", badPh) : ""));
                }
                return true;
            }));

            Steps.Add(("save is an exact copy", () =>
            {
                _budgetA = GlobalValues.DataTeam.TransferBudget;
                Module.SaveNow("test A");
                _idA = Saves.List(_slot).First().Id;
                var slotH = HashDir(SlotDir(_slot), true); var copyH = HashDir(BackupDir(_slot, _idA), false);
                Check("copy has the same files and bytes as the career", slotH == copyH, slotH == copyH ? "" : Diff(slotH, copyH));
                Check("copy is listed as Manual with the typed name", Saves.List(_slot).First().Kind == Kind.Manual && Saves.List(_slot).First().Name == "test A");
                return true;
            }));

            Steps.Add(("change the career after the save", () =>
            {
                GlobalValues.DataTeam.TransferBudget = _budgetA + 12345;
                SlotController.AutoSave(); SaveWriter.WaitForPendingSave();
                // a file the copy does not have, like the next year's history file
                _extra = Path.Combine(SlotDir(_slot), "DataMatch", "Matches_2099.mpack");
                File.WriteAllBytes(_extra, new byte[] { 1, 2, 3 });
                Check("career on disk now differs from the copy", HashDir(SlotDir(_slot), true) != HashDir(BackupDir(_slot, _idA), false));
                _undoBefore = Count(Kind.Undo);
                Loader.Start(_slot, Saves.List(_slot).First(e => e.Id == _idA));
                return true;
            }));
            Steps.Add(("wait for the load", WaitLoaded));
            Steps.Add(("check the load", () =>
            {
                Check("budget is back to the saved value", GlobalValues.DataTeam.TransferBudget == _budgetA, $"now {GlobalValues.DataTeam.TransferBudget}, saved {_budgetA}");
                var slotH = HashDir(SlotDir(_slot), true); var copyH = HashDir(BackupDir(_slot, _idA), false);
                Check("career files equal the copy after loading", slotH == copyH, slotH == copyH ? "" : Diff(slotH, copyH));
                Check("a file the copy did not have is gone", !File.Exists(_extra));
                var undo = Saves.List(_slot).Where(e => e.Kind == Kind.Undo).ToList();
                Check("an undo copy was made before the load", undo.Count >= 1);
                _idUndo = undo.FirstOrDefault()?.Id;
                return true;
            }));

            Steps.Add(("undo the load", () => { Loader.Start(_slot, Saves.List(_slot).First(e => e.Id == _idUndo)); return true; }));
            Steps.Add(("wait for the load", WaitLoaded));
            Steps.Add(("check undo", () =>
            {
                Check("undo brings back the changed budget", GlobalValues.DataTeam.TransferBudget == _budgetA + 12345, $"now {GlobalValues.DataTeam.TransferBudget}");
                Check("only 1 undo copy is kept (the loaded one is replaced)", Count(Kind.Undo) == 1, $"{Count(Kind.Undo)} undo copies");
                // put the career back to the saved state for the following tests
                GlobalValues.DataTeam.TransferBudget = _budgetA;
                return true;
            }));

            Steps.Add(("rotation", () =>
            {
                int keepBefore = Module.Keep.Value, match = Count(Kind.Match), undo = Count(Kind.Undo);
                Module.Keep.Value = 3;
                for (int i = 1; i <= 5; i++) Module.SaveNow("rot " + i);
                var man = Saves.List(_slot).Where(e => e.Kind == Kind.Manual).ToList();
                Check("keep 3: exactly 3 manual saves after 5 more", man.Count == 3, $"{man.Count}");
                Check("the newest ones are kept", man.Select(e => e.Name).SequenceEqual(new[] { "rot 5", "rot 4", "rot 3" }), string.Join(",", man.Select(e => e.Name)));
                Check("pre-match and undo copies untouched by manual rotation", Count(Kind.Match) == match && Count(Kind.Undo) == undo);
                Module.Keep.Value = keepBefore;
                return true;
            }));

            Steps.Add(("refusals", () =>
            {
                Module.Busy = true;
                Check("no save while another save/load runs", Saves.CannotSave() == Loc.Get(Loc.Busy));
                Module.Busy = false;
                Check("save allowed in an idle career", Saves.CannotSave() == null, Saves.CannotSave() ?? "");
                return true;
            }));

            Steps.Add(("delete", () =>
            {
                var e = Saves.List(_slot).First(x => x.Kind == Kind.Manual);
                var dir = BackupDir(_slot, e.Id);
                Saves.Delete(_slot, e.Id);
                Check("delete removes the copy folder and the list entry", !Directory.Exists(dir) && Saves.List(_slot).All(x => x.Id != e.Id));
                return true;
            }));

            Steps.Add(("other careers", () =>
            {
                foreach (var kv in _otherHashes)
                    Check($"career {kv.Key} untouched", HashDir(SlotDir(kv.Key), false) == kv.Value);
                return true;
            }));

            Steps.Add(("summary", () => { W($"DONE: {_pass} passed, {_fail} failed"); return true; }));
            _i = 0; _wait = 0;
        }

        static int _undoBefore;
        static float _loadStarted = -1;
        static bool WaitLoaded()
        {
            if (_loadStarted < 0) _loadStarted = Time.realtimeSinceStartup;
            if (Loader.Running) { if (Time.realtimeSinceStartup - _loadStarted > 90) { Check("load finished in 90 s", false); _loadStarted = -1; return true; } return false; }
            if (Saves.State != GameState.Managing || CalendarController.Instance == null) return false;
            _loadStarted = -1;
            _wait = Time.realtimeSinceStartup + 2f; // let the career settle
            return true;
        }

        // called every frame by the runner
        public static void Tick()
        {
            if (_i < 0 || _i >= Steps.Count) return;
            if (Time.realtimeSinceStartup < _wait) return;
            var (name, step) = Steps[_i];
            bool done;
            try { done = step(); }
            catch (Exception e) { Check("step '" + name + "' threw", false, e.GetBaseException().Message); done = true; }
            if (done) { _i++; if (_wait < Time.realtimeSinceStartup) _wait = Time.realtimeSinceStartup + 0.3f; }
        }
    }
}
#endif
