namespace Jianxia2.Client.Business;

// Only confirmed learned rows enter this NEW textual directory. Source artwork
// catalogs cannot add identities, executable levels, or persistent bindings.
public static class CombatTestLearnedDirectory
{
    public static IReadOnlyList<CombatTestSkillView> Rows(CombatTestSkillBookSnapshot? snapshot,string? filter,bool bindableOnly=false)
    {
        if(snapshot is not{Saved:true})return Array.Empty<CombatTestSkillView>();
        string query=(filter??"").Trim();
        return snapshot.Skills.Where(s=>(!bindableOnly||HasBindableLevel(s))&&(query.Length==0||s.Name.Contains(query,StringComparison.OrdinalIgnoreCase)||
            s.SkillId.ToString(System.Globalization.CultureInfo.InvariantCulture).Contains(query,StringComparison.Ordinal)))
            .OrderBy(s=>s.SkillId).ToArray();
    }
    public static bool HasBindableLevel(CombatTestSkillView skill)
    {
        for(int level=1;level<=Math.Min(skill.Level,skill.MaximumExecutableLevel);level++)
            if(CanBind(skill,level))return true;
        return false;
    }
    public static bool CanBind(CombatTestSkillView? skill,int level)=>skill is{Supported:true,Passive:false}&&
        level>=1&&level<=skill.Level&&level<=skill.MaximumExecutableLevel&&
        CombatTestSkillBook.SupportsLevel(skill.SkillId,skill.ExecutionKind,level);
    // Current-enemy shortcut only. Area/ground/self and unknown execution kinds
    // are not inferred from the existence of a learned row.
    public static bool CanCastAtCurrentTarget(CombatTestSkillView? skill,int level)=>
        CanBind(skill,level)&&CombatTestSkillBook.IsSingleImpact(skill!.SkillId,skill.ExecutionKind);
    public static bool Bind(CombatTestSkillBook book,long epoch,int skillId,int level,int slot,CombatTestSkillBinding? previous)
    {
        if(!book.Ready||book.Epoch!=epoch||slot<0||slot>=CombatTestSkillBook.SlotCount||
            !ReferenceEquals(book.Bindings[slot],previous)||!CanBind(book.Skill(skillId),level))return false;
        return book.Select(skillId,level)&&book.Bind(slot);
    }
}
