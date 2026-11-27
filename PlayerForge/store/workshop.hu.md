**[MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) és egy indítási opciós sor nélkül a mod nem működik.** Csak a Player Forgera feliratkozni nem elég: a Steam felajánlja a „csak ez az elem” gombot, és akkor a hub nem települ.

Látni akartam a keretben magamat, egy haveromat vagy a kedvenc streameremet, az EM26 viszont erre nem képes. Ezért csináltam a Player Forge-ot: a játékos egyből a karrierben készül el, utána pedig egy rövid kóddal meg lehet osztani.

## Telepítés

1. Feliratkozás a Player Forgera és a [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) elemre. A Steam szükséges elemekről szóló ablakában azt kell választani, amelyik mindkettőre feliratkozik.
2. Ezt a sort egyszer be kell illeszteni a Steamben: Esports Manager 2026 → Tulajdonságok → Indítási beállítások.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. A játék indítása. Az első indítás kicsit tovább tart, utána minden a régi.

Ha a sor egy másik MaxVolt mod miatt már ott van, elég a feliratkozás.

## Mit csinál

- Az F7 vagy a felső sáv „+ Player Forge” gombja megnyitja a mod ablakát.
- Becenév, kereszt- és vezetéknév, ország, születési dátum, nem, szerep (AWPer, Rifler + második szerep), IGL, potenciál és mind a 20 tulajdonság. A Quick level egy kattintással beállítja az összes tulajdonságot.
- A játékos szabadügynökként, egyből a csapatomban vagy az akadémián jelenik meg.
- Újdonság az 1.1-ben: a Szerkesztés fül. A karrier bármelyik játékosánál — a keretemből, az akadémiáról, a szabadügynökök közül vagy bárkinél a keresővel — minden fenti adat és a fotó is módosítható. A játékos a saját klubjában marad, a szabadügynököt pedig egyből a csapatomba vagy az akadémiára vihetem.
- Fotó lemezről vagy linkről. A mod magától kivágja a hátteret és fejre-vállra vágja a képet, így úgy áll, mint az igazi játékosoké, a profilban és a meccsen is. A kivágás a gépen történik, semmi nem megy sehova.
- Minden elkészült játékosnak van kódja: My players → Copy code. Egy haver beilleszti az Add by code-ba, és ugyanez a játékos megjelenik a karrierjében, fotóval együtt.
- Ha ugyanez a játékos már ott van a karrierben, a mod nem csinál ikret.

## Fotó linkről

Hogy a fotó eljusson a haverokhoz, fent kell lennie a neten. Én az imgbb-ra töltöm fel, regisztráció nélkül, „Don't autodelete” beállítással, és onnan veszem a linket. Egy imgbb típusú oldallink is jó, a mod megtalálja rajta a képet. A képernyőképeken látszik, hogy néz ki.

## Hogyan működik

A játékost a játék saját generátora készíti, utána úgy él, mint bárki más: fejlődik, játszik, igazol. A fotó a játék fotómappájában van, és a Steam Cloud szinkronizálja. Ha a modot eltávolítják, a játékosok a karrierben maradnak.

A hátteret egy kis neurális háló, a U-2-Net veszi le az ONNX Runtime-on keresztül, ezért ~16 MB a mod. Ha valamelyik gépen nem indul el, a fotó egyszerűen lágy széleket kap. Rajzokhoz és logókhoz a kivágás kikapcsolható.

## Nyelvek

Az ablak, az értesítések és a beállítások a játék nyelvét követik, a játék mind a 20 nyelve támogatott.

## Kompatibilitás

A régi mentések működnek. Más BepInEx modok nem romlanak el.

## Támogatás

Ha tetszett a mod, egy kávé jólesik: [Ko-fi](https://ko-fi.com/maxvolt) (Ukrajnából [Donatello](https://donatello.to/maksymtsapok)). Egy értékelés és egy hozzászólás a Workshopban is sokat segít.

A forráskód nyílt, megtalálod a [GitHubon](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
