using System;
using System.Collections.Generic;
using MaxVolt;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AutoInbox
{
    // "What the mod decided for you": every decision with its in-game date, plus counters of what never reached the
    // player. Kept per career in memory (cleared when another career is loaded), shown in a window from the top bar.
    internal static class Journal
    {
        internal struct Entry { public DateTime Date; public string Text; }
        internal static readonly List<Entry> Items = new();
        internal static int MailQuiet, ScoutQuiet, Questions;
        static string _career;

        static void CheckCareer()
        {
            string id = null;
            try { id = GlobalValues.DataTeam?.Id; } catch { }
            if (id == _career) return;
            _career = id; Items.Clear(); MailQuiet = ScoutQuiet = Questions = 0;
            JournalWindow.Refresh();
        }

        internal static void Add(string text, bool toast = true)
        {
            CheckCareer();
            DateTime d = default;
            try { d = new DateTime(GlobalValues.CurrentDate.Ticks); } catch { }
            Items.Add(new Entry { Date = d, Text = text });
            if (Items.Count > 300) Items.RemoveAt(0);
            if (toast) AutoInboxModule.Ctx.Toast(text);
            JournalWindow.Refresh();
        }

        internal static void Count(ref int counter, int n = 1) { CheckCareer(); counter += n; JournalWindow.Refresh(); }
        internal static void Tick() => CheckCareer();
    }

    internal static class JournalWindow
    {
        static GameObject _root, _content, _bar;
        static TextMeshProUGUI _summary, _barLabel;
        static string _lang;
        static bool _dirty;

        static bool Open => _root != null && _root.activeSelf;
        static void Toggle() { if (Open) _root.SetActive(false); else Show(); }

        static void Show()
        {
            if (_root != null && _lang != Hub.Lang) { UnityEngine.Object.Destroy(_root); _root = null; }
            if (_root == null) Build();
            _root.SetActive(true);
            Render();
        }

        internal static void Refresh() => _dirty = true;

        // called every frame by the Runner: top bar button and a cheap re-render when something changed
        internal static void Tick()
        {
            Journal.Tick();
            bool want = AutoInboxModule.On && AutoInboxModule.ShowButton.Value && SceneController.Instance != null
                        && SceneController.Instance.CurrentState == GameState.Managing;
            if (!want)
            {
                if (_bar != null && _bar.activeSelf) _bar.SetActive(false);
                if (Open) _root.SetActive(false);
                return;
            }
            if (_bar == null)
            {
                _bar = Ui.Canvas("MaxVoltAutoInboxBar", 4990);
                var b = Ui.Button(_bar.transform, "", new Color(0.13f, 0.16f, 0.21f, 0.92f), 18, Toggle);
                b.bg.sprite = Ui.Round; b.bg.type = Image.Type.Sliced; b.bg.pixelsPerUnitMultiplier = 2f;
                _barLabel = b.label;
                var rt = b.go.GetComponent<RectTransform>();
                rt.anchorMin = rt.anchorMax = new Vector2(1, 1); rt.pivot = new Vector2(1, 0.5f);
                rt.sizeDelta = new Vector2(170, 40);
                rt.anchoredPosition = new Vector2(-886, -42);   // left of the Player Forge button (-706)
                _dirty = true;
            }
            if (!_bar.activeSelf) _bar.SetActive(true);
            if (_dirty)
            {
                _dirty = false;
                if (Open) Render();
                _barLabel.text = "<color=#D9A33A>@</color> Auto Inbox";   // no counter: the player looks when they want to
            }
        }

        static void Build()
        {
            _lang = Hub.Lang;
            _root = Ui.Canvas("MaxVoltAutoInbox", 5000);
            var dim = Ui.Rect("Dim", _root.transform);
            Ui.Place(dim, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            dim.AddComponent<Image>().color = new Color(0, 0, 0, 0.7f);
            var dimBtn = dim.AddComponent<Button>(); dimBtn.transition = Selectable.Transition.None;
            dimBtn.onClick.AddListener((UnityEngine.Events.UnityAction)(Action)(() => _root.SetActive(false)));

            var panel = Ui.Rect("Panel", _root.transform);
            var prt = panel.GetComponent<RectTransform>();
            prt.anchorMin = prt.anchorMax = prt.pivot = new Vector2(0.5f, 0.5f);
            prt.sizeDelta = new Vector2(860, 760);
            panel.AddComponent<Image>().color = new Color(0.07f, 0.09f, 0.12f, 1f);

            var stripe = Ui.Rect("Stripe", panel.transform);
            Ui.Place(stripe, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -4), Vector2.zero);
            stripe.AddComponent<Image>().color = Ui.Accent;

            var title = Ui.Rect("Title", panel.transform);
            Ui.Place(title, new Vector2(0, 1), new Vector2(1, 1), new Vector2(28, -66), new Vector2(-80, -12));
            Ui.Text(title.transform, "<color=#D9A33A>@</color> " + T.Get(T.JTitle), 28, TextAlignmentOptions.Left, Color.white);
            var close = Ui.CloseButton(panel.transform, () => _root.SetActive(false));
            Ui.Place(close, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-62, -62), new Vector2(-18, -18));

            var sum = Ui.Rect("Summary", panel.transform);
            Ui.Place(sum, new Vector2(0, 1), new Vector2(1, 1), new Vector2(28, -132), new Vector2(-28, -74));
            sum.AddComponent<Image>().color = Ui.Card;
            _summary = Ui.Text(sum.transform, "", 18, TextAlignmentOptions.Left, Color.white);
            _summary.margin = new Vector4(16, 4, 16, 4);

            var scroll = Ui.Rect("Scroll", panel.transform);
            Ui.Place(scroll, new Vector2(0, 0), new Vector2(1, 1), new Vector2(28, 28), new Vector2(-28, -144));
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
        }

        static void Render()
        {
            if (_root == null) return;
            _summary.text = string.Format(T.Get(T.JSummary), Journal.MailQuiet, Journal.ScoutQuiet, Journal.Questions);
            for (int i = _content.transform.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(_content.transform.GetChild(i).gameObject);
            if (Journal.Items.Count == 0) { Row(T.Get(T.JEmpty), "", Ui.Muted); return; }
            var lang = Hub.Lang;
            System.Globalization.CultureInfo ci;
            try { ci = System.Globalization.CultureInfo.GetCultureInfo(lang == "zh" ? "zh-CN" : lang); } catch { ci = System.Globalization.CultureInfo.InvariantCulture; }
            for (int i = Journal.Items.Count - 1; i >= 0; i--)
            {
                var e = Journal.Items[i];
                Row(e.Text, e.Date == default ? "" : e.Date.ToString("d MMM yyyy", ci), Color.white);
            }
        }

        static void Row(string text, string date, Color color)
        {
            var row = Ui.Rect("Row", _content.transform);
            row.AddComponent<Image>().color = Ui.Card;
            var hl = row.AddComponent<HorizontalLayoutGroup>();
            hl.padding = new RectOffset(); hl.padding.left = 14; hl.padding.right = 14; hl.padding.top = 10; hl.padding.bottom = 10;
            hl.spacing = 14; hl.childControlHeight = true; hl.childControlWidth = true; hl.childForceExpandWidth = false; hl.childForceExpandHeight = false;

            var d = Ui.Text(row.transform, date, 16, TextAlignmentOptions.TopLeft, Ui.Accent);
            var dle = d.gameObject.AddComponent<LayoutElement>(); dle.minWidth = dle.preferredWidth = date.Length == 0 ? 0 : 130;
            var t = Ui.Text(row.transform, text, 18, TextAlignmentOptions.TopLeft, color);
            t.enableWordWrapping = true;
            var tle = t.gameObject.AddComponent<LayoutElement>(); tle.flexibleWidth = 1;
        }
    }

    internal static partial class T
    {
        public static readonly L10n JTitle = M("What Auto Inbox did for you", "Що Auto Inbox зробив за тебе", "Что Auto Inbox сделал за тебя",
            "Ce qu'Auto Inbox a fait pour toi", "Was Auto Inbox für dich erledigt hat", "Lo que Auto Inbox hizo por ti", "Co Auto Inbox zrobił za ciebie",
            "O que o Auto Inbox fez por você", "Auto Inbox 替你做了什么", "Vad Auto Inbox gjorde åt dig", "Auto Inbox senin için ne yaptı",
            "Što je Auto Inbox napravio za tebe", "Wat Auto Inbox voor je deed", "Mit intézett el helyetted az Auto Inbox", "Cosa ha fatto Auto Inbox per te",
            "Auto Inbox が代わりにしたこと", "Auto Inbox сен үшін не істеді", "Auto Inbox가 대신 한 일", "Ce a făcut Auto Inbox pentru tine", "Čo za teba urobil Auto Inbox");
        public static readonly L10n JSummary = M(
            "Not delivered: <b>{0}</b> unneeded letters, <b>{1}</b> scout pitches.   Chat questions settled: <b>{2}</b>",
            "Не дійшло: <b>{0}</b> зайвих листів, <b>{1}</b> пропозицій скаута.   Питань у чаті вирішено: <b>{2}</b>",
            "Не дошло: <b>{0}</b> лишних писем, <b>{1}</b> предложений скаута.   Вопросов в чате решено: <b>{2}</b>",
            "Non reçus : <b>{0}</b> lettres inutiles, <b>{1}</b> propositions du recruteur.   Questions réglées : <b>{2}</b>",
            "Nicht zugestellt: <b>{0}</b> unnötige Mails, <b>{1}</b> Scout-Vorschläge.   Erledigte Chat-Fragen: <b>{2}</b>",
            "No entregados: <b>{0}</b> correos innecesarios, <b>{1}</b> propuestas del ojeador.   Preguntas resueltas: <b>{2}</b>",
            "Nie dotarło: <b>{0}</b> zbędnych wiadomości, <b>{1}</b> propozycji skauta.   Załatwione pytania: <b>{2}</b>",
            "Não entregues: <b>{0}</b> e-mails desnecessários, <b>{1}</b> sugestões do olheiro.   Perguntas resolvidas: <b>{2}</b>",
            "未送达：<b>{0}</b> 封无用邮件，<b>{1}</b> 条球探推荐。   已处理聊天问题：<b>{2}</b>",
            "Inte levererat: <b>{0}</b> onödiga brev, <b>{1}</b> scoutförslag.   Avklarade chattfrågor: <b>{2}</b>",
            "Ulaşmadı: <b>{0}</b> gereksiz e-posta, <b>{1}</b> scout önerisi.   Çözülen sohbet soruları: <b>{2}</b>",
            "Nije stiglo: <b>{0}</b> nepotrebnih pisama, <b>{1}</b> prijedloga skauta.   Riješena pitanja: <b>{2}</b>",
            "Niet bezorgd: <b>{0}</b> onnodige mails, <b>{1}</b> scoutvoorstellen.   Afgehandelde chatvragen: <b>{2}</b>",
            "Nem érkezett meg: <b>{0}</b> felesleges levél, <b>{1}</b> felderítői ajánlat.   Elintézett kérdések: <b>{2}</b>",
            "Non recapitate: <b>{0}</b> mail inutili, <b>{1}</b> proposte dell'osservatore.   Domande risolte: <b>{2}</b>",
            "届かなかったもの：不要なメール <b>{0}</b> 通、スカウトの提案 <b>{1}</b> 件。   処理したチャットの質問：<b>{2}</b>",
            "Жетпеді: <b>{0}</b> қажетсіз хат, <b>{1}</b> скаут ұсынысы.   Шешілген сұрақтар: <b>{2}</b>",
            "전달 안 됨: 불필요한 메일 <b>{0}</b>통, 스카우트 제안 <b>{1}</b>건.   처리한 채팅 질문: <b>{2}</b>",
            "Nelivrate: <b>{0}</b> e-mailuri inutile, <b>{1}</b> propuneri ale scouterului.   Întrebări rezolvate: <b>{2}</b>",
            "Nedoručené: <b>{0}</b> zbytočných správ, <b>{1}</b> návrhov skauta.   Vybavené otázky: <b>{2}</b>");
        public static readonly L10n JEmpty = M("Nothing yet. Play on, and every decision the mod makes for you shows up here.",
            "Поки нічого. Грай далі: кожне рішення, яке мод ухвалить за тебе, з'явиться тут.",
            "Пока ничего. Играй дальше: каждое решение, которое мод примет за тебя, появится здесь.",
            "Rien pour l'instant. Continue à jouer : chaque décision du mod apparaîtra ici.",
            "Noch nichts. Spiel weiter: Jede Entscheidung, die der Mod für dich trifft, erscheint hier.",
            "Nada todavía. Sigue jugando: cada decisión que tome el mod por ti aparecerá aquí.",
            "Na razie nic. Graj dalej: każda decyzja, którą mod podejmie za ciebie, pojawi się tutaj.",
            "Nada ainda. Continue jogando: cada decisão que o mod tomar por você aparece aqui.",
            "暂时没有。继续游戏，模组替你做的每个决定都会显示在这里。",
            "Inget än. Spela vidare: varje beslut modden tar åt dig visas här.",
            "Henüz bir şey yok. Oynamaya devam et: modun senin yerine verdiği her karar burada görünür.",
            "Još ništa. Igraj dalje: svaka odluka koju mod donese umjesto tebe pojavit će se ovdje.",
            "Nog niets. Speel verder: elke beslissing die de mod voor je neemt, verschijnt hier.",
            "Még semmi. Játssz tovább: a mod minden döntése itt jelenik meg.",
            "Ancora niente. Continua a giocare: ogni decisione che il mod prende per te apparirà qui.",
            "まだ何もありません。プレイを続けると、MODが代わりに決めたことがここに表示されます。",
            "Әзірге ештеңе жоқ. Ойнай бер: мод сен үшін қабылдаған әр шешім осында шығады.",
            "아직 없습니다. 계속 플레이하면 모드가 대신 내린 결정이 여기에 표시됩니다.",
            "Nimic încă. Joacă mai departe: fiecare decizie luată de mod pentru tine apare aici.",
            "Zatiaľ nič. Hraj ďalej: každé rozhodnutie, ktoré mod urobí za teba, sa zobrazí tu.");
        public static readonly L10n ShowBtn = M("Auto Inbox button in the top bar", "Кнопка Auto Inbox на верхній панелі", "Кнопка Auto Inbox на верхней панели",
            "Bouton Auto Inbox dans la barre du haut", "Auto-Inbox-Knopf in der oberen Leiste", "Botón de Auto Inbox en la barra superior", "Przycisk Auto Inbox na górnym pasku",
            "Botão do Auto Inbox na barra superior", "顶部栏的 Auto Inbox 按钮", "Auto Inbox-knapp i övre fältet", "Üst çubukta Auto Inbox düğmesi",
            "Gumb Auto Inbox na gornjoj traci", "Auto Inbox-knop in de bovenbalk", "Auto Inbox gomb a felső sávban", "Pulsante Auto Inbox nella barra in alto",
            "上部バーの Auto Inbox ボタン", "Жоғарғы жолақтағы Auto Inbox батырмасы", "상단 바의 Auto Inbox 버튼", "Butonul Auto Inbox în bara de sus", "Tlačidlo Auto Inbox v hornej lište");
        public static readonly L10n ShowBtnHint = M("Opens the list of what the mod decided for you", "Відкриває список того, що мод вирішив за тебе", "Открывает список того, что мод решил за тебя",
            "Ouvre la liste de ce que le mod a décidé pour toi", "Öffnet die Liste dessen, was der Mod für dich entschieden hat", "Abre la lista de lo que el mod decidió por ti", "Otwiera listę tego, co mod zdecydował za ciebie",
            "Abre a lista do que o mod decidiu por você", "打开模组替你做出的决定列表", "Öppnar listan över vad modden bestämt åt dig", "Modun senin yerine verdiği kararların listesini açar",
            "Otvara popis onoga što je mod odlučio za tebe", "Opent de lijst van wat de mod voor je besliste", "Megnyitja, mit döntött helyetted a mod", "Apre l'elenco di ciò che il mod ha deciso per te",
            "MODが代わりに決めたことの一覧を開く", "Мод сен үшін шешкен нәрселердің тізімін ашады", "모드가 대신 결정한 목록을 엽니다", "Deschide lista cu ce a decis modul pentru tine", "Otvorí zoznam toho, čo mod rozhodol za teba");
        public static readonly L10n TravelTickets = M("Standard tickets bought: {0}", "Куплено звичайні квитки: {0}", "Куплены обычные билеты: {0}",
            "Billets standard achetés : {0}", "Standardtickets gekauft: {0}", "Billetes estándar comprados: {0}", "Kupiono zwykłe bilety: {0}",
            "Passagens padrão compradas: {0}", "已购买普通机票：{0}", "Standardbiljetter köpta: {0}", "Standart bilet alındı: {0}",
            "Kupljene obične karte: {0}", "Standaardtickets gekocht: {0}", "Normál jegyek megvéve: {0}", "Biglietti standard acquistati: {0}",
            "通常の航空券を購入：{0}", "Қарапайым билеттер алынды: {0}", "일반 항공권 구매: {0}", "Bilete standard cumpărate: {0}", "Kúpené bežné lístky: {0}");
        public static readonly L10n TravelHotel = M("Standard hotel booked: {0}", "Заброньовано звичайний готель: {0}", "Забронирован обычный отель: {0}",
            "Hôtel standard réservé : {0}", "Standardhotel gebucht: {0}", "Hotel estándar reservado: {0}", "Zarezerwowano zwykły hotel: {0}",
            "Hotel padrão reservado: {0}", "已预订普通酒店：{0}", "Standardhotell bokat: {0}", "Standart otel ayrıldı: {0}",
            "Rezerviran običan hotel: {0}", "Standaardhotel geboekt: {0}", "Normál szálloda lefoglalva: {0}", "Hotel standard prenotato: {0}",
            "通常のホテルを予約：{0}", "Қарапайым қонақүй брондалды: {0}", "일반 호텔 예약: {0}", "Hotel standard rezervat: {0}", "Rezervovaný bežný hotel: {0}");
    }
}
