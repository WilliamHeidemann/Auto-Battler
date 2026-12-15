using System.Collections.Generic;
using Simulation.Abilities;
using Simulation.Models;

namespace Simulation.Strategies;

public interface IActStrategy
{
    List<IAbility> Abilities { get; }
    void Act(Unit self, Context context);
}