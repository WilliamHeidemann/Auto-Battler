using UnityEngine;

namespace BattleSimulation;

public static class UnitFactory
{
    public static Unit CreateWeakMelee(
        Alignment alignment,
        Vector2 position,
        float moveSpeed = 3f)
    {
        Sword sword = new(timeBetweenAttacks: 1.4f, damage: 10f, range: 1.5f);
        MeleeCombat strategy = new(sword);

        return new Unit(
            health: 40,
            alignment: alignment,
            position: position,
            moveSpeed: moveSpeed,
            actStrategy: strategy);
    }

    public static Unit CreateStrongMelee(
        Alignment alignment,
        Vector2 position,
        float moveSpeed = 4.5f)
    {
        Sword sword = new(timeBetweenAttacks: 0.75f, damage: 35f, range: 2.2f);
        MeleeCombat strategy = new(sword);

        return new Unit(
            health: 150,
            alignment: alignment,
            position: position,
            moveSpeed: moveSpeed,
            actStrategy: strategy);
    }
}