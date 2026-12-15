using Domain.Models;

namespace Domain;

public class Simulation(Context context)
{
    public void Update(float deltaTime)
    {
        context.Time += deltaTime;
        context.DeltaTime = deltaTime;
        foreach (Unit unit in context.Units)
        {
            unit.Update(deltaTime, context);
        }

        context.Units.RemoveAll(unit => unit.Health.IsDead);
    }
}