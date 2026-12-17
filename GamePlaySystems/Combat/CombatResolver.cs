using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using TheUnbornQueen.GamePlaySystems.Character;

namespace TheUnbornQueen.GamePlaySystems.Combat;

public static class CombatResolver
{
    public static List<Point> GetAttackTiles(BaseCharacter attacker, Attack attack)
    {
        Dictionary<Point, float> pattern = attack.GetPattern(attacker.Facing);
        List<Point> tiles = [];
        foreach (var (offset, multiplier) in pattern)
        {
            if (attack.BaseActionStrength * multiplier > 0f)
                tiles.Add(attacker.Location + offset);
        }

        return tiles;
    }

    public static bool TryUseAttack(BaseCharacter attacker, Attack attack, IEnumerable<BaseCharacter> characters)
    {
        if (!attacker.IsAlive || attacker.IsMoving || attacker.HasAttackedThisTurn)
            return false;

        Dictionary<Point, float> pattern = attack.GetPattern(attacker.Facing);
        if (!pattern.Values.Any(multiplier => attack.BaseActionStrength * multiplier > 0f))
            return false;

        foreach (BaseCharacter target in characters)
        {
            if (!target.IsAlive || !AreHostile(attacker, target))
                continue;

            Point offset = target.Location - attacker.Location;
            if (pattern.TryGetValue(offset, out float multiplier) && attack.BaseActionStrength * multiplier > 0f)
                target.TakeDamage(attack.BaseActionStrength * multiplier);
        }

        attacker.MarkAttackUsed();
        return true;
    }

    private static bool AreHostile(BaseCharacter first, BaseCharacter second)
    {
        return (first.Team == TeamEnum.Enemy) != (second.Team == TeamEnum.Enemy);
    }
}
