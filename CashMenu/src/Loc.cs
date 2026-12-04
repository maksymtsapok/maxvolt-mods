using MaxVolt;

namespace CashMenu
{
    // All on-screen words of Cash Menu. Keys are the hub language codes; English is the fallback.
    internal static class Loc
    {
        static L10n T(params string[] p)
        {
            // order: en uk ru fr de es pl pt zh sv tr hr nl hu it ja kk ko ro sk
            var l = new L10n();
            for (int i = 0; i < p.Length && i < Hub.Languages.Length; i++) l[Hub.Languages[i]] = p[i];
            return l;
        }

        public static string Get(L10n t) => t.Get(Hub.Lang);

        // ---- hub panel setting ----
        public static readonly L10n SetAch = T("Steam achievements while the mod is on", "Досягнення Steam, поки мод увімкнений", "Достижения Steam, пока мод включён",
            "Succès Steam quand le mod est actif", "Steam-Erfolge, während der Mod an ist", "Logros de Steam con el mod activado", "Osiągnięcia Steam przy włączonym modzie",
            "Conquistas da Steam com o mod ativado", "模组开启时的 Steam 成就", "Steam-prestationer när modden är på", "Mod açıkken Steam başarımları",
            "Steam postignuća dok je mod uključen", "Steam-prestaties terwijl de mod aan staat", "Steam-teljesítmények, amíg a mod be van kapcsolva",
            "Obiettivi Steam con la mod attiva", "MOD有効中のSteam実績", "Мод қосулы кезде Steam жетістіктері", "모드 사용 중 Steam 도전 과제",
            "Realizări Steam cât modul e pornit", "Steam úspechy, kým je mod zapnutý");

        public static readonly L10n SetAchHint = T("Off: the game gives no achievements while Cash Menu is on", "Вимкнено: гра не видає досягнень, поки Cash Menu увімкнений",
            "Выключено: игра не выдаёт достижений, пока Cash Menu включён", "Désactivé : aucun succès tant que Cash Menu est actif", "Aus: keine Erfolge, solange Cash Menu an ist",
            "Desactivado: no hay logros mientras Cash Menu esté activado", "Wyłączone: gra nie przyznaje osiągnięć, gdy Cash Menu jest włączone",
            "Desligado: o jogo não dá conquistas enquanto o Cash Menu estiver ativado", "关闭：Cash Menu 开启期间游戏不会解锁成就", "Av: inga prestationer medan Cash Menu är på",
            "Kapalı: Cash Menu açıkken oyun başarım vermez", "Isključeno: igra ne daje postignuća dok je Cash Menu uključen", "Uit: geen prestaties zolang Cash Menu aan staat",
            "Kikapcsolva: amíg a Cash Menu be van kapcsolva, nincs teljesítmény", "Disattivato: nessun obiettivo finché Cash Menu è attivo", "オフ：Cash Menu有効中は実績が解除されません",
            "Өшірулі: Cash Menu қосулы кезде ойын жетістік бермейді", "끔: Cash Menu 사용 중에는 도전 과제가 달성되지 않음", "Oprit: jocul nu dă realizări cât Cash Menu e pornit",
            "Vypnuté: kým je Cash Menu zapnutý, hra nedáva úspechy");

        // ---- why the window does not open ----
        public static readonly L10n NoCareer = T("Open a career first", "Спершу відкрий кар'єру", "Сначала открой карьеру", "Ouvre d'abord une carrière", "Öffne zuerst eine Karriere",
            "Abre primero una carrera", "Najpierw otwórz karierę", "Abra uma carreira primeiro", "请先打开生涯", "Öppna en karriär först", "Önce bir kariyer aç", "Prvo otvori karijeru",
            "Open eerst een carrière", "Előbb nyiss meg egy karriert", "Apri prima una carriera", "先にキャリアを開いてください", "Алдымен мансапты аш", "먼저 커리어를 여세요",
            "Deschide mai întâi o carieră", "Najprv otvor kariéru");

        public static readonly L10n DayRunning = T("Wait until the day is over", "Зачекай, поки мине день", "Подожди, пока пройдёт день", "Attends la fin de la journée",
            "Warte, bis der Tag vorbei ist", "Espera a que termine el día", "Poczekaj, aż dzień się skończy", "Espere o dia terminar", "请等待当天结束", "Vänta tills dagen är slut",
            "Gün bitene kadar bekle", "Pričekaj da dan završi", "Wacht tot de dag voorbij is", "Várd meg a nap végét", "Aspetta la fine della giornata", "1日の処理が終わるまでお待ちください",
            "Күн біткенше күт", "하루가 끝날 때까지 기다리세요", "Așteaptă să se termine ziua", "Počkaj, kým sa deň skončí");

        // ---- window ----
        public static readonly L10n YourTeam = T("Your team", "Твоя команда", "Твоя команда", "Ton équipe", "Dein Team", "Tu equipo", "Twoja drużyna", "Seu time", "你的战队",
            "Ditt lag", "Takımın", "Tvoj tim", "Jouw team", "A csapatod", "La tua squadra", "あなたのチーム", "Сенің командаң", "내 팀", "Echipa ta", "Tvoj tím");

        public static readonly L10n TotalMoney = T("Total money", "Усього грошей", "Всего денег", "Total", "Gesamt", "Dinero total", "Razem", "Total", "总资金", "Totalt",
            "Toplam para", "Ukupno novca", "Totaal", "Összesen", "Totale", "合計資金", "Барлық ақша", "총 자금", "Total", "Spolu");

        public static readonly L10n TabClub = T("Team", "Команда", "Команда", "Équipe", "Team", "Equipo", "Drużyna", "Time", "战队", "Lag", "Takım", "Tim", "Team", "Csapat",
            "Squadra", "チーム", "Команда", "팀", "Echipă", "Tím");

        public static readonly L10n TabAcademy = T("Academy", "Академія", "Академия", "Académie", "Akademie", "Academia", "Akademia", "Academia", "青训", "Akademi", "Akademi",
            "Akademija", "Academie", "Akadémia", "Accademia", "アカデミー", "Академия", "아카데미", "Academie", "Akadémia");

        public static readonly L10n Free = T("Free money", "Вільні гроші", "Свободные деньги", "Argent libre", "Freies Geld", "Dinero libre", "Wolne środki", "Dinheiro livre",
            "可分配资金", "Fria pengar", "Serbest para", "Slobodan novac", "Vrij geld", "Szabad pénz", "Denaro libero", "未割当資金", "Бос ақша", "미배정 자금", "Bani liberi", "Voľné peniaze");

        public static readonly L10n FreeHint = T("Not in any budget yet", "Ще не в бюджетах", "Ещё не в бюджетах", "Pas encore dans un budget", "Noch in keinem Budget", "Aún sin presupuesto",
            "Jeszcze poza budżetami", "Ainda fora dos orçamentos", "尚未分配到预算", "Inte i någon budget än", "Henüz bütçede değil", "Još nije u proračunu", "Nog in geen budget",
            "Még nincs keretben", "Non ancora nei budget", "まだ予算に未配分", "Әлі бюджетте емес", "아직 예산에 없음", "Încă în niciun buget", "Zatiaľ v žiadnom rozpočte");

        public static readonly L10n Transfer = T("Transfer budget", "Трансферний бюджет", "Трансферный бюджет", "Budget transferts", "Transferbudget", "Presupuesto de fichajes",
            "Budżet transferowy", "Orçamento de transferências", "转会预算", "Transferbudget", "Transfer bütçesi", "Proračun za transfere", "Transferbudget", "Átigazolási keret",
            "Budget trasferimenti", "移籍予算", "Трансфер бюджеті", "이적 예산", "Buget de transferuri", "Prestupový rozpočet");

        public static readonly L10n TransferHint = T("Buying players", "Купівля гравців", "Покупка игроков", "Achat de joueurs", "Spielerkäufe", "Fichar jugadores", "Kupno graczy",
            "Compra de jogadores", "购买选手", "Köpa spelare", "Oyuncu alımı", "Kupnja igrača", "Spelers kopen", "Játékosvásárlás", "Acquisto giocatori", "選手の獲得",
            "Ойыншы сатып алу", "선수 영입", "Cumpărare jucători", "Nákup hráčov");

        public static readonly L10n Wage = T("Wage budget", "Бюджет зарплат", "Бюджет зарплат", "Budget salaires", "Gehaltsbudget", "Presupuesto salarial", "Budżet płacowy",
            "Orçamento salarial", "薪资预算", "Lönebudget", "Maaş bütçesi", "Proračun za plaće", "Salarisbudget", "Fizetési keret", "Budget stipendi", "給与予算", "Жалақы бюджеті",
            "급여 예산", "Buget de salarii", "Mzdový rozpočet");

        public static readonly L10n WageHint = T("Salaries of players and staff", "Зарплати гравців і персоналу", "Зарплаты игроков и персонала", "Salaires des joueurs et du staff",
            "Gehälter von Spielern und Staff", "Sueldos de jugadores y staff", "Pensje graczy i sztabu", "Salários de jogadores e staff", "选手和员工薪资", "Löner för spelare och personal",
            "Oyuncu ve personel maaşları", "Plaće igrača i osoblja", "Salarissen van spelers en staf", "Játékosok és stáb fizetése", "Stipendi di giocatori e staff", "選手とスタッフの給与",
            "Ойыншылар мен қызметкерлер жалақысы", "선수와 스태프 급여", "Salariile jucătorilor și staffului", "Platy hráčov a personálu");

        public static readonly L10n Operational = T("Operational budget", "Операційний бюджет", "Операционный бюджет", "Budget opérationnel", "Betriebsbudget", "Presupuesto operativo",
            "Budżet operacyjny", "Orçamento operacional", "运营预算", "Driftsbudget", "Operasyon bütçesi", "Operativni proračun", "Operationeel budget", "Működési keret",
            "Budget operativo", "運営予算", "Операциялық бюджет", "운영 예산", "Buget operațional", "Prevádzkový rozpočet");

        public static readonly L10n OperationalHint = T("Bootcamp, devices, travel", "Буткемп, обладнання, поїздки", "Буткемп, оборудование, поездки", "Bootcamp, matériel, voyages",
            "Bootcamp, Geräte, Reisen", "Bootcamp, equipo, viajes", "Bootcamp, sprzęt, podróże", "Bootcamp, equipamento, viagens", "训练营、设备、差旅", "Bootcamp, utrustning, resor",
            "Kamp, ekipman, seyahat", "Bootcamp, oprema, putovanja", "Bootcamp, apparatuur, reizen", "Bootcamp, eszközök, utazás", "Bootcamp, attrezzatura, viaggi",
            "ブートキャンプ・機材・遠征", "Буткемп, жабдық, сапарлар", "부트캠프, 장비, 이동", "Bootcamp, echipamente, călătorii", "Bootcamp, vybavenie, cesty");

        public static readonly L10n Marketing = T("Marketing budget", "Маркетинговий бюджет", "Маркетинговый бюджет", "Budget marketing", "Marketingbudget", "Presupuesto de marketing",
            "Budżet marketingowy", "Orçamento de marketing", "营销预算", "Marknadsbudget", "Pazarlama bütçesi", "Marketinški proračun", "Marketingbudget", "Marketingkeret",
            "Budget marketing", "マーケティング予算", "Маркетинг бюджеті", "마케팅 예산", "Buget de marketing", "Marketingový rozpočet");

        public static readonly L10n MarketingHint = T("Fans and media", "Фанати й медіа", "Фанаты и медиа", "Fans et médias", "Fans und Medien", "Fans y medios", "Fani i media",
            "Fãs e mídia", "粉丝和媒体", "Fans och media", "Hayranlar ve medya", "Navijači i mediji", "Fans en media", "Rajongók és média", "Fan e media", "ファンとメディア",
            "Жанкүйерлер мен медиа", "팬과 미디어", "Fani și media", "Fanúšikovia a médiá");

        public static readonly L10n ModeAdd = T("Add", "Додати", "Добавить", "Ajouter", "Hinzufügen", "Añadir", "Dodaj", "Adicionar", "增加", "Lägg till", "Ekle", "Dodaj",
            "Toevoegen", "Hozzáad", "Aggiungi", "追加", "Қосу", "추가", "Adaugă", "Pridať");

        public static readonly L10n ModeSet = T("Set exactly", "Встановити рівно", "Установить ровно", "Fixer à", "Genau setzen", "Fijar en", "Ustaw na", "Definir em", "设为",
            "Sätt till", "Tam ayarla", "Postavi na", "Precies instellen", "Pontosan beállít", "Imposta a", "指定額にする", "Дәл орнату", "정확히 설정", "Setează la", "Nastaviť na");

        public static readonly L10n ApplySet = T("Set", "Встановити", "Установить", "Appliquer", "Setzen", "Fijar", "Ustaw", "Definir", "设定", "Sätt", "Ayarla", "Postavi",
            "Instellen", "Beállít", "Imposta", "設定", "Орнату", "설정", "Setează", "Nastaviť");

        public static readonly L10n Undo = T("Undo last", "Скасувати останнє", "Отменить последнее", "Annuler la dernière", "Letzte rückgängig", "Deshacer la última",
            "Cofnij ostatnią", "Desfazer a última", "撤销上一步", "Ångra senaste", "Sonuncuyu geri al", "Poništi zadnje", "Laatste ongedaan", "Utolsó visszavonása",
            "Annulla l'ultima", "直前を取り消す", "Соңғысын болдырмау", "마지막 취소", "Anulează ultima", "Vrátiť poslednú");

        public static readonly L10n AmountHint = T("Amount", "Сума", "Сумма", "Montant", "Betrag", "Cantidad", "Kwota", "Valor", "金额", "Belopp", "Tutar", "Iznos", "Bedrag",
            "Összeg", "Importo", "金額", "Сома", "금액", "Sumă", "Suma");

        // quick amounts: the short international form, words only where it reads better
        public static readonly L10n K100 = T("100K", "100 тис.", "100 тыс.", "100K", "100K", "100K", "100K", "100K", "10万", "100K", "100K", "100K", "100K", "100K", "100K",
            "10万", "100 мың");
        public static readonly L10n M1 = T("1M", "1 млн", "1 млн", "1M", "1M", "1M", "1M", "1M", "100万", "1M", "1M", "1M", "1M", "1M", "1M", "100万", "1 млн");
        public static readonly L10n M10 = T("10M", "10 млн", "10 млн", "10M", "10M", "10M", "10M", "10M", "1000万", "10M", "10M", "10M", "10M", "10M", "10M", "1000万", "10 млн");
        public static readonly L10n M100 = T("100M", "100 млн", "100 млн", "100M", "100M", "100M", "100M", "100M", "1亿", "100M", "100M", "100M", "100M", "100M", "100M", "1億", "100 млн");

        public static readonly L10n Max = T("Maximum", "Максимум", "Максимум", "Maximum", "Maximum", "Máximo", "Maksimum", "Máximo", "最大", "Max", "Maksimum", "Maksimum",
            "Maximum", "Maximum", "Massimo", "最大", "Максимум", "최대", "Maxim", "Maximum");

        public static readonly L10n Capped = T("A purse holds at most {0}; the amount was cut.", "В одному гаманці не більше {0}; суму обрізано.",
            "В одном кошельке не больше {0}; сумма обрезана.", "Maximum {0} par caisse ; montant réduit.", "Höchstens {0} pro Kasse; Betrag gekürzt.",
            "Máximo {0} por caja; cantidad recortada.", "Maks. {0} na kasę; kwotę obcięto.", "Máximo de {0} por caixa; valor reduzido.", "每个资金池最多 {0}，金额已截断。",
            "Högst {0} per kassa; beloppet kapades.", "Kasa başına en fazla {0}; tutar kısaltıldı.", "Najviše {0} po blagajni; iznos je skraćen.",
            "Maximaal {0} per kas; bedrag ingekort.", "Kasszánként legfeljebb {0}; az összeg csökkentve.", "Massimo {0} per cassa; importo ridotto.",
            "1つの資金は最大{0}。金額を調整しました。", "Бір әмиянда ең көбі {0}; сома қысқартылды.", "자금 합계는 최대 {0}입니다. 금액을 줄였습니다.",
            "Maximum {0} pe casă; suma a fost redusă.", "Najviac {0} na pokladňu; suma bola skrátená.");

        public static readonly L10n JournalTitle = T("CHANGES THIS SESSION", "ЗМІНИ ЗА ЦЕЙ ЗАПУСК", "ИЗМЕНЕНИЯ ЗА ЭТОТ ЗАПУСК", "MODIFICATIONS DE CETTE SESSION",
            "ÄNDERUNGEN DIESER SITZUNG", "CAMBIOS DE ESTA SESIÓN", "ZMIANY W TEJ SESJI", "ALTERAÇÕES DESTA SESSÃO", "本次运行的更改", "ÄNDRINGAR DENNA SESSION",
            "BU OTURUMDAKİ DEĞİŞİKLİKLER", "PROMJENE U OVOJ SESIJI", "WIJZIGINGEN DEZE SESSIE", "A MOSTANI VÁLTOZÁSOK", "MODIFICHE DI QUESTA SESSIONE", "今回の変更",
            "ОСЫ ІСКЕ ҚОСУДАҒЫ ӨЗГЕРІСТЕР", "이번 실행의 변경", "MODIFICĂRI ÎN ACEASTĂ SESIUNE", "ZMENY V TEJTO RELÁCII");

        public static readonly L10n JournalEmpty = T("Nothing changed yet", "Ще нічого не змінено", "Пока ничего не изменено", "Rien de modifié pour l'instant", "Noch nichts geändert",
            "Aún no hay cambios", "Na razie bez zmian", "Nada alterado ainda", "暂无更改", "Inget ändrat än", "Henüz değişiklik yok", "Još ništa nije promijenjeno",
            "Nog niets gewijzigd", "Még nincs változás", "Ancora nessuna modifica", "まだ変更はありません", "Әзірге өзгеріс жоқ", "아직 변경 없음", "Nicio modificare încă",
            "Zatiaľ bez zmien");

        public static readonly L10n AchLabel = T("Steam achievements", "Досягнення Steam", "Достижения Steam", "Succès Steam", "Steam-Erfolge", "Logros de Steam", "Osiągnięcia Steam",
            "Conquistas da Steam", "Steam 成就", "Steam-prestationer", "Steam başarımları", "Steam postignuća", "Steam-prestaties", "Steam-teljesítmények", "Obiettivi Steam",
            "Steam実績", "Steam жетістіктері", "Steam 도전 과제", "Realizări Steam", "Steam úspechy");

        public static readonly L10n AchAllowed = T("allowed", "дозволені", "разрешены", "autorisés", "erlaubt", "permitidos", "dozwolone", "permitidas", "允许", "tillåtna", "açık",
            "dopuštena", "toegestaan", "engedélyezve", "consentiti", "許可", "рұқсат", "허용", "permise", "povolené");

        public static readonly L10n AchOff = T("off while the mod is on", "вимкнені, поки мод увімкнений", "выключены, пока мод включён", "désactivés tant que le mod est actif",
            "aus, solange der Mod an ist", "desactivados con el mod activo", "wyłączone przy włączonym modzie", "desligadas com o mod ativado", "模组开启时关闭",
            "av medan modden är på", "mod açıkken kapalı", "isključena dok je mod uključen", "uit zolang de mod aan staat", "kikapcsolva, amíg a mod be van kapcsolva",
            "disattivati con la mod attiva", "MOD有効中は無効", "мод қосулы кезде өшірулі", "모드 사용 중 꺼짐", "oprite cât modul e pornit", "vypnuté, kým je mod zapnutý");

        public static readonly L10n SaveNote = T("The game saves the money itself", "Гра збереже гроші сама", "Игра сохранит деньги сама", "Le jeu sauvegarde l'argent lui-même",
            "Das Spiel speichert das Geld selbst", "El juego guarda el dinero solo", "Gra sama zapisze pieniądze", "O jogo salva o dinheiro sozinho", "游戏会自动保存资金",
            "Spelet sparar pengarna själv", "Oyun parayı kendisi kaydeder", "Igra sama sprema novac", "Het spel slaat het geld zelf op", "A játék magától menti a pénzt",
            "Il gioco salva il denaro da solo", "お金はゲームが自動で保存します", "Ойын ақшаны өзі сақтайды", "자금은 게임이 알아서 저장합니다", "Jocul salvează banii singur",
            "Hra peniaze uloží sama");

        public static readonly L10n Undone = T("Undone: {0} is {1} again", "Скасовано: {0} знову {1}", "Отменено: {0} снова {1}", "Annulé : {0} revient à {1}",
            "Rückgängig: {0} wieder {1}", "Deshecho: {0} vuelve a {1}", "Cofnięto: {0} znów {1}", "Desfeito: {0} volta a {1}", "已撤销：{0} 恢复为 {1}", "Ångrat: {0} är {1} igen",
            "Geri alındı: {0} yine {1}", "Poništeno: {0} opet {1}", "Ongedaan: {0} weer {1}", "Visszavonva: {0} ismét {1}", "Annullato: {0} torna a {1}",
            "取り消し：{0}は{1}に戻りました", "Болдырылмады: {0} қайтадан {1}", "취소됨: {0} 다시 {1}", "Anulat: {0} din nou {1}", "Vrátené: {0} znova {1}");

        public static L10n Name(BudgetType t) => t switch
        {
            BudgetType.UNALLOCATED => Free,
            BudgetType.TRANSFER => Transfer,
            BudgetType.WAGE => Wage,
            BudgetType.OPERATIONAL => Operational,
            _ => Marketing,
        };

        public static L10n Hint(BudgetType t) => t switch
        {
            BudgetType.UNALLOCATED => FreeHint,
            BudgetType.TRANSFER => TransferHint,
            BudgetType.WAGE => WageHint,
            BudgetType.OPERATIONAL => OperationalHint,
            _ => MarketingHint,
        };
    }
}
