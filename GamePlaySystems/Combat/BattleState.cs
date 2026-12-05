using System.Collections.Generic;
using TheUnbornQueen.CoreSystems.Graphics;
using TheUnbornQueen.GamePlaySystems.OverworldMap;

namespace TheUnbornQueen.GamePlaySystems.Combat;

public class BattleState
{
    public int TurnNum {get; }
    public List<ScreenElement> ScreenElements {get; set; }
    public List<CombatElement> CombatElements
    {
        get
        {
            List<CombatElement> output = [];
            foreach(ScreenElement element in ScreenElements)
            {
                if (element is CombatElement ce)
                    output.Add(ce);
            }
            return output;
        }
    }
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
