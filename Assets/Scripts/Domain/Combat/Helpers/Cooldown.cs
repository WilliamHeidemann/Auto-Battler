namespace Domain.Combat.Helpers;

public class Cooldown(float waitTime)
{
    private float _progress = waitTime;
    public float WaitTime { get; } = waitTime;
    public float Ratio => _progress / WaitTime;

    public bool IsReady => Ratio >= 1;
    
    public virtual void Update(float deltaTime)
    {
        _progress += deltaTime;
    }

    public void Reset()
    {
        _progress = 0;
    }
}