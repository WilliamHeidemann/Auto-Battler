using System.Collections.Generic;
using System.Linq;
using Simulation.Abilities;
using Simulation.Models;

namespace Simulation.Strategies;

public class MeleeStrategy(List<IAbility> abilities) : IActStrategy
{
    public List<IAbility> Abilities { get; } = abilities;

    public void Act(Unit self, Context context)
    {
        List<Unit> enemies = context.Units.Where(u => u.Alignment != self.Alignment).ToList();
        Unit closest = self.Closest(enemies);
        if (closest == null)
        {
            return;
        }

        foreach (IAbility ability in Abilities)
        {
            if (!self.InRange(closest, ability.Range))
            {
                self.Move(closest.Position, context.DeltaTime);
            }
            
            ability.Update(context.DeltaTime);
            
            if (ability.IsReady(self, closest, out IReadyAbility readyAbility))
            {
                readyAbility.Activate();
                ability.Reset();
            }
        }
    }
}