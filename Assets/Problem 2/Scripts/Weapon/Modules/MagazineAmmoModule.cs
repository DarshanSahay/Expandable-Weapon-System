using System;

/// <summary>
/// Class implementing a magazine based ammo system for weapons.
/// </summary>
public class MagazineAmmoModule : IAmmoModule
{
    public int CurrentAmmo { get; private set; }
    public int ReserveAmmo { get; private set; }

    private readonly int magazineSize;
    public event Action<int, int> OnAmmoChanged;


    public MagazineAmmoModule(int magazineSize, int reserveAmmo)
    {
        this.magazineSize = magazineSize;
        CurrentAmmo = magazineSize;
        ReserveAmmo = reserveAmmo;
    }

    public bool HasAmmo() => CurrentAmmo > 0;

    public void Consume()
    {
        CurrentAmmo--;
        OnAmmoChanged?.Invoke(CurrentAmmo, ReserveAmmo);
    }

    public void Reload()
    {
        int needed = magazineSize - CurrentAmmo;
        int toLoad = Math.Min(needed, ReserveAmmo);

        CurrentAmmo += toLoad;
        ReserveAmmo -= toLoad;
        OnAmmoChanged?.Invoke(CurrentAmmo, ReserveAmmo);
    }
}