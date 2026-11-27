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
    internal static class PhotoFit
    {
        static float _next;
        static readonly Dictionary<IntPtr, int> Tries = new();

        public static void Tick()
        {
            if (Time.realtimeSinceStartup < _next) return;
            _next = Time.realtimeSinceStartup + 1f;
            if (Forge.State != GameState.Simulating) return;
            if (Tries.Count > 2000) Tries.Clear();
            foreach (var il in UnityEngine.Object.FindObjectsOfType<ImageLoader>())
            {
                try
                {
                    if (il == null || il._type != ImageLoaderType.PLAYER || string.IsNullOrEmpty(il._lastId)) continue;
                    var rt = il.GetComponent<RectTransform>();
                    if (rt == null || Mathf.Abs(rt.localScale.x - 1f) > 0.001f) continue;
                    Tries.TryGetValue(il.Pointer, out int n);
                    if (n >= 4) continue;
                    var p = Forge.Get(il._lastId);
                    if (p == null || p.PhotoKey == null || !p.PhotoKey.StartsWith("mvcp_")) continue;
                    Tries[il.Pointer] = n + 1;
                    il.Init(il._lastId, ImageLoaderType.PLAYER, true);
                    il.DetectFaceAndMove();
                }
                catch (Exception e) { Forge.L.LogWarning("photo fit: " + e.Message); }
            }
        }
    }
}
