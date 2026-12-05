using Microsoft.Xna.Framework;
using TheUnbornQueen.CoreSystems.Graphics;

namespace TheUnbornQueen.GamePlaySystems.Input;

public class InputHandler
{
    private InputState _currentInputState;
    public InputState InputState => _currentInputState;
    private ScreenElement SelectedElement { get; set; }
    public void ChangeState(InputState newState)
    {
        if (newState == null || ReferenceEquals(_currentInputState, newState))
            return;

        _currentInputState?.ExitState();
        _currentInputState = newState;
        _currentInputState.EnterState();
    }
    public void Update(GameTime gameTime)
    {
        _currentInputState?.UpdateState(gameTime);
    }
    public void SubscribeToSelect(ScreenElement sender, SelectEventArgs e)
    {
        SelectedElement = sender;
    }
}