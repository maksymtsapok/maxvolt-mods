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
    internal static partial class Window
    {
        // ---------- PLAYER FORM (shared by Create and Edit) ----------
        /// <summary>Photo being prepared in one tab: the picked/downloaded original and the finished cut-out.</summary>
        sealed class PhotoSlot
        {
            public Texture2D Photo, Raw;
            public bool RemoveBg = true, Busy;
            public int Gen;          // bumps on every new photo/setting, so a late result of an old one is dropped
            public string State = "";
            public void Reset() { Photo = null; Raw = null; Gen++; Busy = false; State = ""; }
        }

        static void SetRawPhoto(PhotoSlot s, Texture2D tex) { s.Raw = tex; ProcessPhoto(s); }

        static void ProcessPhoto(PhotoSlot s)
        {
            int gen = ++s.Gen;
            s.Busy = true; s.State = Loc.Get(Loc.Processing);
            if (Open) Render();
            Photo.Prepare(s.Raw, s.RemoveBg, tex =>
            {
                if (gen != s.Gen) return;
                s.Busy = false;
                s.Photo = tex; s.State = Loc.Get(Loc.PhotoReady);
                if (Open) Render();
            });
        }

        /// <summary>All the player's fields, attributes and the photo block. Create and Edit both draw it.</summary>
        static void FormFields(Card c, PhotoSlot s, string noPhotoLabel)
        {
            Field(Loc.Nick, c.Nick, v => c.Nick = v);
            Field(Loc.FirstName, c.Name, v => c.Name = v);
            Field(Loc.LastName, c.Surname, v => c.Surname = v);
            CountryRow(c);
            BirthRow(c);

            var roles = RowRaw("Role");
            Cycler(roles, c.MainRole == 1 ? "AWPer" : "Rifler", () => { c.MainRole = c.MainRole == 1 ? 2 : 1; Render(); }, () => { c.MainRole = c.MainRole == 1 ? 2 : 1; Render(); }, 0.30f, 0.56f);
            if (c.MainRole == 1) c.SecondRole = 0;
            if (c.SecondRole > 2) c.SecondRole = 0;
            string[] second = { "—", "Support", "Lurker" };
            if (c.MainRole == 2)
                Cycler(roles, second[c.SecondRole], () => { c.SecondRole = (c.SecondRole + 2) % 3; Render(); }, () => { c.SecondRole = (c.SecondRole + 1) % 3; Render(); }, 0.58f, 0.84f);
            var iglLbl = Ui.Rect("IglLbl", roles.transform); Ui.Place(iglLbl, new Vector2(0.86f, 0), new Vector2(0.92f, 1), Vector2.zero, Vector2.zero);
            Ui.Text(iglLbl.transform, "IGL", 17, TextAlignmentOptions.Right, Color.white);
            var sw = Ui.Switch(roles.transform, c.Igl, v => c.Igl = v);
            Ui.Place(sw, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-64, -16), new Vector2(0, 16));
            var rl = Ui.Rect("RoleLbl", roles.transform); Ui.Place(rl, new Vector2(0, 0), new Vector2(0.28f, 1), new Vector2(12, 0), Vector2.zero);
            Ui.Text(rl.transform, Loc.Get(Loc.Role) + " / IGL", 18, TextAlignmentOptions.Left, Ui.Muted);

            var pot = Row(Loc.Potential);
            Cycler(pot, $"{c.Potential * 5f:0.0} / 5", () => { c.Potential = Mathf.Max(0.1f, c.Potential - 0.1f); Render(); }, () => { c.Potential = Mathf.Min(1f, c.Potential + 0.1f); Render(); }, 0.30f, 0.62f);

            var lvl = Row(Loc.Level);
            float[] levels = { 6, 10, 14, 17, 20 };
            for (int i = 0; i < levels.Length; i++)
            {
                float v = levels[i];
                var b = Ui.Button(lvl.transform, v.ToString("0"), Ui.CardHover, 17, () => { for (int k = 0; k < c.Values.Length; k++) c.Values[k] = Mathf.Clamp(v, Forge.MinValue, Forge.MaxValue); Render(); });
                float x0 = 0.30f + i * 0.14f;
                Ui.Place(b.go, new Vector2(x0, 0.1f), new Vector2(x0 + 0.12f, 0.9f), Vector2.zero, Vector2.zero);
            }

            Header(Loc.Technical); for (int i = 0; i <= 7; i++) AttrRow(c, i);
            Header(Loc.Mental); for (int i = 8; i <= 14; i++) AttrRow(c, i);
            Header(Loc.Physical); for (int i = 15; i <= 19; i++) AttrRow(c, i);

            Header(Loc.PhotoTitle);
            var ph = RowRaw("Photo", 76);
            var disk = Ui.Button(ph.transform, Loc.Get(Loc.FromDisk), Ui.Card, 17, () =>
            {
                if (_root != null) _root.SetActive(false);   // the game's file picker opens under our canvas otherwise
                Photo.Pick(tex =>
                {
                    if (_root != null && Forge.InCareer) _root.SetActive(true);
                    if (tex != null) SetRawPhoto(s, tex); else if (_root != null && Forge.InCareer) Render();
                });
            });
            Ui.Place(disk.go, new Vector2(0, 0.1f), new Vector2(0.25f, 0.9f), Vector2.zero, Vector2.zero);
            var st = Ui.Rect("State", ph.transform); Ui.Place(st, new Vector2(0.27f, 0), new Vector2(0.86f, 1), Vector2.zero, Vector2.zero);
            Ui.Text(st.transform, s.Photo != null && !s.Busy ? $"<color=#4db06b>{s.State}</color>" : (s.State.Length > 0 ? s.State : noPhotoLabel), 16, TextAlignmentOptions.Left, Ui.Muted);
            if (s.Photo != null)
            {
                var thumb = Ui.Rect("Thumb", ph.transform); Ui.Place(thumb, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-76, -34), new Vector2(-8, 34));
                thumb.AddComponent<RawImage>().texture = s.Photo;
            }
            var link = RowRaw("Link");
            var inp = Input(link.transform, Loc.Get(Loc.LinkHint), c.PhotoUrl ?? "", v => c.PhotoUrl = string.IsNullOrWhiteSpace(v) ? null : v.Trim(), limit: 600);
            Ui.Place(inp.gameObject, new Vector2(0, 0.1f), new Vector2(0.78f, 0.9f), Vector2.zero, Vector2.zero);
            var load = Ui.Button(link.transform, Loc.Get(Loc.LoadLink), Ui.Card, 17, () =>
            {
                if (string.IsNullOrEmpty(c.PhotoUrl)) return;
                s.State = Loc.Get(Loc.Loading); Render();
                Photo.Download(c.PhotoUrl, (tex, err) =>
                {
                    if (tex != null) SetRawPhoto(s, tex);
                    else { s.State = string.Format(Loc.Get(Loc.PhotoFail), err); Render(); }
                });
            });
            Ui.Place(load.go, new Vector2(0.8f, 0.1f), new Vector2(1, 0.9f), Vector2.zero, Vector2.zero);
            var bg = Row(Loc.RemoveBg);
            var bgBtn = Ui.Button(bg.transform, Loc.Get(s.RemoveBg ? Loc.On : Loc.Off), s.RemoveBg ? Ui.On : Ui.Card, 17, () =>
            {
                s.RemoveBg = !s.RemoveBg;
                if (s.Raw != null) ProcessPhoto(s); else Render();
            });
            Ui.Place(bgBtn.go, new Vector2(0.30f, 0.1f), new Vector2(0.48f, 0.9f), Vector2.zero, Vector2.zero);
        }

        const int MinAge = 14, MaxAge = 50;

        // Exact birth date: typed as DD.MM.YYYY (also D.M.YYYY, DD/MM/YYYY, YYYY-MM-DD), age follows from the in-game date.
        static void BirthRow(Card c)
        {
            var row = Row(Loc.BirthDate);
            var inp = Input(row.transform, Loc.Get(Loc.DateHint), c.Birth.ToString("dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture), v =>
            {
                if (!TryParseDate(v, out var d)) { Module.Toast(string.Format(Loc.Get(Loc.BadDate), MinAge, MaxAge)); return; }   // keep the typed text so it can be fixed
                if (d == c.Birth) return;
                c.Birth = d; Render();
            }, limit: 10, onEnd: true);
            Ui.Place(inp.gameObject, new Vector2(0.30f, 0.1f), new Vector2(0.50f, 0.9f), Vector2.zero, Vector2.zero);
            var a = Ui.Rect("Age", row.transform); Ui.Place(a, new Vector2(0.51f, 0), new Vector2(0.63f, 1), Vector2.zero, Vector2.zero);
            Ui.Text(a.transform, $"{Loc.Get(Loc.Age)}: <color=#D9A33A>{GameAge(c)}</color>", 17, TextAlignmentOptions.Center, Color.white);
            Cycler(row, c.Male ? Loc.Get(Loc.Male) : Loc.Get(Loc.Female), () => { c.Male = !c.Male; Render(); }, () => { c.Male = !c.Male; Render(); }, 0.64f, 1f);
        }

        static bool TryParseDate(string text, out DateTime d)
        {
            d = default;
            var parts = (text ?? "").Trim().Split(new[] { '.', '/', '-', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 3 || !parts.All(p => p.Length <= 4 && p.All(ch => ch >= '0' && ch <= '9'))) return false;   // ASCII digits only: int.Parse throws on other scripts' digits
            int a = int.Parse(parts[0]), b = int.Parse(parts[1]), y2 = int.Parse(parts[2]);
            int day, month, year;
            if (parts[0].Length == 4) { year = a; month = b; day = y2; }   // YYYY-MM-DD
            else { day = a; month = b; year = y2; }
            if (month < 1 || month > 12 || year < 1950 || year > 2205 || day < 1 || day > DateTime.DaysInMonth(year, month)) return false;
            d = new DateTime(year, month, day);
            int age = GameAge(new Card { Birth = d });
            return age >= MinAge && age <= MaxAge;
        }

        static int GameAge(Card c)
        {
            DateTime now;
            try { now = new DateTime(GlobalValues.CurrentDate.Ticks); } catch { now = DateTime.Today; }
            int a = now.Year - c.Birth.Year;
            if (now < c.Birth.AddYears(a)) a--;
            return a;
        }

        static void CountryRow(Card c)
        {
            var row = Row(Loc.Country);
            var list = Countries();
            int idx = Math.Max(0, list.FindIndex(n => n == c.Country));
            var label = CountryLabel(c.Country);
            Cycler(row, label, () => { c.Country = list[(idx - 1 + list.Count) % list.Count]; Render(); }, () => { c.Country = list[(idx + 1) % list.Count]; Render(); }, 0.30f, 0.62f);
            var inp = Input(row.transform, "…", "", v =>
            {
                if (string.IsNullOrWhiteSpace(v)) return;
                var hit = list.FirstOrDefault(n => CountryLabel(n).StartsWith(v.Trim(), StringComparison.OrdinalIgnoreCase) || n.StartsWith(v.Trim(), StringComparison.OrdinalIgnoreCase));
                if (hit != null && hit != c.Country) { c.Country = hit; Render(); }
            }, onEnd: true);
            Ui.Place(inp.gameObject, new Vector2(0.64f, 0.1f), new Vector2(1, 0.9f), Vector2.zero, Vector2.zero);
        }

        static List<string> _countries;
        static List<string> Countries()
        {
            if (_countries != null && _countries.Count > 0) return _countries;
            var res = new List<string>();
            try
            {
                var db = CountriesDatabase.Instance;
                if (db != null && db.Countries != null)
                    for (int i = 0; i < db.Countries.Count; i++) { var n = db.Countries[i]?.Name; if (!string.IsNullOrEmpty(n)) res.Add(n); }
            }
            catch (Exception e) { Forge.L.LogWarning("countries: " + e.Message); }
            if (res.Count == 0) res.AddRange(new[] { "Ukraine", "Denmark", "France", "Sweden", "Brazil", "United States", "Germany", "Poland" });
            _countries = res.Distinct().OrderBy(CountryLabel, StringComparer.CurrentCultureIgnoreCase).ToList();
            return _countries;
        }

        static string CountryLabel(string n)
        {
            try { var l = OrganizationStickersSection.CountryName(n); if (!string.IsNullOrEmpty(l)) return l; } catch { }
            return n;
        }

        static void AttrRow(Card c, int i)
        {
            var row = RowRaw("Attr");
            var lbl = Ui.Rect("Lbl", row.transform); Ui.Place(lbl, new Vector2(0, 0), new Vector2(0.30f, 1), new Vector2(12, 0), Vector2.zero);
            Ui.Text(lbl.transform, AttrName(Card.Attrs[i]), 17, TextAlignmentOptions.Left, Color.white);
            var val = Ui.Rect("Val", row.transform); Ui.Place(val, new Vector2(0.90f, 0), new Vector2(1, 1), Vector2.zero, new Vector2(-8, 0));
            var vt = Ui.Text(val.transform, c.Values[i].ToString("0.0"), 17, TextAlignmentOptions.Right, Ui.Accent);
            var s = MakeSlider(row.transform, Forge.MinValue, Forge.MaxValue, c.Values[i], v => { c.Values[i] = Mathf.Round(v * 10f) / 10f; vt.text = c.Values[i].ToString("0.0"); });
            Ui.Place(s, new Vector2(0.31f, 0.3f), new Vector2(0.88f, 0.7f), Vector2.zero, Vector2.zero);
        }

        static string AttrName(AttributeType t)
        {
            try { var n = AttributesDictionary.GetName(t); if (!string.IsNullOrEmpty(n)) return n; } catch { }
            try { var n = GlossaryPage.AttributeName(t); if (!string.IsNullOrEmpty(n)) return n; } catch { }
            return t.ToString();
        }
    }
}
