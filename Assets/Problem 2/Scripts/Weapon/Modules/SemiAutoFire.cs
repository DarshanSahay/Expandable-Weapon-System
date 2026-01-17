/// <summary>
/// Class implementing Semi Auto fire behavior for a weapon.
/// </summary> 
public class SemiAutoFire : IFireModeBehavior
{
    public bool TryFire(Weapon weapon, float time)
    {
        return weapon.ExecuteFire(time);
    }
}