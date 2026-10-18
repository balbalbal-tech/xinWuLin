using Jianxia2.Client.Business;

int checks = 0;
void Check(bool condition, string label) { if (!condition) throw new Exception(label); checks++; Console.WriteLine("PASS " + label); }
var actual = MobileCombatTargetInfo.Observe(true, false, "无赖", 63, 120);
Check(actual is { Name: "无赖", Hp: 63, MaxHp: 120 } && actual.HealthText == "63/120" && actual.Ratio == 63d / 120, "current known values are displayed exactly");
Check(MobileCombatTargetInfo.Observe(false, false, "无赖", 63, 120) is null, "invalidated owner scope creation or death selection clears the projection");
Check(MobileCombatTargetInfo.Observe(true, true, "无赖", 63, 120) is null && MobileCombatTargetInfo.Observe(true, false, "无赖", 0, 120) is null, "death or known zero HP clears before any fabricated live bar");
Check(MobileCombatTargetInfo.Observe(true, false, null, 63, 120) is null && MobileCombatTargetInfo.Observe(true, false, " ", 63, 120) is null, "unknown name is not replaced by an invented template label");
Check(MobileCombatTargetInfo.Observe(true, false, "无赖", null, 120) is null && MobileCombatTargetInfo.Observe(true, false, "无赖", 63, null) is null, "either unknown health value suppresses the complete information bar");
Check(MobileCombatTargetInfo.Observe(true, false, "无赖", 1, 0) is null && MobileCombatTargetInfo.Observe(true, false, "无赖", -1, 120) is null && MobileCombatTargetInfo.Observe(true, false, "无赖", 121, 120) is null, "invalid ranges are not clamped into invented truth");
var large = MobileCombatTargetInfo.Observe(true, false, "known", long.MaxValue, long.MaxValue);
Check(large is not null && large.Ratio == 1 && large.HealthText == "9223372036854775807/9223372036854775807", "known large integers are preserved without integer division or overflow");
Check(MobileCombatTargetInfo.Observe(false, false, "new creation", 120, 120) is null && MobileCombatTargetInfo.Observe(true, false, "new creation", 120, 120)?.Name == "new creation", "replacement data requires a newly current selection rather than UID rebinding");
Console.WriteLine($"FINALPASS {checks} selected-target projection checks; lifecycle gate itself is existing code, no network or rendered UI claim");
