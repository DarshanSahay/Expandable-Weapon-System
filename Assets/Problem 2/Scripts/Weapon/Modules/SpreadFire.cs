/// <summary>
/// Class implementing Spread fire behavior for a weapon.
/// </summary> 
public class SpreadFire : IFireModeBehavior
{
    private readonly int pelletCount;

    public SpreadFire(int pelletCount)
    {
        this.pelletCount = pelletCount;
    }

    public bool TryFire(Weapon weapon, float time)
    {
        if (!weapon.ExecuteFire(time))
            return false;

        for (int i = 1; i < pelletCount; i++)
        {
            weapon.Ammo.Consume();
            weapon.Recoil.Apply();
        }

        return true;
    }
}