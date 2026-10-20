using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// This append-only catalog21 policy is separate from inventory ownership.
// A supply receipt never grants execution; Host admission additionally requires
// the actual equipped source instance8/9 and this exact learned-root definition.
public static class MobilePlayerRootWeaponContract
{
    public const string PolicyId="NEW-player-roots116-722-real-stick-spear-primary-catalog21-v1";
    public const string StickDefinitionId="gs116-mobile11806-l1-root-primary-v1";
    public const string SpearDefinitionId="gs722-mobile11026-l1-root-primary-v1";
    public const string CanonicalRules=
        "catalog18-world-and-catalog19-20-historical-identities-unchanged|separate-append-only-first-sequence-marker|"+
        "actual1009-source-instance8-detail5-GSweapon32-and1006-instance9-detail6-GSweapon64|"+
        "each-original-L1-MP3-named-runtime-capability-one-debit|NEW-cooldown116=2000ms-722=4000ms|"+
        "116-source-C55-E45-X80-primary-only-noNext242-Sub243-missile69|"+
        "722-source-X30-primary-only-noNext746-or-three-missile400|"+
        "source-Type0-Series7-UseAR1-NEW-level1-route0-fivebase10-explicit-world-policy|"+
        "NEW-fixeddef4-percent3-penetration10-independent-existing-two-RNG-streams|"+
        "source-stage116=0,333,366,0-stop701-preserves0.70000005-tail|"+
        "source-stage722=0,267,833,433-stop1534-preserves1.5333334-tail|"+
        "source187-188-193-194-195-176-197-original-wire-no-child-root-admission|"+
        "NEW-existing1.2m-single-target-range-not-original-reach-or-AOE|"+
        "exact-target-creation-lease-and-current-equipped-owner-wholecommit|"+
        "cancel-no-refund-replay-no-charge-cold-pending-terminate-no-auto-grant-or-save-reset";
    public static readonly MobilePlayerRootSpec Stick=new(116,11806,MobilePlayerSkillKind.DirectAttack,32,1009,
        "mp",3,0,333,366,701,2000,1,"60cc4786f6b997cce5efda6b117102cde738b43f499105f0d3e0f9e046cfa7ae",StickDefinitionId);
    public static readonly MobilePlayerRootSpec Spear=new(722,11026,MobilePlayerSkillKind.DirectAttack,64,1006,
        "mp",3,0,267,833,1534,4000,1,"fcaa63b18838132c6bc3f366ad2e344725455de4a0cf0fd0d413a7306f679aac",SpearDefinitionId);
    public static IReadOnlyList<MobilePlayerRootSpec> All{get;}=Array.AsReadOnly(new[]{Stick,Spear});
    private static string Canonical(MobilePlayerRootSpec s)=>FormattableString.Invariant(
        $"{s.GsSkillId}:{s.ClientSkillId}:{s.Kind}:{s.GsWeaponMask}:{s.ItemType}:{s.CostKind}:{s.Cost}:{s.ChantMs}:{s.ChannelMs}:{s.CastMs}:{s.StopMs}:{s.CooldownMs}:{s.PrimaryHitCount}:{s.SourceSha256}:{s.DefinitionId}");
    private static string Digest(string text)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    public static string Sha256{get;}=Digest(PolicyId+"|"+CanonicalRules+"|"+string.Join("|",All.Select(Canonical)));
    public static MobilePlayerRootSpec? Find(string? id)=>All.SingleOrDefault(s=>s.DefinitionId==id);
    public static MobilePlayerRootSpec? FindClient(int client)=>All.SingleOrDefault(s=>s.ClientSkillId==client);
    public static MobileBladeActionDefinition Definition(MobilePlayerRootSpec s)
    {
        if(!All.Contains(s)||!PlayerSkillCatalog.Matches(s.GsSkillId,s.ClientSkillId))throw new InvalidDataException("player_root_weapon_source_identity");
        return new(){SourceSkillId=s.GsSkillId,DisplaySkillId=s.ClientSkillId,Level=1,DefinitionId=s.DefinitionId,
            ManaCost=s.Cost,ChantMilliseconds=s.ChantMs,ChannelMilliseconds=s.ChannelMs,CastMilliseconds=s.CastMs,
            NormalStopMilliseconds=s.StopMs,Cooldown=s.Cooldown,Requirement=s.Requirement,
            ConfigurationDigest=Digest(PolicyId+"|"+CanonicalRules+"|"+Canonical(s))};
    }
    // Exact configuration digests are verified by the Host's world-specific
    // historical interpreter. Endurance wraps a valid base digest separately.
    public static bool MatchesDefinition(MobileBladeActionDefinition? d)=>d is not null&&Find(d.DefinitionId) is{} s&&
        PlayerSkillCatalog.Matches(d.SourceSkillId,d.DisplaySkillId)&&d.SourceSkillId==s.GsSkillId&&d.DisplaySkillId==s.ClientSkillId&&
        d.Level==1&&d.ManaCost==3&&d.ChantMilliseconds==s.ChantMs&&d.ChannelMilliseconds==s.ChannelMs&&
        d.CastMilliseconds==s.CastMs&&d.NormalStopMilliseconds==s.StopMs&&d.Requirement==s.Requirement&&d.Cooldown==s.Cooldown&&
        d.Followup is null&&d.ConfigurationDigest is{Length:64}&&d.ConfigurationDigest.All(char.IsAsciiHexDigit);
}
