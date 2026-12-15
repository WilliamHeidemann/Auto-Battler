using Simulation;
using Simulation.Abilities;
using Simulation.Models;
using Simulation.Models.Enums;
using Simulation.Strategies;
using UnityEngine;

namespace BattleSimulation;

public static class UnitFactory
{
    public static Unit CreateWeakMelee(
        Alignment alignment,
        Vector2 position)
    {
        Weapon weapon = new(timeBetweenAttacks: .6f, damage: 3f, range: 1.5f);
        MeleeStrategy strategy = new(weapon, [new WeaponHit(weapon)]);

        Unit weakMelee = new(
            alignment: alignment,
            position: position,
            actStrategy: strategy,
            @class: Class.Warrior);
        
        return weakMelee;
    }

    public static Unit CreateStrongMelee(
        Alignment alignment,
        Vector2 position)
    {
        Weapon weapon = new(timeBetweenAttacks: .5f, damage: 10f, range: 2.2f);
        MeleeStrategy strategy = new(weapon, [new WeaponHit(weapon)]);

        Unit strongMelee = new(
            alignment: alignment,
            position: position,
            actStrategy: strategy,
            @class: Class.Warrior);
        
        return strongMelee;
    }
}