using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI;

public class GUIManager
{
    public readonly static Texture2D _whiteRectangle = new Texture2D(Core.GraphicsDevice, 1, 1);
    public GUIManager()
    {
        _whiteRectangle.SetData([Color.White]);
    }
}
