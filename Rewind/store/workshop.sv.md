**Utan [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) och en rad i startalternativen fungerar moddet inte.** Att bara prenumerera på Rewind räcker inte: Steam erbjuder knappen ”endast detta objekt”, och då installeras inte hubben.

EM26 har ingen vanlig sparning. Spelet sparar själv, och via dess säkerhetskopior går det bara att gå tillbaka till förra sparningen eller till månadens början. Och kraschar spelet mitt i en direktsänd match blir det efter Fortsätt helt enkelt walkover. Det störde mig, så jag gjorde Rewind.

## Installation

1. Prenumerera på Rewind och på [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). I Steams fönster om nödvändiga objekt väljs alternativet som prenumererar på båda.
2. Klistra in den här raden en gång i Steam: Esports Manager 2026 → Egenskaper → Startalternativ.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Starta spelet. Första starten tar lite längre tid, sedan som vanligt.

Finns raden redan för ett annat MaxVolt-mod räcker det att prenumerera.

## Vad det gör

- F5 sparar karriären när som helst, så länge ingen dag rullar och ingen match spelas. Namn är valfritt.
- F9 eller Rewind-knappen i övre fältet öppnar listan: datum i spelet, när det sparades, knapparna Ladda och ta bort. Moddet frågar igen före laddning och borttagning.
- Laddning tar några sekunder: spelet går själv till menyn och öppnar karriären från det valda läget.
- Före varje laddning sparar moddet tyst det aktuella läget. Fel laddat? ”Före laddning” tar tillbaka det.
- Före varje match för spelarens lag, direkt eller som snabbresultat, gör moddet en kopia. Dåligt resultat? Ladda ”Före matchen” och spela om, resultatet blir nytt varje gång. Kraschar spelet mitt i en direktsänd match öppnar Fortsätt karriären från kopian, alltså före matchen igen i stället för walkover. Inget att klicka på.
- Kopian före matchen är läget vid speldagens början, så det som gjordes den dagen före matchen behöver göras om.

## Diskutrymme

Varje sparning är ungefär lika stor som karriären, ~20 MB hos mig, och synkas också via Steam Cloud. Därför behåller jag 5 manuella (3, 10 eller 20 går att välja i MAXVOLT MODS), 3 före matcher och 1 före laddning. Den äldsta försvinner av sig själv. Är disken nästan full sparar moddet inte och säger till.

## Hur det fungerar

Rewind använder spelets egna säkerhetskopior och ändrar inte sparformatet. Sparningarna syns till och med i spelets eget fönster för säkerhetskopior, märkta REWIND. Tas moddet bort ligger de kvar där.

## Språk

Fönster, aviseringar och inställningar följer spelets språk, alla 20 språk i spelet stöds.

## Kompatibilitet

Gamla sparningar fungerar. Andra BepInEx-moddar fortsätter fungera.

## Stöd

Har moddet räddat en match eller en kväll uppskattas en kaffe på [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) från Ukraina). Ett betyg och en kommentar i Workshop hjälper också mycket.

Källkoden är öppen på [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
