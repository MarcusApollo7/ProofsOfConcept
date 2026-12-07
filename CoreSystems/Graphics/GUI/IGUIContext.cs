using System.Collections.Generic;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI;

public interface IGUIContext
{
    
}

public class GUIContext: IGUIContext
{
    List<GUIComponent> Components { get;  }
    public GUIContext(List<GUIComponent> components)
    {
        Components = components;
    }
}
