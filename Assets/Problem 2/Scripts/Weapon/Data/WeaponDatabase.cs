using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Class providing access to weapon attributes loaded from external data.
/// </summary>
public static class WeaponDatabase
{
    private static Dictionary<string, WeaponAttributes> weapons;

    public static void Initialize(List<WeaponAttributes> data)
    {
        weapons = data.ToDictionary(w => w.weaponId);
    }

    public static WeaponAttributes Get(string weaponId)
    {
        return weapons[weaponId];
    }
}

[Serializable]
public class WeaponDataArray
{
    public List<WeaponAttributes> weapons;
}