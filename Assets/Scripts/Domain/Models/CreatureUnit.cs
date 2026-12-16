using Domain.Combat.Abilities;
using Domain.Combat.TargetStrategies;
using Domain.Models.Enums;
using UnityEngine;

namespace Domain.Models;

public static class CreatureUnit
{
    public static Unit Create(Vector2 position, Weapon weapon) =>
        new(Alignment.Evil, position, new WeaponHit(weapon), new FindNearestEnemy());
}
