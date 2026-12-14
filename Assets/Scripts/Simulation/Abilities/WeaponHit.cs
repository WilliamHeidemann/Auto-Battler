using Simulation.Models;

namespace Simulation.Abilities;

public class WeaponHit(Weapon weapon) : ICooldownAbility
{
    public bool IsReady(Unit self, Unit target, out IReadyAbility ability)
    {
        ability = new WeaponHitReady(target, weapon);
        return Cooldown.IsReady && self.InRange(target, weapon.Range);
    }

    public Cooldown Cooldown { get; } = new(weapon.TimeBetweenAttacks);
}

public class WeaponHitReady(Unit target, Weapon weapon) : IReadyAbility
{
    public void Activate()
    {
        target.ChangeHealth(-(int)weapon.Damage);
    }
}