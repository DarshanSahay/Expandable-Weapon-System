/// <summary>
/// Class representing a weapon with its associated modules and behavior.
/// </summary>
public class Weapon
{
    public WeaponCategory Category { get; }
    public string WeaponId { get; }
    public IFireModule Fire { get; }
    public IAmmoModule Ammo { get; }
    public IRecoilModule Recoil { get; }

    public Weapon(WeaponCategory category, string weaponId, IFireModule fire, IAmmoModule ammo, IRecoilModule recoil)
    {
        Category = category;
        WeaponId = weaponId;
        Fire = fire;
        Ammo = ammo;
        Recoil = recoil;
    }

    internal bool ExecuteFire(float time)
    {
        if (!Fire.CanFire(time)) return false;
        if (!Ammo.HasAmmo()) return false;

        Ammo.Consume();
        Fire.RecordFire(time);
        Recoil.Apply();

        return true;
    }

    public bool TryFire(float time)
    {
        return Fire.FireMode.TryFire(this, time);
    }

    public void Reload()
    {
        Ammo.Reload();
    }
}