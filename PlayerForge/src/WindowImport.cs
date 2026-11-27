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
        // ---------- IMPORT TAB ----------
        static void RenderImport()
        {
            var row = RowRaw("Code", 96);
            var inp = Input(row.transform, Loc.Get(Loc.CodeHint), _codeText, v => _codeText = v, multiLine: true);
            Ui.Place(inp.gameObject, new Vector2(0, 0.05f), new Vector2(0.80f, 0.95f), Vector2.zero, Vector2.zero);
            var chk = Ui.Button(row.transform, Loc.Get(Loc.Check), Ui.Card, 18, () =>
            {
                _parsed = Card.Parse(_codeText, out var err);
                _importState = _parsed == null ? string.Format(Loc.Get(Loc.BadCode), err) : "";
                Render();
            });
            Ui.Place(chk.go, new Vector2(0.82f, 0.25f), new Vector2(1, 0.75f), Vector2.zero, Vector2.zero);

            if (_parsed != null)
            {
                var p = _parsed;
                var card = RowRaw("Preview", 132);
                card.GetComponent<Image>().color = Ui.CardHover;
                string second = p.MainRole == 1 ? "" : new[] { "", " · Support", " · Lurker", "" }[p.SecondRole % 4];
                var txt = $"<size=26>{Esc(p.Name)} \"<color=#D9A33A>{Esc(p.Nick)}</color>\" {Esc(p.Surname)}</size>\n" +
                          $"{CountryLabel(p.Country)} · {Loc.Get(Loc.Age)} {GameAge(p)} · {(p.MainRole == 1 ? "AWPer" : "Rifler")}{second}{(p.Igl ? " · IGL" : "")}\n" +
                          $"<color=#9ea8b8>Ø {p.Overall():0.0} · {Loc.Get(Loc.Potential)} {p.Potential * 5f:0.0}/5 · {Loc.Get(Loc.PhotoTitle)}: {(string.IsNullOrEmpty(p.PhotoUrl) ? "—" : "✓")}</color>";
                var t = Ui.Rect("T", card.transform); Ui.Place(t, Vector2.zero, Vector2.one, new Vector2(16, 6), new Vector2(-16, -6));
                Ui.Text(t.transform, txt, 18, TextAlignmentOptions.Left, Color.white).enableWordWrapping = true;
                PlaceRow(() => _importPlace, v => _importPlace = v);
                var go = RowRaw("Go");
                var add = Ui.Button(go.transform, Loc.Get(Loc.AddBtn), Ui.On, 20, OnImport);
                Ui.Place(add.go, new Vector2(0.25f, 0.05f), new Vector2(0.75f, 0.95f), Vector2.zero, Vector2.zero);
            }
            if (_importState.Length > 0)
            {
                var s = RowRaw("State", 44);
                var st = Ui.Rect("T", s.transform); Ui.Place(st, Vector2.zero, Vector2.one, new Vector2(16, 0), new Vector2(-16, 0));
                Ui.Text(st.transform, _importState, 17, TextAlignmentOptions.Left, new Color(1f, 0.85f, 0.6f, 1f)).enableWordWrapping = true;
            }
        }

        static void OnImport()
        {
            if (_busy || _parsed == null) return;
            var c = _parsed;
            if (Forge.FindTwin(c) != null) { Module.Toast(string.Format(Loc.Get(Loc.Twin), c.Nick)); return; }
            void Finish(Texture2D tex, string err)
            {
                _busy = false;
                try
                {
                    Forge.Create(c, _importPlace, tex);
                    Module.Toast(string.Format(Loc.Get(Loc.Created), c.Nick));
                    if (!string.IsNullOrEmpty(c.PhotoUrl) && tex == null) Module.Toast(string.Format(Loc.Get(Loc.PhotoFail), err));
                    _parsed = null; _codeText = ""; _importState = ""; _tab = Tab.Mine;
                }
                catch (Exception e) { Forge.L.LogError(e); Module.Toast(e.GetBaseException().Message); }
                Render();
            }
            if (string.IsNullOrEmpty(c.PhotoUrl)) { Finish(null, null); return; }
            _busy = true; _importState = Loc.Get(Loc.Loading); Render();
            Photo.Download(c.PhotoUrl, (tex, err) =>
            {
                if (tex == null) { Finish(null, err); return; }
                _importState = Loc.Get(Loc.Processing); Render();
                Photo.Prepare(tex, true, Finish2);
                void Finish2(Texture2D t) => Finish(t, null);
            });
        }
    }
}
