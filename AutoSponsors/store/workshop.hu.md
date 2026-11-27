**[MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) és egy indítási sor nélkül a mod semmit sem csinál.** Csak az Auto Sponsorsra feliratkozni kevés: a Steam felajánlja a „csak ezt az elemet” gombot, és akkor a hub nem települ.

Az EM26-ban a szponzorokat elmagyarázza a játék szószedete, de mindezt fejben tartani macerás: összevetni a csapat értékelését a szintekkel, számolni az Event Managertől függő elutasítási eséllyel, összehasonlítani a küldetéseket, és nem elfelejteni, hogy az elutasító szponzor egy évig nem válaszol. Elegem lett abból, hogy ezt kézzel csinálom, ezért csináltam egy modot, ami magától intézi.

## Telepítés

1. Feliratkozás az Auto Sponsorsra és a [MaxVolt Modsra](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). A Steam szükséges elemekről szóló ablakában a mindkettőre szóló feliratkozást kell választani.
2. Ez a sor egyszer kerül be a Steambe: Esports Manager 2026 → Tulajdonságok → Indítási beállítások.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Ennyi. Az első indítás kicsit tovább tart, utána minden a megszokott.

A sort csak egyszer kell beilleszteni. A többi MaxVolt mod már csak egy feliratkozás, a frissítések maguktól jönnek.

## Mit csinál

- Minden játéknapon megnézi, van-e szabad hely. Ha van, megkeres egy szponzort.
- A csapat értékelése által engedett legmagasabb szintet célozza, és kihagyja azokat, akik úgyis nemet mondanának.
- Egy szinten belül összeveti a szponzorok küldetéseit és azt, mennyit fizetnek. Ha van köztük torna-MVP vagy rájátszásba jutás, és a csapat még nem tart ott, az a szponzor a sor végére kerül. Amíg nincs kész minden küldetés, a szponzor havonta semmit nem fizet.
- Elutasítás után még aznap továbblép a kategória következő szponzorára.
- A küldetésjutalmakat magától begyűjti: a pénz a költségvetésbe, az eszközök a bootcampbe mennek.
- A játék a szponzortól kapott eszközt csak bedobja a raktárba, és ott hagyja. A mod összeveti a használatban lévővel, és ha az új jobb, azonnal felszereli.
- Magától fut, amint betöltődik egy karrier. Az F10 mutatja az állást: foglalt helyek, elérhető legmagasabb szint és az igen esélye.
- A beállítások a főmenüben vannak, a MAXVOLT MODS alatt: ott minden funkció külön be- és kikapcsolható.

## A szabályok röviden

- Minden szint minimális csapatértékelést kér: D 0, C 5, B 9, A 14, S 17.
- A PR-t egyáltalán nem nézi.
- Elutasítás esélye = 40% mínusz az Event Manager rendezvényszervezése osztva 50-nel. Event Manager nélkül 10 ajánlatból 4 elbukik. 20-as értéknél egy sem.
- A szponzor csak akkor kezd havonta fizetni, ha minden küldetése kész. A küldetések soha nem frissülnek, így egy lezárt szponzor egyszerűen fizet, és ennyi.

## Teljes robotpilóta (alapból kikapcsolva)

Azoknak, akik egyáltalán nem akarnak szponzorokkal foglalkozni. Ha egy szponzornak elfogytak a küldetései, és a jutalmak be vannak gyűjtve, a mod felbontja a szerződést, és egy friss szponzort szerződtet ugyanabból vagy magasabb szintről. Új küldetések, új jutalmak. Őszintén szólva ez jóval több pénzt hoz, mint amit a fejlesztők elképzeltek, ezért a robotpilóta magától soha nem kapcsol be.

## Nyelvek

Az értesítések és a beállítások a játék nyelvét követik. A játék mind a 20 nyelve támogatott.

## Kompatibilitás

A régi mentések működnek. A mod nem változtat a játékszabályokon: csak azt csinálja, amit a szponzorablakban kézzel is meg lehet tenni. Leiratkozással eltávolítható, az aláírt szerződések megmaradnak. A már telepített többi BepInEx mod továbbra is működik.

## Támogatás

Ha a mod megspórolt néhány idegszálat, egy kávét mindig szívesen fogad a szerző a [Ko-fi](https://ko-fi.com/maxvolt) oldalon (Ukrajnából: [Donatello](https://donatello.to/maksymtsapok)). Egy értékelés és egy hozzászólás a Műhely oldalán szintén sokat segít.

A forráskód nyílt, megtalálod a [GitHubon](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
