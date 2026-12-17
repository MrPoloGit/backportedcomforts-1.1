// The yellow box and outlines

#region DrawSmartCursor
public static void DrawSmartCursor(SpriteBatch sb)
{
    if (!ModPlayer.SmartCursorShowing || Main.player[Main.myPlayer].dead)
    {
        sb.DrawString(Main.fontMouseText, "", new Vector2(1000f, 500f), Color.White);
        return;
    }
    int x = ModPlayer.SmartCursorX;
    int y = ModPlayer.SmartCursorY;
    int width = 16;
    int height = 16;

    // doors and storage are outlined as a whole
    Tile tile = Main.tile[x, y];
    bool outline = tile != null && tile.active && IsOutlined(tile.type);
    if (outline)
    {
        if (tile.type == TileClosedDoor || tile.type == TileOpenDoor)  // door: 3 tall, 2 wide when open
        {
            height = 48;
            y -= (tile.frameY % 54) / 18;
            if (tile.type == TileOpenDoor)
            {
                width = 32;
                x -= (tile.frameX % 36) / 18;
            }
        }
        else  // storage: 2 wide; only chests are 2 tall
        {
            width = 32;
            x -= (tile.frameX % 36) / 18;
            if (tile.type == TileChest)
            {
                height = 32;
                y -= (tile.frameY % 36) / 18;
            }
        }
    }

    Vector2 position = new Vector2(x, y) * 16f - Main.screenPosition;
    if ((double)Main.player[Main.myPlayer].gravDir == -1.0)
        position.Y = (float)Main.screenHeight - position.Y - height;
    Microsoft.Xna.Framework.Color newColor = Lighting.GetColor(ModPlayer.SmartCursorX, ModPlayer.SmartCursorY) * 1f;
    Microsoft.Xna.Framework.Rectangle pixel = new Microsoft.Xna.Framework.Rectangle(0, 0, 1, 1);

    Microsoft.Xna.Framework.Graphics.Texture2D magicPixel = Main.goreTexture[Config.goreID["MagicPixel"]];

    Microsoft.Xna.Framework.Color fill = Main.buffColor(newColor, 1f, 0.9f, 0.1f, 1f) * 0.6f;
    Microsoft.Xna.Framework.Color edge = Main.buffColor(newColor, 1f, 0.95f, 0.3f, 1f);

    if (!outline)  // doors and storage get the border only
        sb.Draw(magicPixel, position, pixel, fill, 0.0f, Vector2.Zero, new Vector2(width, height), SpriteEffects.None, 0.0f);
    float inner = outline && height == 48 ? 2f : 0f;  // doors: thicker border, growing inward
    float thick = 2f + inner;
    sb.Draw(magicPixel, position + new Vector2(-2f, 0f), pixel, edge, 0.0f, Vector2.Zero, new Vector2(thick, height), SpriteEffects.None, 0.0f);
    sb.Draw(magicPixel, position + new Vector2(width - inner, 0f), pixel, edge, 0.0f, Vector2.Zero, new Vector2(thick, height), SpriteEffects.None, 0.0f);
    sb.Draw(magicPixel, position + new Vector2(0f, -2f), pixel, edge, 0.0f, Vector2.Zero, new Vector2(width, thick), SpriteEffects.None, 0.0f);
    sb.Draw(magicPixel, position + new Vector2(0f, height - inner), pixel, edge, 0.0f, Vector2.Zero, new Vector2(width, thick), SpriteEffects.None, 0.0f);
}
#endregion
