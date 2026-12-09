MaxVolt Mods är grunden för alla mina moddar till EM26. På egen hand ändrar det inget i spelet: det installerar modd-laddaren och hämtar alla MaxVolt-moddar som det finns prenumeration på. Jag gjorde det för att slippa krångla med arkiv och mappar: ställ in en gång, sedan är varje modd bara en prenumeration.

## Installation

1. En prenumeration på det här objektet.
2. Den här raden läggs in i Steam en gång: Esports Manager 2026 → Egenskaper → Startalternativ.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Klart. Första starten tar lite längre tid, sedan är allt som vanligt.

## Vad MaxVolt.cmd gör

1. Kopierar modladdaren (BepInEx) och hubben från det här objektets mapp till spelmappen, eller uppdaterar dem.
2. Kontrollerar spelversionen. Om spelet har uppdaterats men inte moddarna än, anpassar den själv modladdaren till den nya versionen: en gång, ungefär en minut, ett litet fönster visar det. Den använder bara verktyg som följer med det här objektet (mappen regen) och laddar inte ner något. Om det inte fungerar startas spelet utan moddar så att det inte kraschar, tills moddarna har uppdaterats.
3. Startar spelet.

Den går inte ut på internet och ändrar inget utanför spelmappen. Det är en vanlig textfil: högerklicka, öppna i Anteckningar, så syns varje rad. Samma fil finns på [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/MaxVolt.cmd). Samma sak gäller regen\regen.ps1, som också finns på [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/regen/regen.ps1).

## Vad som ingår

- En post MAXVOLT MODS i huvudmenyn: listan med moddar, var och en med egen brytare och egna inställningar.
- MaxVolt-moddar hämtas från prenumerationerna av sig själva, uppdateringar också. Efter prenumerationen fungerar en modd från nästa start.
- Finns BepInEx från andra moddar redan installerat får det vara som det är, och inget går sönder.
- Det talar spelets språk, alla 20.

## MaxVolt-moddar

- Auto Sponsors: skriver på de bästa sponsorerna laget faktiskt kan få, hämtar uppdragsbelöningar och installerar bättre prylar.
- Rewind: spara karriären när som helst (F5), ladda på sekunder (F9), en kopia före varje match. Kraschar spelet mitt i en match tar Fortsätt tillbaka före matchen i stället för walkover.
- Player Forge: skapa vilken spelare som helst i karriären (F7), redigera befintliga och dela spelare med en kort kod.
- Auto Inbox: inget spam eller scoutförslag; biljetter, hotell, stämningar, "bara OK"-brev och fria pengar sköts åt dig.
- Cash Menu: fuskmeny för pengar (F2), lägg till eller ställ in valfri budget för laget och akademin. Av tills du slår på den i MAXVOLT MODS.

## Ta bort

Först bort med startraden, sedan prenumerationen. Med raden kvar och ingen prenumeration kan Steam inte starta spelet. För att ta bort själva laddaren raderas winhttp.dll, doorstop_config.ini, .doorstop_version och mapparna BepInEx och dotnet i spelmappen.

## Stöd

Om moddarna sparade lite nerver är en kaffe alltid välkommen på [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) för Ukraina). Ett betyg och en kommentar på Workshop-sidan hjälper också mycket.

Källkoden är öppen på [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
