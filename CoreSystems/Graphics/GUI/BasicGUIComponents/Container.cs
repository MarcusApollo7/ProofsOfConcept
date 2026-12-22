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

    public void SetBounds(int x, int y, int width, int height)
    {
        System.ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        System.ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        SizeMode = SizeMode.Absolute;
        AlignmentToParentX = HorizontalAlignment.Left;
        AlignmentToParentY = VerticalAlignment.Top;
        LocalPosition = new Point(x, y);
        AbsoluteSize = new Point(width, height);
    }
}
