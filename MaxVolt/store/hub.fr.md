MaxVolt Mods, c'est la base de tous mes mods pour EM26. Toute seule, elle ne change rien au jeu : elle installe le chargeur de mods et récupère tous les mods MaxVolt auxquels on est abonné. Je l'ai faite pour ne plus avoir à jongler avec des archives et des dossiers : on règle une fois, et ensuite chaque mod n'est qu'un abonnement.

## Installation

1. Un abonnement à cet élément.
2. Cette ligne va une seule fois dans Steam : Esports Manager 2026 → Propriétés → Options de lancement.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. C'est tout. Le premier lancement est un peu plus long, ensuite tout est comme d'habitude.

## Ce que fait MaxVolt.cmd

1. Copie le chargeur de mods (BepInEx) et le hub du dossier de cet objet vers le dossier du jeu, ou les met à jour.
2. Vérifie la version du jeu. Si le jeu a été mis à jour mais pas encore les mods, il adapte lui-même le chargeur de mods à la nouvelle version : une seule fois, environ une minute, une petite fenêtre l'indique. Il n'utilise que des outils fournis avec cet objet (dossier regen) et ne télécharge rien. Si cela échoue, le jeu se lance sans mods pour éviter un plantage, jusqu'à la mise à jour des mods.
3. Lance le jeu.

Il ne se connecte pas à Internet et ne modifie rien en dehors du dossier du jeu. C'est un simple fichier texte : clic droit, ouvrir avec le Bloc-notes, et chaque ligne est visible. Le même fichier est sur [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/MaxVolt.cmd). Idem pour regen\regen.ps1, lui aussi sur [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/regen/regen.ps1).

## Ce qu'il y a dedans

- Une entrée MAXVOLT MODS dans le menu principal : la liste des mods, chacun avec son interrupteur et ses réglages.
- Les mods MaxVolt sont récupérés tout seuls depuis les abonnements, les mises à jour aussi. Après l'abonnement, un mod marche dès le lancement suivant.
- Si un BepInEx d'autres mods est déjà installé, il reste tel quel et rien ne casse.
- Elle parle la langue du jeu, les 20.

## Mods MaxVolt

- Auto Sponsors : signe les meilleurs sponsors que l'équipe peut vraiment obtenir, récupère les récompenses des missions et installe les meilleurs équipements.
- Rewind : sauvegarder la carrière à tout moment (F5), recharger en quelques secondes (F9), une copie avant chaque match. Si le jeu plante en plein match, Continuer ramène avant le match au lieu d'un forfait.
- Player Forge : créer n'importe quel joueur dans la carrière (F7), modifier les joueurs existants et les partager avec un code court.
- Auto Inbox : plus de spam ni de propositions du recruteur ; billets, hôtels, procès, lettres « juste OK » et argent libre gérés pour toi.
- Cash Menu : menu de triche pour l'argent (F2), ajoute ou fixe n'importe quel budget de l'équipe et de l'académie. Désactivé tant que tu ne l'actives pas dans MAXVOLT MODS.

## Pour l'enlever

D'abord la ligne de lancement, ensuite l'abonnement. Avec la ligne toujours là et sans abonnement, Steam ne peut pas lancer le jeu. Pour enlever le chargeur lui-même, il faut supprimer winhttp.dll, doorstop_config.ini, .doorstop_version et les dossiers BepInEx et dotnet dans le dossier du jeu.

## Soutenir

Si les mods ont épargné quelques nerfs, un café fait toujours plaisir sur [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) pour l'Ukraine). Une note et un commentaire sur la page du Workshop aident beaucoup aussi.

Le code source est ouvert sur [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
