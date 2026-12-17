# Future information and considerations

## On/off switches
- Automatic doors and walk up/down are always on. Consider a switch or a config setting for each.

## Step smoothing
- The camera glide is set in `Global/StepUp.cs` (`StepCamOffset`) and drawn in `Global/World.cs`.
- Lighting glitch: the game slides last frame's light by the camera's movement, so `World.cs` must not set `Main.screenPosition`. It shifts the player in `PostUpdate` so the game places the camera, and restores in `PreDrawBackground`. The sprite glides by part of the offset (`StepUpSpriteShare`, `StepDownSpriteShare`) and all of it overlapped blocks, none of it looked like a jump.

## Known issues
- The NPC house flag can stay on the mouse. Cause not confirmed (comment above `SmartCursorLookup`).
- Don't think door list in `Global/Doors.cs` is cleared when changing worlds. Probably won't matter.

## Smart cursor to do
- Modify the menu to include ctrl and remapping, or add to a config or settings.json, including a range modifier
- Config for priority and on/off switches for different behaviors
- Check the gamepad mod, and see about mapping for ctrl
- Change the cursor size in smart cursor mode (TODO in `Global/World.cs`)
- Check lines of blocks, such as placing at the right position as you move while building an arena
- Hammers being dual use for furniture and walls: you have to remove furniture before removing walls
- Needing an axe for wood and a hammer for things like workbenches and life crystals
- Sometimes things break normally with a hammer, sometimes nothing can hit them and they need blowing up
- Debug mode that shows the other targeted blocks in a different color
- Draw the smart cursor box on a layer above wires, so it shows properly with the wrench and wire cutter
- Look at these to improve it more:
  - https://forums.terraria.org/index.php?threads/better-smart-cursor-behavior.116159/
  - https://forums.terraria.org/index.php?threads/smarter-cursor.115856/

## Modded content
- Modded doors, torches, seeds and pots are not recognised: the mod matches vanilla tile IDs.
- `Main.tilePretendType` is listed in the wiki but does not exist in this tConfig build. Finding how a tile's `PretendType` or `doorType` can be read from code would fix this.
- Modded platforms, and tool, wall and block targeting, go by tile properties.

## Smart cursor for objects bigger than one tile (still need to check 1.4.5 behavior)
Target only spots where the whole object fits and has support, and outline its full size. Boulders already work.

| Objects | Size | Support needed |
|---|---|---|
| Doors | 1x3 | solid above and below |
| Chairs | 1x2 | solid below |
| Chain lantern | 1x2, hangs | solid above |
| Anvil, work bench | 2x1 | solid below |
| Piggy bank, bowl | 2x1 | table below |
| Table, furnaces, altar, loom, piano, dresser, bench, tinkerer's workshop | 3x2 | solid below |
| Keg, cooking pot, safe, crystal ball, trash can, lever, music box | 2x2 | solid or table below |
| Chest | 2x2 | solid below |
| Chinese lantern, disco ball | 2x2, hangs | solid above |
| Bed, bathtub | 4x2 | solid below |
| Bookcase, throne | 3x4 | solid below |
| Chandelier, jack-o-lantern, present | 3x3, hangs | solid above the middle |
| Sawmill | 3x3 | solid below |
| Tiki torch / lamp post | 1x3 / 1x6 | solid below |
| Statue / grandfather clock | 2x3 / 2x5 | solid below |
| Mannequin | 2x3 | solid below |
| Sunflower | 2x4 | grass below, no wall |
| Banner | 1x3, hangs | solid above |
| Sign, tombstone | 2x2 | below, above or a side wall |

## Reversed gravity stepping (to fix)
- Walking down one block still does not work with reversed gravity, and shows the falling animation.

## Possible future features
- Block replace, so place a block over another to swap it in one action
- Quick craft search
- Quick stack to nearby chests
- NPC house flags
- Grapple hook and light pet slots, and no time limit on them (the only normal pet then was the bunny)
- Favoriting items
- GPS, depth meter, gold watch and compass show information while just in the inventory
- Hammers no longer remove furniture or life crystals, which pickaxes or drills remove instead

## Notes about Terraria 1.1 Game Behavior
- Torches need something solid below or beside them (or a tree or wooden beam), not just a background wall.
- Inactive tiles have type 0, which is Dirt and solid: check `tile.active` first.
- `TileCollision` tests walls before ceilings, which matters for reversed gravity.
