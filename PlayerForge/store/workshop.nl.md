**Zonder [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) en één regel in de opstartopties werkt de mod niet.** Alleen op Player Forge abonneren is niet genoeg: Steam biedt de knop "alleen dit item" aan, en dan wordt de hub niet geïnstalleerd.

Ik wilde mezelf, een vriend of mijn favoriete streamer in de selectie zien, en EM26 kan dat niet. Dus heb ik Player Forge gemaakt: de speler wordt direct in de carrière gemaakt en kan daarna met een korte code gedeeld worden.

## Installatie

1. Abonneren op Player Forge en op [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). In het Steam-venster over vereiste items de optie kiezen die op beide abonneert.
2. Deze regel één keer in Steam plakken: Esports Manager 2026 → Eigenschappen → Opstartopties.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Het spel starten. De eerste start duurt iets langer, daarna zoals altijd.

Staat de regel er al voor een andere MaxVolt-mod, dan is abonneren genoeg.

## Wat hij doet

- F7 of de knop "+ Player Forge" in de bovenbalk opent het venster van de mod.
- Bijnaam, voor- en achternaam, land, geboortedatum, geslacht, rol (AWPer, Rifler + tweede rol), IGL, potentie en alle 20 attributen. Quick level zet alle attributen in één klik.
- De speler verschijnt als vrije speler, direct in mijn team of in de academie.
- Nieuw in 1.1: het tabblad ‘Bewerken’. Bij elke speler in de carrière — uit mijn selectie, de academie, de vrije spelers of wie dan ook via zoeken — kan alles van hierboven veranderd worden, plus een nieuwe foto. De speler blijft bij de eigen club; een vrije speler kan ik meteen in mijn team of academie zetten.
- Foto van de schijf of via een link. De mod knipt de achtergrond zelf weg en snijdt de foto bij op hoofd en schouders, zodat hij staat zoals bij echte spelers, in het profiel en in wedstrijden. Het knippen gebeurt op de pc, er wordt niets verstuurd.
- Elke gemaakte speler heeft een code: My players → Copy code. Een vriend plakt hem in Add by code en krijgt dezelfde speler in zijn carrière, met foto.
- Staat dezelfde speler al in de carrière, dan maakt de mod geen tweeling.

## Foto via link

Om de foto bij vrienden te krijgen moet hij online staan. Ik upload naar imgbb, zonder account, met "Don't autodelete", en pak daar de link. Een paginalink zoals imgbb werkt ook, de mod vindt de afbeelding er zelf op. Op de screenshots is te zien hoe het eruitziet.

## Hoe het werkt

De speler wordt gemaakt door de eigen generator van het spel en leeft daarna als elke andere speler: groeit, speelt, wordt getransfereerd. De foto staat in de fotomap van het spel en synchroniseert via Steam Cloud. Als de mod weg is, blijven de spelers in de carrière.

De achtergrond wordt weggehaald door een klein neuraal netwerk, U-2-Net, via ONNX Runtime, daarom is de mod ~16 MB. Start het op een pc niet, dan krijgt de foto gewoon zachte randen. Voor tekeningen en logo's kan het knippen uit.

## Talen

Venster, meldingen en instellingen volgen de taal van het spel, alle 20 talen van het spel worden ondersteund.

## Compatibiliteit

Oude opslagen werken. Andere BepInEx-mods blijven werken.

## Steunen

Als de mod leuk was, helpt een koffie: [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) vanuit Oekraïne). Een beoordeling en een reactie in de Workshop helpen ook veel.

De broncode staat open op [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
