#region Clamp
public static T Clamp<T>(T value, T min, T max) where T : IComparable<T>
{
    if (value.CompareTo(max) > 0)
        return max;
    return value.CompareTo(min) < 0 ? min : value;
}
#endregion

#region ToTileCoordinates
public static Point ToTileCoordinates(Vector2 worldPosition)
{
    return new Point((int)worldPosition.X >> 4, (int)worldPosition.Y >> 4);
}
#endregion

#region Swap
public static void Swap<T>(ref T first, ref T second)
{
    T held = first;
    first = second;
    second = held;
}
#endregion

#region InTileBounds
public static bool InTileBounds(int x, int y, int minX, int minY, int maxX, int maxY)
{
    return x >= minX && x <= maxX && y >= minY && y <= maxY;
}
#endregion

#region EmptyTile
// True if nothing is in the way: no player or NPC, and no tile unless ignoreTiles
public static bool EmptyTile(int i, int j, bool ignoreTiles = false)
{
    Rectangle area = new Rectangle(i * 16, j * 16, 16, 16);
    if (Main.tile[i, j].active && !ignoreTiles)
        return false;
    for (int index = 0; index < (int) byte.MaxValue; ++index)
    {
        Player player = Main.player[index];
        bool present = player.active && !player.dead && !player.ghost;
        if (present && Overlaps(area, player.position, player.width, player.height))
            return false;
    }
    for (int index = 0; index < Main.npc.Length; ++index)
    {
        NPC npc = Main.npc[index];
        if (npc.active && Overlaps(area, npc.position, npc.width, npc.height))
            return false;
    }
    return true;
}

private static bool Overlaps(Rectangle area, Vector2 position, int width, int height)
{
    return area.Intersects(new Rectangle((int) position.X, (int) position.Y, width, height));
}
#endregion

#region InWorld
public static bool InWorld(int x, int y, int fluff = 0)
{
    return x >= fluff && x < Main.maxTilesX - fluff && y >= fluff && y < Main.maxTilesY - fluff;
}
#endregion

#region IsTreeType
public static bool IsTreeType(int type)
{
    return type == TileTree;
}
#endregion

#region IsOpenDoorAnchorFrame
public static bool IsOpenDoorAnchorFrame(int x, int y)
{
    Tile tile = Main.tile[x, y];
    if (!tile.active || tile.type != TileOpenDoor)
        return false;
    int column = (int)tile.frameX % 72;
    return column < 18 || column >= 54;
}
#endregion

#region IsHarvestableHerbWithSeed
public static bool IsHarvestableHerbWithSeed(int type, int style)
{
    if (type == TileHerbSprout || type != TileHerbBloomed && type != TileHerbGrown)
        return false;
    bool harvestable = false;
    if (type == TileHerbBloomed)
        harvestable = true;
    if (style == HerbDaybloom && Main.dayTime)
        harvestable = true;
    if (style == HerbMoonglow && !Main.dayTime)
        harvestable = true;
    if (style == HerbDeathweed && !Main.dayTime && (Main.bloodMoon || Main.moonPhase == 0))
        harvestable = true;
    if (style == HerbWaterleaf)
        harvestable = true;
    if (style == HerbFireblossom && Main.dayTime && Main.time > FireblossomTime)
        harvestable = true;
    return harvestable;
}
#endregion

#region EmptyTileCheck
// True if the area holds nothing but saplings and small plants (room for an acorn)
public static bool EmptyTileCheck(int startX, int endX, int startY, int endY)
{
    if (startX < 0 || endX >= Main.maxTilesX || startY < 0 || endY >= Main.maxTilesY)
        return false;
    for (int x = startX; x <= endX; ++x)
    {
        for (int y = startY; y <= endY; ++y)
        {
            Tile tile = Main.tile[x, y];
            if (tile.active && !CommonSapling.Contains(tile.type) && !SmallPlants.Contains(tile.type))
                return false;
        }
    }
    return true;
}
#endregion

#region CanKillTile
// Trunk pieces with these frames are side roots or branches, which can lose what is below
private static bool TrunkNeedsSupport(Tile trunk)
{
    bool leftRoot = trunk.frameX == (short) 66 && trunk.frameY >= (short) 0 && trunk.frameY <= (short) 44;
    bool rightRoot = trunk.frameX == (short) 88 && trunk.frameY >= (short) 66 && trunk.frameY <= (short) 110;
    return !leftRoot && !rightRoot && trunk.frameY < (short) 198;
}

public static bool CanKillTile(int i, int j)
{
    if (i < 0 || j < 0 || i >= Main.maxTilesX || j >= Main.maxTilesY)
        return false;
    Tile target = Main.tile[i, j];
    Tile above = (Tile) null;
    if (target == null || !target.active)
        return false;
    if (j >= 1)
        above = Main.tile[i, j - 1];
    if (above != null && above.active)
    {
        int aboveType = above.type;
        if (IsATreeTrunk.Contains(aboveType) && target.type != aboveType && TrunkNeedsSupport(above))
            return false;
        switch (aboveType)
        {
            case TileChest:
            case TileDemonAltar:
            case TileMushroomStalk:
            case TileHellforge:
            case TileDrawer:
                if (target.type != aboveType)
                    return false;
                break;
            case TileCactus:
                if (target.type != aboveType)
                {
                    switch ((int) above.frameX / 18)  // cactus sprite column: these pieces would be left floating
                    {
                        case 0:
                        case 1:
                        case 4:
                        case 5:
                            return false;
                    }
                }
                else
                    break;
                break;
        }
    }
    if (Boulders.Contains(target.type) && CheckBoulderChest(i, j))
        return false;
    switch (target.type)
    {
        case TileChest:
            if (!CanDestroyChest(i - (int) target.frameX / 18 % 2, j - (int) target.frameY / 18))
                return false;
            break;
        case TileDrawer:
            if (!CanDestroyChest(i - (int) target.frameX / 18 % 3, j - (int) target.frameY / 18))
                return false;
            break;
    }
    return true;
}

#endregion

#region CheckBoulderChest
public static bool CheckBoulderChest(int i, int j)
{
    int offset = (int) Main.tile[i, j].frameX / 18 * -1;
    if (offset < -1)
        offset += 2;
    int leftX = offset + i;
    int frameY = (int) Main.tile[i, j].frameY;
    while (frameY >= 36)
        frameY -= 36;
    int topY = j - frameY / 18;
    return IsAContainer(Main.tile[leftX, topY - 1]) || IsAContainer(Main.tile[leftX + 1, topY - 1]);
}
#endregion

#region IsAContainer
public static bool IsAContainer(Tile tile)
{
    return BasicDresser.Contains(tile.type) || BasicChest.Contains(tile.type) || BasicChestFake.Contains(tile.type);
}
#endregion

#region SolidTile2
public static bool SolidTile2(Tile testTile)
{
    try
    {
        if (testTile == null)
            return true;
        if (testTile.active)
        {
            if (Main.tileSolid[(int) testTile.type])
            {
                return true;
            }
        }
    }
    catch
    {
    }
    return false;
}
#endregion

#region NotDoorStand
public static bool NotDoorStand(int x, int y)
{
    if (Main.tile[x, y] == null || !Main.tile[x, y].active || Main.tile[x, y].type != TileOpenDoor)
        return true;
    return Main.tile[x, y].frameX >= (short)18 && Main.tile[x, y].frameX < (short)54;
}
#endregion

#region CanDestroyChest
public static bool CanDestroyChest(int x, int y)
{
    for (int i = 0; i < Main.chest.Length; ++i)
    {
        Chest chest = Main.chest[i];
        if (chest != null && chest.x == x && chest.y == y)
        {
            for (int slot = 0; slot < 40; ++slot)
            {
                if (chest.item[slot] != null && chest.item[slot].type > 0 && chest.item[slot].stack > 0)
                    return false;
            }
            return true;
        }
    }
    return true;
}
#endregion

#region IsHoveringOverAnInteractibleTileThatBlocksSmartCursor
private static bool IsHoveringOverAnInteractibleTileThatBlocksSmartCursor(
    SmartCursorUsageInfo providedInfo)
{
    Tile tile = Main.tile[providedInfo.ScreenTargetX, providedInfo.ScreenTargetY];
    return tile.active && InteractibleTiles.Contains(tile.type);
}
#endregion
