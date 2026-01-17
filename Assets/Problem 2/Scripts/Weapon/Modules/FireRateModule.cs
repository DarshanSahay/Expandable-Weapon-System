/// <summary>
/// Class implementing the fire Module of a weapon, manaing the fire rate and fire mode.
/// </summary>
public class FireModule : IFireModule
{
    private readonly float fireRate;
    private float lastFireTime;

    public IFireModeBehavior FireMode { get; }

    public FireModule(float fireRate, IFireModeBehavior fireMode)
    {
        this.fireRate = fireRate;
        FireMode = fireMode;
    }

    public bool CanFire(float time)
    {
        return time >= lastFireTime + (1f / fireRate);
    }

    public void RecordFire(float time)
    {
        lastFireTime = time;
    }
}