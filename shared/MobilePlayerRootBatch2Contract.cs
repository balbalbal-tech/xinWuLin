using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// Catalog19 and its policy/hash remain immutable historical interpreters.
// This catalog20 extension is separately activated on its first accepted cast.
// Neither catalogue data nor a child identity grants player execution.
public static class MobilePlayerRootBatch2Contract
{
    public const string PolicyId="NEW-player-roots42-three-2458-primary-catalog20-v1";
    public const string WuyingDefinitionId="gs42-mobile11076-l1-three-impact-v2";
    public const string YangyanDefinitionId="gs2458-mobile11926-l1-root-combat-v1";
    public const string LethalSkip="wuying-three-target-lethal";
    public const string CanonicalRules=
        "catalog19-definitions-policy-hash-history-unchanged|append-only-catalog20-first-sequence|" +
        "42-family-cooldown4000|42-188-189-X30-X30-X85|NEW-single-target-three-ordinal0-300-600ms|" +
        "one-wholecommit-per-ordinal-continuous-two-RNG-streams|cancel-or-lethal-no-later-hit|" +
        "no190191-byte-RNG-replacement-or-original-combo-prerequisite|" +
        "188sha=ffcc54d4ac123c5f5d433b9e7bbe1ae41515b9899f1ac65ff53f3ac4687c1591|" +
        "189sha=92e7fb8eab86bdd6c3034773a4882e417550131448d50905e55f8d39b7741e2c|" +
        "2458-GS-AtoE360-MP1-real1001-primary-only|Unity-animation-stages-not-numeric-parity|" +
        "no2481-gas-or2465-proc|source187-188-193-194-195-176-197-no-new-original-wire|" +
        "same-target-creation-current-live-lease|accepted-wholecommit-cancel-no-refund-replay-no-charge-cold-no-reset";
    public static readonly MobilePlayerRootSpec Wuying=new(42,11076,MobilePlayerSkillKind.DirectAttack,1,1005,
        "gas",3,0,0,566,1000,4000,3,"1178b6cf12b87a1f9ded607b7c6a65bf6af8a3b230e44d410c1aff7bb97e33d4",WuyingDefinitionId);
    public static readonly MobilePlayerRootSpec Yangyan=new(2458,11926,MobilePlayerSkillKind.DirectAttack,8,1001,
        "mp",1,0,633,366,1000,1500,1,"b7fecbfea4843391fc5cc3abc50127c60cec52b2f41e84c8f981169f0b8be4b3",YangyanDefinitionId);
    public static IReadOnlyList<MobilePlayerRootSpec> NewSlots{get;}=Array.AsReadOnly(new[]{Wuying,Yangyan});
    // The UI exposes one current42, while historical lookup still resolves v1.
    public static IReadOnlyList<MobilePlayerRootSpec> Current{get;}=Array.AsReadOnly(new[]{
        Wuying,MobilePlayerRootExtensionContract.All.Single(s=>s.GsSkillId==51),Yangyan});
    public static string Sha256{get;}=Digest(PolicyId+"|"+CanonicalRules+"|"+string.Join("|",NewSlots.Select(Canonical)));
    private static string Canonical(MobilePlayerRootSpec s)=>FormattableString.Invariant(
        $"{s.GsSkillId}:{s.ClientSkillId}:{s.Kind}:{s.GsWeaponMask}:{s.ItemType}:{s.CostKind}:{s.Cost}:{s.ChantMs}:{s.ChannelMs}:{s.CastMs}:{s.StopMs}:{s.CooldownMs}:{s.PrimaryHitCount}:{s.SourceSha256}:{s.DefinitionId}");
    private static string Digest(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
    public static MobilePlayerRootSpec? Find(string? id)=>NewSlots.SingleOrDefault(s=>s.DefinitionId==(MobileSkillCostDomains.BaseDefinitionId(id)??id));
    public static MobilePlayerRootSpec? FindClient(int client)=>Current.SingleOrDefault(s=>s.ClientSkillId==client);
    public static bool IsWuyingThree(string? id)=>(MobileSkillCostDomains.BaseDefinitionId(id)??id)==WuyingDefinitionId;
    public static bool IsWuyingFamily(string? id)=>(MobileSkillCostDomains.BaseDefinitionId(id)??id)==WuyingDefinitionId||id==MobilePlayerRootExtensionContract.WuyingDefinitionId;
    public static MobileBladeActionDefinition Definition(MobilePlayerRootSpec s)
    {
        if(MobilePlayerRootExtensionContract.All.Contains(s))return MobilePlayerRootExtensionContract.Definition(s);
        if(!NewSlots.Contains(s)||!PlayerSkillCatalog.Matches(s.GsSkillId,s.ClientSkillId))
            throw new InvalidDataException("player_root_batch2_source_identity");
        return new(){SourceSkillId=s.GsSkillId,DisplaySkillId=s.ClientSkillId,Level=1,DefinitionId=s.DefinitionId,
            ManaCost=s.CostKind=="mp"?s.Cost:0,ChantMilliseconds=s.ChantMs,ChannelMilliseconds=s.ChannelMs,
            CastMilliseconds=s.CastMs,NormalStopMilliseconds=s.StopMs,Cooldown=s.Cooldown,Requirement=s.Requirement,
            ConfigurationDigest=Digest(PolicyId+"|"+CanonicalRules+"|"+Canonical(s))};
    }
    public static bool MatchesDefinition(MobileBladeActionDefinition? d)=>MobileSkillCostDomains.IsConfigured(d?.DefinitionId)?Find(d!.DefinitionId) is not null&&MobileSkillCostDomains.MatchesDefinition(d):d is not null&&Find(d.DefinitionId) is{} s&&
        PlayerSkillCatalog.Matches(d.SourceSkillId,d.DisplaySkillId)&&d.SourceSkillId==s.GsSkillId&&d.DisplaySkillId==s.ClientSkillId&&
        d.Level==1&&d.ManaCost==(s.CostKind=="mp"?s.Cost:0)&&d.ChantMilliseconds==s.ChantMs&&
        d.ChannelMilliseconds==s.ChannelMs&&d.CastMilliseconds==s.CastMs&&d.NormalStopMilliseconds==s.StopMs&&
        d.Requirement==s.Requirement&&d.Cooldown==s.Cooldown&&d.Followup is null&&
        d.ConfigurationDigest is{Length:64}&&d.ConfigurationDigest.All(char.IsAsciiHexDigit);
    public static bool MatchesCurrent(MobileBladeActionDefinition? d)=>d is not null&&Current.Any(s=>s.DefinitionId==(MobileSkillCostDomains.BaseDefinitionId(d.DefinitionId)??d.DefinitionId))&&
        (MatchesDefinition(d)||MobilePlayerRootExtensionContract.MatchesDefinition(d));
}
