using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
