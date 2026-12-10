using Microsoft.Xna.Framework;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;

public class Container : GUIComponent
{
    public Container(Color backgroundColor, float xscale, float yscale) : base(0, 0, xscale, yscale)
    {
        BackgroundColor = backgroundColor;

    }
    public Container(Color backgroundColor, int xdim, int ydim) : base(0, 0, xdim, ydim)
    {
        BackgroundColor = backgroundColor;
    }
}
