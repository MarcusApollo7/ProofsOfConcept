using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;

public class Container : GUIComponent
{
    public Container(Color backgroundColor, GUIComponent parent, Point position, Vector2 scaleToParent) : base(parent, position, scaleToParent)
    {
        BackgroundColor = backgroundColor;

    }
    public Container(Color backgroundColor, GUIComponent parent, Point position, Point absoluteSize) : base(parent, position, absoluteSize)
    {
        BackgroundColor = backgroundColor;
    }
}
