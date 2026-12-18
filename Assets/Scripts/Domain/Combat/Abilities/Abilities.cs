using Domain.Combat.Helpers;
using Domain.Models;

namespace Domain.Combat.Abilities;

public interface IAbility
{
    Priority Priority { get; }
    float Range { get; }
    bool IsReady(Unit self, Unit target, out IReadyAbility ability);
    void Update(float deltaTime);
    void Reset();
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