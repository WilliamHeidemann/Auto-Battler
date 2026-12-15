using JetBrains.Annotations;
using Simulation.Models;

namespace Simulation.Strategies;

public interface ITargetStrategy
{
    [CanBeNull] public Unit Find(Unit self, Context context);
}