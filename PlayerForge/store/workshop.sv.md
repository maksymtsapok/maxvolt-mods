**Utan [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) och en rad i startalternativen fungerar moddet inte.** Att bara prenumerera på Player Forge räcker inte: Steam erbjuder knappen ”endast detta objekt”, och då installeras inte hubben.

Jag ville se mig själv, en kompis eller min favoritstreamer i truppen, och EM26 klarar inte det. Så jag gjorde Player Forge: spelaren skapas direkt i karriären och kan sedan delas med en kort kod.

## Installation

1. Prenumerera på Player Forge och på [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). I Steams fönster om nödvändiga objekt väljs alternativet som prenumererar på båda.
2. Klistra in den här raden en gång i Steam: Esports Manager 2026 → Egenskaper → Startalternativ.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Starta spelet. Första starten tar lite längre tid, sedan som vanligt.

Finns raden redan för ett annat MaxVolt-mod räcker det att prenumerera.

## Vad den gör

- F7 eller knappen "+ Player Forge" i övre listen öppnar modens fönster.
- Smeknamn, för- och efternamn, land, födelsedatum, kön, roll (AWPer, Rifler + andra roll), IGL, potential och alla 20 attribut. Quick level sätter alla attribut med ett klick.
- Spelaren dyker upp som free agent, direkt i mitt lag eller i akademin.
- Nytt i 1.1: fliken ”Redigera”. På vilken spelare som helst i karriären — från min trupp, akademin, free agents eller vem som helst via sökningen — går allt ovan att ändra, plus ett nytt foto. Spelaren stannar i sin klubb; en free agent kan jag ta direkt till mitt lag eller akademin.
- Foto från disken eller via länk. Moden klipper bort bakgrunden själv och beskär fotot till huvud och axlar, så det sitter som de riktiga spelarnas, i profilen och i matcher. Klippningen sker på datorn, inget skickas någonstans.
- Varje skapad spelare har en kod: My players → Copy code. En kompis klistrar in den i Add by code och får samma spelare i sin karriär, med foto.
- Finns samma spelare redan i karriären gör moden ingen tvilling.

## Foto via länk

För att fotot ska nå kompisarna måste det ligga på nätet. Jag laddar upp på imgbb, utan konto, med "Don't autodelete", och tar länken därifrån. En sidlänk som imgbb funkar också, moden hittar bilden på den. Skärmbilderna visar hur det ser ut.

## Hur det funkar

Spelaren skapas av spelets egen generator och lever sedan som vilken spelare som helst: utvecklas, spelar, byter klubb. Fotot ligger i spelets fotomapp och synkas via Steam Cloud. Tas moden bort ligger spelarna kvar i karriären.

Bakgrunden tas bort av ett litet neuralt nätverk, U-2-Net, via ONNX Runtime, därför är moden ~16 MB. Startar det inte på någon dator får fotot bara mjuka kanter. För tecknade bilder och logotyper kan klippningen stängas av.

## Språk

Fönster, aviseringar och inställningar följer spelets språk, alla 20 språk i spelet stöds.

## Kompatibilitet

Gamla sparningar fungerar. Andra BepInEx-moddar fortsätter fungera.

## Stöd

Om moden var kul uppskattas en kaffe: [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) från Ukraina). Ett betyg och en kommentar i Workshop hjälper också mycket.

Källkoden är öppen på [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
