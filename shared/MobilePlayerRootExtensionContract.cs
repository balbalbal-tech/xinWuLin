using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

public enum MobilePlayerSkillKind { DirectAttack, SelfSupport, Passive, TargetControl }
// Typed, closed extension slots. Catalog version is not a count. Study metadata
// cannot register or execute a skill; every active slot has a source identity,
// exact real item/cost, named server arithmetic and original presentation closure.
public sealed record MobilePlayerRootSpec(int GsSkillId,int ClientSkillId,MobilePlayerSkillKind Kind,
    int GsWeaponMask,uint ItemType,string CostKind,int Cost,uint ChantMs,uint ChannelMs,uint CastMs,
    int StopMs,int CooldownMs,int PrimaryHitCount,string SourceSha256,string DefinitionId)
{
    public MobileBladeCastRequirement Requirement=>new(MobileLuohanRootContract.RequirementPolicyId,1,ItemType,CostKind,Cost);
    public MobileBladeCooldownPolicy Cooldown=>new("NEW-player-root-"+GsSkillId+"-cooldown-utc-ms-v1",1,CooldownMs);
}
public static class MobilePlayerRootExtensionContract
{
    public static string UpgradeError=>FormattableString.Invariant($"mobile_player_skill_catalog_upgrade_required：请更新配套客户端（技能目录v{MobileBladeRootCombatContract.ActionCatalogVersion}）");
    public static bool AcceptsClientCatalog(bool rootMode,int version)=>rootMode?version==MobileBladeRootCombatContract.ActionCatalogVersion:version==0;
    public const string PolicyId="NEW-source-player-roots42-51-single-primary-v1";
    public const string WuyingDefinitionId="gs42-mobile11076-l1-root-combat-v1";
    public const string IndraDefinitionId="gs51-mobile11058-l1-root-combat-v1";
    public const string CanonicalRules="source-player-study-only|gs42-11076-real1005-gas3-X30|gs51-11058-real1010-mp65-X180-Z100|NEW-single-primary-original187-188-193-194-195-176-197|no-source-children-or-combo-admission|same-target-creation|accepted-wholecommit|cancel-no-refund|replay-no-charge|cold-no-reset|legacy13-unchanged";
    public static IReadOnlyList<MobilePlayerRootSpec> All {get;}=Array.AsReadOnly(new[]
    {
        new MobilePlayerRootSpec(42,11076,MobilePlayerSkillKind.DirectAttack,1,1005,"gas",3,0,0,566,1000,4000,1,"1178b6cf12b87a1f9ded607b7c6a65bf6af8a3b230e44d410c1aff7bb97e33d4",WuyingDefinitionId),
        new MobilePlayerRootSpec(51,11058,MobilePlayerSkillKind.DirectAttack,256,1010,"mp",65,0,1166,433,2067,6000,1,"0662677a5e34bf1548cabeb90d3eedcd33402f8534dcdce7b72b72c5484aef78",IndraDefinitionId)
    });
    public static string Sha256 {get;}=Digest(PolicyId+"|"+CanonicalRules+"|"+string.Join("|",All.Select(s=>Canonical(s))));
    private static string Canonical(MobilePlayerRootSpec s)=>FormattableString.Invariant($"{s.GsSkillId}:{s.ClientSkillId}:{s.Kind}:{s.GsWeaponMask}:{s.ItemType}:{s.CostKind}:{s.Cost}:{s.ChantMs}:{s.ChannelMs}:{s.CastMs}:{s.StopMs}:{s.CooldownMs}:{s.PrimaryHitCount}:{s.SourceSha256}:{s.DefinitionId}");
    private static string Digest(string text)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    public static MobilePlayerRootSpec? Find(string? id)=>All.SingleOrDefault(s=>s.DefinitionId==(MobileSkillCostDomains.BaseDefinitionId(id)??id));
    public static MobilePlayerRootSpec? FindClient(int id)=>All.SingleOrDefault(s=>s.ClientSkillId==id);
    public static bool MatchesIdentity(int gs,int client)=>PlayerSkillCatalog.Matches(gs,client)&&All.Any(s=>s.GsSkillId==gs&&s.ClientSkillId==client);
    public static MobileBladeActionDefinition Definition(MobilePlayerRootSpec s)
    {
        if(!All.Contains(s)||!MatchesIdentity(s.GsSkillId,s.ClientSkillId))throw new InvalidDataException("player_root_source_identity");
        return new(){SourceSkillId=s.GsSkillId,DisplaySkillId=s.ClientSkillId,DefinitionId=s.DefinitionId,Level=1,
            ManaCost=s.CostKind=="mp"?s.Cost:0,ChantMilliseconds=s.ChantMs,ChannelMilliseconds=s.ChannelMs,CastMilliseconds=s.CastMs,
            NormalStopMilliseconds=s.StopMs,Cooldown=s.Cooldown,Requirement=s.Requirement,
            ConfigurationDigest=Digest(PolicyId+"|"+CanonicalRules+"|"+Canonical(s))};
    }
    // Endurance wraps the configuration digest; exact mode digest is verified by
    // the Host's definition resolver. The client verifies all executable fields.
    public static bool MatchesDefinition(MobileBladeActionDefinition? d)=>MobileSkillCostDomains.IsConfigured(d?.DefinitionId)?
        Find(d!.DefinitionId) is not null&&MobileSkillCostDomains.MatchesDefinition(d):d is not null&&Find(d.DefinitionId) is{} s&&
        MatchesIdentity(d.SourceSkillId,d.DisplaySkillId)&&d.Level==1&&d.ManaCost==(s.CostKind=="mp"?s.Cost:0)&&
        d.ChantMilliseconds==s.ChantMs&&d.ChannelMilliseconds==s.ChannelMs&&d.CastMilliseconds==s.CastMs&&
        d.NormalStopMilliseconds==s.StopMs&&d.Requirement==s.Requirement&&d.Cooldown==s.Cooldown&&d.Followup is null&&
        d.ConfigurationDigest is{Length:64}&&d.ConfigurationDigest.All(char.IsAsciiHexDigit);
}
