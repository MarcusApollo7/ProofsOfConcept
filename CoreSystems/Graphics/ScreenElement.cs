using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using TheUnbornQueen.CoreSystems.Input;
using TheUnbornQueen.GamePlaySystems.Graphics;
using static TheUnbornQueen.CoreSystems.Core;

namespace TheUnbornQueen.CoreSystems.Graphics;

public delegate void OnSelectEventHandler<SelectEventArgs>(ScreenElement sender, SelectEventArgs e);
public class SelectEventArgs(string message) : EventArgs
{
    public string Message { get; init; } = message;
}

public interface IScreenElement
{
    Vector2 ScreenPosition {get; set; }
    Sprite Sprite {get; }
    Rectangle SpriteRectangle {get => new((int)ScreenPosition.X, (int)ScreenPosition.Y, Helper.TileWidth, Helper.TileHeight ); }
    void Update(GameTime gameTime);
}
public abstract class ScreenElement: IScreenElement
{
    public Vector2 ScreenPosition {get; set; }
    private string SpriteName {get; set; }
    public Sprite Sprite {get; }
    public virtual Rectangle SpriteRectangle {get => new((int)ScreenPosition.X, (int)ScreenPosition.Y, Helper.TileWidth, Helper.TileHeight ); }
    public ScreenElement() // will eventually eliminate
    {
        Sprite = new();
    }
    public ScreenElement(Vector2 position, string name, string atlasName)
    {
        ScreenPosition = position;
        SpriteName = name;
        TextureAtlas atlas = TextureAtlas.FromFile(Content, atlasName);
        Sprite = atlas.CreateAnimatedSprite(SpriteName);
        Sprite.Scale = Helper.Scale;
    }
    public ScreenElement(Vector2 position, TextureRegion textureRegion)
    {
        ScreenPosition = position;
        SpriteName = $"Tile {position}";
        Sprite = new()
        {
            Region = textureRegion,
            Scale = Helper.Scale
        };
    }
    public ScreenElement(Vector2 position, string text)
    {
        ScreenPosition = position;
        SpriteName = text;
    }
    public virtual void Draw(SpriteBatch spriteBatch)
    {
        Sprite.Draw(spriteBatch, ScreenPosition);
    }
    public event OnSelectEventHandler<SelectEventArgs> OnSelect;
    protected virtual void Select()
    {
        if (SpriteRectangle.Contains(Core.Input.Mouse.Position) && Core.Input.Mouse.WasButtonJustPressed(MouseButton.Left))
        {
            SelectEventArgs args = new("Hello");
            OnSelect?.Invoke(this, args);
        }
    }
    public virtual void Hover()
    {
        if (SpriteRectangle.Contains(Core.Input.Mouse.Position))
        {
            Sprite.Color = Color.Green;
        }
    }
    public virtual void Update(GameTime gameTime)
    {
        Hover();
        Select();
    }
}