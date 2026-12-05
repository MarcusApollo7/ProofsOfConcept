using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TheUnbornQueen.CoreSystems.Graphics;

public interface ICoreUIManager
{
    public void Draw(SpriteBatch spriteBatch);
    public void Update(GameTime gameTime);
}