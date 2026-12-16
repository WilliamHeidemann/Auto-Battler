using System.Collections.Generic;
using Domain.Models;

namespace Domain.Combat;

public class Context(List<Unit> units)
{
    public float Time;
    public float DeltaTime;
    public readonly List<Unit> Units = units;
}