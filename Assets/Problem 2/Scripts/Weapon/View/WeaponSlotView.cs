using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Class responsible for displaying weapon information in the HUD slot.
/// </summary>
public class WeaponSlotView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI weaponName;
    [SerializeField] private TextMeshProUGUI ammoText;
    [SerializeField] private Image activeHighlight;

    private Weapon boundWeapon;

    public void BindWeapon(Weapon weapon)
    {
        Unbind();

        if (weapon == null)
        {
            ClearSlotHUD();
            return;
        }


        boundWeapon = weapon;
        weapon.Ammo.OnAmmoChanged += UpdateAmmo;

        UpdateName(weapon.WeaponId);
        UpdateAmmo(weapon.Ammo.CurrentAmmo, weapon.Ammo.ReserveAmmo);
    }

    private void UpdateName(string weaponId)
    {
        weaponName.text = weaponId;
    }

    private void Unbind()
    {
        if (boundWeapon != null)
            boundWeapon.Ammo.OnAmmoChanged -= UpdateAmmo;
    }

    private void UpdateAmmo(int current, int reserve)
    {
        ammoText.text = $"{current}/{reserve}";
    }

    public void SetActive(bool active)
    {
        activeHighlight.enabled = active;
    }

    public void ClearSlotHUD()
    {
        weaponName.text = "Empty";
        ammoText.text = "0/0";
    }
}