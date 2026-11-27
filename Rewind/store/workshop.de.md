**Ohne [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) und eine Zeile in den Startoptionen funktioniert der Mod nicht.** Nur Rewind zu abonnieren reicht nicht: Steam bietet den Knopf „nur dieses Objekt“ an, und dann wird der Hub nicht installiert.

EM26 hat kein normales Speichern. Das Spiel speichert selbst, und über seine Sicherungen geht es höchstens zum vorherigen Stand oder zum Monatsanfang zurück. Und stürzt das Spiel mitten in einem Live-Match ab, gibt es nach „Fortsetzen“ einfach eine Niederlage am grünen Tisch. Das hat mich genervt, also habe ich Rewind gebaut.

## Installation

1. Rewind und [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) abonnieren. Im Steam-Fenster zu benötigten Objekten die Option wählen, die beide abonniert.
2. Diese Zeile einmal in Steam einfügen: Esports Manager 2026 → Eigenschaften → Startoptionen.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Spiel starten. Der erste Start dauert etwas länger, danach wie gewohnt.

Steht die Zeile schon für einen anderen MaxVolt-Mod drin, reicht das Abo.

## Was er macht

- F5 speichert die Karriere jederzeit, solange kein Tag läuft und kein Match gespielt wird. Ein Name ist optional.
- F9 oder der Rewind-Knopf in der oberen Leiste öffnet die Liste: Datum im Spiel, wann gespeichert, Laden und Löschen. Vor dem Laden und Löschen fragt der Mod nach.
- Laden dauert ein paar Sekunden: Das Spiel geht selbst ins Menü und öffnet die Karriere ab dem gewählten Moment.
- Vor jedem Laden sichert der Mod still den aktuellen Moment. Falsch geladen? „Vor dem Laden“ holt ihn zurück.
- Vor jedem Match des eigenen Teams, live oder als Schnellergebnis, legt der Mod eine Kopie an. Ergebnis gefällt nicht? „Vor dem Match“ laden und neu spielen, das Ergebnis ist jedes Mal neu. Stürzt das Spiel mitten in einem Live-Match ab, öffnet „Fortsetzen“ die Karriere aus dieser Kopie, also wieder vor dem Match statt mit einer Niederlage. Nichts zu klicken.
- Die Kopie vor dem Match ist der Stand zu Beginn des Spieltags. Was an dem Tag vor dem Match gemacht wurde, muss wiederholt werden.

## Speicherplatz

Jeder Spielstand ist etwa so groß wie die Karriere selbst, bei mir ~20 MB, und wird auch über die Steam Cloud synchronisiert. Deshalb behalte ich 5 manuelle (3, 10 oder 20 in MAXVOLT MODS wählbar), 3 vor Matches und 1 vor dem Laden. Der älteste fliegt von selbst raus. Ist die Platte fast voll, speichert der Mod nicht und sagt das.

## Wie es funktioniert

Rewind nutzt die Sicherungen des Spiels selbst und ändert das Speicherformat nicht. Seine Stände tauchen sogar im spieleigenen Fenster „Sicherungen“ als REWIND auf. Wird der Mod entfernt, bleiben sie dort.

## Sprachen

Fenster, Hinweise und Einstellungen folgen der Spielsprache, alle 20 Sprachen des Spiels werden unterstützt.

## Kompatibilität

Alte Spielstände funktionieren. Andere BepInEx-Mods laufen weiter.

## Unterstützen

Wenn der Mod ein Match oder einen Abend gerettet hat, freut sich der Autor über einen Kaffee auf [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) für die Ukraine). Eine Bewertung und ein Kommentar im Workshop helfen auch sehr.

Der Quellcode ist offen auf [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
