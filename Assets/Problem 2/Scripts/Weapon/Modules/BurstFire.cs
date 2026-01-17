/// <summary>
/// Class implementing burst fire behavior for a weapon.
/// </summary>
public class BurstFire : IFireModeBehavior
{
    private readonly int burstCount;

    public BurstFire(int burstCount)
    {
        this.burstCount = burstCount;
    }

    public bool TryFire(Weapon weapon, float time)
    {
        bool firedAny = false;

        for (int i = 0; i < burstCount; i++)
        {
            if (!weapon.ExecuteFire(time))
                break;

            firedAny = true;
        }

        return firedAny;
    }
}