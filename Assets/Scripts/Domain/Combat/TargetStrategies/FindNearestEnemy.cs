using System.Collections.Generic;
using System.Linq;
using Domain.Models;

namespace Domain.Combat.TargetStrategies;

public class FindNearestEnemy : ITargetStrategy
{
    public Unit Find(Unit self, Context context)
    {
        List<Unit> enemies = context.Units.Where(u => u.Alignment != self.Alignment && u.Health.IsAlive).ToList();
        
        return self.Closest(enemies);
    }
}