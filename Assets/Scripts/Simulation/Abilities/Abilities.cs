using Simulation.Models;

namespace Simulation.Abilities;

public interface IAbility
{
    bool IsReady(Unit self, Unit target, out IReadyAbility ability);
    void Update(float deltaTime);
}

public interface IReadyAbility
{
    void Activate();
}

public interface ICooldownAbility : IAbility
{
    Cooldown Cooldown { get; }
}

public interface ICastAbility : IAbility
{
    Cast Cast { get; }
}