**Fără [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) și un rând în opțiunile de lansare modul nu face nimic.** Abonamentul doar la Auto Sponsors nu ajunge: Steam oferă „doar acest articol” și atunci hub-ul nu se instalează.

Sponsorii din EM26 sunt explicați în glosarul jocului, dar să ții totul minte e o corvoadă: să compari ratingul echipei cu nivelurile, să ții cont de șansa de refuz dată de Event Manager, să compari misiunile și să nu uiți că un sponsor care refuză nu mai răspunde un an. M-am săturat să fac asta de mână, așa că am făcut un mod care se ocupă singur.

## Instalare

1. Abonamente la Auto Sponsors și la [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). În fereastra Steam despre articolele necesare, opțiunea pentru amândouă.
2. Rândul acesta se pune o singură dată în Steam: Esports Manager 2026 → Proprietăți → Opțiuni de lansare.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Gata. Prima pornire durează puțin mai mult, apoi totul e ca de obicei.

Rândul se lipește o singură dată. Orice alt mod MaxVolt e doar un abonament, iar actualizările vin singure.

## Ce face

- În fiecare zi de joc verifică dacă e vreun loc liber. Dacă e, contactează un sponsor.
- Țintește cel mai înalt nivel pe care îl permite ratingul echipei și sare peste sponsorii care oricum ar spune nu.
- În cadrul unui nivel compară misiunile fiecărui sponsor și cât plătesc. Dacă sunt chestii precum MVP de turneu sau calificare în playoff, iar echipa încă nu e acolo, sponsorul respectiv ajunge la coada listei. Până nu sunt gata toate misiunile, un sponsor nu plătește nimic lunar.
- După un refuz, trece în aceeași zi la următorul din aceeași categorie.
- Încasează singur recompensele misiunilor: banii merg în buget, dispozitivele în bootcamp.
- Jocul doar aruncă dispozitivul de la sponsor în inventar și îl lasă acolo. Modul îl compară cu cel folosit acum și, dacă cel nou e mai bun, îl montează imediat.
- Merge singur imediat ce se încarcă o carieră. F10 arată situația: locuri ocupate, cel mai înalt nivel posibil și șansa unui da.
- Setările sunt în meniul principal, la MAXVOLT MODS: acolo fiecare funcție se poate porni sau opri.

## Regulile pe scurt

- Fiecare nivel cere un rating minim al echipei: D 0, C 5, B 9, A 14, S 17.
- PR-ul nu e verificat deloc.
- Șansa de refuz = 40% minus organizarea de evenimente a Event Managerului împărțită la 50. Fără Event Manager eșuează 4 oferte din 10. La 20, niciuna.
- Un sponsor începe să plătească lunar doar după ce toate misiunile lui sunt gata. Misiunile nu se reînnoiesc niciodată, deci un sponsor terminat doar plătește și atât.

## Pilot automat complet (oprit implicit)

Pentru cine nu vrea deloc să se ocupe de sponsori. Când un sponsor rămâne fără misiuni și recompensele sunt încasate, modul reziliază contractul și semnează cu unul nou de același nivel sau mai sus. Misiuni noi, recompense noi. Sincer, aduce mult mai mulți bani decât au gândit dezvoltatorii, de aceea pilotul automat nu pornește niciodată singur.

## Limbi

Notificările și setările urmează limba jocului. Toate cele 20 de limbi ale jocului sunt acoperite.

## Compatibilitate

Salvările vechi funcționează. Modul nu schimbă nicio regulă a jocului: face doar ce se poate face de mână în fereastra sponsorilor. Anularea abonamentului îl elimină, contractele semnate rămân. Celelalte moduri BepInEx deja instalate merg mai departe.

## Susținere

Dacă modul a scutit câțiva nervi, o cafea e mereu binevenită pe [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) pentru Ucraina). O notă și un comentariu pe pagina din Workshop ajută și ele mult.

Codul sursă este deschis pe [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
