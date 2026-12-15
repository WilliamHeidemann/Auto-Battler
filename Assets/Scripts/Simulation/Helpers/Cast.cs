namespace Simulation.Abilities;

public class Cast(float castTime, float range)
{
    public float CastTime { get; } = castTime;
    public float Range { get; } = range;
    private float _castProgress;
    public bool IsCasting = false;
    public bool IsReady => _castProgress >= CastTime;

    public void Progress(float deltaTime)
    {
        _castProgress += deltaTime;
    }
}