**Player Forge does not work without [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) and one line in the launch options.** Subscribing to Player Forge alone is not enough: Steam offers a "this item only" button, and then the hub is not installed.

I wanted to see myself, a friend or a favourite streamer in my squad, and EM26 can't do that. So I made Player Forge: the player is created right in the career and can then be shared with a short code.

## Install

1. Subscribe to Player Forge and to [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). In Steam's window about required items, pick the option that subscribes to both.
2. Paste this line once in Steam: Esports Manager 2026 → Properties → Launch Options.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Start the game. The first start takes a bit longer, after that it's as usual.

If the line is already there for another MaxVolt mod, subscribing is enough.

## What it does

- F7 or the "+ Player Forge" button on the top bar opens the mod's window.
- Nickname, first and last name, country, date of birth, gender, role (AWPer, Rifler + second role), IGL, potential and all 20 attributes. Quick level sets every attribute in one click.
- The player shows up as a free agent, straight in my team or in the academy.
- New in 1.1: the Edit tab. Any player in the career — from my squad, the academy, free agents or anyone through search — can get everything above changed, plus a new photo. The player stays in their club; a free agent can go straight into my team or academy.
- Photo from disk or from a link. The mod cuts out the background by itself and crops the photo to head and shoulders, so it sits like the real players' photos, in the profile and in matches. The cutting happens on the PC, nothing is sent anywhere.
- Every created player has a code: My players → Copy code. A friend pastes it into Add by code and gets the same player in their career, photo included.
- If the same player is already in the career, the mod won't make a twin.

## Photo by link

For the photo to reach friends it has to be online. I upload to imgbb, no account, with "Don't autodelete", and take the link from there. A link to the picture page works too, the mod finds the picture on it. The screenshots show how it looks.

## How it works

The player is made by the game's own generator and then lives like any other player: grows, plays, transfers. The photo sits in the game's photo folder and syncs through Steam Cloud. If the mod is removed, the players stay in the career.

The background is removed by a small neural network, U-2-Net, through ONNX Runtime, which is why the mod is ~16 MB. If it can't start on some PC, the photo just gets soft edges. For cartoon pictures and logos the cutting can be turned off.

## Languages

The window and notifications follow the game language, all 20 languages of the game are supported.

## Compatibility

Old saves work. Other BepInEx mods keep working.

## Support

If the mod was fun, a coffee helps: [Ko-fi](https://ko-fi.com/maxvolt), or [Donatello](https://donatello.to/maksymtsapok) from Ukraine. A rating and a comment on the Workshop help a lot too.

The source code is open on [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
