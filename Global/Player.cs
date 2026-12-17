#INCLUDE "StepUp.cs"
#INCLUDE "SmartCursor.cs"
#INCLUDE "Doors.cs"

Microsoft.Xna.Framework.Input.KeyboardState oldState = Microsoft.Xna.Framework.Input.Keyboard.GetState();
Microsoft.Xna.Framework.Input.KeyboardState tempState;

public void UpdatePlayer(Player player)
{
    // only the local player
    if (player.whoAmi != Main.myPlayer)
        return;

    this.tempState = Microsoft.Xna.Framework.Input.Keyboard.GetState();

    if (this.tempState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.LeftControl) && this.oldState.IsKeyUp(Microsoft.Xna.Framework.Input.Keys.LeftControl))
    {
        ModPlayer.SmartCursorEnabled = !ModPlayer.SmartCursorEnabled;
        Main.PlaySound(12, -1, -1, 1);  // menu tick
    }

    this.oldState = this.tempState;

    // hold the button to keep placing (seeds don't repeat by default)
    Item held = player.inventory[player.selectedItem];
    if (held.createTile >= 0)
        held.autoReuse = true;

    SmartCursorLookup(player);

    // glide a bit slower than running; speed up only when far behind, so stairs stay under the two tile cap
    bool down = StepCamOffset < 0f;  // stepping down glides slower than stepping up
    float glide = Math.Max(down ? 1f : 1.5f,
        Math.Max(Math.Abs(player.velocity.X) * (down ? 0.55f : 0.7f), Math.Abs(StepCamOffset) * (down ? 0.12f : 0.15f)));
    if (StepCamOffset > 0f)
        StepCamOffset = Math.Max(0f, StepCamOffset - glide);
    else
        StepCamOffset = Math.Min(0f, StepCamOffset + glide);
    AutoDoors(player);
    RepayStepDistance(player);
    StepUp(player);
    StepDown(player);
}

public void PostDraw(Player player, SpriteBatch spriteBatch)
{
    DrawSmartCursor(spriteBatch);
}
