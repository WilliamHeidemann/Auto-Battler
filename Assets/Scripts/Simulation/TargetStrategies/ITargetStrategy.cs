using JetBrains.Annotations;
using Simulation.Models;

namespace Simulation.TargetStrategies;

public interface ITargetStrategy
{
    [CanBeNull] public Unit Find(Unit self, Context context);
}