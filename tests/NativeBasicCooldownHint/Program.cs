using Jianxia2.Client.UI;
using Jianxia2.Shared;

var pending = new SkillState { Id = "11017", ReadyAtUnixMs = 1250 };
Check(NativeBasicCooldownHint.Format(pending, 0).Contains("剩余 1.3 秒"), "round remaining time up to tenths");
Check(NativeBasicCooldownHint.Format(pending, 1200).Contains("剩余 0.1 秒"), "show final tenth before deadline");
Check(NativeBasicCooldownHint.Format(pending, 1250).Contains("已就绪"), "deadline is ready");
Check(NativeBasicCooldownHint.Format(pending, 1300).Contains("已就绪"), "past deadline is ready");
Check(NativeBasicCooldownHint.Format(null, 0).Contains("不表示已就绪"), "missing server state never implies readiness");
Console.WriteLine("Native 11017 cooldown presentation: 5 assertions passed");

static void Check(bool condition, string label)
{
    if (!condition) throw new InvalidOperationException("assertion failed: " + label);
}
