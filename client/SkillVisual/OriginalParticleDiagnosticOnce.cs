namespace Jianxia2.Client.SkillVisual;

/// <summary>Two known, unresolved original particle resources. Diagnostic-only:
/// no asset fallback, timers, receipt admission or gameplay state.</summary>
public sealed class OriginalParticleDiagnosticOnce
{
    // Shared by owner/remote visual instances and survives scope/character
    // changes. No per-frame reporting or unbounded string-key cache.
    public static OriginalParticleDiagnosticOnce Process { get; } = new();
    private readonly object _gate = new();
    private int _reported;

    public bool TryReport(uint displaySkillId, Action<string> write)
    {
        (int bit, string detail) = displaySkillId switch
        {
            11075 => (1, "skill=41 display=11075 phase=195/Go resource=sfx_sl_skr3014"),
            11046 => (2, "skill=46 display=11046 phase=176/Hit resource=sfx_sl_skr2001_hit"),
            _ => (0, "")
        };
        if (bit == 0 || write is null) return false;
        lock (_gate)
        {
            if ((_reported & bit) != 0) return false;
            // Consume before the diagnostic sink: a failing log must not retry
            // on later casts or stop the action, audio or server damage path.
            _reported |= bit;
        }
        try
        {
            write("original_particle_unbound " + detail +
                " reason=Shape19 Sprite未绑定，原null发射语义未恢复；仅粒子表现缺口，服务器结果不变。");
            return true;
        }
        catch (Exception) { return false; }
    }
}
