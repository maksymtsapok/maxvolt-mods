using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MaxVolt
{
    // Toast notifications on uGUI + TextMeshPro (IMGUI drawing is stripped from this game build).
    public static class Toasts
    {
        static readonly List<(string title, string text, float until)> Msgs = new();
        static bool _dirty;
        static GameObject _root, _stack;

        public static void Show(string title, string text) => Show(title, text, 8f);

        public static void Show(string title, string text, float seconds)
        {
            Hub.L.LogInfo($"[toast] {title}: {text}");
            if (!Hub.ShowToasts.Value) return;
            Msgs.Add((title, text, Time.realtimeSinceStartup + seconds));
            if (Msgs.Count > 5) Msgs.RemoveAt(0);
            _dirty = true;
        }

        internal static void Tick()
        {
            float now = Time.realtimeSinceStartup;
            if (Msgs.RemoveAll(m => m.until < now) > 0) _dirty = true;
            if (!_dirty) return;
            _dirty = false;
            Render();
        }

        static void EnsureBuilt()
        {
            if (_root != null) return;
            _root = Ui.Canvas("MaxVoltToasts", 5001);
            _stack = new GameObject("Stack");
            _stack.transform.SetParent(_root.transform, false);
            var rt = _stack.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1, 1);
            rt.anchoredPosition = new Vector2(-24, -90);
            rt.sizeDelta = new Vector2(520, 0);
            var vl = _stack.AddComponent<VerticalLayoutGroup>();
            vl.spacing = 6; vl.childControlHeight = true; vl.childControlWidth = true;
            vl.childForceExpandHeight = false; vl.childForceExpandWidth = true;
            _stack.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        static void Render()
        {
            if (Msgs.Count == 0) { if (_root != null) _root.SetActive(false); return; }
            EnsureBuilt();
            _root.SetActive(true);
            for (int i = _stack.transform.childCount - 1; i >= 0; i--)
                Object.Destroy(_stack.transform.GetChild(i).gameObject);

            foreach (var m in Msgs)
            {
                var card = new GameObject("Toast");
                card.transform.SetParent(_stack.transform, false);
                card.AddComponent<RectTransform>();
                card.AddComponent<Image>().color = Ui.Bg;
                var hl = card.AddComponent<HorizontalLayoutGroup>();
                hl.padding = new RectOffset { left = 14, right = 12, top = 8, bottom = 8 };
                hl.childControlHeight = true; hl.childControlWidth = true; hl.childForceExpandWidth = true;
                var t = Ui.Text(card.transform, $"<color=#D9A33A>{m.title}</color>  {m.text}", 17, TextAlignmentOptions.Left, Color.white);
                t.enableWordWrapping = true;
            }
        }
    }

    // Small uGUI helpers shared by the hub UI and the modules (public since hub 1.1.0).
    public static class Ui
    {
        public static readonly Color Bg = new(0.07f, 0.09f, 0.12f, 0.94f);
        public static readonly Color Card = new(0.13f, 0.16f, 0.21f, 1f);
        public static readonly Color CardHover = new(0.18f, 0.22f, 0.28f, 1f);
        public static readonly Color Accent = new(0.851f, 0.639f, 0.227f, 1f); // logo gold #D9A33A
        public static readonly Color On = new(0.30f, 0.69f, 0.42f, 1f);
        public static readonly Color Off = new(0.35f, 0.38f, 0.44f, 1f);
        public static readonly Color Muted = new(0.62f, 0.66f, 0.73f, 1f);

        static TMP_FontAsset _font;
        static TMP_FontAsset Font
        {
            get
            {
                if (_font == null) { var any = Object.FindObjectOfType<TMP_Text>(); if (any != null) _font = any.font; }
                return _font;
            }
        }

        public static GameObject Canvas(string name, int order)
        {
            var root = new GameObject(name);
            Object.DontDestroyOnLoad(root);
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            root.AddComponent<GraphicRaycaster>();
            return root;
        }

        public static GameObject Rect(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            return go;
        }

        public static void Place(GameObject go, Vector2 aMin, Vector2 aMax, Vector2 offMin, Vector2 offMax)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = aMin; rt.anchorMax = aMax; rt.offsetMin = offMin; rt.offsetMax = offMax;
        }

        public static TextMeshProUGUI Text(Transform parent, string text, float size, TextAlignmentOptions align, Color color)
        {
            var go = Rect("Text", parent);
            Place(go, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var t = go.AddComponent<TextMeshProUGUI>();
            if (Font != null) t.font = Font;
            t.fontSize = size; t.alignment = align; t.color = color;
            t.richText = true; t.raycastTarget = false; t.text = text;
            return t;
        }

        // White anti-aliased circle generated at runtime: sliced = pill, simple = round knob (no game sprites needed).
        static Sprite _round;
        public static Sprite Round
        {
            get
            {
                if (_round != null) return _round;
                const int S = 64; const float R = S / 2f;
                var tex = new Texture2D(S, S, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
                for (int y = 0; y < S; y++)
                    for (int x = 0; x < S; x++)
                    {
                        float dx = x + 0.5f - R, dy = y + 0.5f - R;
                        float a = Mathf.Clamp01(R - Mathf.Sqrt(dx * dx + dy * dy));
                        tex.SetPixel(x, y, new Color(1, 1, 1, a));
                    }
                tex.Apply();
                tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
                _round = Sprite.Create(tex, new UnityEngine.Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(31, 31, 31, 31));
                _round.hideFlags = HideFlags.DontUnloadUnusedAsset;
                return _round;
            }
        }

        // iOS-style switch: green pill with the knob on the right = on, grey with the knob on the left = off.
        public static GameObject Switch(Transform parent, bool value, System.Action<bool> onChange)
        {
            var go = Rect("Switch", parent);
            var track = go.AddComponent<Image>();
            track.sprite = Round; track.type = Image.Type.Sliced; track.pixelsPerUnitMultiplier = 2f;

            var knob = Rect("Knob", go.transform);
            var krt = knob.GetComponent<RectTransform>();
            krt.sizeDelta = new Vector2(26, 26);
            var kimg = knob.AddComponent<Image>();
            kimg.sprite = Round; kimg.color = Color.white; kimg.raycastTarget = false;

            var state = new bool[] { value };
            void Apply()
            {
                track.color = state[0] ? On : Off;
                krt.anchorMin = krt.anchorMax = krt.pivot = new Vector2(state[0] ? 1 : 0, 0.5f);
                krt.anchoredPosition = new Vector2(state[0] ? -3 : 3, 0);
            }
            Apply();

            var b = go.AddComponent<UnityEngine.UI.Button>();
            b.transition = Selectable.Transition.None;
            b.onClick.AddListener((UnityEngine.Events.UnityAction)(System.Action)(() =>
            {
                try { state[0] = !state[0]; Apply(); onChange(state[0]); } catch (System.Exception e) { Hub.L.LogError(e); }
            }));
            return go;
        }

        // Square button with a drawn cross (no font glyph needed).
        public static GameObject CloseButton(Transform parent, System.Action onClick)
        {
            var go = Rect("Close", parent);
            var bg = go.AddComponent<Image>();
            bg.color = Card;
            var b = go.AddComponent<UnityEngine.UI.Button>();
            var colors = b.colors;
            colors.highlightedColor = new Color(0.75f, 0.27f, 0.27f, 1f);
            colors.pressedColor = new Color(0.6f, 0.2f, 0.2f, 1f);
            b.colors = colors;
            b.targetGraphic = bg;
            b.onClick.AddListener((UnityEngine.Events.UnityAction)(System.Action)(() =>
            {
                try { onClick(); } catch (System.Exception e) { Hub.L.LogError(e); }
            }));
            foreach (var angle in new[] { 45f, -45f })
            {
                var bar = Rect("Bar", go.transform);
                var rt = bar.GetComponent<RectTransform>();
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(24, 3);
                rt.localEulerAngles = new Vector3(0, 0, angle);
                var img = bar.AddComponent<Image>();
                img.color = Color.white; img.raycastTarget = false;
            }
            return go;
        }

        public static (GameObject go, Image bg, TextMeshProUGUI label) Button(Transform parent, string text, Color bg, float size, System.Action onClick)
        {
            var go = Rect("Button", parent);
            var img = go.AddComponent<Image>();
            img.color = bg;
            var b = go.AddComponent<UnityEngine.UI.Button>();
            b.onClick.AddListener((UnityEngine.Events.UnityAction)(System.Action)(() =>
            {
                try { onClick(); } catch (System.Exception e) { Hub.L.LogError(e); }
            }));
            var label = Text(go.transform, text, size, TextAlignmentOptions.Center, Color.white);
            return (go, img, label);
        }
    }
}
