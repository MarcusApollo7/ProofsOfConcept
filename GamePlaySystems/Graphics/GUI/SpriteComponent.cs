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
        AnimatedSprite.Scale = map.Scale;
        BackgroundOpacity = 0f;
    }
    public override void Initialize()
    {
        base.Initialize();
        SizeMode = SizeMode.RelativeToParent;
        SizeRelativetoParent = new Vector2(1f / Map.Columns, 1f / Map.Rows);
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
        MoveToPositionRelativeToParent(x / (float)Map.Columns, y / (float)Map.Rows);
    }
    public override void ResizeGUI()
    {
        base.ResizeGUI();
        AnimatedSprite.Scale = Map.Scale;  
    }
}
