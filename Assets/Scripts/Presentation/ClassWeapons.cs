using System;
using Simulation;
using Simulation.Models.Enums;

namespace Presentation;

public static class ClassWeapons
{
    public static WeaponType Get(Class @class)
    {
        return @class switch
        {
            Class.Warrior => WeaponType.Sword,
            Class.Rogue => WeaponType.Dagger,
            Class.Hunter => WeaponType.Bow,
            Class.Healer => WeaponType.Staff,
            _ => throw new ArgumentOutOfRangeException(nameof(@class), @class, null)
        };
    }
}