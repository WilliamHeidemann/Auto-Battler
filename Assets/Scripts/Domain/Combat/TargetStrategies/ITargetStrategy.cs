using Domain.Models;
using JetBrains.Annotations;

namespace Domain.Combat.TargetStrategies;

public interface ITargetStrategy
{
    [CanBeNull] public Unit Find(Unit self, Simulation simulation);
}