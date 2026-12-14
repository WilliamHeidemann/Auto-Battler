using System.Collections.Generic;
using System.Linq;
using Simulation.Abilities;
using Simulation.Models;

namespace Simulation.Strategies;

public class WeaponStrategy(Weapon weapon) : IActStrategy
{
    public Weapon Weapon { get; } = weapon;

    public void Act(Unit self, Context context)
    {
        List<Unit> enemies = context.Units.Where(u => u.Alignment != self.Alignment).ToList();
        Unit closest = self.Closest(enemies);
        if (closest == null)
        {
            return;
        }

        if (!self.InRange(closest, Weapon.Range))
        {
            self.Move(closest.Position, context.DeltaTime);
        }

        foreach (ICooldownAbility ability in self.Abilities)
        {
            ability.Cooldown.Update(context.DeltaTime);
            if (ability.IsReady(self, closest, out IReadyAbility readyAbility))
            {
                readyAbility.Activate();
                ability.Cooldown.Reset();
            }
        }
    }
}