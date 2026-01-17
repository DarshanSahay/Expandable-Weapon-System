using UnityEngine;
using System.IO;

/// <summary>
/// Class responsible for loading weapon data from a JSON file and initializing the WeaponDatabase.
/// </summary>
public class WeaponDataLoader : MonoBehaviour
{
    [SerializeField] private string weaponJsonPath = "Assets/Problem 2/Scripts/Weapon/Data/weaponJson.json";

    private void Awake()
    {
        InitializeWeaponDatabase();
    }

    private void InitializeWeaponDatabase()
    {
        if (!File.Exists(weaponJsonPath))
        {
            Debug.Log($"weaponJson.json not found at: {weaponJsonPath}");
            return;
        }

        var text = File.ReadAllText(weaponJsonPath);
        var wrapper = JsonUtility.FromJson<WeaponDataArray>(text);

        WeaponDatabase.Initialize(wrapper.weapons);
    }
}