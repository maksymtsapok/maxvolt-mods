using System;
using System.Collections.Generic;
using System.Globalization;

namespace AutoSponsors
{
    // Notification text in the game's 11 languages. The language follows the game setting.
    // Role, attribute and sponsor-category names are taken from the game itself, so they match its UI.
    internal static class Loc
    {
        // {0}.. placeholders per key:
        // status  : mine, max, paying, waiting          status2 : best tier, team rating
        // em      : role, attribute, value, chance       noem    : role, chance
        // offer   : sponsor, tier, category, quest rewards in thousands, chance
        // signed  : sponsor, tier, category              refused : sponsor
        // claimed : sponsor, what ("$33,000" or the device text)
        // rotate  : sponsor                           equipped: device, old rating, new rating
        static readonly Dictionary<string, Dictionary<string, string>> T = new()
        {
            ["en"] = new()
            {
                ["status"] = "Sponsors {0}/{1}: {2} paying, {3} pending",
                ["status2"] = "Top tier you can sign: {0} (rating {1})",
                ["em"] = "Chance of a yes: {3}% ({1} {2})",
                ["noem"] = "No {0}: only {1}% say yes",
                ["offer"] = "Offer to {0} ({1}): ${3}k in quests, {4}%",
                ["signed"] = "{0} signed ({1}, {2})",
                ["refused"] = "{0} said no. Next one up",
                ["claimed"] = "{0}: +{1}",
                ["device"] = "bootcamp device",
                ["rotate"] = "{0} is used up. Signing a fresh one",
                ["equipped"] = "Equipped {0}: {1} → {2}",
                ["nocareer"] = "Load a career first",
            },
            ["uk"] = new()
            {
                ["status"] = "Спонсори {0}/{1}: платять {2}, чекаємо {3}",
                ["status2"] = "Вам доступний рівень до {0} (рейтинг {1})",
                ["em"] = "Шанс на згоду: {3}% ({1} {2})",
                ["noem"] = "{0} немає: згода лише в {1}%",
                ["offer"] = "Пропозиція для {0} ({1}): завдання на ${3}k, {4}%",
                ["signed"] = "{0}: підписано ({1}, {2})",
                ["refused"] = "{0} відмовили. Пишемо наступному",
                ["claimed"] = "{0}: +{1}",
                ["device"] = "девайс у буткемп",
                ["rotate"] = "{0}: завдання скінчились. Беремо свіжого",
                ["equipped"] = "Поставили {0}: {1} → {2}",
                ["nocareer"] = "Завантажте кар'єру",
            },
            ["ru"] = new()
            {
                ["status"] = "Спонсоры {0}/{1}: платят {2}, ждём {3}",
                ["status2"] = "Вам доступен уровень до {0} (рейтинг {1})",
                ["em"] = "Шанс на согласие: {3}% ({1} {2})",
                ["noem"] = "{0} нет: согласие лишь в {1}%",
                ["offer"] = "Предложение для {0} ({1}): задания на ${3}k, {4}%",
                ["signed"] = "{0}: подписано ({1}, {2})",
                ["refused"] = "{0} отказали. Пишем следующему",
                ["claimed"] = "{0}: +{1}",
                ["device"] = "девайс в буткемп",
                ["rotate"] = "{0}: задания кончились. Берём нового",
                ["equipped"] = "Поставили {0}: {1} → {2}",
                ["nocareer"] = "Загрузите карьеру",
            },
            ["fr"] = new()
            {
                ["status"] = "Sponsors {0}/{1} : {2} paient, {3} en attente",
                ["status2"] = "Niveau max accessible : {0} (note {1})",
                ["em"] = "Chances d'un oui : {3} % ({1} {2})",
                ["noem"] = "Pas de {0} : seulement {1} % de oui",
                ["offer"] = "Offre à {0} ({1}) : {3} k$ de missions, {4} %",
                ["signed"] = "{0} a signé ({1}, {2})",
                ["refused"] = "{0} a refusé. Au suivant",
                ["claimed"] = "{0} : +{1}",
                ["device"] = "équipement de bootcamp",
                ["rotate"] = "{0} n'a plus rien à offrir. On en signe un nouveau",
                ["equipped"] = "Installé : {0} ({1} → {2})",
                ["nocareer"] = "Chargez une carrière",
            },
            ["de"] = new()
            {
                ["status"] = "Sponsoren {0}/{1}: {2} zahlen, {3} offen",
                ["status2"] = "Höchste Stufe für euch: {0} (Rating {1})",
                ["em"] = "Chance auf Zusage: {3} % ({1} {2})",
                ["noem"] = "Kein {0}: nur {1} % sagen zu",
                ["offer"] = "Angebot an {0} ({1}): Aufgaben für {3}k $, {4} %",
                ["signed"] = "{0} hat unterschrieben ({1}, {2})",
                ["refused"] = "{0} hat abgesagt. Der Nächste",
                ["claimed"] = "{0}: +{1}",
                ["device"] = "Gerät fürs Bootcamp",
                ["rotate"] = "{0} ist ausgeschöpft. Ein neuer kommt",
                ["equipped"] = "Eingebaut: {0} ({1} → {2})",
                ["nocareer"] = "Lade eine Karriere",
            },
            ["es"] = new()
            {
                ["status"] = "Patrocinadores {0}/{1}: {2} pagan, {3} pendientes",
                ["status2"] = "Nivel más alto a tu alcance: {0} (valoración {1})",
                ["em"] = "Probabilidad de un sí: {3} % ({1} {2})",
                ["noem"] = "Sin {0}: solo un {1} % dice que sí",
                ["offer"] = "Oferta a {0} ({1}): misiones por {3}k $, {4} %",
                ["signed"] = "{0} ha firmado ({1}, {2})",
                ["refused"] = "{0} ha dicho que no. Al siguiente",
                ["claimed"] = "{0}: +{1}",
                ["device"] = "dispositivo para el bootcamp",
                ["rotate"] = "{0} ya no da más. Fichamos uno nuevo",
                ["equipped"] = "Instalado: {0} ({1} → {2})",
                ["nocareer"] = "Carga una partida",
            },
            ["pl"] = new()
            {
                ["status"] = "Sponsorzy {0}/{1}: płaci {2}, czeka {3}",
                ["status2"] = "Najwyższy dostępny poziom: {0} (ocena {1})",
                ["em"] = "Szansa na zgodę: {3}% ({1} {2})",
                ["noem"] = "{0}: brak. Zgoda tylko w {1}%",
                ["offer"] = "Oferta dla {0} ({1}): zadania za {3} tys. $, {4}%",
                ["signed"] = "Umowa podpisana: {0} ({1}, {2})",
                ["refused"] = "Odmowa: {0}. Następny",
                ["claimed"] = "{0}: +{1}",
                ["device"] = "sprzęt do bootcampu",
                ["rotate"] = "{0}: zadania wykonane. Bierzemy nowego",
                ["equipped"] = "Założone: {0} ({1} → {2})",
                ["nocareer"] = "Wczytaj karierę",
            },
            ["pt"] = new()
            {
                ["status"] = "Patrocinadores {0}/{1}: {2} pagando, {3} aguardando",
                ["status2"] = "Maior nível ao seu alcance: {0} (nota {1})",
                ["em"] = "Chance de um sim: {3}% ({1} {2})",
                ["noem"] = "Sem {0}: só {1}% dizem sim",
                ["offer"] = "Proposta para {0} ({1}): US$ {3} mil em missões, {4}%",
                ["signed"] = "Contrato assinado: {0} ({1}, {2})",
                ["refused"] = "{0} recusou. Próximo",
                ["claimed"] = "{0}: +{1}",
                ["device"] = "equipamento para o bootcamp",
                ["rotate"] = "{0} já deu o que tinha. Assinando um novo",
                ["equipped"] = "Equipado: {0} ({1} → {2})",
                ["nocareer"] = "Carregue uma carreira",
            },
            ["zh"] = new()
            {
                ["status"] = "赞助商 {0}/{1}：{2} 家在付款，{3} 家待回复",
                ["status2"] = "可签约最高等级：{0}（评分 {1}）",
                ["em"] = "同意概率：{3}%（{1} {2}）",
                ["noem"] = "没有{0}：只有 {1}% 会同意",
                ["offer"] = "向 {0} 报价（{1}）：任务奖励 ${3}k，{4}%",
                ["signed"] = "{0} 已签约（{1}，{2}）",
                ["refused"] = "{0} 拒绝了，换下一家",
                ["claimed"] = "{0}：+{1}",
                ["device"] = "训练营设备",
                ["rotate"] = "{0} 的任务已完成，改签新赞助商",
                ["equipped"] = "已装备 {0}：{1} → {2}",
                ["nocareer"] = "请先载入生涯",
            },
            ["sv"] = new()
            {
                ["status"] = "Sponsorer {0}/{1}: {2} betalar, {3} väntar",
                ["status2"] = "Högsta nivå ni kan få: {0} (betyg {1})",
                ["em"] = "Chans till ja: {3} % ({1} {2})",
                ["noem"] = "Ingen {0}: bara {1} % säger ja",
                ["offer"] = "Erbjudande till {0} ({1}): uppdrag för {3}k $, {4} %",
                ["signed"] = "{0} har skrivit på ({1}, {2})",
                ["refused"] = "{0} sa nej. Nästa",
                ["claimed"] = "{0}: +{1}",
                ["device"] = "pryl till bootcampet",
                ["rotate"] = "{0} är förbrukad. Vi skriver med en ny",
                ["equipped"] = "Installerad: {0} ({1} → {2})",
                ["nocareer"] = "Ladda en karriär",
            },
            ["tr"] = new()
            {
                ["status"] = "Sponsorlar {0}/{1}: {2} ödüyor, {3} bekliyor",
                ["status2"] = "Alabileceğiniz en yüksek seviye: {0} (puan {1})",
                ["em"] = "Kabul ihtimali: %{3} ({1} {2})",
                ["noem"] = "{0} yok: kabul ihtimali sadece %{1}",
                ["offer"] = "Teklif: {0} ({1}), {3}k $ görev ödülü, %{4}",
                ["signed"] = "Sözleşme imzalandı: {0} ({1}, {2})",
                ["refused"] = "{0} reddetti. Sıradaki",
                ["claimed"] = "{0}: +{1}",
                ["device"] = "bootcamp ekipmanı",
                ["rotate"] = "{0} tükendi. Yenisiyle imzalanıyor",
                ["equipped"] = "Takıldı: {0} ({1} → {2})",
                ["nocareer"] = "Önce bir kariyer yükleyin",
            },
            ["hr"] = new()
            {
                ["status"] = "Sponzori {0}/{1}: plaća {2}, čeka se {3}",
                ["status2"] = "Najviša dostupna razina: {0} (ocjena {1})",
                ["em"] = "Šansa za pristanak: {3}% ({1} {2})",
                ["noem"] = "{0}: nema ga. Pristanak samo u {1}%",
                ["offer"] = "Ponuda za {0} ({1}): zadaci za ${3}k, {4}%",
                ["signed"] = "Ugovor potpisan: {0} ({1}, {2})",
                ["refused"] = "Odbijeno: {0}. Idemo na sljedećeg",
                ["claimed"] = "{0}: +{1}",
                ["device"] = "oprema za bootcamp",
                ["rotate"] = "{0}: zadaci gotovi. Uzimamo novog",
                ["equipped"] = "Postavljeno: {0} ({1} → {2})",
                ["nocareer"] = "Učitaj karijeru",
            },
            ["nl"] = new()
            {
                ["status"] = "Sponsors {0}/{1}: {2} betalen, {3} wachten",
                ["status2"] = "Hoogste haalbare tier: {0} (rating {1})",
                ["em"] = "Kans op een ja: {3}% ({1} {2})",
                ["noem"] = "Geen {0}: maar {1}% zegt ja",
                ["offer"] = "Aanbod aan {0} ({1}): quests voor ${3}k, {4}%",
                ["signed"] = "{0} heeft getekend ({1}, {2})",
                ["refused"] = "{0} zei nee. Op naar de volgende",
                ["claimed"] = "{0}: +{1}",
                ["device"] = "apparaat voor de bootcamp",
                ["rotate"] = "{0} is uitgeput. Er komt een nieuwe",
                ["equipped"] = "Geïnstalleerd: {0} ({1} → {2})",
                ["nocareer"] = "Laad eerst een carrière",
            },
            ["hu"] = new()
            {
                ["status"] = "Szponzorok {0}/{1}: fizet {2}, válaszra vár {3}",
                ["status2"] = "Elérhető legmagasabb szint: {0} (értékelés {1})",
                ["em"] = "Igen esélye: {3}% ({1} {2})",
                ["noem"] = "Nincs {0}: csak {1}% mond igent",
                ["offer"] = "Ajánlat: {0} ({1}), ${3}k küldetésjutalom, {4}%",
                ["signed"] = "Szerződés aláírva: {0} ({1}, {2})",
                ["refused"] = "{0} nemet mondott. Jöhet a következő",
                ["claimed"] = "{0}: +{1}",
                ["device"] = "eszköz a bootcampbe",
                ["rotate"] = "{0} kimerült. Jön egy új",
                ["equipped"] = "Felszerelve: {0} ({1} → {2})",
                ["nocareer"] = "Előbb tölts be egy karriert",
            },
            ["it"] = new()
            {
                ["status"] = "Sponsor {0}/{1}: {2} pagano, {3} in attesa",
                ["status2"] = "Livello più alto raggiungibile: {0} (valutazione {1})",
                ["em"] = "Probabilità di un sì: {3}% ({1} {2})",
                ["noem"] = "Nessun {0}: solo il {1}% dice sì",
                ["offer"] = "Offerta a {0} ({1}): missioni per ${3}k, {4}%",
                ["signed"] = "{0} ha firmato ({1}, {2})",
                ["refused"] = "{0} ha rifiutato. Avanti il prossimo",
                ["claimed"] = "{0}: +{1}",
                ["device"] = "dispositivo per il bootcamp",
                ["rotate"] = "{0} non ha più nulla da dare. Ne firmiamo uno nuovo",
                ["equipped"] = "Installato: {0} ({1} → {2})",
                ["nocareer"] = "Carica una carriera",
            },
            ["ja"] = new()
            {
                ["status"] = "スポンサー {0}/{1}：支払い中 {2}、返答待ち {3}",
                ["status2"] = "契約可能な最高ランク：{0}（評価 {1}）",
                ["em"] = "承諾率：{3}%（{1} {2}）",
                ["noem"] = "{0}がいないため承諾率は{1}%のみ",
                ["offer"] = "{0}にオファー（{1}）：クエスト報酬 ${3}k、{4}%",
                ["signed"] = "{0}と契約（{1}、{2}）",
                ["refused"] = "{0}に断られた。次へ",
                ["claimed"] = "{0}：+{1}",
                ["device"] = "ブートキャンプ用機材",
                ["rotate"] = "{0}のクエスト完了。新しいスポンサーと契約",
                ["equipped"] = "装備：{0}（{1} → {2}）",
                ["nocareer"] = "キャリアを読み込んでください",
            },
            ["kk"] = new()
            {
                ["status"] = "Демеушілер {0}/{1}: төлейтіні {2}, жауап күтілуде {3}",
                ["status2"] = "Қолжетімді ең жоғары деңгей: {0} (рейтинг {1})",
                ["em"] = "Келісу ықтималдығы: {3}% ({1} {2})",
                ["noem"] = "{0} жоқ: тек {1}% келіседі",
                ["offer"] = "Ұсыныс: {0} ({1}), тапсырмалар ${3}k, {4}%",
                ["signed"] = "Келісімшарт жасалды: {0} ({1}, {2})",
                ["refused"] = "{0} бас тартты. Келесісіне жазамыз",
                ["claimed"] = "{0}: +{1}",
                ["device"] = "буткемпке құрылғы",
                ["rotate"] = "{0}: тапсырмалар бітті. Жаңасын аламыз",
                ["equipped"] = "Орнатылды: {0} ({1} → {2})",
                ["nocareer"] = "Мансапты жүктеңіз",
            },
            ["ko"] = new()
            {
                ["status"] = "스폰서 {0}/{1}: 지급 중 {2}, 답변 대기 {3}",
                ["status2"] = "계약 가능한 최고 등급: {0} (평점 {1})",
                ["em"] = "수락 확률: {3}% ({1} {2})",
                ["noem"] = "{0} 없음: 수락 확률 {1}%뿐",
                ["offer"] = "{0}에 제안 ({1}): 퀘스트 보상 ${3}k, {4}%",
                ["signed"] = "{0} 계약 완료 ({1}, {2})",
                ["refused"] = "{0} 거절. 다음 스폰서로",
                ["claimed"] = "{0}: +{1}",
                ["device"] = "부트캠프 장비",
                ["rotate"] = "{0} 퀘스트 완료. 새 스폰서와 계약",
                ["equipped"] = "장착: {0} ({1} → {2})",
                ["nocareer"] = "커리어를 먼저 불러오세요",
            },
            ["ro"] = new()
            {
                ["status"] = "Sponsori {0}/{1}: plătesc {2}, în așteptare {3}",
                ["status2"] = "Cel mai înalt nivel posibil: {0} (rating {1})",
                ["em"] = "Șansa unui da: {3}% ({1} {2})",
                ["noem"] = "Fără {0}: doar {1}% spun da",
                ["offer"] = "Ofertă pentru {0} ({1}): misiuni de ${3}k, {4}%",
                ["signed"] = "Contract semnat: {0} ({1}, {2})",
                ["refused"] = "{0} a refuzat. Trecem la următorul",
                ["claimed"] = "{0}: +{1}",
                ["device"] = "dispozitiv pentru bootcamp",
                ["rotate"] = "{0} s-a epuizat. Semnăm cu unul nou",
                ["equipped"] = "Echipat: {0} ({1} → {2})",
                ["nocareer"] = "Încarcă o carieră",
            },
            ["sk"] = new()
            {
                ["status"] = "Sponzori {0}/{1}: platí {2}, čaká {3}",
                ["status2"] = "Najvyššia dostupná úroveň: {0} (hodnotenie {1})",
                ["em"] = "Šanca na súhlas: {3}% ({1} {2})",
                ["noem"] = "{0}: chýba. Súhlas len v {1}%",
                ["offer"] = "Ponuka pre {0} ({1}): úlohy za ${3}k, {4}%",
                ["signed"] = "Zmluva podpísaná: {0} ({1}, {2})",
                ["refused"] = "Odmietnuté: {0}. Ideme ďalej",
                ["claimed"] = "{0}: +{1}",
                ["device"] = "zariadenie do bootcampu",
                ["rotate"] = "{0}: úlohy hotové. Berieme nového",
                ["equipped"] = "Nasadené: {0} ({1} → {2})",
                ["nocareer"] = "Načítaj kariéru",
            },
        };

        static string _lang;
        static string[] _typeNames;

        public static string Lang
        {
            get
            {
                var l = MaxVolt.Hub.Lang;
                if (l != _lang) { _lang = l; _typeNames = null; }
                return l;
            }
        }

        public static string F(string key, params object[] args)
        {
            var lang = Lang;
            if (!T[lang].TryGetValue(key, out var fmt)) fmt = T["en"][key];
            try { return string.Format(CultureInfo.InvariantCulture, fmt, args); }
            catch { return string.Format(CultureInfo.InvariantCulture, T["en"][key], args); }
        }

        public static string RoleEventManager()
        {
            try { var s = TrainingWindow.GetLocalizedRoleName(StaffRole.EventManager); if (!string.IsNullOrWhiteSpace(s)) return s; } catch { }
            return "Event Manager";
        }

        public static string AttrEventOrganization()
        {
            try { var s = GlossaryPage.AttributeName(AttributeType.Eventorganization); if (!string.IsNullOrWhiteSpace(s)) return s; } catch { }
            try { var s = AttributesDictionary.GetName(AttributeType.Eventorganization); if (!string.IsNullOrWhiteSpace(s)) return s; } catch { }
            return "Event organisation";
        }

        // Localized sponsor category name as the game shows it in the sponsor filters.
        public static string Category(SponsorType t)
        {
            try
            {
                if (_typeNames == null)
                {
                    var arr = SponsorFilter.BuildTypeNames();
                    int n = Enum.GetValues(typeof(SponsorType)).Length;
                    if (arr != null && (arr.Length == n || arr.Length == n + 1))
                    {
                        int off = arr.Length - n; // first entry may be "All"
                        _typeNames = new string[n];
                        for (int i = 0; i < n; i++) _typeNames[i] = arr[i + off];
                    }
                    else _typeNames = Array.Empty<string>();
                }
                int idx = (int)t;
                if (idx < _typeNames.Length && !string.IsNullOrWhiteSpace(_typeNames[idx])) return _typeNames[idx];
            }
            catch { _typeNames = Array.Empty<string>(); }
            return t.ToString();
        }
    }
}
