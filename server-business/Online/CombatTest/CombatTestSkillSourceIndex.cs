namespace Jianxia2.BusinessHost.CombatTest;

// Only for the fixed, fully materialized, non-null source table. No caller input,
// learned state, authority, skill capability or decorated snapshot is cached.
internal sealed class CombatTestSkillSourceIndex
{
    private readonly ILookup<int, CombatTestSkillSource> byId;

    internal CombatTestSkillSourceIndex(CombatTestSkillSource[] definitions)
    {
        ArgumentNullException.ThrowIfNull(definitions);
        byId = definitions.ToLookup(s => s.SkillId);
    }

    // Keep Single(predicate), including its missing/duplicate exception behavior.
    // Unlike ToDictionary, an unrelated duplicate does not reject a unique ID.
    internal CombatTestSkillSource Single(int id) => byId[id].Single(s => s.SkillId == id);
}
