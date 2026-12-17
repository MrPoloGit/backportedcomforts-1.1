// Line-of-sight and line stepping

// which way the next part of the line is walked
const int AlongY = 1;
const int AlongX = 2;

#region TupleHitLine
private static bool IsIgnored(List<Tuple<int, int>> ignoreTargets, int x, int y)
{
    return ignoreTargets.Contains(new Tuple<int, int>(x, y));
}

public static bool TupleHitLine(
    int startX,
    int startY,
    int endX,
    int endY,
    int ignoreX,
    int ignoreY,
    List<Tuple<int, int>> ignoreTargets,
    out Tuple<int, int> hit)
{
    int x = Clamp<int>(startX, 1, Main.maxTilesX - 1);
    int lastX = Clamp<int>(endX, 1, Main.maxTilesX - 1);
    int y = Clamp<int>(startY, 1, Main.maxTilesY - 1);
    int lastY = Clamp<int>(endY, 1, Main.maxTilesY - 1);
    float distanceX = (float) Math.Abs(x - lastX);
    float distanceY = (float) Math.Abs(y - lastY);
    if ((double) distanceX == 0.0 && (double) distanceY == 0.0)
    {
        hit = new Tuple<int, int>(x, y);
        return true;
    }
    float rateX = 1f;
    float rateY = 1f;
    if ((double) distanceX == 0.0 || (double) distanceY == 0.0)
    {
        if ((double) distanceX == 0.0)
            rateX = 0.0f;
        if ((double) distanceY == 0.0)
            rateY = 0.0f;
    }
    else if ((double) distanceX > (double) distanceY)
        rateX = distanceX / distanceY;
    else
        rateY = distanceY / distanceX;
    float remainderX = 0.0f;
    float remainderY = 0.0f;
    int axis = AlongY;
    if (y < lastY)
        axis = AlongX;
    int remainingX = (int) distanceX;
    int remainingY = (int) distanceY;
    int stepX = Math.Sign(lastX - x);
    int stepY = Math.Sign(lastY - y);
    bool done = false;
    bool lastStep = false;
    try
    {
        do
        {
            switch (axis)
            {
                case AlongY:
                    float sumY = remainderY + rateY;
                    int countY = (int) sumY;
                    remainderY = sumY % 1f;
                    for (int i = 0; i < countY; ++i)
                    {
                        if (Main.tile[x - 1, y] == null)
                        {
                            hit = new Tuple<int, int>(x - 1, y);
                            return false;
                        }
                        if (Main.tile[x + 1, y] == null)
                        {
                            hit = new Tuple<int, int>(x + 1, y);
                            return false;
                        }
                        Tile left = Main.tile[x - 1, y];
                        Tile right = Main.tile[x + 1, y];
                        Tile here = Main.tile[x, y];
                        bool ignored = IsIgnored(ignoreTargets, x, y) || IsIgnored(ignoreTargets, x - 1, y) || IsIgnored(ignoreTargets, x + 1, y);
                        if (!ignored)
                        {
                            if (ignoreX != -1 && stepX < 0 && IsSolidGround(left))
                            {
                                hit = new Tuple<int, int>(x - 1, y);
                                return true;
                            }
                            if (ignoreX != 1 && stepX > 0 && IsSolidGround(right))
                            {
                                hit = new Tuple<int, int>(x + 1, y);
                                return true;
                            }
                            if ( IsSolidGround(here))
                            {
                                hit = new Tuple<int, int>(x, y);
                                return true;
                            }
                        }
                        if (remainingX == 0 && remainingY == 0)
                        {
                            done = true;
                            break;
                        }
                        y += stepY;
                        --remainingY;
                        if (remainingX == 0 && remainingY == 0 && countY == 1)
                            lastStep = true;
                    }
                    if (remainingX != 0)
                    {
                        axis = AlongX;
                        break;
                    }
                    break;
                case AlongX:
                    float sumX = remainderX + rateX;
                    int countX = (int) sumX;
                    remainderX = sumX % 1f;
                    for (int i = 0; i < countX; ++i)
                    {
                        if (Main.tile[x, y - 1] == null)
                        {
                            hit = new Tuple<int, int>(x, y - 1);
                            return false;
                        }
                        if (Main.tile[x, y + 1] == null)
                        {
                            hit = new Tuple<int, int>(x, y + 1);
                            return false;
                        }
                        Tile above = Main.tile[x, y - 1];
                        Tile underneath = Main.tile[x, y + 1];
                        Tile centre = Main.tile[x, y];
                        bool ignored = IsIgnored(ignoreTargets, x, y) || IsIgnored(ignoreTargets, x, y - 1) || IsIgnored(ignoreTargets, x, y + 1);
                        if (!ignored)
                        {
                            if (ignoreY != -1 && stepY < 0 && IsSolidGround(above))
                            {
                                hit = new Tuple<int, int>(x, y - 1);
                                return true;
                            }
                            if (ignoreY != 1 && stepY > 0 && IsSolidGround(underneath))
                            {
                                hit = new Tuple<int, int>(x, y + 1);
                                return true;
                            }
                            if ( IsSolidGround(centre))
                            {
                                hit = new Tuple<int, int>(x, y);
                                return true;
                            }
                        }
                        if (remainingX == 0 && remainingY == 0)
                        {
                            done = true;
                            break;
                        }
                        x += stepX;
                        --remainingX;
                        if (remainingX == 0 && remainingY == 0 && countX == 1)
                            lastStep = true;
                    }
                    if (remainingY != 0)
                    {
                        axis = AlongY;
                        break;
                    }
                    break;
            }
            if (Main.tile[x, y] == null)
            {
                hit = new Tuple<int, int>(x, y);
                return false;
            }
            Tile tile = Main.tile[x, y];
            if (!IsIgnored(ignoreTargets, x, y) && IsSolidGround(tile))
            {
                hit = new Tuple<int, int>(x, y);
                return true;
            }
        }
        while (!(done | lastStep));
        hit = new Tuple<int, int>(x, y);
        return true;
    }
    catch
    {
        hit = new Tuple<int, int>(startX, startY);
        return false;
    }
}
#endregion

#region TupleHitLineWall
public static Tuple<int, int> TupleHitLineWall(int startX, int startY, int targetX, int targetY)
{
    int x = startX;
    int y = startY;
    int endX = targetX;
    int endY = targetY;
    x = Clamp<int>(x, 1, Main.maxTilesX - 1);
    endX = Clamp<int>(endX, 1, Main.maxTilesX - 1);
    y = Clamp<int>(y, 1, Main.maxTilesY - 1);
    endY = Clamp<int>(endY, 1, Main.maxTilesY - 1);
    float distanceX = (float)Math.Abs(x - endX);
    float distanceY = (float)Math.Abs(y - endY);
    if ((double)distanceX == 0.0 && (double)distanceY == 0.0)
        return new Tuple<int, int>(x, y);
    float rateX = 1f;
    float rateY = 1f;
    if ((double)distanceX == 0.0 || (double)distanceY == 0.0)
    {
        if ((double)distanceX == 0.0)
            rateX = 0.0f;
        if ((double)distanceY == 0.0)
            rateY = 0.0f;
    }
    else if ((double)distanceX > (double)distanceY)
        rateX = distanceX / distanceY;
    else
        rateY = distanceY / distanceX;
    float remainderX = 0.0f;
    float remainderY = 0.0f;
    int axis = AlongY;
    if (y < endY)
        axis = AlongX;
    int remainingX = (int)distanceX;
    int remainingY = (int)distanceY;
    int stepX = Math.Sign(endX - x);
    int stepY = Math.Sign(endY - y);
    bool done = false;
    bool lastStep = false;
    try
    {
        do
        {
            switch (axis)
            {
                case AlongY:
                    float sumY = remainderY + rateY;
                    int countY = (int)sumY;
                    remainderY = sumY % 1f;
                    for (int i = 0; i < countY; ++i)
                    {
                        if (HitWallSubstep(x, y))
                            return new Tuple<int, int>(x, y);
                        if (remainingX == 0 && remainingY == 0)
                        {
                            done = true;
                            break;
                        }
                        y += stepY;
                        --remainingY;
                        if (remainingX == 0 && remainingY == 0 && countY == 1)
                            lastStep = true;
                    }
                    if (remainingX != 0)
                    {
                        axis = AlongX;
                        break;
                    }
                    break;
                case AlongX:
                    float sumX = remainderX + rateX;
                    int countX = (int)sumX;
                    remainderX = sumX % 1f;
                    for (int i = 0; i < countX; ++i)
                    {
                        if (HitWallSubstep(x, y))
                            return new Tuple<int, int>(x, y);
                        if (remainingX == 0 && remainingY == 0)
                        {
                            done = true;
                            break;
                        }
                        x += stepX;
                        --remainingX;
                        if (remainingX == 0 && remainingY == 0 && countX == 1)
                            lastStep = true;
                    }
                    if (remainingY != 0)
                    {
                        axis = AlongY;
                        break;
                    }
                    break;
            }
            if (Main.tile[x, y] == null)
                return new Tuple<int, int>(-1, -1);
            if (HitWallSubstep(x, y))
                return new Tuple<int, int>(x, y);
        }
        while (!(done | lastStep));
        return new Tuple<int, int>(x, y);
    }
    catch
    {
        return new Tuple<int, int>(-1, -1);
    }
}
#endregion

#region HitWallSubstep
public static bool HitWallSubstep(int x, int y)
{
    if (Main.tile[x, y].wall == (ushort)0)
        return false;
    bool exposed = false;
    if (Main.wallHouse[(int)Main.tile[x, y].wall])
        exposed = true;
    if (!exposed)
    {
        for (int dx = -1; dx < 2; ++dx)
        {
            for (int dy = -1; dy < 2; ++dy)
            {
                if ((dx != 0 || dy != 0) && Main.tile[x + dx, y + dy].wall == (ushort)0)
                    exposed = true;
            }
        }
    }
    if (Main.tile[x, y].active & exposed)
    {
        bool buried = true;
        for (int dx = -1; dx < 2; ++dx)
        {
            for (int dy = -1; dy < 2; ++dy)
            {
                if (dx != 0 || dy != 0)
                {
                    Tile tile = Main.tile[x + dx, y + dy];
                    if (!IsSolidGround(tile))
                        buried = false;
                }
            }
        }
        if (buried)
            exposed = false;
    }
    return exposed;
}
#endregion

#region CanHitWithCheck
public static bool CanHitWithCheck(
    Vector2 position1,
    int width1,
    int height1,
    Vector2 position2,
    int width2,
    int height2)
{
    int x = (int)(((double)position1.X + (double)(width1 / 2)) / 16.0);
    int y = (int)(((double)position1.Y + (double)(height1 / 2)) / 16.0);
    int targetX = (int)(((double)position2.X + (double)(width2 / 2)) / 16.0);
    int targetY = (int)(((double)position2.Y + (double)(height2 / 2)) / 16.0);
    x = Clamp<int>(x, 1, Main.maxTilesX - 1);
    targetX = Clamp<int>(targetX, 1, Main.maxTilesX - 1);
    y = Clamp<int>(y, 1, Main.maxTilesY - 1);
    targetY = Clamp<int>(targetY, 1, Main.maxTilesY - 1);
    try
    {
        do
        {
            int distanceX = Math.Abs(x - targetX);
            int distanceY = Math.Abs(y - targetY);
            if (x == targetX && y == targetY)
                return true;
            if (distanceX > distanceY)
            {
                if (x < targetX)
                    ++x;
                else
                    --x;
                // stops only at a missing tile, not a solid one (see FUTURE.md)
                if (Main.tile[x, y - 1] == null
                    || Main.tile[x, y + 1] == null && IsSolidGround(Main.tile[x, y - 1]) && IsSolidGround(Main.tile[x, y + 1]))
                    return false;
            }
            else
            {
                if (y < targetY)
                    ++y;
                else
                    --y;
                if (Main.tile[x - 1, y] == null
                    || Main.tile[x + 1, y] == null && IsSolidGround(Main.tile[x - 1, y]) && IsSolidGround(Main.tile[x + 1, y]))
                    return false;
            }
        }
        while (Main.tile[x, y] != null || !IsSolidGround(Main.tile[x, y]));
        return false;
    }
    catch
    {
        return false;
    }
}
#endregion
