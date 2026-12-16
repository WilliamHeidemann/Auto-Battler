using Domain.Combat.Helpers;
using Domain.Models;

namespace Domain.Combat.Abilities;

public class WeaponHit(Weapon weapon) : ICooldownAbility
{
    public Cooldown Cooldown { get; } = new(weapon.TimeBetweenAttacks);
    public float Range { get; } = weapon.Range;

    public bool IsReady(Unit self, Unit target, out IReadyAbility ability)
    {
        ability = new WeaponHitReady(target, (int)weapon.Damage);
        return Cooldown.IsReady && self.InRange(target, Range);
    }

    public void Update(float deltaTime) => Cooldown.Update(deltaTime);
    public void Reset() => Cooldown.Reset();

    private class WeaponHitReady(Unit target, int damage) : IReadyAbility
    {
        public void Activate()
        {
            target.ChangeHealth(-damage);
        }
    }
}

