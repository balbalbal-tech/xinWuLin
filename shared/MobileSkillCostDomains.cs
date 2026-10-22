using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;
// Code-owned factories and immutable generated entries. No deserializable execution capabilities.
public static partial class MobileSkillCostDomains
{
    public const int CatalogVersion=46;
    public const string NewDomain="ordinary-glove-pair-cost-v3",RequirementPolicy="NEW-registered-original-mp-cost-v3";
    public static IReadOnlyList<string> SupportedDomains{get;}=Array.AsReadOnly(new[]{"seven-blade-root-cost-v2",NewDomain});
    private sealed record Entry(string Domain,int Version,int Source,int Display,int Level,int Cost,string LegacyId,Func<bool,MobileBladeActionDefinition> LegacyFactory)
    {internal string Id=>LegacyId+"-cost-domain-v"+Version;}
    private static Entry? Find(string? id)=>Entries.SingleOrDefault(e=>e.Id==id);
    public static bool IsConfigured(string? id)=>Find(id) is not null;
    public static string? LegacyDefinitionId(string? id)=>Find(id)?.LegacyId;
    public static string? DomainFor(string? id)=>Find(id)?.Domain;
    public static MobileBladeCastRequirement? RequirementFor(string? id)=>Find(id) is{} e?new(RequirementPolicy,e.Version,1005,"mp",e.Cost):null;
    public static MobileBladeActionDefinition Upgrade(MobileBladeActionDefinition legacy)
    {
        var entry=Entries.SingleOrDefault(e=>e.LegacyId==legacy.DefinitionId);
        if(entry is null)return legacy;
        if(legacy!=entry.LegacyFactory(false)&&legacy!=entry.LegacyFactory(true))throw new InvalidOperationException("cost_domain_legacy_shape");
        var digest=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(FormattableString.Invariant($"registered-mp-domain|domain={entry.Domain}|version={entry.Version}|base={legacy.ConfigurationDigest}|source={SourceDigest}|cost={entry.Cost}"))));
        return legacy with{DefinitionId=entry.Id,ManaCost=entry.Cost,Requirement=RequirementFor(entry.Id),ConfigurationDigest=digest};
    }
    public static bool MatchesWrappedDefinition(MobileBladeActionDefinition? value,MobileBladeActionDefinition legacy)=>value is not null&&Find(value.DefinitionId) is{} e&&e.LegacyId==legacy.DefinitionId&&value==Upgrade(legacy);
    public static bool MatchesDefinition(MobileBladeActionDefinition? value)=>value is not null&&Find(value.DefinitionId) is{} e&&(value==Upgrade(e.LegacyFactory(false))||value==Upgrade(e.LegacyFactory(true)));
    private static MobileBladeActionDefinition? Normalize(MobileBladeActionDefinition value)
    {
        var e=Find(value.DefinitionId);if(e is null)return value;
        foreach(bool endurance in new[]{false,true}){var old=e.LegacyFactory(endurance);if(value==Upgrade(old))return old;}
        return null;
    }
    public static bool MatchesCatalogVersion(int version,IReadOnlyList<MobileBladeActionDefinition>? values)
    {
        if(version!=CatalogVersion)return MobileBladeManaV2Contract.MatchesCatalogVersion(version,values);
        if(values is null||values.Count(v=>IsConfigured(v.DefinitionId))!=Entries.Length)return false;
        var old=values.Select(Normalize).ToArray();return old.All(v=>v is not null)&&MobileBladeManaV2Contract.MatchesCatalogVersion(45,old.Select(v=>v!).ToArray());
    }
    public static bool AcceptsClientCatalog(bool rootMode,int worldCatalog,int clientCatalog)=>rootMode?worldCatalog switch{44=>clientCatalog is 44 or 45 or 46,45=>clientCatalog is 45 or 46,46=>clientCatalog==46,_=>false}:clientCatalog==0;
    public static bool AcceptsServerCatalog(bool rootMode,int version)=>rootMode?version is 44 or 45 or 46:version==0;
}
