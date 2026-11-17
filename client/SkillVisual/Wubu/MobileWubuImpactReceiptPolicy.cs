namespace Jianxia2.Client.SkillVisual.Wubu;

/// <summary>Restricts the ordinary-root Wubu source hit to its admitted positive 176 receipt.</summary>
public static class MobileWubuImpactReceiptPolicy
{
    public const int SourceSkillId = 2360, DisplaySkillId = 11027, Level = 1;

    public static bool Admits(int sourceSkillId, int displaySkillId, bool rootCombat, int level,
        int attackResult, long damage, int impactOrdinal) =>
        sourceSkillId == SourceSkillId && displaySkillId == DisplaySkillId && rootCombat && level == Level &&
        attackResult == 2 && damage > 0 && impactOrdinal == 1;
}
