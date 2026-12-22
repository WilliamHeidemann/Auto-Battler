using System.Collections.Generic;
using Domain.Models;

namespace Domain.Combat;

public class Encounter
{
    public required List<Unit> Enemies { get; init; }
    public required List<Weapon> LootCandidates { get; init; }
}