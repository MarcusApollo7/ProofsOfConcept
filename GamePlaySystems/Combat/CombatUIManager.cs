using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheUnbornQueen.CoreSystems.Graphics;

namespace TheUnbornQueen.GamePlaySystems.Combat;

public class CombatUIManager(List<ScreenElement> screenElements): ICoreUIManager
{
    public Texture2D _whiteRectangle;
    private List<ScreenElement> ScreenElements { get; set; } = screenElements;
    public void Initialize(GraphicsDevice graphicsDevice)
    {
        _whiteRectangle = new Texture2D(graphicsDevice, 1, 1);
        _whiteRectangle.SetData([Color.White]);

    }
    public void Draw(SpriteBatch spriteBatch)
    {
        foreach(ScreenElement element in ScreenElements)
            element.Draw(spriteBatch);
    }
    public void Update(GameTime gameTime)
    {
        foreach(ScreenElement element in ScreenElements)
        {
            element.Update(gameTime);
        }
    }
}