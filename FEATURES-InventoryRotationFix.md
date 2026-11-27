# Inventory Rotation Fix

Version: 1.1.0
Category: User Interface
Tags: Bug Fixes, User Interface, AI-Generated Content
Why: It fixes item rotation in the inventory, container and barter menus.

## Short description

This mod fixes items that won't rotate, or rotate in jerks, in the inventory, container and barter menus at high frame rates (for example with VSync off). This mod changes one game setting, does not use SFSE, and is safe to add to or remove from a save.

## Full description

This mod lets you rotate weapons and other items in the inventory, container and barter menus at any frame rate.

At higher frame rates (for example with VSync off), most items won't rotate in the inventory preview, but spacesuit pieces still do. With some setups the items rotate in small jerks.

Why? Each frame, the menu turns your mouse or stick movement into a small rotation step, and that step shrinks as the frame rate goes up. The item preview drops any step smaller than the game setting `fMinRotateRads` (about 0.6°), so at high frame rates every step is dropped and the item doesn't move. The spacesuit preview turns your character instead and has no such cutoff.

The plugin holds one record, which sets the game setting `fMinRotateRads` to 0. Every rotation step is applied, so items rotate smoothly. The setting is read in one place only, the menu item-rotation code.

Rotation speed still depends on frame rate. If it feels slow, raise `f3DMouseHorizontalRotationSpeed` and `f3DMouseVerticalRotationSpeed` under `[Interface]` in `StarfieldCustom.ini` (the default for both is about 7.16).

You can install `InventoryRotationFix-1.1.0.zip` with Vortex, MO2, another mod manager, or manually. Load order doesn't matter unless another mod also sets `fMinRotateRads`; then the one that loads last wins. It's safe to add to or remove from an existing save. To try it first for one session, type `SetGS fMinRotateRads 0` in the console.

### Adding to or removing from a save

It changes one game setting and stores nothing in your save.

## Requirements

The mod needs only the base game (`Starfield.esm`). It doesn't need SFSE.

## Tested game version

The fix was confirmed working in game on Starfield 1.16.244 (Steam) on two separate systems.

## Source code

The source is on GitHub at https://github.com/taosecurity/InventoryRotationFix.

## License

The mod uses the MIT License (`LICENSE-InventoryRotationFix.txt` in the zip). You may use, change and share it, including in your own mods, as long as you keep the copyright notice.

## Credits and thank yous

- The Mutagen team's **[Mutagen](https://github.com/Mutagen-Modding/Mutagen)** was used to build the plugin.
- **Bethesda Game Studios** made [Starfield](https://bethesda.net/en/game/starfield).
- **[Claude](https://www.anthropic.com/claude)** (Anthropic's AI model, Claude Opus 5.5, in [Claude Code](https://claude.com/claude-code)) helped program and test the mod.
