// Automatic doors: open when walked into, close again once the player has moved away.
public static List<Tuple<int, int>> openedDoors = new List<Tuple<int, int>>();

public static void AutoDoors(Player player)
{
    CloseDoorsBehind(player);

    if (player.dead || (!player.controlLeft && !player.controlRight))
        return;

    // the tile column the player is about to move into
    int dir = player.controlRight ? 1 : -1;
    float edge = dir == 1 ? player.position.X + player.width : player.position.X;
    int x = (int) ((edge + player.velocity.X + dir * 2f) / 16f);
    int top = (int) (player.position.Y / 16f);
    int bottom = (int) ((player.position.Y + player.height - 1f) / 16f);

    for (int y = top; y <= bottom; ++y)
    {
        Tile tile = Main.tile[x, y];
        if (tile == null || !tile.active || tile.type != TileClosedDoor)
            continue;

        // swing away from the player, or the other way if that side is blocked
        int swing = dir;
        if (!WorldGen.OpenDoor(x, y, swing))
        {
            swing = -dir;
            if (!WorldGen.OpenDoor(x, y, swing))
                return;
        }
        if (Main.netMode == 1)
            NetMessage.SendData(19, -1, -1, "", 0, x, y, swing);
        openedDoors.Add(new Tuple<int, int>(x, y));
        return;
    }
}

private static void CloseDoorsBehind(Player player)
{
    int playerX = (int) ((player.position.X + player.width / 2) / 16f);
    for (int i = openedDoors.Count - 1; i >= 0; --i)
    {
        int x = openedDoors[i].Item1;
        int y = openedDoors[i].Item2;
        int away = Math.Abs(playerX - x);
        if (away <= 2)
            continue;

        Tile tile = Main.tile[x, y];
        if (tile == null || !tile.active || tile.type != TileOpenDoor)
        {
            openedDoors.RemoveAt(i);
        }
        else if (WorldGen.CloseDoor(x, y, false))
        {
            if (Main.netMode == 1)
                NetMessage.SendData(19, -1, -1, "", 1, x, y, 0);
            openedDoors.RemoveAt(i);
        }
        else if (away > 10)  // still blocked and far away then give up
        {
            openedDoors.RemoveAt(i);
        }
    }
}
