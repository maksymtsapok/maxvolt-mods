using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;

namespace MaxVolt
{
    // MaxVolt Mods — one hub for all MaxVolt mods.
    // Modules come from Steam Workshop subscriptions (steamapps\workshop\content\2749950\<id>\maxvolt.json)
    // or from BepInEx\plugins\MaxVolt\modules\<id>\ (Nexus / manual install). The newest version wins, among the sources Allowed() accepts.
    [BepInPlugin("maxvolt.hub", "MaxVolt Mods", Version)]
    public class Hub : BasePlugin
    {
        public const string Version = "1.3.3";
        public const string AppId = "2749950";
        public const ulong HubWorkshopId = 3843785260;   // the hub's own Workshop item: the only trusted source of catalog.json
        internal static ManualLogSource L;
        internal static ConfigFile HubConfig;
        internal static ConfigEntry<bool> ShowToasts;
        internal static readonly List<(ModuleManifest man, ModuleContext ctx, IModule module)> Modules = new();
        internal static readonly List<(ModuleManifest man, string error)> Failed = new();

        public override void Load()
        {
            L = Log;
            HubConfig = Config;
            ShowToasts = Config.Bind("General", "ShowNotifications", true, "Show on-screen notifications from MaxVolt mods.");
            NewMods.Bind(Config);
            AppDomain.CurrentDomain.AssemblyResolve += (_, e) =>
                new AssemblyName(e.Name).Name == "MaxVolt.Hub" ? typeof(Hub).Assembly : null;

            try { new Harmony("maxvolt.hub").PatchAll(typeof(Hub).Assembly); }
            catch (Exception e) { L.LogError("Harmony failed: " + e); }
            AddComponent<HubBehaviour>();
            GameUpdated = CheckGameBuild();
            LoadModules();
            L.LogInfo($"MaxVolt Mods {Version}: {Modules.Count} module(s) loaded" + (Failed.Count > 0 ? $", {Failed.Count} failed" : ""));
        }

        // ---------- game version guard ----------
        // The BepInEx kit carries interop assemblies made for one exact build of the game. After a game patch they no
        // longer match, and mod calls into the game could land in the wrong functions - dangerous for anything that
        // touches saves. The kit records the build it was made for (BepInEx\MaxVolt\game-build.txt = MD5 of
        // GameAssembly.dll); if the running game differs, no module is loaded until the kit is updated.
        public static bool GameUpdated { get; private set; }

        static bool CheckGameBuild()
        {
            try
            {
                var expectedFile = Path.Combine(Paths.BepInExRootPath, "MaxVolt", "game-build.txt");
                if (!File.Exists(expectedFile)) { L.LogInfo("[game] no game-build.txt (BepInEx not from the MaxVolt kit): check skipped"); return false; }
                var expected = File.ReadAllText(expectedFile).Trim().ToLowerInvariant();
                var dll = new FileInfo(Path.Combine(Paths.GameRootPath, "GameAssembly.dll"));
                // the MD5 of a 100+ MB file takes a moment: remember it for the same size + write time
                var cacheFile = Path.Combine(Paths.BepInExRootPath, "MaxVolt", "game-build.cache");
                var stamp = dll.Length + "|" + dll.LastWriteTimeUtc.Ticks;
                string actual = null;
                if (File.Exists(cacheFile))
                {
                    var c = File.ReadAllText(cacheFile).Split('=');
                    if (c.Length == 2 && c[0] == stamp) actual = c[1];
                }
                if (actual == null)
                {
                    using var md5 = System.Security.Cryptography.MD5.Create();
                    using var fs = dll.OpenRead();
                    actual = Convert.ToHexString(md5.ComputeHash(fs)).ToLowerInvariant();
                    try { File.WriteAllText(cacheFile, stamp + "=" + actual); } catch { }
                }
                if (actual == expected) { L.LogInfo("[game] build matches the kit"); return false; }
                L.LogWarning($"[game] the game was updated (GameAssembly {actual}, kit made for {expected}): MaxVolt modules stay off until the kit is updated");
                return true;
            }
            catch (Exception e) { L.LogWarning("[game] build check failed: " + e.Message); return false; }
        }

        // ---------- language ----------
        static string _lang;
        public static string Lang
        {
            get
            {
                string code = "";
                // after a game update the game's own types may not match the interop: use the system language instead
                if (GameUpdated) code = System.Globalization.CultureInfo.CurrentUICulture.Name;
                else try { code = GlossaryBrowser.CurrentLocale() ?? ""; } catch { }
                var l = MapLang(code);
                if (l != _lang) { _lang = l; L?.LogInfo($"[lang] game locale '{code}' -> {l}"); }
                return l;
            }
        }

        public static readonly string[] Languages = { "en", "uk", "ru", "fr", "de", "es", "pl", "pt", "zh", "sv", "tr", "hr", "nl", "hu", "it", "ja", "kk", "ko", "ro", "sk" };

        static string MapLang(string code)
        {
            var c = code.ToLowerInvariant();
            if (c.StartsWith("uk") || c.StartsWith("ua")) return "uk";
            if (c.StartsWith("ru")) return "ru";
            if (c.StartsWith("fr")) return "fr";
            if (c.StartsWith("de") || c.StartsWith("ge")) return "de";
            if (c.StartsWith("es")) return "es";
            if (c.StartsWith("pl")) return "pl";
            if (c.StartsWith("pt") || c.StartsWith("pr")) return "pt";
            if (c.StartsWith("zh") || c.StartsWith("zn") || c.StartsWith("cn")) return "zh";
            if (c.StartsWith("sv") || c.StartsWith("se")) return "sv";
            if (c.StartsWith("tr")) return "tr";
            if (c.StartsWith("hr")) return "hr";
            if (c.StartsWith("nl")) return "nl";
            if (c.StartsWith("hu")) return "hu";
            if (c.StartsWith("it")) return "it";
            if (c.StartsWith("ja") || c.StartsWith("jp")) return "ja";
            if (c.StartsWith("kk") || c.StartsWith("kz")) return "kk";
            if (c.StartsWith("ko") || c.StartsWith("kr")) return "ko";
            if (c.StartsWith("ro")) return "ro";
            if (c.StartsWith("sk")) return "sk";
            return "en";
        }

        // ---------- modules ----------
        internal static string WorkshopDir => Path.GetFullPath(Path.Combine(Paths.GameRootPath, "..", "..", "workshop", "content", AppId));
        internal static string LocalModulesDir => Path.Combine(Paths.BepInExRootPath, "MaxVolt", "modules");

        static void LoadModules()
        {
            var found = new List<ModuleManifest>();
            Scan(LocalModulesDir, "local", found);
            Scan(WorkshopDir, "workshop", found);

            var chosen = found.Where(Allowed).GroupBy(m => m.Id, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.OrderByDescending(m => m.ParsedVersion).ThenBy(m => m.Source == "workshop" ? 0 : 1).First());

            foreach (var man in chosen)
            {
                if (GameUpdated) { Failed.Add((man, HubText.GameUpdated)); continue; }
                try { LoadModule(man); }
                catch (Exception e)
                {
                    Failed.Add((man, e.Message));
                    L.LogError($"[module] {man.Id} {man.Version} ({man.Source}) failed: {e}");
                }
            }
        }

        // Who may provide a module id from the Workshop (any subscribed item of the game is scanned):
        // - an id of a published MaxVolt mod comes only from its own Workshop item (the catalog maps id -> item);
        //   another item using that id (say "autosponsors" 9.9.9) is ignored, so it can't replace the real mod;
        // - any other id belongs to the first Workshop item that published it (lowest item number); later copies
        //   with the same id are ignored, so one author's module can't be replaced by another's either.
        // The local modules folder is the player's own manual install and is trusted as it is.
        static bool Allowed(ModuleManifest m)
        {
            if (m.Source != "workshop") return true;
            ulong item = WorkshopItem(m.Folder);
            var owner = Catalog.All.FirstOrDefault(e => string.Equals(e.Id, m.Id, StringComparison.OrdinalIgnoreCase));
            if (owner != null)
            {
                if (item == owner.WorkshopId) return true;
                L.LogWarning($"[module] ignored {m.Id} {m.Version} from Workshop item {item}: this id belongs to MaxVolt mod item {owner.WorkshopId}");
                return false;
            }
            ulong first = _workshopIds.TryGetValue(m.Id, out var f) ? f : item;
            if (item == first) return true;
            L.LogWarning($"[module] ignored {m.Id} {m.Version} from Workshop item {item}: the id is already used by Workshop item {first}");
            return false;
        }

        /// <summary>A published MaxVolt mod (its id is in the catalog). Anything else is shown as a mod by another author.</summary>
        internal static bool IsMaxVolt(ModuleManifest m) =>
            Catalog.All.Any(e => string.Equals(e.Id, m.Id, StringComparison.OrdinalIgnoreCase));

        static readonly Dictionary<string, ulong> _workshopIds = new(StringComparer.OrdinalIgnoreCase);

        internal static ulong WorkshopItem(string folder) => ulong.TryParse(Path.GetFileName(folder), out var id) ? id : 0;

        static void Scan(string root, string source, List<ModuleManifest> into)
        {
            try
            {
                if (!Directory.Exists(root)) return;
                foreach (var dir in Directory.GetDirectories(root))
                {
                    var file = Path.Combine(dir, "maxvolt.json");
                    if (!File.Exists(file)) continue;
                    try
                    {
                        var man = ParseManifest(File.ReadAllText(file));
                        man.Folder = dir; man.Source = source;
                        if (string.IsNullOrEmpty(man.Id) || string.IsNullOrEmpty(man.Dll)) continue;
                        into.Add(man);
                        if (source == "workshop")
                        {
                            ulong item = WorkshopItem(dir);
                            if (!_workshopIds.TryGetValue(man.Id, out var prev) || item < prev) _workshopIds[man.Id] = item;
                        }
                        L.LogInfo($"[module] found {man.Id} {man.Version} in {source}: {dir}");
                    }
                    catch (Exception e) { L.LogWarning($"[module] bad manifest {file}: {e.Message}"); }
                }
            }
            catch (Exception e) { L.LogWarning($"[module] cannot scan {root}: {e.Message}"); }
        }

        static ModuleManifest ParseManifest(string json)
        {
            using var doc = JsonDocument.Parse(json);
            var r = doc.RootElement;
            var m = new ModuleManifest
            {
                Id = r.GetProperty("id").GetString(),
                Dll = r.GetProperty("dll").GetString(),
                Version = r.TryGetProperty("version", out var v) ? v.GetString() : "0.0.0",
            };
            if (r.TryGetProperty("name", out var n)) foreach (var p in n.EnumerateObject()) m.Name[p.Name] = p.Value.GetString();
            if (r.TryGetProperty("description", out var d)) foreach (var p in d.EnumerateObject()) m.Description[p.Name] = p.Value.GetString();
            if (m.Name.Count == 0) m.Name["en"] = m.Id;
            return m;
        }

        static void LoadModule(ModuleManifest man)
        {
            // Load a copy, so Steam can update the Workshop files while the game is running.
            var src = Path.Combine(man.Folder, man.Dll);
            var cacheDir = Path.Combine(Paths.CachePath, "MaxVolt");
            Directory.CreateDirectory(cacheDir);
            var copy = Path.Combine(cacheDir, $"{Path.GetFileNameWithoutExtension(man.Dll)}-{man.Version}-{man.Source}.dll");
            try { File.Copy(src, copy, true); }
            catch (IOException e)
            {
                // the copy is held by another game process (a second start, or the previous one still closing):
                // the same file is fine to load; a different one gets a copy of its own for this process
                if (File.Exists(copy) && SameFile(src, copy)) L.LogInfo($"[module] {man.Id}: cached copy in use ({e.Message.Split('\n')[0]}), loading it as it is");
                else
                {
                    copy = Path.Combine(cacheDir, $"{Path.GetFileNameWithoutExtension(man.Dll)}-{man.Version}-{man.Source}-{Environment.ProcessId}.dll");
                    File.Copy(src, copy, true);
                }
            }
            var asm = Assembly.LoadFrom(copy);

            var type = asm.GetTypes().FirstOrDefault(t => typeof(IModule).IsAssignableFrom(t) && !t.IsAbstract)
                       ?? throw new Exception("no IModule class in " + man.Dll);
            var ctx = new ModuleContext
            {
                Manifest = man,
                Log = BepInEx.Logging.Logger.CreateLogSource(man.Name.Get("en")),
                Config = new ConfigFile(Path.Combine(Paths.ConfigPath, $"maxvolt.{man.Id}.cfg"), true),
                Harmony = new Harmony("maxvolt." + man.Id),
            };
            ctx.Enabled = HubConfig.Bind("Modules", man.Id, true, $"Turn {man.Name.Get("en")} on or off (also in the MaxVolt Mods panel).");
            ctx.Notifications = HubConfig.Bind("Notifications", man.Id, true, $"On-screen notifications from {man.Name.Get("en")} (also in the MaxVolt Mods panel).");
            var module = (IModule)Activator.CreateInstance(type);
            try { module.Load(ctx); }
            catch
            {
                // A module that failed half way (say, a game function it patches is gone after a game update) may have
                // patched some functions already. Take all its patches out, so a broken mod changes nothing in the game;
                // the other mods go on as usual. The panel lists it as "Failed to load" and a toast says so.
                try { ctx.Harmony.UnpatchSelf(); L.LogWarning($"[module] {man.Id}: its patches were removed"); }
                catch (Exception u) { L.LogError($"[module] {man.Id}: could not remove its patches: {u.Message}"); }
                throw;
            }
            Modules.Add((man, ctx, module));
            L.LogInfo($"[module] loaded {man.Id} {man.Version} from {man.Source}");
        }

        static bool SameFile(string a, string b)
        {
            try
            {
                var fa = new FileInfo(a); var fb = new FileInfo(b);
                if (fa.Length != fb.Length) return false;
                using var sa = new FileStream(a, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var sb = new FileStream(b, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var md5 = System.Security.Cryptography.MD5.Create();
                return md5.ComputeHash(sa).AsSpan().SequenceEqual(md5.ComputeHash(sb));
            }
            catch { return false; }
        }
    }

    // Hotkeys of all modules, read from IMGUI key events (IMGUI drawing is stripped in this game; events work).
    public class HubBehaviour : MonoBehaviour
    {
        public HubBehaviour(IntPtr ptr) : base(ptr) { }

        // Keys being held: Windows repeats KeyDown while a key is held (~30 per second), and each repeat used to run the
        // action again (a held F5 made a Rewind save every half second and pushed the older ones out).
        static readonly HashSet<KeyCode> Held = new();

        private void OnApplicationFocus(bool focus) { if (!focus) Held.Clear(); }

        private void OnGUI()
        {
            var e = Event.current;
            if (e == null || e.keyCode == KeyCode.None) return;
            if (e.type == EventType.KeyUp) { Held.Remove(e.keyCode); return; }
            if (e.type != EventType.KeyDown) return;
            if (!Held.Add(e.keyCode)) return;   // a repeat of a key that is still down
            foreach (var (_, ctx, _) in Hub.Modules)
            {
                if (!ctx.Enabled.Value) continue;
                foreach (var (key, action) in ctx.Hotkeys)
                {
                    if (key.Value != e.keyCode) continue;
                    e.Use();
                    try { action(); } catch (Exception ex) { ctx.Log.LogError(ex); }
                }
            }
        }

        private void Update()
        {
            try { Toasts.Tick(); } catch (Exception ex) { Hub.L.LogError("[toast] " + ex); }
            try { MenuItem.Tick(); } catch (Exception ex) { Hub.L.LogError("[ui] " + ex); }
        }
    }
}
