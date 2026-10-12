namespace Jianxia2.Client.SkillVisual.Zhanmo;

// Original spell_level_info 11036 default [0,666,333,0] milliseconds.
// The original Lua stagetime override and server phase packets are unavailable.
// This bounded NEW presentation clock starts only after a real Saved receipt;
// it is never a combat timer, damage authority or a replay of those packets.
internal sealed class ZhanmoPresentationClock
{
    internal const double CastStartSeconds = .666;
    internal const double DefaultEndSeconds = .999;
    internal const double ReadyLifetimeSeconds = 1.0;
    internal double Age { get; private set; }
    internal bool CastDue { get; private set; }
    internal bool Cancelled { get; private set; }
    internal bool Advance(double delta)
    {
        if (Cancelled || !double.IsFinite(delta) || delta < 0 || delta > 60)
            return false;
        Age += delta;
        if (CastDue || Age < CastStartSeconds) return false;
        CastDue = true; return true;
    }
    internal void Cancel() => Cancelled = true;
}
