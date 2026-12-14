namespace Simulation.Models;

public class Weapon(float timeBetweenAttacks, float damage, float range)
{
    public float TimeBetweenAttacks { get; } = timeBetweenAttacks;
    public float Damage { get; } = damage;
    public float Range { get; } = range;
}