using Simulation.Models;

namespace Simulation;

public class BattleSimulation(Context context)
{
    public void Update(float deltaTime)
    {
        context.Time += deltaTime;
        context.DeltaTime = deltaTime;
        foreach (Unit unit in context.Units)
        {
            unit.ActStrategy.Act(unit, context);
        }

        context.Units.RemoveAll(unit => unit.Health.IsDead);
    }
}