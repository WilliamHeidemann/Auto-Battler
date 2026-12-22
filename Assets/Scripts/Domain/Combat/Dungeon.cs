using System.Collections.Generic;

namespace Domain.Combat;

public class Dungeon
{
    public required Queue<Encounter> Encounters { get; init; }
}