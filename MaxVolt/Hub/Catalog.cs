using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace MaxVolt
{
    // Published MaxVolt mods, so the panel can offer the ones a player doesn't have yet.
    // The list is read from catalog.json (made by tools/make_catalog.py) found next to the hub DLL or in the hub's
    // Workshop folder; the newest one wins, and the compiled-in list (Catalog.Builtin.cs) is the fallback.
    // So a new mod reaches every hub user with a content-only update of the hub item, no new hub DLL.
    internal static partial class Catalog
    {
        internal sealed record Entry(string Id, ulong WorkshopId, L10n Name, L10n Description, string Image = null);   // Image: full path of a small cover, if shipped

        static Entry[] _all;
        internal static Entry[] All => _all ??= Load();

        static Entry[] Load()
        {
            long bestVersion = BuiltinVersion;
            Entry[] best = Builtin;
            string from = "built-in";
            foreach (var file in Candidates())
            {
                try
                {
                    if (!File.Exists(file)) continue;
                    var (version, entries) = Parse(File.ReadAllText(file), Path.GetDirectoryName(file));
                    if (version > bestVersion && entries.Length > 0) { bestVersion = version; best = entries; from = file; }
                }
                catch (Exception e) { Hub.L?.LogWarning($"[catalog] unreadable {file}: {e.Message}"); }
            }
            Hub.L?.LogInfo($"[catalog] {best.Length} mod(s), version {bestVersion}, from {from}");
            return best;
        }

        // Cover of a mod: the one named in catalog.json, else covers\<id>.png next to any catalog location (built-in list)
        internal static string Cover(Entry e)
        {
            if (e.Image != null && File.Exists(e.Image)) return e.Image;
            foreach (var c in Candidates())
            {
                var f = Path.Combine(Path.GetDirectoryName(c), "covers", e.Id + ".png");
                if (File.Exists(f)) return f;
            }
            return null;
        }

        static IEnumerable<string> Candidates()
        {
            string here = null;
            try { here = Path.GetDirectoryName(typeof(Catalog).Assembly.Location); } catch { }
            if (!string.IsNullOrEmpty(here)) yield return Path.Combine(here, "catalog.json");          // plugins\MaxVolt (launcher / Nexus)
            string[] dirs = Array.Empty<string>();
            try { if (Directory.Exists(Hub.WorkshopDir)) dirs = Directory.GetDirectories(Hub.WorkshopDir); } catch { }
            // only the hub's own Workshop item: the catalog says which Workshop item owns each MaxVolt mod id, so a
            // catalog.json shipped in somebody else's item must never count
            foreach (var d in dirs)
                if (string.Equals(Path.GetFileName(d), Hub.HubWorkshopId.ToString(), StringComparison.Ordinal))
                    yield return Path.Combine(d, "hub", "catalog.json");
        }

        internal static (long version, Entry[] entries) Parse(string json, string baseDir = null)
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            long version = root.TryGetProperty("version", out var v) && v.TryGetInt64(out var n) ? n : 0;
            var list = new List<Entry>();
            foreach (var m in root.GetProperty("mods").EnumerateArray())
            {
                var id = m.GetProperty("id").GetString();
                var wid = m.GetProperty("workshopId");
                ulong workshopId = wid.ValueKind == JsonValueKind.Number ? wid.GetUInt64() : ulong.Parse(wid.GetString());
                if (string.IsNullOrEmpty(id) || workshopId == 0) continue;
                string image = null;
                if (baseDir != null && m.TryGetProperty("image", out var im) && im.ValueKind == JsonValueKind.String)
                {
                    var full = Path.GetFullPath(Path.Combine(baseDir, im.GetString()));
                    if (full.StartsWith(Path.GetFullPath(baseDir), StringComparison.OrdinalIgnoreCase)) image = full;   // stay inside the hub folder
                }
                list.Add(new Entry(id, workshopId, Texts(m, "name", id), Texts(m, "description", ""), image));
            }
            return (version, list.ToArray());
        }

        static L10n Texts(JsonElement m, string prop, string fallback)
        {
            var t = new L10n();
            if (m.TryGetProperty(prop, out var o) && o.ValueKind == JsonValueKind.Object)
                foreach (var p in o.EnumerateObject()) t[p.Name] = p.Value.GetString();
            if (!t.ContainsKey("en")) t["en"] = fallback;
            return t;
        }
    }
}
