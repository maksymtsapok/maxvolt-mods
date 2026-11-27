using System;
using System.Collections.Generic;
using MaxVolt;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rewind
{
    // The Rewind window (uGUI, IMGUI drawing is stripped from this game) and the small button on the career top bar.
    internal static class Window
    {
        static GameObject _root, _list, _status, _saveRow;
        static TMP_InputField _name;
        static string _confirmId;   // the card that currently asks "sure?"
        static bool _confirmDelete; // ...and whether the question is about deleting
        static string _slot;

        public static bool Open => _root != null && _root.activeSelf;

        public static void Toggle() { if (Open) Close(); else Show(); }

        public static void Close()
        {
            if (_root != null) _root.SetActive(false);
            _confirmId = null;
        }

        public static void Show()
        {
            var st = Saves.State;
            _slot = st == GameState.MainMenu ? SlotController.LastPlayerSlot : Saves.Slot;
            if (string.IsNullOrEmpty(_slot) || (st != GameState.Managing && st != GameState.MainMenu))
            {
                Module.Toast(Saves.State == GameState.Simulating ? Loc.Get(Loc.NoMatchSave) : Loc.Get(Loc.NoCareer));
                return;
            }
            Build();
            _root.SetActive(true);
            _confirmId = null;
            Refresh();
        }

        static string _builtLang;

        static void Build()
        {
            // texts are set when the window is built: build it again after the game language changed
            if (_root != null && _builtLang != Hub.Lang) { UnityEngine.Object.Destroy(_root); _root = null; }
            if (_root != null) return;
            _builtLang = Hub.Lang;
            _root = Ui.Canvas("MaxVoltRewind", 5000);

            // dim the game behind; a click outside the panel closes the window
            var dim = Ui.Rect("Dim", _root.transform);
            Ui.Place(dim, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            dim.AddComponent<Image>().color = new Color(0, 0, 0, 0.7f);
            var dimBtn = dim.AddComponent<Button>();
            dimBtn.transition = Selectable.Transition.None;
            dimBtn.onClick.AddListener((UnityEngine.Events.UnityAction)(Action)Close);

            var panel = Ui.Rect("Panel", _root.transform);
            var prt = panel.GetComponent<RectTransform>();
            prt.anchorMin = prt.anchorMax = prt.pivot = new Vector2(0.5f, 0.5f);
            prt.sizeDelta = new Vector2(760, 680);
            panel.AddComponent<Image>().color = new Color(0.07f, 0.09f, 0.12f, 1f);

            var title = Ui.Rect("Title", panel.transform);
            Ui.Place(title, new Vector2(0, 1), new Vector2(1, 1), new Vector2(28, -70), new Vector2(-80, -14));
            Ui.Text(title.transform, "<color=#D9A33A>«</color> Rewind", 30, TextAlignmentOptions.Left, Color.white);

            var close = Ui.CloseButton(panel.transform, Close);
            Ui.Place(close, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-62, -62), new Vector2(-18, -18));

            _status = Ui.Rect("Sub", panel.transform);
            Ui.Place(_status, new Vector2(0, 1), new Vector2(1, 1), new Vector2(28, -104), new Vector2(-28, -70));
            Ui.Text(_status.transform, "", 17, TextAlignmentOptions.Left, Ui.Muted);

            // name field + save button
            var row = _saveRow = Ui.Rect("SaveRow", panel.transform);
            Ui.Place(row, new Vector2(0, 1), new Vector2(1, 1), new Vector2(28, -168), new Vector2(-28, -116));
            _name = NameField(row.transform);
            Ui.Place(_name.gameObject, new Vector2(0, 0), new Vector2(1, 1), Vector2.zero, new Vector2(-230, 0));
            var save = Ui.Button(row.transform, Loc.Get(Loc.SaveNow), Ui.Accent, 19, OnSave);
            save.label.color = new Color(0.07f, 0.09f, 0.12f, 1f);
            Ui.Place(save.go, new Vector2(1, 0), new Vector2(1, 1), new Vector2(-218, 0), Vector2.zero);

            // scrolling list of saves
            var scroll = Ui.Rect("Scroll", panel.transform);
            Ui.Place(scroll, new Vector2(0, 0), new Vector2(1, 1), new Vector2(28, 56), new Vector2(-28, -184));
            scroll.AddComponent<Image>().color = new Color(0.05f, 0.06f, 0.08f, 1f);
            var sr = scroll.AddComponent<ScrollRect>();
            sr.horizontal = false; sr.scrollSensitivity = 30; sr.movementType = ScrollRect.MovementType.Clamped;
            var viewport = Ui.Rect("Viewport", scroll.transform);
            Ui.Place(viewport, Vector2.zero, Vector2.one, new Vector2(6, 6), new Vector2(-6, -6));
            viewport.AddComponent<RectMask2D>();
            _list = Ui.Rect("List", viewport.transform);
            var lrt = _list.GetComponent<RectTransform>();
            lrt.anchorMin = new Vector2(0, 1); lrt.anchorMax = new Vector2(1, 1); lrt.pivot = new Vector2(0.5f, 1);
            lrt.offsetMin = lrt.offsetMax = Vector2.zero;
            var vl = _list.AddComponent<VerticalLayoutGroup>();
            vl.spacing = 8; vl.childControlHeight = true; vl.childControlWidth = true; vl.childForceExpandHeight = false; vl.childForceExpandWidth = true;
            _list.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.viewport = viewport.GetComponent<RectTransform>();
            sr.content = lrt;

            var keys = Ui.Rect("Keys", panel.transform);
            Ui.Place(keys, new Vector2(0, 0), new Vector2(1, 0), new Vector2(28, 14), new Vector2(-28, 46));
            Ui.Text(keys.transform, Loc.Get(Loc.Keys), 15, TextAlignmentOptions.Left, Ui.Muted);
        }

        static TMP_InputField NameField(Transform parent)
        {
            var go = Ui.Rect("Name", parent);
            go.AddComponent<Image>().color = Ui.Card;
            var area = Ui.Rect("TextArea", go.transform);
            Ui.Place(area, Vector2.zero, Vector2.one, new Vector2(14, 4), new Vector2(-14, -4));
            area.AddComponent<RectMask2D>();
            var ph = Ui.Text(area.transform, Loc.Get(Loc.NameHint), 18, TextAlignmentOptions.Left, Ui.Muted);
            ph.fontStyle = FontStyles.Italic;
            var txt = Ui.Text(area.transform, "", 18, TextAlignmentOptions.Left, Color.white);
            txt.richText = false;
            var input = go.AddComponent<TMP_InputField>();
            input.textViewport = area.GetComponent<RectTransform>();
            input.textComponent = txt;
            input.placeholder = ph;
            input.characterLimit = 48;
            input.lineType = TMP_InputField.LineType.SingleLine;
            input.onSubmit.AddListener((UnityEngine.Events.UnityAction<string>)(Action<string>)(_ => OnSave()));
            return input;
        }

        static void OnSave()
        {
            var name = _name != null ? (_name.text ?? "").Trim() : "";
            if (Module.SaveNow(name)) { if (_name != null) _name.text = ""; Refresh(); }
        }

        public static void Refresh()
        {
            if (_root == null || !_root.activeSelf) return;
            var st = Saves.State;
            var team = "";
            try { team = GlobalValues.DataTeam?.Name ?? ""; } catch { }
            _saveRow.SetActive(st == GameState.Managing); // nothing to save on the title screen
            var sub = _status.GetComponentInChildren<TextMeshProUGUI>();
            sub.text = (st == GameState.Managing && team.Length > 0 ? team + "  ·  " + Saves.GameDateText(new DateTime(GlobalValues.CurrentDate.Ticks)) + "  ·  " : "") + Loc.Get(Loc.Subtitle);

            for (int i = _list.transform.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(_list.transform.GetChild(i).gameObject);
            List<Entry> items;
            try { items = Saves.List(_slot); } catch (Exception e) { Saves.L.LogError(e); items = new List<Entry>(); }
            if (items.Count == 0)
            {
                var empty = Sized(Ui.Rect("Empty", _list.transform), 80);
                var t = Ui.Text(empty.transform, Loc.Get(Loc.Empty), 18, TextAlignmentOptions.Center, Ui.Muted);
                t.enableWordWrapping = true;
                return;
            }
            foreach (var e in items) Card(e);
        }

        static void Card(Entry e)
        {
            bool asking = _confirmId == e.Id;
            var card = Sized(Ui.Rect("Card", _list.transform), asking ? 132 : 72);
            card.AddComponent<Image>().color = asking ? Ui.CardHover : Ui.Card;

            string tag = e.Kind == Kind.Match ? Loc.Get(Loc.KindMatch) : e.Kind == Kind.Undo ? Loc.Get(Loc.KindUndo) : Loc.Get(Loc.KindManual);
            string tagColor = e.Kind == Kind.Match ? "#6fb7ff" : e.Kind == Kind.Undo ? "#c792ea" : "#D9A33A";
            bool unnamed = Saves.IsUnnamed(e.Name);
            string title = unnamed ? Saves.GameDateText(e.GameDate) : Escape(e.Name);
            string saved = string.Format(Loc.Get(Loc.SavedAt), e.SavedLocal.ToString("dd.MM HH:mm"));
            int vs = (e.Name ?? "").LastIndexOf(" · vs ", StringComparison.Ordinal);
            if (unnamed && vs > 0) title += "  <color=#9ea8b8>" + Escape(e.Name.Substring(vs + 3)) + "</color>";
            string meta = unnamed ? $"<color={tagColor}>{tag}</color>   ·   {saved}"
                                  : $"<color={tagColor}>{tag}</color>   {Saves.GameDateText(e.GameDate)}   ·   {saved}";

            var info = Ui.Rect("Info", card.transform);
            Ui.Place(info, new Vector2(0, 1), new Vector2(1, 1), new Vector2(16, -70), new Vector2(-230, -4));
            var it = Ui.Text(info.transform, $"{title}\n<size=15><color=#9ea8b8>{meta}</color></size>", 19, TextAlignmentOptions.Left, Color.white);
            it.enableWordWrapping = false; it.overflowMode = TextOverflowModes.Ellipsis;

            if (!asking)
            {
                var load = Ui.Button(card.transform, Loc.Get(Loc.Load), Ui.On, 17, () => { _confirmId = e.Id; _confirmDelete = false; Refresh(); });
                Ui.Place(load.go, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-206, -20), new Vector2(-66, 20));
                var del = Ui.CloseButton(card.transform, () => { _confirmId = e.Id; _confirmDelete = true; Refresh(); });
                Ui.Place(del, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-54, -20), new Vector2(-14, 20));
                return;
            }

            // inline confirmation
            var q = Ui.Rect("Ask", card.transform);
            Ui.Place(q, new Vector2(0, 0), new Vector2(1, 0), new Vector2(16, 6), new Vector2(-300, 44));
            var undoNote = Module.UndoCopy.Value && (Saves.State == GameState.Managing || Saves.State == GameState.MainMenu) ? " " + Loc.Get(Loc.ConfirmUndo) : "";
            var question = _confirmDelete ? Loc.Get(Loc.ConfirmDelete) : Loc.Get(Loc.Confirm) + undoNote;
            var qt = Ui.Text(q.transform, question, 14, TextAlignmentOptions.Left, new Color(1f, 0.85f, 0.6f, 1f));
            qt.enableWordWrapping = true;
            var yes = _confirmDelete
                ? Ui.Button(card.transform, Loc.Get(Loc.Delete), new Color(0.75f, 0.27f, 0.27f, 1f), 17, () =>
                {
                    _confirmId = null;
                    try { Saves.Delete(_slot, e.Id); } catch (Exception ex) { Saves.L.LogError(ex); }
                    Refresh();
                })
                : Ui.Button(card.transform, Loc.Get(Loc.Load), Ui.On, 17, () =>
                {
                    _confirmId = null; Close();
                    Loader.Start(_slot, e);
                });
            Ui.Place(yes.go, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-286, 8), new Vector2(-150, 46));
            var no = Ui.Button(card.transform, Loc.Get(Loc.Cancel), Ui.Off, 17, () => { _confirmId = null; Refresh(); });
            Ui.Place(no.go, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-142, 8), new Vector2(-14, 46));
        }

        static string Escape(string s) => (s ?? "").Replace("<", "‹").Replace(">", "›");

        static GameObject Sized(GameObject go, float h)
        {
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = h; le.minHeight = h;
            return go;
        }

        // ---------- top bar button ----------
        static GameObject _barRoot;

        public static void TickBarButton()
        {
            bool want = Module.Ctx.Enabled.Value && Module.ShowButton.Value && Saves.State == GameState.Managing && !Loader.Running;
            if (!want) { if (_barRoot != null && _barRoot.activeSelf) _barRoot.SetActive(false); return; }
            if (_barRoot == null)
            {
                _barRoot = Ui.Canvas("MaxVoltRewindBar", 4990);
                var b = Ui.Button(_barRoot.transform, "<color=#D9A33A>«</color> Rewind", new Color(0.13f, 0.16f, 0.21f, 0.92f), 18, Toggle);
                b.bg.sprite = Ui.Round; b.bg.type = Image.Type.Sliced; b.bg.pixelsPerUnitMultiplier = 2f;
                var rt = b.go.GetComponent<RectTransform>();
                // the free space of the game's top bar, left of the money / manager icons
                rt.anchorMin = rt.anchorMax = new Vector2(1, 1); rt.pivot = new Vector2(1, 0.5f);
                rt.sizeDelta = new Vector2(132, 40);
                rt.anchoredPosition = new Vector2(-560, -42);
            }
            if (!_barRoot.activeSelf) _barRoot.SetActive(true);
        }
    }
}
