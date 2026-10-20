using System.Numerics;
namespace Jianxia2.Client.SkillVisual.Damo;

/// <summary>NEW deterministic observation clock, no local cast/hit or animation callback.
/// Actual195 creates one original time-zero burst. Source floats remain floats.</summary>
public sealed class DamoGoTimeline
{
    private long _highWater;
    private bool _exited;
    public long Owner { get; private set; }
    public double Age { get; private set; }
    public bool Active { get; private set; }
    public bool ParticleVisible => Active && Age < DamoGoSourceData.ParticleLifetime;
    public Vector3 CapturedPosition { get; private set; }
    // Original SpellEffect.SetEffect's world-target branch, not a protocol restriction.
    // Unity Vector3 != default uses squared-distance >= kEpsilon^2. Explicit zero
    // is retained in the event and suppressed here; a missing position is distinct.
    public static bool SourceAllowsPosition(Vector3? unityPosition) => unityPosition is { } p &&
        float.IsFinite(p.X) && float.IsFinite(p.Y) && float.IsFinite(p.Z) &&
        p.X < 2.1474836E+09f && p.LengthSquared() >= 9.99999944E-11f;
    public bool Begin(long owner, Vector3? unityPosition)
    {
        if (_exited || Active || owner <= _highWater || !SourceAllowsPosition(unityPosition)) return false;
        _highWater = owner; Owner = owner; CapturedPosition = DamoGoSourceData.Reflect(unityPosition!.Value);
        Age = 0; Active = true; return true;
    }
    public bool Advance(long owner, double delta)
    {
        if (_exited || !Active || owner != Owner || !double.IsFinite(delta) || delta < 0 || delta > 60) return false;
        Age = Math.Min(DamoGoSourceData.EffectDuration, Age + delta);
        if (Age >= DamoGoSourceData.EffectDuration) Active = false;
        return true;
    }
    public bool Retire(long owner)
    {
        if (_exited || !Active || owner != Owner) return false;
        Active = false; return true;
    }
    public void Exit() { Active = false; _exited = true; }
}
