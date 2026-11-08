using Jianxia2.SourceComponents;
int checks = 0;
void Check(bool result) { checks++; if (!result) throw new Exception($"check {checks}"); }
foreach (short adjustment in new short[] { short.MinValue, -101, -100, -1, 0, 1, 100, short.MaxValue })
foreach (int value in new[] { int.MinValue, -1, 0, 1, int.MaxValue })
{
    var priority = new BlueTargetPriority([
        new(value, value, value, adjustment),
        new(7, 200, 270, 12),
        new(-3, -200, -270, -17)]);
    priority.ClearTargets5e20d2();
    Check(priority.Inspect(0) == new BlueTargetSlot(0, 0, 0, adjustment));
    Check(priority.Inspect(1) == new BlueTargetSlot(0, 0, 0, 12));
    Check(priority.Inspect(2) == new BlueTargetSlot(0, 0, 0, -17));
    Check(priority.Select5e1f5c() == 0);
    priority.ClearTargets5e20d2();
    Check(priority.Inspect(0) == new BlueTargetSlot(0, 0, 0, adjustment));
    // The actual damage writer fills the last empty slot and must retain its modifier.
    Check(priority.ApplyDamageTail5e15ca(20, 100, 999, () => 123) == 1);
    Check(priority.Inspect(2) == new BlueTargetSlot(20, 100, 123, -17));
    Check(priority.Select5e1f5c() == 20);
}
Console.WriteLine($"PASS {checks} checks; original three-target reset and retained adjustment reuse; no Host scheduling claim");
