using Simulation.Models;

namespace Simulation.Strategies;

public class HealerStrategy(Spell spell) : IActStrategy
{
    public void Act(Unit self, Context context)
    {
        
    }
}

// single target heal:
// who is the lowest health
// are they in range? else walk towards them
// do I have enough mana? else wait
// heal target

// railway oriented programming for AI? State machine?
// IDecision -> IDecision -> ... -> Solution/Action

public abstract class Spell
{
    public abstract SpellState GetState();
    public abstract bool ShouldUse();
    public abstract bool CanUse();
}

public enum SpellState
{
    OutOfRange,
    NotEnoughMana,
    ShouldUse,
    ShouldNotUse
}