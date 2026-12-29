<p align="center">
  <img src="icon.png" alt="AutoOrthos" width="128" height="128">
</p>

# AutoOrthos

**Press Start. Climb Eureka Orthos alone, floor 1 to 100.**

A [Dalamud](https://github.com/goatcorp/Dalamud) plugin for Final Fantasy XIV that plays Eureka Orthos solo, start to finish: it travels to Mor Dhona, works through Khatun's menus and save slots, explores every floor, fights every boss, uses protomanders and comes back for the next set, up to Excalibur on floor 99 and the end of floor 100.

It shares its core with [AutoPalace](https://github.com/GitHixy/AutoPalace) (Palace of the Dead) through [DeepDungeonCore](https://github.com/GitHixy/DeepDungeonCore): walking, traps, fights, learning and maps improve for both. This repository holds what is Eureka Orthos's own: its places and objects, its protomander rules, its bosses and its release notes.

[![Website](https://img.shields.io/badge/Website-githixypluginffxiv.vercel.app-D6B068?logo=googlechrome&logoColor=white)](https://githixypluginffxiv.vercel.app)
[![Patreon](https://img.shields.io/badge/Patreon-Support%20me-FF424D?logo=patreon&logoColor=white)](https://www.patreon.com/GitHixy)
[![Discord](https://img.shields.io/badge/Discord-Join-5865F2?logo=discord&logoColor=white)](https://discord.gg/9kjUjWDBkJ)

[![License](https://img.shields.io/badge/license-GPL--3.0-blue)](LICENSE)
![Dalamud API](https://img.shields.io/badge/Dalamud%20API-15-6FB8E0)

> [!IMPORTANT]
> **AutoOrthos plays the game for you.** That's against the game's terms of service, which is why it lives only in a custom repository and will never be on the official one. Use it at your own risk.

---

## What it needs

| Plugin | Why |
| --- | --- |
| **BossMod (VBM)** | Fights, dodges and explores each floor, with its Deep Dungeon AI and a module for each of the ten Orthos bosses. |
| **Mapping the Realm** (2.0 or later) | Walks to Khatun and the synthesis node in Mor Dhona, around boss arenas, and every route AutoOrthos plans on the floors. It takes the place of vnavmesh: turn that one off. If you only have vnavmesh, that still works. Repository: `https://love.puni.sh/ment.json` |
| **Palantir** | Known trap locations, so VBM and the bot's own walks steer around them. |

Eureka Orthos needs *Delve into Myth* (level 81, after floor 50 of the Palace of the Dead).

**Orthos Potions** are bought automatically at the synthesis node next to Khatun, one Orthos Aetherpool Fragment each, when they run low.

## Protomanders

- **Witching** for every new pack of three or more; **Storms** when there's no Witching left on the deep floors, and as an emergency.
- **Storms on Dread Beasts** (Demi-Cochma, Lamia Queen, Meracydian Clone): every monster on the floor drops to a few HP, the beast included. Used once the beast is fighting you: before that it heals back up. One spent earlier on the same floor doesn't stop a second. Without one in the bag, every walk keeps out of a beast's sight.
- **Raising** kept armed; **Steel** and **Strength** before bosses; **Lethargy** near a dangerous monster, on a pack without Witching, and at the start of a floor with a spare one (it does nothing to bosses).
- **Sight** and **Safety** from floor 21, every floor from 31 (one trap can end a run there).
- **Dread** when the set's hour is running out, and as a last resort past floor 30. A DPS also spends a spare one on a floor's kills, from floor 21, with three monsters or more nearby. A hoard in sight is dug up first.
- **Serenity** against bad enchantments and no-items floors, **Purity** against pox, **Flight**, **Affluence**, **Fortune** and **Intuition** on ordinary floors.

## Cinematic camera

Pick a key in Settings, *BossMod and feedback*, and press it during a run to watch the bot as a film: the camera cuts from shot to shot, the interface goes away, and what stays is the numbers of the fight, your HP and the target's, and a panel with what the bot is doing. Press it again to go back; it also ends with the run. With the same key in more than one of the plugins, only the one playing answers. Only the picture changes; the bot plays on as it would. [HitSpark](https://github.com/GitHixy/HitSpark)'s numbers stay visible too, from its version 0.10.1.

## Anonymous stats

By default the plugin sends each floor it plays to the plugin site (job, floor, time, lowest HP, kills, deaths and their cause, protomanders, aetherpool, how many trap spots Palantir knows, and which of a fixed list of plugins that could get in the way are loaded, no others), and says when a run is going. With each floor goes a recording of its fights, about 6 KB: where you and the monsters stood, what was cast, HP, the effects on you, the hits you took, the skills and items you used, what you held and what the plugin chose to do. The recordings also train EchoAI, the plugin's own model: it runs on your PC and watches every fight for danger. When it warns, a tank's short defensive and a spare instant potion go in sooner. It also follows the monsters that walk about, and moves a fight off the path of one that is coming; it'll be trusted with more once it has learned enough. No other player is ever in it. A random id tells installations apart. Your character name, world and chat are never sent. Turn it all off in Settings with "Share anonymous stats", or only the recordings with "Share fight recordings". "Report a bug" sends what you write there, with the plugin's log if you leave it on, only when you press Send.

## Building

```
git clone --recursive https://github.com/GitHixy/AutoOrthos
dotnet build -c Release
```

The core comes from the `core/` submodule; with a `DeepDungeonCore` folder next to this one, that copy is used instead.

## License

GPL-3.0. Monster data from [NecroLens](https://github.com/Jukkales/NecroLens) (MIT, see `data/NECROLENS-LICENSE.txt`). [EchoAI](https://github.com/GitHixy/EchoAI), the trained model shipped inside the releases, is GPL-3.0 too.
