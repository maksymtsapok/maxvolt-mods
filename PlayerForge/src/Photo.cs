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
    internal static class Photo
    {
        const int MaxSide = 512;
        const long MaxDownload = 8L * 1024 * 1024;
        static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
        static readonly ConcurrentQueue<Action> MainThread = new();

        static Photo() { try { Http.DefaultRequestHeaders.UserAgent.ParseAdd("PlayerForge/1.1"); } catch { } }

        public static void Tick() { while (MainThread.TryDequeue(out var a)) { try { a(); } catch (Exception e) { Forge.L.LogError(e); } } }

        public static void Pick(Action<Texture2D> done)
        {
            try
            {
                TextureStorage.PickImage((Il2CppSystem.Action<Texture2D, string>)(Action<Texture2D, string>)((tex, path) =>
                {
                    try { done(tex == null ? null : Shrink(tex)); } catch (Exception e) { Forge.L.LogError(e); done(null); }
                }));
            }
            catch (Exception e) { Forge.L.LogError("image picker: " + e); done(null); }
        }

        public static void Download(string url, Action<Texture2D, string> done)
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
            { done(null, "not a link"); return; }
            Task.Run(async () =>
            {
                byte[] bytes = null; string err = null;
                try
                {
                    (bytes, err) = await Fetch(uri);
                    if (bytes != null && !LooksLikeImage(bytes))
                    {
                        var page = Encoding.UTF8.GetString(bytes, 0, Math.Min(bytes.Length, 400_000));
                        var img = FindPageImage(page, uri);
                        bytes = null;
                        if (img == null) err = "no picture on that page";
                        else { Forge.L.LogInfo($"photo page {uri} -> {img}"); (bytes, err) = await Fetch(img); }
                    }
                }
                catch (Exception e) { err = e.GetBaseException().Message; }
                MainThread.Enqueue(() =>
                {
                    if (bytes == null) { done(null, err ?? "no data"); return; }
                    var tex = new Texture2D(2, 2);
                    if (!ImageConversion.LoadImage(tex, bytes) || tex.width < 16 || tex.height < 16) { UnityEngine.Object.Destroy(tex); done(null, "not a PNG or JPG picture"); return; }
                    done(Shrink(tex), null);
                });
            });
        }

        static async Task<(byte[], string)> Fetch(Uri uri)
        {
            using var resp = await Http.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead);
            if (!resp.IsSuccessStatusCode) return (null, "HTTP " + (int)resp.StatusCode);
            if (resp.Content.Headers.ContentLength > MaxDownload) return (null, "picture too big");
            var b = await resp.Content.ReadAsByteArrayAsync();
            if (b.Length > MaxDownload) return (null, "picture too big");
            return (b, null);
        }

        static bool LooksLikeImage(byte[] b) =>
            b.Length > 8 && ((b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47) || (b[0] == 0xFF && b[1] == 0xD8));

        static Uri FindPageImage(string html, Uri baseUri)
        {
            foreach (var prop in new[] { "og:image", "twitter:image", "og:image:url" })
            {
                var m = System.Text.RegularExpressions.Regex.Match(html,
                    "<meta[^>]+(?:property|name)=[\"']" + System.Text.RegularExpressions.Regex.Escape(prop) + "[\"'][^>]*content=[\"']([^\"']+)[\"']|<meta[^>]+content=[\"']([^\"']+)[\"'][^>]*(?:property|name)=[\"']" + System.Text.RegularExpressions.Regex.Escape(prop) + "[\"']",
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                if (!m.Success) continue;
                var v = System.Net.WebUtility.HtmlDecode(m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value);
                if (Uri.TryCreate(baseUri, v, out var u) && (u.Scheme == Uri.UriSchemeHttps || u.Scheme == Uri.UriSchemeHttp)) return u;
            }
            return null;
        }

        public static void Prepare(Texture2D src, bool removeBackground, Action<Texture2D> done)
        {
            Texture2D small;
            byte[] px; int w, h;
            try
            {
                small = Shrink(src);
                w = small.width; h = small.height;
                var cols = small.GetPixels32();
                px = new byte[w * h * 4];
                for (int i = 0; i < w * h; i++) { var c = cols[i]; px[i * 4] = c.r; px[i * 4 + 1] = c.g; px[i * 4 + 2] = c.b; px[i * 4 + 3] = c.a; }
                if (small != src) UnityEngine.Object.Destroy(small);   // Shrink returns src itself for small pictures
            }
            catch (Exception e) { Forge.L.LogError("photo: " + e); done(src); return; }

            int clear = 0;
            for (int i = 3; i < px.Length; i += 4) if (px[i] < 200) clear++;
            bool hasAlpha = clear > w * h / 20;

            Task.Run(() =>
            {
                float[] mask = null;
                if (hasAlpha) { mask = new float[w * h]; for (int i = 0; i < mask.Length; i++) mask[i] = px[i * 4 + 3] / 255f; }
                else if (removeBackground) mask = Cutout.Run(px, w, h);
                byte[] outPx = null; int side = 0;
                try { (outPx, side) = Compose(px, w, h, mask); } catch (Exception e) { Forge.L.LogError("photo compose: " + e); }
                MainThread.Enqueue(() =>
                {
                    if (outPx == null) { done(src); return; }
                    var arr = new Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<Color32>(side * side);
                    for (int i = 0; i < side * side; i++) arr[i] = new Color32(outPx[i * 4], outPx[i * 4 + 1], outPx[i * 4 + 2], outPx[i * 4 + 3]);
                    var tex = new Texture2D(side, side, TextureFormat.RGBA32, false);
                    tex.SetPixels32(arr);
                    tex.Apply();
                    done(tex);
                });
            });
        }

        static (byte[], int) Compose(byte[] px, int w, int h, float[] mask)
        {
            int min = Math.Min(w, h), side, left, top;
            bool cut = mask != null;
            int bx0 = w, bx1 = -1, byTop = h, byBot = -1;
            if (cut)
                for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    if (mask[y * w + x] < 0.5f) continue;
                    int t = h - 1 - y;
                    if (x < bx0) bx0 = x; if (x > bx1) bx1 = x;
                    if (t < byTop) byTop = t; if (t > byBot) byBot = t;
                }
            // the shape must be a real subject (at least 1/5 of the picture each way); on a landscape the model grabs
            // a scrap of cloud and the crop became a blurry 69 px square - such pictures get the soft oval instead
            if (cut && bx1 - bx0 > w / 5 && byBot - byTop > h / 5)
            {
                side = Math.Clamp((int)((bx1 - bx0) * 1.08f), Math.Max(16, min * 3 / 10), min);
                top = Math.Clamp(byTop - side * 6 / 100, 0, h - side);
                left = Math.Clamp((bx0 + bx1 - side) / 2, 0, w - side);
            }
            else { cut = false; side = min; top = (h - side) / 5; left = (w - side) / 2; }   // nothing found: soft oval, faces sit in the upper part

            var res = new byte[side * side * 4];
            float cx = side / 2f, cy = side / 2f, rx = side * 0.49f, ry = side * 0.49f;
            for (int dy = 0; dy < side; dy++)
            {
                int srcY = h - 1 - (top + dy);
                for (int dx = 0; dx < side; dx++)
                {
                    int srcX = left + dx;
                    int si = (srcY * w + srcX) * 4;
                    int di = ((side - 1 - dy) * side + dx) * 4;
                    res[di] = px[si]; res[di + 1] = px[si + 1]; res[di + 2] = px[si + 2];
                    float alpha = cut ? mask[srcY * w + srcX] : 1f;
                    if (!cut)
                    {
                        // soft oval, a bit higher than the centre (as in 1.0.1)
                        float ox = (dx + 0.5f) / side - 0.5f, oy = (dy + 0.5f) / side - 0.47f;
                        float r = (float)Math.Sqrt(ox * ox / (0.47f * 0.47f) + oy * oy / (0.5f * 0.5f));
                        alpha = Math.Clamp((1f - r) / 0.18f, 0, 1);
                    }
                    res[di + 3] = (byte)Math.Clamp((int)Math.Round(alpha * px[si + 3]), 0, 255);
                }
            }
            return (res, side);
        }

        public static Texture2D Shrink(Texture2D src)
        {
            if (src == null) return null;
            int w = src.width, h = src.height;
            if (w <= MaxSide && h <= MaxSide) return src;
            int max = Math.Max(w, h);
            int nw = Math.Max(16, w * MaxSide / max), nh = Math.Max(16, h * MaxSide / max);
            var rt = RenderTexture.GetTemporary(nw, nh, 0, RenderTextureFormat.ARGB32);
            var prev = RenderTexture.active;
            Graphics.Blit(src, rt);
            RenderTexture.active = rt;
            var dst = new Texture2D(nw, nh, TextureFormat.RGBA32, false);
            dst.ReadPixels(new Rect(0, 0, nw, nh), 0, 0);
            dst.Apply();
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            return dst;
        }
    }
}
