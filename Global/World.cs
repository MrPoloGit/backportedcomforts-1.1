// Step glide: shift the player, not the camera, or the lighting breaks

// Part of the glide the sprite shows: 0 pops to the new height, 1 glides fully but leaves the blocks
public const float StepUpSpriteShare = 0.5f;
public const float StepDownSpriteShare = 0.15f;
public bool stepDrawShifted = false;
public float stepDrawSavedY = 0f;

// After the game update, right before drawing
public void PostUpdate()
{
    RestoreStepDraw();
    int offset = (int) ModPlayer.StepCamOffset;
    if (offset == 0 || Main.gameMenu)
        return;
    Player player = Main.player[Main.myPlayer];
    stepDrawSavedY = player.position.Y;
    player.position.Y += offset;
    stepDrawShifted = true;
}

// The camera is placed by now, so move the character most of the way to where they really are
public void PreDrawBackground(SpriteBatch spriteBatch)
{
    if (!stepDrawShifted)
        return;
    // a positive offset draws the sprite lower, which is a step up unless gravity is reversed
    Player player = Main.player[Main.myPlayer];
    float share = ModPlayer.StepCamOffset * player.gravDir > 0f ? StepUpSpriteShare : StepDownSpriteShare;
    player.position.Y = stepDrawSavedY + (int) (ModPlayer.StepCamOffset * share);
}

// Put the real position back before anything in the next update uses it
public void PreUpdate(GameTime gametime)
{
    RestoreStepDraw();
}

public void RestoreStepDraw()
{
    if (!stepDrawShifted)
        return;
    Main.player[Main.myPlayer].position.Y = stepDrawSavedY;
    stepDrawShifted = false;
}

// TODO: change the mouse cursor size while smart cursor is on
