using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;
// Two source readers and three closed resource owners. Configuration never grants a new execution family.
public static partial class MobileSkillCostDomains
{
    public const int CatalogVersion=46;
    public const string NewDomain="startup-source-backed-cost-v2",RequirementPolicy="NEW-startup-source-backed-cost-v2";
    public static IReadOnlyList<string> SupportedDomains{get;}=Array.AsReadOnly(new[]{NewDomain});
    public static string SourceDigest=>MobileSkillRuntimeConfiguration.Current.Identity;
    private static string Id(MobileSkillRuntimeRow row)=>MobileSkillRuntimeConfiguration.Template(row.SourceSkillId,row.Level).Standard.DefinitionId+"-startup-cost-"+SourceDigest;
    private static MobileSkillRuntimeRow? Find(string? id)=>id is null?null:MobileSkillRuntimeConfiguration.Current.Rows.SingleOrDefault(e=>Id(e)==id);
    public static bool IsConfigured(string? id)=>Find(id) is not null;
    // Routing only: exact registered current identity, never suffix stripping.
    // A routing result is not authority; callers still validate complete definitions.
    public static string? BaseDefinitionId(string? id)=>Find(id) is{} row?MobileSkillRuntimeConfiguration.Template(row.SourceSkillId,row.Level).Standard.DefinitionId:null;
    public static bool MatchesWorldDefinition(MobileBladeActionDefinition? value,string? mode)
    {
        if(value is null||Find(value.DefinitionId) is not{} row)return false;
        var template=MobileSkillRuntimeConfiguration.Template(row.SourceSkillId,row.Level);
        return mode switch
        {
            MobileBladeRootCombatContract.RuntimeMode or MobileBladeRootFieldContract.RuntimeMode=>value==Upgrade(template.Standard),
            MobileBladeRootEnduranceContract.RuntimeMode=>value==Upgrade(template.Endurance),
            _=>false
        };
    }
    public static bool MatchesWorldCatalog(IReadOnlyList<MobileBladeActionDefinition>? values,string? mode)=>values is not null&&
        values.Where(v=>IsConfigured(v.DefinitionId)).All(v=>MatchesWorldDefinition(v,mode));
    // Return original execution identity even for former cost-v2 blade wrappers.
    public static string? LegacyDefinitionId(string? id)=>Find(id) is{} row?MobileBladeManaV2Contract.LegacyDefinitionIdForV2(MobileSkillRuntimeConfiguration.Template(row.SourceSkillId,row.Level).Standard.DefinitionId)??MobileSkillRuntimeConfiguration.Template(row.SourceSkillId,row.Level).Standard.DefinitionId:null;
    public static string? DomainFor(string? id)=>Find(id) is not null?NewDomain:null;
    public static MobileBladeCastRequirement? RequirementFor(string? id)=>Find(id) is{} e?new(RequirementPolicy,1,MobileSkillRuntimeConfiguration.Template(e.SourceSkillId,e.Level).Standard.Requirement!.WeaponType,e.Cost.ConsumerKind,e.Cost.Amount):null;
    // Sealed intermediate recipe only: never produces an accepted health policy.
    // Current consumers must still validate the complete Upgrade result.
    internal static string HistoricalEnduranceDigest(string original)=>Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(
        "blade-root-endurance-config-v1|base-definition="+original+"|health-policy=NEW-single28732-test144x10-v1|version=1|base-hp=144|multiplier=10|maximum-hp=1440|target=28732|map=8")));
    public static MobileBladeActionDefinition Upgrade(MobileBladeActionDefinition legacy)
    {
        var entry=MobileSkillRuntimeConfiguration.Current.Rows.SingleOrDefault(e=>MobileSkillRuntimeConfiguration.Template(e.SourceSkillId,e.Level).Standard.DefinitionId==legacy.DefinitionId);
        if(entry is null)return legacy;
        var template=MobileSkillRuntimeConfiguration.Template(entry.SourceSkillId,entry.Level);
        if(legacy!=template.Standard&&legacy!=template.Endurance)throw new InvalidOperationException("cost_domain_legacy_shape");
        string sourceHealth=legacy==template.Endurance?"|source-health="+SourceTargetHealth.ConfigurationSha256:"";
        string sourceDefense=SourceTargetDefense.IsPrimarySource(entry.SourceSkillId)?"|type1-source-defense-v3="+SourceTargetDefense.ConfigurationSha256:"";
        var digest=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(FormattableString.Invariant($"startup-resource-domain-v2|base={legacy.ConfigurationDigest}|content={SourceDigest}|script={entry.Source.Sha256}|line={entry.TableLineSha256}|kind={entry.Cost.ConsumerKind}|field={entry.Cost.SourceField}|cost={entry.Cost.Amount}|effective-table={MobileSkillRuntimeConfiguration.Current.EffectiveGasTable.Sha256}{sourceHealth}{sourceDefense}"))));
        return legacy with{DefinitionId=Id(entry),ManaCost=entry.ManaCost,Requirement=RequirementFor(Id(entry)),
            AggregatedQiCost=entry.Cost.ConsumerKind=="aggregated_qi"?legacy.AggregatedQiCost! with{Amount=entry.Cost.Amount}:legacy.AggregatedQiCost,ConfigurationDigest=digest};
    }
    // Only complete registered definitions resolve; a source ID or caller amount is not authority.
    public static MobileSkillRuntimeCost RequireCost(MobileBladeActionDefinition definition)
    {
        if(!MatchesDefinition(definition)||Find(definition.DefinitionId) is not{} row)throw new InvalidOperationException("configured_skill_resource_definition");
        return row.Cost;
    }
    public static MobileBladeActionDefinition? ConfiguredDefinition(string? id)
    {
        var row=Find(id);return row is null?null:Upgrade(MobileSkillRuntimeConfiguration.Template(row.SourceSkillId,row.Level).Standard);
    }
    public static bool MatchesWrappedDefinition(MobileBladeActionDefinition? value,MobileBladeActionDefinition legacy)=>value is not null&&Find(value.DefinitionId) is not null&&value==Upgrade(legacy);
    public static bool MatchesDefinition(MobileBladeActionDefinition? value)
    {
        if(value is null||Find(value.DefinitionId) is not{} e)return false;
        var template=MobileSkillRuntimeConfiguration.Template(e.SourceSkillId,e.Level);return value==Upgrade(template.Standard)||value==Upgrade(template.Endurance);
    }
    private static MobileBladeActionDefinition? Normalize(MobileBladeActionDefinition value)
    {
        var e=Find(value.DefinitionId);if(e is null)return value;
        var template=MobileSkillRuntimeConfiguration.Template(e.SourceSkillId,e.Level);
        if(value==Upgrade(template.Standard))return template.Standard;
        if(value==Upgrade(template.Endurance))return template.Endurance;
        return null;
    }
    public static bool MatchesCatalogVersion(int version,IReadOnlyList<MobileBladeActionDefinition>? values)
    {
        if(version!=CatalogVersion)return MobileBladeManaV2Contract.MatchesCatalogVersion(version,values);
        if(values is null||values.Count(v=>IsConfigured(v.DefinitionId))!=MobileSkillRuntimeConfiguration.Current.Rows.Count)return false;
        var old=values.Select(Normalize).ToArray();return old.All(v=>v is not null)&&MobileBladeManaV2Contract.MatchesCatalogVersion(45,old.Select(v=>v!).ToArray());
    }
    public static bool AcceptsClientCatalog(bool rootMode,int worldCatalog,int clientCatalog)=>rootMode?worldCatalog==46&&clientCatalog==46:clientCatalog==0;
    public static bool AcceptsServerCatalog(bool rootMode,int version)=>rootMode?version==46:version==0;
    public static bool MatchesAuthentication(bool rootMode,int catalog,string? identity)=>rootMode?catalog==46&&identity==SourceDigest:catalog==0&&identity is null;
}
