MaxVolt Mods to podstawa wszystkich moich modów do EM26. Sama w sobie gry nie zmienia: instaluje loader modów i dociąga wszystkie zasubskrybowane mody MaxVolt. Zrobiłem ją, żeby nie bawić się archiwami i folderami: raz się ustawia, a potem każdy mod to już tylko subskrypcja.

## Instalacja

1. Subskrypcja tego przedmiotu.
2. Ta linijka trafia raz do Steama: Esports Manager 2026 → Właściwości → Opcje uruchamiania.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. I tyle. Pierwsze uruchomienie trwa trochę dłużej, potem wszystko jak zwykle.

## Co robi MaxVolt.cmd

1. Kopiuje loader modów (BepInEx) i hub z folderu tego przedmiotu do folderu gry albo je aktualizuje.
2. Sprawdza wersję gry. Jeśli gra została zaktualizowana, a mody jeszcze nie, sam dostosowuje loader modów do nowej wersji: jednorazowo, około minuty, pokazuje to małe okno. Używa tylko narzędzi dołączonych do tego przedmiotu (folder regen) i niczego nie pobiera. Jeśli się nie uda, gra uruchamia się bez modów, żeby się nie wysypała, dopóki mody nie zostaną zaktualizowane.
3. Uruchamia grę.

Nie łączy się z internetem i nie zmienia niczego poza folderem gry. To zwykły plik tekstowy: prawy przycisk, otwórz w Notatniku i widać każdą linijkę. Ten sam plik jest na [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/MaxVolt.cmd). To samo dotyczy regen\regen.ps1, który też jest na [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/regen/regen.ps1).

## Co jest w środku

- Pozycja MAXVOLT MODS w menu głównym: lista modów, każdy z własnym przełącznikiem i ustawieniami.
- Mody MaxVolt same dociągają się z subskrypcji, aktualizacje też. Po subskrypcji mod działa od następnego uruchomienia.
- Jeśli w grze jest już BepInEx od innych modów, zostaje bez zmian i nic się nie psuje.
- Mówi w języku gry, we wszystkich 20.

## Mody MaxVolt

- Auto Sponsors: podpisuje najlepszych sponsorów, na jakich drużynę naprawdę stać, odbiera nagrody za zadania i zakłada lepszy sprzęt.
- Rewind: zapis kariery w każdej chwili (F5), wczytanie w kilka sekund (F9), kopia przed każdym meczem. Gdy gra wywali się w trakcie meczu, „Kontynuuj” wraca przed mecz zamiast walkowera.
- Player Forge: tworzenie dowolnego gracza w karierze (F7), edycja istniejących i dzielenie się graczami krótkim kodem.
- Auto Inbox: bez spamu i propozycji skauta; bilety, hotele, pozwy, listy „tylko OK” i wolne pieniądze załatwia mod.
- Cash Menu: cheat menu na pieniądze (F2), dodaje lub ustawia dowolny budżet drużyny i akademii. Wyłączony, dopóki nie włączysz go w MAXVOLT MODS.

## Jak usunąć

Najpierw trzeba usunąć linijkę z opcji uruchamiania, dopiero potem anulować subskrypcję. Z linijką i bez subskrypcji Steam nie uruchomi gry. Żeby usunąć sam loader, w folderze gry kasuje się winhttp.dll, doorstop_config.ini, .doorstop_version oraz foldery BepInEx i dotnet.

## Wsparcie

Jeśli mody oszczędziły trochę nerwów, kawa zawsze mile widziana na [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) dla Ukrainy). Ocena i komentarz na stronie Warsztatu też bardzo pomagają.

Kod źródłowy jest otwarty na [GitHubie](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
