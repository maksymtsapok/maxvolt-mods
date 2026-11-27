**Bez [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) i jednej linijki w opcjach uruchamiania mod nie działa.** Sama subskrypcja Player Forge nie wystarczy: Steam proponuje przycisk „tylko ten przedmiot” i wtedy hub się nie instaluje.

Chciałem zobaczyć w składzie siebie, kumpla albo ulubionego streamera, a EM26 tego nie umie. Dlatego zrobiłem Player Forge: gracza tworzy się od razu w karierze, a potem można się nim podzielić krótkim kodem.

## Instalacja

1. Zasubskrybować Player Forge i [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). W oknie Steam o wymaganych przedmiotach wybrać opcję z subskrypcją obu.
2. Raz wkleić tę linijkę w Steam: Esports Manager 2026 → Właściwości → Opcje uruchamiania.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Uruchomić grę. Pierwsze uruchomienie trwa trochę dłużej, potem jak zwykle.

Jeśli linijka już jest wpisana dla innego moda MaxVolt, wystarczy subskrypcja.

## Co robi

- F7 albo przycisk „+ Player Forge” na górnym pasku otwiera okno moda.
- Nick, imię, nazwisko, kraj, data urodzenia, płeć, rola (AWPer, Rifler + druga rola), IGL, potencjał i wszystkie 20 atrybutów. Quick level ustawia wszystkie atrybuty jednym kliknięciem.
- Gracz pojawia się jako wolny agent, od razu w mojej drużynie albo w akademii.
- Nowość w 1.1: zakładka „Edytuj”. Każdemu graczowi w karierze — z mojego składu, akademii, wolnych agentów albo komukolwiek przez wyszukiwanie — można zmienić wszystko z listy wyżej i dać nowe zdjęcie. Gracz zostaje w swoim klubie, a wolnego agenta mogę od razu wziąć do mojej drużyny albo akademii.
- Zdjęcie z dysku albo z linku. Mod sam wycina tło i przycina zdjęcie do głowy i ramion, więc wygląda jak u prawdziwych graczy, w profilu i w meczu. Wycinanie dzieje się na PC, nic nie jest nigdzie wysyłane.
- Każdy stworzony gracz ma kod: My players → Copy code. Kumpel wkleja go w Add by code i dostaje tego samego gracza w swojej karierze, razem ze zdjęciem.
- Jeśli taki gracz już jest w karierze, mod nie zrobi bliźniaka.

## Zdjęcie z linku

Żeby zdjęcie dotarło do znajomych, musi być w internecie. Wrzucam je na imgbb, bez konta, z „Don't autodelete”, i biorę stamtąd link. Link do strony typu imgbb też działa, mod sam znajdzie na niej obrazek. Na screenach widać, jak to wygląda.

## Jak to działa

Gracza tworzy generator samej gry, a dalej żyje jak każdy inny: rozwija się, gra, zmienia klub. Zdjęcie leży w folderze zdjęć gry i synchronizuje się przez Steam Cloud. Po usunięciu moda gracze zostają w karierze.

Tło usuwa mała sieć neuronowa U-2-Net przez ONNX Runtime, dlatego mod waży ~16 MB. Jeśli na jakimś PC się nie uruchomi, zdjęcie po prostu dostanie miękkie krawędzie. Dla rysunków i logo wycinanie można wyłączyć.

## Języki

Okno, powiadomienia i ustawienia są w języku gry, obsługiwane są wszystkie 20 języków gry.

## Kompatybilność

Stare zapisy działają. Inne mody na BepInEx się nie psują.

## Wsparcie

Jeśli mod się spodobał, można postawić kawę: [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) z Ukrainy). Ocena i komentarz w Warsztacie też bardzo pomagają.

Kod źródłowy jest otwarty na [GitHubie](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
