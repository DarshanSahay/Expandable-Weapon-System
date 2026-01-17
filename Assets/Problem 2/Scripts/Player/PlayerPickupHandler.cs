using UnityEngine;

/// <summary>
/// Class responsible for detecting and handling player weapon pickups.
/// </summary>
public class PlayerPickupHandler : MonoBehaviour
{
    [SerializeField] private PlayerWeaponController weaponController;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out WeaponView view))
            return;

        Debug.Log($"[Pickup] Player picked up {view.WeaponId}");
        weaponController.SetWeaponView(view);
        weaponController.PickupWeapon(view.WeaponId);
    }
}