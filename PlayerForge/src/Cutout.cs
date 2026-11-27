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
    internal static class Cutout
    {
        const int Size = 320;
        static readonly object Gate = new();
        static object _session;
        static bool _failed;
        static string _dir;

        public static void Init(string moduleFolder)
        {
            _dir = Path.Combine(moduleFolder, "cutout");
            AppDomain.CurrentDomain.AssemblyResolve += (_, e) =>
            {
                if (new AssemblyName(e.Name).Name != "Microsoft.ML.OnnxRuntime") return null;
                var p = Path.Combine(_dir, "Microsoft.ML.OnnxRuntime.dll");
                if (!File.Exists(p)) return null;
                var asm = Assembly.Load(File.ReadAllBytes(p));
                try { NativeLibrary.SetDllImportResolver(asm, Resolve); } catch (Exception x) { Forge.L.LogWarning("cutout resolver: " + x.Message); }
                return asm;
            };
        }

        static IntPtr _native;
        static IntPtr Resolve(string name, Assembly asm, DllImportSearchPath? path)
        {
            if (name != "onnxruntime") return IntPtr.Zero;
            if (_native != IntPtr.Zero) return _native;
            var src = Path.Combine(_dir, "onnxruntime.dll");
            var cache = Path.Combine(BepInEx.Paths.CachePath, "MaxVolt");
            Directory.CreateDirectory(cache);
            var copy = Path.Combine(cache, "playerforge-onnxruntime-1.20.1.dll");
            if (!File.Exists(copy) || new FileInfo(copy).Length != new FileInfo(src).Length) File.Copy(src, copy, true);
            _native = NativeLibrary.Load(copy);
            return _native;
        }

        public static bool Available => !_failed && _dir != null && File.Exists(Path.Combine(_dir, "u2netp.onnx"));

        public static float[] Run(byte[] rgba, int w, int h)
        {
            if (!Available) return null;
            try
            {
                float[] m;
                lock (Gate) m = Infer(rgba, w, h);
                if (m == null) return null;
                KeepMainShape(m);
                return Upscale(m, w, h);
            }
            catch (Exception e)
            {
                _failed = true;
                Forge.L.LogWarning("background removal unavailable, using soft edges: " + e.GetBaseException().Message);
                return null;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static float[] Infer(byte[] rgba, int w, int h)
        {
            var session = (Microsoft.ML.OnnxRuntime.InferenceSession)_session;
            if (session == null)
            {
                try { Microsoft.ML.OnnxRuntime.OrtEnv.Instance().DisableTelemetryEvents(); } catch { }
                var opt = new Microsoft.ML.OnnxRuntime.SessionOptions { IntraOpNumThreads = Math.Max(1, Math.Min(4, Environment.ProcessorCount / 2)) };
                session = new Microsoft.ML.OnnxRuntime.InferenceSession(File.ReadAllBytes(Path.Combine(_dir, "u2netp.onnx")), opt);
                _session = session;
            }

            var x = new float[3 * Size * Size];
            float max = 1e-6f;
            for (int y = 0; y < Size; y++)
            for (int xx = 0; xx < Size; xx++)
            {
                float sx = (xx + 0.5f) * w / Size - 0.5f, sy = (y + 0.5f) * h / Size - 0.5f;
                int x0 = Clamp((int)Math.Floor(sx), 0, w - 1), y0 = Clamp((int)Math.Floor(sy), 0, h - 1);
                int x1 = Math.Min(x0 + 1, w - 1), y1 = Math.Min(y0 + 1, h - 1);
                float fx = Math.Clamp(sx - x0, 0, 1), fy = Math.Clamp(sy - y0, 0, 1);
                for (int c = 0; c < 3; c++)
                {
                    float a = Px(rgba, w, h, x0, y0, c), b = Px(rgba, w, h, x1, y0, c), cc = Px(rgba, w, h, x0, y1, c), d = Px(rgba, w, h, x1, y1, c);
                    float v = (a * (1 - fx) + b * fx) * (1 - fy) + (cc * (1 - fx) + d * fx) * fy;
                    x[c * Size * Size + y * Size + xx] = v;
                    if (v > max) max = v;
                }
            }
            float[] mean = { 0.485f, 0.456f, 0.406f }, std = { 0.229f, 0.224f, 0.225f };
            for (int c = 0; c < 3; c++)
                for (int i = 0; i < Size * Size; i++)
                    x[c * Size * Size + i] = (x[c * Size * Size + i] / max - mean[c]) / std[c];

            var input = new Microsoft.ML.OnnxRuntime.Tensors.DenseTensor<float>(x, new[] { 1, 3, Size, Size });
            var name = session.InputMetadata.Keys.GetEnumerator(); name.MoveNext();
            using var res = session.Run(new[] { Microsoft.ML.OnnxRuntime.NamedOnnxValue.CreateFromTensor(name.Current, input) });
            Microsoft.ML.OnnxRuntime.Tensors.Tensor<float> outT = null;
            foreach (var r in res) { outT = r.AsTensor<float>(); break; }
            var m = new float[Size * Size];
            float lo = float.MaxValue, hi = float.MinValue;
            for (int i = 0; i < m.Length; i++) { m[i] = outT.GetValue(i); lo = Math.Min(lo, m[i]); hi = Math.Max(hi, m[i]); }
            if (hi - lo < 1e-4f) return null;
            for (int i = 0; i < m.Length; i++) m[i] = (m[i] - lo) / (hi - lo);
            return m;
        }

        static float Px(byte[] rgba, int w, int h, int x, int y, int c) => rgba[((h - 1 - y) * w + x) * 4 + c] / 255f;
        static int Clamp(int v, int a, int b) => v < a ? a : v > b ? b : v;

        static void KeepMainShape(float[] m)
        {
            var label = new int[m.Length];
            int best = 0, bestSize = 0, next = 0;
            var stack = new Stack<int>();
            for (int i = 0; i < m.Length; i++)
            {
                if (m[i] < 0.5f || label[i] != 0) continue;
                next++; int size = 0;
                stack.Push(i); label[i] = next;
                while (stack.Count > 0)
                {
                    int p = stack.Pop(); size++;
                    int px = p % Size, py = p / Size;
                    void Try(int q) { if (m[q] >= 0.5f && label[q] == 0) { label[q] = next; stack.Push(q); } }
                    if (px > 0) Try(p - 1);
                    if (px < Size - 1) Try(p + 1);
                    if (py > 0) Try(p - Size);
                    if (py < Size - 1) Try(p + Size);
                }
                if (size > bestSize) { bestSize = size; best = next; }
            }
            if (best == 0) return;
            var near = new bool[m.Length];
            for (int i = 0; i < m.Length; i++)
            {
                if (label[i] != best) continue;
                int px = i % Size, py = i / Size;
                for (int dy = -3; dy <= 3; dy++)
                for (int dx = -3; dx <= 3; dx++)
                {
                    int qx = px + dx, qy = py + dy;
                    if (qx >= 0 && qy >= 0 && qx < Size && qy < Size) near[qy * Size + qx] = true;
                }
            }
            for (int i = 0; i < m.Length; i++) if (!near[i] || (label[i] != 0 && label[i] != best)) m[i] = 0;
        }

        static float[] Upscale(float[] m, int w, int h)
        {
            var a = new float[w * h];
            for (int y = 0; y < h; y++)
            {
                float sy = (y + 0.5f) * Size / h - 0.5f;
                int y0 = Clamp((int)Math.Floor(sy), 0, Size - 1), y1 = Math.Min(y0 + 1, Size - 1);
                float fy = Math.Clamp(sy - y0, 0, 1);
                int row = (h - 1 - y) * w;
                for (int x = 0; x < w; x++)
                {
                    float sx = (x + 0.5f) * Size / w - 0.5f;
                    int x0 = Clamp((int)Math.Floor(sx), 0, Size - 1), y1b = Math.Min(x0 + 1, Size - 1);
                    float fx = Math.Clamp(sx - x0, 0, 1);
                    float v = (m[y0 * Size + x0] * (1 - fx) + m[y0 * Size + y1b] * fx) * (1 - fy) + (m[y1 * Size + x0] * (1 - fx) + m[y1 * Size + y1b] * fx) * fy;
                    a[row + x] = Math.Clamp((v - 0.15f) / 0.7f, 0, 1);
                }
            }
            return a;
        }
    }
}
