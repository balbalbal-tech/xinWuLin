namespace Jianxia2.Client.SkillVisual.Zhanmo;

// Original default-table Cast offset: GS24/27/2359 666ms; GS2458 633ms.
// Each exact source profile validates its own stage durations before selecting the offset.
// The original Lua stagetime override and server phase packets are unavailable.
// This bounded NEW presentation clock starts only after a real Saved receipt;
// it is never a combat timer, damage authority or a replay of those packets.
internal sealed class ZhanmoPresentationClock
{
    internal const double CastStartSeconds = .666;
    internal const double DefaultEndSeconds = .999;
    internal const double ReadyLifetimeSeconds = 1.0;
    private readonly double _castStartSeconds;
    internal ZhanmoPresentationClock(double castStartSeconds = CastStartSeconds)
    {
        if (!double.IsFinite(castStartSeconds) || castStartSeconds <= 0 || castStartSeconds > 60)
            throw new ArgumentOutOfRangeException(nameof(castStartSeconds));
        _castStartSeconds = castStartSeconds;
    }
    internal double Age { get; private set; }
    internal bool CastDue { get; private set; }
    internal bool Cancelled { get; private set; }
    internal bool Advance(double delta)
    {
        if (Cancelled || !double.IsFinite(delta) || delta < 0 || delta > 60)
            return false;
        Age += delta;
        if (CastDue || Age < _castStartSeconds) return false;
        CastDue = true; return true;
    }
    internal void Cancel() => Cancelled = true;
}
