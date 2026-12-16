using Domain.Models.Enums;

namespace Domain.Models;

public class Weapon(float timeBetweenAttacks, float damage, float range, WeaponType weaponType) : Item
{
    public float TimeBetweenAttacks { get; } = timeBetweenAttacks;
    public float Damage { get; } = damage;
    public float Range { get; } = range;
    public WeaponType WeaponType { get; } = weaponType;
}