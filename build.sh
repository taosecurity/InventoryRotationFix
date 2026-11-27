#!/usr/bin/env bash
# Builds Inventory Rotation Fix with sf-mod-build (https://github.com/taosecurity/sf-mod-build; the project file is
# sfmod.json). It runs the Mutagen builder in tools/builder, which writes dist/InventoryRotationFix.esm (one game
# setting, fMinRotateRads = 0), then writes release/InventoryRotationFix-<version>.zip and runs sf-mod-check's release
# check on it when sf-mod-check is found. This mod has no scripts and no archive, so the Creation Kit isn't needed.
#
# Needs the .NET 9 SDK (or later), sf-mod-build 0.5.1 or later, and Starfield (the builder only reads Starfield.esm).
# Everything is written under dist/, release/ and .build/ (the build log), which git ignores.
#
# Usage (Git Bash):  ./build.sh [<version>]     The version lives in sfmod.json; an argument must match it.
#   SF_MOD_BUILD=<sf-mod-build.exe>   use this sf-mod-build (otherwise sf-mod-build on PATH)
#   SF_MOD_CHECK=<sf-mod-check.exe>   use this checker (otherwise sf-mod-check on PATH; without one the check is skipped)
#   GAME_DIR=<Starfield folder>       when Starfield isn't in the default Steam folder
set -euo pipefail
cd "$(dirname "$0")"
P=InventoryRotationFix

VERSION=$(sed -n 's/^ *"version": *"\([0-9.]*\)".*/\1/p' sfmod.json | head -1)
[ -n "$VERSION" ] || { echo "sfmod.json has no version"; exit 1; }
[ -z "${1:-}" ] || [ "$1" = "$VERSION" ] || { echo "sfmod.json says $VERSION, not $1: change the version there"; exit 1; }

SMB="${SF_MOD_BUILD:-$(command -v sf-mod-build || true)}"
[ -n "$SMB" ] || { echo "sf-mod-build not found: install it (see https://github.com/taosecurity/sf-mod-build) or set SF_MOD_BUILD"; exit 1; }
GAME=()
[ -z "${GAME_DIR:-}" ] || GAME=(--game "$GAME_DIR")
# Without SF_MOD_CHECK, sf-mod-build looks for sf-mod-check on PATH by itself.
CHECKER=()
[ -z "${SF_MOD_CHECK:-}" ] || CHECKER=(--checker "$SF_MOD_CHECK")

mkdir -p .build
"$SMB" build ${GAME[@]+"${GAME[@]}"} ${CHECKER[@]+"${CHECKER[@]}"} --log .build/sf-mod-build.log
echo "Plugin:  dist/$P.esm"
echo "Release: release/$P-$VERSION.zip"
