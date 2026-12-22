using System.Collections.Generic;
using System.Linq;
using Domain.Models;

namespace Domain.Combat.TargetStrategies;

public class FindLowestHealthAlly : ITargetStrategy
{
    public Unit Find(Unit self, Simulation simulation)
    {
        List<Unit> allies = simulation.Units.Where(u => u.Alignment == self.Alignment && u.Health.IsAlive).ToList();
        
        if (allies.All(a => a.Health.HasFullHealth))
        {
            return null;
        }

        if (allies.Count == 0)
        {
            return null;
        }

        return allies.MinBy(a => a.Health.Ratio);
    }
}