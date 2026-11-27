**Ohne [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) und eine Zeile in den Startoptionen funktioniert der Mod nicht.** Nur Player Forge zu abonnieren reicht nicht: Steam bietet den Knopf „nur dieses Objekt“ an, und dann wird der Hub nicht installiert.

Ich wollte mich selbst, einen Freund oder meinen Lieblingsstreamer im Kader sehen, und EM26 kann das nicht. Deshalb habe ich Player Forge gebaut: Der Spieler wird direkt in der Karriere erstellt und lässt sich danach mit einem kurzen Code teilen.

## Installation

1. Player Forge und [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) abonnieren. Im Steam-Fenster zu benötigten Objekten die Option wählen, die beide abonniert.
2. Diese Zeile einmal in Steam einfügen: Esports Manager 2026 → Eigenschaften → Startoptionen.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Spiel starten. Der erste Start dauert etwas länger, danach wie gewohnt.

Steht die Zeile schon für einen anderen MaxVolt-Mod drin, reicht das Abo.

## Was er macht

- F7 oder der Button „+ Player Forge“ in der oberen Leiste öffnet das Fenster des Mods.
- Nickname, Vor- und Nachname, Land, Geburtsdatum, Geschlecht, Rolle (AWPer, Rifler + zweite Rolle), IGL, Potenzial und alle 20 Attribute. Quick level setzt alle Attribute mit einem Klick.
- Der Spieler landet als vereinsloser Spieler, direkt in meinem Team oder in der Akademie.
- Neu in 1.1: der Tab „Bearbeiten“. Bei jedem Spieler der Karriere — aus meinem Kader, der Akademie, den Vereinslosen oder irgendwem über die Suche — lässt sich alles von oben ändern, dazu ein neues Foto. Der Spieler bleibt in seinem Verein, einen Vereinslosen kann ich direkt in mein Team oder die Akademie holen.
- Foto von der Festplatte oder per Link. Der Mod schneidet den Hintergrund selbst aus und schneidet das Foto auf Kopf und Schultern zu, so sitzt es wie bei echten Spielern, im Profil und im Match. Das Ausschneiden passiert auf dem PC, nichts wird irgendwohin geschickt.
- Jeder erstellte Spieler hat einen Code: My players → Copy code. Ein Freund fügt ihn bei Add by code ein und bekommt denselben Spieler in seine Karriere, samt Foto.
- Ist derselbe Spieler schon in der Karriere, legt der Mod keinen Zwilling an.

## Foto per Link

Damit das Foto bei Freunden ankommt, muss es online liegen. Ich lade es auf imgbb hoch, ohne Konto, mit „Don't autodelete“, und nehme von dort den Link. Ein Seitenlink wie imgbb geht auch, der Mod findet das Bild darauf selbst. Wie das aussieht, zeigen die Screenshots.

## Wie es funktioniert

Der Spieler entsteht über den Generator des Spiels und lebt danach wie jeder andere: entwickelt sich, spielt, wechselt. Das Foto liegt im Fotoordner des Spiels und wird über die Steam Cloud synchronisiert. Wird der Mod entfernt, bleiben die Spieler in der Karriere.

Den Hintergrund entfernt ein kleines neuronales Netz, U-2-Net, über ONNX Runtime, deshalb ist der Mod ~16 MB groß. Startet es auf einem PC nicht, bekommt das Foto einfach weiche Ränder. Für Cartoonbilder und Logos lässt sich das Ausschneiden abschalten.

## Sprachen

Fenster, Hinweise und Einstellungen folgen der Spielsprache, alle 20 Sprachen des Spiels werden unterstützt.

## Kompatibilität

Alte Spielstände funktionieren. Andere BepInEx-Mods laufen weiter.

## Unterstützen

Wenn der Mod Spaß gemacht hat, freut sich der Autor über einen Kaffee auf [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) für die Ukraine). Eine Bewertung und ein Kommentar im Workshop helfen auch sehr.

Der Quellcode ist offen auf [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
