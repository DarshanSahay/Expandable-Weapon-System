public interface IRecoilModule
{
    float CurrentRecoil { get; }
    void Apply();
    void Recover(float deltaTime);
}