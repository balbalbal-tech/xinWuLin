using System.Globalization;
using Jianxia2.Client.Business;

namespace Jianxia2.Client.UI;

// NEW presentation only. The existing selection and authoritative-health gates
// decide whether this text exists; this helper never remembers or predicts HP.
internal static class MobileCombatTargetFeedbackText
{
    internal static string Name(MobileCombatTargetInfo info) => "已锁定 · " + info.Name;

    internal static string Health(MobileCombatTargetInfo info)
    {
        // Decimal keeps the full Int64 range safe and avoids rounding a damaged
        // target up to 100%. A living target below 1% must not read as dead/0%.
        decimal percent = info.Hp * 100m / info.MaxHp;
        string shown = percent < 1 ? "<1" : decimal.Floor(percent).ToString(CultureInfo.InvariantCulture);
        string cue = percent <= 25 ? " · 低气血" : "";
        return info.HealthText + " · " + shown + "%" + cue;
    }
}
