using System.Globalization;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;

int assertions = 0;
void Equal(string expected, string actual)
{
    assertions++;
    if (actual != expected) throw new InvalidOperationException($"Expected '{expected}', got '{actual}'");
}
void Hidden(bool selected, bool dead, string? name, long? hp, long? max)
{
    assertions++;
    if (MobileCombatTargetInfo.Observe(selected, dead, name, hp, max) is not null)
        throw new InvalidOperationException("Invalid or stale target must remain hidden");
}
MobileCombatTargetInfo Valid(long hp, long max) =>
    MobileCombatTargetInfo.Observe(true, false, "练习木人", hp, max)
    ?? throw new InvalidOperationException("Valid target unexpectedly hidden");

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
Equal("已锁定 · 练习木人", MobileCombatTargetFeedbackText.Name(Valid(100, 100)));
Equal("100/100 · 100%", MobileCombatTargetFeedbackText.Health(Valid(100, 100)));
Equal("999/1000 · 99%", MobileCombatTargetFeedbackText.Health(Valid(999, 1000)));
Equal("26/100 · 26%", MobileCombatTargetFeedbackText.Health(Valid(26, 100)));
Equal("25/100 · 25% · 低气血", MobileCombatTargetFeedbackText.Health(Valid(25, 100)));
Equal("1/100 · 1% · 低气血", MobileCombatTargetFeedbackText.Health(Valid(1, 100)));
Equal("1/1000 · <1% · 低气血", MobileCombatTargetFeedbackText.Health(Valid(1, 1000)));
Equal("9223372036854775807/9223372036854775807 · 100%", MobileCombatTargetFeedbackText.Health(Valid(long.MaxValue, long.MaxValue)));
Equal("1/9223372036854775807 · <1% · 低气血", MobileCombatTargetFeedbackText.Health(Valid(1, long.MaxValue)));
Hidden(false, false, "旧目标", 80, 100);
Hidden(true, true, "尸体", 0, 100);
Hidden(true, false, "未知", null, 100);
Hidden(true, false, "未知", 80, null);
Hidden(true, false, "", 80, 100);
Hidden(true, false, "零血", 0, 100);
Hidden(true, false, "无上限", 1, 0);
Hidden(true, false, "越界", 101, 100);
Equal("", MobileCombatTargetFeedbackText.Distance(Valid(100, 100)));
MobileCombatTargetInfo WithDistance(MobileCombatTargetDistance distance) =>
    MobileCombatTargetInfo.Observe(true, false, "无赖", 1440, 1440, distance)!;
void Check(bool condition)
{
    assertions++;
    if (!condition) throw new InvalidOperationException("Target-distance invariant failed");
}
var near = MobileCombatTargetDistance.Observe(true, 1, 2, 3, 4, 2.5f, 7);
Check(near is { HorizontalMeters: 5, HeightMeters: .5, LocallyInRange: true });
Equal("NEW技能距离 · 水平5.00米 · 高差0.50米\n本机距离检查通过，施放仍由服务器确认",
    MobileCombatTargetFeedbackText.Distance(WithDistance(near)));
var far = MobileCombatTargetDistance.Observe(false, 1, 2, 3, 1, 3, 3);
Check(far is { HorizontalMeters: 0, HeightMeters: 1, LocallyInRange: false });
Equal("NEW技能距离 · 水平0.00米 · 高差1.00米\n距离未满足，请手动调整位置并停止",
    MobileCombatTargetFeedbackText.Distance(WithDistance(far)));
// The helper deliberately trusts the existing gate, never distance thresholds.
Check(MobileCombatTargetDistance.Observe(true, 0, 0, 0, 500, 0, 0).LocallyInRange == true);
Check(MobileCombatTargetDistance.Observe(false, 0, 0, 0, 0, 0, 0).LocallyInRange == false);
Check(MobileCombatTargetDistance.Observe(null, 0, 0, 0, 1, 0, 0) == MobileCombatTargetDistance.Unknown);
Check(MobileCombatTargetDistance.Observe(true, float.NaN, 0, 0, 1, 0, 0) == MobileCombatTargetDistance.Unknown);
Check(MobileCombatTargetDistance.Observe(false, 0, 0, 0, 1, float.PositiveInfinity, 0) == MobileCombatTargetDistance.Unknown);
Check(MobileCombatTargetDistance.Observe(false, float.MaxValue, 0, 0, -float.MaxValue, 0, 0) == MobileCombatTargetDistance.Unknown);
Equal("NEW技能距离待同步\n请停止移动并等待当前状态，不保留旧距离",
    MobileCombatTargetFeedbackText.Distance(WithDistance(MobileCombatTargetDistance.Unknown)));
Check(MobileCombatTargetInfo.Observe(false, false, "旧目标", 1440, 1440, near) is null);
Check(MobileCombatTargetInfo.Observe(true, true, "尸体", 1440, 1440, near) is null);
Check(MobileCombatTargetFeedbackText.DistanceTooltip.Contains("不用于普通攻击范围判断"));
Console.WriteLine($"PASS target feedback: {assertions} assertions");
