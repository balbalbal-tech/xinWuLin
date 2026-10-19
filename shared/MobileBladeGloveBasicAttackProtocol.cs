namespace Jianxia2.Shared;

// Original GS2 + real1005 source pairing. NEW test-only role1011 display bridge
// to the original role1031 default11001; separate from GS1/GS3 and catalog13.
public sealed record MobileBladeGloveBasicAttackState(string PolicyId,int Version,MobileBladeActionDefinition Definition,bool WeaponEquipped,long ReadyAtMs);
public static class MobileBladeGloveBasicAttackContract
{
    public const string PolicyId="NEW-root-innate-real1005-gs2-source74-v1";
    public const int Version=1,SourceSkillId=2,DisplaySkillId=11001,NormalStopMilliseconds=1067;
    public const string DefinitionId="gs2-mobile11001-l1-innate-ordinary-v1";
    public const string RequirementPolicyId="NEW-root-exact1005-glove-no-resource-v1";
    public const string CooldownPolicyId="NEW-root-glove-innate-action-frequency1067ms-v1";
    public const string WeaponRequiredError="blade_root_glove_basic_attack_requires_real1005";
    public const string CanonicalRules="GS2-L1-Type0-X100|real1005-0,0,3-slot10|real-L1-five10-physical-project-and-weapon-sample|zero-MP-Gas|"+
        "source74-own-row-width1-height1-life2-wait6-order2|source-formula-delay5-life11|accepted-Core-only-one-branch-per-visit|"+
        "activate-no-same-frame-collision|NEW-selected-target-initial-source-region-native32-cell-only|actual-current-health-lease|"+
        "one-collision-at-most|hit-then-next-Core-retire|no-collision-no-RNG-no176|source-stages0,667,400|source-action-key-tail1.0666667s|NEW-role1011-real1005-uses-source-role1031-default11001|"+
        "NEW-stop-and-frequency1067ms|GS-range96-over-NEW32-adapter-admission3m-not-collision-guarantee|"+
        "single-explicit-click-no-autoapproach-or-repeat|original13-catalog18-and-empty-GS1-blade-GS3-unchanged|wholecommit-cold-no-replay";
    public static readonly MobileBladeCastRequirement Requirement=new(RequirementPolicyId,1,1005,"none",0);
    public static readonly MobileBladeCooldownPolicy Cooldown=new(CooldownPolicyId,1,NormalStopMilliseconds);
    public static bool IsDefinitionShapeValid(MobileBladeActionDefinition? d)=>d is not null&&
        d.DefinitionId==DefinitionId&&d.SourceSkillId==SourceSkillId&&d.DisplaySkillId==DisplaySkillId&&d.Level==1&&d.ManaCost==0&&
        d.ChantMilliseconds==0&&d.ChannelMilliseconds==667&&d.CastMilliseconds==400&&d.NormalStopMilliseconds==NormalStopMilliseconds&&
        d.Followup is null&&d.Requirement==Requirement&&d.Cooldown==Cooldown&&
        d.ConfigurationDigest is{Length:64}&&d.ConfigurationDigest.All(char.IsAsciiHexDigit);
    public static bool IsStateValid(MobileBladeGloveBasicAttackState? s,long serverTimeMs,bool? clockValid)=>s is not null&&
        s.PolicyId==PolicyId&&s.Version==Version&&IsDefinitionShapeValid(s.Definition)&&serverTimeMs>=0&&s.ReadyAtMs>=0&&
        (clockValid!=true||s.ReadyAtMs<=serverTimeMs||s.ReadyAtMs-serverTimeMs<=NormalStopMilliseconds);
}
