
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Linq;
using TheUnbornQueen.GamePlaySystems.Character;

namespace TheUnbornQueen.GamePlaySystems.Combat;

public class TurnManager
{
    private readonly List<BaseCharacter> _characters = [];
    private int _activeIndex;
    public BaseCharacter? ActiveCharacter =>
        _characters.Count > 0 && !IsCombatOver ? _characters[_activeIndex] : null;
    public bool IsCombatOver =>
        !_characters.Any(character => character.IsAlive && character.CombatTeam == TeamEnum.Enemy) ||
        !_characters.Any(character => character.IsAlive && character.CombatTeam != TeamEnum.Enemy);
    public void Start(List<BaseCharacter> characters)
    {
        _characters.Clear();
        _characters.AddRange(characters);
        _activeIndex = 0;
        BeginTurn();
    }
    public void Update(GameTime gameTime)
    {
        BaseCharacter? active = ActiveCharacter;
        if (active == null)
            return;

        if (!active.IsAlive)
        {
            EndTurn();
            return;
        }

        active.UpdateMovement(gameTime);

        // Enemies attack if a target is within their equipped attack pattern, then end their turn.
        if (active.CombatTeam == TeamEnum.Enemy && !active.IsMoving)
        {
            BaseCharacter? target = _characters.FirstOrDefault(
                character => character.IsAlive && character.CombatTeam != TeamEnum.Enemy);
            Attack? attack = active.GetAttack();

            if (target != null && attack != null)
            {
                active.FaceToward(target);
                if (CombatResolver.GetAttackTiles(active, attack).Contains(target.Location))
                    CombatResolver.TryUseAttack(active, attack, _characters);
            }

            EndTurn();
        }
    }
    public void EndTurn()
    {
        BaseCharacter? active = ActiveCharacter;
        if (active == null || active.IsMoving)
            return;

        for (int offset = 1; offset <= _characters.Count; offset++)
        {
            int nextIndex = (_activeIndex + offset) % _characters.Count;
            if (!_characters[nextIndex].IsAlive)
                continue;

            _activeIndex = nextIndex;
            BeginTurn();
            return;
        }
    }
    public void BeginTurn()
    {
        BaseCharacter? active = ActiveCharacter;
        if (active == null || !active.IsAlive)
            return;

        active.ResetMovementForNewTurn();

        if (active.CombatTeam == TeamEnum.Enemy)
        {
            BaseCharacter? target = _characters.FirstOrDefault(
                character => character.IsAlive && character.CombatTeam != TeamEnum.Enemy);

            if (target != null)
                active.TryMoveToward(target);
        }
    }
    public bool CanPlayerMove(BaseCharacter character) =>
        !IsCombatOver &&
        ReferenceEquals(ActiveCharacter, character) &&
        character.IsAlive &&
        character.CombatTeam == TeamEnum.Party;
}
