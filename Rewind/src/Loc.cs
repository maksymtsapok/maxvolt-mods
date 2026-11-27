using System.Collections.Generic;
using MaxVolt;

namespace Rewind
{
    // All on-screen words of Rewind. Keys are the hub language codes; English is the fallback.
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

        public static readonly L10n SaveNow = T("Save now", "Зберегти зараз", "Сохранить сейчас", "Sauvegarder", "Jetzt speichern", "Guardar ahora",
            "Zapisz teraz", "Salvar agora", "立即保存", "Spara nu", "Şimdi kaydet", "Spremi sada", "Nu opslaan", "Mentés most", "Salva ora",
            "今すぐセーブ", "Қазір сақтау", "지금 저장", "Salvează acum", "Uložiť teraz");

        public static readonly L10n NameHint = T("Save name (optional)", "Назва (необов'язково)", "Название (необязательно)", "Nom (facultatif)",
            "Name (optional)", "Nombre (opcional)", "Nazwa (opcjonalnie)", "Nome (opcional)", "名称（可选）", "Namn (valfritt)", "Ad (isteğe bağlı)",
            "Naziv (neobavezno)", "Naam (optioneel)", "Név (nem kötelező)", "Nome (facoltativo)", "名前（任意）", "Атауы (міндетті емес)",
            "이름 (선택)", "Nume (opțional)", "Názov (nepovinné)");

        public static readonly L10n Subtitle = T("Saves of this career", "Збереження цієї кар'єри", "Сохранения этой карьеры", "Sauvegardes de cette carrière",
            "Spielstände dieser Karriere", "Partidas de esta carrera", "Zapisy tej kariery", "Saves desta carreira", "本生涯的存档", "Sparningar i den här karriären",
            "Bu kariyerin kayıtları", "Spremanja ove karijere", "Opslagen van deze carrière", "A karrier mentései", "Salvataggi di questa carriera",
            "このキャリアのセーブ", "Осы мансаптың сақталымдары", "이 커리어의 저장", "Salvările acestei cariere", "Uloženia tejto kariéry");

        public static readonly L10n KindManual = T("Manual", "Вручну", "Вручную", "Manuelle", "Manuell", "Manual", "Ręczny", "Manual", "手动",
            "Manuell", "Elle", "Ručno", "Handmatig", "Kézi", "Manuale", "手動", "Қолмен", "수동", "Manuală", "Ručne");

        public static readonly L10n KindMatch = T("Before match", "Перед матчем", "Перед матчем", "Avant le match", "Vor dem Match", "Antes del partido",
            "Przed meczem", "Antes da partida", "赛前", "Före matchen", "Maçtan önce", "Prije meča", "Voor de wedstrijd", "Meccs előtt", "Prima della partita",
            "試合前", "Матч алдында", "경기 전", "Înainte de meci", "Pred zápasom");

        public static readonly L10n KindUndo = T("Before load", "Перед завантаженням", "Перед загрузкой", "Avant le chargement", "Vor dem Laden",
            "Antes de cargar", "Przed wczytaniem", "Antes de carregar", "读档前", "Före laddning", "Yüklemeden önce", "Prije učitavanja",
            "Voor het laden", "Betöltés előtt", "Prima del caricamento", "ロード前", "Жүктеу алдында", "불러오기 전", "Înainte de încărcare", "Pred načítaním");

        public static readonly L10n Load = T("Load", "Завантажити", "Загрузить", "Charger", "Laden", "Cargar", "Wczytaj", "Carregar", "读取", "Ladda",
            "Yükle", "Učitaj", "Laden", "Betöltés", "Carica", "ロード", "Жүктеу", "불러오기", "Încarcă", "Načítať");

        public static readonly L10n Cancel = T("Cancel", "Скасувати", "Отмена", "Annuler", "Abbrechen", "Cancelar", "Anuluj", "Cancelar", "取消", "Avbryt",
            "İptal", "Odustani", "Annuleren", "Mégse", "Annulla", "キャンセル", "Бас тарту", "취소", "Anulează", "Zrušiť");

        public static readonly L10n Confirm = T("Load this save? Everything after it will be lost.",
            "Завантажити це збереження? Усе, що було після нього, зникне.",
            "Загрузить это сохранение? Всё, что было после него, пропадёт.",
            "Charger cette sauvegarde ? Tout ce qui a suivi sera perdu.",
            "Diesen Spielstand laden? Alles danach geht verloren.",
            "¿Cargar esta partida? Se perderá todo lo posterior.",
            "Wczytać ten zapis? Wszystko, co było potem, przepadnie.",
            "Carregar este save? Tudo o que veio depois será perdido.",
            "读取此存档？之后的进度将会丢失。",
            "Ladda den här sparningen? Allt efter den försvinner.",
            "Bu kayıt yüklensin mi? Sonrasındaki her şey kaybolacak.",
            "Učitati ovo spremanje? Sve nakon njega bit će izgubljeno.",
            "Deze opslag laden? Alles daarna gaat verloren.",
            "Betöltöd ezt a mentést? Minden utána történt elvész.",
            "Caricare questo salvataggio? Tutto ciò che è successo dopo andrà perso.",
            "このセーブをロードしますか？それ以降の進行は失われます。",
            "Осы сақталымды жүктейсіз бе? Одан кейінгінің бәрі жоғалады.",
            "이 저장을 불러올까요? 이후 진행은 사라집니다.",
            "Încarci această salvare? Tot ce a urmat se pierde.",
            "Načítať toto uloženie? Všetko, čo bolo potom, sa stratí.");

        public static readonly L10n ConfirmUndo = T("A copy of where you are now is kept, so you can come back.",
            "Поточний момент теж збережеться, тож повернутися можна буде.",
            "Текущий момент тоже сохранится, так что вернуться можно будет.",
            "Une copie de l'état actuel est gardée, vous pourrez revenir.",
            "Der aktuelle Stand wird gesichert, du kannst zurück.",
            "Se guarda una copia del estado actual para poder volver.",
            "Kopia obecnego stanu zostanie zachowana, więc można wrócić.",
            "Uma cópia do estado atual é guardada para você poder voltar.",
            "会保留当前进度的副本，可以随时回来。",
            "En kopia av nuläget sparas, så du kan gå tillbaka.",
            "Şu anki durumun bir kopyası saklanır, geri dönebilirsin.",
            "Kopija trenutnog stanja se čuva, pa se možeš vratiti.",
            "Een kopie van nu wordt bewaard, je kunt terug.",
            "A mostani állapot másolata megmarad, vissza tudsz térni.",
            "Una copia dello stato attuale viene conservata, potrai tornare.",
            "現在の状態のコピーを残すので、戻ることもできます。",
            "Қазіргі сәттің көшірмесі сақталады, қайта оралуға болады.",
            "현재 상태의 사본을 남겨 두니 돌아올 수 있습니다.",
            "Se păstrează o copie a stării de acum, ca să te poți întoarce.",
            "Kópia aktuálneho stavu sa uloží, takže sa dá vrátiť.");

        public static readonly L10n Empty = T("No saves yet. Press F5 or «Save now».", "Збережень ще немає. Натисни F5 або «Зберегти зараз».",
            "Сохранений пока нет. Нажми F5 или «Сохранить сейчас».", "Aucune sauvegarde. Appuie sur F5 ou « Sauvegarder ».",
            "Noch keine Spielstände. Drück F5 oder „Jetzt speichern“.", "Aún no hay partidas. Pulsa F5 o «Guardar ahora».",
            "Brak zapisów. Naciśnij F5 lub „Zapisz teraz”.", "Ainda não há saves. Aperte F5 ou «Salvar agora».", "还没有存档。按 F5 或点击「立即保存」。",
            "Inga sparningar än. Tryck F5 eller ”Spara nu”.", "Henüz kayıt yok. F5'e veya «Şimdi kaydet»e bas.", "Još nema spremanja. Pritisni F5 ili «Spremi sada».",
            "Nog geen opslagen. Druk op F5 of ‘Nu opslaan’.", "Még nincs mentés. Nyomd meg az F5-öt vagy a „Mentés most” gombot.",
            "Nessun salvataggio. Premi F5 o «Salva ora».", "セーブはまだありません。F5 か「今すぐセーブ」を押してください。",
            "Әзірге сақталым жоқ. F5 немесе «Қазір сақтау» басыңыз.", "아직 저장이 없습니다. F5 또는 '지금 저장'을 누르세요.",
            "Nicio salvare încă. Apasă F5 sau „Salvează acum”.", "Zatiaľ žiadne uloženia. Stlač F5 alebo „Uložiť teraz“.");

        public static readonly L10n Keys = T("F5 — save · F9 — this window", "F5 — зберегти · F9 — це вікно", "F5 — сохранить · F9 — это окно",
            "F5 — sauvegarder · F9 — cette fenêtre", "F5 — speichern · F9 — dieses Fenster", "F5 — guardar · F9 — esta ventana",
            "F5 — zapisz · F9 — to okno", "F5 — salvar · F9 — esta janela", "F5 — 保存 · F9 — 本窗口", "F5 — spara · F9 — det här fönstret",
            "F5 — kaydet · F9 — bu pencere", "F5 — spremi · F9 — ovaj prozor", "F5 — opslaan · F9 — dit venster", "F5 — mentés · F9 — ez az ablak",
            "F5 — salva · F9 — questa finestra", "F5 — セーブ · F9 — このウィンドウ", "F5 — сақтау · F9 — осы терезе", "F5 — 저장 · F9 — 이 창",
            "F5 — salvează · F9 — fereastra asta", "F5 — uložiť · F9 — toto okno");

        public static readonly L10n Saved = T("Saved: {0}", "Збережено: {0}", "Сохранено: {0}", "Sauvegardé : {0}", "Gespeichert: {0}", "Guardado: {0}",
            "Zapisano: {0}", "Salvo: {0}", "已保存：{0}", "Sparat: {0}", "Kaydedildi: {0}", "Spremljeno: {0}", "Opgeslagen: {0}", "Mentve: {0}",
            "Salvato: {0}", "セーブしました：{0}", "Сақталды: {0}", "저장됨: {0}", "Salvat: {0}", "Uložené: {0}");

        public static readonly L10n Loading = T("Rewinding… a few seconds", "Перемотую… кілька секунд", "Перематываю… пару секунд",
            "Retour en arrière… quelques secondes", "Spule zurück … ein paar Sekunden", "Rebobinando… unos segundos", "Cofam… kilka sekund",
            "Voltando… alguns segundos", "正在回档……几秒钟", "Spolar tillbaka … några sekunder", "Geri sarılıyor… birkaç saniye",
            "Premotavam… nekoliko sekundi", "Terugspoelen… een paar seconden", "Visszatekerés… pár másodperc", "Riavvolgo… pochi secondi",
            "巻き戻し中… 数秒", "Кері айналдыру… бірнеше секунд", "되감는 중… 몇 초", "Derulez înapoi… câteva secunde", "Pretáčam… pár sekúnd");

        public static readonly L10n Loaded = T("Back to {0}", "Перемотано на: {0}", "Перемотано на: {0}", "Retour à : {0}", "Zurück bei: {0}",
            "De vuelta a: {0}", "Powrót do: {0}", "De volta a: {0}", "已回到：{0}", "Tillbaka till: {0}", "Geri dönüldü: {0}", "Vraćeno na: {0}",
            "Terug naar: {0}", "Visszaálltál ide: {0}", "Tornato a: {0}", "戻りました：{0}", "Қайта оралды: {0}", "돌아옴: {0}", "Înapoi la: {0}", "Späť na: {0}");

        public static readonly L10n Failed = T("Could not load. Your career is untouched. ({0})", "Не вдалося завантажити. Кар'єра не змінилась. ({0})",
            "Не удалось загрузить. Карьера не изменилась. ({0})", "Chargement impossible. Ta carrière n'a pas changé. ({0})",
            "Laden fehlgeschlagen. Deine Karriere ist unverändert. ({0})", "No se pudo cargar. Tu carrera no ha cambiado. ({0})",
            "Nie udało się wczytać. Kariera bez zmian. ({0})", "Não deu para carregar. Sua carreira não mudou. ({0})", "读取失败，生涯未改变。（{0}）",
            "Kunde inte ladda. Karriären är orörd. ({0})", "Yüklenemedi. Kariyerin değişmedi. ({0})", "Učitavanje nije uspjelo. Karijera je netaknuta. ({0})",
            "Laden mislukt. Je carrière is ongewijzigd. ({0})", "Nem sikerült betölteni. A karrier érintetlen. ({0})", "Caricamento non riuscito. La carriera è intatta. ({0})",
            "ロードできませんでした。キャリアは変わっていません。（{0}）", "Жүктеу сәтсіз. Мансап өзгерген жоқ. ({0})", "불러오지 못했습니다. 커리어는 그대로입니다. ({0})",
            "Nu s-a putut încărca. Cariera e neatinsă. ({0})", "Načítanie zlyhalo. Kariéra je nezmenená. ({0})");

        public static readonly L10n NoMatchSave = T("Can't save during a match", "Під час матчу зберегтися не можна", "Во время матча сохраниться нельзя",
            "Impossible de sauvegarder pendant un match", "Während eines Matches geht Speichern nicht", "No se puede guardar durante un partido",
            "Nie można zapisać w trakcie meczu", "Não dá para salvar durante uma partida", "比赛中无法保存", "Det går inte att spara under en match",
            "Maç sırasında kaydedilemez", "Tijekom meča nije moguće spremiti", "Opslaan kan niet tijdens een wedstrijd", "Meccs közben nem lehet menteni",
            "Non si può salvare durante una partita", "試合中はセーブできません", "Матч кезінде сақтауға болмайды", "경기 중에는 저장할 수 없습니다",
            "Nu poți salva în timpul unui meci", "Počas zápasu sa nedá uložiť");

        public static readonly L10n NoDaySave = T("Wait until the day is over", "Зачекай, поки мине день", "Подожди, пока закончится день",
            "Attends la fin de la journée", "Warte, bis der Tag vorbei ist", "Espera a que termine el día", "Poczekaj, aż dzień się skończy",
            "Espere o dia terminar", "请等待当天结束", "Vänta tills dagen är slut", "Günün bitmesini bekle", "Pričekaj da dan završi",
            "Wacht tot de dag voorbij is", "Várd meg, amíg véget ér a nap", "Aspetta che finisca la giornata", "1日が終わるまで待ってください",
            "Күннің бітуін күтіңіз", "하루가 끝날 때까지 기다리세요", "Așteaptă să se termine ziua", "Počkaj, kým sa deň skončí");

        public static readonly L10n NoCareer = T("Open a career first", "Спершу відкрий кар'єру", "Сначала открой карьеру", "Ouvre d'abord une carrière",
            "Öffne zuerst eine Karriere", "Abre primero una carrera", "Najpierw otwórz karierę", "Abra uma carreira primeiro", "请先打开一个生涯",
            "Öppna en karriär först", "Önce bir kariyer aç", "Prvo otvori karijeru", "Open eerst een carrière", "Előbb nyiss meg egy karriert",
            "Apri prima una carriera", "先にキャリアを開いてください", "Алдымен мансапты ашыңыз", "먼저 커리어를 여세요", "Deschide mai întâi o carieră",
            "Najprv otvor kariéru");

        public static readonly L10n Busy = T("Hold on, still working", "Секунду, ще працюю", "Секунду, ещё работаю", "Un instant, ça travaille encore",
            "Moment, läuft noch", "Un momento, sigo trabajando", "Chwila, jeszcze pracuję", "Só um instante, ainda trabalhando", "请稍候，仍在处理",
            "Vänta, arbetar fortfarande", "Bir saniye, hâlâ çalışıyor", "Trenutak, još radim", "Even geduld, nog bezig", "Egy pillanat, még dolgozom",
            "Un attimo, sto ancora lavorando", "少々お待ちください", "Сәл күтіңіз, әлі жұмыс істеп жатыр", "잠시만요, 아직 처리 중", "O clipă, încă lucrez",
            "Moment, ešte pracujem");

        public static readonly L10n SavedAt = T("saved {0}", "збережено {0}", "сохранено {0}", "sauvegardé {0}", "gespeichert {0}", "guardado {0}",
            "zapisano {0}", "salvo {0}", "保存于 {0}", "sparad {0}", "kaydedildi {0}", "spremljeno {0}", "opgeslagen {0}", "mentve {0}", "salvato {0}",
            "{0} にセーブ", "сақталды {0}", "{0} 저장", "salvat {0}", "uložené {0}");

        public static readonly L10n CrashBack = T("The game closed during the match, so you're back before it. Play it again.",
            "Гра закрилась посеред матчу, тож ти знову перед ним. Зіграй його ще раз.",
            "Игра закрылась посреди матча, так что ты снова перед ним. Сыграй его ещё раз.",
            "Le jeu s'est fermé pendant le match : te revoilà avant. Rejoue-le.",
            "Das Spiel wurde mitten im Match beendet, du bist wieder davor. Spiel es noch einmal.",
            "El juego se cerró en mitad del partido: vuelves a estar antes. Juégalo otra vez.",
            "Gra zamknęła się w trakcie meczu, więc jesteś znowu przed nim. Zagraj go jeszcze raz.",
            "O jogo fechou no meio da partida, então você voltou para antes dela. Jogue de novo.",
            "游戏在比赛中关闭了，已回到赛前。再打一次吧。",
            "Spelet stängdes mitt i matchen, så du är tillbaka före den. Spela den igen.",
            "Oyun maç sırasında kapandı, maçtan öncesine döndün. Yeniden oyna.",
            "Igra se zatvorila usred meča, pa si opet prije njega. Odigraj ga ponovno.",
            "Het spel sloot midden in de wedstrijd, dus je staat er weer voor. Speel hem opnieuw.",
            "A játék meccs közben bezárult, ezért újra előtte vagy. Játszd le még egyszer.",
            "Il gioco si è chiuso durante la partita: sei di nuovo prima. Rigiocala.",
            "試合中にゲームが終了したため、試合前に戻りました。もう一度プレイしてください。",
            "Ойын матч ортасында жабылды, сондықтан сіз қайта матч алдындасыз. Оны қайта ойнаңыз.",
            "경기 중에 게임이 종료되어 경기 전으로 돌아왔습니다. 다시 플레이하세요.",
            "Jocul s-a închis în timpul meciului, așa că ești din nou înainte de el. Joacă-l din nou.",
            "Hra sa zavrela uprostred zápasu, takže si opäť pred ním. Zahraj ho znova.");

        public static readonly L10n ConfirmDelete = T("Delete this save for good?", "Видалити це збереження назавжди?", "Удалить это сохранение навсегда?",
            "Supprimer cette sauvegarde définitivement ?", "Diesen Spielstand endgültig löschen?", "¿Borrar esta partida para siempre?",
            "Usunąć ten zapis na zawsze?", "Apagar este save de vez?", "永久删除此存档？", "Radera den här sparningen för gott?",
            "Bu kayıt kalıcı olarak silinsin mi?", "Trajno izbrisati ovo spremanje?", "Deze opslag definitief verwijderen?",
            "Végleg törlöd ezt a mentést?", "Eliminare definitivamente questo salvataggio?", "このセーブを完全に削除しますか？",
            "Осы сақталымды біржола өшіресіз бе?", "이 저장을 영구 삭제할까요?", "Ștergi definitiv această salvare?", "Natrvalo zmazať toto uloženie?");

        public static readonly L10n Delete = T("Delete", "Видалити", "Удалить", "Supprimer", "Löschen", "Borrar", "Usuń", "Apagar", "删除", "Radera",
            "Sil", "Izbriši", "Verwijderen", "Törlés", "Elimina", "削除", "Өшіру", "삭제", "Șterge", "Zmazať");

        public static readonly L10n NoSpace = T("Not enough disk space for a save (needs about {0} MB)", "Замало місця на диску для збереження (треба ~{0} МБ)",
            "Мало места на диске для сохранения (нужно ~{0} МБ)", "Pas assez d'espace disque (il faut ~{0} Mo)", "Zu wenig Speicherplatz (nötig ~{0} MB)",
            "No hay espacio suficiente en el disco (hacen falta ~{0} MB)", "Za mało miejsca na dysku (potrzeba ~{0} MB)", "Pouco espaço em disco (precisa de ~{0} MB)",
            "磁盘空间不足（约需 {0} MB）", "För lite diskutrymme (behövs ~{0} MB)", "Diskte yeterli yer yok (~{0} MB gerekli)", "Premalo prostora na disku (treba ~{0} MB)",
            "Te weinig schijfruimte (nodig ~{0} MB)", "Kevés a hely a lemezen (~{0} MB kell)", "Spazio su disco insufficiente (servono ~{0} MB)",
            "ディスクの空き容量が足りません（約 {0} MB 必要）", "Дискіде орын жеткіліксіз (~{0} МБ керек)", "디스크 공간이 부족합니다 (약 {0}MB 필요)",
            "Spațiu insuficient pe disc (e nevoie de ~{0} MB)", "Málo miesta na disku (treba ~{0} MB)");

        // ---- MaxVolt Mods panel ----
        public static readonly L10n SetKeep = T("Manual saves to keep", "Скільки ручних збережень тримати", "Сколько ручных сохранений хранить",
            "Sauvegardes manuelles à garder", "Manuelle Spielstände behalten", "Partidas manuales a conservar", "Ile ręcznych zapisów trzymać",
            "Saves manuais a manter", "保留的手动存档数", "Manuella sparningar att behålla", "Saklanacak elle kayıt sayısı", "Koliko ručnih spremanja čuvati",
            "Handmatige opslagen bewaren", "Megtartott kézi mentések", "Salvataggi manuali da tenere", "保持する手動セーブ数", "Қанша қолмен сақталым сақтау",
            "보관할 수동 저장 수", "Câte salvări manuale păstrezi", "Koľko ručných uložení držať");

        public static readonly L10n SetKeepHint = T("Each one is about 20 MB and also goes to Steam Cloud. The oldest is removed first",
            "Кожне займає ~20 МБ і теж іде в Steam Cloud. Найстаріше видаляється першим",
            "Каждое занимает ~20 МБ и тоже уходит в Steam Cloud. Самое старое удаляется первым",
            "Chacune pèse ~20 Mo et part aussi dans le Steam Cloud. La plus ancienne part en premier",
            "Jeder ist ~20 MB groß und landet auch in der Steam Cloud. Der älteste fliegt zuerst",
            "Cada una ocupa ~20 MB y también va a Steam Cloud. La más antigua se borra primero",
            "Każdy ma ~20 MB i trafia też do Steam Cloud. Najstarszy znika pierwszy",
            "Cada um tem ~20 MB e também vai para o Steam Cloud. O mais antigo sai primeiro",
            "每个约 20 MB，也会同步到 Steam 云。最旧的先删除",
            "Varje är ~20 MB och hamnar även i Steam Cloud. Den äldsta tas bort först",
            "Her biri ~20 MB ve Steam Cloud'a da gider. En eskisi önce silinir",
            "Svako ima ~20 MB i ide i u Steam Cloud. Najstarije se briše prvo",
            "Elk is ~20 MB en gaat ook naar Steam Cloud. De oudste gaat eerst weg",
            "Mindegyik ~20 MB, és a Steam Cloudba is felkerül. A legrégebbi törlődik először",
            "Ognuno pesa ~20 MB e finisce anche nello Steam Cloud. Il più vecchio va via per primo",
            "1つ約20MBで、Steamクラウドにも保存されます。古いものから削除",
            "Әрқайсысы ~20 МБ және Steam Cloud-қа да түседі. Ең ескісі бірінші өшіріледі",
            "각각 약 20MB이며 Steam 클라우드에도 올라갑니다. 가장 오래된 것부터 삭제",
            "Fiecare are ~20 MB și ajunge și în Steam Cloud. Cea mai veche se șterge prima",
            "Každé má ~20 MB a ide aj do Steam Cloud. Najstaršie sa maže prvé");

        public static readonly L10n SetMatch = T("Save before each of your matches", "Зберігати перед кожним своїм матчем", "Сохранять перед каждым своим матчем",
            "Sauvegarder avant chacun de tes matchs", "Vor jedem eigenen Match speichern", "Guardar antes de cada partido tuyo",
            "Zapisywać przed każdym swoim meczem", "Salvar antes de cada partida sua", "每场自己的比赛前自动保存", "Spara före varje egen match",
            "Kendi her maçından önce kaydet", "Spremi prije svakog svog meča", "Opslaan voor elke eigen wedstrijd", "Mentés minden saját meccs előtt",
            "Salva prima di ogni tua partita", "自チームの試合前に毎回セーブ", "Әр өз матчыңыз алдында сақтау", "내 경기 전마다 저장",
            "Salvează înainte de fiecare meci al tău", "Ukladať pred každým svojím zápasom");

        public static readonly L10n SetMatchHint = T("Live or quick result. If the game crashes mid-match, Continue brings you back before it. Don't like a result? Load and replay. The last 3 are kept",
            "Живий чи швидкий результат. Якщо гра вилетить посеред матчу, «Продовжити» поверне тебе перед ним. Не сподобався результат — завантаж і перезіграй. Тримаю останні 3",
            "Живой или быстрый результат. Если игра вылетит посреди матча, «Продолжить» вернёт тебя перед ним. Не понравился результат — загрузи и переиграй. Храню последние 3",
            "En direct ou résultat rapide. Si le jeu plante en plein match, Continuer te ramène avant. Résultat raté ? Charge et rejoue. Les 3 derniers sont gardés",
            "Live oder Schnellergebnis. Stürzt das Spiel mitten im Match ab, bringt dich Fortsetzen davor zurück. Ergebnis gefällt nicht? Laden und neu spielen. Die letzten 3 bleiben",
            "En directo o resultado rápido. Si el juego se cierra a mitad del partido, Continuar te devuelve a antes. ¿No te gusta el resultado? Carga y repite. Se guardan los 3 últimos",
            "Na żywo lub szybki wynik. Gdy gra padnie w trakcie meczu, Kontynuuj wróci cię przed niego. Wynik się nie podoba? Wczytaj i zagraj ponownie. Trzymam ostatnie 3",
            "Ao vivo ou resultado rápido. Se o jogo travar no meio da partida, Continuar te leva para antes dela. Não gostou do resultado? Carregue e jogue de novo. Guardo os 3 últimos",
            "直播或快速结果均可。比赛中崩溃时，「继续」会回到赛前。不满意结果？读档重打。保留最近 3 个",
            "Live eller snabbresultat. Kraschar spelet mitt i matchen tar Fortsätt dig tillbaka före den. Ogillar du resultatet? Ladda och spela om. De 3 senaste sparas",
            "Canlı ya da hızlı sonuç. Oyun maç ortasında çökerse Devam seni maçtan öncesine döndürür. Sonucu beğenmedin mi? Yükle ve yeniden oyna. Son 3 tanesi saklanır",
            "Uživo ili brzi rezultat. Ako igra padne usred meča, Nastavi te vraća prije njega. Ne sviđa ti se rezultat? Učitaj i odigraj ponovno. Čuvam zadnja 3",
            "Live of snel resultaat. Crasht het spel midden in een wedstrijd, dan brengt Doorgaan je ervoor terug. Uitslag niet goed? Laad en speel opnieuw. De laatste 3 blijven",
            "Élő vagy gyors eredmény. Ha a játék meccs közben összeomlik, a Folytatás visszavisz elé. Nem tetszik az eredmény? Töltsd be és játszd újra. Az utolsó 3 marad",
            "Dal vivo o risultato rapido. Se il gioco crasha a metà partita, Continua ti riporta a prima. Risultato non buono? Carica e rigioca. Tengo gli ultimi 3",
            "ライブでもクイック結果でも。試合中にクラッシュしたら「続ける」で試合前に戻ります。結果が不満ならロードしてやり直し。直近3つを保持",
            "Тікелей немесе жылдам нәтиже. Ойын матч ортасында құласа, «Жалғастыру» сізді матч алдына қайтарады. Нәтиже ұнамады ма? Жүктеп, қайта ойнаңыз. Соңғы 3-еуі сақталады",
            "라이브든 빠른 결과든. 경기 중 꺼지면 '계속'이 경기 전으로 돌려줍니다. 결과가 마음에 안 들면 불러와서 다시. 최근 3개 보관",
            "Live sau rezultat rapid. Dacă jocul se închide în timpul meciului, Continuă te duce înapoi înainte de el. Nu-ți place rezultatul? Încarcă și rejoacă. Păstrez ultimele 3",
            "Naživo alebo rýchly výsledok. Ak hra spadne uprostred zápasu, Pokračovať ťa vráti pred neho. Nepáči sa výsledok? Načítaj a hraj znova. Držím posledné 3");

        public static readonly L10n SetUndo = T("Keep a copy before each load", "Робити копію перед кожним завантаженням", "Делать копию перед каждой загрузкой",
            "Garder une copie avant chaque chargement", "Vor jedem Laden eine Kopie behalten", "Guardar una copia antes de cada carga",
            "Robić kopię przed każdym wczytaniem", "Fazer uma cópia antes de cada carregamento", "每次读档前保留一份副本", "Spara en kopia före varje laddning",
            "Her yüklemeden önce bir kopya sakla", "Čuvaj kopiju prije svakog učitavanja", "Kopie bewaren voor elke keer laden", "Másolat minden betöltés előtt",
            "Tieni una copia prima di ogni caricamento", "ロード前に毎回コピーを残す", "Әр жүктеу алдында көшірме жасау", "불러오기 전마다 사본 남기기",
            "Păstrează o copie înainte de fiecare încărcare", "Robiť kópiu pred každým načítaním");

        public static readonly L10n SetUndoHint = T("Loaded the wrong one? Load «Before load» and you're back",
            "Не та копія? Завантаж «Перед завантаженням» — і все як було",
            "Не та копия? Загрузи «Перед загрузкой» — и всё как было",
            "Mauvais chargement ? Charge « Avant le chargement » et tu reviens",
            "Falsch geladen? Lade „Vor dem Laden“ und du bist zurück",
            "¿Cargaste la que no era? Carga «Antes de cargar» y vuelves",
            "Wczytałeś nie to? Wczytaj „Przed wczytaniem” i wracasz",
            "Carregou o errado? Carregue «Antes de carregar» e volte",
            "读错了？读取「读档前」即可回来",
            "Fel laddning? Ladda ”Före laddning” så är du tillbaka",
            "Yanlış mı yükledin? «Yüklemeden önce»yi yükle, geri dönersin",
            "Učitao krivo? Učitaj «Prije učitavanja» i vraćen si",
            "Verkeerde geladen? Laad ‘Voor het laden’ en je bent terug",
            "Rosszat töltötted be? Töltsd be a „Betöltés előtt” mentést, és visszaállsz",
            "Caricato quello sbagliato? Carica «Prima del caricamento» e torni indietro",
            "間違えてロードしたら「ロード前」をロードすれば戻れます",
            "Қате жүктедіңіз бе? «Жүктеу алдында» жүктеңіз — орныңызға ораласыз",
            "잘못 불러왔나요? '불러오기 전'을 불러오면 돌아갑니다",
            "Ai încărcat greșit? Încarcă „Înainte de încărcare” și revii",
            "Načítal si zlé? Načítaj „Pred načítaním“ a si späť");

        public static readonly L10n SetButton = T("Rewind button on the top bar", "Кнопка Rewind на верхній панелі", "Кнопка Rewind на верхней панели",
            "Bouton Rewind dans la barre du haut", "Rewind-Knopf in der oberen Leiste", "Botón Rewind en la barra superior", "Przycisk Rewind na górnym pasku",
            "Botão Rewind na barra superior", "顶部栏的 Rewind 按钮", "Rewind-knapp i övre fältet", "Üst çubukta Rewind düğmesi", "Gumb Rewind na gornjoj traci",
            "Rewind-knop in de bovenbalk", "Rewind gomb a felső sávon", "Pulsante Rewind nella barra in alto", "上部バーに Rewind ボタン",
            "Жоғарғы панельдегі Rewind түймесі", "상단 바에 Rewind 버튼", "Buton Rewind în bara de sus", "Tlačidlo Rewind na hornej lište");
    }
}
