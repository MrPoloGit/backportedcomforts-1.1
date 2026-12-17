#INCLUDE "TileID.cs"
#INCLUDE "Helpers.cs"
#INCLUDE "SmartCursorDraw.cs"
#INCLUDE "SmartMining.cs"
#INCLUDE "SmartPlacing.cs"
#INCLUDE "SmartTools.cs"
#INCLUDE "LineTrace.cs"

public static bool SmartCursorEnabled = false;
public static bool SmartCursorShowing = false;
public static bool SmartBlocksEnabled = true;
public static bool SmartAxeAfterPickaxe = false;
public static int SmartCursorX = -1;
public static int SmartCursorY = -1;

private static List<Tuple<int, int>> Targets = new List<Tuple<int, int>>();
private static List<Tuple<int, int>> GrappleTargets = new List<Tuple<int, int>>();
private static List<Tuple<int, int>> Points = new List<Tuple<int, int>>();
private static List<Tuple<int, int>> Endpoints = new List<Tuple<int, int>>();
private static List<Tuple<int, int>> ToRemove = new List<Tuple<int, int>>();
private static List<Tuple<int, int>> Targets2 = new List<Tuple<int, int>>();

private class SmartCursorUsageInfo
{
    public Player Player;
    public Item Item;
    public Vector2 Mouse;
    public Vector2 Position;
    public Vector2 Center;
    public int ScreenTargetX;
    public int ScreenTargetY;
    public int ReachableStartX;
    public int ReachableEndX;
    public int ReachableStartY;
    public int ReachableEndY;
}

#region SmartCursorLookup
// Known bugs
// - the NPC house flag can stay on the mouse (cause not confirmed)
public static void SmartCursorLookup(Player player)
{
    ModPlayer.SmartCursorShowing = false;
    if (!ModPlayer.SmartCursorEnabled)
        return;
    SmartCursorUsageInfo providedInfo = new SmartCursorUsageInfo()
    {
        Player = player,
        Item = player.inventory[player.selectedItem],
        Mouse = Main.MouseWorld,
        Position = player.position,
        Center = player.Center
    };
    int tileTargetX = Player.tileTargetX;
    int tileTargetY = Player.tileTargetY;
    int tileRangeX = Player.tileRangeX;
    int tileRangeY = Player.tileRangeY;
    providedInfo.ScreenTargetX = Clamp<int>(tileTargetX, WorldMargin, Main.maxTilesX - WorldMargin);
    providedInfo.ScreenTargetY = Clamp<int>(tileTargetY, WorldMargin, Main.maxTilesY - WorldMargin);
    if (Main.tile[providedInfo.ScreenTargetX, providedInfo.ScreenTargetY] == null)
        return;

    bool hoveringInteractible = IsHoveringOverAnInteractibleTileThatBlocksSmartCursor(providedInfo);
    int tileBoost = providedInfo.Item.tileBoost;

    providedInfo.ReachableStartX = (int) ((double) player.position.X / 16.0) - tileRangeX - tileBoost + 1;
    providedInfo.ReachableEndX = (int) (((double) player.position.X + (double) player.width) / 16.0) + tileRangeX + tileBoost - 1;
    providedInfo.ReachableStartY = (int) ((double) player.position.Y / 16.0) - tileRangeY - tileBoost + 1;
    providedInfo.ReachableEndY = (int) (((double) player.position.Y + (double) player.height) / 16.0) + tileRangeY + tileBoost - 2;
    // keep the scan window away from the world edge so neighbour reads (+-1, +-8) never leave Main.tile
    providedInfo.ReachableStartX = Clamp<int>(providedInfo.ReachableStartX, WorldMargin, Main.maxTilesX - WorldMargin);
    providedInfo.ReachableEndX = Clamp<int>(providedInfo.ReachableEndX, WorldMargin, Main.maxTilesX - WorldMargin);
    providedInfo.ReachableStartY = Clamp<int>(providedInfo.ReachableStartY, WorldMargin, Main.maxTilesY - WorldMargin);
    providedInfo.ReachableEndY = Clamp<int>(providedInfo.ReachableEndY, WorldMargin, Main.maxTilesY - WorldMargin);
    bool targetInReach = InTileBounds(providedInfo.ScreenTargetX, providedInfo.ScreenTargetY,
        providedInfo.ReachableStartX, providedInfo.ReachableStartY, providedInfo.ReachableEndX, providedInfo.ReachableEndY);
    if (hoveringInteractible && targetInReach)
    {
        // keep the outline on a door or chest the mouse is on
        if (IsOutlined(Main.tile[providedInfo.ScreenTargetX, providedInfo.ScreenTargetY].type))
        {
            ModPlayer.SmartCursorX = providedInfo.ScreenTargetX;
            ModPlayer.SmartCursorY = providedInfo.ScreenTargetY;
            ModPlayer.SmartCursorShowing = true;
        }
        return;
    }
    GrappleTargets.Clear();
    int[] grappling = player.grappling;
    int grapCount = player.grapCount;
    for (int i = 0; i < grapCount; ++i)
    {
        Projectile projectile = Main.projectile[grappling[i]];
        int pixelCX = (int) projectile.Center.X / 16;
        int pixelCY = (int) projectile.Center.Y / 16;
        GrappleTargets.Add(new Tuple<int, int>(pixelCX, pixelCY));
    }
    int focusX = -1;
    int focusY = -1;

    if(!ModPlayer.SmartAxeAfterPickaxe)
        Smart_Axe(providedInfo, ref focusX, ref focusY);
    Smart_ForceCursorToAnyMinableThing(providedInfo, ref focusX, ref focusY);  // not sure if its working
    Smart_Pickaxe_MineShinies(providedInfo, ref focusX, ref focusY);  // not sure if its working
    Smart_Pickaxe_MineSolids(player, providedInfo, GrappleTargets, ref focusX, ref focusY);
    if (ModPlayer.SmartAxeAfterPickaxe)
        Smart_Axe(providedInfo, ref focusX, ref focusY);
    Smart_Wrench(providedInfo, ref focusX, ref focusY);
    Smart_Hammers(providedInfo, ref focusX, ref focusY);
    Smart_WireCutter(providedInfo, ref focusX, ref focusY);
    Smart_Platforms(providedInfo, ref focusX, ref focusY);
    Smart_Walls(providedInfo, ref focusX, ref focusY);
    Smart_Boulders(providedInfo, ref focusX, ref focusY);
    Smart_Doors(providedInfo, ref focusX, ref focusY);
    Smart_Torch(providedInfo, ref focusX, ref focusY);
    Smart_BlocksFilling(providedInfo, ref focusX, ref focusY);
    Smart_BlocksLines(providedInfo, ref focusX, ref focusY);
    Smart_Acorns(providedInfo, ref focusX, ref focusY);
    Smart_GrassSeeds(providedInfo, ref focusX, ref focusY);
    Smart_EmptyBuckets(providedInfo, ref focusX, ref focusY);
    Smart_AlchemySeeds(providedInfo, ref focusX, ref focusY);
    Smart_ClayPots(providedInfo, ref focusX, ref focusY);
    Smart_StaffOfRegrowth(providedInfo, ref focusX, ref focusY);

    if (focusX != -1 && focusY != -1)
    {
        ModPlayer.SmartCursorX = Player.tileTargetX = focusX;
        ModPlayer.SmartCursorY = Player.tileTargetY = focusY;
        ModPlayer.SmartCursorShowing = true;
        if (providedInfo.Item.pick > 0 || providedInfo.Item.axe > 0 || providedInfo.Item.hammer > 0)
            player.showItemIcon = true;
    }
    GrappleTargets.Clear();
}
#endregion

#region Target selection
// Put the cursor on the candidate nearest to "origin", if it is within reach
private static void SelectNearest(
    SmartCursorUsageInfo providedInfo,
    List<Tuple<int, int>> candidates,
    Vector2 origin,
    ref int x,
    ref int y)
{
    float best = -1f;
    Tuple<int, int> nearest = null;
    for (int index = 0; index < candidates.Count; ++index)
    {
        Tuple<int, int> candidate = candidates[index];
        float distance = Vector2.Distance(new Vector2(candidate.Item1, candidate.Item2) * 16f + Vector2.One * 8f, origin);
        if (best == -1f || distance < best)
        {
            best = distance;
            nearest = candidate;
        }
    }
    if (nearest != null && InTileBounds(nearest.Item1, nearest.Item2, providedInfo.ReachableStartX, providedInfo.ReachableStartY,
        providedInfo.ReachableEndX, providedInfo.ReachableEndY))
    {
        x = nearest.Item1;
        y = nearest.Item2;
    }
}

// Drop spots a player or NPC is standing in (and tiles, unless ignoreTiles)
private static void RemoveOccupied(List<Tuple<int, int>> candidates, bool ignoreTiles)
{
    for (int index = candidates.Count - 1; index >= 0; --index)
    {
        if (!EmptyTile(candidates[index].Item1, candidates[index].Item2, ignoreTiles))
            candidates.RemoveAt(index);
    }
}

// Hammers never pick a Demon Altar
private static void RemoveAltars(List<Tuple<int, int>> candidates)
{
    for (int index = candidates.Count - 1; index >= 0; --index)
    {
        Tile tile = Main.tile[candidates[index].Item1, candidates[index].Item2];
        if (tile.active && tile.type == TileDemonAltar)
            candidates.RemoveAt(index);
    }
}
#endregion
