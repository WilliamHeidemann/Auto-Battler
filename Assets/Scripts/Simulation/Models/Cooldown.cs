namespace Simulation.Models;

public class Cooldown(float waitTime)
{
    private float _progress = waitTime;

    public float Ratio
    {
        get => _progress / field;
    } = waitTime;

    public bool IsReady => Ratio >= 1;
    
    public void Update(float deltaTime)
    {
        _progress += deltaTime;
    }

    public void Reset()
    {
        _progress = 0;
    }
}