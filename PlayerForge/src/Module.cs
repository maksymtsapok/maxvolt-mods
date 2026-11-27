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
    public sealed class PlayerForgeModule : IModule
    {
        public void Load(ModuleContext ctx)
        {
            Module.Ctx = ctx;
            Forge.L = ctx.Log;
            Cutout.Init(ctx.Manifest.Folder);
            Module.ShowButton = ctx.Toggle("TopBarButton", true, Loc.SetButton);
            ctx.Hotkey("Window", KeyCode.F7, "Open or close the Player Forge window.", Window.Toggle);
#if DEVDUMP
            ctx.Hotkey("DevDump", KeyCode.F11, "DEV: write the career's top players to BepInEx\\PlayerForge_top.csv.", DevDump.Run);
#endif
            Il2CppInterop.Runtime.Injection.ClassInjector.RegisterTypeInIl2Cpp<ForgeRunner>();
            var go = new GameObject("MaxVoltPlayerForge");
            UnityEngine.Object.DontDestroyOnLoad(go);
            go.hideFlags = HideFlags.HideAndDontSave;
            go.AddComponent<ForgeRunner>();
            ctx.Log.LogInfo("Player Forge 1.1.0 ready");
        }
    }

    internal static class Module
    {
        internal static ModuleContext Ctx;
        internal static ConfigEntry<bool> ShowButton;
        internal static void Toast(string text) => Ctx.Toast(text);
    }

    public class ForgeRunner : MonoBehaviour
    {
        public ForgeRunner(IntPtr p) : base(p) { }
        GameState _last = GameState.Intro;

        void Update()
        {
            try
            {
                Photo.Tick();
                PhotoFit.Tick();
                Window.TickBarButton();
                var st = Forge.State;
                if (st != _last)
                {
                    _last = st;
                    if (st != GameState.Managing && Window.Open) Window.Close();
                    if (st != GameState.Managing && st != GameState.Simulating) Window.ResetCareerState();   // another career may load next
                }
            }
            catch (Exception e) { Forge.L.LogError(e); }
        }
    }
}
