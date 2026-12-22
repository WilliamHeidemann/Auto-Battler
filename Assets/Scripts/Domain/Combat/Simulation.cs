using System.Collections.Generic;
using System.Linq;
using Domain.Core;
using Domain.Models;

namespace Domain.Combat;

public class Simulation(List<Unit> units)
{
    public float Time { get; private set; }
    public float DeltaTime { get; private set; }
    public List<Unit> Units { get; } = units;

    public bool IsOver => Units.Where(unit => unit.Health.IsAlive).AllEqual(u => u.Alignment);

    public void Update(float deltaTime)
    {
        Time += deltaTime;
        DeltaTime = deltaTime;
        foreach (Unit unit in Units.Where(unit => unit.Health.IsAlive))
        {
            unit.Update(this);
        }
    }
}