using System.Collections.Generic;
using Simulation.Models;

namespace Simulation;

public class Context(List<Unit> units)
{
    public float Time;
    public float DeltaTime;
    public readonly List<Unit> Units = units;
}