MaxVolt Mods ist die Basis für alle meine Mods zu EM26. Allein ändert es nichts am Spiel: Es richtet den Mod-Loader ein und holt alle abonnierten MaxVolt-Mods. Gebaut habe ich es, damit niemand mit Archiven und Ordnern herumhantieren muss: einmal einrichten, danach ist jeder Mod nur noch ein Abo.

## Installation

1. Ein Abo für diesen Gegenstand.
2. Diese Zeile kommt einmalig in Steam: Esports Manager 2026 → Eigenschaften → Startoptionen.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Das war's. Der erste Start dauert etwas länger, danach läuft alles wie gewohnt.

## Was MaxVolt.cmd macht

1. Kopiert den Mod-Loader (BepInEx) und den Hub aus dem Ordner dieses Objekts in den Spielordner oder aktualisiert sie.
2. Prüft die Spielversion. Wurde das Spiel aktualisiert, die Mods aber noch nicht, passt es den Mod-Loader selbst an die neue Version an: einmalig, etwa eine Minute, ein kleines Fenster zeigt es an. Dabei nutzt es nur Werkzeuge, die mit diesem Artikel kommen (Ordner regen), und lädt nichts herunter. Klappt das nicht, startet das Spiel ohne Mods, damit es nicht abstürzt, bis die Mods aktualisiert sind.
3. Startet das Spiel.

Die Datei geht nicht ins Internet und ändert nichts außerhalb des Spielordners. Es ist eine einfache Textdatei: Rechtsklick, im Editor öffnen, und jede Zeile ist zu sehen. Dieselbe Datei liegt auf [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/MaxVolt.cmd). Dasselbe gilt für regen\regen.ps1, ebenfalls auf [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/regen/regen.ps1).

## Was drin ist

- Ein Eintrag MAXVOLT MODS im Hauptmenü: die Liste der Mods, jeder mit eigenem Schalter und eigenen Einstellungen.
- MaxVolt-Mods werden von selbst aus den Abos geholt, Updates genauso. Nach dem Abonnieren läuft ein Mod ab dem nächsten Start.
- Ist BepInEx von anderen Mods schon installiert, bleibt es, wie es ist, und nichts geht kaputt.
- Es spricht die Sprache des Spiels, alle 20.

## MaxVolt-Mods

- Auto Sponsors: holt die besten Sponsoren, die das Team wirklich bekommen kann, sammelt Aufgaben-Belohnungen ein und baut bessere Geräte ein.
- Rewind: Karriere jederzeit speichern (F5), in Sekunden laden (F9), eine Kopie vor jedem Match. Stürzt das Spiel mitten im Match ab, geht es mit Fortsetzen zurück vor das Match statt einer Niederlage.
- Player Forge: beliebige Spieler direkt in der Karriere erstellen (F7), vorhandene bearbeiten und Spieler per Kurzcode teilen.
- Auto Inbox: kein Spam und keine Scout-Vorschläge; Tickets, Hotels, Klagen, „Nur OK“-Mails und freies Geld erledigt der Mod.
- Cash Menu: Geld-Cheatmenü (F2), jedes Budget von Team und Akademie erhöhen oder festlegen. Aus, bis du es in MAXVOLT MODS einschaltest.

## Entfernen

Zuerst muss die Startzeile weg, danach das Abo. Ist die Zeile noch da und das Abo weg, kann Steam das Spiel nicht starten. Um den Loader selbst zu entfernen, werden winhttp.dll, doorstop_config.ini, .doorstop_version sowie die Ordner BepInEx und dotnet im Spielordner gelöscht.

## Unterstützen

Wenn die Mods ein paar Nerven gespart haben, freut sich der Autor über einen Kaffee auf [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) für die Ukraine). Eine Bewertung und ein Kommentar auf der Workshop-Seite helfen auch sehr.

Der Quellcode ist offen auf [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
