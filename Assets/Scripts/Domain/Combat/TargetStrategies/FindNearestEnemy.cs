using System.Collections.Generic;
using System.Linq;
using Domain.Models;

namespace Domain.Combat.TargetStrategies;

public class FindNearestEnemy : ITargetStrategy
{
    public Unit Find(Unit self, Simulation simulation)
    {
        List<Unit> enemies = simulation.Units.Where(u => u.Alignment != self.Alignment && u.Health.IsAlive).ToList();
        
        return self.Closest(enemies);
    }
}