using System;
using POCLibrary.Combat.Actions;
using POCLibrary.Combat.Contracts;
using POCLibrary.Combat.Logic;
using POCLibrary.Combat.Graphics;

namespace POCLibrary.Combat.Managers;

public class DamageCalculator
{
    public void DealDamageToDefender(IAttacker attacker, Act act, CombatElement defender)
    {
        if (act.Action is Attack attack)
        {   
            for(int i = 0; i < attack.DmgToTiles.Length; i++)
            {
                if (defender.TileLocation == act.TilesActedUpon[i])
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