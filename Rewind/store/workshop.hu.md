**[MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) és egy indítási opciós sor nélkül a mod nem működik.** Csak a Rewindra feliratkozni nem elég: a Steam felajánlja a „csak ez az elem” gombot, és akkor a hub nem települ.

Az EM26-ban nincs rendes mentés. A játék magától ment, a saját biztonsági mentéseivel pedig legfeljebb az előző mentésre vagy a hónap elejére lehet visszaugrani. Ha pedig élő meccs közben összeomlik a játék, a Folytatás után simán jár a technikai vereség. Ez idegesített, ezért csináltam a Rewindot.

## Telepítés

1. Feliratkozás a Rewindra és a [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) elemre. A Steam szükséges elemekről szóló ablakában azt kell választani, amelyik mindkettőre feliratkozik.
2. Ezt a sort egyszer be kell illeszteni a Steamben: Esports Manager 2026 → Tulajdonságok → Indítási beállítások.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. A játék indítása. Az első indítás kicsit tovább tart, utána minden a régi.

Ha a sor egy másik MaxVolt mod miatt már ott van, elég a feliratkozás.

## Mit csinál

- Az F5 bármikor menti a karriert, amikor nem pörög a nap és nem megy meccs. Név adása nem kötelező.
- Az F9 vagy a felső sáv Rewind gombja megnyitja a mentések listáját: játékbeli dátum, mentés ideje, Betöltés és törlés gomb. Betöltés és törlés előtt a mod rákérdez.
- A betöltés néhány másodperc: a játék magától kilép a menübe, és a kiválasztott pillanattól nyitja meg a karriert.
- Minden betöltés előtt a mod csendben elmenti az aktuális pillanatot. Rossz lett betöltve? A „Betöltés előtt” visszahozza.
- A játékos csapatának minden meccse előtt, akár élő, akár gyors eredmény, a mod másolatot készít. Nem tetszik az eredmény? „Meccs előtt” betöltése és újrajátszás, az eredmény minden alkalommal új. Ha élő meccs közben összeomlik a játék, a Folytatás ebből a másolatból nyitja meg a karriert, vagyis újra a meccs előtt, nem technikai vereséggel. Semmire nem kell kattintani.
- A meccs előtti másolat a játéknap eleji állapot, így ami aznap a meccs előtt történt, azt meg kell ismételni.

## Tárhely

Minden mentés nagyjából akkora, mint maga a karrier, nálam ~20 MB, és a Steam Cloudon is szinkronizálódik. Ezért 5 kézit tartok meg (a MAXVOLT MODS-ban 3, 10 vagy 20 választható), 3 meccs előttit és 1 betöltés előttit. A legrégebbi magától törlődik. Ha majdnem tele a lemez, a mod nem ment, és ezt jelzi.

## Hogyan működik

A Rewind a játék saját biztonsági mentéseit használja, a mentésformátumot nem változtatja meg. A mentései még a játék saját biztonsági mentés ablakában is látszanak REWIND jelöléssel. Ha a mod lekerül, ott maradnak.

## Nyelvek

Az ablak, az értesítések és a beállítások a játék nyelvét követik, a játék mind a 20 nyelve támogatott.

## Kompatibilitás

A régi mentések működnek. Más BepInEx modok nem romlanak el.

## Támogatás

Ha a mod megmentett egy meccset vagy egy estét, jólesik egy kávé a [Ko-fi](https://ko-fi.com/maxvolt) oldalon ([Donatello](https://donatello.to/maksymtsapok) Ukrajnából). Egy értékelés és egy hozzászólás a Workshopban is sokat segít.

A forráskód nyílt, megtalálod a [GitHubon](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
