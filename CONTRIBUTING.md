# Contributing to backportedcomforts-1.1

A tConfig mod for Terraria 1.1 that adds quality of life features. See `README.md` for what it does and `FUTURE.md` for what is planned.

## Building and testing
1. Put the folder in `ModPacks`.
2. Open ModPack Builder and select the mod's number.
3. Test in game. There are no automated tests, so say what you tested and what you did not.

The builder stops at the first error, so there may be more after the one you fix.

## Files
All code is in `Global/`.

| File | Contents |
|---|---|
| `Player.cs` | per-tick hooks: hotkey, smart cursor, doors, stepping |
| `World.cs` | world and drawing hooks |
| `StepUp.cs` | walking up and down one block |
| `Doors.cs` | automatic doors |
| `SmartCursor.cs` | settings, includes, the main lookup and target selection |
| `SmartCursorDraw.cs` | the cursor box and outlines |
| `SmartMining.cs` | pickaxe, axe and hammer targeting |
| `SmartPlacing.cs` | targeting for placing and planting |
| `SmartTools.cs` | wrench, wire cutter, bucket, staff, doors and storage |
| `LineTrace.cs` | line-of-sight and line stepping |
| `Helpers.cs` | tile and area checks |
| `TileID.cs` | tile IDs, item IDs, tile lists and limits |

## How tConfig code works
- Files hold **bare members**: no `class`, `namespace` or `using` lines.
- Add a new file with `#INCLUDE "File.cs"` in the file that needs it, or the build fails.
- Do not rely on the wiki alone, I would recommend looking at my [tConfig wiki](https://github.com/MrPoloGit/unofficial-tconfig-wiki)

## Code style

**Layout**
- Indent with 4 spaces, never tabs.
- Opening braces go on their own line.
- Line endings are CRLF.
- Keep lines under about 160 characters. For a long condition:
  - Name parts of it as `bool`s when they mean something (`hasSupport`, `isDry`).
  - Keep the order that protects tile reads. Do not read a tile before the check that guards it.
  - If the same condition repeats, make it a method.
  - Otherwise, wrap before `&&` or `||`.
- Wrap each smart cursor step in a `#region` with its name.

**Names**
- Methods and fields that other files use: `PascalCase`.
- Locals and parameters: `camelCase`, describing the value (`bestDistance`, not `num1`).
- Constants: a prefix and a name, such as `TileClayPot`, `ItemWrench` or `HerbDaybloom`.
- Each smart cursor step is named `Smart_Thing`.

**Values**
- No bare tile or item IDs. Add a constant to `TileID.cs`.
- Use only Terraria 1.1 content. IDs above 149 are modded tiles.
- Prefer tile properties (`Main.tileSolid`, `tileSolidTop`, `tileAxe`) over ID lists, so modded tiles work.
- Tile size in pixels (16) and sprite frame positions are still written as numbers.

**Comments**
- Keep them to one line, and say why, not what, max of 3 lines.
- Do not leave commented-out code. The exception is temporarly disable code.

## Filing Issues
- Look at existing ones
- Include details
    - tConfig Version
    - Mods loaded
    - How bug was encountered

## Creating a PR
- Take a look at existing issues and reference an issue in the PR description if you are resolving it
- The mod builds and you have tested the change.
- Make one change at a time, so a problem is easy to trace.
- Update `README.md` or `FUTURE.md` if features or plans changed.
- Do not commit `.dll` or `.ini` files.
- Write a short commit message that says what changed.
- Open PR, it will be looked in due time
- Keep your PR up to date with main
