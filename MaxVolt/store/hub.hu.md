A MaxVolt Mods az összes EM26-modom alapja. Önmagában nem változtat a játékon: telepíti a modbetöltőt, és behúzza az összes MaxVolt modot, amelyre van feliratkozás. Azért csináltam, hogy senkinek ne kelljen archívumokkal és mappákkal bajlódnia: egyszer be kell állítani, utána minden mod csak egy feliratkozás.

## Telepítés

1. Feliratkozás erre az elemre.
2. Ez a sor egyszer kerül be a Steambe: Esports Manager 2026 → Tulajdonságok → Indítási beállítások.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Ennyi. Az első indítás kicsit tovább tart, utána minden a megszokott.

## Mit csinál a MaxVolt.cmd

1. Átmásolja a modbetöltőt (BepInEx) és a hubot ennek az elemnek a mappájából a játék mappájába, vagy frissíti őket.
2. Ellenőrzi a játék verzióját. Ha a játék már frissült, de a modok még nem, magától hozzáigazítja a modbetöltőt az új verzióhoz: egyszer, kb. egy percig, ezt egy kis ablak mutatja. Csak az ezzel a tétellel érkező eszközöket használja (regen mappa), és semmit sem tölt le. Ha ez nem sikerül, a játék modok nélkül indul, hogy ne omoljon össze, amíg a modok nem frissülnek.
3. Elindítja a játékot.

Nem csatlakozik az internethez, és semmit sem módosít a játék mappáján kívül. Egyszerű szövegfájl: jobb gomb, megnyitás Jegyzettömbbel, és minden sora látható. Ugyanez a fájl elérhető itt: [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/MaxVolt.cmd). Ugyanez igaz a regen\regen.ps1 fájlra, ez is elérhető itt: [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/regen/regen.ps1).

## Mi van benne

- MAXVOLT MODS menüpont a főmenüben: a modok listája, mindegyiknek saját kapcsolóval és beállításokkal.
- A MaxVolt modok maguktól betöltődnek a feliratkozásokból, a frissítések is. Feliratkozás után a mod a következő indítástól működik.
- Ha más modokból már van telepítve BepInEx, az marad, ahogy van, és semmi nem romlik el.
- A játék nyelvén beszél, mind a 20-on.

## MaxVolt modok

- Auto Sponsors: leszerződik a legjobb szponzorokkal, amelyeket a csapat valóban megkaphat, begyűjti a küldetésjutalmakat, és felszereli a jobb eszközöket.
- Rewind: karrier mentése bármikor (F5), betöltés pár másodperc alatt (F9), másolat minden meccs előtt. Ha a játék meccs közben összeomlik, a Folytatás a meccs elé visz vissza technikai vereség helyett.
- Player Forge: bármilyen játékos létrehozása a karrierben (F7), a meglévők szerkesztése és megosztás rövid kóddal.
- Auto Inbox: nincs spam és felderítői ajánlat; jegyek, szállodák, perek, „csak OK” levelek és szabad pénz a mod dolga.
- Cash Menu: pénzcsaló menü (F2), a csapat és az akadémia bármelyik kerete növelhető vagy beállítható. Kikapcsolva marad, amíg be nem kapcsolod a MAXVOLT MODS menüben.

## Eltávolítás

Előbb az indítási sornak kell eltűnnie, utána jöhet a leiratkozás. Ha a sor még ott van, a feliratkozás viszont már nincs, a Steam nem tudja elindítani a játékot. Magát a betöltőt úgy lehet eltávolítani, hogy a játék mappájából törlődik a winhttp.dll, a doorstop_config.ini, a .doorstop_version, valamint a BepInEx és a dotnet mappa.

## Támogatás

Ha a modok megspóroltak néhány idegszálat, egy kávét mindig szívesen fogad a szerző a [Ko-fi](https://ko-fi.com/maxvolt) oldalon (Ukrajnából: [Donatello](https://donatello.to/maksymtsapok)). Egy értékelés és egy hozzászólás a Műhely oldalán szintén sokat segít.

A forráskód nyílt, megtalálod a [GitHubon](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
