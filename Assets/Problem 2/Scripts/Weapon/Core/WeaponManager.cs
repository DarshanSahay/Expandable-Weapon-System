using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Class responsible for managing the player's weapon inventory and active weapon.
/// </summary>
public class WeaponManager
{
    private readonly Dictionary<WeaponSlot, Weapon> slots = new();
    public WeaponSlot? ActiveSlot { get; private set; }
    public Weapon ActiveWeapon => ActiveSlot.HasValue && slots.TryGetValue(ActiveSlot.Value, out var w) ? w: null;
    public event Action<Weapon> OnActiveWeaponChanged;
    public event Action<WeaponSlot, Weapon> OnSlotWeaponChanged;

    private WeaponSlot[] GetValidSlots(WeaponCategory category)
    {
        return category == WeaponCategory.Primary ? new[] { WeaponSlot.Primary1, WeaponSlot.Primary2 } : new[] { WeaponSlot.Secondary };
    }

    public void PickupWeapon(Weapon newWeapon)
    {
        Log($"Pickup requested: {newWeapon.WeaponId} ({newWeapon.Category})");

        var validSlots = GetValidSlots(newWeapon.Category);

        foreach (var slot in validSlots)
        {
            if (!slots.ContainsKey(slot))
            {
                Log($"Equipping into empty slot {slot}");
                EquipInternal(slot, newWeapon);

                SetActive(slot);

                return;
            }
        }

        if (ActiveSlot.HasValue && validSlots.Contains(ActiveSlot.Value))
        {
            Log($"Replacing active slot {ActiveSlot.Value}");
            EquipInternal(ActiveSlot.Value, newWeapon);
            OnActiveWeaponChanged?.Invoke(newWeapon);
            return;
        }

        Log($"No empty slots. Replacing {validSlots[0]}");
        EquipInternal(validSlots[0], newWeapon);
        SetActive(validSlots[0]);
    }


    private void EquipInternal(WeaponSlot slot, Weapon weapon)
    {
        slots[slot] = weapon;
        OnSlotWeaponChanged?.Invoke(slot, weapon);
    }

    public void SetActive(WeaponSlot slot)
    {
        if (!slots.ContainsKey(slot))
        {
            Log($"Attempted to activate empty slot {slot}");
            return;
        }

        ActiveSlot = slot;
        Log($"Active slot changed = {slot}");
        OnActiveWeaponChanged?.Invoke(slots[slot]);
        OnSlotWeaponChanged?.Invoke(slot, slots[slot]);
    }

    public Weapon DropActive()
    {
        if (!ActiveSlot.HasValue || !slots.ContainsKey(ActiveSlot.Value))
        {
            Log("Drop requested but no active weapon");
            return null;
        }

        var droppedSlot = ActiveSlot.Value;
        Weapon dropped = slots[ActiveSlot.Value];
        Log($"Dropped {dropped.WeaponId} from {ActiveSlot.Value}");

        slots.Remove(ActiveSlot.Value);
        OnSlotWeaponChanged?.Invoke(droppedSlot, null);

        if (slots.Count > 0)
        {
            ActiveSlot = slots.Keys.First();
            Log($"Auto-switched to {ActiveSlot}");
            OnActiveWeaponChanged?.Invoke(slots[ActiveSlot.Value]);
            OnSlotWeaponChanged?.Invoke(ActiveSlot.Value, slots[ActiveSlot.Value]);
        }
        else
        {
            ActiveSlot = null;
            Log("Inventory empty");
        }

        return dropped;
    }

    private void Log(string message)
    {
        Debug.Log($"[WeaponInventory] {message}");
    }

    public IReadOnlyDictionary<WeaponSlot, Weapon> GetAllWeapons()
    {
        return slots;
    }
}

public enum WeaponSlot
{
    Primary1,
    Primary2,
    Secondary
}