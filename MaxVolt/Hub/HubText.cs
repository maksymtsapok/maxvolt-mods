using System.Collections.Generic;

namespace MaxVolt
{
    // Hub UI text. Notifications and settings of each mod are translated by the mod itself.
    internal static class HubText
    {
        public const string DonatelloUrl = "https://donatello.to/maksymtsapok";
        public const string InternationalUrl = "https://ko-fi.com/maxvolt";

        static readonly Dictionary<string, string[]> T = new()
        {
            //            0 on      1 off       2 mod switch                3 support                 4 nothing found                                                              5 failed               6 settings
            ["en"] = new[] { "On", "Off", "Mod is on", "Support the author", "No MaxVolt mods yet. Subscribe to them in the Steam Workshop and restart the game.", "Failed to load", "Settings" },
            ["uk"] = new[] { "Увімк.", "Вимк.", "Мод увімкнено", "Підтримати автора", "Модів MaxVolt поки немає. Підпишіться на них у Майстерні Steam і перезапустіть гру.", "Не вдалося завантажити", "Налаштування" },
            ["ru"] = new[] { "Вкл.", "Выкл.", "Мод включён", "Поддержать автора", "Модов MaxVolt пока нет. Подпишитесь на них в Мастерской Steam и перезапустите игру.", "Не удалось загрузить", "Настройки" },
            ["fr"] = new[] { "Activé", "Désactivé", "Mod activé", "Soutenir l'auteur", "Aucun mod MaxVolt pour l'instant. Abonnez-vous dans le Workshop Steam puis relancez le jeu.", "Échec du chargement", "Paramètres" },
            ["de"] = new[] { "An", "Aus", "Mod ist an", "Autor unterstützen", "Noch keine MaxVolt-Mods. Im Steam Workshop abonnieren und das Spiel neu starten.", "Laden fehlgeschlagen", "Einstellungen" },
            ["es"] = new[] { "Sí", "No", "Mod activado", "Apoyar al autor", "Aún no hay mods de MaxVolt. Suscríbete en el Workshop de Steam y reinicia el juego.", "Error al cargar", "Ajustes" },
            ["pl"] = new[] { "Wł.", "Wył.", "Mod włączony", "Wesprzyj autora", "Brak modów MaxVolt. Zasubskrybuj je w Warsztacie Steam i uruchom grę ponownie.", "Nie udało się wczytać", "Ustawienia" },
            ["pt"] = new[] { "Lig.", "Desl.", "Mod ligado", "Apoiar o autor", "Nenhum mod MaxVolt ainda. Inscreva-se na Oficina Steam e reinicie o jogo.", "Falha ao carregar", "Configurações" },
            ["zh"] = new[] { "开", "关", "模组已启用", "支持作者", "还没有 MaxVolt 模组。在 Steam 创意工坊订阅后重启游戏。", "加载失败", "设置" },
            ["sv"] = new[] { "På", "Av", "Moddet är på", "Stöd skaparen", "Inga MaxVolt-moddar än. Prenumerera i Steam Workshop och starta om spelet.", "Kunde inte laddas", "Inställningar" },
            ["tr"] = new[] { "Açık", "Kapalı", "Mod açık", "Yapımcıyı destekle", "Henüz MaxVolt modu yok. Steam Atölyesi'nden abone olup oyunu yeniden başlatın.", "Yüklenemedi", "Ayarlar" },
            ["hr"] = new[] { "Uklj.", "Isklj.", "Mod je uključen", "Podrži autora", "Još nema MaxVolt modova. Pretplati se na njih u Steam Workshopu i ponovno pokreni igru.", "Učitavanje nije uspjelo", "Postavke" },
            ["nl"] = new[] { "Aan", "Uit", "Mod staat aan", "Steun de maker", "Nog geen MaxVolt-mods. Abonneer je erop in de Steam Workshop en start het spel opnieuw.", "Laden mislukt", "Instellingen" },
            ["hu"] = new[] { "Be", "Ki", "A mod be van kapcsolva", "Támogasd a készítőt", "Még nincs MaxVolt mod. Iratkozz fel rájuk a Steam Műhelyben, majd indítsd újra a játékot.", "Betöltés sikertelen", "Beállítások" },
            ["it"] = new[] { "On", "Off", "Mod attiva", "Sostieni l'autore", "Ancora nessuna mod MaxVolt. Iscriviti nel Workshop di Steam e riavvia il gioco.", "Caricamento non riuscito", "Impostazioni" },
            ["ja"] = new[] { "オン", "オフ", "MOD有効", "作者を支援", "MaxVoltのMODはまだありません。Steamワークショップで購読してゲームを再起動してください。", "読み込みに失敗しました", "設定" },
            ["kk"] = new[] { "Қосулы", "Өшірулі", "Мод қосулы", "Авторды қолдау", "MaxVolt модтары әзірге жоқ. Steam шеберханасында жазылып, ойынды қайта іске қосыңыз.", "Жүктеу сәтсіз аяқталды", "Баптаулар" },
            ["ko"] = new[] { "켜기", "끄기", "모드 켜짐", "제작자 후원", "아직 MaxVolt 모드가 없습니다. Steam 창작마당에서 구독한 뒤 게임을 다시 시작하세요.", "불러오기 실패", "설정" },
            ["ro"] = new[] { "Pornit", "Oprit", "Modul este pornit", "Susține autorul", "Încă nu ai moduri MaxVolt. Abonează-te la ele în Steam Workshop și repornește jocul.", "Încărcare eșuată", "Setări" },
            ["sk"] = new[] { "Zap.", "Vyp.", "Mód je zapnutý", "Podporiť autora", "Zatiaľ žiadne módy MaxVolt. Prihlás sa na ich odber v Steam Workshope a reštartuj hru.", "Načítanie zlyhalo", "Nastavenia" },
        };

        // "Notifications" switch of each mod: label, hint
        static readonly Dictionary<string, string[]> NotifyT = new()
        {
            ["en"] = new[] { "Notifications", "Messages in the corner of the screen from this mod" },
            ["uk"] = new[] { "Сповіщення", "Повідомлення в кутку екрана від цього мода" },
            ["ru"] = new[] { "Уведомления", "Сообщения в углу экрана от этого мода" },
            ["fr"] = new[] { "Notifications", "Messages dans le coin de l'écran de ce mod" },
            ["de"] = new[] { "Benachrichtigungen", "Meldungen dieser Mod in der Bildschirmecke" },
            ["es"] = new[] { "Notificaciones", "Mensajes de este mod en la esquina de la pantalla" },
            ["pl"] = new[] { "Powiadomienia", "Komunikaty tego moda w rogu ekranu" },
            ["pt"] = new[] { "Notificações", "Mensagens deste mod no canto da tela" },
            ["zh"] = new[] { "通知", "此模组在屏幕角落显示的消息" },
            ["sv"] = new[] { "Aviseringar", "Meddelanden från det här moddet i skärmens hörn" },
            ["tr"] = new[] { "Bildirimler", "Bu modun ekran köşesindeki mesajları" },
            ["hr"] = new[] { "Obavijesti", "Poruke ovog moda u kutu zaslona" },
            ["nl"] = new[] { "Meldingen", "Berichten van deze mod in de hoek van het scherm" },
            ["hu"] = new[] { "Értesítések", "A mod üzenetei a képernyő sarkában" },
            ["it"] = new[] { "Notifiche", "Messaggi di questa mod nell'angolo dello schermo" },
            ["ja"] = new[] { "通知", "このMODが画面の隅に表示するメッセージ" },
            ["kk"] = new[] { "Хабарламалар", "Осы модтың экран бұрышындағы хабарлары" },
            ["ko"] = new[] { "알림", "이 모드가 화면 구석에 표시하는 메시지" },
            ["ro"] = new[] { "Notificări", "Mesajele acestui mod în colțul ecranului" },
            ["sk"] = new[] { "Upozornenia", "Správy tohto módu v rohu obrazovky" },
        };
        static string Nt(int i) => (NotifyT.TryGetValue(Hub.Lang, out var a) ? a : NotifyT["en"])[i];
        public static string Notifications => Nt(0);
        public static string NotificationsHint => Nt(1);

        static string G(int i) => (T.TryGetValue(Hub.Lang, out var a) ? a : T["en"])[i];
        public static string On => G(0);
        public static string Off => G(1);
        public static string ModSwitch => G(2);
        public static string Support => G(3);
        public static string NothingFound => G(4);
        public static string Failed => G(5);
        public static string Settings => G(6);

        public static string SupportUrl => Hub.Lang == "uk" ? DonatelloUrl : InternationalUrl;

        // Shown when the game was updated after this MaxVolt kit was built: the mods stay off until the kit is updated.
        static readonly Dictionary<string, string> GameUpdatedT = new()
        {
            ["en"] = "The game was updated. MaxVolt mods are paused to keep saves safe and will turn back on with their update on the Workshop.",
            ["uk"] = "Гра оновилась. Моди MaxVolt поставлено на паузу, щоб не зачепити сейви, і вони ввімкнуться разом зі своїм оновленням у Майстерні.",
            ["ru"] = "Игра обновилась. Моды MaxVolt поставлены на паузу, чтобы не задеть сейвы, и включатся вместе со своим обновлением в Мастерской.",
            ["fr"] = "Le jeu a été mis à jour. Les mods MaxVolt sont en pause pour protéger les sauvegardes et reviendront avec leur mise à jour sur l'atelier.",
            ["de"] = "Das Spiel wurde aktualisiert. MaxVolt-Mods sind pausiert, um Spielstände zu schützen, und laufen mit ihrem Workshop-Update wieder.",
            ["es"] = "El juego se actualizó. Los mods de MaxVolt están en pausa para proteger las partidas y volverán con su actualización en Workshop.",
            ["pl"] = "Gra została zaktualizowana. Mody MaxVolt są wstrzymane, by chronić zapisy, i wrócą razem ze swoją aktualizacją w Warsztacie.",
            ["pt"] = "O jogo foi atualizado. Os mods MaxVolt estão pausados para proteger os saves e voltam com a atualização deles na Oficina.",
            ["zh"] = "游戏已更新。为保护存档，MaxVolt 模组已暂停，创意工坊更新后会自动恢复。",
            ["sv"] = "Spelet har uppdaterats. MaxVolt-moddar är pausade för att skydda sparningar och startar igen med sin uppdatering i Workshop.",
            ["tr"] = "Oyun güncellendi. Kayıtları korumak için MaxVolt modları duraklatıldı, Atölyedeki güncellemeleriyle yeniden açılacaklar.",
            ["hr"] = "Igra je ažurirana. MaxVolt modovi su pauzirani radi sigurnosti spremanja i vratit će se s ažuriranjem u Radionici.",
            ["nl"] = "Het spel is bijgewerkt. MaxVolt-mods staan op pauze om opslagen te beschermen en komen terug met hun Workshop-update.",
            ["hu"] = "A játék frissült. A MaxVolt modok szünetelnek a mentések védelmében, és a Workshop-frissítésükkel visszakapcsolnak.",
            ["it"] = "Il gioco è stato aggiornato. Le mod MaxVolt sono in pausa per proteggere i salvataggi e tornano con il loro aggiornamento nel Workshop.",
            ["ja"] = "ゲームが更新されました。セーブを守るため MaxVolt MOD は一時停止中です。ワークショップの更新で再び有効になります。",
            ["kk"] = "Ойын жаңартылды. Сақталымдарды қорғау үшін MaxVolt модтары тоқтатылды, шеберханадағы жаңартумен қайта қосылады.",
            ["ko"] = "게임이 업데이트되었습니다. 저장을 보호하기 위해 MaxVolt 모드를 일시 중지했으며, 창작마당 업데이트와 함께 다시 켜집니다.",
            ["ro"] = "Jocul s-a actualizat. Modurile MaxVolt sunt în pauză ca să nu atingă salvările și revin odată cu actualizarea lor din Workshop.",
            ["sk"] = "Hra sa aktualizovala. Módy MaxVolt sú pozastavené, aby neohrozili uloženia, a zapnú sa s ich aktualizáciou vo Workshope.",
        };
        public static string GameUpdated => GameUpdatedT.TryGetValue(Hub.Lang, out var s) ? s : GameUpdatedT["en"];

        // MaxVolt mods the player hasn't subscribed to yet
        static readonly Dictionary<string, string[]> MoreT = new()
        {
            //            0 not installed note                                                                  1 button
            ["en"] = new[] { "Not installed. Subscribe to it in the Steam Workshop and restart the game.", "Open in the Workshop" },
            ["uk"] = new[] { "Не встановлено. Підпишіться на нього в Майстерні Steam і перезапустіть гру.", "Відкрити в Майстерні" },
            ["ru"] = new[] { "Не установлен. Подпишитесь на него в Мастерской Steam и перезапустите игру.", "Открыть в Мастерской" },
            ["fr"] = new[] { "Non installé. Abonnez-vous dans l'atelier Steam puis relancez le jeu.", "Ouvrir dans l'atelier" },
            ["de"] = new[] { "Nicht installiert. Im Steam-Workshop abonnieren und das Spiel neu starten.", "Im Workshop öffnen" },
            ["es"] = new[] { "No instalado. Suscríbete en Steam Workshop y reinicia el juego.", "Abrir en Workshop" },
            ["pl"] = new[] { "Nie zainstalowano. Zasubskrybuj w Warsztacie Steam i uruchom grę ponownie.", "Otwórz w Warsztacie" },
            ["pt"] = new[] { "Não instalado. Inscreva-se na Oficina Steam e reinicie o jogo.", "Abrir na Oficina" },
            ["zh"] = new[] { "未安装。在 Steam 创意工坊订阅后重启游戏。", "在创意工坊中打开" },
            ["sv"] = new[] { "Inte installerad. Prenumerera i Steam Workshop och starta om spelet.", "Öppna i Workshop" },
            ["tr"] = new[] { "Yüklü değil. Steam Atölyesi'nde abone olun ve oyunu yeniden başlatın.", "Atölyede aç" },
            ["hr"] = new[] { "Nije instalirano. Pretplatite se u Steam radionici i ponovno pokrenite igru.", "Otvori u Radionici" },
            ["nl"] = new[] { "Niet geïnstalleerd. Abonneer in de Steam Workshop en start het spel opnieuw.", "Openen in Workshop" },
            ["hu"] = new[] { "Nincs telepítve. Iratkozz fel rá a Steam Workshopban, és indítsd újra a játékot.", "Megnyitás a Workshopban" },
            ["it"] = new[] { "Non installata. Iscriviti nel Workshop di Steam e riavvia il gioco.", "Apri nel Workshop" },
            ["ja"] = new[] { "未インストール。Steam ワークショップでサブスクライブし、ゲームを再起動してください。", "ワークショップで開く" },
            ["kk"] = new[] { "Орнатылмаған. Steam шеберханасында жазылып, ойынды қайта іске қосыңыз.", "Шеберханада ашу" },
            ["ko"] = new[] { "설치되지 않음. Steam 창작마당에서 구독한 뒤 게임을 다시 시작하세요.", "창작마당에서 열기" },
            ["ro"] = new[] { "Neinstalat. Abonează-te în Steam Workshop și repornește jocul.", "Deschide în Workshop" },
            ["sk"] = new[] { "Nenainštalované. Prihláste sa na odber vo Workshope Steam a reštartujte hru.", "Otvoriť vo Workshope" },
        };
        static string M(int i) => (MoreT.TryGetValue(Hub.Lang, out var a) ? a : MoreT["en"])[i];
        public static string NotInstalled => M(0);
        public static string OpenWorkshop => M(1);

        // Window on the title screen about MaxVolt mods the player doesn't have: 0 title for one mod, 1 for several, 2 hint
        static readonly Dictionary<string, string[]> NewT = new()
        {
            ["en"] = new[] { "A new mod for Esports Manager 2026 is out", "MaxVolt mods you don't have yet", "Subscribe and restart the game: the mod turns on by itself.", "This window only shows up once, when a new mod comes out, and won't bother you again. Thanks for trusting my mods! — MaxVolt" },
            ["uk"] = new[] { "Вийшов новий мод для Esports Manager 2026", "Моди MaxVolt, яких у вас ще немає", "Підпишіться й перезапустіть гру: мод увімкнеться сам.", "Це вікно з'являється лише раз, коли виходить новий мод, і більше не турбуватиме. Дякую, що довіряєте моїм модам! — MaxVolt" },
            ["ru"] = new[] { "Вышел новый мод для Esports Manager 2026", "Моды MaxVolt, которых у вас ещё нет", "Подпишитесь и перезапустите игру: мод включится сам.", "Это окно появляется только один раз, когда выходит новый мод, и больше не будет беспокоить. Спасибо, что доверяете моим модам! — MaxVolt" },
            ["fr"] = new[] { "Un nouveau mod pour Esports Manager 2026 est sorti", "Les mods MaxVolt que vous n'avez pas encore", "Abonnez-vous et relancez le jeu : le mod s'active tout seul.", "Cette fenêtre n'apparaît qu'une fois, à la sortie d'un nouveau mod, et ne vous dérangera plus. Merci de faire confiance à mes mods ! — MaxVolt" },
            ["de"] = new[] { "Eine neue Mod für Esports Manager 2026 ist da", "MaxVolt-Mods, die du noch nicht hast", "Abonnieren und das Spiel neu starten: Die Mod schaltet sich selbst ein.", "Dieses Fenster erscheint nur einmal, wenn eine neue Mod rauskommt, und stört danach nicht mehr. Danke, dass du meinen Mods vertraust! — MaxVolt" },
            ["es"] = new[] { "Ha salido un mod nuevo para Esports Manager 2026", "Mods de MaxVolt que aún no tienes", "Suscríbete y reinicia el juego: el mod se activa solo.", "Esta ventana solo aparece una vez, cuando sale un mod nuevo, y no te volverá a molestar. ¡Gracias por confiar en mis mods! — MaxVolt" },
            ["pl"] = new[] { "Wyszedł nowy mod do Esports Manager 2026", "Mody MaxVolt, których jeszcze nie masz", "Zasubskrybuj i uruchom grę ponownie: mod włączy się sam.", "To okno pokazuje się tylko raz, gdy wychodzi nowy mod, i nie będzie więcej przeszkadzać. Dzięki, że ufasz moim modom! — MaxVolt" },
            ["pt"] = new[] { "Saiu um mod novo para Esports Manager 2026", "Mods MaxVolt que você ainda não tem", "Inscreva-se e reinicie o jogo: o mod liga sozinho.", "Esta janela só aparece uma vez, quando sai um mod novo, e não vai te incomodar de novo. Obrigado por confiar nos meus mods! — MaxVolt" },
            ["zh"] = new[] { "Esports Manager 2026 的新模组发布了", "你还没有的 MaxVolt 模组", "订阅后重启游戏，模组会自动启用。", "这个窗口只在新模组发布时出现一次，之后不会再打扰你。感谢你信任我的模组！—— MaxVolt" },
            ["sv"] = new[] { "En ny mod till Esports Manager 2026 har kommit", "MaxVolt-moddar som du inte har än", "Prenumerera och starta om spelet: modden slås på av sig själv.", "Det här fönstret visas bara en gång när en ny mod kommer ut och stör dig inte igen. Tack för att du litar på mina moddar! — MaxVolt" },
            ["tr"] = new[] { "Esports Manager 2026 için yeni bir mod çıktı", "Henüz sende olmayan MaxVolt modları", "Abone ol ve oyunu yeniden başlat: mod kendiliğinden açılır.", "Bu pencere yalnızca yeni bir mod çıktığında bir kez görünür ve seni bir daha rahatsız etmez. Modlarıma güvendiğin için teşekkürler! — MaxVolt" },
            ["hr"] = new[] { "Izašao je novi mod za Esports Manager 2026", "MaxVolt modovi koje još nemaš", "Pretplati se i ponovno pokreni igru: mod se uključuje sam.", "Ovaj prozor pojavljuje se samo jednom, kad izađe novi mod, i više te neće smetati. Hvala što vjeruješ mojim modovima! — MaxVolt" },
            ["nl"] = new[] { "Er is een nieuwe mod voor Esports Manager 2026", "MaxVolt-mods die je nog niet hebt", "Abonneer en start het spel opnieuw: de mod gaat vanzelf aan.", "Dit venster verschijnt maar één keer, als er een nieuwe mod uitkomt, en stoort je daarna niet meer. Bedankt voor je vertrouwen in mijn mods! — MaxVolt" },
            ["hu"] = new[] { "Új mod jelent meg az Esports Manager 2026-hoz", "MaxVolt modok, amelyek még nincsenek meg", "Iratkozz fel és indítsd újra a játékot: a mod magától bekapcsol.", "Ez az ablak csak egyszer jelenik meg, amikor új mod jön ki, és többé nem zavar. Köszönöm, hogy megbízol a modjaimban! — MaxVolt" },
            ["it"] = new[] { "È uscita una nuova mod per Esports Manager 2026", "Mod MaxVolt che non hai ancora", "Iscriviti e riavvia il gioco: la mod si attiva da sola.", "Questa finestra compare solo una volta, quando esce una nuova mod, e non ti disturberà più. Grazie per la fiducia nelle mie mod! — MaxVolt" },
            ["ja"] = new[] { "Esports Manager 2026 の新しい MOD が出ました", "まだ入っていない MaxVolt の MOD", "サブスクライブしてゲームを再起動すると、MOD は自動で有効になります。", "このウィンドウは新しい MOD が出たときに一度だけ表示され、その後はもう邪魔しません。私の MOD を信頼してくれてありがとう！ — MaxVolt" },
            ["kk"] = new[] { "Esports Manager 2026 үшін жаңа мод шықты", "Сізде әлі жоқ MaxVolt модтары", "Жазылып, ойынды қайта іске қосыңыз: мод өзі қосылады.", "Бұл терезе жаңа мод шыққанда бір рет қана шығады және енді мазаламайды. Модтарыма сенгеніңіз үшін рақмет! — MaxVolt" },
            ["ko"] = new[] { "Esports Manager 2026용 새 모드가 나왔습니다", "아직 없는 MaxVolt 모드", "구독하고 게임을 다시 시작하면 모드가 자동으로 켜집니다.", "이 창은 새 모드가 나올 때 한 번만 뜨고 다시는 방해하지 않습니다. 제 모드를 믿어 주셔서 감사합니다! — MaxVolt" },
            ["ro"] = new[] { "A apărut un mod nou pentru Esports Manager 2026", "Moduri MaxVolt pe care încă nu le ai", "Abonează-te și repornește jocul: modul pornește singur.", "Fereastra asta apare o singură dată, când iese un mod nou, și nu te mai deranjează. Mulțumesc că ai încredere în modurile mele! — MaxVolt" },
            ["sk"] = new[] { "Vyšiel nový mód pre Esports Manager 2026", "Módy MaxVolt, ktoré ešte nemáš", "Prihlás sa na odber a reštartuj hru: mód sa zapne sám.", "Toto okno sa zobrazí len raz, keď vyjde nový mód, a viac ťa nebude rušiť. Ďakujem, že dôveruješ mojim módom! — MaxVolt" },
        };
        static string N(int i) => (NewT.TryGetValue(Hub.Lang, out var a) ? a : NewT["en"])[i];
        public static string NewModOne => N(0);
        public static string NewModMany => N(1);
        public static string NewModHint => N(2);
        public static string NewModThanks => N(3);

        // A module that is not a published MaxVolt mod (catalog): 0 short tag in the list, 1 note on its page
        static readonly Dictionary<string, string[]> OtherT = new()
        {
            ["en"] = new[] { "other author", "Made by another author, not by MaxVolt. MaxVolt is not responsible for this mod: send questions and problems to its author." },
            ["uk"] = new[] { "інший автор", "Мод іншого автора, не MaxVolt. MaxVolt не несе відповідальності за цей мод: питання й проблеми — до його автора." },
            ["ru"] = new[] { "другой автор", "Мод другого автора, не MaxVolt. MaxVolt не несёт ответственности за этот мод: вопросы и проблемы — к его автору." },
            ["fr"] = new[] { "autre auteur", "Mod d'un autre auteur, pas de MaxVolt. MaxVolt n'est pas responsable de ce mod : questions et problèmes à son auteur." },
            ["de"] = new[] { "anderer Autor", "Mod eines anderen Autors, nicht von MaxVolt. MaxVolt ist für diese Mod nicht verantwortlich: Fragen und Probleme bitte an ihren Autor." },
            ["es"] = new[] { "otro autor", "Mod de otro autor, no de MaxVolt. MaxVolt no se hace responsable de este mod: preguntas y problemas, a su autor." },
            ["pl"] = new[] { "inny autor", "Mod innego autora, nie MaxVolt. MaxVolt nie odpowiada za ten mod: pytania i problemy kieruj do jego autora." },
            ["pt"] = new[] { "outro autor", "Mod de outro autor, não do MaxVolt. O MaxVolt não se responsabiliza por este mod: dúvidas e problemas, fale com o autor dele." },
            ["zh"] = new[] { "其他作者", "此模组由其他作者制作，并非 MaxVolt。MaxVolt 不对此模组负责：问题请联系其作者。" },
            ["sv"] = new[] { "annan skapare", "Gjord av en annan skapare, inte av MaxVolt. MaxVolt ansvarar inte för den här modden: frågor och problem går till dess skapare." },
            ["tr"] = new[] { "başka yapımcı", "Başka bir yapımcının modu, MaxVolt'un değil. MaxVolt bu moddan sorumlu değildir: soru ve sorunlar için yapımcısına yaz." },
            ["hr"] = new[] { "drugi autor", "Mod drugog autora, ne MaxVolta. MaxVolt nije odgovoran za ovaj mod: pitanja i probleme šalji njegovu autoru." },
            ["nl"] = new[] { "andere maker", "Gemaakt door een andere maker, niet door MaxVolt. MaxVolt is niet verantwoordelijk voor deze mod: vragen en problemen naar de maker." },
            ["hu"] = new[] { "más szerző", "Más szerző modja, nem a MaxVolté. A MaxVolt nem felel ezért a modért: kérdésekkel és hibákkal a szerzőjét keresd." },
            ["it"] = new[] { "altro autore", "Mod di un altro autore, non di MaxVolt. MaxVolt non è responsabile di questa mod: domande e problemi al suo autore." },
            ["ja"] = new[] { "他の作者", "MaxVolt ではなく他の作者による MOD です。MaxVolt はこの MOD に責任を負いません。質問や不具合は作者へ。" },
            ["kk"] = new[] { "басқа автор", "Бұл MaxVolt емес, басқа автордың моды. MaxVolt бұл мод үшін жауап бермейді: сұрақтар мен ақаулар — оның авторына." },
            ["ko"] = new[] { "다른 제작자", "MaxVolt가 아닌 다른 제작자의 모드입니다. MaxVolt는 이 모드에 책임지지 않습니다. 문의와 문제는 제작자에게 보내 주세요." },
            ["ro"] = new[] { "alt autor", "Mod al altui autor, nu al lui MaxVolt. MaxVolt nu răspunde pentru acest mod: întrebările și problemele merg la autorul lui." },
            ["sk"] = new[] { "iný autor", "Mód iného autora, nie od MaxVolt. MaxVolt za tento mód nezodpovedá: otázky a problémy smeruj na jeho autora." },
        };
        static string O(int i) => (OtherT.TryGetValue(Hub.Lang, out var a) ? a : OtherT["en"])[i];
        public static string OtherAuthorTag => O(0);
        public static string OtherAuthorNote => O(1);
    }
}
