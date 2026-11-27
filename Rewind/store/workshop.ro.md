**Fără [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) și un rând în opțiunile de lansare, modul nu funcționează.** Abonarea doar la Rewind nu ajunge: Steam oferă butonul „doar acest obiect”, iar atunci hub-ul nu se instalează.

EM26 nu are salvare normală. Jocul salvează singur, iar cu copiile lui de rezervă se poate reveni cel mult la salvarea anterioară sau la începutul lunii. Iar dacă jocul se închide în mijlocul unui meci live, după Continuă vine pur și simplu o înfrângere la masa verde. Mă enerva asta, așa că am făcut Rewind.

## Instalare

1. Abonare la Rewind și la [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). În fereastra Steam despre obiectele necesare se alege varianta care abonează la ambele.
2. Rândul acesta se lipește o singură dată în Steam: Esports Manager 2026 → Proprietăți → Opțiuni de lansare.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Pornirea jocului. Prima pornire durează puțin mai mult, apoi totul e ca de obicei.

Dacă rândul există deja pentru alt mod MaxVolt, abonarea ajunge.

## Ce face

- F5 salvează cariera oricând, cât timp ziua nu rulează și nu se joacă un meci. Numele e opțional.
- F9 sau butonul Rewind din bara de sus deschide lista salvărilor: data din joc, când s-a salvat, butoanele Încarcă și șterge. Înainte de încărcare și ștergere modul mai întreabă o dată.
- Încărcarea durează câteva secunde: jocul trece singur prin meniu și deschide cariera din momentul ales.
- Înainte de fiecare încărcare, modul salvează discret momentul curent. Încărcare greșită? „Înainte de încărcare” aduce totul înapoi.
- Înainte de fiecare meci al echipei jucătorului, live sau cu rezultat rapid, modul face o copie. Rezultatul nu e pe plac? Se încarcă „Înainte de meci” și se rejoacă, scorul iese nou de fiecare dată. Dacă jocul se închide în mijlocul unui meci live, Continuă deschide cariera din această copie, adică din nou înainte de meci, nu cu înfrângere. Nu trebuie apăsat nimic.
- Copia de dinainte de meci este starea de la începutul zilei din joc, deci ce s-a făcut în ziua aceea înainte de meci trebuie refăcut.

## Spațiu pe disc

Fiecare salvare are cam cât cariera, la mine ~20 MB, și se sincronizează și prin Steam Cloud. De aceea păstrez 5 manuale (3, 10 sau 20 se pot alege în MAXVOLT MODS), 3 înainte de meciuri și 1 înainte de încărcare. Cea mai veche dispare singură. Dacă discul e aproape plin, modul nu salvează și anunță.

## Cum funcționează

Rewind folosește copiile de rezervă ale jocului și nu schimbă formatul salvărilor. Salvările lui apar chiar și în fereastra de copii a jocului, marcate REWIND. Dacă modul e scos, ele rămân acolo.

## Limbi

Fereastra, notificările și setările urmează limba jocului, toate cele 20 de limbi ale jocului sunt suportate.

## Compatibilitate

Salvările vechi funcționează. Alte moduri BepInEx merg mai departe.

## Susținere

Dacă modul a salvat un meci sau o seară, o cafea pe [Ko-fi](https://ko-fi.com/maxvolt) prinde bine ([Donatello](https://donatello.to/maksymtsapok) din Ucraina). O notă și un comentariu în Workshop ajută mult.

Codul sursă este deschis pe [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
