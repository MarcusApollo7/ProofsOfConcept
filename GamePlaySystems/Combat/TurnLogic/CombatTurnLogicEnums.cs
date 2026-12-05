namespace TheUnbornQueen.GamePlaySystems.Combat.TurnLogic;

public enum CharacterDirection
{
    Up = 0,
    Right = 1,
    Down = 2,
    Left = 3,
}

public enum TeamEnum
{
    Player,
    Enemy,
    Ally
}
public enum BattleStateEnum
{
    EnemyTurn,
    PlayerTurn,
    AllyTurn,
    BattleOver
}