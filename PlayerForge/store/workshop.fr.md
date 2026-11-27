**Sans [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) et une ligne dans les options de lancement, le mod ne marche pas.** S'abonner seulement à Player Forge ne suffit pas : Steam propose le bouton « cet objet uniquement », et le hub ne s'installe pas.

J'avais envie de me voir dans l'effectif, moi, un pote ou mon streamer préféré, et EM26 ne sait pas faire ça. Alors j'ai fait Player Forge : le joueur se crée directement dans la carrière, puis on peut le partager avec un code court.

## Installation

1. S'abonner à Player Forge et à [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). Dans la fenêtre Steam sur les objets requis, choisir l'option qui abonne aux deux.
2. Coller cette ligne une fois dans Steam : Esports Manager 2026 → Propriétés → Options de lancement.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Lancer le jeu. Le premier lancement est un peu plus long, ensuite tout est normal.

Si la ligne est déjà là pour un autre mod MaxVolt, l'abonnement suffit.

## Ce qu'il fait

- F7 ou le bouton « + Player Forge » dans la barre du haut ouvre la fenêtre du mod.
- Pseudo, prénom, nom, pays, date de naissance, sexe, rôle (AWPer, Rifler + second rôle), IGL, potentiel et les 20 attributs. Quick level règle tous les attributs en un clic.
- Le joueur arrive comme agent libre, directement dans mon équipe ou dans l'académie.
- Nouveau en 1.1 : l'onglet « Modifier ». Pour n'importe quel joueur de la carrière — de mon effectif, de l'académie, des agents libres ou n'importe qui via la recherche — on change tout ce qui est au-dessus, plus la photo. Le joueur reste dans son club ; un agent libre peut aller directement dans mon équipe ou l'académie.
- Photo depuis le disque ou par lien. Le mod détoure le fond tout seul et recadre la photo sur la tête et les épaules, elle s'affiche donc comme celles des vrais joueurs, dans le profil et en match. Le détourage se fait sur le PC, rien n'est envoyé nulle part.
- Chaque joueur créé a un code : My players → Copy code. Un pote le colle dans Add by code et retrouve le même joueur dans sa carrière, photo comprise.
- Si le même joueur est déjà dans la carrière, le mod ne crée pas de doublon.

## Photo par lien

Pour que la photo arrive chez les potes, elle doit être en ligne. Je la mets sur imgbb, sans compte, avec « Don't autodelete », et je prends le lien de là. Un lien de page du type imgbb marche aussi, le mod trouve l'image dessus. Les captures montrent à quoi ça ressemble.

## Comment ça marche

Le joueur est créé par le générateur du jeu lui-même, puis vit comme n'importe quel joueur : progresse, joue, change de club. La photo est rangée dans le dossier photos du jeu et se synchronise via Steam Cloud. Si le mod est retiré, les joueurs restent dans la carrière.

Le fond est retiré par un petit réseau de neurones, U-2-Net, via ONNX Runtime, d'où les ~16 Mo du mod. S'il ne démarre pas sur un PC, la photo a simplement des bords adoucis. Pour les dessins et les logos, le détourage peut être coupé.

## Langues

La fenêtre, les notifications et les réglages suivent la langue du jeu, les 20 langues du jeu sont prises en charge.

## Compatibilité

Les anciennes sauvegardes marchent. Les autres mods BepInEx continuent de fonctionner.

## Soutenir

Si le mod a plu, un café fait plaisir : [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) depuis l'Ukraine). Une note et un commentaire dans le Workshop aident beaucoup aussi.

Le code source est ouvert sur [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
