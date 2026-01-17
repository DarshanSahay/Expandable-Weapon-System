using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Class responsible for managing the weapon HUD display.
/// </summary>
public class WeaponHUDController : MonoBehaviour
{
    [SerializeField] private WeaponSlotView primary1;
    [SerializeField] private WeaponSlotView primary2;
    [SerializeField] private WeaponSlotView secondary;

    private Dictionary<WeaponSlot, WeaponSlotView> views;

    private void Awake()
    {
        views = new()
        {
            { WeaponSlot.Primary1, primary1 },
            { WeaponSlot.Primary2, primary2 },
            { WeaponSlot.Secondary, secondary }
        };
    }

    public void Bind(WeaponManager manager)
    {
        manager.OnSlotWeaponChanged += OnSlotWeaponChanged;
    }

    private void OnSlotWeaponChanged(WeaponSlot slot, Weapon weapon)
    {
        views[slot].BindWeapon(weapon);
        OnActiveSlotChanged(slot);
    }

    private void OnActiveSlotChanged(WeaponSlot slot)
    {
        foreach (var pair in views)
        {
            pair.Value.SetActive(pair.Key == slot);
        }
    }
}