using Domain.Models;
using JetBrains.Annotations;

namespace Domain.TargetStrategies;

public interface ITargetStrategy
{
    [CanBeNull] public Unit Find(Unit self, Context context);
}