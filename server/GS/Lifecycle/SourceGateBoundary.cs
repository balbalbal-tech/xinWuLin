namespace Jianxia2.Server.GS.Lifecycle;

/// <summary>NEW opt-in adapter boundary. The existing KCore/world loop remains
/// the sole accepted-frame producer; adapters own only observations and gate.</summary>
public readonly record struct CoreGateObservation(bool Accepted,long ElapsedMilliseconds);
public interface IExternal_CoreFrameGate
{
    IFrameClock Clock { get; }
    void Initialize();
    CoreGateObservation Observe(long frame,long frameBaseline);
    long StopAndRestartTimer();
}
