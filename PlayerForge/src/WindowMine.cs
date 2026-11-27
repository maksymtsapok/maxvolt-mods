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
        // ---------- MINE TAB ----------
        static void RenderMine()
        {
            var mine = Registry.Players(Forge.Slot);
            if (mine.Count == 0)
            {
                var e = RowRaw("Empty", 70);
                var t = Ui.Rect("T", e.transform); Ui.Place(t, Vector2.zero, Vector2.one, new Vector2(16, 0), new Vector2(-16, 0));
                Ui.Text(t.transform, Loc.Get(Loc.NoneYet), 18, TextAlignmentOptions.Center, Ui.Muted).enableWordWrapping = true;
                return;
            }
            foreach (var (p, url) in mine)
            {
                var row = RowRaw("P", 64);
                var t = Ui.Rect("T", row.transform); Ui.Place(t, Vector2.zero, new Vector2(0.64f, 1), new Vector2(16, 4), new Vector2(0, -4));
                string team = string.IsNullOrEmpty(p.TeamId) ? Loc.Get(Loc.FreeAgent) : p.TeamId;
                Ui.Text(t.transform, $"{Esc(p.Name)} \"<color=#D9A33A>{Esc(p.Nick)}</color>\" {Esc(p.Surname)}\n<size=15><color=#9ea8b8>{CountryLabel(p.Country)} · {team}</color></size>", 19, TextAlignmentOptions.Left, Color.white);

                // Edit button
                var edit = Ui.Button(row.transform, Loc.Get(Loc.EditBtn), Ui.CardHover, 16, () =>
                {
                    SelectPlayerForEdit(p);
                    _tab = Tab.Edit;
                    Render();
                });
                Ui.Place(edit.go, new Vector2(0.66f, 0.15f), new Vector2(0.81f, 0.85f), Vector2.zero, Vector2.zero);

                // Copy code button
                var copy = Ui.Button(row.transform, Loc.Get(Loc.CopyCode), Ui.Accent, 16, () =>
                {
                    var c = Card.FromPlayer(p); c.PhotoUrl = url;
                    GUIUtility.systemCopyBuffer = c.Share();
                    Forge.L.LogInfo($"copied code of {p.Id}: {c.Share()}");
                    Module.Toast(Loc.Get(Loc.Copied));
                });
                copy.label.color = new Color(0.07f, 0.09f, 0.12f, 1f);
                Ui.Place(copy.go, new Vector2(0.83f, 0.15f), new Vector2(0.98f, 0.85f), Vector2.zero, Vector2.zero);
            }
        }
    }
}
