using UnityEngine;

/// <summary>
/// Class responsible for managing the visual representation and interaction of a weapon in the game.
/// </summary>
public class WeaponView : MonoBehaviour
{
    public Weapon Weapon { get; private set; }
    public WeaponCategory category;

    [SerializeField] private string weaponId;
    public string WeaponId => weaponId;

    public void Initialize(Weapon weapon)
    {
        Weapon = weapon;
        category = Weapon.Category;
        Debug.Log($"[WeaponView] Initialized with {weapon.WeaponId}");
    }

    public void TryFire()
    {
        if (Weapon == null)
            return;

        Weapon.TryFire(Time.time);
    }

    public void Reload()
    {
        if (Weapon == null)
            return;

        Weapon.Reload();
    }
}