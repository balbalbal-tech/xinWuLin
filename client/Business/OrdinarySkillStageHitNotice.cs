namespace Jianxia2.Client.Business;

// Used only after ActiveSkillEventReceipts admits a live Damage event. The
// child labels below are the pinned GS names; unknown stage IDs stay explicit
// numeric IDs rather than being assigned an invented localized name.
internal static class OrdinarySkillStageHitNotice
{
    internal static string Format(string rootName, int rootSkillId, int stageSkillId, int damage, int hpAfter)
    {
        string stageName = StageName(rootSkillId, stageSkillId) ??
            (rootSkillId == stageSkillId ? rootName : $"GS技能{stageSkillId}");
        return $"{stageName}命中 · 伤害 {damage} · 目标气血 {hpAfter}";
    }

    private static string? StageName(int root, int stage) => (root, stage) switch
    {
        (35, 177) => "罗汉拳(子)",
        (35, 178) => "罗汉拳(招)",
        (36, 179) => "迦叶腿(子)",
        (36, 180) => "迦叶腿(招)",
        _ => null
    };
}
