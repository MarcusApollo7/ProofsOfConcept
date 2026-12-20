using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using TheUnbornQueen.GamePlaySystems.Character;

namespace TheUnbornQueen.GamePlaySystems.Combat;

public sealed class CombatActionController(TurnManager turnManager, IEnumerable<BaseCharacter> characters)
{
    private readonly TurnManager _turnManager = turnManager;
    private readonly IEnumerable<BaseCharacter> _characters = characters;
    private BaseCharacter? _pendingAttacker;
    private Attack? _pendingAttack;
    private Point _pendingAttackerLocation;
    private CharacterDirection _pendingAttackerFacing;
    private readonly List<Point> _pendingAttackTiles = [];

    public IReadOnlyList<Point> PendingAttackTiles => _pendingAttackTiles;

    public bool PressPrimaryAttack(BaseCharacter attacker)
    {
        if (!_turnManager.CanPlayerMove(attacker) ||
            !attacker.IsAlive ||
            attacker.IsMoving ||
            attacker.HasAttackedThisTurn)
        {
            ClearAttackPreview();
            return false;
        }

        if (ReferenceEquals(_pendingAttacker, attacker) && _pendingAttack != null)
        {
            bool usedAttack = CombatResolver.TryUseAttack(attacker, _pendingAttack, _characters);
            ClearAttackPreview();
            return usedAttack;
        }

        ClearAttackPreview();
        Attack? attack = attacker.GetAttack();
        if (attack == null)
            return false;

        List<Point> attackTiles = CombatResolver.GetAttackTiles(attacker, attack);
        if (attackTiles.Count == 0)
            return false;

        _pendingAttacker = attacker;
        _pendingAttack = attack;
        _pendingAttackerLocation = attacker.Location;
        _pendingAttackerFacing = attacker.Facing;
        _pendingAttackTiles.AddRange(attackTiles.Distinct());
        return false;
    }

    public void UpdatePreview(BaseCharacter? selectedCharacter)
    {
        if (_pendingAttacker != null &&
            (!ReferenceEquals(selectedCharacter, _pendingAttacker) ||
             !_turnManager.CanPlayerMove(_pendingAttacker) ||
             !_pendingAttacker.IsAlive ||
             _pendingAttacker.IsMoving ||
             _pendingAttacker.Location != _pendingAttackerLocation ||
             _pendingAttacker.Facing != _pendingAttackerFacing))
        {
            ClearAttackPreview();
        }
    }

    public void ClearAttackPreview()
    {
        _pendingAttacker = null;
        _pendingAttack = null;
        _pendingAttackTiles.Clear();
    }
}
