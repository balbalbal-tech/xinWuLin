using System.Globalization;
namespace Jianxia2.Client.Business;

// NEW read-only projection. No remembered value can turn an unknown sample
// into a health value, and selection identity is supplied by the current gate.
internal sealed record MobileCombatTargetInfo(string Name, long Hp, long MaxHp)
{
    internal double Ratio => Hp / (double)MaxHp;
    internal string HealthText => Hp.ToString(CultureInfo.InvariantCulture) + "/" + MaxHp.ToString(CultureInfo.InvariantCulture);
    internal static MobileCombatTargetInfo? Observe(bool selectionCurrent, bool dead, string? name, long? hp, long? maxHp)
    {
        if (!selectionCurrent || dead || string.IsNullOrWhiteSpace(name) || hp is not > 0 || maxHp is not > 0 || hp > maxHp)
            return null;
        return new(name, hp.Value, maxHp.Value);
    }
}
