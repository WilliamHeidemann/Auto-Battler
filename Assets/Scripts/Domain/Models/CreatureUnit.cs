using Domain.Abilities;
using Domain.Models.Enums;
using Domain.TargetStrategies;
using UnityEngine;

namespace Domain.Models;

public static class CreatureUnit
{
    public static Unit Create(Vector2 position, Weapon weapon) =>
        new(Alignment.Evil, position, new WeaponHit(weapon), new FindNearestEnemy());
}
