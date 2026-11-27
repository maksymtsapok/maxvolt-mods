**Bez [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) i jednej linii w opcjach uruchamiania mod nic nie robi.** Sama subskrypcja Auto Sponsors nie wystarczy: Steam proponuje „tylko ten przedmiot” i wtedy hub się nie instaluje.

Sponsorzy w EM26 są opisani w glosariuszu gry, ale trzymanie tego wszystkiego w głowie to męczarnia: porównywanie oceny drużyny z poziomami, pamiętanie o szansie odmowy zależnej od Event Managera, porównywanie zadań i pamiętanie, że sponsor, który odmówił, przez rok nie odpowiada na oferty. Miałem dość robienia tego ręcznie, więc zrobiłem moda, który robi to sam.

## Instalacja

1. Subskrypcje Auto Sponsors i [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). W oknie Steam o wymaganych przedmiotach trzeba wybrać subskrypcję obu.
2. Ta linijka trafia raz do Steama: Esports Manager 2026 → Właściwości → Opcje uruchamiania.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. I tyle. Pierwsze uruchomienie trwa trochę dłużej, potem wszystko jak zwykle.

Linijkę wkleja się tylko raz. Kolejne mody MaxVolt to już sama subskrypcja, aktualizacje przychodzą same.

## Co robi

- Każdego dnia w grze sprawdza, czy jest wolne miejsce. Jeśli jest, pisze do sponsora.
- Bierze najwyższy poziom, na jaki pozwala ocena drużyny, i nie pisze do tych, którzy i tak by odmówili.
- W obrębie poziomu porównuje zadania sponsorów i to, ile za nie płacą. Jeśli jest tam coś w stylu MVP turnieju albo wyjścia do play-offów, a drużyna jeszcze nie ten poziom, taki sponsor ląduje na końcu kolejki. Dopóki nie wszystkie zadania są zrobione, sponsor nie płaci co miesiąc nic.
- Po odmowie tego samego dnia pisze do następnego w tej kategorii.
- Sam odbiera nagrody za zadania: pieniądze do budżetu, sprzęt do bootcampu.
- Gra po prostu wrzuca sprzęt od sponsora do ekwipunku i tam go zostawia. Mod porównuje go z tym, który jest używany, i jeśli nowy jest lepszy, od razu go zakłada.
- Działa sam od razu po wczytaniu kariery. F10 pokazuje stan: zajęte miejsca, najwyższy dostępny poziom i szansę na zgodę.
- Ustawienia są w menu głównym, w MAXVOLT MODS: tam każdą funkcję można włączyć albo wyłączyć.

## Zasady w skrócie

- Każdy poziom wymaga minimalnej oceny drużyny: D 0, C 5, B 9, A 14, S 17.
- PR w ogóle nie jest brany pod uwagę.
- Szansa odmowy = 40% minus organizacja wydarzeń Event Managera podzielona przez 50. Bez Event Managera przepada 4 na 10 ofert. Przy 20 żadna.
- Sponsor zaczyna płacić co miesiąc dopiero wtedy, gdy wszystkie jego zadania są zrobione. Nowe zadania się nie pojawiają, więc wyczerpany sponsor po prostu płaci i tyle.

## Pełny autopilot (domyślnie wyłączony)

Dla tych, którzy w ogóle nie chcą się zajmować sponsorami. Gdy sponsorowi skończą się zadania, a nagrody są odebrane, mod rozwiązuje umowę i bierze świeżego z tego samego albo wyższego poziomu. Nowe zadania, nowe nagrody. Szczerze mówiąc, wychodzi z tego sporo więcej pieniędzy, niż przewidzieli twórcy, dlatego autopilot nigdy nie włącza się sam.

## Języki

Powiadomienia i ustawienia są w języku gry, obsługiwane są wszystkie 20 języków z gry.

## Kompatybilność

Stare zapisy działają. Mod nie zmienia żadnych zasad gry: robi tylko to, co można zrobić ręcznie w oknie sponsorów. Żeby go usunąć, wystarczy anulować subskrypcję, podpisane umowy zostają. Inne zainstalowane mody na BepInEx dalej działają.

## Wsparcie

Jeśli mod oszczędził trochę nerwów, kawa zawsze mile widziana na [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) dla Ukrainy). Ocena i komentarz na stronie Warsztatu też bardzo pomagają.

Kod źródłowy jest otwarty na [GitHubie](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
