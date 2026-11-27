**Ohne [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) und eine Zeile in den Startoptionen tut der Mod nichts.** Ein Abo nur für Auto Sponsors reicht nicht: Steam bietet „Nur diesen Artikel“ an, dann fehlt der Hub.

Sponsoren sind in EM26 im Glossar des Spiels erklärt, aber das alles im Kopf zu behalten ist mühsam: das Team-Rating mit den Stufen abgleichen, an die Absagechance durch den Event Manager denken, Aufgaben vergleichen und nicht vergessen, dass ein Sponsor nach einer Absage ein Jahr lang nicht antwortet. Ich hatte keine Lust mehr, das von Hand zu machen, also habe ich einen Mod gebaut, der das selbst erledigt.

## Installation

1. Abos für Auto Sponsors und [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). Im Steam-Fenster zu benötigten Artikeln die Option für beide wählen.
2. Diese Zeile kommt einmalig in Steam: Esports Manager 2026 → Eigenschaften → Startoptionen.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Das war's. Der erste Start dauert etwas länger, danach läuft alles wie gewohnt.

Die Zeile wird nur einmal eingefügt. Weitere MaxVolt-Mods sind nur noch ein Abo, Updates kommen von selbst.

## Was er macht

- An jedem Spieltag schaut er, ob ein Platz frei ist. Wenn ja, schreibt er einen Sponsor an.
- Er nimmt die höchste Stufe, die das Team-Rating hergibt, und lässt Sponsoren aus, die sowieso absagen würden.
- Innerhalb einer Stufe vergleicht er die Aufgaben der Sponsoren und was sie einbringen. Steht da so etwas wie Turnier-MVP oder Playoffs und das Team ist noch nicht so weit, rutscht dieser Sponsor ans Ende der Liste. Solange nicht alle Aufgaben erledigt sind, zahlt ein Sponsor monatlich gar nichts.
- Nach einer Absage geht er am selben Tag zum Nächsten in dieser Kategorie.
- Belohnungen für Aufgaben holt er selbst ab: Geld ins Budget, Geräte ins Bootcamp.
- Das Spiel legt ein Sponsorgerät einfach ins Inventar und lässt es dort liegen. Der Mod vergleicht es mit dem, das gerade im Einsatz ist, und baut es sofort ein, wenn es besser ist.
- Er läuft von selbst, sobald eine Karriere geladen ist. F10 zeigt den Stand: belegte Plätze, die beste erreichbare Stufe und die Chance auf eine Zusage.
- Die Einstellungen liegen im Hauptmenü unter MAXVOLT MODS, dort lässt sich jede Funktion an- und ausschalten.

## Die Regeln kurz

- Jede Stufe braucht ein Mindest-Rating des Teams: D 0, C 5, B 9, A 14, S 17.
- PR wird überhaupt nicht geprüft.
- Absagechance = 40 % minus Eventorganisation des Event Managers geteilt durch 50. Ohne Event Manager scheitern 4 von 10 Angeboten. Bei 20 keins.
- Ein Sponsor zahlt erst monatlich, wenn alle seine Aufgaben erledigt sind. Aufgaben kommen nie neu dazu, ein fertiger Sponsor zahlt also einfach weiter, und das war's.

## Voller Autopilot (standardmäßig aus)

Für alle, die sich gar nicht mehr um Sponsoren kümmern wollen. Hat ein Sponsor keine Aufgaben mehr und sind die Belohnungen abgeholt, beendet der Mod den Vertrag und holt einen frischen der gleichen oder einer höheren Stufe. Neue Aufgaben, neue Belohnungen. Ehrlich gesagt bringt das deutlich mehr Geld, als die Entwickler vorgesehen haben, deshalb schaltet sich der Autopilot nie von allein ein.

## Sprachen

Benachrichtigungen und Einstellungen folgen der Spielsprache. Alle 20 Sprachen des Spiels sind abgedeckt.

## Kompatibilität

Alte Spielstände funktionieren. Der Mod ändert keine Spielregeln: Er macht nur, was man im Sponsorenfenster auch von Hand machen kann. Abo beenden reicht zum Entfernen, unterschriebene Verträge bleiben. Andere bereits installierte BepInEx-Mods laufen weiter.

## Unterstützen

Wenn der Mod ein paar Nerven gespart hat, freut sich der Autor über einen Kaffee auf [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) für die Ukraine). Eine Bewertung und ein Kommentar auf der Workshop-Seite helfen auch sehr.

Der Quellcode ist offen auf [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
