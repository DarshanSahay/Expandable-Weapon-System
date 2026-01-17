/// <summary>
/// Class implementing Full Auto fire behavior for a weapon.
/// </summary> 
public class FullAutoFire : IFireModeBehavior
{
    public bool TryFire(Weapon weapon, float time)
    {
        return weapon.ExecuteFire(time);
    }
}