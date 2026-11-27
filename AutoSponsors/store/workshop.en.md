**The mod does nothing without [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) and one line in the launch options.** Subscribing to Auto Sponsors alone isn't enough: Steam offers a "this item only" button, and then the hub isn't installed.

Sponsors in EM26 are explained in the game's glossary, but keeping it all in mind is a chore: matching the team rating against the tiers, keeping the Event Manager's odds in mind, comparing quests, and remembering that a sponsor who says no won't answer offers for a year. I got tired of doing that by hand, so I made a mod that does it on its own.

## Installation

1. Subscriptions to Auto Sponsors and [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). In Steam's window about required items, the option to subscribe to both.
2. This line goes into Steam once: Esports Manager 2026 → Properties → Launch Options.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. That's it. The first launch takes a bit longer, after that it's as usual.

The line is pasted only once. Any other MaxVolt mod is just a subscription, and updates arrive on their own.

## What it does

- Every in-game day it checks for a free slot. If there is one, it reaches out to a sponsor.
- It goes for the highest tier the team rating allows and skips sponsors that would say no anyway.
- Within a tier it looks at each sponsor's quests and what they pay. If there's stuff like tournament MVP or making playoffs and the team isn't there yet, that sponsor goes to the back of the line. Until every quest is done, a sponsor pays nothing monthly.
- After a no, it moves on to the next one in that category the same day.
- It collects quest rewards on its own: cash goes to the budget, devices to the bootcamp.
- The game just drops a sponsor device into the inventory and leaves it there. The mod compares it with the one in use, and if the new one is better, puts it in right away.
- It runs on its own as soon as a career is loaded. F10 shows the current state: filled slots, the best tier available, and the odds of a yes.
- Settings live in the main menu under MAXVOLT MODS, where every feature can be switched on or off.

## The rules in short

- Each tier needs a minimum team rating: D 0, C 5, B 9, A 14, S 17.
- PR isn't checked at all.
- Refusal chance = 40% minus the Event Manager's event organisation divided by 50. With no Event Manager, 4 out of 10 offers fail. At 20, none do.
- A sponsor only starts paying monthly once all its quests are done. Quests never refresh, so a finished sponsor just pays and that's it.

## Full autopilot (off by default)

For anyone who doesn't want to deal with sponsors at all. When a sponsor runs out of quests and the rewards are collected, the mod drops it and signs a fresh one of the same tier or higher. New quests, new rewards. Honestly, it brings in a lot more money than the devs intended, so the autopilot never turns on by itself.

## Languages

Notifications and settings follow the game's language. All 20 languages the game ships with are covered.

## Compatibility

Old saves work fine. The mod doesn't change any game rules: it only does what can be done by hand in the sponsors window. Unsubscribing removes it, signed contracts stay. Other BepInEx mods that are already installed keep working.

## Support

If the mod saved some nerves, a coffee is always welcome on [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) for Ukraine). A rating and a comment on the Workshop page help a lot too.

The source code is open on [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
