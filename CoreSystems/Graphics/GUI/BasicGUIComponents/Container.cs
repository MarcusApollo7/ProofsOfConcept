using Microsoft.Xna.Framework;
using System;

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
        int safeWidth = Math.Max(1, width);
        int safeHeight = Math.Max(1, height);

        SizeMode = SizeMode.Absolute;
        AlignmentToParentX = HorizontalAlignment.Left;
        AlignmentToParentY = VerticalAlignment.Top;
        LocalPosition = new Point(x, y);
        AbsoluteSize = new Point(safeWidth, safeHeight);
    }
}
