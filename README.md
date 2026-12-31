# Scrap Pickup

Items from furniture you scrap or demolish go into your trunk or backpack instead of falling on the ground.

In Survival Log, demolishing furniture drops its materials on the floor, and scrapping it while your backpack is full does the same. Scrap Pickup puts them away for you.

## Features

- **Trunk first while exploring**: with a shopping cart or car, materials go to its trunk first, then your backpack. The `ToTrunk` setting turns this off.
- **Backpack at home**: the trunk is not with you at home, so materials go to your backpack.
- **Ground only as a last resort**: items drop on the ground only when the trunk and the backpack have no room.
- **Both ways of removing furniture**: works for Scrap and for Demolish.

The backpack counts as full when it has no free slot or when the item would put you over your carry weight, the same check the game makes when you pick something up. Only furniture you remove yourself is affected.

Scrap Pickup adds nothing to your save and does not edit game files. You can remove it at any time.

## Requirements

- Survival Log 1.2.24806. A game update can break the mod until it gets an update too.
- The [BepInEx Pack for Survival Log](https://www.nexusmods.com/survivallog/mods/12), the BepInEx 6 (IL2CPP) build for the game.
- [Exiled's Toolkit](https://github.com/AnExiledDev/SurvivalLog-ExiledToolkit) 0.19.0 or newer. Scrap Pickup does not load without it. The Toolkit is what makes a setting you change on the Mod Manager's Mods screen apply without restarting the game.
- Optional: [Mod Manager](https://www.nexusmods.com/survivallog/mods/73). With it, you can change every setting in game on its Mods screen and see what each one does, without opening the config file.

## Install

1. Install the [BepInEx Pack for Survival Log](https://www.nexusmods.com/survivallog/mods/12) (if no other mods were installed before, start the game once so BepInEx finishes setup, then quit).
2. Install Exiled's Toolkit. Download `ExiledToolkit-x.y.z.zip` from [its latest release](https://github.com/AnExiledDev/SurvivalLog-ExiledToolkit/releases/latest) or from [Nexus Mods](https://www.nexusmods.com/survivallog/mods/61), and extract it into the game folder (the folder with `SurvivalLog.exe`).
3. Download `ScrapPickup-x.y.z.zip` from the [latest release](https://github.com/AnExiledDev/SurvivalLog-ScrapPickup/releases/latest) or from [Nexus Mods](https://www.nexusmods.com/survivallog/mods/91).
4. Extract the zip into the game folder (the folder with `SurvivalLog.exe`). It holds a `BepInEx` folder, so the DLL lands in the right place. When asked, merge the folders. The result should be:
   `C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\ScrapPickup.dll`

## Uninstall

Delete `ScrapPickup.dll` from the `BepInEx\plugins` folder. To remove your settings too, also delete `BepInEx\config\com.dev.survivallog.scrappickup.cfg`.

## Configuration

Settings are in `BepInEx\config\com.dev.survivallog.scrappickup.cfg`, which is created the first time the game starts with the mod. You can change them in game on the Mod Manager's Mods screen, where changes apply right away, or edit the file while the game is closed. See [CONFIG.md](CONFIG.md) for every setting.

## Troubleshooting

Built against BepInEx `6.0.0-be.788`.

Check `BepInEx\LogOutput.log` for `===== Scrap Pickup 0.1.9 started`, followed by lines starting with `hooked`. A line starting with `could not hook` means part of the mod does not work on this game version. That part then works the same as it does without the mod.

On Mod Manager's Mods screen, the settings show in English, Chinese, Korean, Japanese, Russian, French and Spanish. Korean, Japanese, Russian, French and Spanish are machine translations and need Exiled's Toolkit 0.47.0 or later (0.53.1 for Spanish). The game has no French pack, so to get French, pick it in the Toolkit's `Language` setting.

## Known issues

- Items stored inside a piece of furniture (a cabinet's contents, for example) still drop on the ground when you demolish it. Only the materials the furniture breaks down into are put away.

## Feedback and bug reports

Found a bug or have an idea? Come say hi in the [unofficial modding Discord for Survival Log](https://discord.gg/pDrQtqbZgb). You can also post in the Posts tab of the mod's Nexus Mods page. When reporting a bug, attach `BepInEx\LogOutput.log`.

To reach me directly, message `exiled.dev` on Discord. You can find me in the [unofficial modding Discord](https://discord.gg/pDrQtqbZgb) and the [official Survival Log Discord](https://discord.gg/MZGg4gQAUe). I'm also on X as [@AnExiledDev](https://x.com/AnExiledDev).

Check out my [Survival Log wiki](https://sldb.core-directive.com/en/) for items, crafting, maps and more.

## Build

This is a BepInEx 6 IL2CPP plugin. It compiles against BepInEx, the game's IL2CPP interop assemblies and Exiled's Toolkit, so a game install with BepInEx set up and started once is required. Those assemblies are not part of this repo. The .NET 8 SDK is required.

```
dotnet build src/ScrapPickup -c Release -p:GameDir="C:\path\to\Survival Log" -p:ToolkitDll="C:\path\to\ExiledToolkit.dll"
```

`GameDir` is the game folder and `ToolkitDll` is a built `ExiledToolkit.dll` (0.19.0 or newer). The defaults in the project file are local paths you will almost certainly need to override. The output DLL is at `src\ScrapPickup\bin\Release\ScrapPickup.dll`.

The unit tests check where items go and need nothing from the game:

```
dotnet test tests/ScrapPickup.Tests
```

## License

MIT. Copyright (c) 2026 AnExiledDev. See [LICENSE](LICENSE).
