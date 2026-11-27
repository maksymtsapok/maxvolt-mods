**Zonder [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) en één regel in de startopties doet de mod niets.** Alleen Auto Sponsors volgen is niet genoeg: Steam biedt 'alleen dit item' aan en dan wordt de hub niet geïnstalleerd.

Sponsors in EM26 worden uitgelegd in de woordenlijst van het spel, maar dat allemaal onthouden is een klus: de teamrating naast de tiers leggen, rekening houden met de kans op nee via de Event Manager, quests vergelijken en niet vergeten dat een sponsor die nee zegt een jaar lang niet reageert. Ik was het zat om dat met de hand te doen, dus heb ik een mod gemaakt die het zelf doet.

## Installatie

1. Abonnementen op Auto Sponsors en [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). In het Steam-venster over vereiste items de optie voor allebei.
2. Deze regel gaat één keer in Steam: Esports Manager 2026 → Eigenschappen → Opstartopties.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Dat was het. De eerste keer opstarten duurt iets langer, daarna gaat alles zoals altijd.

De regel wordt maar één keer geplakt. Elke andere MaxVolt-mod is gewoon een abonnement, en updates komen vanzelf.

## Wat hij doet

- Elke speldag kijkt hij of er een plek vrij is. Zo ja, dan benadert hij een sponsor.
- Hij gaat voor de hoogste tier die de teamrating toelaat en slaat sponsors over die toch nee zouden zeggen.
- Binnen een tier vergelijkt hij de quests van elke sponsor en wat ze opleveren. Staat er iets als toernooi-MVP of de play-offs halen in en is het team nog niet zo ver, dan gaat die sponsor achteraan in de rij. Zolang niet alle quests klaar zijn, betaalt een sponsor maandelijks helemaal niets.
- Na een nee gaat hij dezelfde dag door naar de volgende in die categorie.
- Hij haalt questbeloningen zelf op: geld naar het budget, apparatuur naar de bootcamp.
- Het spel gooit een sponsorapparaat alleen in de inventaris en laat het daar liggen. De mod vergelijkt het met het apparaat dat in gebruik is en zet het nieuwe er meteen in als het beter is.
- Hij draait vanzelf zodra een carrière geladen is. F10 toont de stand: bezette plekken, de hoogste haalbare tier en de kans op een ja.
- De instellingen staan in het hoofdmenu onder MAXVOLT MODS, waar elke functie aan of uit kan.

## De regels in het kort

- Elke tier vraagt een minimale teamrating: D 0, C 5, B 9, A 14, S 17.
- PR wordt helemaal niet bekeken.
- Kans op nee = 40% min de evenementenorganisatie van de Event Manager gedeeld door 50. Zonder Event Manager mislukken 4 van de 10 aanbiedingen. Bij 20 geen enkele.
- Een sponsor gaat pas maandelijks betalen als al zijn quests klaar zijn. Quests worden nooit vernieuwd, dus een afgeronde sponsor betaalt gewoon en dat is het.

## Volledige autopilot (standaard uit)

Voor wie helemaal niet met sponsors bezig wil zijn. Heeft een sponsor geen quests meer en zijn de beloningen opgehaald, dan beëindigt de mod het contract en tekent hij een nieuwe van dezelfde of een hogere tier. Nieuwe quests, nieuwe beloningen. Eerlijk gezegd levert het flink meer geld op dan de ontwikkelaars bedoeld hebben, daarom gaat de autopilot nooit vanzelf aan.

## Talen

Meldingen en instellingen volgen de taal van het spel. Alle 20 talen van het spel worden ondersteund.

## Compatibiliteit

Oude saves werken. De mod verandert geen enkele spelregel: hij doet alleen wat ook met de hand in het sponsorvenster kan. Het abonnement opzeggen haalt hem weg, getekende contracten blijven. Andere BepInEx-mods die al geïnstalleerd zijn, blijven werken.

## Steunen

Als de mod wat zenuwen heeft gespaard, is een koffie altijd welkom op [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) voor Oekraïne). Een beoordeling en een reactie op de Workshop-pagina helpen ook veel.

De broncode staat open op [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
