using Simulation.Models;

namespace Simulation.Abilities;

public class WeaponHit(Weapon weapon) : ICooldownAbility
{
    public Cooldown Cooldown { get; } = new(weapon.TimeBetweenAttacks);

    public bool IsReady(Unit self, Unit target, out IReadyAbility ability)
    {
        ability = new WeaponHitReady(target, weapon, Cooldown);
        return Cooldown.IsReady && self.InRange(target, weapon.Range);
    }

    public void Update(float deltaTime)
    {
        Cooldown.Update(deltaTime);
    }
}

public class WeaponHitReady(Unit target, Weapon weapon, Cooldown cooldown) : IReadyAbility
{
    public void Activate()
    {
        target.ChangeHealth(-(int)weapon.Damage);
        cooldown.Reset();
    }
}