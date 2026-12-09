MaxVolt Mods is de basis voor al mijn mods voor EM26. Op zichzelf verandert het niets aan het spel: het installeert de modloader en haalt alle MaxVolt-mods binnen waarop een abonnement is. Ik heb het gemaakt zodat niemand met archieven en mappen hoeft te klooien: één keer instellen, daarna is elke mod gewoon een abonnement.

## Installatie

1. Een abonnement op dit item.
2. Deze regel gaat één keer in Steam: Esports Manager 2026 → Eigenschappen → Opstartopties.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Dat was het. De eerste keer opstarten duurt iets langer, daarna gaat alles zoals altijd.

## Wat MaxVolt.cmd doet

1. Kopieert de modloader (BepInEx) en de hub uit de map van dit item naar de spelmap, of werkt ze bij.
2. Controleert de spelversie. Is het spel bijgewerkt maar de mods nog niet, dan past het de modlader zelf aan de nieuwe versie aan: één keer, ongeveer een minuut, een klein venster laat het zien. Het gebruikt alleen hulpmiddelen die bij dit item horen (map regen) en downloadt niets. Lukt dat niet, dan start het spel zonder mods zodat het niet crasht, tot de mods zijn bijgewerkt.
3. Start het spel.

Het gaat niet online en verandert niets buiten de spelmap. Het is een gewoon tekstbestand: rechtsklik, openen in Kladblok, en elke regel is te zien. Hetzelfde bestand staat op [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/MaxVolt.cmd). Hetzelfde geldt voor regen\regen.ps1, ook op [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/regen/regen.ps1).

## Wat erin zit

- Een onderdeel MAXVOLT MODS in het hoofdmenu: de lijst met mods, elk met een eigen schakelaar en instellingen.
- MaxVolt-mods worden vanzelf uit de abonnementen gehaald, updates ook. Na het abonneren werkt een mod vanaf de volgende start.
- Staat BepInEx van andere mods al geïnstalleerd, dan blijft dat zoals het is en gaat er niets kapot.
- Het spreekt de taal van het spel, alle 20.

## MaxVolt-mods

- Auto Sponsors: tekent de beste sponsors die het team echt kan krijgen, haalt questbeloningen op en zet betere apparatuur in.
- Rewind: de carrière op elk moment opslaan (F5), in seconden laden (F9), een kopie voor elke wedstrijd. Crasht het spel midden in een wedstrijd, dan gaat Doorgaan terug naar voor de wedstrijd in plaats van een nederlaag.
- Player Forge: elke speler maken in de carrière (F7), bestaande spelers bewerken en spelers delen met een korte code.
- Auto Inbox: geen spam of scoutvoorstellen; tickets, hotels, rechtszaken, "alleen OK"-mails en vrij geld worden voor je geregeld.
- Cash Menu: cheatmenu voor geld (F2), verhoog of bepaal elk budget van je team en academie. Uit totdat je het aanzet in MAXVOLT MODS.

## Verwijderen

Eerst moet de opstartregel weg, pas daarna het abonnement. Met de regel er nog in en zonder abonnement kan Steam het spel niet starten. Om de loader zelf te verwijderen, worden winhttp.dll, doorstop_config.ini, .doorstop_version en de mappen BepInEx en dotnet in de spelmap gewist.

## Steunen

Als de mods wat zenuwen hebben gespaard, is een koffie altijd welkom op [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) voor Oekraïne). Een beoordeling en een reactie op de Workshop-pagina helpen ook veel.

De broncode staat open op [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
