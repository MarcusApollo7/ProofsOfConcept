using Microsoft.Xna.Framework;

namespace TheUnbornQueen.GamePlaySystems.Input;

public abstract class InputState
{
    public virtual void EnterState() { }
    public abstract void UpdateState(GameTime gameTime);
    public virtual void ExitState() { }
}
public class InputLocked: InputState
{
    public override void UpdateState(GameTime gameTime)
    {
        return; 
    }
}
public class InputActive: InputState
{
    public override void UpdateState(GameTime gameTime)
    {
        
    }
}
