using Simulation;
using Simulation.Models;
using Simulation.Models.Enums;
using Simulation.Strategies;
using UnityEngine;

namespace BattleSimulation;

public static class UnitFactory
{
    public static Unit CreateWeakMelee(
        Alignment alignment,
        Vector2 position,
        float moveSpeed = 3f)
    {
        Weapon weapon = new(timeBetweenAttacks: .6f, damage: 3f, range: 1.5f);
        WeaponStrategy strategy = new(weapon);

        return new Unit(
            health: 40,
            alignment: alignment,
            position: position,
            moveSpeed: moveSpeed,
            actStrategy: strategy,
            @class: Class.Warrior);
    }

    public static Unit CreateStrongMelee(
        Alignment alignment,
        Vector2 position,
        float moveSpeed = 4.5f)
    {
        Weapon weapon = new(timeBetweenAttacks: 2f, damage: 10f, range: 2.2f);
        WeaponStrategy strategy = new(weapon);

        return new Unit(
            health: 150,
            alignment: alignment,
            position: position,
            moveSpeed: moveSpeed,
            actStrategy: strategy,
            @class: Class.Warrior);
    }
}