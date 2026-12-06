using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI;

public class SceneComponent: GUIComponent
{
    protected IGUIContext Context { get; }
    public SceneComponent(IGUIContext context) : base()
    {
        Context = context;
    }
}
