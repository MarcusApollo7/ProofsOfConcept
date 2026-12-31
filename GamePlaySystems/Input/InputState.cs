using System;
using Microsoft.Xna.Framework;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.CoreSystems.Input;
using TheUnbornQueen.GamePlaySystems.Character;

namespace TheUnbornQueen.GamePlaySystems.Input;

public abstract class InputState
{
    public virtual void EnterState() { }
    public abstract void UpdateState(GameTime gameTime, ISelectable? selectedItem);
    public virtual void ExitState() { }
}
public class InputLocked: InputState
{
    public override void UpdateState(GameTime gameTime, ISelectable? selectedItem)
    {
    }
}
public class InputActive(Action<BaseCharacter> attackAction): InputState
{
    public override void UpdateState(GameTime gameTime, ISelectable? selectedItem)
    {
        if (selectedItem is BaseCharacter character && character.CombatTeam == TeamEnum.Party && character.CanAcceptPlayerInput?.Invoke() == true)
        {
            if (Core.Input.WasActionJustPressed(InputAction.RotateLeft))
            {
                character.RotateLeft();
                return;
            }

            if (Core.Input.WasActionJustPressed(InputAction.RotateRight))
            {
                character.RotateRight();
                return;
            }

            if (Core.Input.WasActionJustPressed(InputAction.Attack))
            {
                attackAction(character);
                return;
            }
        }

        selectedItem?.HandleInput();
    }
}

