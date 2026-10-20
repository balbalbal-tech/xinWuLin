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
Console.WriteLine($"PASS target feedback: {assertions} assertions");
