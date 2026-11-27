using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using BepInEx.Configuration;
using BepInEx.Logging;
using MaxVolt;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlayerForge
{
    internal static class Registry
    {
        sealed class Entry { public string Id { get; set; } public string PhotoUrl { get; set; } }

        static string PathFor(string slot) => System.IO.Path.Combine(BackupStorage.GetSlotPath(slot), "Backups", "playerforge.json");

        static List<Entry> Load(string slot)
        {
            try { var f = PathFor(slot); if (File.Exists(f)) return JsonSerializer.Deserialize<List<Entry>>(File.ReadAllText(f)) ?? new(); }
            catch (Exception e) { Forge.L.LogWarning("registry unreadable: " + e.Message); }
            return new List<Entry>();
        }

        static void Save(string slot, List<Entry> list)
        {
            try
            {
                var f = PathFor(slot);
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(f));
                File.WriteAllText(f, JsonSerializer.Serialize(list));
            }
            catch (Exception e) { Forge.L.LogWarning("registry not saved: " + e.Message); }
        }

        public static void Add(string slot, string id, string photoUrl)
        {
            var list = Load(slot);
            list.RemoveAll(e => e.Id == id);
            list.Add(new Entry { Id = id, PhotoUrl = photoUrl });
            Save(slot, list);
        }

        public static List<(DataPlayer player, string photoUrl)> Players(string slot)
        {
            var res = new List<(DataPlayer, string)>();
            foreach (var e in Load(slot))
            {
                var p = Forge.Get(e.Id);
                if (p != null) res.Add((p, e.PhotoUrl));
            }
            return res;
        }
    }
}
