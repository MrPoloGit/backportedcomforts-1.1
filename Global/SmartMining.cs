// Pickaxe, axe and hammer targeting

#region Smart_ForceCursorToAnyMinableThing
private static void Smart_ForceCursorToAnyMinableThing(
    SmartCursorUsageInfo providedInfo,
    ref int focusedX,
    ref int focusedY)
{
    int reachableStartX = providedInfo.ReachableStartX;
    int reachableStartY = providedInfo.ReachableStartY;
    int reachableEndX = providedInfo.ReachableEndX;
    int reachableEndY = providedInfo.ReachableEndY;
    Vector2 mouse = providedInfo.Mouse;
    Item item = providedInfo.Item;
    if (focusedX != -1 || focusedY != -1)
        return;
    Point tileCoordinates = ToTileCoordinates(mouse);
    int x = tileCoordinates.X;
    int y = tileCoordinates.Y;
    if (!InTileBounds(x, y, reachableStartX, reachableStartY, reachableEndX, reachableEndY))
        return;
    Tile tile = Main.tile[x, y];
    bool canBreak = tile.active && CanKillTile(x, y) && (!Main.tileSolid[(int) tile.type] || Main.tileSolidTop[(int) tile.type]);
    if (canBreak && Main.tileAxe[(int) tile.type] && item.axe < 1)
        canBreak = false;
    if (canBreak && Main.tileHammer[(int) tile.type] && item.hammer < 1)
        canBreak = false;
    if (canBreak && !Main.tileHammer[(int) tile.type] && !Main.tileAxe[(int) tile.type] && item.pick < 1)
        canBreak = false;
    if (!canBreak)
        return;
    focusedX = x;
    focusedY = y;
}
#endregion

#region Smart_Pickaxe_MineShinies
private static void Smart_Pickaxe_MineShinies(
    SmartCursorUsageInfo providedInfo,
    ref int focusedX,
    ref int focusedY)
{
    int reachableStartX = providedInfo.ReachableStartX;
    int reachableStartY = providedInfo.ReachableStartY;
    int reachableEndX = providedInfo.ReachableEndX;
    int reachableEndY = providedInfo.ReachableEndY;
    Item item = providedInfo.Item;
    Vector2 mouse = providedInfo.Mouse;
    if (item.pick <= 0 || focusedX != -1 || focusedY != -1)
        return;
    Targets.Clear();
    int highestPriority = 0;
    for (int x = reachableStartX; x <= reachableEndX; ++x)
    {
        for (int y = reachableStartY; y <= reachableEndY; ++y)
        {
            Tile tile = Main.tile[x, y];
            if (tile.active)
            {
                int priority = GetPickaxePriorityOverride((int) tile.type);
                if (priority > 0)
                {
                    if (highestPriority < priority)
                        highestPriority = priority;
                    Targets.Add(new Tuple<int, int>(x, y));
                }
            }
        }
    }
    Targets2.Clear();
    foreach (Tuple<int, int> candidate in Targets)
    {
        Tile tile = Main.tile[candidate.Item1, candidate.Item2];
        if (GetPickaxePriorityOverride((int) tile.type) < highestPriority)
            Targets2.Add(candidate);
    }
    foreach (Tuple<int, int> candidate in Targets2)
        Targets.Remove(candidate);
    SelectNearest(providedInfo, Targets, mouse, ref focusedX, ref focusedY);
    Targets.Clear();
}
#endregion

#region Smart_Pickaxe_MineSolids
private static void Smart_Pickaxe_MineSolids(
    Player player,
    SmartCursorUsageInfo providedInfo,
    List<Tuple<int, int>> GrappleTargets,
    ref int focusedX,
    ref int focusedY)
{
    int width = player.width;
    int height = player.height;
    Vector2 center = player.Center;
    Vector2 position = player.position;
    float gravDir = player.gravDir;
    if (providedInfo.Item.pick <= 0 || focusedX != -1 || focusedY != -1)
        return;
    Vector2 toMouse = providedInfo.Mouse - center;
    int directionX = Math.Sign(toMouse.X);
    int directionY = Math.Sign(toMouse.Y);
    if ((double) Math.Abs(toMouse.X) > (double) Math.Abs(toMouse.Y) * 3.0)
    {
        directionY = 0;
        providedInfo.Mouse.Y = center.Y;
    }
    if ((double) Math.Abs(toMouse.Y) > (double) Math.Abs(toMouse.X) * 3.0)
    {
        directionX = 0;
        providedInfo.Mouse.X = center.X;
    }
    Points.Clear();
    Endpoints.Clear();
    int rowStep = 1;
    if (directionY == -1 && directionX != 0)
        rowStep = -1;
    int bodyColumn = (int) (((double) position.X + (double) (width / 2) + (double) ((width / 2 - 1) * directionX)) / 16.0);
    int bodyRow = (int) (((double) position.Y + 0.1) / 16.0);
    if (rowStep == -1)
        bodyRow = (int) (((double) position.Y + (double) height - 1.0) / 16.0);
    int tilesWide = width / 16 + (width % 16 == 0 ? 0 : 1);
    int tilesTall = height / 16 + (height % 16 == 0 ? 0 : 1);
    if (directionX != 0)
    {
        for (int i = 0; i < tilesTall; ++i)
        {
            if (Main.tile[bodyColumn, bodyRow + i * rowStep] != null)
                Points.Add(new Tuple<int, int>(bodyColumn, bodyRow + i * rowStep));
        }
    }
    if (directionY != 0)
    {
        for (int i = 0; i < tilesWide; ++i)
        {
            if (Main.tile[(int) ((double) position.X / 16.0) + i, bodyRow] != null)
                Points.Add(new Tuple<int, int>((int) ((double) position.X / 16.0) + i, bodyRow));
        }
    }
    int x = (int) (((double) providedInfo.Mouse.X + (double) ((width / 2 - 1) * directionX)) / 16.0);
    int y = (int) (((double) providedInfo.Mouse.Y + 0.1 - (double) (height / 2 + 1)) / 16.0);
    if (rowStep == -1)
        y = (int) (((double) providedInfo.Mouse.Y + (double) (height / 2) - 1.0) / 16.0);
    if ((double) gravDir == -1.0 && directionY == 0)
        ++y;
    if (y < 10)
        y = 10;
    if (y > Main.maxTilesY - 10)
        y = Main.maxTilesY - 10;
    int endWide = width / 16 + (width % 16 == 0 ? 0 : 1);
    int endTall = height / 16 + (height % 16 == 0 ? 0 : 1);
    if (InWorld(x, y, 40))
    {
        if (directionX != 0)
        {
            for (int i = 0; i < endTall; ++i)
            {
                if (Main.tile[x, y + i * rowStep] != null)
                    Endpoints.Add(new Tuple<int, int>(x, y + i * rowStep));
            }
        }
        if (directionY != 0)
        {
            for (int i = 0; i < endWide; ++i)
            {
                if (Main.tile[(int) (((double) providedInfo.Mouse.X - (double) (width / 2)) / 16.0) + i, y] != null)
                    Endpoints.Add(new Tuple<int, int>((int) (((double) providedInfo.Mouse.X - (double) (width / 2)) / 16.0) + i, y));
            }
        }
    }
    Targets.Clear();
    while (Points.Count > 0 && Endpoints.Count > 0)
    {
        Tuple<int, int> point = Points[0];
        Tuple<int, int> endpoint = Endpoints[0];
        Tuple<int, int> hit;
        if (!TupleHitLine(point.Item1, point.Item2, endpoint.Item1, endpoint.Item2, directionX * (int) gravDir, -directionY * (int) gravDir,
            GrappleTargets, out hit))
        {
            Points.Remove(point);
            Endpoints.Remove(endpoint);
        }
        else
        {
            if (hit.Item1 != endpoint.Item1 || hit.Item2 != endpoint.Item2)
                Targets.Add(hit);
            Tile tile = Main.tile[hit.Item1, hit.Item2];
            if ( tile.active && Main.tileSolid[(int) tile.type] && !Main.tileSolidTop[(int) tile.type] && !GrappleTargets.Contains(hit))
                Targets.Add(hit);
            Points.Remove(point);
            Endpoints.Remove(endpoint);
        }
    }
    ToRemove.Clear();
    for (int i = 0; i < Targets.Count; ++i)
    {
        if (!CanKillTile(Targets[i].Item1, Targets[i].Item2))
            ToRemove.Add(Targets[i]);
    }
    for (int i = 0; i < ToRemove.Count; ++i)
        Targets.Remove(ToRemove[i]);
    ToRemove.Clear();
    SelectNearest(providedInfo, Targets, center, ref focusedX, ref focusedY);
    Points.Clear();
    Endpoints.Clear();
    Targets.Clear();
}
#endregion

#region Smart_Axe
// Move y down to the lowest reachable tile of this trunk, so the cut takes all of it
private static void WalkToBase(SmartCursorUsageInfo providedInfo, int trunkType, int x, ref int y)
{
    while (Main.tile[x, y].active && Main.tile[x, y].type == trunkType)
    {
        bool trunkBelow = Main.tile[x, y + 1].type == trunkType;
        if (!trunkBelow || !InTileBounds(x, y + 1, providedInfo.ReachableStartX, providedInfo.ReachableStartY,
            providedInfo.ReachableEndX, providedInfo.ReachableEndY))
            break;
        ++y;
    }
}

private static void Smart_Axe(
    SmartCursorUsageInfo providedInfo,
    ref int focusedX,
    ref int focusedY)
{
    int reachableStartX = providedInfo.ReachableStartX;
    int reachableStartY = providedInfo.ReachableStartY;
    int reachableEndX = providedInfo.ReachableEndX;
    int reachableEndY = providedInfo.ReachableEndY;
    if (providedInfo.Item.axe <= 0 || focusedX != -1 || focusedY != -1)
        return;
    float bestDistance = -1f;
    for (int column = reachableStartX; column <= reachableEndX; ++column)
    {
        for (int row = reachableStartY; row <= reachableEndY; ++row)
        {
            if (Main.tile[column, row].active)
            {
                Tile tile = Main.tile[column, row];
                if (Main.tileAxe[(int)tile.type])
                {
                    int x = column;
                    int y = row;
                    int treeType = (int)tile.type;
                    if (IsTreeType(treeType))
                    {
                        if (InTileBounds(x + 1, y, reachableStartX, reachableStartY, reachableEndX, reachableEndY))
                        {
                            if (Main.tile[x, y].frameY >= (short) 198 && Main.tile[x, y].frameX == (short) 44)
                                ++x;
                            if (Main.tile[x, y].frameX == (short) 66 && Main.tile[x, y].frameY <= (short) 44)
                                ++x;
                            if (Main.tile[x, y].frameX == (short) 44 && Main.tile[x, y].frameY >= (short) 132 && Main.tile[x, y].frameY <= (short) 176)
                                ++x;
                        }
                        if (InTileBounds(x - 1, y, reachableStartX, reachableStartY, reachableEndX, reachableEndY))
                        {
                            if (Main.tile[x, y].frameY >= (short) 198 && Main.tile[x, y].frameX == (short) 66)
                                --x;
                            if (Main.tile[x, y].frameX == (short) 88 && Main.tile[x, y].frameY >= (short) 66 && Main.tile[x, y].frameY <= (short) 110)
                                --x;
                            if (Main.tile[x, y].frameX == (short) 22 && Main.tile[x, y].frameY >= (short) 132 && Main.tile[x, y].frameY <= (short) 176)
                                --x;
                        }
                        WalkToBase(providedInfo, treeType, x, ref y);
                    }
                    if (tile.type == TileCactus)
                    {
                        if (InTileBounds(x + 1, y, reachableStartX, reachableStartY, reachableEndX, reachableEndY))
                        {
                            if (Main.tile[x, y].frameX == (short) 54)
                                ++x;
                            if (Main.tile[x, y].frameX == (short) 108 && Main.tile[x, y].frameY == (short) 36)
                                ++x;
                        }
                        if (InTileBounds(x - 1, y, reachableStartX, reachableStartY, reachableEndX, reachableEndY))
                        {
                            if (Main.tile[x, y].frameX == (short) 36)
                                --x;
                            if (Main.tile[x, y].frameX == (short) 108 && Main.tile[x, y].frameY == (short) 18)
                                --x;
                        }
                        WalkToBase(providedInfo, TileCactus, x, ref y);
                    }
                    if (tile.type == TileMushroomStalk)
                    {
                        WalkToBase(providedInfo, TileMushroomStalk, x, ref y);
                    }
                    float distance = Vector2.Distance(new Vector2((float) x, (float) y) * 16f + Vector2.One * 8f, providedInfo.Mouse);
                    if ((double) bestDistance == -1.0 || (double) distance < (double) bestDistance)
                    {
                        bestDistance = distance;
                        focusedX = x;
                        focusedY = y;
                    }
                }
            }
        }
    }
}
#endregion

#region Smart_Hammers
private static void Smart_Hammers(
    SmartCursorUsageInfo providedInfo,
    ref int focusedX,
    ref int focusedY)
{
    int width = providedInfo.Player.width;
    int height = providedInfo.Player.height;
    if (providedInfo.Item.hammer > 0 && focusedX == -1 && focusedY == -1)
    {
        Vector2 toMouse = providedInfo.Mouse - providedInfo.Center;
        int directionX = Math.Sign(toMouse.X);
        int directionY = Math.Sign(toMouse.Y);
        if ((double)Math.Abs(toMouse.X) > (double)Math.Abs(toMouse.Y) * 3.0)
        {
            directionY = 0;
            providedInfo.Mouse.Y = providedInfo.Center.Y;
        }
        if ((double)Math.Abs(toMouse.Y) > (double)Math.Abs(toMouse.X) * 3.0)
        {
            directionX = 0;
            providedInfo.Mouse.X = providedInfo.Center.X;
        }
        Points.Clear();
        Endpoints.Clear();
        int rowStep = 1;
        if (directionY == -1 && directionX != 0)
            rowStep = -1;
        int bodyColumn = (int) (((double) providedInfo.Position.X + (double) (width / 2) + (double) ((width / 2 - 1) * directionX)) / 16.0);
        int bodyRow = (int) (((double) providedInfo.Position.Y + 0.1) / 16.0);
        if (rowStep == -1)
            bodyRow = (int) (((double) providedInfo.Position.Y + (double) height - 1.0) / 16.0);
        int tilesWide = width / 16 + (width % 16 == 0 ? 0 : 1);
        int tilesTall = height / 16 + (height % 16 == 0 ? 0 : 1);
        if (directionX != 0)
        {
            for (int i = 0; i < tilesTall; ++i)
            {
                if (Main.tile[bodyColumn, bodyRow + i * rowStep] != null)
                    Points.Add(new Tuple<int, int>(bodyColumn, bodyRow + i * rowStep));
            }
        }
        if (directionY != 0)
        {
            for (int i = 0; i < tilesWide; ++i)
            {
                if (Main.tile[(int) ((double) providedInfo.Position.X / 16.0) + i, bodyRow] != null)
                    Points.Add(new Tuple<int, int>((int) ((double) providedInfo.Position.X / 16.0) + i, bodyRow));
            }
        }
        int endColumn = (int) (((double) providedInfo.Mouse.X + (double) ((width / 2 - 1) * directionX)) / 16.0);
        int endRow = (int) (((double) providedInfo.Mouse.Y + 0.1 - (double) (height / 2 + 1)) / 16.0);
        if (rowStep == -1)
            endRow = (int) (((double) providedInfo.Mouse.Y + (double) (height / 2) - 1.0) / 16.0);
        if ((double) providedInfo.Player.gravDir == -1.0 && directionY == 0)
            ++endRow;
        if (endRow < 10)
            endRow = 10;
        if (endRow > Main.maxTilesY - 10)
            endRow = Main.maxTilesY - 10;
        int endWide = width / 16 + (width % 16 == 0 ? 0 : 1);
        int endTall = height / 16 + (height % 16 == 0 ? 0 : 1);
        if (directionX != 0)
        {
            for (int i = 0; i < endTall; ++i)
            {
                if (Main.tile[endColumn, endRow + i * rowStep] != null)
                    Endpoints.Add(new Tuple<int, int>(endColumn, endRow + i * rowStep));
            }
        }
        if (directionY != 0)
        {
            for (int i = 0; i < endWide; ++i)
            {
                if (Main.tile[(int) (((double) providedInfo.Mouse.X - (double) (width / 2)) / 16.0) + i, endRow] != null)
                    Endpoints.Add(new Tuple<int, int>((int) (((double) providedInfo.Mouse.X - (double) (width / 2)) / 16.0) + i, endRow));
            }
        }

        Targets.Clear();
        while (Points.Count > 0)
        {
            Tuple<int, int> point = Points[0];
            Tuple<int, int> endpoint = Endpoints[0];
            Tuple<int, int> hit = TupleHitLineWall(point.Item1, point.Item2, endpoint.Item1, endpoint.Item2);
            if (hit.Item1 == -1 || hit.Item2 == -1)
            {
                Points.Remove(point);
                Endpoints.Remove(endpoint);
            }
            else
            {
                if (hit.Item1 != endpoint.Item1 || hit.Item2 != endpoint.Item2)
                    Targets.Add(hit);
                if (HitWallSubstep(hit.Item1, hit.Item2))
                    Targets.Add(hit);
                Points.Remove(point);
                Endpoints.Remove(endpoint);
            }
        }
        RemoveAltars(Targets);
        SelectNearest(providedInfo, Targets, providedInfo.Center, ref focusedX, ref focusedY);
        Targets.Clear();
        Points.Clear();
        Endpoints.Clear();
    }
    if (providedInfo.Item.hammer <= 0 || focusedX != -1 || focusedY != -1)
        return;
    Targets.Clear();
    for (int x = providedInfo.ReachableStartX; x <= providedInfo.ReachableEndX; ++x)
    {
        for (int y = providedInfo.ReachableStartY; y <= providedInfo.ReachableEndY; ++y)
        {
            if (Main.tile[x, y].wall > (ushort) 0 && HitWallSubstep(x, y))
                Targets.Add(new Tuple<int, int>(x, y));
        }
    }
    RemoveAltars(Targets);
    SelectNearest(providedInfo, Targets, providedInfo.Mouse, ref focusedX, ref focusedY);
    Targets.Clear();
}
#endregion
