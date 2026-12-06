using System.Collections.Generic;
using TheUnbornQueen.CoreSystems.Graphics;

namespace TheUnbornQueen.GamePlaySystems.Combat;

public class BattleState
{
    public int TurnNum {get; }
    public List<CombatElement> CombatElements { get; }
    public List<BaseCombatant> Combatants {get
        {
            List<BaseCombatant> output = [];
            foreach(CombatElement combatElement in CombatElements)
            {
                if (combatElement is BaseCombatant combatant)
                {
                    output.Add(combatant);
                }
            }
            return output;
        }
    }
    public List<PlayerCombatant> PlayerTeam
    {
        get
        {
            List<PlayerCombatant> output = [];
            foreach(BaseCombatant combatant in Combatants)
            {
                if (combatant is PlayerCombatant player)
                    output.Add(player);
            }
            return output;
        }
    }
    public List<NonPlayerCombatant> EnemyTeam
    {
        get
        {
            List<NonPlayerCombatant> output = [];
            foreach(BaseCombatant combatant in Combatants)
            {
                if (combatant is NonPlayerCombatant enemy)
                    output.Add(enemy);
            }
            return output;
        }
    }
}
