using System;

/// <summary>
/// Class containing the attributes of a weapon.
/// </summary>
[Serializable]
public class WeaponAttributes
{
    public string category;
    public string weaponId;
    public float fireRate;
    public string fireMode;
    public int burstCount;
    public int pelletCount;
    public int magazineSize;
    public int reserveAmmo;
    public float recoilPerShot;
    public float recoilRecovery;
}

public enum WeaponCategory
{
    None,
    Primary,
    Secondary
}