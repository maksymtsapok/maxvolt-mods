**Bez [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) i jednej linijki w opcjach uruchamiania mod nie działa.** Sama subskrypcja Rewind nie wystarczy: Steam proponuje przycisk „tylko ten przedmiot” i wtedy hub się nie instaluje.

W EM26 nie ma zwykłego zapisu. Gra zapisuje sama, a przez jej kopie zapasowe da się wrócić najwyżej do poprzedniego zapisu albo do początku miesiąca. A jak gra wywali się w trakcie meczu na żywo, po „Kontynuuj” jest po prostu walkower. Wkurzało mnie to, więc zrobiłem Rewind.

## Instalacja

1. Zasubskrybować Rewind i [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). W oknie Steam o wymaganych przedmiotach wybrać opcję z subskrypcją obu.
2. Raz wkleić tę linijkę w Steam: Esports Manager 2026 → Właściwości → Opcje uruchamiania.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Uruchomić grę. Pierwsze uruchomienie trwa trochę dłużej, potem jak zwykle.

Jeśli linijka już jest wpisana dla innego moda MaxVolt, wystarczy subskrypcja.

## Co robi

- F5 zapisuje karierę w każdej chwili, gdy nie leci dzień i nie trwa mecz. Nazwa jest opcjonalna.
- F9 albo przycisk Rewind na górnym pasku otwiera listę zapisów: data w grze, kiedy zapisano, przyciski Wczytaj i usuń. Przed wczytaniem i usunięciem mod dopytuje.
- Wczytanie trwa kilka sekund: gra sama wychodzi do menu i otwiera karierę od wybranego momentu.
- Przed każdym wczytaniem mod po cichu zapisuje obecny moment. Wczytane nie to? „Przed wczytaniem” cofa zmianę.
- Przed każdym meczem drużyny gracza, na żywo albo z szybkim wynikiem, mod robi kopię. Wynik się nie podoba? Wczytać „Przed meczem” i zagrać jeszcze raz, wynik za każdym razem jest nowy. Jak gra wywali się w trakcie meczu na żywo, „Kontynuuj” otwiera karierę z tej kopii, czyli znowu przed meczem zamiast walkowera. Nic nie trzeba klikać.
- Kopia przed meczem to stan z początku dnia w grze, więc to, co było robione tego dnia przed meczem, trzeba powtórzyć.

## Miejsce na dysku

Każdy zapis waży mniej więcej tyle co kariera, u mnie ~20 MB, i też synchronizuje się przez Steam Cloud. Dlatego trzymam 5 ręcznych (3, 10 albo 20 do wyboru w MAXVOLT MODS), 3 przed meczami i 1 przed wczytaniem. Najstarszy znika sam. Gdy na dysku jest mało miejsca, mod nie zapisuje i o tym informuje.

## Jak to działa

Rewind korzysta z kopii zapasowych samej gry i nie zmienia formatu zapisów. Jego zapisy widać nawet w oknie kopii zapasowych gry z podpisem REWIND. Po usunięciu moda zostają tam.

## Języki

Okno, powiadomienia i ustawienia są w języku gry, obsługiwane są wszystkie 20 języków gry.

## Kompatybilność

Stare zapisy działają. Inne mody na BepInEx się nie psują.

## Wsparcie

Jeśli mod uratował mecz albo wieczór, można postawić kawę na [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) z Ukrainy). Ocena i komentarz w Warsztacie też bardzo pomagają.

Kod źródłowy jest otwarty na [GitHubie](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
