using System;

/// <summary>
/// Class responsible for creating Weapon instances from WeaponAtrributes data.
/// </summary>
public static class WeaponFactory
{
    public static Weapon Create(WeaponAttributes data)
    {
        var fireMode = CreateFireMode(data);

        var fireModule = new FireModule(data.fireRate, fireMode);

        var ammoModule = new MagazineAmmoModule(data.magazineSize, data.reserveAmmo);

        var recoilModule = new LinearRecoilModule(data.recoilPerShot, data.recoilRecovery);

        var category = ParseCategory(data.category, data.weaponId);

        return new Weapon(category, data.weaponId, fireModule, ammoModule, recoilModule);
    }

    private static IFireModeBehavior CreateFireMode(WeaponAttributes data)
    {
        return data.fireMode switch
        {
            "Single" => new SingleFire(),
            "Semi" => new SemiAutoFire(),
            "Auto" => new FullAutoFire(),
            "Burst" => new BurstFire(data.burstCount),
            "Spread" => new SpreadFire(data.pelletCount),
            _ => throw new Exception($"Unknown fire mode: {data.fireMode}")
        };
    }

    private static WeaponCategory ParseCategory(string category,string weaponId)
    {
        if (string.IsNullOrWhiteSpace(category))
            throw new Exception(
                $"Weapon '{weaponId}' has no category defined");

        if (!Enum.TryParse<WeaponCategory>(category, true, out var result))
        {
            throw new Exception($"Invalid weapon category '{category}' on weapon '{weaponId}'");
        }

        return result;
    }
}