**Fără [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) și un rând în opțiunile de lansare, modul nu funcționează.** Abonarea doar la Player Forge nu ajunge: Steam oferă butonul „doar acest obiect”, iar atunci hub-ul nu se instalează.

Voiam să mă văd în lot pe mine, un prieten sau streamerul preferat, iar EM26 nu știe asta. Așa că am făcut Player Forge: jucătorul se creează direct în carieră și apoi poate fi împărțit cu un cod scurt.

## Instalare

1. Abonare la Player Forge și la [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). În fereastra Steam despre obiectele necesare se alege varianta care abonează la ambele.
2. Rândul acesta se lipește o singură dată în Steam: Esports Manager 2026 → Proprietăți → Opțiuni de lansare.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Pornirea jocului. Prima pornire durează puțin mai mult, apoi totul e ca de obicei.

Dacă rândul există deja pentru alt mod MaxVolt, abonarea ajunge.

## Ce face

- F7 sau butonul „+ Player Forge” din bara de sus deschide fereastra modului.
- Poreclă, prenume, nume, țară, data nașterii, sex, rol (AWPer, Rifler + al doilea rol), IGL, potențial și toate cele 20 de atribute. Quick level setează toate atributele dintr-un clic.
- Jucătorul apare ca agent liber, direct în echipa mea sau în academie.
- Nou în 1.1: fila „Editează”. La orice jucător din carieră — din lotul meu, academie, agenți liberi sau oricine prin căutare — se poate schimba tot ce e mai sus, plus poza. Jucătorul rămâne la clubul lui; un agent liber îl pot lua direct în echipa mea sau în academie.
- Poză de pe disc sau din link. Modul decupează singur fundalul și încadrează poza pe cap și umeri, așa că stă ca la jucătorii reali, în profil și în meci. Decuparea se face pe PC, nu se trimite nimic nicăieri.
- Fiecare jucător creat are un cod: My players → Copy code. Un prieten îl lipește în Add by code și primește același jucător în cariera lui, cu tot cu poză.
- Dacă același jucător e deja în carieră, modul nu face un geamăn.

## Poză din link

Ca poza să ajungă la prieteni, trebuie să fie pe internet. Eu o urc pe imgbb, fără cont, cu „Don't autodelete”, și iau linkul de acolo. Merge și un link de pagină de tipul imgbb, modul găsește singur imaginea. Cum arată se vede în capturi.

## Cum funcționează

Jucătorul e creat de generatorul jocului și apoi trăiește ca oricare altul: crește, joacă, se transferă. Poza stă în folderul de poze al jocului și se sincronizează prin Steam Cloud. Dacă modul e scos, jucătorii rămân în carieră.

Fundalul e scos de o rețea neurală mică, U-2-Net, prin ONNX Runtime, de aceea modul are ~16 MB. Dacă pe vreun PC nu pornește, poza primește doar margini estompate. Pentru desene și logouri decuparea se poate opri.

## Limbi

Fereastra, notificările și setările urmează limba jocului, toate cele 20 de limbi ale jocului sunt suportate.

## Compatibilitate

Salvările vechi funcționează. Alte moduri BepInEx merg mai departe.

## Susținere

Dacă modul a plăcut, o cafea ajută: [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) din Ucraina). O notă și un comentariu în Workshop ajută și ele mult.

Codul sursă este deschis pe [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
