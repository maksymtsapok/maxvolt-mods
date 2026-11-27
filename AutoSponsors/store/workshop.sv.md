**Utan [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) och en rad i startalternativen gör moddet ingenting.** Att bara prenumerera på Auto Sponsors räcker inte: Steam erbjuder ”endast det här objektet”, och då installeras inte hubben.

Sponsorer i EM26 förklaras i spelets ordlista, men att hålla allt i huvudet är ett slit: jämföra lagets betyg med nivåerna, tänka på risken för nej som beror på Event Managern, jämföra uppdrag och komma ihåg att en sponsor som tackat nej inte svarar på ett år. Jag tröttnade på att göra det för hand, så jag gjorde ett mod som sköter det själv.

## Installation

1. Prenumerationer på Auto Sponsors och [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). I Steams fönster om obligatoriska objekt väljs prenumeration på båda.
2. Den här raden läggs in i Steam en gång: Esports Manager 2026 → Egenskaper → Startalternativ.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Klart. Första starten tar lite längre tid, sedan är allt som vanligt.

Raden klistras in bara en gång. Andra MaxVolt-moddar är bara en prenumeration, och uppdateringar kommer av sig själva.

## Vad det gör

- Varje speldag kollar det om det finns en ledig plats. Finns det, kontaktar det en sponsor.
- Det siktar på den högsta nivån som lagets betyg tillåter och hoppar över sponsorer som ändå skulle säga nej.
- Inom en nivå jämför det sponsorernas uppdrag och vad de betalar. Finns det sådant som turnerings-MVP eller slutspel och laget inte är där än, hamnar den sponsorn sist i kön. Tills alla uppdrag är klara betalar en sponsor ingenting per månad.
- Efter ett nej går det vidare till nästa i samma kategori samma dag.
- Det hämtar uppdragsbelöningar själv: pengarna till budgeten, prylarna till bootcampet.
- Spelet lägger bara en sponsorpryl i förrådet och lämnar den där. Moddet jämför den med den som används, och är den nya bättre installeras den direkt.
- Det kör av sig självt så fort en karriär laddas. F10 visar läget: upptagna platser, högsta nivån som går att få och chansen till ett ja.
- Inställningarna finns i huvudmenyn under MAXVOLT MODS, där varje funktion kan slås på eller av.

## Reglerna i korthet

- Varje nivå kräver ett lägsta lagbetyg: D 0, C 5, B 9, A 14, S 17.
- PR kontrolleras inte alls.
- Risk för nej = 40 % minus Event Managerns evenemangsorganisation delat med 50. Utan Event Manager går 4 av 10 erbjudanden bort. Vid 20 inga.
- En sponsor börjar betala varje månad först när alla dess uppdrag är klara. Uppdragen förnyas aldrig, så en färdig sponsor bara betalar och mer är det inte.

## Full autopilot (av som standard)

För den som inte vill hålla på med sponsorer alls. När en sponsor har slut på uppdrag och belöningarna är hämtade avslutar moddet avtalet och skriver på med en ny på samma eller högre nivå. Nya uppdrag, nya belöningar. Ärligt talat ger det betydligt mer pengar än utvecklarna tänkt sig, därför slår autopiloten aldrig på sig själv.

## Språk

Aviseringar och inställningar följer spelets språk. Alla 20 språk i spelet täcks.

## Kompatibilitet

Gamla sparfiler fungerar. Moddet ändrar inga spelregler: det gör bara det som går att göra för hand i sponsorfönstret. Att avsluta prenumerationen tar bort det, signerade avtal finns kvar. Andra BepInEx-moddar som redan är installerade fortsätter fungera.

## Stöd

Om moddet sparade lite nerver är en kaffe alltid välkommen på [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) för Ukraina). Ett betyg och en kommentar på Workshop-sidan hjälper också mycket.

Källkoden är öppen på [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
