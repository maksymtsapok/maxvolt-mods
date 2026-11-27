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
        enum Tab { Create, Edit, Import, Mine }
        enum EditFilter { MyTeam, Academy, FreeAgents, Search }

        static Tab _tab = Tab.Create;
        static GameObject _root, _content, _tabRow;
        static string _builtLang;
        static bool _busy;

        // Create tab state
        static Card _draft = NewDraft();
        static readonly PhotoSlot _createPhoto = new();
        static Place _place = Place.FreeAgent;

        // Edit tab state
        static EditFilter _editFilter = EditFilter.MyTeam;
        static string _editSearch = "";
        static DataPlayer _editTarget;
        static Card _editCard;
        static readonly PhotoSlot _editPhoto = new();
        static Place _editPlace = Place.Keep;

        // Import tab state
        static string _codeText = "";
        static Card _parsed;
        static string _importState = "";
        static Place _importPlace = Place.FreeAgent;

        static Card NewDraft()
        {
            var c = new Card { Country = "Ukraine", Birth = new DateTime(2005, 1, 1), MainRole = 2, Potential = 0.6f };
            for (int i = 0; i < c.Values.Length; i++) c.Values[i] = 10f;
            return c;
        }

        /// <summary>Drops references to players of the career being left (they would point into a freed database).</summary>
        public static void ResetCareerState()
        {
            _editTarget = null; _editCard = null; _editPhoto.Reset();
            _editSearch = ""; _parsed = null;
        }

        public static bool Open => _root != null && _root.activeSelf;
        public static void Toggle() { if (Open) Close(); else Show(); }
        public static void Close() { if (_root != null) _root.SetActive(false); }

        public static void Show()
        {
            if (!Forge.InCareer) { Module.Toast(Loc.Get(Loc.NoCareer)); return; }
            if (_root != null && _builtLang != Hub.Lang) { UnityEngine.Object.Destroy(_root); _root = null; }
            if (_root == null) Build();
            _root.SetActive(true);
            Render();
        }

        static void Build()
        {
            _builtLang = Hub.Lang;
            _root = Ui.Canvas("MaxVoltPlayerForge", 5000);
            var dim = Ui.Rect("Dim", _root.transform);
            Ui.Place(dim, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            dim.AddComponent<Image>().color = new Color(0, 0, 0, 0.7f);

            var panel = Ui.Rect("Panel", _root.transform);
            var prt = panel.GetComponent<RectTransform>();
            prt.anchorMin = prt.anchorMax = prt.pivot = new Vector2(0.5f, 0.5f);
            prt.sizeDelta = new Vector2(980, 900);
            panel.AddComponent<Image>().color = new Color(0.07f, 0.09f, 0.12f, 1f);

            var title = Ui.Rect("Title", panel.transform);
            Ui.Place(title, new Vector2(0, 1), new Vector2(1, 1), new Vector2(28, -66), new Vector2(-80, -12));
            Ui.Text(title.transform, "<color=#D9A33A>+</color> Player Forge", 30, TextAlignmentOptions.Left, Color.white);
            var close = Ui.CloseButton(panel.transform, Close);
            Ui.Place(close, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-62, -62), new Vector2(-18, -18));

            _tabRow = Ui.Rect("Tabs", panel.transform);
            Ui.Place(_tabRow, new Vector2(0, 1), new Vector2(1, 1), new Vector2(28, -118), new Vector2(-28, -74));

            var scroll = Ui.Rect("Scroll", panel.transform);
            Ui.Place(scroll, new Vector2(0, 0), new Vector2(1, 1), new Vector2(28, 52), new Vector2(-28, -130));
            scroll.AddComponent<Image>().color = new Color(0.05f, 0.06f, 0.08f, 1f);
            var sr = scroll.AddComponent<ScrollRect>();
            sr.horizontal = false; sr.scrollSensitivity = 30; sr.movementType = ScrollRect.MovementType.Clamped;
            var viewport = Ui.Rect("Viewport", scroll.transform);
            Ui.Place(viewport, Vector2.zero, Vector2.one, new Vector2(8, 8), new Vector2(-8, -8));
            viewport.AddComponent<RectMask2D>();
            _content = Ui.Rect("Content", viewport.transform);
            var crt = _content.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0, 1); crt.anchorMax = new Vector2(1, 1); crt.pivot = new Vector2(0.5f, 1);
            crt.offsetMin = crt.offsetMax = Vector2.zero;
            var vl = _content.AddComponent<VerticalLayoutGroup>();
            vl.spacing = 6; vl.childControlHeight = true; vl.childControlWidth = true; vl.childForceExpandHeight = false; vl.childForceExpandWidth = true;
            _content.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.viewport = viewport.GetComponent<RectTransform>(); sr.content = crt;

            var keys = Ui.Rect("Keys", panel.transform);
            Ui.Place(keys, new Vector2(0, 0), new Vector2(1, 0), new Vector2(28, 12), new Vector2(-28, 44));
            Ui.Text(keys.transform, Loc.Get(Loc.Keys), 15, TextAlignmentOptions.Left, Ui.Muted);
        }

        static void Render()
        {
            if (_root == null) return;
            Clear(_tabRow); Clear(_content);
            var tabs = new[] { (Tab.Create, Loc.TabCreate), (Tab.Edit, Loc.TabEdit), (Tab.Import, Loc.TabImport), (Tab.Mine, Loc.TabMine) };
            for (int i = 0; i < tabs.Length; i++)
            {
                var (t, label) = tabs[i];
                var b = Ui.Button(_tabRow.transform, Loc.Get(label), t == _tab ? Ui.Accent : Ui.Card, 18, () => { _tab = t; Render(); });
                if (t == _tab) b.label.color = new Color(0.07f, 0.09f, 0.12f, 1f);
                Ui.Place(b.go, new Vector2(i / 4f, 0), new Vector2((i + 1) / 4f, 1), new Vector2(i == 0 ? 0 : 3, 0), new Vector2(i == 3 ? 0 : -3, 0));
            }
            try
            {
                if (_tab == Tab.Create) RenderCreate();
                else if (_tab == Tab.Edit) RenderEdit();
                else if (_tab == Tab.Import) RenderImport();
                else RenderMine();
            }
            catch (Exception e) { Forge.L.LogError(e); }
        }

        // ---------- UI HELPERS ----------
        static GameObject Row(L10n label)
        {
            var row = RowRaw("Row");
            var lbl = Ui.Rect("Lbl", row.transform); Ui.Place(lbl, new Vector2(0, 0), new Vector2(0.28f, 1), new Vector2(12, 0), Vector2.zero);
            Ui.Text(lbl.transform, Loc.Get(label), 18, TextAlignmentOptions.Left, Ui.Muted);
            return row;
        }

        static GameObject RowRaw(string name, float h = 48)
        {
            var row = Ui.Rect(name, _content.transform);
            var le = row.AddComponent<LayoutElement>(); le.preferredHeight = h; le.minHeight = h;
            row.AddComponent<Image>().color = Ui.Card;
            return row;
        }

        static void Header(L10n text)
        {
            var row = Ui.Rect("Hdr", _content.transform);
            var le = row.AddComponent<LayoutElement>(); le.preferredHeight = 34; le.minHeight = 34;
            var t = Ui.Rect("T", row.transform); Ui.Place(t, Vector2.zero, Vector2.one, new Vector2(8, 0), Vector2.zero);
            Ui.Text(t.transform, "<color=#D9A33A>»</color> " + Loc.Get(text), 19, TextAlignmentOptions.BottomLeft, Color.white);
        }

        static void Field(L10n label, string value, Action<string> set)
        {
            var row = Row(label);
            var inp = Input(row.transform, "", value, set);
            Ui.Place(inp.gameObject, new Vector2(0.30f, 0.1f), new Vector2(1, 0.9f), Vector2.zero, new Vector2(-8, 0));
        }

        static void PlaceRow(Func<Place> get, Action<Place> set, bool withKeep = false)
        {
            var row = Row(Loc.Where);
            var options = withKeep ? new List<Place> { Place.Keep, Place.Team } : new List<Place> { Place.FreeAgent, Place.Team };
            if (Forge.HasAcademy) options.Add(Place.Academy);
            if (!options.Contains(get())) set(options[0]);
            string Name(Place p) => p == Place.Team ? Loc.Get(Loc.MyTeam) : p == Place.Academy ? Loc.Get(Loc.Academy) : p == Place.Keep ? Loc.Get(Loc.Keep) : Loc.Get(Loc.FreeAgent);
            int idx = options.IndexOf(get());
            Cycler(row, Name(get()), () => { set(options[(idx - 1 + options.Count) % options.Count]); Render(); }, () => { set(options[(idx + 1) % options.Count]); Render(); }, 0.30f, 0.70f);
        }

        static void Cycler(GameObject row, string label, Action prev, Action next, float x0, float x1)
        {
            var box = Ui.Rect("Cycler", row.transform);
            Ui.Place(box, new Vector2(x0, 0.1f), new Vector2(x1, 0.9f), Vector2.zero, Vector2.zero);
            box.AddComponent<Image>().color = new Color(0.10f, 0.12f, 0.16f, 1f);
            var l = Ui.Button(box.transform, "<", Ui.CardHover, 20, prev);
            Ui.Place(l.go, new Vector2(0, 0), new Vector2(0, 1), Vector2.zero, new Vector2(36, 0));
            var r = Ui.Button(box.transform, ">", Ui.CardHover, 20, next);
            Ui.Place(r.go, new Vector2(1, 0), new Vector2(1, 1), new Vector2(-36, 0), Vector2.zero);
            var t = Ui.Rect("L", box.transform); Ui.Place(t, Vector2.zero, Vector2.one, new Vector2(40, 0), new Vector2(-40, 0));
            var txt = Ui.Text(t.transform, label, 17, TextAlignmentOptions.Center, Color.white);
            txt.enableWordWrapping = false; txt.overflowMode = TextOverflowModes.Ellipsis;
        }

        static TMP_InputField Input(Transform parent, string hint, string value, Action<string> changed, bool multiLine = false, int limit = 40, bool onEnd = false)
        {
            var go = Ui.Rect("Input", parent);
            go.AddComponent<Image>().color = new Color(0.10f, 0.12f, 0.16f, 1f);
            var area = Ui.Rect("Area", go.transform);
            Ui.Place(area, Vector2.zero, Vector2.one, new Vector2(10, 4), new Vector2(-10, -4));
            area.AddComponent<RectMask2D>();
            var ph = Ui.Text(area.transform, hint, 16, multiLine ? TextAlignmentOptions.TopLeft : TextAlignmentOptions.Left, Ui.Muted);
            ph.fontStyle = FontStyles.Italic;
            var txt = Ui.Text(area.transform, "", 17, multiLine ? TextAlignmentOptions.TopLeft : TextAlignmentOptions.Left, Color.white);
            txt.richText = false;
            var input = go.AddComponent<TMP_InputField>();
            input.textViewport = area.GetComponent<RectTransform>();
            input.textComponent = txt; input.placeholder = ph;
            input.lineType = multiLine ? TMP_InputField.LineType.MultiLineNewline : TMP_InputField.LineType.SingleLine;
            input.characterLimit = multiLine ? 2000 : limit;
            input.text = value ?? "";
            var cb = (UnityEngine.Events.UnityAction<string>)(Action<string>)(v => { try { changed(v); } catch (Exception e) { Forge.L.LogError(e); } });
            if (onEnd) input.onEndEdit.AddListener(cb); else input.onValueChanged.AddListener(cb);
            return input;
        }

        static GameObject MakeSlider(Transform parent, float min, float max, float value, Action<float> changed)
        {
            var go = Ui.Rect("Slider", parent);
            var bg = Ui.Rect("Bg", go.transform); Ui.Place(bg, new Vector2(0, 0.35f), new Vector2(1, 0.65f), Vector2.zero, Vector2.zero);
            var bgi = bg.AddComponent<Image>(); bgi.color = Ui.Off; bgi.sprite = Ui.Round; bgi.type = Image.Type.Sliced;
            var fillArea = Ui.Rect("FillArea", go.transform); Ui.Place(fillArea, new Vector2(0, 0.35f), new Vector2(1, 0.65f), Vector2.zero, Vector2.zero);
            var fill = Ui.Rect("Fill", fillArea.transform);
            var fi = fill.AddComponent<Image>(); fi.color = Ui.Accent; fi.sprite = Ui.Round; fi.type = Image.Type.Sliced;
            var handleArea = Ui.Rect("HandleArea", go.transform); Ui.Place(handleArea, Vector2.zero, Vector2.one, new Vector2(8, 0), new Vector2(-8, 0));
            var handle = Ui.Rect("Handle", handleArea.transform);
            handle.GetComponent<RectTransform>().sizeDelta = new Vector2(18, 0);
            var hi = handle.AddComponent<Image>(); hi.color = Color.white; hi.sprite = Ui.Round;
            var frt = fill.GetComponent<RectTransform>(); frt.sizeDelta = Vector2.zero; frt.anchoredPosition = Vector2.zero;
            var s = go.AddComponent<Slider>();
            s.fillRect = frt;
            s.handleRect = handle.GetComponent<RectTransform>();
            s.targetGraphic = hi;
            s.minValue = min; s.maxValue = max; s.value = value;
            s.onValueChanged.AddListener((UnityEngine.Events.UnityAction<float>)(Action<float>)(v => { try { changed(v); } catch (Exception e) { Forge.L.LogError(e); } }));
            return go;
        }

        static void Clear(GameObject go)
        {
            for (int i = go.transform.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(go.transform.GetChild(i).gameObject);
        }

        static string Esc(string s) => (s ?? "").Replace("<", "‹").Replace(">", "›");

        // Top bar button
        static GameObject _barRoot;
        public static void TickBarButton()
        {
            bool want = Module.Ctx.Enabled.Value && Module.ShowButton.Value && Forge.State == GameState.Managing;
            if (!want) { if (_barRoot != null && _barRoot.activeSelf) _barRoot.SetActive(false); return; }
            if (_barRoot == null)
            {
                _barRoot = Ui.Canvas("MaxVoltPlayerForgeBar", 4990);
                var b = Ui.Button(_barRoot.transform, "<color=#D9A33A>+</color> Player Forge", new Color(0.13f, 0.16f, 0.21f, 0.92f), 18, Toggle);
                b.bg.sprite = Ui.Round; b.bg.type = Image.Type.Sliced; b.bg.pixelsPerUnitMultiplier = 2f;
                var rt = b.go.GetComponent<RectTransform>();
                rt.anchorMin = rt.anchorMax = new Vector2(1, 1); rt.pivot = new Vector2(1, 0.5f);
                rt.sizeDelta = new Vector2(170, 40);
                rt.anchoredPosition = new Vector2(-706, -42);
            }
            if (!_barRoot.activeSelf) _barRoot.SetActive(true);
        }
    }
}
