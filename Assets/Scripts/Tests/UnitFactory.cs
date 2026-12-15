using Simulation.Abilities;
using Simulation.Models;
using Simulation.Models.Enums;
using Simulation.TargetStrategies;
using UnityEngine;

namespace Tests;

public static class UnitFactory
{
    public static Unit CreateWeakMelee(
        Alignment alignment,
        Vector2 position)
    {
        Weapon weapon = new(timeBetweenAttacks: .6f, damage: 3f, range: 1.5f);
        ITargetStrategy targetStrategy = new FindNearestEnemy();
        IAbility ability = new WeaponHit(weapon);

        Unit weakMelee = new(
            alignment: alignment,
            position: position,
            @class: Class.Warrior,
            ability,
            targetStrategy);
        
        return weakMelee;
    }

    public static Unit CreateStrongMelee(
        Alignment alignment,
        Vector2 position)
    {
        Weapon weapon = new(timeBetweenAttacks: .5f, damage: 10f, range: 2.2f);
        ITargetStrategy targetStrategy = new FindNearestEnemy();
        IAbility ability = new WeaponHit(weapon);

        Unit strongMelee = new(
            alignment: alignment,
            position: position,
            @class: Class.Warrior,
            ability,
            targetStrategy);
        
        return strongMelee;
    }
}