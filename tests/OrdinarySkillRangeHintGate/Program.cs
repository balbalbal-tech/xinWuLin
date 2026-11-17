using Jianxia2.Client.Business;
using Jianxia2.Shared;

int assertions = 0;
void Check(bool condition, string name)
{
    assertions++;
    if (!condition) throw new InvalidOperationException("assertion failed: " + name);
}

var outside35 = new ActiveSkillRootRangeHint(0, 0, 35, 1, 96, false);
var inside35 = outside35 with { InRange = true };
var outside36 = outside35 with { SkillId = 36 };

Check(!OrdinarySkillRangeHintGate.CanAttempt(35, outside35), "matching confirmed out-of-range hint gates skill 35");
Check(OrdinarySkillRangeHintGate.CanAttempt(35, inside35), "matching in-range hint permits attempt");
Check(OrdinarySkillRangeHintGate.CanAttempt(35, null), "missing projection preserves existing behavior");
Check(OrdinarySkillRangeHintGate.CanAttempt(35, outside36), "other skill projection cannot gate this skill");
Check(!OrdinarySkillRangeHintGate.CanAttempt(36, outside36), "skill 36 uses its own matching projection");

Console.WriteLine($"PASS ordinary skill range-hint send gate ({assertions} assertions)");
