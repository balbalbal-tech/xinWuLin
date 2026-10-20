using System.Globalization;
namespace Jianxia2.Client.Business;

// NEW read-only projection. No remembered value can turn an unknown sample
// into a health value, and selection identity is supplied by the current gate.
internal sealed record MobileCombatTargetInfo(string Name, long Hp, long MaxHp, MobileCombatTargetDistance? Distance = null)
{
    internal double Ratio => Hp / (double)MaxHp;
    internal string HealthText => Hp.ToString(CultureInfo.InvariantCulture) + "/" + MaxHp.ToString(CultureInfo.InvariantCulture);
    internal static MobileCombatTargetInfo? Observe(bool selectionCurrent, bool dead, string? name, long? hp, long? maxHp,
        MobileCombatTargetDistance? distance = null)
    {
        if (!selectionCurrent || dead || string.IsNullOrWhiteSpace(name) || hp is not > 0 || maxHp is not > 0 || hp > maxHp)
            return null;
        return new(name, hp.Value, maxHp.Value, distance);
    }
}

// NEW display-only distances. The existing Networking preflight supplies the
// range decision; rounded display values must never decide cast eligibility.
internal sealed record MobileCombatTargetDistance(double? HorizontalMeters, double? HeightMeters, bool? LocallyInRange)
{
    internal static readonly MobileCombatTargetDistance Unknown = new(null, null, null);
    internal static MobileCombatTargetDistance Observe(bool? locallyInRange,
        float selfX, float selfY, float selfZ, float targetX, float targetY, float targetZ)
    {
        if (locallyInRange is null || !float.IsFinite(selfX) || !float.IsFinite(selfY) || !float.IsFinite(selfZ) ||
            !float.IsFinite(targetX) || !float.IsFinite(targetY) || !float.IsFinite(targetZ)) return Unknown;
        // Match the existing wire-space preflight's float subtraction before
        // conversion to double, including overflow rejection. No range constant.
        double x = selfX - targetX, y = selfY - targetY, z = selfZ - targetZ;
        if (!double.IsFinite(x) || !double.IsFinite(y) || !double.IsFinite(z)) return Unknown;
        return new(Math.Sqrt(x * x + z * z), Math.Abs(y), locallyInRange);
    }
}
