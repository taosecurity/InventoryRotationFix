# Inventory Rotation Fix

This mod fixes items that won't rotate, or rotate in jerks, in the inventory, container and barter menus at high frame rates (for example with VSync off). This mod changes one game setting, does not use SFSE, and is safe to add to or remove from a save.

The plugin is `InventoryRotationFix.esm`, a small master with one record, and its only master is `Starfield.esm`.

**Download:** the main download is on [Nexus Mods](https://www.nexusmods.com/starfield/mods/18941). The same zip is attached to each [GitHub release](https://github.com/taosecurity/InventoryRotationFix/releases).

For AI assistants: [AGENTS.md](https://github.com/taosecurity/InventoryRotationFix/blob/main/AGENTS.md) lists the build steps.

## The problem

At higher frame rates (for example with VSync off), most items won't rotate in the inventory preview, but spacesuit pieces still do. With some setups the items rotate in small jerks.

Why? Each frame, the menu turns your mouse or stick movement into a small rotation step, and that step shrinks as the frame rate goes up. The item preview drops any step smaller than the game setting `fMinRotateRads` (about 0.6°), so at high frame rates every step is dropped and the item doesn't move. The spacesuit preview turns your character instead and has no such cutoff.

## What it does

The plugin holds one record, which sets the game setting `fMinRotateRads` to 0. Every rotation step is applied, so items rotate smoothly. The setting is read in one place only, the menu item-rotation code.

Rotation speed still depends on frame rate. If it feels slow, raise `f3DMouseHorizontalRotationSpeed` and `f3DMouseVerticalRotationSpeed` under `[Interface]` in `StarfieldCustom.ini` (the default for both is about 7.16).

## Install

You can install `InventoryRotationFix-1.1.0.zip` with Vortex, MO2, another mod manager, or manually. Load order doesn't matter unless another mod also sets `fMinRotateRads`; then the one that loads last wins. It's safe to add to or remove from an existing save. To try it first for one session, type `SetGS fMinRotateRads 0` in the console.

It changes one game setting and stores nothing in your save.

## Requirements

The mod needs only the base game (`Starfield.esm`). It doesn't need SFSE.

## Testing in game

1. Turn VSync off (or use any setting where items didn't rotate before).
2. In the inventory, drag a weapon with the mouse. It rotates smoothly, both left and right and up and down.
3. Also try a container or a vendor (barter) menu, and a controller stick if you use one.
4. In the console, `GetGS fMinRotateRads` should print 0.

## Tested game version

The fix was confirmed working in game on Starfield 1.16.244 (Steam) on two separate systems.

## Source code

The source is on GitHub at https://github.com/taosecurity/InventoryRotationFix. The `tools/builder` folder holds the small Mutagen program that writes the plugin, and `sfmod.json` is the sf-mod-build project file.

## Building from source

You need Starfield (the builder only reads `Starfield.esm`), the [.NET 9 SDK](https://dotnet.microsoft.com/download) or later, and [sf-mod-build](https://github.com/taosecurity/sf-mod-build) 0.5.1 or later. [sf-mod-check](https://github.com/taosecurity/sf-mod-check) is optional; when it's found, the build also checks the zip. The Creation Kit isn't needed, because the mod has no scripts.

In Git Bash, run this in the repo's folder:

```
./build.sh
```

sf-mod-build runs the Mutagen builder in `tools/builder` (Mutagen 0.54.4, pinned in `builder.csproj` and `packages.lock.json`). It writes `dist/InventoryRotationFix.esm` and `release/InventoryRotationFix-1.1.0.zip`. If sf-mod-build or sf-mod-check isn't on your PATH, set `SF_MOD_BUILD` or `SF_MOD_CHECK` to its program. If Starfield isn't in the default Steam folder, set `GAME_DIR` to the Starfield folder (the one that holds `Starfield.exe`).

You can also run the builder by itself: `dotnet run -c Release --project tools/builder -- "<Starfield Data folder>" dist`.

## License

The mod uses the MIT License (`LICENSE-InventoryRotationFix.txt` in the zip, and `LICENSE` in the source repo). You may use, change and share it, including in your own mods, as long as you keep the copyright notice.

## Credits and thank yous

- The Mutagen team's **[Mutagen](https://github.com/Mutagen-Modding/Mutagen)** was used to build the plugin.
- **Bethesda Game Studios** made [Starfield](https://bethesda.net/en/game/starfield).
- **[Claude](https://www.anthropic.com/claude)** (Anthropic's AI model, Claude Opus 5.5, in [Claude Code](https://claude.com/claude-code)) helped program and test the mod.
