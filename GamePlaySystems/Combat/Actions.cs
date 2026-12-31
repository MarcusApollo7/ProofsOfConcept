using Microsoft.Xna.Framework;
using System.Collections.Generic;
using TheUnbornQueen.GamePlaySystems.Character;

namespace TheUnbornQueen.GamePlaySystems.Combat;

public enum ActionEffect
{
    physical
}

public abstract class GameAction(string name, string description, ActionEffect action, float baseStrength, Dictionary<Point, float> pattern)
{
    public string ActionName { get; } = name;
    public string ActionDescription { get; } = description;
    public ActionEffect ActionType { get; } = action;
    public float BaseActionStrength { get; } = baseStrength;
    private readonly Dictionary<Point, float> _pattern = pattern;

    public Dictionary<Point, float> GetPattern(CharacterDirection characterDirection)
    {
        Dictionary<Point, float> rotatedPattern = [];
        int cosine;
        int sine;
        switch (characterDirection)
        {
            case CharacterDirection.Up:
                cosine = 1;
                sine = 0;
                break;
            case CharacterDirection.Right:
                cosine = 0;
                sine = 1;
                break;
            case CharacterDirection.Down:
                cosine = -1;
                sine = 0;
                break;
            case CharacterDirection.Left:
                cosine = 0;
                sine = -1;
                break;
            default:
                cosine = 1;
                sine = 0;
                break;
        }

        foreach (var (tile, multiplier) in _pattern)
        {
            Point rotatedPoint = new(
                tile.X * cosine - tile.Y * sine,
                tile.X * sine + tile.Y * cosine);
            rotatedPattern[rotatedPoint] = multiplier;
        }

        return rotatedPattern;
    }
}

public class Attack(string name, string description, ActionEffect actionType, float baseStrength, Dictionary<Point, float> pattern)
    : GameAction(name, description, actionType, baseStrength, pattern)
{
    public string Id { get; init; }
}
