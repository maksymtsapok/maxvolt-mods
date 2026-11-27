**Zonder [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) en één regel in de opstartopties werkt de mod niet.** Alleen op Rewind abonneren is niet genoeg: Steam biedt de knop "alleen dit item" aan, en dan wordt de hub niet geïnstalleerd.

EM26 heeft geen gewone opslag. Het spel slaat zelf op, en met de eigen back-ups kan alleen terug naar de vorige opslag of naar het begin van de maand. En als het spel midden in een live wedstrijd crasht, geeft Doorgaan gewoon een reglementaire nederlaag. Dat irriteerde me, dus heb ik Rewind gemaakt.

## Installatie

1. Abonneren op Rewind en op [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). In het Steam-venster over vereiste items de optie kiezen die op beide abonneert.
2. Deze regel één keer in Steam plakken: Esports Manager 2026 → Eigenschappen → Opstartopties.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Het spel starten. De eerste start duurt iets langer, daarna zoals altijd.

Staat de regel er al voor een andere MaxVolt-mod, dan is abonneren genoeg.

## Wat het doet

- F5 slaat de carrière op elk moment op, zolang er geen dag loopt en geen wedstrijd bezig is. Een naam is optioneel.
- F9 of de Rewind-knop in de bovenbalk opent de lijst: datum in het spel, wanneer opgeslagen, knoppen Laden en verwijderen. Voor laden en verwijderen vraagt de mod het nog een keer.
- Laden duurt een paar seconden: het spel gaat zelf naar het menu en opent de carrière vanaf het gekozen moment.
- Voor elke keer laden slaat de mod stil het huidige moment op. Verkeerde geladen? "Voor het laden" draait het terug.
- Voor elke wedstrijd van het team van de speler, live of als snel resultaat, maakt de mod een kopie. Uitslag niet goed? "Voor de wedstrijd" laden en opnieuw spelen, de uitslag is elke keer nieuw. Crasht het spel midden in een live wedstrijd, dan opent Doorgaan de carrière vanaf die kopie, dus weer voor de wedstrijd in plaats van een nederlaag. Niets om op te klikken.
- De kopie voor de wedstrijd is de stand aan het begin van de speldag, dus wat die dag voor de wedstrijd gedaan is, moet opnieuw.

## Schijfruimte

Elke opslag is ongeveer zo groot als de carrière zelf, bij mij ~20 MB, en wordt ook via Steam Cloud gesynchroniseerd. Daarom houd ik 5 handmatige (3, 10 of 20 te kiezen in MAXVOLT MODS), 3 voor wedstrijden en 1 voor het laden. De oudste verdwijnt vanzelf. Is de schijf bijna vol, dan slaat de mod niet op en meldt dat.

## Hoe het werkt

Rewind gebruikt de back-ups van het spel zelf en verandert het opslagformaat niet. De opslagen staan zelfs in het eigen back-upvenster van het spel, gemarkeerd als REWIND. Wordt de mod verwijderd, dan blijven ze daar staan.

## Talen

Venster, meldingen en instellingen volgen de taal van het spel, alle 20 talen van het spel worden ondersteund.

## Compatibiliteit

Oude opslagen werken. Andere BepInEx-mods blijven werken.

## Steunen

Heeft de mod een wedstrijd of een avond gered, dan is een koffie op [Ko-fi](https://ko-fi.com/maxvolt) welkom ([Donatello](https://donatello.to/maksymtsapok) vanuit Oekraïne). Een beoordeling en een reactie in de Workshop helpen ook veel.

De broncode staat open op [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
