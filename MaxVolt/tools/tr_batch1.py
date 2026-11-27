from pathlib import Path
import sys
ROOT = Path(sys.argv[1])
CODE = r'[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]'
KOFI = "[Ko-fi](https://ko-fi.com/maxvolt)"
DON = "[Donatello](https://donatello.to/maksymtsapok)"

AS = {}
HUB = {}

# ---------------- RU ----------------
AS["ru"] = f"""Спонсоры в EM26 работают по правилам, которые игра нигде не объясняет. Я покопался в коде игры, и вот что выходит: PR вообще ни на что не влияет. Решают рейтинг команды и ивент-менеджер. А спонсор, который отказал, потом год не отвечает на предложения.

Мне надоело каждый раз лезть в окно спонсоров и гадать, поэтому сделал мод, который делает это сам.

## Установка

1. Подписка на Auto Sponsors. Steam сам предложит подписаться ещё и на MaxVolt Mods, без него мод не работает.
2. Один раз этот строку нужно вставить в Steam: Esports Manager 2026 → Свойства → Параметры запуска.
@@CODE@@
3. Всё. Первый запуск чуть дольше, дальше как обычно.

Строка вставляется только один раз. Следующие моды MaxVolt ставятся просто подпиской, обновления приходят сами.

## Что он делает

- Каждый игровой день проверяет, есть ли свободный слот. Если есть, пишет спонсору.
- Берёт самый высокий уровень, который позволяет рейтинг команды. Тем, кто точно откажет, не пишет.
- Среди спонсоров одного уровня смотрит на задания и что за них дают. Если там что-то вроде MVP турнира или выхода в плей-офф, а команда пока слабенькая, такой спонсор уходит в конец очереди. Пока не выполнены все задания, ежемесячных денег от спонсора нет вообще.
- После отказа в тот же день пишет следующему в этой категории.
- Награды за задания забирает сам: деньги в бюджет, девайсы в буткемп.
- Девайс от спонсора игра просто кидает в инвентарь, и он там лежит. Мод сравнивает его с тем, что стоит сейчас, и если новый лучше, сразу ставит.
- Работает сам сразу после загрузки карьеры. На F10 видно текущее состояние: сколько слотов занято, какой уровень доступен и какой шанс на согласие.
- Настройки лежат в главном меню, пункт MAXVOLT MODS: там каждую функцию можно включить или выключить.

## Как игра на самом деле решает

- У каждого уровня есть минимальный рейтинг команды: D 0, C 5, B 9, A 14, S 17.
- PR не учитывается вообще.
- Шанс отказа = 40% минус организация мероприятий ивент-менеджера, делённая на 50. Без ивент-менеджера отказывают 4 из 10. Если у него 20, отказов нет.
- Ежемесячные деньги спонсор платит только когда выполнены все его задания. Новые задания не появляются, то есть отработанный спонсор просто платит и всё.

## Полный автопилот (по умолчанию выключен)

Для тех, кто вообще не хочет думать о спонсорах. Когда у спонсора закончились задания и награды забраны, мод расторгает с ним контракт и берёт свежего того же уровня или выше. Новые задания, новые награды. Честно скажу, денег выходит заметно больше, чем задумали разработчики, поэтому сам автопилот не включается.

## Языки

Уведомления и настройки идут на языке игры, поддерживаются все 20 языков, что есть в игре.

## Совместимость

Старые сейвы работают. Правила игры мод не трогает: делает то же, что можно сделать руками в окне спонсоров, просто сам. Чтобы убрать мод, достаточно отписаться, подписанные контракты остаются. Если уже стоят другие моды на BepInEx, они не ломаются.

## Поддержать

Если мод сэкономил нервы, можно закинуть на кофе: {KOFI} ({DON} для Украины). Оценка и комментарий в Мастерской тоже очень помогают.

MaxVolt
"""
AS["ru"] = AS["ru"].replace("Один раз этот строку нужно", "Один раз эту строку нужно")

HUB["ru"] = f"""MaxVolt Mods — это основа для всех моих модов к EM26. Сама по себе игру не меняет: ставит загрузчик модов и подтягивает все подписанные моды MaxVolt. Сделал её, чтобы не возиться с архивами и папками: один раз настроил, а дальше каждый мод ставится просто подпиской.

## Установка

1. Подписка на этот предмет.
2. Один раз эту строку нужно вставить в Steam: Esports Manager 2026 → Свойства → Параметры запуска.
@@CODE@@
3. Всё. Первый запуск чуть дольше, дальше как обычно.

## Что внутри

- Пункт MAXVOLT MODS в главном меню: список модов, у каждого свой переключатель и настройки.
- Моды MaxVolt подтягиваются из подписок сами, обновления тоже. После подписки мод работает со следующего запуска.
- Если в игре уже стоит BepInEx от других модов, он остаётся как есть, ничего не ломается.
- Язык тот же, что в игре, поддерживаются все 20 языков.

## Моды MaxVolt

- Auto Sponsors: сам подписывает лучших спонсоров, которых реально может получить команда, забирает награды за задания и ставит лучшие девайсы.

## Как убрать

Сначала стереть строку из параметров запуска, а уже потом отписаться. Если отписаться со строкой, Steam не сможет запустить игру. Чтобы убрать и сам загрузчик, в папке игры удаляются winhttp.dll, doorstop_config.ini, .doorstop_version и папки BepInEx и dotnet.

## Поддержать

Если моды сэкономили нервы, можно закинуть на кофе: {KOFI} ({DON} для Украины). Оценка и комментарий в Мастерской тоже очень помогают.

MaxVolt
"""

# ---------------- FR ----------------
AS["fr"] = f"""Dans EM26, les sponsors suivent des règles que le jeu n'explique nulle part. J'ai fouillé dans le code du jeu, et voilà ce qui en ressort : la PR ne sert à rien. Ce qui compte, c'est la note de l'équipe et l'Event Manager. Et un sponsor qui dit non ne répond plus aux offres pendant un an.

J'en avais marre d'ouvrir la fenêtre des sponsors et de deviner, alors j'ai fait un mod qui s'en occupe tout seul.

## Installation

1. Un abonnement à Auto Sponsors. Steam propose aussi MaxVolt Mods dans la foulée, le mod en a besoin.
2. Cette ligne va une seule fois dans Steam : Esports Manager 2026 → Propriétés → Options de lancement.
@@CODE@@
3. C'est tout. Le premier lancement est un peu plus long, ensuite tout est comme d'habitude.

La ligne ne se colle qu'une fois. Les autres mods MaxVolt s'installent par simple abonnement, et les mises à jour arrivent toutes seules.

## Ce qu'il fait

- Chaque jour de jeu, il regarde s'il y a un emplacement libre. Si oui, il contacte un sponsor.
- Il vise le niveau le plus haut que permet la note de l'équipe et ne contacte pas ceux qui diraient non de toute façon.
- À niveau égal, il compare les missions de chaque sponsor et ce qu'elles rapportent. Si on y trouve un MVP de tournoi ou une qualification en playoffs alors que l'équipe n'en est pas encore là, ce sponsor passe en fin de liste. Tant que toutes les missions ne sont pas faites, un sponsor ne verse rien chaque mois.
- Après un refus, il passe au suivant de la même catégorie le jour même.
- Il récupère seul les récompenses des missions : l'argent va au budget, les équipements au bootcamp.
- Le jeu se contente de mettre l'équipement d'un sponsor dans l'inventaire. Le mod le compare à celui en place et, s'il est meilleur, l'installe tout de suite.
- Il tourne tout seul dès qu'une carrière est chargée. F10 affiche l'état : emplacements occupés, meilleur niveau accessible et chances d'un oui.
- Les réglages sont dans le menu principal, rubrique MAXVOLT MODS : chaque fonction s'y active ou s'y coupe.

## Comment le jeu décide vraiment

- Chaque niveau exige une note d'équipe minimale : D 0, C 5, B 9, A 14, S 17.
- La PR n'est pas prise en compte du tout.
- Chance de refus = 40 % moins l'organisation d'événements de l'Event Manager divisée par 50. Sans Event Manager, 4 offres sur 10 échouent. À 20, aucune.
- Un sponsor ne paie chaque mois qu'une fois toutes ses missions terminées. Les missions ne se renouvellent jamais, donc un sponsor terminé paie, et c'est tout.

## Pilote automatique complet (désactivé par défaut)

Pour ceux qui ne veulent plus du tout s'occuper des sponsors. Quand un sponsor n'a plus de missions et que les récompenses sont récupérées, le mod met fin au contrat et en signe un nouveau du même niveau ou plus haut. Nouvelles missions, nouvelles récompenses. Franchement, ça rapporte bien plus que ce que les devs avaient prévu, c'est pour ça que le pilote automatique ne s'active jamais tout seul.

## Langues

Les notifications et les réglages suivent la langue du jeu. Les 20 langues du jeu sont couvertes.

## Compatibilité

Les anciennes sauvegardes fonctionnent. Le mod ne change aucune règle du jeu : il fait seulement ce qu'on peut faire à la main dans la fenêtre des sponsors. Se désabonner suffit pour l'enlever, les contrats signés restent. Les autres mods BepInEx déjà installés continuent de marcher.

## Soutenir

Si le mod a épargné quelques nerfs, un café fait toujours plaisir sur {KOFI} ({DON} pour l'Ukraine). Une note et un commentaire sur la page du Workshop aident beaucoup aussi.

MaxVolt
"""

HUB["fr"] = f"""MaxVolt Mods, c'est la base de tous mes mods pour EM26. Toute seule, elle ne change rien au jeu : elle installe le chargeur de mods et récupère tous les mods MaxVolt auxquels on est abonné. Je l'ai faite pour ne plus avoir à jongler avec des archives et des dossiers : on règle une fois, et ensuite chaque mod n'est qu'un abonnement.

## Installation

1. Un abonnement à cet élément.
2. Cette ligne va une seule fois dans Steam : Esports Manager 2026 → Propriétés → Options de lancement.
@@CODE@@
3. C'est tout. Le premier lancement est un peu plus long, ensuite tout est comme d'habitude.

## Ce qu'il y a dedans

- Une entrée MAXVOLT MODS dans le menu principal : la liste des mods, chacun avec son interrupteur et ses réglages.
- Les mods MaxVolt sont récupérés tout seuls depuis les abonnements, les mises à jour aussi. Après l'abonnement, un mod marche dès le lancement suivant.
- Si un BepInEx d'autres mods est déjà installé, il reste tel quel et rien ne casse.
- Elle parle la langue du jeu, les 20.

## Mods MaxVolt

- Auto Sponsors : signe les meilleurs sponsors que l'équipe peut vraiment obtenir, récupère les récompenses des missions et installe les meilleurs équipements.

## Pour l'enlever

D'abord la ligne de lancement, ensuite l'abonnement. Avec la ligne toujours là et sans abonnement, Steam ne peut pas lancer le jeu. Pour enlever le chargeur lui-même, il faut supprimer winhttp.dll, doorstop_config.ini, .doorstop_version et les dossiers BepInEx et dotnet dans le dossier du jeu.

## Soutenir

Si les mods ont épargné quelques nerfs, un café fait toujours plaisir sur {KOFI} ({DON} pour l'Ukraine). Une note et un commentaire sur la page du Workshop aident beaucoup aussi.

MaxVolt
"""

# ---------------- DE ----------------
AS["de"] = f"""Sponsoren laufen in EM26 nach Regeln, die das Spiel nirgends erklärt. Ich habe mich durch den Code des Spiels gewühlt, und das kommt dabei raus: PR bringt gar nichts. Entscheidend sind das Team-Rating und der Event Manager. Und ein Sponsor, der absagt, beantwortet ein ganzes Jahr lang keine Angebote mehr.

Ich hatte keine Lust mehr, jedes Mal das Sponsorenfenster zu öffnen und zu raten, also habe ich einen Mod gebaut, der das selbst erledigt.

## Installation

1. Ein Abo für Auto Sponsors. Steam bietet MaxVolt Mods gleich mit an, der Mod braucht es.
2. Diese Zeile kommt einmalig in Steam: Esports Manager 2026 → Eigenschaften → Startoptionen.
@@CODE@@
3. Das war's. Der erste Start dauert etwas länger, danach läuft alles wie gewohnt.

Die Zeile wird nur einmal eingefügt. Weitere MaxVolt-Mods sind nur noch ein Abo, Updates kommen von selbst.

## Was er macht

- An jedem Spieltag schaut er, ob ein Platz frei ist. Wenn ja, schreibt er einen Sponsor an.
- Er nimmt die höchste Stufe, die das Team-Rating hergibt, und lässt Sponsoren aus, die sowieso absagen würden.
- Innerhalb einer Stufe vergleicht er die Aufgaben der Sponsoren und was sie einbringen. Steht da so etwas wie Turnier-MVP oder Playoffs und das Team ist noch nicht so weit, rutscht dieser Sponsor ans Ende der Liste. Solange nicht alle Aufgaben erledigt sind, zahlt ein Sponsor monatlich gar nichts.
- Nach einer Absage geht er am selben Tag zum Nächsten in dieser Kategorie.
- Belohnungen für Aufgaben holt er selbst ab: Geld ins Budget, Geräte ins Bootcamp.
- Das Spiel legt ein Sponsorgerät einfach ins Inventar und lässt es dort liegen. Der Mod vergleicht es mit dem, das gerade im Einsatz ist, und baut es sofort ein, wenn es besser ist.
- Er läuft von selbst, sobald eine Karriere geladen ist. F10 zeigt den Stand: belegte Plätze, die beste erreichbare Stufe und die Chance auf eine Zusage.
- Die Einstellungen liegen im Hauptmenü unter MAXVOLT MODS, dort lässt sich jede Funktion an- und ausschalten.

## Wie das Spiel wirklich entscheidet

- Jede Stufe braucht ein Mindest-Rating des Teams: D 0, C 5, B 9, A 14, S 17.
- PR wird überhaupt nicht geprüft.
- Absagechance = 40 % minus Eventorganisation des Event Managers geteilt durch 50. Ohne Event Manager scheitern 4 von 10 Angeboten. Bei 20 keins.
- Ein Sponsor zahlt erst monatlich, wenn alle seine Aufgaben erledigt sind. Aufgaben kommen nie neu dazu, ein fertiger Sponsor zahlt also einfach weiter, und das war's.

## Voller Autopilot (standardmäßig aus)

Für alle, die sich gar nicht mehr um Sponsoren kümmern wollen. Hat ein Sponsor keine Aufgaben mehr und sind die Belohnungen abgeholt, beendet der Mod den Vertrag und holt einen frischen der gleichen oder einer höheren Stufe. Neue Aufgaben, neue Belohnungen. Ehrlich gesagt bringt das deutlich mehr Geld, als die Entwickler vorgesehen haben, deshalb schaltet sich der Autopilot nie von allein ein.

## Sprachen

Benachrichtigungen und Einstellungen folgen der Spielsprache. Alle 20 Sprachen des Spiels sind abgedeckt.

## Kompatibilität

Alte Spielstände funktionieren. Der Mod ändert keine Spielregeln: Er macht nur, was man im Sponsorenfenster auch von Hand machen kann. Abo beenden reicht zum Entfernen, unterschriebene Verträge bleiben. Andere bereits installierte BepInEx-Mods laufen weiter.

## Unterstützen

Wenn der Mod ein paar Nerven gespart hat, freut sich der Autor über einen Kaffee auf {KOFI} ({DON} für die Ukraine). Eine Bewertung und ein Kommentar auf der Workshop-Seite helfen auch sehr.

MaxVolt
"""

HUB["de"] = f"""MaxVolt Mods ist die Basis für alle meine Mods zu EM26. Allein ändert es nichts am Spiel: Es richtet den Mod-Loader ein und holt alle abonnierten MaxVolt-Mods. Gebaut habe ich es, damit niemand mit Archiven und Ordnern herumhantieren muss: einmal einrichten, danach ist jeder Mod nur noch ein Abo.

## Installation

1. Ein Abo für diesen Gegenstand.
2. Diese Zeile kommt einmalig in Steam: Esports Manager 2026 → Eigenschaften → Startoptionen.
@@CODE@@
3. Das war's. Der erste Start dauert etwas länger, danach läuft alles wie gewohnt.

## Was drin ist

- Ein Eintrag MAXVOLT MODS im Hauptmenü: die Liste der Mods, jeder mit eigenem Schalter und eigenen Einstellungen.
- MaxVolt-Mods werden von selbst aus den Abos geholt, Updates genauso. Nach dem Abonnieren läuft ein Mod ab dem nächsten Start.
- Ist BepInEx von anderen Mods schon installiert, bleibt es, wie es ist, und nichts geht kaputt.
- Es spricht die Sprache des Spiels, alle 20.

## MaxVolt-Mods

- Auto Sponsors: holt die besten Sponsoren, die das Team wirklich bekommen kann, sammelt Aufgaben-Belohnungen ein und baut bessere Geräte ein.

## Entfernen

Zuerst muss die Startzeile weg, danach das Abo. Ist die Zeile noch da und das Abo weg, kann Steam das Spiel nicht starten. Um den Loader selbst zu entfernen, werden winhttp.dll, doorstop_config.ini, .doorstop_version sowie die Ordner BepInEx und dotnet im Spielordner gelöscht.

## Unterstützen

Wenn die Mods ein paar Nerven gespart haben, freut sich der Autor über einen Kaffee auf {KOFI} ({DON} für die Ukraine). Eine Bewertung und ein Kommentar auf der Workshop-Seite helfen auch sehr.

MaxVolt
"""

# ---------------- ES ----------------
AS["es"] = f"""En EM26 los patrocinadores siguen reglas que el juego no explica en ningún sitio. Me metí en el código del juego y esto es lo que sale: la PR no sirve para nada. Lo que cuenta es la valoración del equipo y el Event Manager. Y un patrocinador que dice que no deja de contestar ofertas durante un año entero.

Me cansé de abrir la ventana de patrocinadores y adivinar, así que hice un mod que lo hace solo.

## Instalación

1. Una suscripción a Auto Sponsors. Steam ofrece también MaxVolt Mods de paso, el mod lo necesita.
2. Esta línea va una sola vez en Steam: Esports Manager 2026 → Propiedades → Opciones de lanzamiento.
@@CODE@@
3. Y ya. El primer arranque tarda un poco más, después todo va como siempre.

La línea se pega una sola vez. Cualquier otro mod de MaxVolt es solo una suscripción, y las actualizaciones llegan solas.

## Qué hace

- Cada día de juego mira si hay un hueco libre. Si lo hay, escribe a un patrocinador.
- Va a por el nivel más alto que permite la valoración del equipo y no escribe a los que dirían que no de todas formas.
- Dentro de un nivel compara las misiones de cada patrocinador y lo que pagan. Si hay cosas como MVP de torneo o llegar a playoffs y el equipo aún no está para eso, ese patrocinador pasa al final de la cola. Hasta que no se cumplen todas las misiones, un patrocinador no paga nada al mes.
- Tras un no, ese mismo día pasa al siguiente de esa categoría.
- Cobra solo las recompensas de las misiones: el dinero va al presupuesto, los dispositivos al bootcamp.
- El juego deja el dispositivo de un patrocinador en el inventario y ahí se queda. El mod lo compara con el que está en uso y, si el nuevo es mejor, lo pone en el acto.
- Funciona solo en cuanto se carga una partida. F10 muestra cómo va: huecos ocupados, el mejor nivel disponible y la probabilidad de un sí.
- Los ajustes están en el menú principal, en MAXVOLT MODS: ahí cada función se puede activar o desactivar.

## Cómo decide de verdad el juego

- Cada nivel pide una valoración mínima del equipo: D 0, C 5, B 9, A 14, S 17.
- La PR no se comprueba en absoluto.
- Probabilidad de rechazo = 40 % menos la organización de eventos del Event Manager dividida entre 50. Sin Event Manager fallan 4 de cada 10 ofertas. Con 20, ninguna.
- Un patrocinador solo empieza a pagar al mes cuando todas sus misiones están hechas. Las misiones nunca se renuevan, así que un patrocinador terminado paga y punto.

## Piloto automático completo (desactivado por defecto)

Para quien no quiera ocuparse de los patrocinadores para nada. Cuando un patrocinador se queda sin misiones y las recompensas están cobradas, el mod rescinde el contrato y ficha uno nuevo del mismo nivel o más alto. Misiones nuevas, recompensas nuevas. La verdad, da bastante más dinero del que pensaron los desarrolladores, por eso el piloto automático nunca se activa solo.

## Idiomas

Las notificaciones y los ajustes siguen el idioma del juego. Están cubiertos los 20 idiomas del juego.

## Compatibilidad

Las partidas antiguas funcionan. El mod no cambia ninguna regla del juego: solo hace lo que se puede hacer a mano en la ventana de patrocinadores. Basta con cancelar la suscripción para quitarlo, los contratos firmados se quedan. Otros mods de BepInEx ya instalados siguen funcionando.

## Apoyar

Si el mod ahorró algunos nervios, un café siempre se agradece en {KOFI} ({DON} para Ucrania). Una valoración y un comentario en la página del Workshop también ayudan mucho.

MaxVolt
"""

HUB["es"] = f"""MaxVolt Mods es la base de todos mis mods para EM26. Por sí sola no cambia el juego: instala el cargador de mods y trae todos los mods de MaxVolt a los que hay suscripción. La hice para no pelearse con archivos y carpetas: se configura una vez y después cada mod es solo una suscripción.

## Instalación

1. Una suscripción a este elemento.
2. Esta línea va una sola vez en Steam: Esports Manager 2026 → Propiedades → Opciones de lanzamiento.
@@CODE@@
3. Y ya. El primer arranque tarda un poco más, después todo va como siempre.

## Qué incluye

- Una entrada MAXVOLT MODS en el menú principal: la lista de mods, cada uno con su interruptor y sus ajustes.
- Los mods de MaxVolt se cargan solos desde las suscripciones, las actualizaciones también. Tras suscribirse, un mod funciona desde el siguiente arranque.
- Si ya hay un BepInEx de otros mods, se queda como está y no se rompe nada.
- Habla el idioma del juego, los 20.

## Mods de MaxVolt

- Auto Sponsors: ficha a los mejores patrocinadores a los que el equipo puede aspirar de verdad, cobra las recompensas de las misiones y pone mejores dispositivos.

## Cómo quitarlo

Primero fuera la línea de lanzamiento y después la suscripción. Con la línea puesta y sin suscripción, Steam no puede arrancar el juego. Para quitar también el cargador, hay que borrar winhttp.dll, doorstop_config.ini, .doorstop_version y las carpetas BepInEx y dotnet de la carpeta del juego.

## Apoyar

Si los mods ahorraron algunos nervios, un café siempre se agradece en {KOFI} ({DON} para Ucrania). Una valoración y un comentario en la página del Workshop también ayudan mucho.

MaxVolt
"""

# ---------------- PL ----------------
AS["pl"] = f"""Sponsorzy w EM26 działają według zasad, których gra nigdzie nie tłumaczy. Pogrzebałem w kodzie gry i wychodzi na to, że PR w ogóle nic nie daje. Liczą się ocena drużyny i Event Manager. A sponsor, który odmówi, przez rok nie odpowiada na oferty.

Miałem dość ciągłego zaglądania do okna sponsorów i zgadywania, więc zrobiłem moda, który robi to sam.

## Instalacja

1. Subskrypcja Auto Sponsors. Steam od razu zaproponuje też MaxVolt Mods, bez tego mod nie działa.
2. Ta linijka trafia raz do Steama: Esports Manager 2026 → Właściwości → Opcje uruchamiania.
@@CODE@@
3. I tyle. Pierwsze uruchomienie trwa trochę dłużej, potem wszystko jak zwykle.

Linijkę wkleja się tylko raz. Kolejne mody MaxVolt to już sama subskrypcja, aktualizacje przychodzą same.

## Co robi

- Każdego dnia w grze sprawdza, czy jest wolne miejsce. Jeśli jest, pisze do sponsora.
- Bierze najwyższy poziom, na jaki pozwala ocena drużyny, i nie pisze do tych, którzy i tak by odmówili.
- W obrębie poziomu porównuje zadania sponsorów i to, ile za nie płacą. Jeśli jest tam coś w stylu MVP turnieju albo wyjścia do play-offów, a drużyna jeszcze nie ten poziom, taki sponsor ląduje na końcu kolejki. Dopóki nie wszystkie zadania są zrobione, sponsor nie płaci co miesiąc nic.
- Po odmowie tego samego dnia pisze do następnego w tej kategorii.
- Sam odbiera nagrody za zadania: pieniądze do budżetu, sprzęt do bootcampu.
- Gra po prostu wrzuca sprzęt od sponsora do ekwipunku i tam go zostawia. Mod porównuje go z tym, który jest używany, i jeśli nowy jest lepszy, od razu go zakłada.
- Działa sam od razu po wczytaniu kariery. F10 pokazuje stan: zajęte miejsca, najwyższy dostępny poziom i szansę na zgodę.
- Ustawienia są w menu głównym, w MAXVOLT MODS: tam każdą funkcję można włączyć albo wyłączyć.

## Jak gra naprawdę decyduje

- Każdy poziom wymaga minimalnej oceny drużyny: D 0, C 5, B 9, A 14, S 17.
- PR w ogóle nie jest brany pod uwagę.
- Szansa odmowy = 40% minus organizacja wydarzeń Event Managera podzielona przez 50. Bez Event Managera przepada 4 na 10 ofert. Przy 20 żadna.
- Sponsor zaczyna płacić co miesiąc dopiero wtedy, gdy wszystkie jego zadania są zrobione. Nowe zadania się nie pojawiają, więc wyczerpany sponsor po prostu płaci i tyle.

## Pełny autopilot (domyślnie wyłączony)

Dla tych, którzy w ogóle nie chcą się zajmować sponsorami. Gdy sponsorowi skończą się zadania, a nagrody są odebrane, mod rozwiązuje umowę i bierze świeżego z tego samego albo wyższego poziomu. Nowe zadania, nowe nagrody. Szczerze mówiąc, wychodzi z tego sporo więcej pieniędzy, niż przewidzieli twórcy, dlatego autopilot nigdy nie włącza się sam.

## Języki

Powiadomienia i ustawienia są w języku gry, obsługiwane są wszystkie 20 języków z gry.

## Kompatybilność

Stare zapisy działają. Mod nie zmienia żadnych zasad gry: robi tylko to, co można zrobić ręcznie w oknie sponsorów. Żeby go usunąć, wystarczy anulować subskrypcję, podpisane umowy zostają. Inne zainstalowane mody na BepInEx dalej działają.

## Wsparcie

Jeśli mod oszczędził trochę nerwów, kawa zawsze mile widziana na {KOFI} ({DON} dla Ukrainy). Ocena i komentarz na stronie Warsztatu też bardzo pomagają.

MaxVolt
"""

HUB["pl"] = f"""MaxVolt Mods to podstawa wszystkich moich modów do EM26. Sama w sobie gry nie zmienia: instaluje loader modów i dociąga wszystkie zasubskrybowane mody MaxVolt. Zrobiłem ją, żeby nie bawić się archiwami i folderami: raz się ustawia, a potem każdy mod to już tylko subskrypcja.

## Instalacja

1. Subskrypcja tego przedmiotu.
2. Ta linijka trafia raz do Steama: Esports Manager 2026 → Właściwości → Opcje uruchamiania.
@@CODE@@
3. I tyle. Pierwsze uruchomienie trwa trochę dłużej, potem wszystko jak zwykle.

## Co jest w środku

- Pozycja MAXVOLT MODS w menu głównym: lista modów, każdy z własnym przełącznikiem i ustawieniami.
- Mody MaxVolt same dociągają się z subskrypcji, aktualizacje też. Po subskrypcji mod działa od następnego uruchomienia.
- Jeśli w grze jest już BepInEx od innych modów, zostaje bez zmian i nic się nie psuje.
- Mówi w języku gry, we wszystkich 20.

## Mody MaxVolt

- Auto Sponsors: podpisuje najlepszych sponsorów, na jakich drużynę naprawdę stać, odbiera nagrody za zadania i zakłada lepszy sprzęt.

## Jak usunąć

Najpierw trzeba usunąć linijkę z opcji uruchamiania, dopiero potem anulować subskrypcję. Z linijką i bez subskrypcji Steam nie uruchomi gry. Żeby usunąć sam loader, w folderze gry kasuje się winhttp.dll, doorstop_config.ini, .doorstop_version oraz foldery BepInEx i dotnet.

## Wsparcie

Jeśli mody oszczędziły trochę nerwów, kawa zawsze mile widziana na {KOFI} ({DON} dla Ukrainy). Ocena i komentarz na stronie Warsztatu też bardzo pomagają.

MaxVolt
"""

for lang in AS:
    (ROOT / "AutoSponsors" / "store" / f"workshop.{lang}.md").write_text(AS[lang].replace("@@CODE@@", CODE), encoding="utf8")
    (ROOT / "MaxVolt" / "store" / f"hub.{lang}.md").write_text(HUB[lang].replace("@@CODE@@", CODE), encoding="utf8")
print("written:", ", ".join(AS))
