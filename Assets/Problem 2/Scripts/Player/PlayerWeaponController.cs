using System;
using UnityEngine;

/// <summary>
/// Class responsible for managing the player's weapons and handling input for weapon actions.
/// </summary>
public class PlayerWeaponController : MonoBehaviour
{
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private WeaponHUDController weaponHUD;
    private WeaponView weaponView;
    public WeaponManager inventory { get; private set; }

    private void Awake()
    {
        inventory = new WeaponManager();
        weaponHUD.Bind(inventory);
    }

    private void OnEnable()
    {
        playerInput.onAplha1Pressed += ChangeToPrimary1;
        playerInput.onAplha2Pressed += ChangeToPrimary2;
        playerInput.onAplha3Pressed += ChangeToPrimary3;
        playerInput.onMouse0Pressed += OnMouse1Pressed;
        playerInput.onReloadActionPressed += OnReloadEvent;
        playerInput.onDropActionPressed += OnDropEvent;
        inventory.OnActiveWeaponChanged += OnWeaponChanged;
    }

    private void OnDisable()
    {
        playerInput.onAplha1Pressed -= ChangeToPrimary1;
        playerInput.onAplha2Pressed -= ChangeToPrimary2;
        playerInput.onAplha3Pressed -= ChangeToPrimary3;
        playerInput.onMouse0Pressed -= OnMouse1Pressed;
        playerInput.onReloadActionPressed -= OnReloadEvent;
        playerInput.onDropActionPressed -= OnDropEvent;
        inventory.OnActiveWeaponChanged -= OnWeaponChanged;
    }

    public void SetWeaponView(WeaponView view)
    {
        weaponView = view;
    }

    private void ChangeToPrimary1()
    {
        inventory.SetActive(WeaponSlot.Primary1);
    }

    private void ChangeToPrimary2()
    {
        inventory.SetActive(WeaponSlot.Primary2);
    }

    private void ChangeToPrimary3()
    {
        inventory.SetActive(WeaponSlot.Secondary);
    }

    private void OnMouse1Pressed()
    {
        if (weaponView == null)
            return;

        weaponView.TryFire();
    }

    private void OnReloadEvent()
    {
        if (weaponView == null)
            return;

        weaponView.Reload();
    }

    private void OnDropEvent()
    {
        inventory.DropActive();
    }

    private void OnWeaponChanged(Weapon weapon)
    {
        weaponView.Initialize(weapon);
        Debug.Log($"[Weapon] Switched to {weapon.WeaponId}");
    }

    public void PickupWeapon(string weaponId)
    {
        Debug.Log($"[PlayerWeaponController] PickupWeapon({weaponId})");

        WeaponAttributes data = WeaponDatabase.Get(weaponId);
        Debug.Log(data.weaponId + " : " + data.category);
        Weapon weapon = WeaponFactory.Create(data);

        inventory.PickupWeapon(weapon);
    }
}