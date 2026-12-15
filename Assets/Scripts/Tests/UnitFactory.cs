using Domain.Abilities;
using Domain.Models;
using Domain.Models.Enums;
using Domain.TargetStrategies;
using Presentation;
using UnityEngine;

namespace Tests;

public static class UnitFactory
{
    public static Unit CreateWeakMelee(
        Alignment alignment,
        Vector2 position)
    {
        Weapon weapon = new(timeBetweenAttacks: .6f, damage: 3f, range: 1.5f, WeaponType.Sword);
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
        Weapon weapon = new(timeBetweenAttacks: .5f, damage: 10f, range: 2.2f, WeaponType.Sword);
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