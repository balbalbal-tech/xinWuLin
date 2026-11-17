using Jianxia2.Client.Business;

int assertions = 0;
void Check(bool condition, string name)
{
    assertions++;
    if (!condition) throw new InvalidOperationException("assertion failed: " + name);
}

Check(OrdinarySkillStageHitNotice.Format("罗汉拳", 35, 35, 10, 40) == "罗汉拳命中 · 伤害 10 · 目标气血 40", "root hit keeps root name");
Check(OrdinarySkillStageHitNotice.Format("罗汉拳", 35, 177, 12, 28) == "罗汉拳(子)命中 · 伤害 12 · 目标气血 28", "GS35 first child uses source name");
Check(OrdinarySkillStageHitNotice.Format("罗汉拳", 35, 178, 9, 19) == "罗汉拳(招)命中 · 伤害 9 · 目标气血 19", "GS35 second child uses source name");
Check(OrdinarySkillStageHitNotice.Format("迦叶腿", 36, 179, 8, 42) == "迦叶腿(子)命中 · 伤害 8 · 目标气血 42", "GS36 first child uses source name");
Check(OrdinarySkillStageHitNotice.Format("迦叶腿", 36, 180, 7, 35) == "迦叶腿(招)命中 · 伤害 7 · 目标气血 35", "GS36 second child uses source name");
Check(OrdinarySkillStageHitNotice.Format("罗汉拳", 35, 9999, 2, 18).StartsWith("GS技能9999命中", StringComparison.Ordinal), "unknown child remains numeric");

Console.WriteLine($"PASS ordinary skill stage hit notice ({assertions} assertions)");
