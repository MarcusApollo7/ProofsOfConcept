using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using TheUnbornQueen.CoreSystems.OverworldMap;
using TheUnbornQueen.GamePlaySystems.Character;
using TheUnbornQueen.GamePlaySystems.OverworldMap;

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
    private readonly Dictionary<Point, float> Pattern = pattern;
    public Dictionary<Point, float> GetPattern(CharacterDirection characterDirection)
    {
        Dictionary<Point, float> rotatedPattern = [];
        int cosAngle;
        int sinAngle;
        switch (characterDirection)
        {
            case CharacterDirection.Up:
                cosAngle = 1;
                sinAngle = 0;
                break;
            case CharacterDirection.Right:
                cosAngle = 0;
                sinAngle = 1;
                break;
            case CharacterDirection.Down:
                cosAngle = -1;
                sinAngle = 0;
                break;
            case CharacterDirection.Left:
                cosAngle = 0;
                sinAngle = -1;
                break;
            default:
                cosAngle = 1;
                sinAngle = 0;
                break;
        }
        foreach(var (tile, multiplier) in Pattern)
        {
            Point rotatedPoint = new(tile.X * cosAngle - tile.Y * sinAngle, tile.X * sinAngle + tile.Y * cosAngle);
            rotatedPattern[rotatedPoint] = multiplier;
        }
        return rotatedPattern;
    }
}

public class Attack(string name, string description, ActionEffect actionType, float baseStrength, Dictionary<Point, float> pattern): GameAction(name, description, actionType, baseStrength, pattern)
{

}