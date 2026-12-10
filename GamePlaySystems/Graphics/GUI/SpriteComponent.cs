using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using TheUnbornQueen.CoreSystems.Graphics;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.CoreSystems.OverworldMap;

namespace TheUnbornQueen.GamePlaySystems.Graphics.GUI;

public class SpriteComponent: GUIComponent
{
    public AnimatedSprite AnimatedSprite;
    public bool Initialized { get; private set; } = false;
    public BaseGameMap Map { get; }
    public SpriteComponent(AnimatedSprite sprite, BaseGameMap map)
    {
        Map = map;
        Map.AddChild(this);
        AnimatedSprite = sprite;
        IsVisible = true;
        SizeMode = SizeMode.Absolute;
        AbsoluteSize = new( (int)map.TileWidth, (int)map.TileHeight);
        AnimatedSprite.Scale = map.Scale;
        BackgroundOpacity = 0f;
    }
    public override void Initialize()
    {

    }
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        AnimatedSprite.Update(gameTime);
    }
    protected override void DrawContent(SpriteBatch spriteBatch)
    {
        spriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.AlphaBlend);
        AnimatedSprite.Color = Hover() ? Color.Green : Color.White;
        AnimatedSprite.Draw(spriteBatch, Vector2.Zero);
        spriteBatch.End();
    }
    public void Move(int x, int y)
    {
        LocalPosition = new Point(
            (int)MathF.Round(x * Map.TileWidth),
            (int)MathF.Round(y * Map.TileHeight));
    }
}
