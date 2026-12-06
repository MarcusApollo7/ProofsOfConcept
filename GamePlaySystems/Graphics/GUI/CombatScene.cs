using Microsoft.Xna.Framework;
using TheUnbornQueen.CoreSystems.Graphics.GUI;

namespace TheUnbornQueen.GamePlaySystems.Graphics.GUI;

public class CombatScene(IGUIContext GUIcontext): SceneComponent(GUIcontext)
{
    public override void Initialize()
    {
        Point ScaledSize = (Size.ToVector2() * .7f).ToPoint();
        AddChild(new GUICombatRoot(this, LocalPosition, ScaledSize));
        base.Initialize();
    }
}
