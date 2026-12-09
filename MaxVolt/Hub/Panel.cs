using System;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MaxVolt
{
    // The MaxVolt Mods panel: list of modules on the left, the selected module's switches on the right.
    internal static class Panel
    {
        static GameObject _root, _list, _detail;
        static int _selected;

        public static void Open()
        {
            Build();
            _root.SetActive(true);
            RenderList();
            RenderDetail();
        }

        public static void Close() { if (_root != null) _root.SetActive(false); }

        static void Build()
        {
            if (_root != null) return;
            _root = Ui.Canvas("MaxVoltPanel", 5002);

            // dim the game and catch clicks outside the window
            var dim = Ui.Rect("Dim", _root.transform);
            Ui.Place(dim, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            dim.AddComponent<Image>().color = new Color(0, 0, 0, 0.55f);
            dim.AddComponent<Button>().onClick.AddListener((UnityEngine.Events.UnityAction)(Action)Close);

            var win = Ui.Rect("Window", _root.transform);
            var rt = win.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(1040, 660);
            win.AddComponent<Image>().color = Ui.Bg;

            var title = Ui.Rect("Title", win.transform);
            Ui.Place(title, new Vector2(0, 1), new Vector2(1, 1), new Vector2(28, -64), new Vector2(-80, -14));
            Ui.Text(title.transform, "<color=#D9A33A>MaxVolt</color> Mods", 30, TextAlignmentOptions.Left, Color.white);

            var close = Ui.CloseButton(win.transform, Close);
            Ui.Place(close, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-64, -60), new Vector2(-16, -14));

            _list = Ui.Rect("List", win.transform);
            Ui.Place(_list, new Vector2(0, 0), new Vector2(0, 1), new Vector2(24, 76), new Vector2(304, -80));
            var vl = _list.AddComponent<VerticalLayoutGroup>();
            vl.spacing = 6; vl.childControlHeight = false; vl.childControlWidth = true; vl.childForceExpandHeight = false;

            // settings column scrolls when a module has more switches than fit
            var view = Ui.Rect("DetailView", win.transform);
            Ui.Place(view, new Vector2(0, 0), new Vector2(1, 1), new Vector2(328, 64), new Vector2(-24, -80));
            view.AddComponent<RectMask2D>();
            var sr = view.AddComponent<ScrollRect>();
            sr.horizontal = false; sr.vertical = true; sr.movementType = ScrollRect.MovementType.Clamped; sr.scrollSensitivity = 40f;
            sr.viewport = view.GetComponent<RectTransform>();
            _detail = Ui.Rect("Detail", view.transform);
            var drt = _detail.GetComponent<RectTransform>();
            drt.anchorMin = new Vector2(0, 1); drt.anchorMax = new Vector2(1, 1); drt.pivot = new Vector2(0.5f, 1);
            drt.offsetMin = Vector2.zero; drt.offsetMax = Vector2.zero;
            var dl = _detail.AddComponent<VerticalLayoutGroup>();
            dl.spacing = 10; dl.childControlHeight = false; dl.childControlWidth = true; dl.childForceExpandHeight = false;
            dl.padding = new RectOffset(0, 8, 0, 8);
            _detail.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = drt;

            // footer
            var ver = Ui.Rect("Version", win.transform);
            Ui.Place(ver, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-300, 14), new Vector2(-24, 50));
            Ui.Text(ver.transform, "MaxVolt Mods " + Hub.Version, 15, TextAlignmentOptions.Right, Ui.Muted);
        }

        static void Clear(GameObject go)
        {
            for (int i = go.transform.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(go.transform.GetChild(i).gameObject);
        }

        static GameObject Sized(GameObject go, float height)
        {
            go.GetComponent<RectTransform>().sizeDelta = new Vector2(0, height);
            return go;
        }

        // published MaxVolt mods this player hasn't subscribed to (not offered while the hub is paused by a game update)
        internal static System.Collections.Generic.List<Catalog.Entry> Missing()
        {
            var list = new System.Collections.Generic.List<Catalog.Entry>();
            if (Hub.GameUpdated) return list;
            foreach (var e in Catalog.All)
            {
                bool have = false;
                foreach (var (man, _, _) in Hub.Modules) if (man.Id == e.Id) have = true;
                foreach (var (man, _) in Hub.Failed) if (man.Id == e.Id) have = true;
                if (!have) list.Add(e);
            }
            return list;
        }

        static void RenderList()
        {
            Clear(_list);
            var mods = Hub.Modules;
            var missing = Missing();
            if (_selected >= mods.Count + missing.Count) _selected = 0;
            for (int i = 0; i < mods.Count; i++)
            {
                int idx = i;
                var (man, ctx, _) = mods[i];
                string dot = ctx.Enabled.Value ? "<color=#4db06b>●</color>" : "<color=#5a616f>●</color>";
                string tag = Hub.IsMaxVolt(man) ? "" : $"\n<size=13><color=#9ea8b8>      {HubText.OtherAuthorTag}</color></size>";
                var b = Ui.Button(_list.transform, $"{dot}  {man.Name.Get(Hub.Lang)}{tag}", i == _selected ? Ui.CardHover : Ui.Card, 19,
                    () => { _selected = idx; RenderList(); RenderDetail(); });
                b.label.alignment = TextAlignmentOptions.Left;
                b.label.margin = new Vector4(14, 0, 8, 0);
                Sized(b.go, 48);
            }
            foreach (var (man, err) in Hub.Failed)
            {
                var b = Ui.Button(_list.transform, $"<color=#ef5b5b>●</color>  {man.Name.Get(Hub.Lang)}", Ui.Card, 19, () => { });
                b.label.alignment = TextAlignmentOptions.Left;
                b.label.margin = new Vector4(14, 0, 8, 0);
                Sized(b.go, 48);
            }
            for (int j = 0; j < missing.Count; j++)
            {
                int idx = mods.Count + j;
                var b = Ui.Button(_list.transform, $"<color=#5a616f>+</color>  <color=#9ea8b8>{missing[j].Name.Get(Hub.Lang)}</color>", idx == _selected ? Ui.CardHover : Ui.Card, 19,
                    () => { _selected = idx; RenderList(); RenderDetail(); });
                b.label.alignment = TextAlignmentOptions.Left;
                b.label.margin = new Vector4(14, 0, 8, 0);
                Sized(b.go, 48);
            }

            // support button under the list
            var url = HubText.SupportUrl;
            if (!string.IsNullOrEmpty(url))
            {
                var s = Ui.Button(_list.transform, "♥  " + HubText.Support, new Color(0.55f, 0.36f, 0.08f, 1f), 18, () => Application.OpenURL(url));
                Sized(s.go, 44);
            }
        }

        static void RenderDetail()
        {
            Clear(_detail);
            try { _detail.GetComponent<RectTransform>().anchoredPosition = Vector2.zero; } catch { }
            var mods = Hub.Modules;
            var missing = Missing();
            if (mods.Count == 0 && missing.Count == 0)
            {
                var t = Ui.Text(Sized(Ui.Rect("Empty", _detail.transform), 120).transform, HubText.NothingFound, 20, TextAlignmentOptions.TopLeft, Ui.Muted);
                t.enableWordWrapping = true;
                return;
            }
            if (_selected >= mods.Count)
            {
                // a mod that isn't installed: what it does, and the way to get it
                var e = missing[_selected - mods.Count];
                Ui.Text(Sized(Ui.Rect("Name", _detail.transform), 40).transform, e.Name.Get(Hub.Lang), 26, TextAlignmentOptions.Left, Color.white);
                var ed = Ui.Text(Sized(Ui.Rect("Desc", _detail.transform), 66).transform, e.Description.Get(Hub.Lang), 17, TextAlignmentOptions.TopLeft, Ui.Muted);
                ed.enableWordWrapping = true;
                var note = Ui.Text(Sized(Ui.Rect("Note", _detail.transform), 50).transform, HubText.NotInstalled, 18, TextAlignmentOptions.TopLeft, new Color(1f, 0.85f, 0.6f, 1f));
                note.enableWordWrapping = true;
                ulong wid = e.WorkshopId;
                var open = Ui.Button(_detail.transform, HubText.OpenWorkshop, new Color(0.55f, 0.36f, 0.08f, 1f), 19,
                    () => Application.OpenURL($"steam://url/CommunityFilePage/{wid}"));
                Sized(open.go, 48);
                return;
            }
            var (man, ctx, _) = mods[_selected];
            Ui.Text(Sized(Ui.Rect("Name", _detail.transform), 40).transform,
                $"{man.Name.Get(Hub.Lang)}  <size=16><color=#9ea8b8>{man.Version}</color></size>", 26, TextAlignmentOptions.Left, Color.white);
            var desc = man.Description.Get(Hub.Lang);
            if (!string.IsNullOrEmpty(desc))
            {
                var d = Ui.Text(Sized(Ui.Rect("Desc", _detail.transform), 66).transform, desc, 17, TextAlignmentOptions.TopLeft, Ui.Muted);
                d.enableWordWrapping = true;
            }
            if (!Hub.IsMaxVolt(man))
            {
                var note = Ui.Text(Sized(Ui.Rect("OtherAuthor", _detail.transform), 50).transform, HubText.OtherAuthorNote, 16, TextAlignmentOptions.TopLeft, new Color(1f, 0.85f, 0.6f, 1f));
                note.enableWordWrapping = true;
                ulong item = man.Source == "workshop" ? Hub.WorkshopItem(man.Folder) : 0;
                if (item != 0)
                {
                    var open = Ui.Button(_detail.transform, HubText.OpenWorkshop, Ui.Card, 17, () => Application.OpenURL($"steam://url/CommunityFilePage/{item}"));
                    Sized(open.go, 40);
                }
            }

            Row(HubText.ModSwitch, null, () => ctx.Enabled.Value, v => { ctx.Enabled.Value = v; Hub.L.LogInfo($"[ui] {man.Id} enabled = {v}"); RenderList(); }, rerender: true);
            if (!ctx.Enabled.Value) return;
            if (ctx.Notifications != null)
                Row(HubText.Notifications, HubText.NotificationsHint, () => ctx.Notifications.Value, v => { ctx.Notifications.Value = v; Hub.L.LogInfo($"[ui] {man.Id} notifications = {v}"); });
            foreach (var s in ctx.Settings)
            {
                if (s is BoolSetting b)
                    Row(b.Label.Get(Hub.Lang), b.Hint?.Get(Hub.Lang), () => b.Value.Value, v => { b.Value.Value = v; Hub.L.LogInfo($"[ui] {man.Id}.{b.Key} = {v}"); });
                else if (s is ChoiceSetting c)
                    ChoiceRow(man.Id, c);
            }
        }

        // A row with a gold value pill; each click moves to the next option and wraps around.
        static void ChoiceRow(string modId, ChoiceSetting c)
        {
            var hint = c.Hint?.Get(Hub.Lang);
            var row = Sized(Ui.Rect("Row", _detail.transform), string.IsNullOrEmpty(hint) ? 52 : 84);
            row.AddComponent<Image>().color = Ui.Card;

            var lt = Ui.Rect("Label", row.transform);
            Ui.Place(lt, new Vector2(0, 0), new Vector2(1, 1), new Vector2(16, 6), new Vector2(-110, -6));
            var t = Ui.Text(lt.transform, c.Label.Get(Hub.Lang) + (string.IsNullOrEmpty(hint) ? "" : $"\n<size=14><color=#9ea8b8>{hint}</color></size>"), 18, TextAlignmentOptions.Left, Color.white);
            t.enableWordWrapping = true;

            TextMeshProUGUI label = null;
            var btn = Ui.Button(row.transform, "", Ui.Accent, 18, () =>
            {
                int i = Array.IndexOf(c.Options, c.Value.Value);
                c.Value.Value = c.Options[(i + 1) % c.Options.Length];
                label.text = c.Value.Value.ToString();
                Hub.L.LogInfo($"[ui] {modId}.{c.Key} = {c.Value.Value}");
            });
            label = btn.label;
            label.text = c.Value.Value.ToString();
            label.color = new Color(0.07f, 0.09f, 0.12f, 1f);
            btn.bg.sprite = Ui.Round; btn.bg.type = Image.Type.Sliced; btn.bg.pixelsPerUnitMultiplier = 2f;
            Ui.Place(btn.go, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-88, -16), new Vector2(-20, 16));
        }

        static void Row(string label, string hint, Func<bool> get, Action<bool> set, bool rerender = false)
        {
            var row = Sized(Ui.Rect("Row", _detail.transform), string.IsNullOrEmpty(hint) ? 52 : 84);
            row.AddComponent<Image>().color = Ui.Card;

            var lt = Ui.Rect("Label", row.transform);
            Ui.Place(lt, new Vector2(0, 0), new Vector2(1, 1), new Vector2(16, 6), new Vector2(-110, -6));
            var text = $"{label}" + (string.IsNullOrEmpty(hint) ? "" : $"\n<size=14><color=#9ea8b8>{hint}</color></size>");
            var t = Ui.Text(lt.transform, text, 18, TextAlignmentOptions.Left, Color.white);
            t.enableWordWrapping = true;

            var sw = Ui.Switch(row.transform, get(), v => { set(v); if (rerender) RenderDetail(); });
            Ui.Place(sw, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-88, -16), new Vector2(-20, 16));
        }
    }

    // Adds a "MaxVolt Mods" item to the game's menu right under "Settings" (or under "Exit" if Settings is not found).
    // The game builds its menu in the scene, so the item is a clone of the Settings item: same font, size and look.
    internal static class MenuItem
    {
        const string Name = "MaxVoltModsMenuItem";
        static GameObject _item;
        static float _next;
        static bool _dumped;

        static readonly string[] SettingsWords = { "налаштування", "settings", "настройки", "options", "paramètres", "parametres",
            "einstellungen", "optionen", "ajustes", "opciones", "ustawienia", "opcje", "configurações", "opções", "设置", "选项",
            "inställningar", "alternativ", "ayarlar", "seçenekler" };
        static readonly string[] ExitWords = { "вийти", "exit", "quit", "выйти", "выход", "quitter", "beenden", "salir", "wyjdź",
            "wyjście", "sair", "退出", "avsluta", "çıkış" };

        static readonly string[] KeepTypes = { "Transform", "RectTransform", "CanvasRenderer", "TextMeshProUGUI", "Image", "RawImage",
            "LayoutElement", "HorizontalLayoutGroup", "VerticalLayoutGroup", "ContentSizeFitter", "CanvasGroup", "Shadow", "Outline" };

        internal static void Tick()
        {
            if (_item != null) return;
            float now = Time.realtimeSinceStartup;
            if (now < _next) return;
            _next = now + 1f;

            var texts = UnityEngine.Object.FindObjectsOfType<TMP_Text>();
            if (texts == null || texts.Length == 0) return;
            Transform settings = null, exit = null;
            foreach (var t in texts)
            {
                if (t == null || !t.gameObject.activeInHierarchy) continue;
                var word = (t.text ?? "").Trim().ToLowerInvariant();
                if (Array.IndexOf(SettingsWords, word) < 0 && Array.IndexOf(ExitWords, word) < 0) continue;
                var item = MenuEntry(t.transform);
                if (item == null) continue;
                // Only the title screen's menu: in a career the game's left bar has icon buttons at fixed
                // positions, and a clone there covers the real Settings button (seen in 1.0.0 testing).
                if (!Path(item).Contains("/MainMenu/")) continue;
                if (Array.IndexOf(SettingsWords, word) >= 0) settings ??= item; else exit ??= item;
            }
            var anchor = settings ?? exit;
            if (anchor == null) { if (!_dumped && texts.Length > 10) Dump(texts); return; }
            Insert(anchor);
        }

        // The clickable menu entry that owns this text, if the text sits in a list of at least 4 entries.
        static Transform MenuEntry(Transform text)
        {
            var cur = text;
            for (int up = 0; up < 3 && cur != null; up++, cur = cur.parent)
            {
                if (!Clickable(cur)) continue;
                var list = cur.parent;
                if (list == null || list.childCount < 4) return null;
                return cur;
            }
            return null;
        }

        static bool Clickable(Transform t)
        {
            foreach (var c in t.GetComponents<Component>())
            {
                if (c == null) continue;
                var n = c.GetIl2CppType().Name;
                if (n == "Toggle" || n == "Slider" || n == "TMP_Dropdown") return false;
                if (n.Contains("Button") || n.Contains("Btn") || n == "Selectable" || n == "EventTrigger" || n.Contains("Click")) return true;
            }
            return false;
        }

        static void Insert(Transform anchor)
        {
            var parent = anchor.parent;
            var existing = parent.Find(Name);
            if (existing != null) { _item = existing.gameObject; return; }

            var typeList = new System.Collections.Generic.List<string>();
            foreach (var c in anchor.GetComponents<Component>()) if (c != null) typeList.Add(c.GetIl2CppType().Name);
            var types = string.Join(",", typeList);
            var go = UnityEngine.Object.Instantiate(anchor.gameObject, parent);
            go.name = Name;
            go.transform.SetSiblingIndex(anchor.GetSiblingIndex() + 1);

            // Strip everything that could carry the Settings item's own behaviour (click handlers, localization, animations).
            foreach (var c in go.GetComponentsInChildren<Component>(true))
            {
                if (c == null) continue;
                var n = c.GetIl2CppType().Name;
                if (Array.IndexOf(KeepTypes, n) < 0) UnityEngine.Object.DestroyImmediate(c);
            }

            var label = go.GetComponentInChildren<TMP_Text>(true);
            var original = anchor.GetComponentInChildren<TMP_Text>(true);
            bool upper = original != null && original.text == original.text.ToUpperInvariant();
            foreach (var t in go.GetComponentsInChildren<TMP_Text>(true)) t.text = "";
            if (label != null)
            {
                label.text = upper ? "MAXVOLT MODS" : "MaxVolt Mods";
                label.raycastTarget = true;
            }

            var btn = go.AddComponent<Button>();
            btn.targetGraphic = (Graphic)label ?? go.GetComponent<Image>();
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = Ui.Accent;
            colors.pressedColor = Ui.Accent;
            colors.selectedColor = Color.white;
            btn.colors = colors;
            btn.onClick.AddListener((UnityEngine.Events.UnityAction)(Action)Panel.Open);
            go.SetActive(true);
            _item = go;
            Hub.L.LogInfo($"[ui] MaxVolt Mods menu item added after '{original?.text}' ({anchor.name}: {types}) in {Path(parent)}");
            // the title screen is up: the right moment to say why the mods are paused (once per start)
            if (Hub.GameUpdated && !_toldGameUpdated) { _toldGameUpdated = true; Toasts.Show("MaxVolt Mods", HubText.GameUpdated, 25f); }
            else
            {
                NewMods.Notify();
                // a mod that could not start (the others work): say which one, once per start
                if (Hub.Failed.Count > 0 && !_toldFailed)
                {
                    _toldFailed = true;
                    var names = new System.Collections.Generic.List<string>();
                    foreach (var (man, _) in Hub.Failed) names.Add(man.Name.Get(Hub.Lang));
                    Toasts.Show("MaxVolt Mods", HubText.Failed + ": " + string.Join(", ", names), 15f);
                }
            }
        }
        static bool _toldGameUpdated;
        static bool _toldFailed;

        static string Path(Transform t)
        {
            var s = t.name;
            for (var p = t.parent; p != null; p = p.parent) s = p.name + "/" + s;
            return s;
        }

        static void Dump(Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppArrayBase<TMP_Text> texts)
        {
            _dumped = true;
            var sb = new System.Text.StringBuilder("[ui] no Settings/Exit menu entry found yet; visible texts:\n");
            int n = 0;
            foreach (var t in texts)
            {
                if (t == null || !t.gameObject.activeInHierarchy || string.IsNullOrWhiteSpace(t.text)) continue;
                sb.AppendLine($"  '{t.text.Trim()}' @ {Path(t.transform)}");
                if (++n >= 60) break;
            }
            Hub.L.LogInfo(sb.ToString());
        }
    }
}
