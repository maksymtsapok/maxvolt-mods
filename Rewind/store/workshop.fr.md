**Sans [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) et une ligne dans les options de lancement, le mod ne marche pas.** S'abonner seulement à Rewind ne suffit pas : Steam propose le bouton « cet objet uniquement », et le hub ne s'installe pas.

EM26 n'a pas de sauvegarde normale. Le jeu sauvegarde tout seul, et ses copies de secours ne ramènent qu'à la sauvegarde précédente ou au début du mois. Et si le jeu plante en plein match en direct, Continuer donne simplement une défaite par forfait. Ça m'énervait, alors j'ai fait Rewind.

## Installation

1. S'abonner à Rewind et à [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). Dans la fenêtre Steam sur les objets requis, choisir l'option qui abonne aux deux.
2. Coller cette ligne une fois dans Steam : Esports Manager 2026 → Propriétés → Options de lancement.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Lancer le jeu. Le premier lancement est un peu plus long, ensuite tout est normal.

Si la ligne est déjà là pour un autre mod MaxVolt, l'abonnement suffit.

## Ce qu'il fait

- F5 sauvegarde la carrière à tout moment, tant qu'aucune journée ne défile et qu'aucun match n'est joué. Le nom est facultatif.
- F9 ou le bouton Rewind dans la barre du haut ouvre la liste : date dans le jeu, heure de sauvegarde, boutons Charger et supprimer. Le mod redemande avant de charger ou de supprimer.
- Le chargement prend quelques secondes : le jeu passe tout seul par le menu et rouvre la carrière au moment choisi.
- Avant chaque chargement, le mod sauvegarde discrètement le moment actuel. Mauvais chargement ? « Avant le chargement » ramène en arrière.
- Avant chaque match de l'équipe du joueur, en direct ou en résultat rapide, le mod fait une copie. Résultat raté ? Charger « Avant le match » et rejouer, le score change à chaque fois. Si le jeu plante en plein match en direct, Continuer rouvre la carrière depuis cette copie, donc avant le match et pas avec un forfait. Rien à cliquer.
- La copie d'avant-match correspond au début de la journée de jeu : ce qui a été fait ce jour-là avant le match est à refaire.

## Place sur le disque

Chaque sauvegarde pèse à peu près comme la carrière, ~20 Mo chez moi, et passe aussi par le Steam Cloud. Je garde donc 5 sauvegardes manuelles (3, 10 ou 20 au choix dans MAXVOLT MODS), 3 avant les matchs et 1 avant le chargement. La plus ancienne part toute seule. Si le disque est presque plein, le mod ne sauvegarde pas et le signale.

## Comment ça marche

Rewind utilise les copies de secours du jeu lui-même et ne change pas le format des sauvegardes. Ses sauvegardes apparaissent même dans la fenêtre de copies du jeu, marquées REWIND. Si le mod est retiré, elles restent là.

## Langues

La fenêtre, les notifications et les réglages suivent la langue du jeu, les 20 langues du jeu sont prises en charge.

## Compatibilité

Les anciennes sauvegardes marchent. Les autres mods BepInEx continuent de fonctionner.

## Soutenir

Si le mod a sauvé un match ou une soirée, un café fait plaisir sur [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) depuis l'Ukraine). Une note et un commentaire dans l'atelier aident beaucoup aussi.

Le code source est ouvert sur [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
