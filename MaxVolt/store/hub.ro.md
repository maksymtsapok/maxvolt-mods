MaxVolt Mods e baza tuturor modurilor mele pentru EM26. Singur nu schimbă nimic în joc: instalează încărcătorul de moduri și aduce toate modurile MaxVolt la care există abonament. L-am făcut ca nimeni să nu mai umble cu arhive și foldere: se setează o dată, apoi fiecare mod e doar un abonament.

## Instalare

1. Un abonament la acest element.
2. Rândul acesta se pune o singură dată în Steam: Esports Manager 2026 → Proprietăți → Opțiuni de lansare.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Gata. Prima pornire durează puțin mai mult, apoi totul e ca de obicei.

## Ce face MaxVolt.cmd

1. Copiază încărcătorul de moduri (BepInEx) și hubul din folderul acestui articol în folderul jocului sau le actualizează.
2. Verifică versiunea jocului. Dacă jocul a fost actualizat, dar modurile încă nu, adaptează singur încărcătorul de moduri la noua versiune: o singură dată, cam un minut, o fereastră mică arată asta. Folosește doar unelte care vin cu acest articol (folderul regen) și nu descarcă nimic. Dacă nu reușește, jocul pornește fără moduri ca să nu se blocheze, până când modurile sunt actualizate.
3. Pornește jocul.

Nu se conectează la internet și nu modifică nimic în afara folderului jocului. Este un simplu fișier text: clic dreapta, deschidere în Notepad, și se vede fiecare linie. Același fișier este pe [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/MaxVolt.cmd). La fel și regen\regen.ps1, tot pe [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/regen/regen.ps1).

## Ce conține

- O intrare MAXVOLT MODS în meniul principal: lista modurilor, fiecare cu comutatorul și setările lui.
- Modurile MaxVolt se încarcă singure din abonamente, actualizările la fel. După abonare, un mod merge de la următoarea pornire.
- Dacă BepInEx de la alte moduri e deja instalat, rămâne cum e și nu se strică nimic.
- Vorbește limba jocului, toate cele 20.

## Moduri MaxVolt

- Auto Sponsors: semnează cu cei mai buni sponsori la care echipa are cu adevărat acces, încasează recompensele misiunilor și montează dispozitive mai bune.
- Rewind: salvarea carierei oricând (F5), încărcare în câteva secunde (F9), o copie înainte de fiecare meci. Dacă jocul se închide în timpul meciului, Continuă duce înapoi înainte de meci, nu la înfrângere.
- Player Forge: crearea oricărui jucător direct în carieră (F7), editarea celor existenți și schimbul de jucători printr-un cod scurt.
- Auto Inbox: fără spam și propuneri ale scouterului; bilete, hoteluri, procese, scrisori „doar OK” și bani liberi rezolvate pentru tine.
- Cash Menu: meniu de trișat pentru bani (F2), adaugă sau setează orice buget al echipei și al academiei. Oprit până îl activezi în MAXVOLT MODS.

## Cum se elimină

Întâi trebuie scos rândul de lansare, abia apoi abonamentul. Cu rândul încă acolo și fără abonament, Steam nu poate porni jocul. Pentru a elimina și încărcătorul, se șterg din folderul jocului winhttp.dll, doorstop_config.ini, .doorstop_version și folderele BepInEx și dotnet.

## Susținere

Dacă modurile au scutit câțiva nervi, o cafea e mereu binevenită pe [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) pentru Ucraina). O notă și un comentariu pe pagina din Workshop ajută și ele mult.

Codul sursă este deschis pe [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
