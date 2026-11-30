# Inventory Rotation Fix on Nexus Mods (posted 2026-11-26)

Page: https://www.nexusmods.com/starfield/mods/18941
The uploaded file is `InventoryRotationFix-1.1.0.zip` (SHA-256 f73e73bbbc0d392ee78db3e70f3c12b25262af9584aeb79f45f67148af754855), the same zip that is attached to the GitHub release.

## General

- Mod name: Inventory Rotation Fix
- Category: User Interface
- Mod version: 1.1.0
- Author: taosecurity
- Language: Any
- Tags: Bug Fixes, User Interface, AI-Generated Content
- Comments allowed; discussions off. Bug tracker: Public (open). Community tagging on.
- Mod rewards and donation points: opted in.

### Short description

This mod fixes items that won't rotate, or rotate in jerks, in the inventory, container and barter menus at high frame rates (for example with VSync off). This mod changes one game setting, does not use SFSE, and is safe to add to or remove from a save.

### Full description

This mod lets you rotate weapons and other items in the inventory, container and barter menus at any frame rate.

At higher frame rates (for example with VSync off), most items won't rotate in the inventory preview, but spacesuit pieces still do. With some setups the items rotate in small jerks.

Why? Each frame, the menu turns your mouse or stick movement into a small rotation step, and that step shrinks as the frame rate goes up. The item preview drops any step smaller than the game setting `fMinRotateRads` (about 0.6°), so at high frame rates every step is dropped and the item doesn't move. The spacesuit preview turns your character instead and has no such cutoff.

The plugin holds one record, which sets the game setting `fMinRotateRads` to 0. Every rotation step is applied, so items rotate smoothly. The setting is read in one place only, the menu item-rotation code.

Rotation speed still depends on frame rate. If it feels slow, raise `f3DMouseHorizontalRotationSpeed` and `f3DMouseVerticalRotationSpeed` under `[Interface]` in `StarfieldCustom.ini` (the default for both is about 7.16).

You can install `InventoryRotationFix-1.1.0.zip` with Vortex, MO2, another mod manager, or manually. Load order doesn't matter, unless another mod also sets `fMinRotateRads`, then the one that loads last wins. It's safe to add to or remove from an existing save. To try it first for one session, type `SetGS fMinRotateRads 0` in the console.

It changes one game setting and stores nothing in your save.

#### Requirements

The mod needs only the base game (`Starfield.esm`). It doesn't need SFSE.

#### Tested game version

The fix was confirmed working in game on Starfield 1.16.244 (Steam) on two separate systems.

#### Source code

The source is on GitHub at [github.com/taosecurity/InventoryRotationFix](https://github.com/taosecurity/InventoryRotationFix). It holds the Mutagen builder that writes the plugin, the sf-mod-build project file and the build steps. The GitHub release attaches the same zip as this page.

(Posted on Nexus as BBCode on 2026-11-27.)

#### License

The mod uses the MIT License (`LICENSE-InventoryRotationFix.txt` in the zip). You may use, change and share it, including in your own mods, as long as you keep the copyright notice.

#### Credits and thank yous

- The Mutagen team's **[Mutagen](https://github.com/Mutagen-Modding/Mutagen)** was used to build the plugin.
- **Bethesda Game Studios** made [Starfield](https://bethesda.net/en/game/starfield).
- **[Claude](https://www.anthropic.com/claude)** (Anthropic's AI model, Claude Opus 5.5, in [Claude Code](https://claude.com/claude-code)) helped program and test the mod.

### Generative AI usage

Mod content: AI-Generated. Media: not ticked.

I (Richard) discovered the problem. Claude traced the cause in the game code, and wrote the Mutagen builder that creates the .esm. I directed the work, tested the fix in game on two systems, and approved each step.

## Media

- [banner-1920x1080.png](banner-1920x1080.png): the title image, used as the header and the one image.

## Files

- Inventory Rotation Fix 1.1.0: category Main, primary file, file version 1.1.0, mod manager download allowed, no file description.
- Version group "Inventory Rotation Fix 1.1.0", with 1.1.0 as the current version.
- Changelog: "Version 1 › 1.1.0 Initial release". The "Version 1" label was saved before the file version was corrected, and the new editor doesn't let you change it.

## Requirements

None.

## Permissions

- Third-party content: No (all content is mine).
- Credits box: empty.
- Permission settings: Write your own (custom):

This mod is released under the MIT License (LICENSE-InventoryRotationFix.txt in the download). You may re-upload, convert, modify and reuse it, including in your own mods, as long as you keep the copyright notice. No permission request is needed.
