namespace Jianxia2.Shared;

// Exact original1011 + source1001 blade pairing. Separate from the sealed GS1
// capability/state and from the thirteen selectable skills.
public sealed record MobileBladeBladeBasicAttackState(string PolicyId,int Version,MobileBladeActionDefinition Definition,bool WeaponEquipped,long ReadyAtMs);
public static class MobileBladeBladeBasicAttackContract
{
    public const string PolicyId="NEW-root-innate-real1001-gs3-source71-v1";
    public const int Version=1,SourceSkillId=3,DisplaySkillId=11017,NormalStopMilliseconds=1000;
    public const string DefinitionId="gs3-mobile11017-l1-innate-ordinary-v1";
    public const string RequirementPolicyId="NEW-root-exact1001-blade-no-resource-v1";
    public const string CooldownPolicyId="NEW-root-blade-innate-action-frequency1000ms-v1";
    public const string WeaponRequiredError="blade_root_blade_basic_attack_requires_real1001";
    public const string CanonicalRules="GS3-L1-Type0-X100|real1001-0,3,53-slot10|real-L1-five10-physical-project-and-weapon-sample|zero-MP-Gas|"+
        "source71-own-row-width1-height1-life2-wait6-order2|source-formula-delay5-life11|accepted-Core-only-one-branch-per-visit|"+
        "activate-no-same-frame-collision|NEW-selected-target-initial-source-region-native32-cell-only|actual-current-health-lease|"+
        "one-collision-at-most|hit-then-next-Core-retire|no-collision-no-RNG-no176|source-stages0,500,500|source-action-tail1s|"+
        "NEW-stop-and-frequency1000ms|GS-range112-over-NEW32-adapter-admission3.5m-not-collision-guarantee|"+
        "single-explicit-click-no-autoapproach-or-repeat|original13-catalog18-and-empty-GS1-unchanged|wholecommit-cold-no-replay";
    public static readonly MobileBladeCastRequirement Requirement=new(RequirementPolicyId,1,1001,"none",0);
    public static readonly MobileBladeCooldownPolicy Cooldown=new(CooldownPolicyId,1,NormalStopMilliseconds);
    public static bool IsDefinitionShapeValid(MobileBladeActionDefinition? d)=>d is not null&&
        d.DefinitionId==DefinitionId&&d.SourceSkillId==SourceSkillId&&d.DisplaySkillId==DisplaySkillId&&d.Level==1&&d.ManaCost==0&&
        d.ChantMilliseconds==0&&d.ChannelMilliseconds==500&&d.CastMilliseconds==500&&d.NormalStopMilliseconds==NormalStopMilliseconds&&
        d.Followup is null&&d.Requirement==Requirement&&d.Cooldown==Cooldown&&
        d.ConfigurationDigest is{Length:64}&&d.ConfigurationDigest.All(char.IsAsciiHexDigit);
    public static bool IsStateValid(MobileBladeBladeBasicAttackState? s,long serverTimeMs,bool? clockValid)=>s is not null&&
        s.PolicyId==PolicyId&&s.Version==Version&&IsDefinitionShapeValid(s.Definition)&&serverTimeMs>=0&&s.ReadyAtMs>=0&&
        (clockValid!=true||s.ReadyAtMs<=serverTimeMs||s.ReadyAtMs-serverTimeMs<=NormalStopMilliseconds);
}
