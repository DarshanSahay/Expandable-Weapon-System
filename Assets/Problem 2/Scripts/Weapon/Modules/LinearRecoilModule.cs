using System;

/// <summary>
/// Class implementing a linear recoil mechanism for weapons.
/// </summary>
public class LinearRecoilModule : IRecoilModule
{
    public float CurrentRecoil { get; private set; }

    private readonly float recoilPerShot;
    private readonly float recoveryRate;

    public LinearRecoilModule(float recoilPerShot, float recoveryRate)
    {
        this.recoilPerShot = recoilPerShot;
        this.recoveryRate = recoveryRate;
    }

    public void Apply()
    {
        CurrentRecoil += recoilPerShot;
    }

    public void Recover(float deltaTime)
    {
        CurrentRecoil = Math.Max(0f, CurrentRecoil - recoveryRate * deltaTime);
    }
}