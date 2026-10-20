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

    internal static string Distance(MobileCombatTargetInfo info) => info.Distance switch
    {
        null => "", // Practice retains its existing independent presentation.
        { HorizontalMeters: { } horizontal, HeightMeters: { } height, LocallyInRange: { } within } =>
            "NEW技能距离 · 水平" + horizontal.ToString("0.00", CultureInfo.InvariantCulture) +
            "米 · 高差" + height.ToString("0.00", CultureInfo.InvariantCulture) + "米\n" +
            (within ? "本机距离检查通过，施放仍由服务器确认" : "距离未满足，请手动调整位置并停止"),
        _ => "NEW技能距离待同步\n请停止移动并等待当前状态，不保留旧距离"
    };

    internal const string DistanceTooltip = "NEW只读技能距离提示：使用当前所选目标与本机线协议位置，数值四舍五入显示；" +
        "是否在范围内直接采用现有未舍入距离检查，不代表武器、资源或冷却已就绪，也不是服务器施放确认。" +
        "不用于普通攻击范围判断，不自动移动、攻击或重试。";
}
