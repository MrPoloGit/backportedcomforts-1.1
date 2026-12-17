// Targeting for things being placed or planted

#region Placement checks
// Solid with no standable top, so not a platform or table
private static bool IsSolidGround(Tile tile)
{
    return tile.active && Main.tileSolid[(int) tile.type] && !Main.tileSolidTop[(int) tile.type];
}

// Empty, or something that gives way to whatever is placed
private static bool CanPlaceOver(Tile tile)
{
    return !tile.active || Main.tileCut[(int) tile.type] || BreakableWhenPlacing.Contains(tile.type);
}

// As CanPlaceOver, but never cuts down herbs
private static bool CanPlaceOverKeepingHerbs(Tile tile)
{
    bool herb = tile.type == TileHerbSprout || tile.type == TileHerbGrown;
    return !tile.active || BreakableWhenPlacing.Contains(tile.type) || Main.tileCut[(int) tile.type] && !herb;
}

private static bool IsSapling(Tile tile)
{
    return tile.active && CommonSapling.Contains(tile.type);
}

private static int CountSolidSides(int x, int y)
{
    int sides = 0;
    if (IsSolidGround(Main.tile[x - 1, y]))
        ++sides;
    if (IsSolidGround(Main.tile[x + 1, y]))
        ++sides;
    if (IsSolidGround(Main.tile[x, y - 1]))
        ++sides;
    if (IsSolidGround(Main.tile[x, y + 1]))
        ++sides;
    return sides;
}

// The held item places an ordinary solid block, so gaps and lines can be filled with it
private static bool CanFillWith(Item item)
{
    if (item.createTile <= -1 || item.type == ItemStaffOfRegrowth || GrassSeeds.Contains(item.type))
        return false;
    return Main.tileSolid[item.createTile] && !Main.tileSolidTop[item.createTile] && !Main.tileFrameImportant[item.createTile];
}
#endregion

#region Smart_Platforms
private static void Smart_Platforms(
    SmartCursorUsageInfo providedInfo,
    ref int focusedX,
    ref int focusedY)
{
    if (providedInfo.Item.createTile < 0 || !IsPlatform(providedInfo.Item.createTile) || focusedX != -1 || focusedY != -1)
        return;
    Targets.Clear();
    bool onPlatform = false;
    Tile aimed = Main.tile[providedInfo.ScreenTargetX, providedInfo.ScreenTargetY];
    if (aimed.active && IsPlatform(aimed.type))
        onPlatform = true;
    if (!onPlatform)
    {
        for (int x = providedInfo.ReachableStartX; x <= providedInfo.ReachableEndX; ++x)
        {
            for (int y = providedInfo.ReachableStartY; y <= providedInfo.ReachableEndY; ++y)
            {
                Tile here = Main.tile[x, y];
                if (here.active && IsPlatform(here.type))
                {
                    for (int dx = -1; dx <= 1; dx += 2)
                    {
                        for (int dy = -1; dy <= 1; ++dy)
                        {
                            if (!Main.tile[x + dx, y + dy].active)
                                Targets.Add(new Tuple<int, int>(x + dx, y + dy));
                        }
                    }
                }
                if (!here.active)
                {
                    Tile below = Main.tile[x, y + 1];
                    Tile left = Main.tile[x - 1, y];
                    Tile right = Main.tile[x + 1, y];
                    if (IsSolidGround(below) || IsSolidGround(left) || IsSolidGround(right))
                        Targets.Add(new Tuple<int, int>(x, y));
                }
            }
        }
    }
    SelectNearest(providedInfo, Targets, providedInfo.Mouse, ref focusedX, ref focusedY);
    Targets.Clear();
}
#endregion

#region Smart_Walls
private static void Smart_Walls(
    SmartCursorUsageInfo providedInfo,
    ref int focusedX,
    ref int focusedY)
{
    int width = providedInfo.Player.width;
    int height = providedInfo.Player.height;
    if (providedInfo.Item.createWall <= 0 || focusedX != -1 || focusedY != -1)
        return;
    Targets.Clear();
    for (int x = providedInfo.ReachableStartX; x <= providedInfo.ReachableEndX; ++x)
    {
        for (int y = providedInfo.ReachableStartY; y <= providedInfo.ReachableEndY; ++y)
        {
            Tile tile = Main.tile[x, y];
            bool openSpot = tile.wall == (ushort) 0 && !IsSolidGround(tile);
            if (openSpot && CanHitWithCheck(providedInfo.Position, width, height, new Vector2((float) x, (float) y) * 16f, 16, 16))
            {
                bool canPlace = false;
                if (Main.tile[x - 1, y].active || Main.tile[x - 1, y].wall > (ushort) 0)
                    canPlace = true;
                if (Main.tile[x + 1, y].active || Main.tile[x + 1, y].wall > (ushort) 0)
                    canPlace = true;
                if (Main.tile[x, y - 1].active || Main.tile[x, y - 1].wall > (ushort) 0)
                    canPlace = true;
                if (Main.tile[x, y + 1].active || Main.tile[x, y + 1].wall > (ushort) 0)
                    canPlace = true;
                if (IsOpenDoorAnchorFrame(x, y))
                    canPlace = false;
                if (canPlace)
                    Targets.Add(new Tuple<int, int>(x, y));
            }
        }
    }
    SelectNearest(providedInfo, Targets, providedInfo.Mouse, ref focusedX, ref focusedY);
    Targets.Clear();
}
#endregion

#region Smart_Boulders
// A boulder can sit on solid blocks and tables, but not on another boulder
private static bool HoldsBoulder(Tile floor)
{
    bool surface = Main.tileSolid[(int) floor.type] || Main.tileTable[(int) floor.type];
    return floor.active && surface && !Boulders.Contains((int) floor.type);
}

private static void Smart_Boulders(
    SmartCursorUsageInfo providedInfo,
    ref int focusedX,
    ref int focusedY)
{
    if (providedInfo.Item.createTile <= -1 || !Boulders.Contains(providedInfo.Item.createTile) || focusedX != -1 || focusedY != -1)
        return;
    Targets.Clear();
    for (int x = providedInfo.ReachableStartX; x <= providedInfo.ReachableEndX; ++x)
    {
        for (int y = providedInfo.ReachableStartY; y <= providedInfo.ReachableEndY; ++y)
        {
            int left = x - 1;
            Tile floorLeft = Main.tile[left, y + 1];
            Tile floorRight = Main.tile[left + 1, y + 1];
            bool resting = IsSolidGround(floorLeft) || IsSolidGround(floorRight);
            bool canPlace = resting && HoldsBoulder(floorLeft) && HoldsBoulder(floorRight);
            for (int column = left; column <= left + 1; ++column)
            {
                for (int row = y - 1; row <= y; ++row)
                {
                    if (Main.tile[column, row].active)
                        canPlace = false;
                }
            }
            Rectangle rectangle = new Rectangle(left * 16, y * 16 - 16, 32, 32);
            for (int i = 0; i < (int) byte.MaxValue; ++i)
            {
                Player player = Main.player[i];
                if (player.active && !player.dead && player.Hitbox.Intersects(rectangle))
                {
                    canPlace = false;
                    break;
                }
            }
            if (canPlace)
                Targets.Add(new Tuple<int, int>(x, y));
        }
    }
    SelectNearest(providedInfo, Targets, providedInfo.Mouse, ref focusedX, ref focusedY);
    Targets.Clear();
}
#endregion

#region Smart_GrassSeeds
// Nearest exposed dirt (grass, corrupt, hallowed) or mud (jungle, mushroom) to the mouse
private static void Smart_GrassSeeds(
    SmartCursorUsageInfo providedInfo,
    ref int focusedX,
    ref int focusedY)
{
    int grass = providedInfo.Item.createTile;
    int soil;
    if (grass == TileGrass || grass == TileCorruptGrass || grass == TileHallowedGrass)
        soil = TileDirt;
    else if (grass == TileJungleGrass || grass == TileMushroomGrass)
        soil = TileMud;
    else
        return;
    if (providedInfo.Item.type == ItemStaffOfRegrowth || focusedX != -1 || focusedY != -1)
        return;

    float best = -1f;
    for (int x = providedInfo.ReachableStartX; x <= providedInfo.ReachableEndX; ++x)
    {
        for (int y = providedInfo.ReachableStartY; y <= providedInfo.ReachableEndY; ++y)
        {
            Tile tile = Main.tile[x, y];
            if (!tile.active || tile.type != soil || !HasOpenNeighbor(x, y))
                continue;
            float distance = Vector2.Distance(new Vector2(x, y) * 16f + Vector2.One * 8f, providedInfo.Mouse);
            if (best == -1f || distance < best)
            {
                best = distance;
                focusedX = x;
                focusedY = y;
            }
        }
    }
}

// Grass needs a side open to air
private static bool HasOpenNeighbor(int x, int y)
{
    for (int i = x - 1; i <= x + 1; ++i)
    {
        for (int j = y - 1; j <= y + 1; ++j)
        {
            Tile tile = Main.tile[i, j];
            if (!tile.active || !Main.tileSolid[(int) tile.type])
                return true;
        }
    }
    return false;
}
#endregion

#region Smart_Torch
private static bool HoldsTorchBelow(Tile below)
{
    return IsSolidGround(below) && !Main.tileNoAttach[(int) below.type] && !NotReallySolid.Contains(below.type);
}

// A torch can also lean on a beam or the middle of a tree trunk
private static bool HoldsTorchBeside(Tile side, int sideX, int y)
{
    if (!side.active)
        return false;
    if (HoldsTorchBelow(side) || IsBeam.Contains(side.type))
        return true;
    bool trunkHere = IsTreeType(side.type);
    return trunkHere && IsTreeType(Main.tile[sideX, y - 1].type) && IsTreeType(Main.tile[sideX, y + 1].type);
}

private static void Smart_Torch(
    SmartCursorUsageInfo providedInfo,
    ref int focusedX,
    ref int focusedY)
{
    int reachableStartX = providedInfo.ReachableStartX;
    int reachableStartY = providedInfo.ReachableStartY;
    int reachableEndX = providedInfo.ReachableEndX;
    int reachableEndY = providedInfo.ReachableEndY;
    if (providedInfo.Item.createTile != TileTorch || focusedX != -1 || focusedY != -1)
        return;
    Targets.Clear();
    bool needsDry = providedInfo.Item.type != ItemCursedTorch;
    for (int x = reachableStartX; x <= reachableEndX; ++x)
    {
        for (int y = reachableStartY; y <= reachableEndY; ++y)
        {
            Tile here = Main.tile[x, y];
            Tile left = Main.tile[x - 1, y];
            Tile right = Main.tile[x + 1, y];
            Tile below = Main.tile[x, y + 1];
            if (CanPlaceOverKeepingHerbs(here))
            {
                bool torchNearby = false;
                for (int column = x - TorchSpacing; column <= x + TorchSpacing; ++column)
                {
                    for (int row = y - TorchSpacing; row <= y + TorchSpacing; ++row)
                    {
                        if (Main.tile[column, row] != null && Main.tile[column, row].type == TileTorch)
                        {
                            torchNearby = true;
                            break;
                        }
                    }
                    if (torchNearby)
                        break;
                }
                bool dryEnough = !needsDry || here.liquid <= (byte) 0;
                if (!torchNearby && dryEnough && here.type != TileTorch
                    && (HoldsTorchBeside(left, x - 1, y) || HoldsTorchBeside(right, x + 1, y) || HoldsTorchBelow(below)))
                    Targets.Add(new Tuple<int, int>(x, y));
            }
        }
    }
    SelectNearest(providedInfo, Targets, providedInfo.Mouse, ref focusedX, ref focusedY);
    Targets.Clear();
}
#endregion

#region Smart_BlocksFilling
private static void Smart_BlocksFilling(
    SmartCursorUsageInfo providedInfo,
    ref int focusedX,
    ref int focusedY)
{
    if (!ModPlayer.SmartBlocksEnabled)
        return;
    if (providedInfo.Item.type < 0)
        return;
    int reachableStartX = providedInfo.ReachableStartX;
    int reachableStartY = providedInfo.ReachableStartY;
    int reachableEndX = providedInfo.ReachableEndX;
    int reachableEndY = providedInfo.ReachableEndY;
    int screenTargetX = providedInfo.ScreenTargetX;
    int screenTargetY = providedInfo.ScreenTargetY;
    if (!CanFillWith(providedInfo.Item) || focusedX != -1 || focusedY != -1)
        return;

    Targets.Clear();
    bool skip = false;
    if (Main.tile[screenTargetX, screenTargetY].active)
        skip = true;
    if (!InTileBounds(screenTargetX, screenTargetY, reachableStartX, reachableStartY, reachableEndX, reachableEndY))
        skip = true;
    if (!skip)
    {
        for (int x = reachableStartX; x <= reachableEndX; ++x)
        {
            for (int y = reachableStartY; y <= reachableEndY; ++y)
            {
                Tile tile = Main.tile[x, y];
                if (CanPlaceOver(tile))
                {
                    if (CountSolidSides(x, y) >= 2)
                        Targets.Add(new Tuple<int, int>(x, y));
                }
            }
        }
    }
    if (Targets.Count > 0)
    {
        float bestLength = -1f;
        float bestColumnDistance = float.PositiveInfinity;
        Tuple<int, int> target = Targets[0];
        for (int i = 0; i < Targets.Count; ++i)
        {
            if (EmptyTile(Targets[i].Item1, Targets[i].Item2, true))
            {
                Vector2 offset = new Vector2((float) Targets[i].Item1, (float) Targets[i].Item2) * 16f + Vector2.One * 8f - providedInfo.Mouse;
                bool better = false;
                float columnDistance = Math.Abs(offset.X);
                float length = offset.Length();
                if ((double) columnDistance < (double) bestColumnDistance)
                    better = true;
                if ((double) columnDistance == (double) bestColumnDistance && ((double) bestLength == -1.0 || (double) length < (double) bestLength))
                    better = true;
                if (better)
                {
                    bestLength = length;
                    bestColumnDistance = columnDistance;
                    target = Targets[i];
                }
            }
        }
        if (InTileBounds(target.Item1, target.Item2, reachableStartX, reachableStartY, reachableEndX, reachableEndY) && (double) bestLength != -1.0)
        {
            focusedX = target.Item1;
            focusedY = target.Item2;
        }
    }
    Targets.Clear();
}
#endregion

#region Smart_BlocksLines
private static void Smart_BlocksLines(
    SmartCursorUsageInfo providedInfo,
    ref int focusedX,
    ref int focusedY)
{
    if (providedInfo.Item.type < 0 || !ModPlayer.SmartBlocksEnabled || !CanFillWith(providedInfo.Item) || focusedX != -1 || focusedY != -1)
        return;
    Targets.Clear();
    bool skip = false;
    if (Main.tile[providedInfo.ScreenTargetX, providedInfo.ScreenTargetY].active)
        skip = true;
    if (!InTileBounds(providedInfo.ScreenTargetX, providedInfo.ScreenTargetY, providedInfo.ReachableStartX, providedInfo.ReachableStartY,
        providedInfo.ReachableEndX, providedInfo.ReachableEndY))
        skip = true;
    if (!skip)
    {
        for (int x = providedInfo.ReachableStartX; x <= providedInfo.ReachableEndX; ++x)
        {
            for (int y = providedInfo.ReachableStartY; y <= providedInfo.ReachableEndY; ++y)
            {
                Tile tile = Main.tile[x, y];
                if (CanPlaceOver(tile))
                {
                    if (CountSolidSides(x, y) > 0)
                        Targets.Add(new Tuple<int, int>(x, y));
                }
            }
        }
    }
    RemoveOccupied(Targets, false);
    SelectNearest(providedInfo, Targets, providedInfo.Mouse, ref focusedX, ref focusedY);
    Targets.Clear();
}
#endregion

#region Smart_Acorns
private static void Smart_Acorns(
    SmartCursorUsageInfo providedInfo,
    ref int focusedX,
    ref int focusedY)
{
    if (providedInfo.Item.type != ItemAcorn || focusedX != -1 || focusedY != -1 || providedInfo.ReachableStartY <= 20)
        return;
    Targets.Clear();
    for (int x = providedInfo.ReachableStartX; x <= providedInfo.ReachableEndX; ++x)
    {
        for (int y = providedInfo.ReachableStartY; y <= providedInfo.ReachableEndY; ++y)
        {
            Tile here = Main.tile[x, y];
            Tile above = Main.tile[x, y - 1];
            Tile below = Main.tile[x, y + 1];
            Tile left = Main.tile[x - 1, y];
            Tile right = Main.tile[x + 1, y];
            Tile left2 = Main.tile[x - 2, y];
            Tile right2 = Main.tile[x + 2, y];
            Tile left3 = Main.tile[x - 3, y];
            Tile right3 = Main.tile[x + 3, y];
            bool clear = CanPlaceOver(here) && CanPlaceOver(above);
            bool saplingNear = IsSapling(left) || IsSapling(right) || IsSapling(left2) || IsSapling(right2)
                || IsSapling(left3) || IsSapling(right3);
            if (clear && !saplingNear && below.active && SolidTile2(below))
            {
                // jungle grass (60) does not need to be dry
                int soil = below.type;
                bool dry = left.liquid == (byte) 0 && here.liquid == (byte) 0 && right.liquid == (byte) 0;
                if ((soil == TileJungleGrass || AcornSoils.Contains(soil) && dry) && EmptyTileCheck(x - 2, x + 2, y - 20, y))
                    Targets.Add(new Tuple<int, int>(x, y));
            }
        }
    }
    // keep only spots with soil below on at least one side
    for (int i = Targets.Count - 1; i >= 0; --i)
    {
        bool hasSoil = false;
        for (int side = -1; side < 2; side += 2)
        {
            Tile tile = Main.tile[Targets[i].Item1 + side, Targets[i].Item2 + 1];
            if (tile.active && (tile.type == TileJungleGrass || AcornSoils.Contains(tile.type)))
                hasSoil = true;
        }
        if (!hasSoil)
            Targets.RemoveAt(i);
    }
    SelectNearest(providedInfo, Targets, providedInfo.Mouse, ref focusedX, ref focusedY);
    Targets.Clear();
}
#endregion

#region Smart_AlchemySeeds
private static void Smart_AlchemySeeds(
    SmartCursorUsageInfo providedInfo,
    ref int focusedX,
    ref int focusedY)
{
    if (providedInfo.Item.createTile != TileHerbSprout || focusedX != -1 || focusedY != -1)
        return;
    int placeStyle = providedInfo.Item.placeStyle;
    Targets.Clear();
    for (int x = providedInfo.ReachableStartX; x <= providedInfo.ReachableEndX; ++x)
    {
        for (int y = providedInfo.ReachableStartY; y <= providedInfo.ReachableEndY; ++y)
        {
            Tile here = Main.tile[x, y];
            Tile below = Main.tile[x, y + 1];
            bool canPlant = CanPlaceOverKeepingHerbs(here) || IsHarvestableHerbWithSeed((int) here.type, (int) here.frameX / 18);
            if (canPlant)
            {
                switch (placeStyle)
                {
                    case HerbDaybloom:
                        if (below.type != TileClayPot && below.type != TileGrass && below.type != TileHallowedGrass || here.liquid > (byte) 0)
                            continue;
                        break;
                    case HerbMoonglow:
                        if (below.type != TileClayPot && below.type != TileJungleGrass || here.liquid > (byte) 0)
                            continue;
                        break;
                    case HerbBlinkroot:
                        if (below.type != TileClayPot && below.type != TileDirt && below.type != TileMud || here.liquid > (byte) 0)
                            continue;
                        break;
                    case HerbDeathweed:
                        if (below.type != TileClayPot && below.type != TileCorruptGrass && below.type != TileEbonstone || here.liquid > (byte) 0)
                            continue;
                        break;
                    case HerbWaterleaf:
                        if (below.type != TileClayPot && below.type != TileSand && below.type != TilePearlsand || here.liquid > (byte) 0 && here.lava)
                            continue;
                        break;
                    case HerbFireblossom:
                        if (below.type != TileClayPot && below.type != TileAsh || here.liquid > (byte) 0 && !here.lava)
                            continue;
                        break;
                }
                Targets.Add(new Tuple<int, int>(x, y));
            }
        }
    }
    SelectNearest(providedInfo, Targets, providedInfo.Mouse, ref focusedX, ref focusedY);
    Targets.Clear();
}
#endregion

#region Smart_ClayPots
private static void Smart_ClayPots(
    SmartCursorUsageInfo providedInfo,
    ref int focusedX,
    ref int focusedY)
{
    if (providedInfo.Item.createTile != TileClayPot || focusedX != -1 || focusedY != -1)
        return;
    Targets.Clear();
    for (int x = providedInfo.ReachableStartX; x <= providedInfo.ReachableEndX; ++x)
    {
        for (int y = providedInfo.ReachableStartY; y <= providedInfo.ReachableEndY; ++y)
        {
            Tile here = Main.tile[x, y];
            Tile below = Main.tile[x, y + 1];
            bool surface = Main.tileSolid[(int) below.type] || Main.tileTable[(int) below.type];
            if (CanPlaceOver(here) && below.active && surface)
                Targets.Add(new Tuple<int, int>(x, y));
        }
    }
    RemoveOccupied(Targets, true);
    SelectNearest(providedInfo, Targets, providedInfo.Mouse, ref focusedX, ref focusedY);
    Targets.Clear();
}
#endregion
