/// <summary>
/// Class implementing Single fire behavior for a weapon.
/// </summary>
public class SingleFire : IFireModeBehavior
{
    public bool TryFire(Weapon weapon, float time)
    {
        return weapon.ExecuteFire(time);
    }
}
