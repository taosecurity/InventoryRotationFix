# AGENTS.md: Inventory Rotation Fix

1. **Purpose.** This repo builds `InventoryRotationFix.esm`, a Starfield plugin with one record: the game setting `fMinRotateRads` set to 0. It fixes items that won't rotate in the inventory, container and barter menus at high frame rates. Players should download the release zip from Nexus Mods (https://www.nexusmods.com/starfield/mods/18941) or from the GitHub releases; build from source only to change or check the plugin.
2. **Prerequisites.** Windows with Git Bash, Starfield (the builder only reads `Data\Starfield.esm`), the .NET 9 SDK or later, and sf-mod-build 0.5.1 or later (https://github.com/taosecurity/sf-mod-build). sf-mod-check (https://github.com/taosecurity/sf-mod-check) is optional. The Creation Kit isn't needed.
3. **Check the setup.** `sf-mod-build doctor` lists the game, the .NET SDK and the checker it finds. Missing Creation Kit tools don't matter for this mod.
4. **Build.** In Git Bash, in the repo folder, run `./build.sh`. Set `SF_MOD_BUILD` or `SF_MOD_CHECK` to a program that isn't on PATH, and `GAME_DIR` to the Starfield folder when it isn't in the default Steam folder.
5. **Outputs.** `dist/InventoryRotationFix.esm` (the plugin), `release/InventoryRotationFix-<version>.zip` (the plugin, README, FEATURES and LICENSE), and the build log `.build/sf-mod-build.log`. The version comes from `sfmod.json`.
6. **Exit codes.** `build.sh` exits 0 when every step passed and non-zero when a step failed; the failing step is named in the output and the log.
7. **Builder by itself.** `dotnet run -c Release --project tools/builder -- "<Starfield Data folder>" <output folder>` writes only the plugin. It exits 2 on wrong arguments.
8. **Limits.** The build never writes to the game folder, and it uploads nothing. Mutagen is pinned to 0.54.4; don't change the pin without testing the plugin in game.
