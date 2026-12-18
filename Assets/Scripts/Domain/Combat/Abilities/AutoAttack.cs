using Domain.Combat.Helpers;
using Domain.Models;

namespace Domain.Combat.Abilities;

public class AutoAttack
{
    public const Priority Priority = Helpers.Priority.Low;
    
    public bool IsReady(Unit self, Unit target, out IReadyAbility ability)
    {
        ability = null;
        
        if (self.Inventory.HasWeapon(out Weapon weapon))
        {
            ability = new AutoAttackReady(target, (int)weapon.Damage);
            return weapon.Cooldown.IsReady && self.InRange(target, weapon.Range);
        }

        return false;
    }

    private class AutoAttackReady(Unit target, int damage) : IReadyAbility
    {
        public void Activate()
        {
            target.ChangeHealth(-damage);
        }
    }
}

