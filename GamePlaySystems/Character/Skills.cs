using System;
using System.Collections.Generic;

namespace TheUnbornQueen.GamePlaySystems.Character;

public enum AttributeType
{
    Physical,
    Mental,
    Social,
    Monal
}

public enum SkillTypes
{
    Armor,
    Art,
    Astergraphy,
    Axes,
    Banking,
    Barter,
    Biology,
    Chemistry,
    Cooking,
    CurvedSwords,
    Daggers,
    Education,
    Fashion,
    FistWeapons,
    Gaming,
    Guns,
    Hammer,
    History,
    Intimidation,
    Linguistics,
    Magic,
    Martial,
    Materials,
    Mathematics,
    Music,
    Navigation,
    Perception,
    Persuasion,
    Philosophy,
    Physics,
    Piloting,
    Politics,
    Psychology,
    Religion,
    Spears,
    StraightSwords,
    ThrustingSwords,
    Whips,
}


public class SkillModifier(SkillModType type, float value)
{
    public SkillModType ModifierType = type;
    public float ModValue = value;
    public float ApplyModifier(float currentStatValue)
    {
        switch (ModifierType)
        {
            case SkillModType.add:
                return currentStatValue + ModValue;
            case SkillModType.mult:
                return currentStatValue * ModValue;
            case SkillModType.max:
                return Math.Min(currentStatValue, ModValue);
            case SkillModType.min:
                return Math.Max(currentStatValue, ModValue);
            default:
                return currentStatValue;
        }
    }
}

public enum SkillModType
{
    add, // adds skillMod Value to input
    mult, // multiplies skillMod Value to input
    max, // sets cap of input at skillMod Value
    min // sets floor of input at skillMod Value
}