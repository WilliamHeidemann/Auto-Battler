using System.Linq;
using Domain.Core;
using Domain.Models;

namespace Domain;

public class Simulation(Context context)
{
    public bool IsOver => context.Units.AllEqual(u => u.Alignment);
    
    public void Update(float deltaTime)
    {
        context.Time += deltaTime;
        context.DeltaTime = deltaTime;
        foreach (Unit unit in context.Units)
        {
            unit.Update(context);
        }

        context.Units.RemoveAll(unit => unit.Health.IsDead);
    }
}