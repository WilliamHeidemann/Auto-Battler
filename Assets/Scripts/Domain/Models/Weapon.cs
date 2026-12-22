using Domain.Combat.Helpers;
using Domain.Models.Enums;
using Domain.Models.InventoryModels;
using Domain.Models.InventoryModels.Equipment;

namespace Domain.Models;

public class Weapon(float timeBetweenAttacks, float damage, float range, WeaponType weaponType) : Equipment
{
    public Cooldown Cooldown { get; } = new(timeBetweenAttacks);
    public float Damage { get; } = damage;
    public float Range { get; } = range;
    public WeaponType WeaponType { get; } = weaponType;
}