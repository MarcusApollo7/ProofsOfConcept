
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Linq;
using TheUnbornQueen.GamePlaySystems.Character;

namespace TheUnbornQueen.GamePlaySystems.Combat;

public class TurnManager
{
    readonly List<BaseCharacter> _characters = [];
    private int _activeIndex;
    public BaseCharacter ActiveCharacter => _characters[_activeIndex];
    public void Start(List<BaseCharacter> characters)
    {
        _characters.Clear();
        _characters.AddRange(characters);
        _activeIndex = 0;
        BeginTurn();
    }
    public void Update(GameTime gameTime)
    {
        if (_characters.Count == 0)
            return;

        BaseCharacter active = ActiveCharacter;
        active.UpdateMovement(gameTime);

        // NPCs act once when their turn starts. Advance after their movement ends.
        if (active.Team == TeamEnum.Enemy && !active.IsMoving)
            EndTurn();
    }
    public void EndTurn()
    {
        if (_characters.Count == 0 || ActiveCharacter.IsMoving)
            return;

        _activeIndex = (_activeIndex + 1) % _characters.Count;
        BeginTurn();
    }
    public void BeginTurn()
    {
        BaseCharacter active = ActiveCharacter;
        active.ResetMovementForNewTurn();

        if (active.Team == TeamEnum.Enemy)
        {
            BaseCharacter target = _characters.FirstOrDefault(character => character.Team == TeamEnum.Party);

            if (target != null)
                active.TryMoveToward(target);
        }
    }
    public bool CanPlayerMove(BaseCharacter character) => _characters.Count > 0 && ReferenceEquals(ActiveCharacter, character) && character.Team == TeamEnum.Party;
}
