using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;
// Closed seven-root cost domain. Damage, timings, equipment and old identities are not configured here.
public static partial class MobileBladeManaV2Contract
{
    public const int CatalogVersion=45,LegacyCatalogVersion=44;
    public const string RequirementPolicy="NEW-seven-root-source-mana-v2";
    public static bool AcceptsClientCatalog(bool rootMode,bool v2World,int version)=>rootMode?(v2World?version==CatalogVersion:version is LegacyCatalogVersion or CatalogVersion):version==0;
    public static bool AcceptsServerCatalog(bool rootMode,int version)=>rootMode?version is LegacyCatalogVersion or CatalogVersion:version==0;
    private const string Suffix="-cost-v2";
    private sealed record Entry(int Source,int Display,int Level,int Cost,string LegacyId);
    // Exact generated identity map. Never strip a caller-provided suffix.
    internal static string? LegacyDefinitionIdForV2(string? id)=>Entries.SingleOrDefault(e=>e.LegacyId+Suffix==id)?.LegacyId;
    public static bool IsV2(string? id)=>LegacyDefinitionIdForV2(id) is not null;
    public static MobileBladeCastRequirement? RequirementFor(string? id)
    {
        var e=Entries.SingleOrDefault(e=>e.LegacyId+Suffix==id);
        return e is null?null:new(RequirementPolicy,2,1001,"mp",e.Cost);
    }
    public static MobileBladeActionDefinition Upgrade(MobileBladeActionDefinition legacy)
    {
        var e=Entries.SingleOrDefault(e=>e.Source==legacy.SourceSkillId);
        if(e is null)return legacy;
        if(legacy.DefinitionId!=e.LegacyId||legacy.DisplaySkillId!=e.Display||legacy.Level!=e.Level||!MobileBladeRootAdmissionShapes.MatchesLegacyDefinition(legacy))throw new InvalidOperationException("mana_v2_legacy_shape");
        string digest=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(FormattableString.Invariant($"seven-blade-root-cost-v2|base={legacy.ConfigurationDigest}|source={SourceDigest}|mp={e.Cost}"))));
        return legacy with{DefinitionId=e.LegacyId+Suffix,ManaCost=e.Cost,Requirement=RequirementFor(e.LegacyId+Suffix),ConfigurationDigest=digest};
    }
    private static MobileBladeActionDefinition? LegacyShape(MobileBladeActionDefinition? value)
    {
        if(value is null)return null;
        var e=Entries.SingleOrDefault(e=>e.LegacyId+Suffix==value.DefinitionId);
        if(e is null||value.SourceSkillId!=e.Source||value.DisplaySkillId!=e.Display||value.Level!=e.Level||value.ManaCost!=e.Cost||value.Requirement!=RequirementFor(value.DefinitionId))return null;
        var old=MobileBladeRootAdmissionShapes.RequirementFor(e.LegacyId)!;
        return value with{DefinitionId=e.LegacyId,ManaCost=old.Amount,Requirement=old};
    }
    public static bool MatchesDefinition(MobileBladeActionDefinition? value)=>LegacyShape(value) is{} old&&MobileBladeRootAdmissionShapes.MatchesLegacyDefinition(old);
    public static bool MatchesCatalog(IReadOnlyList<MobileBladeActionDefinition>? values)
    {
        if(values is null||values.Count(v=>IsV2(v.DefinitionId))!=Entries.Length)return false;
        var normalized=values.Select(v=>IsV2(v.DefinitionId)?LegacyShape(v):v).ToArray();
        return normalized.All(v=>v is not null)&&MobileBladeRootAdmissionShapes.MatchesLegacyCatalog(normalized.Select(v=>v!).ToArray());
    }
    public static bool MatchesCatalogVersion(int version,IReadOnlyList<MobileBladeActionDefinition>? values)=>version==LegacyCatalogVersion?MobileBladeRootAdmissionShapes.MatchesLegacyCatalog(values):version==CatalogVersion&&MatchesCatalog(values);
}
