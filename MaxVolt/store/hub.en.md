MaxVolt Mods is the base for all my EM26 mods. On its own it doesn't change the game: it sets up the mod loader and pulls in every MaxVolt mod that's subscribed. I made it so nobody has to mess with archives and folders: set it up once, and after that every mod is just a subscription.

## Installation

1. A subscription to this item.
2. This line goes into Steam once: Esports Manager 2026 → Properties → Launch Options.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. That's it. The first launch takes a bit longer, after that it's as usual.

## What MaxVolt.cmd does

1. Copies the mod loader (BepInEx) and the hub from this item's folder into the game folder, or updates them.
2. Checks the game version. If the game was updated and the mods weren't yet, it adapts the mod loader to the new version by itself: once, about a minute, a small window shows it. It uses only tools that come with this item (the regen folder) and downloads nothing. If that doesn't work, the game starts without mods so it doesn't crash, until the mods are updated.
3. Starts the game.

It doesn't go online and changes nothing outside the game folder. It's a plain text file: right click, open in Notepad, and every line is there. The same file is on [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/MaxVolt.cmd). The same goes for regen\regen.ps1, also on [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/regen/regen.ps1).

## What's inside

- A MAXVOLT MODS entry in the main menu: the list of mods, each with its own switch and settings.
- MaxVolt mods are picked up from subscriptions on their own, updates too. After subscribing, a mod works from the next launch.
- If BepInEx from other mods is already installed, it stays as it is and nothing breaks.
- It speaks the game's language, all 20 of them.

## MaxVolt mods

- Auto Sponsors: signs the best sponsors the team can actually get, collects quest rewards and equips better devices.
- Rewind: save the career any time (F5), load it back in seconds (F9), a copy before every match. If the game crashes mid-match, Continue goes back before the match instead of a forfeit.
- Player Forge: create any player right in the career (F7), edit existing ones, and share players with a short code.
- Auto Inbox: no spam letters or scout pitches; tickets, hotels, lawsuits, OK-only letters and free money are handled for you.
- Cash Menu: money cheat menu (F2), add or set any budget of your team and academy. Off until you turn it on in MAXVOLT MODS.

## Removing it

The launch line has to go first, the subscription second. With the line still there and no subscription, Steam can't start the game. Removing the loader itself means deleting winhttp.dll, doorstop_config.ini, .doorstop_version and the BepInEx and dotnet folders in the game folder.

## Support

If the mods saved some nerves, a coffee is always welcome on [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) for Ukraine). A rating and a comment on the Workshop page help a lot too.

The source code is open on [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
