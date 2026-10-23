using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

// Host-owned immutable startup capability; never deserializable or caller-priced.
// It establishes only a cost. World, parent/witness, equipment, target and whole
// commit gates remain mandatory at the existing owners.
internal sealed class ConfiguredSkillResourceCost
{
    internal string Kind{get;}
    internal int Amount{get;}
    internal string Identity{get;}
    private readonly int source,display,level;
    private ConfiguredSkillResourceCost(MobileSkillRuntimeRow row)
    {
        var sourceRow=ActiveSkills.SourceSkillConfiguration.Current.Require(row.SourceSkillId);
        if(sourceRow.SourceLine!=row.TableLine||sourceRow.RawRowSha256!=row.TableLineSha256)
            throw new InvalidOperationException("configured_skill_source_row_identity");
        source=row.SourceSkillId;display=row.DisplaySkillId;level=row.Level;Kind=row.Cost.ConsumerKind;Amount=row.Cost.Amount;Identity=MobileSkillRuntimeConfiguration.Current.Identity;
    }
    private static readonly IReadOnlyDictionary<(int SourceSkillId,int Level),ConfiguredSkillResourceCost> Entries=MobileSkillRuntimeConfiguration.Current.Rows.ToDictionary(r=>(r.SourceSkillId,r.Level),r=>new ConfiguredSkillResourceCost(r));
    internal static ConfiguredSkillResourceCost Require(MobileBladeActionDefinition definition)
    {
        var sourceRow=ActiveSkills.SourceSkillConfiguration.Current.Require(definition.SourceSkillId);
        if(!sourceRow.MaxLevel.HasValue||definition.Level<1||definition.Level>sourceRow.MaxLevel.Value)
            throw new InvalidOperationException("configured_skill_source_level_domain");
        var cost=MobileSkillCostDomains.RequireCost(definition);
        if(!Entries.TryGetValue((definition.SourceSkillId,definition.Level),out var token)||token.source!=definition.SourceSkillId||token.display!=definition.DisplaySkillId||token.level!=definition.Level||token.Identity!=MobileSkillRuntimeConfiguration.Current.Identity||token.Kind!=cost.ConsumerKind||token.Amount!=cost.Amount)throw new InvalidOperationException("configured_skill_resource_capability");
        return token;
    }
    internal static ConfiguredSkillResourceCost RequireDefinitionId(string id)=>Require(MobileSkillCostDomains.ConfiguredDefinition(id)??throw new InvalidOperationException("configured_skill_resource_identity"));
}
