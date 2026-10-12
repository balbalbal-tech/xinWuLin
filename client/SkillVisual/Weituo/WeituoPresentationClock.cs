namespace Jianxia2.Client.SkillVisual.Weituo;

// Original11072 default stageTime [0,166,300,0]ms. NEW table-default presentation
// clock only: no original phase packet, Lua override, combo or second damage event.
internal sealed class WeituoPresentationClock
{
    internal const double CastStartSeconds = .166;
    internal const double DefaultEndSeconds = .466;
    internal double Age { get; private set; }
    internal bool CastDue { get; private set; }
    internal bool Cancelled { get; private set; }
    private double _compensation;
    internal bool Advance(double delta)
    {
        if (Cancelled || !double.IsFinite(delta) || delta < 0 || delta > 60) return false;
        double corrected = delta - _compensation, next = Age + corrected;
        _compensation = (next - Age) - corrected; Age = next;
        if (CastDue || Age < CastStartSeconds - 1e-12) return false;
        CastDue = true; return true;
    }
    internal void Cancel() => Cancelled = true;
}
