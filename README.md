# Charm Gold Tooth

Golden Bite: while the Gold Tooth is in your pocket, hold a valuable or a small monster and press E to eat it and heal. The pricier the valuable, the more you heal.

> **Everyone in the lobby must install this mod, together with Pockets and CharmCore.** The power changes what your own character can do and its state shows on your inventory slot, so friends without the mods would see an empty slot and be unable to use the pocket.

## How to Use

1. Find the **Gold Tooth** valuable and store it in a free inventory slot with [Pockets](https://thunderstore.io/c/repo/p/OsmarBriones/Pockets/) (grab it, press the slot key).
2. Pick up any valuable, or grab a small monster, and while holding it press **E**. You take a bite and heal: 20 health points for every $100 of a valuable's value (the valuable loses exactly that much value), or 20 health points from a monster (the monster loses that much health). Bite again to keep healing.
3. Take the valuable out of the pocket and the power stops.

Not sure what it does? Hold the Gold Tooth and a short description appears at the bottom of the screen.

## Features

- **Golden Bite:** valuables and small monsters become health. You only eat what you heal, so at full health nothing happens and nothing is lost. Only you are healed.
- **It costs what you eat:** a valuable loses the value it healed (it breaks once it falls under 15% of its original value); a monster loses the same amount of its own health, so a small monster can be eaten to death. Monsters count as small when the game classes them as very light or light.
- **It costs the Gold Tooth:** each bite wears away 30% of its original value, and a worn-out Gold Tooth breaks.
- **Everything is configurable:** wear, how much each $100 heals and how much a monster bite heals. The host's choices apply to everyone.

## Requirements
- [BepInEx Pack for R.E.P.O.](https://thunderstore.io/c/repo/p/BepInEx/BepInExPack/)
- [Pockets](https://thunderstore.io/c/repo/p/OsmarBriones/Pockets/)
- [CharmCore](https://thunderstore.io/c/repo/p/OsmarBriones/CharmCore/)

## Installation
1. Install through r2modman / Thunderstore Mod Manager (Pockets and CharmCore come with it), or place `CharmGoldTooth.dll` next to `Pockets.dll` and `CharmCore.dll` in `BepInEx/plugins`. **All players need it.**
2. Launch the game once; the configuration file is created inside `BepInEx/config`.

## Configuration
Settings are in `com.osmar.CharmGoldTooth.cfg` inside `BepInEx/config`, section `Charm.GoldTooth`. The host's choices apply to everyone.

- `Enabled` (default `true`): turn this charm on or off.
- `WearPercent` (default `30`, 0 to 100): share of the Gold Tooth's original value lost on each bite.
- `HealPerHundredDollars` (default `20`, 0 to 100): health points healed for every $100 of a valuable's current value, rounded to a whole number (at least 1). `0` makes eating pointless, so the bite is refused.
- `MonsterBiteHealth` (default `20`, 1 to 100): health points one bite on a small monster heals and takes from the monster.

Section `Debug`: `DebugMode` (default `false`) places a Gold Tooth on the floor in front of you when a level starts (host or singleplayer) and writes extra log lines. For testing. `SpawnNow` (default `false`, needs `DebugMode`): set it to `true` while a level is running to place one right away; it switches itself back off.

## Issues & Bug Reports
The official way to report issues, suggest improvements, or submit feedback is by opening an issue on the official GitHub repository:
👉 [GitHub Issues](https://github.com/OsmarBriones/REPO-CharmGoldTooth/issues)

## Credits
Developed by **Osmar Briones**
