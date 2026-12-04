# MaxVolt Mods for Esports Manager 2026

The source code of my mods for [Esports Manager 2026](https://store.steampowered.com/app/2749950/). They run on BepInEx 6 (IL2CPP) and are all managed from one in-game panel, the hub.

| Mod | What it does | Workshop |
|---|---|---|
| **MaxVolt Mods** (hub) | Loader, launcher, settings panel and notifications for the mods below | [link](https://steamcommunity.com/sharedfiles/filedetails/?id=3843785260) |
| **Auto Sponsors** | Signs the best sponsors the team can get, collects quest rewards, equips better devices | [link](https://steamcommunity.com/sharedfiles/filedetails/?id=3843785266) |
| **Rewind** | Save the career any time (F5), load it back in seconds (F9), a copy before every match | [link](https://steamcommunity.com/sharedfiles/filedetails/?id=3844111012) |
| **Player Forge** | Create any player right in the career (F7), edit existing ones, share players with a short code | [link](https://steamcommunity.com/sharedfiles/filedetails/?id=3844413722) |
| **Auto Inbox** | No spam or scout pitches; tickets, hotels, lawsuits, OK-only letters and free money handled for you | [link](https://steamcommunity.com/sharedfiles/filedetails/?id=3845502055) |
| **Cash Menu** | Money cheat menu (F2): add or set any club or academy budget, off by default, Steam achievements toggle | [link](https://steamcommunity.com/sharedfiles/filedetails/?id=3850325809) |

If you just want to play with them, subscribe on the Workshop. This repository is for people who want to read the code, fix something or build their own module.

## Layout

```
MaxVolt/Hub        the hub: module loader, panel, toasts, UI helpers (MaxVolt.Ui), module API (ModuleApi.cs)
MaxVolt/Launcher   MaxVolt.cmd, the Steam launch line that starts the game with BepInEx
MaxVolt/Uploader   the Workshop uploader (Steamworks.NET), items.json lists the items
MaxVolt/tools      build_dist.ps1 (release packages) and helper scripts for the store texts
MaxVolt/licenses   third-party licences and the patch to Il2CppInterop for Unity 6000.5
AutoSponsors, AutoInbox, Rewind/src, PlayerForge/src, CashMenu/src   the modules
*/store            Workshop descriptions in 17 languages, previews and screenshots
```

## Building

You need the .NET SDK (6 or newer) and the game with BepInEx 6 IL2CPP installed and started once, so that `BepInEx\interop` is generated. The easiest way is to subscribe to the hub on the Workshop: it ships BepInEx with the patched Il2CppInterop this game needs.

The projects reference the game folder at the default Steam path. If yours is elsewhere, pass it in:

```
dotnet build MaxVolt/Hub/MaxVolt.Hub.csproj -c Release -p:GameDir="D:\Steam\steamapps\common\Esports Manager 2026"
```

Build the hub first, the modules reference `MaxVolt.Hub.dll`. Player Forge also needs the ONNX Runtime files from its Workshop item in `PlayerForge/cutout` (see `THIRD-PARTY.txt` there).

## Writing your own module

A module is a class that implements `IModule` (see `MaxVolt/Hub/ModuleApi.cs`) plus a `maxvolt.json` next to the dll. Put both in `BepInEx\MaxVolt\modules\<id>\` and the hub shows it in the panel with its settings. Rewind is a small, readable example.

Give your module an id of its own. From hub 1.3.2 a Workshop item can't take over an id that is already used: the ids of MaxVolt mods load only from their own Workshop items, and any other id belongs to the Workshop item that published it first. If you improved one of my mods, send it to me (an Issue or a pull request) and I'll ship it as an update.

## Contributing

Bug reports and ideas are welcome in Issues or in the Workshop comments. Pull requests too: keep them small and say how you tested them in game.

Please never commit anything generated from the game (interop assemblies, decompiled code, dumps). The `.gitignore` is a whitelist for that reason.

## Licence

MIT, see [LICENSE](LICENSE). Third-party parts keep their own licences, listed in `MaxVolt/licenses/THIRD-PARTY.txt`.

Not affiliated with the developers of Esports Manager 2026.

## Support

[Ko-fi](https://ko-fi.com/maxvolt) · [Donatello](https://donatello.to/maksymtsapok) (Ukraine)
