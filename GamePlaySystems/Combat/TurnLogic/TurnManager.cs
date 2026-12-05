using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using TheUnbornQueen.CoreSystems.Graphics;
using TheUnbornQueen.GamePlaySystems.OverworldMap;

namespace TheUnbornQueen.GamePlaySystems.Combat.TurnLogic;

public static class TurnManagerListExtensions
{
    public static List<BaseCombatant> GetCombatants(this List<CombatElement> combatElements)
    {
        List<BaseCombatant> output = [];
        foreach (CombatElement combatElement in combatElements)
        {
            if (combatElement is BaseCombatant combatant)
            {
                output.Add(combatant);
            }
        }
        return output;
    }
    public static List<BaseCombatant> SplitByTeam(this List<BaseCombatant> combatants, TeamEnum team)
    {
        List<BaseCombatant> output = [];
        foreach (BaseCombatant combatant in combatants)
        {
            if (combatant.Team == team)
                output.Add(combatant);
        }
        return output;
    }
}

// TurnManger handles all the logic of the Combat System
public class TurnManager
{
    private BattleStateEnum BattleState;
    private readonly DamageCalculator _calculator = new();
    private List<CombatElement> CombatElements { get; }
    private List<BaseCombatant> Combatants => CombatElements.GetCombatants();
    private List<BaseCombatant> EnemySide => Combatants.SplitByTeam(TeamEnum.Enemy);
    private int DownedEnemies = 0;
    private List<BaseCombatant> AllySide => Combatants.SplitByTeam(TeamEnum.Ally);
    private List<BaseCombatant> PlayerSide => Combatants.SplitByTeam(TeamEnum.Player);
    private int DownedPlayers = 0;
    public Queue<Act> ActionQueue { get;  }
    // Public Methods
    public void Initialize(List<ScreenElement> screenElements)
    {
        foreach (CombatElement combatElement in CombatElements)
        {
            if (combatElement is BaseCombatant combatant)
            {
                CombatElements.Add(combatant);
            }
        }
    }
    public void Update(GameTime gameTime)
    {
        if (BattleState == BattleStateEnum.EnemyTurn)
            TakeEnemyTurn();
        if (BattleState == BattleStateEnum.AllyTurn)
            TakeAllyTurn();
        if (BattleState == BattleStateEnum.PlayerTurn)
        {

        }
        CheckForCombatOver();
    }
    // Private Methods
    private void TakeEnemyTurn()
    {
        foreach (NonPlayerCombatant npc in EnemySide)
        {
            List<BaseCombatant> combatants = PlayerSide.Concat(AllySide).ToList();
            List<Act> acts = npc.TakeTurn(combatants);
            ImplementAction(acts);
        }
    }
    private void TakeAllyTurn()
    {
        foreach (NonPlayerCombatant npc in AllySide)
        {
            List<Act> acts = npc.TakeTurn(EnemySide);
            ImplementAction(acts);
        }
    }
    private void CheckForCombatOver()
    {
        if (DownedEnemies == EnemySide.Count || DownedPlayers == PlayerSide.Count)
        {
            BattleState = BattleStateEnum.BattleOver;
        }
    }
    private void ImplementAction(List<Act> acts)
    {
        foreach(Act act in acts)
        {
            ActionQueue.Enqueue(act);
        }
    }
    private BattleStateEnum Advance(BattleStateEnum state)
    {
        switch (state)
        {
            case BattleStateEnum.EnemyTurn:
                return BattleStateEnum.AllyTurn;
            case BattleStateEnum.AllyTurn:
                return BattleStateEnum.PlayerTurn;
            case BattleStateEnum.PlayerTurn:
                return BattleStateEnum.EnemyTurn;
            default:
                return state;

        }
    }
}
