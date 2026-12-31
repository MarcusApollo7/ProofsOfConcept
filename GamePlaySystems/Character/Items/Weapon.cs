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
    public string Id { get; }
    public Attack[] Attacks { get; }
    public Dictionary<string, float> WeaponStats { get; }

    public Weapon(string id, string name, string description, Attack[] attacks, Dictionary<string, float> weaponStats)
    {
        Id = id;
        Name = name;
        Description = description;
        Attacks = attacks;
        WeaponStats = weaponStats;
    }
}
