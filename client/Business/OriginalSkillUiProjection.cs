namespace Jianxia2.Client.Business;

/// <summary>Display bridge only. Original study rows never grant a learned skill.</summary>
public static class OriginalSkillUiProjection
{
    public static OriginalSkillCareer? Career(int sect, int route) =>
        OriginalSkillUiCatalog.Careers.SingleOrDefault(c => c.GsSect == sect && c.GsRoute == route);

    public static OriginalSkillStudy? Study(int career, int slot) =>
        OriginalSkillUiCatalog.Studies.SingleOrDefault(s => s.Id == career * 100 + slot);

    public static CombatTestSkillView? Learned(OriginalSkillStudy study, CombatTestSkillBookSnapshot? snapshot)
    {
        if (snapshot is not { Saved: true }) return null;
        CombatTestSkillView? result = null;
        foreach (var skill in snapshot.Skills)
        {
            if (skill.Level <= 0 || !CombatTestSkillIconCatalog.TryResolve(skill.SkillId, skill.Name,
                    skill.Faction, skill.Route, skill.SourceClientSkillId, out var identity) ||
                identity is null || identity.FamilyIcon || identity.ClientSkillId != study.ClientSkillId) continue;
            // A second server identity for one original slot is ambiguous, not a license
            // to pick whichever skill happened to arrive first in a packet.
            if (result is not null) return null;
            result = skill;
        }
        return result;
    }
}
