// Wrench, wire cutter, bucket, Staff of Regrowth, doors and storage

#region Smart_Wrench
private static void Smart_Wrench(
    SmartCursorUsageInfo providedInfo,
    ref int focusedX,
    ref int focusedY)
{
    if (providedInfo.Item.type != ItemWrench || focusedX != -1 || focusedY != -1)
        return;
    Targets.Clear();
    bool onWire = false;
    if (Main.tile[providedInfo.ScreenTargetX, providedInfo.ScreenTargetY].wire)
        onWire = true;
    if (!onWire)
    {
        for (int x = providedInfo.ReachableStartX; x <= providedInfo.ReachableEndX; ++x)
        {
            for (int y = providedInfo.ReachableStartY; y <= providedInfo.ReachableEndY; ++y)
            {
                Tile tile = Main.tile[x, y];
                if (tile.wire)
                {
                    if (!Main.tile[x - 1, y].wire)
                        Targets.Add(new Tuple<int, int>(x - 1, y));
                    if (!Main.tile[x + 1, y].wire)
                        Targets.Add(new Tuple<int, int>(x + 1, y));
                    if (!Main.tile[x, y - 1].wire)
                        Targets.Add(new Tuple<int, int>(x, y - 1));
                    if (!Main.tile[x, y + 1].wire)
                        Targets.Add(new Tuple<int, int>(x, y + 1));
                }
            }
        }
    }
    SelectNearest(providedInfo, Targets, providedInfo.Mouse, ref focusedX, ref focusedY);
    Targets.Clear();
}
#endregion

#region Smart_WireCutter
private static void Smart_WireCutter(
    SmartCursorUsageInfo providedInfo,
    ref int focusedX,
    ref int focusedY)
{
    if (providedInfo.Item.type != ItemWireCutter || focusedX != -1 || focusedY != -1)
        return;
    Targets.Clear();
    for (int x = providedInfo.ReachableStartX; x <= providedInfo.ReachableEndX; ++x)
    {
        for (int y = providedInfo.ReachableStartY; y <= providedInfo.ReachableEndY; ++y)
        {
            Tile tile = Main.tile[x, y];
            if (tile.wire)
                Targets.Add(new Tuple<int, int>(x, y));
        }
    }
    SelectNearest(providedInfo, Targets, providedInfo.Mouse, ref focusedX, ref focusedY);
    Targets.Clear();
}
#endregion

#region Smart_Doors
// Target the door or storage tile in reach nearest the mouse, unless holding a placeable block
private static void Smart_Doors(
    SmartCursorUsageInfo providedInfo,
    ref int focusedX,
    ref int focusedY)
{
    if (providedInfo.Item.createTile > -1 || focusedX != -1 || focusedY != -1)
        return;
    float best = -1f;
    for (int x = providedInfo.ReachableStartX; x <= providedInfo.ReachableEndX; ++x)
    {
        for (int y = providedInfo.ReachableStartY; y <= providedInfo.ReachableEndY; ++y)
        {
            Tile tile = Main.tile[x, y];
            if (tile == null || !tile.active || !IsOutlined(tile.type))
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
#endregion

#region Smart_EmptyBuckets
private static void Smart_EmptyBuckets(
    SmartCursorUsageInfo providedInfo,
    ref int focusedX,
    ref int focusedY)
{
    if (providedInfo.Item.type != ItemEmptyBucket || focusedX != -1 || focusedY != -1)
        return;
    Targets.Clear();
    for (int x = providedInfo.ReachableStartX; x <= providedInfo.ReachableEndX; ++x)
    {
        for (int y = providedInfo.ReachableStartY; y <= providedInfo.ReachableEndY; ++y)
        {
            Tile tile = Main.tile[x, y];
            if (tile.liquid > (byte) 0)
            {
                int liquid = 0;
                for (int column = x - 1; column <= x + 1; ++column)
                {
                    for (int row = y - 1; row <= y + 1; ++row)
                    {
                        liquid += (int) Main.tile[column, row].liquid;
                    }
                }
                if (liquid > MinBucketLiquid)
                    Targets.Add(new Tuple<int, int>(x, y));
            }
        }
    }
    SelectNearest(providedInfo, Targets, providedInfo.Mouse, ref focusedX, ref focusedY);
    Targets.Clear();
}
#endregion

#region Smart_StaffOfRegrowth
// Grass needs one of the eight tiles around it to be empty
private static bool HasEmptyNeighbor(int x, int y)
{
    for (int i = x - 1; i <= x + 1; ++i)
    {
        for (int j = y - 1; j <= y + 1; ++j)
        {
            if (!Main.tile[i, j].active)
                return true;
        }
    }
    return false;
}

private static void Smart_StaffOfRegrowth(
    SmartCursorUsageInfo providedInfo,
    ref int focusedX,
    ref int focusedY)
{
    if (providedInfo.Item.type != ItemStaffOfRegrowth || focusedX != -1 || focusedY != -1)
        return;
    Targets.Clear();
    for (int x = providedInfo.ReachableStartX; x <= providedInfo.ReachableEndX; ++x)
    {
        for (int y = providedInfo.ReachableStartY; y <= providedInfo.ReachableEndY; ++y)
        {
            Tile tile = Main.tile[x, y];
            if (tile.active && tile.type == TileDirt && HasEmptyNeighbor(x, y))
                Targets.Add(new Tuple<int, int>(x, y));
        }
    }
    SelectNearest(providedInfo, Targets, providedInfo.Mouse, ref focusedX, ref focusedY);
    Targets.Clear();
}
#endregion
