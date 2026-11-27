**Sans [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) et une ligne dans les options de lancement, le mod ne fait rien.** L'abonnement à Auto Sponsors seul ne suffit pas : Steam propose « cet objet uniquement », et le hub n'est alors pas installé.

Les sponsors d'EM26 sont expliqués dans le glossaire du jeu, mais tout garder en tête est une corvée : comparer la note de l'équipe aux niveaux, penser aux chances de refus liées à l'Event Manager, comparer les missions et se rappeler qu'un sponsor qui dit non ne répond plus pendant un an. J'en avais marre de le faire à la main, alors j'ai fait un mod qui s'en occupe tout seul.

## Installation

1. Abonnements à Auto Sponsors et à [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). Dans la fenêtre Steam sur les objets requis, l'option pour les deux.
2. Cette ligne va une seule fois dans Steam : Esports Manager 2026 → Propriétés → Options de lancement.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. C'est tout. Le premier lancement est un peu plus long, ensuite tout est comme d'habitude.

La ligne ne se colle qu'une fois. Les autres mods MaxVolt s'installent par simple abonnement, et les mises à jour arrivent toutes seules.

## Ce qu'il fait

- Chaque jour de jeu, il regarde s'il y a un emplacement libre. Si oui, il contacte un sponsor.
- Il vise le niveau le plus haut que permet la note de l'équipe et ne contacte pas ceux qui diraient non de toute façon.
- À niveau égal, il compare les missions de chaque sponsor et ce qu'elles rapportent. Si on y trouve un MVP de tournoi ou une qualification en playoffs alors que l'équipe n'en est pas encore là, ce sponsor passe en fin de liste. Tant que toutes les missions ne sont pas faites, un sponsor ne verse rien chaque mois.
- Après un refus, il passe au suivant de la même catégorie le jour même.
- Il récupère seul les récompenses des missions : l'argent va au budget, les équipements au bootcamp.
- Le jeu se contente de mettre l'équipement d'un sponsor dans l'inventaire. Le mod le compare à celui en place et, s'il est meilleur, l'installe tout de suite.
- Il tourne tout seul dès qu'une carrière est chargée. F10 affiche l'état : emplacements occupés, meilleur niveau accessible et chances d'un oui.
- Les réglages sont dans le menu principal, rubrique MAXVOLT MODS : chaque fonction s'y active ou s'y coupe.

## Les règles en bref

- Chaque niveau exige une note d'équipe minimale : D 0, C 5, B 9, A 14, S 17.
- La PR n'est pas prise en compte du tout.
- Chance de refus = 40 % moins l'organisation d'événements de l'Event Manager divisée par 50. Sans Event Manager, 4 offres sur 10 échouent. À 20, aucune.
- Un sponsor ne paie chaque mois qu'une fois toutes ses missions terminées. Les missions ne se renouvellent jamais, donc un sponsor terminé paie, et c'est tout.

## Pilote automatique complet (désactivé par défaut)

Pour ceux qui ne veulent plus du tout s'occuper des sponsors. Quand un sponsor n'a plus de missions et que les récompenses sont récupérées, le mod met fin au contrat et en signe un nouveau du même niveau ou plus haut. Nouvelles missions, nouvelles récompenses. Franchement, ça rapporte bien plus que ce que les devs avaient prévu, c'est pour ça que le pilote automatique ne s'active jamais tout seul.

## Langues

Les notifications et les réglages suivent la langue du jeu. Les 20 langues du jeu sont couvertes.

## Compatibilité

Les anciennes sauvegardes fonctionnent. Le mod ne change aucune règle du jeu : il fait seulement ce qu'on peut faire à la main dans la fenêtre des sponsors. Se désabonner suffit pour l'enlever, les contrats signés restent. Les autres mods BepInEx déjà installés continuent de marcher.

## Soutenir

Si le mod a épargné quelques nerfs, un café fait toujours plaisir sur [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) pour l'Ukraine). Une note et un commentaire sur la page du Workshop aident beaucoup aussi.

Le code source est ouvert sur [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
