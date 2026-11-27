using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;

namespace MaxVolt
{
    /// <summary>A MaxVolt mod. The hub finds it (Workshop or BepInEx\plugins\MaxVolt\modules), creates it and calls Load once.</summary>
    public interface IModule
    {
        void Load(ModuleContext ctx);
    }

    /// <summary>Text in several languages: keys are the hub language codes (en, uk, ru, fr, de, es, pl, pt, zh, sv, tr).</summary>
    public sealed class L10n : Dictionary<string, string>
    {
        public string Get(string lang) =>
            TryGetValue(lang, out var s) && !string.IsNullOrEmpty(s) ? s : TryGetValue("en", out var e) ? e : "";
        public override string ToString() => Get(Hub.Lang);
    }

    public abstract class Setting
    {
        public string Key;
        public L10n Label, Hint;
        public ConfigEntryBase Entry;
    }

    public sealed class BoolSetting : Setting
    {
        public ConfigEntry<bool> Value => (ConfigEntry<bool>)Entry;
    }

    /// <summary>A value picked from a short list (hub 1.1.0+). The panel cycles through Options on click.</summary>
    public sealed class ChoiceSetting : Setting
    {
        public int[] Options;
        public ConfigEntry<int> Value => (ConfigEntry<int>)Entry;
    }

    public sealed class ModuleManifest
    {
        public string Id, Dll, Version, Folder, Source;
        public L10n Name = new(), Description = new();
        public Version ParsedVersion => System.Version.TryParse(Version, out var v) ? v : new Version(0, 0);
    }

    public sealed class ModuleContext
    {
        internal readonly List<Setting> Settings = new();
        internal readonly List<(ConfigEntry<KeyCode> key, Action action)> Hotkeys = new();

        public ModuleManifest Manifest { get; internal set; }
        public string Id => Manifest.Id;
        public string Name => Manifest.Name.Get(Hub.Lang);
        public ManualLogSource Log { get; internal set; }
        /// <summary>BepInEx\config\maxvolt.&lt;id&gt;.cfg</summary>
        public ConfigFile Config { get; internal set; }
        /// <summary>The on/off switch from the MaxVolt Mods panel. Check it in every hook.</summary>
        public ConfigEntry<bool> Enabled { get; internal set; }
        public HarmonyLib.Harmony Harmony { get; internal set; }
        public string Lang => Hub.Lang;

        /// <summary>The player's "Notifications" switch for this mod in the MaxVolt Mods panel (hub 1.3.0+).</summary>
        public ConfigEntry<bool> Notifications { get; internal set; }

        public void Toast(string text)
        {
            if (Notifications != null && !Notifications.Value) { Log?.LogInfo("[toast muted] " + text); return; }
            Toasts.Show(Name, text);
        }

        /// <summary>A switch shown in the MaxVolt Mods panel and stored in the module's config file.</summary>
        public ConfigEntry<bool> Toggle(string key, bool def, L10n label, L10n hint = null)
        {
            var e = Config.Bind("Settings", key, def, (hint ?? label).Get("en"));
            Settings.Add(new BoolSetting { Key = key, Label = label, Hint = hint, Entry = e });
            return e;
        }

        /// <summary>A number picked from a short list, shown in the MaxVolt Mods panel (hub 1.1.0+).</summary>
        public ConfigEntry<int> Choice(string key, int def, int[] options, L10n label, L10n hint = null)
        {
            var e = Config.Bind("Settings", key, def, (hint ?? label).Get("en") + " (" + string.Join(", ", options) + ")");
            if (Array.IndexOf(options, e.Value) < 0) e.Value = def;
            Settings.Add(new ChoiceSetting { Key = key, Label = label, Hint = hint, Entry = e, Options = options });
            return e;
        }

        /// <summary>A key that runs an action while the module is enabled (config file only, not shown in the panel).</summary>
        public ConfigEntry<KeyCode> Hotkey(string key, KeyCode def, string description, Action action)
        {
            var e = Config.Bind("Keys", key, def, description);
            Hotkeys.Add((e, action));
            return e;
        }
    }
}
