using System.Collections.Generic;
using TheUnbornQueen.GamePlaySystems.Combat;

namespace TheUnbornQueen.GamePlaySystems.Character.Items;

public interface IWeapon
{
    Attack[] Attacks {get; }
    Dictionary<string, float> WeaponStats {get; }
}


public class Weapon: ItemBase, IWeapon
{
    
    public Attack[] Attacks { get; set; }
    public Dictionary<string, float> WeaponStats {get; }
    public Weapon(string name, Attack[] attacks)
    {
        Name = name;
        Attacks = attacks;
        WeaponStats = CharacterItemsConstants.BasicSwordStats;
    }
}