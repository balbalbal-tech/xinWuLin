namespace Jianxia2.Server.GS.WalkStep;

// Code-owned capability, not a deserializable DTO. Validated startup instances
// and the retained legacy registries are the only constructor callers. This does not grant a learned skill: the Host must
// first admit the immutable definition, equipment, resources and target.
public sealed partial class ConfiguredSkillManaDebit
{
    public int SourceSkillId { get; }
    public int DisplaySkillId { get; }
    public int Level { get; }
    public int Cost { get; }
    private readonly bool requiresRootCombat;
    private ConfiguredSkillManaDebit(int source,int display,int level,int cost,bool root)
    {SourceSkillId=source;DisplaySkillId=display;Level=level;Cost=cost;requiresRootCombat=root;}
    public static ConfiguredSkillManaDebit Require(int source,int display,int level,int definitionCost,bool rootCombat)
    {
        var value=Rows.FirstOrDefault(r=>r.SourceSkillId==source&&r.DisplaySkillId==display&&r.Level==level);
        if(value is null||value.Cost!=definitionCost||value.requiresRootCombat&&!rootCombat)
            throw new InvalidOperationException("configured_skill_mana_definition_mismatch");
        return value;
    }
    public static ConfiguredSkillManaDebit RequireV2(int source,int display,int level,int definitionCost)
    {
        var value=V2Rows.SingleOrDefault(r=>r.SourceSkillId==source&&r.DisplaySkillId==display&&r.Level==level);
        if(value is null||value.Cost!=definitionCost)throw new InvalidOperationException("configured_skill_mana_v2_definition_mismatch");
        return value;
    }
    private sealed record DomainDebitEntry(string Domain,string SourceDigest,ConfiguredSkillManaDebit Debit);
    public static ConfiguredSkillManaDebit RequireDomain(string domain,string sourceDigest,int source,int display,int level,int definitionCost)
    {
        var value=DomainEntries.SingleOrDefault(e=>e.Domain==domain&&e.SourceDigest==sourceDigest&&e.Debit.SourceSkillId==source&&e.Debit.DisplaySkillId==display&&e.Debit.Level==level)?.Debit;
        if(value is null||value.Cost!=definitionCost)throw new InvalidOperationException("configured_skill_cost_definition");
        return value;
    }
    internal void Validate()
    {
        if(Cost is <1 or >1000000||!Rows.Concat(V2Rows).Concat(DomainEntries.Select(e=>e.Debit)).Any(row=>ReferenceEquals(row,this)))
            throw new InvalidOperationException("configured_skill_mana_capability");
    }
}
