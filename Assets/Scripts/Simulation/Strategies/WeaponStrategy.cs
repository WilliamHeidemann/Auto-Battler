using System.Collections.Generic;
using System.Linq;
using Simulation.Models;

namespace Simulation.Strategies;

public class WeaponStrategy(Weapon weapon) : IActStrategy
{
    public Weapon Weapon { get; } = weapon;
    public float TimeOfLastAttack { get; private set; } = 0;

    public void Act(Unit self, Context context)
    {
        List<Unit> enemies = context.Units.Where(u => u.Alignment != self.Alignment).ToList();
        Unit closest = self.Closest(enemies);
        if (closest == null)
        {
            return;
        }

        if (InAttackRange(self, closest))
        {
            if (CanAttack(context))
            {
                closest.ChangeHealth(-(int)Weapon.Damage);
                TimeOfLastAttack = context.Time;
            }
        }
        else
        {
            self.Move(closest.Position, context.DeltaTime);
        }
    }

    private bool CanAttack(Context context) => TimeOfLastAttack + Weapon.TimeBetweenAttacks <= context.Time;

    private bool InAttackRange(Unit self, Unit target) =>
        self.DistanceTo(target).magnitude <= Weapon.Range;
}