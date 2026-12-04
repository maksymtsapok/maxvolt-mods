using System;
using MaxVolt;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CashMenu
{
    // The Cash Menu window (uGUI, in the style of the hub panel) and the small button on the career top bar.
    internal static class Window
    {
        const float W = 760, H = 944, Pad = 28;
        static readonly Color PanelBg = new(0.07f, 0.09f, 0.12f, 1f);
        static readonly Color BoxBg = new(0.10f, 0.12f, 0.16f, 1f);
        static readonly Color SelBg = new(0.23f, 0.19f, 0.11f, 1f);
        static readonly Color Dark = new(0.07f, 0.09f, 0.12f, 1f);
        const string Gain = "#4db06b", Calm = "#9ea8b8";

        static GameObject _root, _panel;
        static string _builtLang;

        // state of the window
        static bool _academy;
        static BudgetType _target = BudgetType.TRANSFER;
        static bool _add = true;

        // parts that change
        static TextMeshProUGUI _team, _total, _preview, _limit, _journal, _ach;
        static (GameObject go, Image bg, TextMeshProUGUI label) _tabClub, _tabAcademy, _modeAdd, _modeSet, _apply, _undo;
        static readonly (Image bg, Image dot, TextMeshProUGUI name, TextMeshProUGUI value)[] _rows = new (Image, Image, TextMeshProUGUI, TextMeshProUGUI)[5];
        static readonly (GameObject go, Image bg, TextMeshProUGUI label)[] _chips = new (GameObject, Image, TextMeshProUGUI)[5];
        static TMP_InputField _amount;

        public static bool Open => _root != null && _root.activeSelf;

        public static void Toggle() { if (Open) Close(); else Show(); }

        public static void Close() { if (_root != null) _root.SetActive(false); }

        public static void Show()
        {
            if (!Module.On) return;
            var why = Module.CannotEdit();
            if (why != null) { Module.Toast(why); return; }
            Build();
            if (_academy && !Money.HasAcademy()) _academy = false;
            _root.SetActive(true);
            ResetAmount();
            Refresh();
        }

        // ---------- building ----------

        static void Build()
        {
            // texts are set when the window is built: build it again after the game language changed
            if (_root != null && _builtLang != Hub.Lang) { UnityEngine.Object.Destroy(_root); _root = null; }
            if (_root != null) return;
            _builtLang = Hub.Lang;
            _root = Ui.Canvas("MaxVoltCashMenu", 5000);

            // dim the game behind; a click outside the panel closes the window
            var dim = Ui.Rect("Dim", _root.transform);
            Ui.Place(dim, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            dim.AddComponent<Image>().color = new Color(0, 0, 0, 0.7f);
            var dimBtn = dim.AddComponent<Button>();
            dimBtn.transition = Selectable.Transition.None;
            dimBtn.onClick.AddListener((UnityEngine.Events.UnityAction)(Action)Close);

            _panel = Ui.Rect("Panel", _root.transform);
            var prt = _panel.GetComponent<RectTransform>();
            prt.anchorMin = prt.anchorMax = prt.pivot = new Vector2(0.5f, 0.5f);
            prt.sizeDelta = new Vector2(W, H);
            _panel.AddComponent<Image>().color = PanelBg;
            var p = _panel.transform;

            // title
            Ui.Text(At(p, Pad, 14, 80, 56).transform, "<color=#D9A33A>$</color> Cash Menu  <size=16><color=#9ea8b8>MaxVolt</color></size>", 30, TextAlignmentOptions.Left, Color.white);
            var close = Ui.CloseButton(p, Close);
            Ui.Place(close, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-62, -62), new Vector2(-18, -18));

            // team and total
            var team = At(p, Pad, 84, Pad, 76);
            team.AddComponent<Image>().color = Ui.Card;
            _team = Ui.Text(At(team.transform, 18, 0, 300, 76).transform, "", 20, TextAlignmentOptions.Left, Color.white);
            _team.enableWordWrapping = false; _team.overflowMode = TextOverflowModes.Ellipsis;
            _total = Ui.Text(At(team.transform, 300, 0, 18, 76).transform, "", 24, TextAlignmentOptions.Right, Color.white);

            // club / academy
            _tabClub = Pill(p, Loc.Get(Loc.TabClub), Pad, 176, 160, 40, () => { _academy = false; ResetAmount(); Refresh(); });
            _tabAcademy = Pill(p, Loc.Get(Loc.TabAcademy), Pad + 168, 176, 160, 40, () => { _academy = true; ResetAmount(); Refresh(); });

            // the five budgets
            for (int i = 0; i < Money.Order.Length; i++)
            {
                var type = Money.Order[i];
                var row = Ui.Button(p, "", Ui.Card, 18, () => { _target = type; if (!_add) ResetAmount(); Refresh(); });
                Ui.Place(row.go, new Vector2(0, 1), new Vector2(1, 1), new Vector2(Pad, -(228 + i * 60 + 54)), new Vector2(-Pad, -(228 + i * 60)));
                UnityEngine.Object.Destroy(row.label.gameObject);

                var dot = Ui.Rect("Dot", row.go.transform);
                var drt = dot.GetComponent<RectTransform>();
                drt.anchorMin = drt.anchorMax = drt.pivot = new Vector2(0, 0.5f);
                drt.sizeDelta = new Vector2(14, 14); drt.anchoredPosition = new Vector2(18, 0);
                var dimg = dot.AddComponent<Image>(); dimg.sprite = Ui.Round; dimg.raycastTarget = false;

                var name = Ui.Text(At(row.go.transform, 46, 0, 260, 54).transform,
                    $"{Loc.Get(Loc.Name(type))}\n<size=14><color=#9ea8b8>{Loc.Get(Loc.Hint(type))}</color></size>", 18, TextAlignmentOptions.Left, Color.white);
                name.enableWordWrapping = false;
                var value = Ui.Text(At(row.go.transform, 300, 0, 18, 54).transform, "", 20, TextAlignmentOptions.Right, Color.white);
                _rows[i] = (row.bg, dimg, name, value);
            }

            // editor
            var box = At(p, Pad, 536, Pad, 276);
            box.AddComponent<Image>().color = BoxBg;
            var b = box.transform;
            _modeAdd = Pill(b, Loc.Get(Loc.ModeAdd), 14, 14, 160, 38, () => { _add = true; ResetAmount(); Refresh(); });
            _modeSet = Pill(b, Loc.Get(Loc.ModeSet), 182, 14, 220, 38, () => { _add = false; ResetAmount(); Refresh(); });

            Ui.Text(At(b, 14, 62, W - 2 * Pad - 40, 50).transform, "$", 24, TextAlignmentOptions.Left, Ui.Muted);
            _amount = AmountField(b, 40, 62, 14, 50);

            float chipW = (W - 2 * Pad - 28 - 4 * 8) / 5f;
            for (int i = 0; i < 5; i++)
            {
                int idx = i;
                _chips[i] = Pill(b, "", 14 + i * (chipW + 8), 122, chipW, 34, () => Chip(idx));
                _chips[i].label.fontSize = 16;
            }

            _preview = Ui.Text(At(b, 14, 164, 14, 30).transform, "", 18, TextAlignmentOptions.Left, Color.white);
            _preview.enableWordWrapping = false; _preview.overflowMode = TextOverflowModes.Ellipsis;
            _limit = Ui.Text(At(b, 14, 194, 14, 22).transform, "", 14, TextAlignmentOptions.Left, Ui.Muted);
            _limit.enableWordWrapping = false; _limit.overflowMode = TextOverflowModes.Ellipsis;

            _undo = Ui.Button(b, Loc.Get(Loc.Undo), Ui.Card, 17, OnUndo);
            Ui.Place(_undo.go, new Vector2(0, 1), new Vector2(0, 1), new Vector2(14, -(222 + 42)), new Vector2(14 + 230, -222));
            _apply = Ui.Button(b, "", Ui.Accent, 19, OnApply);
            Ui.Place(_apply.go, new Vector2(0, 1), new Vector2(1, 1), new Vector2(14 + 230 + 10, -(222 + 42)), new Vector2(-14, -222));

            // journal
            _journal = Ui.Text(At(p, Pad, 826, Pad, 74).transform, "", 15, TextAlignmentOptions.TopLeft, Color.white);
            _journal.enableWordWrapping = false; _journal.overflowMode = TextOverflowModes.Ellipsis;

            // footer
            _ach = Ui.Text(At(p, Pad, 906, 380, 26).transform, "", 15, TextAlignmentOptions.Left, Ui.Muted);
            var note = Ui.Text(At(p, 380, 906, Pad, 26).transform, Loc.Get(Loc.SaveNote), 14, TextAlignmentOptions.Right, Ui.Muted);
            note.enableWordWrapping = false; note.overflowMode = TextOverflowModes.Ellipsis;
        }

        /// <summary>A child placed from the parent's top edge: left/right insets, top offset and height.</summary>
        static GameObject At(Transform parent, float left, float top, float right, float height)
        {
            var go = Ui.Rect("Part", parent);
            Ui.Place(go, new Vector2(0, 1), new Vector2(1, 1), new Vector2(left, -(top + height)), new Vector2(-right, -top));
            return go;
        }

        static (GameObject go, Image bg, TextMeshProUGUI label) Pill(Transform parent, string text, float left, float top, float width, float height, Action click)
        {
            var bt = Ui.Button(parent, text, Ui.Card, 17, click);
            Ui.Place(bt.go, new Vector2(0, 1), new Vector2(0, 1), new Vector2(left, -(top + height)), new Vector2(left + width, -top));
            return bt;
        }

        static TMP_InputField AmountField(Transform parent, float left, float top, float right, float height)
        {
            var go = At(parent, left, top, right, height);
            go.AddComponent<Image>().color = Ui.Card;
            var area = Ui.Rect("TextArea", go.transform);
            Ui.Place(area, Vector2.zero, Vector2.one, new Vector2(14, 4), new Vector2(-14, -4));
            area.AddComponent<RectMask2D>();
            var ph = Ui.Text(area.transform, Loc.Get(Loc.AmountHint), 22, TextAlignmentOptions.Left, Ui.Muted);
            ph.fontStyle = FontStyles.Italic;
            var txt = Ui.Text(area.transform, "", 22, TextAlignmentOptions.Left, Color.white);
            txt.richText = false;
            var input = go.AddComponent<TMP_InputField>();
            input.textViewport = area.GetComponent<RectTransform>();
            input.textComponent = txt;
            input.placeholder = ph;
            input.contentType = TMP_InputField.ContentType.IntegerNumber;
            input.characterLimit = 10;
            input.lineType = TMP_InputField.LineType.SingleLine;
            input.onValueChanged.AddListener((UnityEngine.Events.UnityAction<string>)(Action<string>)(_ => { try { Refresh(); } catch (Exception e) { Module.Ctx.Log.LogError(e); } }));
            input.onSubmit.AddListener((UnityEngine.Events.UnityAction<string>)(Action<string>)(_ => OnApply()));
            return input;
        }

        // ---------- actions ----------

        static long Amount() => long.TryParse((_amount?.text ?? "").Trim(), out var v) ? Math.Max(0, v) : 0;

        static void SetAmount(long v) { if (_amount != null) _amount.text = Math.Max(0, v).ToString(); }

        /// <summary>Add mode starts from 1 million, set mode from the budget's current value.</summary>
        static void ResetAmount() => SetAmount(_add ? 1_000_000 : Money.Get(_academy, _target));

        static readonly long[] AddChips = { 100_000, 1_000_000, 10_000_000, 100_000_000, -1 };
        static readonly long[] SetChips = { 0, 1_000_000, 10_000_000, 100_000_000, -1 };

        static void Chip(int i)
        {
            long v = (_add ? AddChips : SetChips)[i];
            if (v < 0) v = _add ? Money.Max(_academy, _target) - Money.Get(_academy, _target) : Money.Max(_academy, _target);
            SetAmount(v);
            Refresh();
        }

        static void OnApply()
        {
            try
            {
                var why = Module.CannotEdit();
                if (why != null) { Module.Toast(why); Close(); return; }
                long next = Money.Result(_academy, _target, _add, Amount(), out _);
                if (!Money.Apply(_academy, _target, next)) return;
                Module.Toast($"{Prefix(_academy)}{Loc.Get(Loc.Name(_target))}: {Money.Fmt(next)}");
                if (!_add) ResetAmount();
                Refresh();
            }
            catch (Exception e) { Module.Ctx.Log.LogError(e); }
        }

        static void OnUndo()
        {
            try
            {
                var why = Module.CannotEdit();
                if (why != null) { Module.Toast(why); Close(); return; }
                var c = Money.Undo();
                if (c == null) return;
                Module.Toast(string.Format(Loc.Get(Loc.Undone), Prefix(c.Academy) + Loc.Get(Loc.Name(c.Type)), Money.Fmt(Money.Get(c.Academy, c.Type))));
                if (!_add) ResetAmount();
                Refresh();
            }
            catch (Exception e) { Module.Ctx.Log.LogError(e); }
        }

        static string Prefix(bool academy) => academy ? Loc.Get(Loc.TabAcademy) + " · " : "";

        // ---------- showing the state ----------

        static void Paint((GameObject go, Image bg, TextMeshProUGUI label) b, bool on)
        {
            b.bg.color = on ? Ui.Accent : Ui.Card;
            b.label.color = on ? Dark : Color.white;
        }

        static void Enable((GameObject go, Image bg, TextMeshProUGUI label) b, bool on, Color color, Color text)
        {
            b.go.GetComponent<Button>().interactable = on;
            b.bg.color = on ? color : new Color(color.r, color.g, color.b, 0.35f);
            b.label.color = on ? text : new Color(text.r, text.g, text.b, 0.5f);
        }

        public static void Refresh()
        {
            if (!Open) return;
            bool hasAcademy = Money.HasAcademy();
            if (!hasAcademy) _academy = false;

            string teamName = "";
            try { teamName = _academy ? GlobalValues.DataTeam.GetAcademyTeam()?.Name : GlobalValues.DataTeam?.Name; } catch { }
            string date = "";
            try { var d = new DateTime(GlobalValues.CurrentDate.Ticks); date = Hub.Lang is "zh" or "ja" or "ko" ? d.ToString("yyyy/MM/dd") : d.ToString("dd.MM.yyyy"); } catch { }
            _team.text = $"{Escape(teamName)}\n<size=15><color=#9ea8b8>{(_academy ? Loc.Get(Loc.TabAcademy) : Loc.Get(Loc.YourTeam))} · {date}</color></size>";
            _total.text = $"<size=15><color=#9ea8b8>{Loc.Get(Loc.TotalMoney)}</color></size>\n{Money.Fmt(Money.Total(_academy))}";

            _tabAcademy.go.SetActive(hasAcademy);
            Paint(_tabClub, !_academy);
            Paint(_tabAcademy, _academy);

            for (int i = 0; i < Money.Order.Length; i++)
            {
                bool sel = Money.Order[i] == _target;
                _rows[i].bg.color = sel ? SelBg : Ui.Card;
                _rows[i].dot.color = sel ? Ui.Accent : Ui.Off;
                _rows[i].value.text = Money.Fmt(Money.Get(_academy, Money.Order[i]));
                _rows[i].value.color = sel ? Ui.Accent : Color.white;
            }

            Paint(_modeAdd, _add);
            Paint(_modeSet, !_add);
            var chipText = _add
                ? new[] { "+" + Loc.Get(Loc.K100), "+" + Loc.Get(Loc.M1), "+" + Loc.Get(Loc.M10), "+" + Loc.Get(Loc.M100), Loc.Get(Loc.Max) }
                : new[] { "0", Loc.Get(Loc.M1), Loc.Get(Loc.M10), Loc.Get(Loc.M100), Loc.Get(Loc.Max) };
            for (int i = 0; i < 5; i++) _chips[i].label.text = chipText[i];

            long cur = Money.Get(_academy, _target);
            long next = Money.Result(_academy, _target, _add, Amount(), out bool capped);
            long d0 = next - cur;
            string delta = d0 > 0 ? $"<color={Gain}>+{Money.Fmt(d0)}</color>" : d0 < 0 ? $"<color={Calm}>{Money.Fmt(d0)}</color>" : $"<color={Calm}>±$0</color>";
            _preview.text = $"{Loc.Get(Loc.Name(_target))}:  <b>{Money.Fmt(cur)}</b>  <color=#9ea8b8>→</color>  <b>{Money.Fmt(next)}</b>   {delta}";
            _limit.text = capped ? string.Format(Loc.Get(Loc.Capped), Money.Fmt(Money.Cap)) : "";

            _apply.label.text = _add ? Loc.Get(Loc.ModeAdd) : Loc.Get(Loc.ApplySet);
            Enable(_apply, d0 != 0, Ui.Accent, Dark);
            Enable(_undo, Money.CanUndo, Ui.Card, Color.white);

            var lines = new System.Text.StringBuilder($"<size=13><color=#9ea8b8>{Loc.Get(Loc.JournalTitle)}</color></size>");
            if (Money.Journal.Count == 0) lines.Append($"\n<color=#9ea8b8>{Loc.Get(Loc.JournalEmpty)}</color>");
            for (int i = Money.Journal.Count - 1, n = 0; i >= 0 && n < 3; i--, n++)
            {
                var c = Money.Journal[i];
                var line = $"<color=#9ea8b8>{c.Time}</color>  {Prefix(c.Academy)}{Loc.Get(Loc.Name(c.Type))}: {Money.Fmt(c.From)} → {Money.Fmt(c.To)}";
                lines.Append('\n').Append(c.Undone ? $"<color=#9ea8b8><s>{line}</s></color>" : line);
            }
            _journal.text = lines.ToString();

            _ach.text = $"{Loc.Get(Loc.AchLabel)}: " + (Module.AllowAchievements.Value ? $"<color={Gain}>{Loc.Get(Loc.AchAllowed)}</color>" : $"<color={Calm}>{Loc.Get(Loc.AchOff)}</color>");
        }

        static string Escape(string s) => (s ?? "").Replace("<", "‹").Replace(">", "›");
    }
}
