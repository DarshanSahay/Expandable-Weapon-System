using System;

public interface IAmmoModule
{
    int CurrentAmmo { get; }
    int ReserveAmmo { get; }
    public event Action<int, int> OnAmmoChanged;

    bool HasAmmo();
    void Consume();
    void Reload();
}