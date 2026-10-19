namespace Jianxia2.Shared;

// Original GS6 + real1010 source pairing. NEW role1011 bridge to original
// role1021 default11277; original5x5 geometry with a NEW selected-only target domain.
public sealed record MobileBladeStaffBasicAttackState(string PolicyId,int Version,MobileBladeActionDefinition Definition,bool WeaponEquipped,long ReadyAtMs);
public static class MobileBladeStaffBasicAttackContract
{
    public const string PolicyId="NEW-root-innate-real1010-gs6-source1-v1";
    public const int Version=1,SourceSkillId=6,DisplaySkillId=11277,NormalStopMilliseconds=1000;
    public const string DefinitionId="gs6-mobile11277-l1-innate-ordinary-v1";
    public const string RequirementPolicyId="NEW-root-exact1010-staff-no-resource-v1";
    public const string CooldownPolicyId="NEW-root-staff-innate-action-frequency1000ms-v1";
    public const string WeaponRequiredError="blade_root_staff_basic_attack_requires_real1010";
    public const string CanonicalRules="GS6-L1-Type0-X100|real1010-0,8,86-slot10|real-L1-five10-physical-project-and-weapon-sample|zero-MP-Gas|"+
        "source1-own-row-width5-height5-life2-wait6-order2|source-formula-delay5-life11|accepted-Core-only-one-branch-per-visit|"+
        "activate-no-same-frame-collision|source-X-outer-Y-inner-native32-cell-rectangle25-centered-minus2-through-plus2|NEW-initial-selected-target-only-same-loaded-region-no-other-actors-no-selection-RNG|actual-current-health-lease|"+
        "one-collision-at-most|hit-then-next-Core-retire|no-collision-no-RNG-no176|source-stages0,500,433|source-action-key-tail0.9333334s-serialized-stop1s|NEW-role1011-real1010-uses-source-role1021-default11277|"+
        "NEW-stop-and-frequency1000ms|GS-range144-over-NEW32-adapter-admission4.5m-not-collision-guarantee|"+
        "single-explicit-click-no-autoapproach-or-repeat|original13-catalog18-and-empty-GS1-glove-GS2-blade-GS3-unchanged|wholecommit-cold-no-replay";
    public static readonly MobileBladeCastRequirement Requirement=new(RequirementPolicyId,1,1010,"none",0);
    public static readonly MobileBladeCooldownPolicy Cooldown=new(CooldownPolicyId,1,NormalStopMilliseconds);
    public static bool IsDefinitionShapeValid(MobileBladeActionDefinition? d)=>d is not null&&
        d.DefinitionId==DefinitionId&&d.SourceSkillId==SourceSkillId&&d.DisplaySkillId==DisplaySkillId&&d.Level==1&&d.ManaCost==0&&
        d.ChantMilliseconds==0&&d.ChannelMilliseconds==500&&d.CastMilliseconds==433&&d.NormalStopMilliseconds==NormalStopMilliseconds&&
        d.Followup is null&&d.Requirement==Requirement&&d.Cooldown==Cooldown&&
        d.ConfigurationDigest is{Length:64}&&d.ConfigurationDigest.All(char.IsAsciiHexDigit);
    public static bool IsStateValid(MobileBladeStaffBasicAttackState? s,long serverTimeMs,bool? clockValid)=>s is not null&&
        s.PolicyId==PolicyId&&s.Version==Version&&IsDefinitionShapeValid(s.Definition)&&serverTimeMs>=0&&s.ReadyAtMs>=0&&
        (clockValid!=true||s.ReadyAtMs<=serverTimeMs||s.ReadyAtMs-serverTimeMs<=NormalStopMilliseconds);
}
