using Simulation.Models;

namespace Simulation.Abilities;

public interface IAbility
{
    bool IsReady(Unit self, Unit target, out IReadyAbility ability);
}

public interface ICooldownAbility : IAbility
{
    // 0 just used, 1 ready
    Cooldown Cooldown { get; }
}

public interface IReadyAbility
{
    void Activate();
}