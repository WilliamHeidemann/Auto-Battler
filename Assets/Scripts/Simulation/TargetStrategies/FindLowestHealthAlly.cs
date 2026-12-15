using System.Collections.Generic;
using System.Linq;
using Simulation.Models;

namespace Simulation.TargetStrategies;

public class FindLowestHealthAlly : ITargetStrategy
{
    public Unit Find(Unit self, Context context)
    {
        List<Unit> allies = context.Units.Where(u => u.Alignment == self.Alignment && u.Health.IsAlive).ToList();
        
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