using Microsoft.Xna.Framework;
using TheUnbornQueen.CoreSystems.Graphics;
using TheUnbornQueen.CoreSystems.Graphics.GUI;

namespace TheUnbornQueen.GamePlaySystems.Input;

public class InputHandler
{
    private InputState _currentInputState;
    public InputState InputState => _currentInputState;
    private GUIComponent SelectedElement { get; set; }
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
    public void SubscribeToSelect(GUIComponent sender, SelectEventArgs e)
    {
        SelectedElement = sender;
    }
}