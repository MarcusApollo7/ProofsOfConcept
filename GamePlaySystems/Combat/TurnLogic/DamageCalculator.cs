using System;

namespace TheUnbornQueen.GamePlaySystems.Combat.TurnLogic;

public class DamageCalculator
{
    public void DealDamageToDefender(BaseCombatant attacker, Act act, CombatElement defender)
    {
        if (act.Action is Attack attack)
        {   
            for(int i = 0; i < attack.DmgToTiles.Length; i++)
            {
                if (defender.TileLocation.Equals(act.TilesActedUpon[i]))
                {
                    float dmg = (attacker.AttackRating - defender.DefenseRating) * attack.DmgToTiles[i];
                    defender.ChangeHealth(-dmg);
                }
            }
        }
        else
            throw new ArgumentException("act must be an Attack");
    }
}