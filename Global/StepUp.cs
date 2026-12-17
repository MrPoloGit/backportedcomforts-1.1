// px the camera still lags behind after a step (applied in Global/World.cs)
public static float StepCamOffset = 0f;
public static float StepExtraX = 0f;  // sideways px a step added on top of normal walking

// Take the extra distance back once the body is safely on the new surface
public static void RepayStepDistance(Player player)
{
    if (StepExtraX == 0f)
        return;
    Vector2 back = new Vector2(-StepExtraX, 0f);
    if (Collision.TileCollision(player.position, back, player.width, player.height).X == back.X)
        player.position.X += back.X;
    StepExtraX = 0f;
}

public static void StepUp(Player player)
{
    const float StepHeight = 16f;

    if (!player.controlLeft && !player.controlRight)
        return;

    if (player.controlDown)
        return;

    Vector2 position = player.position;
    Vector2 velocity = player.velocity;

    int width = player.width;
    int height = player.height;
    float gravDir = player.gravDir;  // 1 normal, -1 reversed: "up" is then toward +Y

    // grounded if a 1 px probe toward gravity hits a tile
    if (Collision.TileCollision(
        position,
        new Vector2(0f, gravDir),
        width,
        height).Y == gravDir)
        return;

    if (velocity.Y * gravDir < -0.1f)
        return;

    // "gap" is how far we can still move before touching
    float gap = Collision.TileCollision(
        position,
        new Vector2(velocity.X, 0f),
        width,
        height).X;
    if (gap == velocity.X)
        return;

    if (Collision.TileCollision(
        position,
        new Vector2(0f, -StepHeight * gravDir),
        width,
        height).Y != -StepHeight * gravDir)
        return;

    // still blocked when raised means the block is taller than one tile
    if (Collision.TileCollision(
        position + new Vector2(0f, -StepHeight * gravDir),
        new Vector2(velocity.X, 0f),
        width,
        height).X != velocity.X)
        return;

    player.position.Y -= StepHeight * gravDir;
    // Overlap the block edge, a corner touch counts as a wall in reversed gravity
    StepExtraX = gap + Math.Sign(velocity.X) * 0.1f;
    player.position.X += StepExtraX;
    // the view lags behind and catches up, so the step looks smooth (stairs add up, two tiles at most)
    StepCamOffset = Math.Max(-StepHeight * 2f,
        Math.Min(StepCamOffset + StepHeight * gravDir, StepHeight * 2f));
}

// Step down before leaving the ledge, so the player is never airborne
public static void StepDown(Player player)
{
    const float StepHeight = 16f;

    if (!player.controlLeft && !player.controlRight)
        return;
    if (player.controlDown || player.grapCount > 0)
        return;

    int width = player.width;
    int height = player.height;
    float gravDir = player.gravDir;
    float moveX = player.velocity.X;

    if (moveX == 0f || player.velocity.Y * gravDir < -0.1f)
        return;

    Vector2 down = new Vector2(0f, gravDir);
    if (Collision.TileCollision(player.position, down, width, height).Y == gravDir)
        return;

    Vector2 side = new Vector2(moveX, 0f);
    if (Collision.TileCollision(player.position, side, width, height).X != moveX)
        return;
    Vector2 next = player.position + side;
    if (Collision.TileCollision(next, down, width, height).Y != gravDir)
        return;

    // Distance to the ground there. StepHeight + 1 means there is none within one tile
    float drop = Collision.TileCollision(next, new Vector2(0f, (StepHeight + 1f) * gravDir), width, height).Y * gravDir;
    if (drop > StepHeight)
        return;

    player.position.X = next.X;
    StepExtraX = moveX;
    player.position.Y += drop * gravDir;
    player.velocity.Y = 0f;
    StepCamOffset = Math.Max(-StepHeight * 2f,
        Math.Min(StepCamOffset - drop * gravDir, StepHeight * 2f));
}
