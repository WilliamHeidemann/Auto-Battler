using System.Collections.Generic;
using System.Linq;
using Simulation.Models;

namespace Simulation.TargetStrategies;

public class FindNearestEnemy : ITargetStrategy
{
    public Unit Find(Unit self, Context context)
    {
        List<Unit> enemies = context.Units.Where(u => u.Alignment != self.Alignment && u.Health.IsAlive).ToList();
        
        return self.Closest(enemies);
    }
}