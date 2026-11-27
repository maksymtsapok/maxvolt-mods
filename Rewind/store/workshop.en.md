**Rewind does not work without [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) and one line in the launch options.** Subscribing to Rewind alone is not enough: Steam offers a "this item only" button, and then the hub is not installed.

EM26 has no normal save. The game saves on its own, and its backups only go back to the previous save or to the start of the month. And if the game crashes in the middle of a live match, Continue just hands out a forfeit. That annoyed me, so I made Rewind.

## Install

1. Subscribe to Rewind and to [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). In Steam's window about required items, pick the option that subscribes to both.
2. Paste this line once in Steam: Esports Manager 2026 → Properties → Launch Options.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Start the game. The first start takes a bit longer, after that it's as usual.

If the line is already there for another MaxVolt mod, subscribing is enough.

## What it does

- F5 saves the career at any moment when the day isn't running and no match is being played. A name is optional.
- F9 or the Rewind button on the top bar opens the list of saves: in-game date, when it was saved, Load and delete buttons. The mod asks again before loading or deleting.
- Loading takes a few seconds: the game goes to the menu by itself and opens the career from the chosen moment.
- Before every load the mod quietly saves the current moment. Loaded the wrong one? "Before load" brings it back.
- Before every match of the player's team, live or quick result, the mod makes a copy. Didn't like the result? Load "Before match" and replay it, the score is new every time. If the game crashes in the middle of a live match, Continue opens the career from that copy, so it's before the match again instead of a forfeit. Nothing to click.
- The pre-match copy is the state at the start of the in-game day, so whatever was done that day before the match has to be done again.

## Disk space

Each save is about the size of the career itself, ~20 MB for me, and it also syncs through Steam Cloud. So I keep 5 manual saves (3, 10 or 20 can be picked in MAXVOLT MODS), 3 before matches and 1 before load. The oldest one goes away by itself. If the disk is almost full, the mod doesn't save and says so.

## How it works

Rewind uses the game's own backups and doesn't change the save format. Its saves even show up in the game's own Backups window, marked REWIND. If the mod is removed, the saves stay there.

## Languages

The window, notifications and settings follow the game language, all 20 languages of the game are supported.

## Compatibility

Old saves work. Other BepInEx mods keep working.

## Support

If the mod saved a match or an evening, a coffee helps: [Ko-fi](https://ko-fi.com/maxvolt), or [Donatello](https://donatello.to/maksymtsapok) from Ukraine. A rating and a comment on the Workshop help a lot too.

The source code is open on [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
