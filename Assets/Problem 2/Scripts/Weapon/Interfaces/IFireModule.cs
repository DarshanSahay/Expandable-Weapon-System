public interface IFireModule
{
    IFireModeBehavior FireMode { get; }
    bool CanFire(float time);
    void RecordFire(float time);
}