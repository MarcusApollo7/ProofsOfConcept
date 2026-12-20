using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using Microsoft.Xna.Framework;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.CoreSystems.Audio;
using TheUnbornQueen.GamePlaySystems.Character;

namespace TheUnbornQueen.GamePlaySystems.Combat;

public static class CombatResolver
{
    public static List<Point> GetAttackTiles(BaseCharacter attacker, Attack attack)
    {
        return [.. GetEffectivePattern(attacker, attack)
            .Keys
            .Select(offset => attacker.Location + offset)];
    }
    public static bool TryUseAttack(BaseCharacter attacker, Attack attack, IEnumerable<BaseCharacter> characters)
    {
        Dictionary<Point, float> pattern = GetEffectivePattern(attacker, attack);
        if (!attacker.IsAlive || attacker.IsMoving || attacker.HasAttackedThisTurn || pattern.Count == 0)
            return false;

        bool hit = false;

        foreach (BaseCharacter target in characters)
        {
            if (!target.IsAlive)
                continue;

            Point offset = target.Location - attacker.Location;
            if (pattern.TryGetValue(offset, out float multiplier))
            {
                target.TakeDamage(attack.BaseActionStrength * multiplier);
                hit = true;
                Core.Audio.QueueSound(SoundId.AttackHit);
            }
        }

        // A committed attack spends the attack action even when no target is hit.
        attacker.MarkAttackUsed();
        if (!hit)
            Core.Audio.QueueSound(SoundId.AttackMiss);

        return true;
    }
    private static Dictionary<Point, float> GetEffectivePattern(BaseCharacter attacker, Attack attack)
    {
        return attack.GetPattern(attacker.Facing)
            .Where(pattern => attack.BaseActionStrength * pattern.Value > 0f)
            .ToDictionary(pattern => pattern.Key, pattern => pattern.Value);
    }
}
