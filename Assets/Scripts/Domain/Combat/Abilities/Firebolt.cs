using Domain.Combat.Helpers;
using Domain.Models;

namespace Domain.Combat.Abilities;

public class Firebolt(Cast cast, int baseDamage, Priority priority) : ICastAbility
{
    public Cast Cast { get; } = cast;
    public Priority Priority { get; } = priority;
    public float Range { get; } = 5f;

    public bool IsReady(Unit self, Unit target, out IReadyAbility ability)
    {
        ability = new FireballReady(target, baseDamage);

        if (!self.InRange(target, Range))
        {
            return false;
        }

        Cast.IsCasting = true;

        return Cast.IsReady;
    }

    public void Update(float deltaTime) => Cast.Update(deltaTime);

    public void Reset() => Cast.Reset();
    
    public class FireballReady(Unit target, int damage) : IReadyAbility
    {
        public void Activate()
        {
            target.ChangeHealth(-damage);
        }
    }
}