using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheUnbornQueen.CoreSystems.Graphics;

namespace TheUnbornQueen.GamePlaySystems;

public interface IContext
{
    public List<ScreenElement> ScreenElements { get;  }
}
