"""Fix: the game's glossary DOES explain the sponsor rules. Replace the intro (everything before the first
heading) and rename the rules section in all Auto Sponsors descriptions.
usage: python -I fix_intro.py <EM26Assistant dir>"""
import sys
from pathlib import Path

root = Path(sys.argv[1]) / "AutoSponsors" / "store"

FIX = {
    "en": ("Sponsors in EM26 are explained in the game's glossary, but keeping it all in mind is a chore: matching the team rating against the tiers, keeping the Event Manager's odds in mind, comparing quests, and remembering that a sponsor who says no won't answer offers for a year. I got tired of doing that by hand, so I made a mod that does it on its own.",
           "## How the game actually decides", "## The rules in short"),
    "uk": ("Спонсори в EM26 описані в глосарії гри, але тримати все це в голові морока: звіряти рейтинг команди з рівнями, пам'ятати про шанс відмови від івент-менеджера, порівнювати завдання і не забувати, що спонсор, який відмовив, рік не відповідає на пропозиції. Мені набридло робити це руками, тому зробив мод, який робить це сам.",
           "## Як гра насправді вирішує", "## Коротко про правила"),
    "ru": ("Спонсоры в EM26 описаны в глоссарии игры, но держать всё это в голове морока: сверять рейтинг команды с уровнями, помнить о шансе отказа от ивент-менеджера, сравнивать задания и не забывать, что отказавший спонсор год не отвечает на предложения. Мне надоело делать это руками, поэтому сделал мод, который делает это сам.",
           "## Как игра на самом деле решает", "## Коротко о правилах"),
    "fr": ("Les sponsors d'EM26 sont expliqués dans le glossaire du jeu, mais tout garder en tête est une corvée : comparer la note de l'équipe aux niveaux, penser aux chances de refus liées à l'Event Manager, comparer les missions et se rappeler qu'un sponsor qui dit non ne répond plus pendant un an. J'en avais marre de le faire à la main, alors j'ai fait un mod qui s'en occupe tout seul.",
           "## Comment le jeu décide vraiment", "## Les règles en bref"),
    "de": ("Sponsoren sind in EM26 im Glossar des Spiels erklärt, aber das alles im Kopf zu behalten ist mühsam: das Team-Rating mit den Stufen abgleichen, an die Absagechance durch den Event Manager denken, Aufgaben vergleichen und nicht vergessen, dass ein Sponsor nach einer Absage ein Jahr lang nicht antwortet. Ich hatte keine Lust mehr, das von Hand zu machen, also habe ich einen Mod gebaut, der das selbst erledigt.",
           "## Wie das Spiel wirklich entscheidet", "## Die Regeln kurz"),
    "es": ("Los patrocinadores de EM26 están explicados en el glosario del juego, pero tenerlo todo en la cabeza es un lío: cuadrar la valoración del equipo con los niveles, tener en cuenta la probabilidad de rechazo según el Event Manager, comparar misiones y recordar que un patrocinador que dice que no deja de contestar durante un año. Me cansé de hacerlo a mano, así que hice un mod que lo hace solo.",
           "## Cómo decide de verdad el juego", "## Las reglas en breve"),
    "pl": ("Sponsorzy w EM26 są opisani w glosariuszu gry, ale trzymanie tego wszystkiego w głowie to męczarnia: porównywanie oceny drużyny z poziomami, pamiętanie o szansie odmowy zależnej od Event Managera, porównywanie zadań i pamiętanie, że sponsor, który odmówił, przez rok nie odpowiada na oferty. Miałem dość robienia tego ręcznie, więc zrobiłem moda, który robi to sam.",
           "## Jak gra naprawdę decyduje", "## Zasady w skrócie"),
    "pt": ("Os patrocinadores do EM26 estão explicados no glossário do jogo, mas guardar tudo isso na cabeça é um saco: comparar a nota do time com os níveis, lembrar da chance de recusa ligada ao Event Manager, comparar missões e não esquecer que um patrocinador que recusa passa um ano sem responder. Cansei de fazer isso na mão, então fiz um mod que faz sozinho.",
           "## Como o jogo decide de verdade", "## As regras em resumo"),
    "zh": ("EM26 的赞助商规则在游戏术语表里有说明，但要一直记着这些很麻烦：拿队伍评分对照各个等级、考虑活动经理带来的拒绝概率、比较各家任务，还得记住被拒绝后一整年都不会再回复报价。我不想再手动做这些，于是做了一个自动处理的模组。",
           "## 游戏到底怎么决定", "## 规则速览"),
    "sv": ("Sponsorer i EM26 förklaras i spelets ordlista, men att hålla allt i huvudet är ett slit: jämföra lagets betyg med nivåerna, tänka på risken för nej som beror på Event Managern, jämföra uppdrag och komma ihåg att en sponsor som tackat nej inte svarar på ett år. Jag tröttnade på att göra det för hand, så jag gjorde ett mod som sköter det själv.",
           "## Hur spelet faktiskt bestämmer", "## Reglerna i korthet"),
    "tr": ("EM26'da sponsorlar oyunun sözlüğünde anlatılıyor, ama hepsini akılda tutmak tam bir eziyet: takım puanını seviyelerle karşılaştırmak, Event Manager'a bağlı red ihtimalini hesaba katmak, görevleri kıyaslamak ve reddeden sponsorun bir yıl boyunca cevap vermediğini unutmamak. Bunu elle yapmaktan bıktım, ben de kendi kendine yapan bir mod yaptım.",
           "## Oyun gerçekte nasıl karar veriyor", "## Kısaca kurallar"),
    "nl": ("Sponsors in EM26 worden uitgelegd in de woordenlijst van het spel, maar dat allemaal onthouden is een klus: de teamrating naast de tiers leggen, rekening houden met de kans op nee via de Event Manager, quests vergelijken en niet vergeten dat een sponsor die nee zegt een jaar lang niet reageert. Ik was het zat om dat met de hand te doen, dus heb ik een mod gemaakt die het zelf doet.",
           "## Hoe het spel echt beslist", "## De regels in het kort"),
    "hu": ("Az EM26-ban a szponzorokat elmagyarázza a játék szószedete, de mindezt fejben tartani macerás: összevetni a csapat értékelését a szintekkel, számolni az Event Managertől függő elutasítási eséllyel, összehasonlítani a küldetéseket, és nem elfelejteni, hogy az elutasító szponzor egy évig nem válaszol. Elegem lett abból, hogy ezt kézzel csinálom, ezért csináltam egy modot, ami magától intézi.",
           "## Hogyan dönt valójában a játék", "## A szabályok röviden"),
    "it": ("Gli sponsor di EM26 sono spiegati nel glossario del gioco, ma tenere tutto a mente è una fatica: confrontare la valutazione della squadra con i livelli, considerare la probabilità di rifiuto legata all'Event Manager, confrontare le missioni e ricordare che uno sponsor che dice di no non risponde per un anno. Mi ero stufato di farlo a mano, così ho fatto una mod che se ne occupa da sola.",
           "## Come decide davvero il gioco", "## Le regole in breve"),
    "ja": ("EM26 のスポンサーはゲーム内の用語集で説明されていますが、全部を頭に入れておくのは面倒です。チーム評価とランクの照合、イベントマネージャー次第の拒否率、クエストの比較、そして一度断ったスポンサーは一年間返事をしないこと。手作業でやるのに疲れたので、自動でやってくれる MOD を作りました。",
           "## ゲームの実際の判定", "## ルールのまとめ"),
    "ko": ("EM26의 스폰서는 게임 용어집에 설명돼 있지만, 이걸 다 머리에 담고 있기는 번거롭습니다. 팀 평점과 등급 대조, 이벤트 매니저에 따른 거절 확률, 퀘스트 비교, 그리고 한 번 거절한 스폰서는 1년 동안 답하지 않는다는 점까지. 손으로 하기 지겨워서, 알아서 처리해 주는 모드를 만들었습니다.",
           "## 게임이 실제로 결정하는 방식", "## 규칙 요약"),
    "ro": ("Sponsorii din EM26 sunt explicați în glosarul jocului, dar să ții totul minte e o corvoadă: să compari ratingul echipei cu nivelurile, să ții cont de șansa de refuz dată de Event Manager, să compari misiunile și să nu uiți că un sponsor care refuză nu mai răspunde un an. M-am săturat să fac asta de mână, așa că am făcut un mod care se ocupă singur.",
           "## Cum decide de fapt jocul", "## Regulile pe scurt"),
}

for lang, (intro, old_h, new_h) in FIX.items():
    p = root / f"workshop.{lang}.md"
    s = p.read_text(encoding="utf8")
    first = s.index("\n## ")
    s = intro + "\n" + s[first:]
    if old_h not in s:
        raise SystemExit(f"{lang}: heading not found: {old_h}")
    s = s.replace(old_h, new_h)
    p.write_text(s, encoding="utf8")
print("fixed:", len(FIX))
