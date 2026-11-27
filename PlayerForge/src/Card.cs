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
    internal sealed class Card
    {
        public const string Prefix = "EM26P1-";

        public static readonly AttributeType[] Attrs =
        {
            AttributeType.Skill, AttributeType.Awp, AttributeType.Rifle, AttributeType.Pistol, AttributeType.Grenades,
            AttributeType.Creativity, AttributeType.Clutch, AttributeType.Tactic,
            AttributeType.Leader, AttributeType.Teamwork, AttributeType.Morale, AttributeType.Conflict,
            AttributeType.Productivity, AttributeType.StressResistance, AttributeType.Loyalty,
            AttributeType.Reaction, AttributeType.Eyesight, AttributeType.Immunity, AttributeType.Strength, AttributeType.Endurance,
        };

        public string Nick = "", Name = "", Surname = "", Country = "";
        public DateTime Birth = new DateTime(2004, 1, 1);
        public bool Male = true, Igl;
        public int MainRole = 2;    // PlayerMainRole: 1 AWPer, 2 Rifler
        public int SecondRole;      // 0 none, 1 Support, 2 Lurker, 3 Sniper (game value 8)
        public float Potential = 0.6f; // 0..1, game displays as 0..5 stars
        public float[] Values = new float[Attrs.Length];
        public string PhotoUrl;

        public static int SecondToGame(int s) => s == 3 ? 8 : s;
        public static int SecondFromGame(int g) => g == 8 ? 3 : g is >= 0 and <= 2 ? g : 0;

        public string Encode()
        {
            using var ms = new MemoryStream();
            ms.WriteByte(1);
            int flags = (Igl ? 1 : 0) | (Male ? 2 : 0) | ((MainRole & 3) << 2) | ((SecondRole & 7) << 4);
            ms.WriteByte((byte)flags);
            ms.WriteByte((byte)Math.Clamp(Birth.Year - 1950, 0, 255));
            ms.WriteByte((byte)Birth.Month);
            ms.WriteByte((byte)Birth.Day);
            ms.WriteByte((byte)Math.Clamp((int)Math.Round(Potential * 200), 0, 200));
            foreach (var v in Values) ms.WriteByte((byte)Math.Clamp((int)Math.Round(v * 10), 0, 255));
            foreach (var s in new[] { Nick, Name, Surname, Country }) WriteStr(ms, s);
            var payload = ms.ToArray();
            var all = new byte[payload.Length + 2];
            payload.CopyTo(all, 0);
            var check = Check(payload);
            all[^2] = check[0]; all[^1] = check[1];
            return Prefix + Convert.ToBase64String(all).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        }

        public string Share() => string.IsNullOrEmpty(PhotoUrl) ? Encode() : Encode() + " " + PhotoUrl;

        static void WriteStr(Stream s, string v)
        {
            var b = Encoding.UTF8.GetBytes(v ?? "");
            if (b.Length > 60)
            {
                // cut on a character boundary: a UTF-8 continuation byte is 10xxxxxx (cutting inside a letter gave '�')
                int n = 60;
                while (n > 0 && (b[n] & 0xC0) == 0x80) n--;
                b = b[..n];
            }
            s.WriteByte((byte)b.Length);
            s.Write(b, 0, b.Length);
        }

        static bool IsCodeChar(char ch) => ch is (>= 'A' and <= 'Z') or (>= 'a' and <= 'z') or (>= '0' and <= '9') or '-' or '_';

        static byte[] Check(byte[] payload)
        {
            using var sha = SHA256.Create();
            var h = sha.ComputeHash(payload);
            return new[] { h[0], h[1] };
        }

        public static Card Parse(string text, out string error)
        {
            error = null;
            text = (text ?? "").Trim();
            int at = text.IndexOf(Prefix, StringComparison.Ordinal);
            if (at < 0) { error = "no code"; return null; }
            var rest = text.Substring(at + Prefix.Length);
            int end = 0;
            while (end < rest.Length && IsCodeChar(rest[end])) end++;   // ASCII only: a word right after the code is not part of it
            var b64 = rest.Substring(0, end).Replace('-', '+').Replace('_', '/');
            var tail = rest.Substring(end).Trim();
            while (b64.Length % 4 != 0) b64 += "=";
            byte[] all;
            try { all = Convert.FromBase64String(b64); } catch { error = "broken code"; return null; }
            if (all.Length < 8 + Attrs.Length) { error = "code too short"; return null; }
            var payload = all[..^2];
            var check = Check(payload);
            if (all[^2] != check[0] || all[^1] != check[1]) { error = "code damaged (a letter is missing or changed)"; return null; }
            try
            {
                using var ms = new MemoryStream(payload);
                int ver = ms.ReadByte();
                if (ver != 1) { error = "code from a newer Player Forge"; return null; }
                var c = new Card();
                int flags = ms.ReadByte();
                c.Igl = (flags & 1) != 0; c.Male = (flags & 2) != 0;
                c.MainRole = (flags >> 2) & 3; c.SecondRole = (flags >> 4) & 7;
                int y = 1950 + ms.ReadByte(), mo = ms.ReadByte(), d = ms.ReadByte();
                c.Birth = new DateTime(y, Math.Clamp(mo, 1, 12), Math.Clamp(d, 1, DateTime.DaysInMonth(y, Math.Clamp(mo, 1, 12))));
                c.Potential = ms.ReadByte() / 200f;
                for (int i = 0; i < Attrs.Length; i++) c.Values[i] = ms.ReadByte() / 10f;
                c.Nick = ReadStr(ms); c.Name = ReadStr(ms); c.Surname = ReadStr(ms); c.Country = ReadStr(ms);
                if (c.Nick.Length == 0) { error = "no nickname in the code"; return null; }
                foreach (var part in tail.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries))
                    if (Uri.TryCreate(part, UriKind.Absolute, out var u) && (u.Scheme == Uri.UriSchemeHttps || u.Scheme == Uri.UriSchemeHttp)) { c.PhotoUrl = u.ToString(); break; }
                return c;
            }
            catch { error = "broken code"; return null; }
        }

        static string ReadStr(Stream s)
        {
            int n = s.ReadByte();
            if (n <= 0) return "";
            var b = new byte[n];
            if (s.Read(b, 0, n) != n) throw new EndOfStreamException();
            return Encoding.UTF8.GetString(b);
        }

        public static Card FromPlayer(DataPlayer p)
        {
            var c = new Card
            {
                Nick = p.Nick ?? "", Name = p.Name ?? "", Surname = p.Surname ?? "", Country = p.Country ?? "",
                Male = p.IsMale, Igl = p.IsIGL, MainRole = (int)p.MainRole, SecondRole = SecondFromGame((int)p.SecondaryRole),
            };
            try { c.Birth = new DateTime(p.BirthDate.Ticks); } catch { }
            try { c.Potential = p.Potential; } catch { }
            for (int i = 0; i < Attrs.Length; i++) { try { c.Values[i] = p.Attributes.GetValue(Attrs[i]); } catch { } }
            return c;
        }

        public float Overall()
        {
            float s = 0; foreach (var v in Values) s += v;
            return s / Values.Length;
        }
    }
}
