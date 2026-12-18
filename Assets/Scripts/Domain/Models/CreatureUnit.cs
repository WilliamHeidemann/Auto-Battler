using Domain.Combat.Abilities;
using Domain.Combat.TargetStrategies;
using Domain.Models.Enums;
using UnityEngine;

namespace Domain.Models;

public static class CreatureUnit
{
    public static Unit Create(Vector2 position, Weapon weapon)
    {
        Unit unit = new(Alignment.Evil, position, new FindNearestEnemy(),
            new Stats
            {
                Stamina = 6,
                AttackPower = 5,
                SpellPower = 5
            });
        unit.Inventory.Content.Add(weapon);
        return unit;
    }
}
