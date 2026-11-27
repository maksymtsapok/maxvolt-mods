using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MaxVolt
{
    // Once the title screen is up: a window about MaxVolt mods the player doesn't have yet, each with its
    // Workshop button. Each mod is announced only once (ids kept in maxvolt.hub.cfg), at most one window per
    // game start, nothing while the mods are paused by a game update, and it can be switched off in the config.
    internal static class NewMods
    {
        static ConfigEntry<bool> _enabled;
        static ConfigEntry<string> _seen;
        static bool _done;
        static GameObject _root;

        internal static void Bind(ConfigFile cfg)
        {
            _enabled = cfg.Bind("General", "NewModNotices", true, "Show once a window about a MaxVolt mod you don't have yet (on the title screen).");
            _seen = cfg.Bind("General", "AnnouncedMods", "", "MaxVolt mods already announced (ids, comma separated). Clear it to see them again.");
        }

        internal static void Notify()
        {
            if (_done || _enabled == null) return;
            _done = true;
            try
            {
                if (Hub.GameUpdated || !_enabled.Value) return;
                var seen = new HashSet<string>(_seen.Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries), StringComparer.OrdinalIgnoreCase);
                var fresh = Panel.Missing().Where(e => !seen.Contains(e.Id)).ToList();
                if (fresh.Count == 0) return;
                Show(fresh);
                foreach (var e in fresh) seen.Add(e.Id);
                _seen.Value = string.Join(",", seen.OrderBy(s => s));
                Hub.L.LogInfo("[new mods] window for: " + string.Join(", ", fresh.Select(e => e.Id)));
            }
            catch (Exception e) { Hub.L.LogWarning("[new mods] " + e); }
        }

        static Texture2D LoadCover(Catalog.Entry e)
        {
            try
            {
                var path = Catalog.Cover(e);
                if (path == null) return null;
                var bytes = System.IO.File.ReadAllBytes(path);
                if (bytes.Length > 2_000_000) return null;
                var tex = new Texture2D(2, 2);
                if (!ImageConversion.LoadImage(tex, bytes)) { UnityEngine.Object.Destroy(tex); return null; }
                return tex;
            }
            catch (Exception ex) { Hub.L.LogWarning($"[new mods] cover of {e.Id}: {ex.Message}"); return null; }
        }

        static void Close() { if (_root != null) UnityEngine.Object.Destroy(_root); _root = null; }

        static void Show(List<Catalog.Entry> mods)
        {
            Close();
            var shown = mods.Take(4).ToList();
            const float cardH = 132, top = 118, bottom = 92, thanks = 54;
            float height = top + shown.Count * (cardH + 10) + bottom + thanks;

            _root = Ui.Canvas("MaxVoltNewMods", 5002);
            var dim = Ui.Rect("Dim", _root.transform);
            Ui.Place(dim, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            dim.AddComponent<Image>().color = new Color(0, 0, 0, 0.62f);   // also blocks clicks on the menu behind

            var panel = Ui.Rect("Panel", _root.transform);
            var prt = panel.GetComponent<RectTransform>();
            prt.anchorMin = prt.anchorMax = prt.pivot = new Vector2(0.5f, 0.5f);
            prt.sizeDelta = new Vector2(760, height);
            panel.AddComponent<Image>().color = new Color(0.07f, 0.09f, 0.12f, 1f);
            var stripe = Ui.Rect("Stripe", panel.transform);   // gold line on top, the MaxVolt look
            Ui.Place(stripe, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -4), Vector2.zero);
            stripe.AddComponent<Image>().color = Ui.Accent;

            var title = Ui.Rect("Title", panel.transform);
            Ui.Place(title, new Vector2(0, 1), new Vector2(1, 1), new Vector2(30, -62), new Vector2(-80, -18));
            Ui.Text(title.transform, "<color=#D9A33A>MaxVolt</color> Mods", 30, TextAlignmentOptions.Left, Color.white);
            var sub = Ui.Rect("Sub", panel.transform);
            Ui.Place(sub, new Vector2(0, 1), new Vector2(1, 1), new Vector2(30, -104), new Vector2(-30, -62));
            Ui.Text(sub.transform, mods.Count == 1 ? HubText.NewModOne : HubText.NewModMany, 20, TextAlignmentOptions.Left, Ui.Muted).enableWordWrapping = true;
            var x = Ui.CloseButton(panel.transform, Close);
            Ui.Place(x, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-62, -62), new Vector2(-18, -18));

            for (int i = 0; i < shown.Count; i++)
            {
                var e = shown[i];
                float y = -top - i * (cardH + 10);
                var card = Ui.Rect("Mod", panel.transform);
                Ui.Place(card, new Vector2(0, 1), new Vector2(1, 1), new Vector2(30, y - cardH), new Vector2(-30, y));
                card.AddComponent<Image>().color = Ui.Card;
                ulong wid = e.WorkshopId;
                // cover on the left, clickable like the button: the picture is what makes people click
                float textLeft = 18;
                var tex = LoadCover(e);
                if (tex != null)
                {
                    var pic = Ui.Rect("Cover", card.transform);
                    Ui.Place(pic, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(10, -(cardH - 20) / 2), new Vector2(10 + cardH - 20, (cardH - 20) / 2));
                    var ri = pic.AddComponent<RawImage>(); ri.texture = tex;
                    var pb = pic.AddComponent<Button>(); pb.targetGraphic = ri;
                    pb.onClick.AddListener((UnityEngine.Events.UnityAction)(Action)(() => Application.OpenURL($"steam://url/CommunityFilePage/{wid}")));
                    textLeft = cardH;
                }
                var name = Ui.Rect("Name", card.transform);
                Ui.Place(name, new Vector2(0, 1), new Vector2(0.68f, 1), new Vector2(textLeft, -44), new Vector2(0, -10));
                Ui.Text(name.transform, e.Name.Get(Hub.Lang), 24, TextAlignmentOptions.Left, Color.white);
                var desc = Ui.Rect("Desc", card.transform);
                Ui.Place(desc, new Vector2(0, 0), new Vector2(0.68f, 1), new Vector2(textLeft, 10), new Vector2(0, -46));
                var dt = Ui.Text(desc.transform, e.Description.Get(Hub.Lang), 16, TextAlignmentOptions.TopLeft, Ui.Muted);
                dt.enableWordWrapping = true; dt.overflowMode = TextOverflowModes.Ellipsis;
                var open = Ui.Button(card.transform, HubText.OpenWorkshop, new Color(0.55f, 0.36f, 0.08f, 1f), 18,
                    () => Application.OpenURL($"steam://url/CommunityFilePage/{wid}"));
                open.label.enableWordWrapping = true;
                Ui.Place(open.go, new Vector2(0.70f, 0.5f), new Vector2(1, 0.5f), new Vector2(0, -28), new Vector2(-16, 28));
            }

            var hint = Ui.Rect("Hint", panel.transform);
            Ui.Place(hint, new Vector2(0, 0), new Vector2(0.62f, 0), new Vector2(30, thanks + 16), new Vector2(0, thanks + bottom - 16));
            Ui.Text(hint.transform, HubText.NewModHint, 16, TextAlignmentOptions.Left, Ui.Muted).enableWordWrapping = true;
            var all = Ui.Button(panel.transform, "MAXVOLT MODS", Ui.Accent, 19, () => { Close(); Panel.Open(); });
            all.label.color = new Color(0.07f, 0.09f, 0.12f, 1f);
            Ui.Place(all.go, new Vector2(0.64f, 0), new Vector2(1, 0), new Vector2(0, thanks + 22), new Vector2(-30, thanks + bottom - 22));
            // a quiet promise + thanks under a thin line: the window is a one-off, not a nag
            var line = Ui.Rect("Line", panel.transform);
            Ui.Place(line, new Vector2(0, 0), new Vector2(1, 0), new Vector2(30, thanks), new Vector2(-30, thanks + 1));
            line.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.08f);
            var thx = Ui.Rect("Thanks", panel.transform);
            Ui.Place(thx, new Vector2(0, 0), new Vector2(1, 0), new Vector2(30, 6), new Vector2(-30, thanks - 4));
            var tt = Ui.Text(thx.transform, HubText.NewModThanks, 15, TextAlignmentOptions.Left, Ui.Muted);
            tt.enableWordWrapping = true; tt.fontStyle = FontStyles.Italic;
        }
    }
}
