using Microsoft.Xna.Framework;
using TheUnbornQueen.CoreSystems.Input;

namespace TheUnbornQueen.GamePlaySystems.Input;

public class InputHandler
{
    private InputState _currentInputState;
    public InputState InputState => _currentInputState;
    public void ChangeState(InputState newState)
    {
        if (newState == null || ReferenceEquals(_currentInputState, newState))
            return;

        _currentInputState?.ExitState();
        _currentInputState = newState;
        _currentInputState.EnterState();
    }
    public void Update(GameTime gameTime, ISelectable? selectedItem)
    {
        _currentInputState?.UpdateState(gameTime, selectedItem);
    }
}
