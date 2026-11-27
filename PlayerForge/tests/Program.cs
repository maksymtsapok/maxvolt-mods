// Player Forge offline tests. Calls the real mod DLL through reflection, no game needed.
// dotnet run -c Release [-- --no-net] [-- --no-cutout]
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;

static class Program
{
    static readonly string GameDir = @"C:\Program Files (x86)\Steam\steamapps\common\Esports Manager 2026";
    static readonly string Root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..\.."));   // PlayerForge folder
    static int _pass, _fail, _skip;
    static readonly List<string> Failures = new();

    static void Check(bool ok, string name, string detail = "")
    {
        if (ok) _pass++; else { _fail++; Failures.Add(name + (detail.Length > 0 ? " -> " + detail : "")); }
    }
    static void Skip(string name, string why) { _skip++; Console.WriteLine($"  SKIP {name}: {why}"); }

    static int Main(string[] args)
    {
        AppDomain.CurrentDomain.AssemblyResolve += (_, e) =>
        {
            var n = new AssemblyName(e.Name).Name + ".dll";
            foreach (var d in new[] { Path.Combine(GameDir, @"BepInEx\core"), Path.Combine(GameDir, @"BepInEx\interop") })
                if (File.Exists(Path.Combine(d, n))) return Assembly.LoadFrom(Path.Combine(d, n));
            return null;
        };
        Console.OutputEncoding = Encoding.UTF8;
        var asm = typeof(PlayerForge.PlayerForgeModule).Assembly;
        Console.WriteLine($"Player Forge under test: {asm.Location} ({asm.GetName().Version})");
        // Forge.L is used by warnings inside the code under test
        asm.GetType("PlayerForge.Forge").GetField("L", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)
            .SetValue(null, new BepInEx.Logging.ManualLogSource("tests"));

        Run("Card round trip", () => CardRoundTrip(asm));
        Run("Card parsing", () => CardParsing(asm));
        Run("Codes 1.0.1 <-> 1.1.0", () => CrossVersion(asm));
        Run("Birth date input", () => Dates(asm));
        Run("Image signature", () => Signatures(asm));
        Run("Photo page links", () => PageImage(asm));
        Run("Photo composition", () => Compose(asm));
        if (!args.Contains("--no-net")) Run("Photo links (network)", () => Network(asm).GetAwaiter().GetResult());
        if (!args.Contains("--no-cutout")) Run("Background removal on testdata", () => CutoutSheet(asm));

        Console.WriteLine();
        Console.WriteLine($"PASS {_pass}   FAIL {_fail}   SKIP {_skip}");
        // one line per kind of failure with its count and the first example
        foreach (var g in Failures.GroupBy(f => System.Text.RegularExpressions.Regex.Replace(f.Split(" -> ")[0], @"\(\d+ bytes\)", "")))
            Console.WriteLine($"  FAIL x{g.Count()}  {g.First()}");
        return _fail == 0 ? 0 : 1;
    }

    static void Run(string name, Action a)
    {
        int f0 = _fail, p0 = _pass;
        try { a(); } catch (Exception e) { Check(false, name + " crashed", e.GetBaseException().ToString().Split('\n')[0]); }
        Console.WriteLine($"{name}: {_pass - p0} ok, {_fail - f0} failed");
    }

    // ---------- reflection helpers ----------
    const BindingFlags All = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    static object Get(object o, string f) => o.GetType().GetField(f, All).GetValue(o);
    static void Set(object o, string f, object v) => o.GetType().GetField(f, All).SetValue(o, v);
    static object Call(Type t, string m, object target, params object[] a) => t.GetMethod(m, All).Invoke(target, a);
    static object NewCard(Assembly asm) => Activator.CreateInstance(asm.GetType("PlayerForge.Card"), true);
    static object Parse(Assembly asm, string text, out string err)
    {
        var args = new object[] { text, null };
        var c = asm.GetType("PlayerForge.Card").GetMethod("Parse", All).Invoke(null, args);
        err = (string)args[1];
        return c;
    }
    static string Encode(object card) => (string)Call(card.GetType(), "Encode", card);

    // ---------- tests ----------
    static readonly string[] Pools =
    {
        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_-.",
        "абвгґдеєжзиіїйклмнопрстуфхцчшщьюяАБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ",
        "张伟王芳李娜刘洋陈静杨帆黄磊赵敏",
        "äöüßéèçñøåłśżźćąę",
        "😀🔥🎯⭐",
    };
    static string RandomText(Random r, int maxChars)
    {
        int n = r.Next(0, maxChars + 1);
        var sb = new StringBuilder();
        for (int i = 0; i < n; i++)
        {
            var pool = Pools[r.Next(Pools.Length)];
            var e = System.Globalization.StringInfo.GetTextElementEnumerator(pool);
            var els = new List<string>(); while (e.MoveNext()) els.Add((string)e.Current);
            sb.Append(els[r.Next(els.Count)]);
        }
        return sb.ToString();
    }

    static object RandomCard(Assembly asm, Random r, int maxChars)
    {
        var c = NewCard(asm);
        Set(c, "Nick", RandomText(r, maxChars).Trim() is var n && n.Length > 0 ? n : "x");
        Set(c, "Name", RandomText(r, maxChars)); Set(c, "Surname", RandomText(r, maxChars)); Set(c, "Country", RandomText(r, 12));
        var y = r.Next(1950, 2015); var m = r.Next(1, 13);
        Set(c, "Birth", new DateTime(y, m, r.Next(1, DateTime.DaysInMonth(y, m) + 1)));
        Set(c, "Male", r.Next(2) == 0); Set(c, "Igl", r.Next(2) == 0);
        Set(c, "MainRole", r.Next(1, 3)); Set(c, "SecondRole", r.Next(0, 4));
        Set(c, "Potential", (float)Math.Round(r.NextDouble(), 3));
        var vals = (float[])Get(c, "Values");
        for (int i = 0; i < vals.Length; i++) vals[i] = (float)Math.Round(1 + r.NextDouble() * 19, 1);
        return c;
    }

    static void CardRoundTrip(Assembly asm)
    {
        var r = new Random(26);
        for (int k = 0; k < 2000; k++)
        {
            var c = RandomCard(asm, r, k < 1500 ? 20 : 40);
            var code = Encode(c);
            Check(code.StartsWith("EM26P1-") && code.Skip(7).All(ch => ch < 128 && (char.IsLetterOrDigit(ch) || ch == '-' || ch == '_')), "code charset", code);
            var back = Parse(asm, code, out var err);
            if (back == null) { Check(false, "parse own code", err + " " + code); continue; }
            foreach (var f in new[] { "Nick", "Name", "Surname", "Country" })
            {
                var a = (string)Get(c, f); var b = (string)Get(back, f);
                int bytes = Encoding.UTF8.GetByteCount(a ?? "");
                if (bytes <= 60) Check(a == b, $"{f} exact", $"'{a}' -> '{b}'");
                else Check(!b.Contains('\uFFFD') && a.StartsWith(b) && Encoding.UTF8.GetByteCount(b) <= 60, $"{f} long text cut cleanly ({bytes} bytes)", $"'{a}' -> '{b}'");
            }
            Check((DateTime)Get(c, "Birth") == (DateTime)Get(back, "Birth"), "birth", $"{Get(c, "Birth")} -> {Get(back, "Birth")}");
            foreach (var f in new[] { "Male", "Igl", "MainRole", "SecondRole" }) Check(Get(c, f).Equals(Get(back, f)), f);
            Check(Math.Abs((float)Get(c, "Potential") - (float)Get(back, "Potential")) <= 0.0026f, "potential");
            var v1 = (float[])Get(c, "Values"); var v2 = (float[])Get(back, "Values");
            Check(v1.Zip(v2).All(p => Math.Abs(p.First - p.Second) < 0.051f), "attribute values");
            if (k % 7 == 0)
            {
                Set(c, "PhotoUrl", "https://i.imgur.com/abc" + k + ".png");
                var share = (string)Call(c.GetType(), "Share", c);
                var b2 = Parse(asm, share, out _);
                Check(b2 != null && (string)Get(b2, "PhotoUrl") == "https://i.imgur.com/abc" + k + ".png", "photo link travels with the code");
            }
        }
    }

    static void CardParsing(Assembly asm)
    {
        var c = RandomCard(asm, new Random(1), 10); Set(c, "Nick", "s1mple");
        var code = Encode(c);
        foreach (var (text, label) in new[]
        {
            ($"  {code}  ", "spaces around"),
            ($"Check my player:\n{code}\nhave fun", "inside a post"),
            ($"{code}! nice", "followed by punctuation"),
            ($"{code}\r\nhttps://example.com/p.jpg", "photo on the next line"),
            ($"{code}Привіт", "followed by a Cyrillic word without space"),
            ($"{code}，很好", "followed by Chinese punctuation"),
        })
        {
            var p = Parse(asm, text, out var err);
            Check(p != null && (string)Get(p, "Nick") == "s1mple", "parse: " + label, err ?? "");
        }
        var withPhoto = Parse(asm, code + " https://example.com/p.jpg", out _);
        Check(withPhoto != null && (string)Get(withPhoto, "PhotoUrl") == "https://example.com/p.jpg", "photo link after the code");
        var js = Parse(asm, code + " javascript:alert(1)", out _);
        Check(js != null && Get(js, "PhotoUrl") == null, "non-http link ignored");
        var ftp = Parse(asm, code + " file:///C:/Windows/win.ini", out _);
        Check(ftp != null && Get(ftp, "PhotoUrl") == null, "file:// link ignored");

        foreach (var (text, label) in new[]
        {
            ("", "empty"), ("hello", "no code"), ("EM26P1-", "prefix only"), ("EM26P1-@@@@", "garbage"),
            (code.Substring(0, code.Length - 6), "truncated"), (code.Substring(0, 20), "much too short"),
        })
        {
            var p = Parse(asm, text, out var err);
            Check(p == null && !string.IsNullOrEmpty(err), "reject: " + label, err ?? "accepted");
        }
        // every single-character change in the body must be caught (2-byte checksum: 1 in 65536 may slip)
        int caught = 0, total = 0;
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-_";
        for (int i = 7; i < code.Length; i++)
        {
            var ch = alphabet[(alphabet.IndexOf(code[i]) + 17) % alphabet.Length];
            var bad = code.Substring(0, i) + ch + code.Substring(i + 1);
            total++; if (Parse(asm, bad, out _) == null) caught++;
        }
        Check(caught >= total - 1, "one changed letter is caught", $"{caught}/{total}");
    }

    static void CrossVersion(Assembly asm)
    {
        var oldPath = Path.GetFullPath(Path.Combine(Root, @"..\MaxVolt\dist\workshop\playerforge\MaxVolt.PlayerForge.dll"));
        if (!File.Exists(oldPath)) { Skip("1.0.1 dll", "not found at " + oldPath); return; }
        var alc = new AssemblyLoadContext("pf101", false);
        var old = alc.LoadFromAssemblyPath(oldPath);
        Console.WriteLine($"  old dll: {oldPath} ({File.GetLastWriteTime(oldPath):dd.MM HH:mm})");
        var r = new Random(101);
        for (int k = 0; k < 300; k++)
        {
            var cNew = RandomCard(asm, r, 15);
            var codeNew = Encode(cNew);
            var inOld = Parse(old, codeNew, out var e1);
            Check(inOld != null && (string)Get(inOld, "Nick") == ((string)Get(cNew, "Nick")).Trim() || inOld != null && Get(inOld, "Nick").Equals(Get(cNew, "Nick")), "1.1 code opens in 1.0.1", e1 ?? "");
            var cOld = NewCard(old);
            foreach (var f in new[] { "Nick", "Name", "Surname", "Country", "Birth", "Male", "Igl", "MainRole", "SecondRole", "Potential" }) Set(cOld, f, Get(cNew, f));
            Array.Copy((float[])Get(cNew, "Values"), (float[])Get(cOld, "Values"), 20);
            var codeOld = Encode(cOld);
            Check(codeOld == codeNew, "same player -> same code in both versions", $"{codeOld} vs {codeNew}");
            var inNew = Parse(asm, codeOld, out var e2);
            Check(inNew != null && (DateTime)Get(inNew, "Birth") == (DateTime)Get(cNew, "Birth"), "1.0.1 code opens in 1.1", e2 ?? "");
        }
    }

    static void Dates(Assembly asm)
    {
        var w = asm.GetType("PlayerForge.Window");
        var m = w.GetMethod("TryParseDate", All);
        (bool ok, DateTime d) P(string s) { var a = new object[] { s, null }; var ok = (bool)m.Invoke(null, a); return (ok, (DateTime)a[1]); }
        var today = DateTime.Today;   // outside the game the mod falls back to today's date
        foreach (var (s, exp) in new (string, DateTime?)[]
        {
            ("15.07.2005", new DateTime(2005, 7, 15)), ("5.7.2005", new DateTime(2005, 7, 5)), ("05/07/2005", new DateTime(2005, 7, 5)),
            ("2005-07-15", new DateTime(2005, 7, 15)), ("  15.07.2005 ", new DateTime(2005, 7, 15)), ("29.02.2008", new DateTime(2008, 2, 29)),
            ("15 07 2005", new DateTime(2005, 7, 15)),
            ("31.02.2005", null), ("29.02.2007", null), ("00.01.2005", null), ("15.13.2005", null), ("15.07.05", null), ("abc", null), ("", null),
            ("15.07", null), ("1.2.3.4", null), ("-5.07.2005", new DateTime(2005, 7, 5)) /* '-' is a separator, harmless */,("15.07.1900", null), ("15.07.99999", null),
            (today.AddYears(-13).ToString("dd.MM.yyyy"), null),                       // 13 years old: too young
            (today.AddYears(-14).ToString("dd.MM.yyyy"), today.AddYears(-14)),        // exactly 14
            (today.AddYears(-50).ToString("dd.MM.yyyy"), today.AddYears(-50)),        // exactly 50
            (today.AddYears(-51).AddDays(-1).ToString("dd.MM.yyyy"), null),           // 51
            ("١٥.٠٧.٢٠٠٥", null),                                                     // Arabic-Indic digits must not crash
        })
        {
            (bool ok, DateTime d) res;
            try { res = P(s); } catch (Exception e) { Check(false, $"date '{s}' crashed", e.GetBaseException().Message); continue; }
            if (exp == null) Check(!res.ok, $"date '{s}' rejected", res.d.ToString("dd.MM.yyyy"));
            else Check(res.ok && res.d == exp.Value, $"date '{s}' accepted", res.ok ? res.d.ToString("dd.MM.yyyy") : "rejected");
        }
    }

    static void Signatures(Assembly asm)
    {
        var photo = asm.GetType("PlayerForge.Photo");
        bool Looks(byte[] b) => (bool)Call(photo, "LooksLikeImage", null, b);
        var dir = Path.Combine(Root, "testdata");
        foreach (var f in Directory.GetFiles(dir))
        {
            var ext = Path.GetExtension(f).ToLowerInvariant();
            if (ext is ".md") continue;
            var b = File.ReadAllBytes(f);
            bool expected = (ext is ".png" or ".jpg") && !f.Contains("fake");
            Check(Looks(b) == expected, "signature " + Path.GetFileName(f), $"got {Looks(b)}");
        }
        Check(!Looks(Encoding.ASCII.GetBytes("<html><head></head></html>")), "html is not an image");
        Check(!Looks(new byte[] { 0x89, 0x50 }), "2 bytes do not crash");
    }

    static void PageImage(Assembly asm)
    {
        var photo = asm.GetType("PlayerForge.Photo");
        Uri F(string html, string page) => (Uri)Call(photo, "FindPageImage", null, html, new Uri(page));
        Check(F("<meta property=\"og:image\" content=\"https://a.com/x.jpg\">", "https://a.com/p")?.ToString() == "https://a.com/x.jpg", "og:image");
        Check(F("<meta content='/img/y.png' property='og:image' />", "https://b.com/page/1")?.ToString() == "https://b.com/img/y.png", "reversed attributes + relative link");
        Check(F("<META PROPERTY=\"OG:IMAGE\" CONTENT=\"https://c.com/z.jpg?a=1&amp;b=2\">", "https://c.com/")?.ToString() == "https://c.com/z.jpg?a=1&b=2", "upper case + &amp;");
        Check(F("<meta name=\"twitter:image\" content=\"https://d.com/t.jpg\">", "https://d.com/")?.ToString() == "https://d.com/t.jpg", "twitter:image");
        Check(F("<html><body>no picture</body></html>", "https://e.com/") == null, "no picture -> null");
        Check(F("<meta property=\"og:image\" content=\"javascript:alert(1)\">", "https://f.com/") == null, "javascript: refused");
        Check(F("<meta property=\"og:image\" content=\"file:///C:/x.jpg\">", "https://f.com/") == null, "file: refused");
    }

    static void Compose(Assembly asm)
    {
        var photo = asm.GetType("PlayerForge.Photo");
        (byte[] px, int side) C(byte[] px, int w, int h, float[] mask)
        {
            var t = Call(photo, "Compose", null, px, w, h, mask);
            return ((byte[])t.GetType().GetField("Item1").GetValue(t), (int)t.GetType().GetField("Item2").GetValue(t));
        }
        foreach (var (w, h) in new[] { (300, 400), (400, 300), (512, 512), (16, 16), (17, 40), (500, 16) })
        {
            var px = new byte[w * h * 4]; for (int i = 0; i < px.Length; i++) px[i] = 255;
            int Alpha(byte[] o, int side, int x, int yTop) => o[((side - 1 - yTop) * side + x) * 4 + 3];
            // no mask: soft oval
            var (o1, s1) = C(px, w, h, null);
            Check(s1 == Math.Min(w, h) && o1.Length == s1 * s1 * 4, $"{w}x{h} no mask: square side", s1.ToString());
            Check(Alpha(o1, s1, s1 / 2, s1 / 2) == 255 && Alpha(o1, s1, 0, 0) == 0, $"{w}x{h} no mask: oval (centre solid, corner clear)");
            // mask found nothing (all zero): must fall back to the oval, not to a transparent picture (1.1.0 regression)
            var (o2, s2) = C(px, w, h, new float[w * h]);
            Check(Alpha(o2, s2, s2 / 2, s2 / 2) == 255, $"{w}x{h} empty mask: falls back to the oval", "centre alpha " + Alpha(o2, s2, s2 / 2, s2 / 2));
            // a person in the middle (box mask): cut-out keeps it
            var m = new float[w * h];
            for (int y = h / 4; y < h; y++) for (int x = w / 3; x < 2 * w / 3; x++) m[y * w + x] = 1;   // rows bottom-up, so the box reaches the top part
            var (o3, s3) = C(px, w, h, m);
            Check(s3 >= 1 && s3 <= Math.Min(w, h) && o3.Any((b) => b == 255), $"{w}x{h} with mask: some solid pixels");
        }
    }

    static async Task Network(Assembly asm)
    {
        var photo = asm.GetType("PlayerForge.Photo");
        async Task<(byte[] b, string err)> Fetch(string url)
        {
            var task = (Task)Call(photo, "Fetch", null, new Uri(url));
            await task;
            var t = task.GetType().GetProperty("Result").GetValue(task);
            return ((byte[])t.GetType().GetField("Item1").GetValue(t), (string)t.GetType().GetField("Item2").GetValue(t));
        }
        bool Looks(byte[] b) => (bool)Call(photo, "LooksLikeImage", null, b);
        var cases = new (string url, string expect)[]
        {
            ("https://upload.wikimedia.org/wikipedia/commons/4/47/PNG_transparency_demonstration_1.png", "image"),
            ("https://upload.wikimedia.org/wikipedia/commons/2/26/YellowLabradorLooking_new.jpg", "image"),
            ("https://commons.wikimedia.org/wiki/File:Cat03.jpg", "page"),
            ("https://upload.wikimedia.org/wikipedia/commons/3/3f/Fronalpstock_big.jpg", "picture too big"),
            ("https://upload.wikimedia.org/wikipedia/commons/0/00/Player_Forge_no_such_file.jpg", "HTTP 404"),
        };
        foreach (var (url, expect) in cases)
        {
            await Task.Delay(3000);
            var (b, err) = await Fetch(url);
            if (err == "HTTP 429") { Skip(url, "Wikimedia rate limit"); continue; }
            if (expect == "image") Check(b != null && Looks(b), "download " + url, err ?? "not an image");
            else if (expect == "page")
            {
                Check(b != null && !Looks(b), "page is html " + url, err ?? "");
                var img = b == null ? null : (Uri)Call(photo, "FindPageImage", null, Encoding.UTF8.GetString(b, 0, Math.Min(b.Length, 400_000)), new Uri(url));
                Check(img != null, "page has a picture link", "none");
                if (img != null) { await Task.Delay(3000); var (b2, e2) = await Fetch(img.ToString()); if (e2 == "HTTP 429") Skip(img.ToString(), "rate limit"); else Check(b2 != null && Looks(b2), "picture behind the page " + img, e2 ?? ""); }
            }
            else Check(b == null && err == expect, "error for " + url, err ?? "downloaded");
        }
    }

    // ---------- background removal over the test pictures, as Photo.Prepare does it in the game ----------
    static void CutoutSheet(Assembly asm)
    {
        var cutout = asm.GetType("PlayerForge.Cutout");
        var photo = asm.GetType("PlayerForge.Photo");
        var cache = Path.Combine(Path.GetTempPath(), "pf-tests-cache");
        Directory.CreateDirectory(cache);
        typeof(BepInEx.Paths).GetProperty("CachePath", All).SetValue(null, cache);
        Call(cutout, "Init", null, Root);
        Check((bool)cutout.GetProperty("Available", All).GetValue(null), "cutout model found");
        var outDir = Path.Combine(Root, "testdata", "out");
        Directory.CreateDirectory(outDir);
        var results = new List<(string name, Bitmap src, Bitmap res, string how, long ms)>();
        foreach (var f in Directory.GetFiles(Path.Combine(Root, "testdata")).Where(f => f.EndsWith(".png") || f.EndsWith(".jpg")).OrderBy(f => f))
        {
            Bitmap bmp;
            try { bmp = new Bitmap(f); } catch { continue; }   // the fake .jpg
            if (bmp.Width < 16 || bmp.Height < 16) { bmp.Dispose(); continue; }   // the game refuses these too
            var small = Shrink(bmp, 512);
            int w = small.Width, h = small.Height;
            var px = ToRgbaBottomUp(small);
            int clear = 0; for (int i = 3; i < px.Length; i += 4) if (px[i] < 200) clear++;
            bool hasAlpha = clear > w * h / 20;
            float[] mask; string how;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            if (hasAlpha) { mask = new float[w * h]; for (int i = 0; i < mask.Length; i++) mask[i] = px[i * 4 + 3] / 255f; how = "own alpha"; }
            else { mask = (float[])Call(cutout, "Run", null, px, w, h); how = mask == null ? "model failed -> oval" : "model"; }
            var t = Call(photo, "Compose", null, px, w, h, mask);
            var o = (byte[])t.GetType().GetField("Item1").GetValue(t); var side = (int)t.GetType().GetField("Item2").GetValue(t);
            sw.Stop();
            var res = FromRgbaBottomUp(o, side);
            res.Save(Path.Combine(outDir, Path.GetFileNameWithoutExtension(f) + "_result.png"), ImageFormat.Png);
            long solid = 0; for (int i = 3; i < o.Length; i += 4) if (o[i] > 128) solid++;
            Check(solid > side * side / 20, "result not empty " + Path.GetFileName(f), $"{solid} solid of {side * side}");
            results.Add((Path.GetFileName(f), small, res, how, sw.ElapsedMilliseconds));
            Console.WriteLine($"  {Path.GetFileName(f),-36} {w}x{h} -> {side}px  {how,-22} {sw.ElapsedMilliseconds} ms  solid {100 * solid / (side * side)}%");
        }
        // contact sheet: original | result on a checkerboard
        int cell = 220, rows = results.Count;
        using var sheet = new Bitmap(cell * 2 + 30, rows * (cell + 26) + 10);
        using (var g = Graphics.FromImage(sheet))
        {
            g.Clear(Color.FromArgb(24, 26, 32));
            using var font = new Font("Segoe UI", 9);
            for (int i = 0; i < rows; i++)
            {
                var (name, src, res, how, _) = results[i];
                int y = 10 + i * (cell + 26);
                g.DrawString($"{name}  [{how}]", font, Brushes.White, 10, y);
                Fit(g, src, 10, y + 18, cell);
                for (int cy = 0; cy < cell; cy += 16) for (int cx = 0; cx < cell; cx += 16)
                    g.FillRectangle(((cx + cy) / 16 % 2 == 0) ? Brushes.LightGray : Brushes.Gray, 20 + cell + cx, y + 18 + cy, 16, 16);
                Fit(g, res, 20 + cell, y + 18, cell);
            }
        }
        var sheetPath = Path.Combine(outDir, "_sheet.png");
        sheet.Save(sheetPath, ImageFormat.Png);
        Console.WriteLine("  sheet: " + sheetPath);
    }

    static void Fit(Graphics g, Image img, int x, int y, int box)
    {
        float k = Math.Min((float)box / img.Width, (float)box / img.Height);
        g.DrawImage(img, x, y, img.Width * k, img.Height * k);
    }

    static Bitmap Shrink(Bitmap b, int max)
    {
        if (b.Width <= max && b.Height <= max) return new Bitmap(b);
        float k = (float)max / Math.Max(b.Width, b.Height);
        return new Bitmap(b, Math.Max(16, (int)(b.Width * k)), Math.Max(16, (int)(b.Height * k)));
    }

    // Unity's GetPixels32 order: rows bottom-up, RGBA
    static byte[] ToRgbaBottomUp(Bitmap b)
    {
        int w = b.Width, h = b.Height; var o = new byte[w * h * 4];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            var c = b.GetPixel(x, y); int i = ((h - 1 - y) * w + x) * 4;
            o[i] = c.R; o[i + 1] = c.G; o[i + 2] = c.B; o[i + 3] = c.A;
        }
        return o;
    }

    static Bitmap FromRgbaBottomUp(byte[] px, int side)
    {
        var b = new Bitmap(side, side, PixelFormat.Format32bppArgb);
        for (int y = 0; y < side; y++) for (int x = 0; x < side; x++)
        {
            int i = ((side - 1 - y) * side + x) * 4;
            b.SetPixel(x, y, Color.FromArgb(px[i + 3], px[i], px[i + 1], px[i + 2]));
        }
        return b;
    }
}
