using System.Collections.Generic;
using System.Linq;
using Simulation.Abilities;
using Simulation.Models;

namespace Simulation.Strategies;

public class HealerStrategy(List<IAbility> abilities) : IActStrategy
{
    public List<IAbility> Abilities { get; } = abilities;

    public void Act(Unit self, Context context)
    {
        List<Unit> allies = context.Units.Where(u => u.Alignment == self.Alignment).ToList();
        if (allies.All(a => a.Health.HasFullHealth))
        {
            return;
        }
        
        Unit leastHealth = allies.MinBy(u => u.Health.Ratio);

        foreach (IAbility ability in Abilities)
        {
            if (!self.InRange(leastHealth, ability.Range))
            {
                self.Move(leastHealth.Position, context.DeltaTime);
            }
            
            ability.Update(context.DeltaTime);

            if (ability.IsReady(self, leastHealth, out IReadyAbility readyAbility))
            {
                readyAbility.Activate();
                ability.Reset();
            }
        }
    }
}

// Decide on ability
// Position correctly
// Use ability