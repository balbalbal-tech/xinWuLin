namespace Jianxia2.Shared;

// One innate action, independent of catalog18 and its thirteen selectable skills.
// Source74 advances only on accepted Core visits. Stage195 never authorizes damage.
public sealed record MobileBladeBasicAttackState(string PolicyId,int Version,MobileBladeActionDefinition Definition,bool EmptyWeapon,long ReadyAtMs);
public static class MobileBladeBasicAttackContract
{
    public const string PolicyId="NEW-root-innate-empty-gs1-source74-v1";
    public const int Version=1,SourceSkillId=1,DisplaySkillId=11001,NormalStopMilliseconds=1067;
    public const string DefinitionId="gs1-mobile11001-l1-innate-ordinary-v1";
    public const string RequirementPolicyId="NEW-root-exact-empty-slot-no-resource-v1";
    public const string CooldownPolicyId="NEW-root-innate-action-frequency1067ms-v1";
    public const string WeaponRequiredError="blade_root_basic_attack_requires_empty_slot";
    public const string CanonicalRules="GS1-L1-Type0-X100|real-empty-slot10-core-equipment2zero|real-L1-five10-physical-project|zero-MP-Gas|"+
        "source74-width1-height1-delay5-life11|accepted-Core-only-one-branch-per-visit|activate-no-same-frame-collision|"+
        "NEW-selected-target-initial-source-region-native32-cell-only|actual-current-health-lease|one-collision-at-most|"+
        "hit-then-next-Core-retire|no-collision-no-RNG-no176|source-stages0,667,400|NEW-stop-and-frequency1067ms|"+
        "single-explicit-click-no-autoapproach-or-repeat|original13-catalog18-unchanged|wholecommit-cold-no-replay";
    public static readonly MobileBladeCastRequirement Requirement=new(RequirementPolicyId,1,0,"none",0);
    public static readonly MobileBladeCooldownPolicy Cooldown=new(CooldownPolicyId,1,NormalStopMilliseconds);
    public static bool IsDefinitionShapeValid(MobileBladeActionDefinition? d)=>d is not null&&
        d.DefinitionId==DefinitionId&&d.SourceSkillId==1&&d.DisplaySkillId==11001&&d.Level==1&&d.ManaCost==0&&
        d.ChantMilliseconds==0&&d.ChannelMilliseconds==667&&d.CastMilliseconds==400&&d.NormalStopMilliseconds==NormalStopMilliseconds&&
        d.Followup is null&&d.Requirement==Requirement&&d.Cooldown==Cooldown&&
        d.ConfigurationDigest is{Length:64}&&d.ConfigurationDigest.All(char.IsAsciiHexDigit);
    public static bool IsStateValid(MobileBladeBasicAttackState? s,long serverTimeMs,bool? clockValid)=>s is not null&&
        s.PolicyId==PolicyId&&s.Version==Version&&IsDefinitionShapeValid(s.Definition)&&serverTimeMs>=0&&s.ReadyAtMs>=0&&
        (clockValid!=true||s.ReadyAtMs<=serverTimeMs||s.ReadyAtMs-serverTimeMs<=NormalStopMilliseconds);
    // Closed executor union only; the original GS1 state validator above remains exact.
    public static bool IsOrdinaryDefinitionShapeValid(MobileBladeActionDefinition? d)=>IsDefinitionShapeValid(d)||MobileBladeBladeBasicAttackContract.IsDefinitionShapeValid(d)||MobileBladeGloveBasicAttackContract.IsDefinitionShapeValid(d)||MobileBladeStaffBasicAttackContract.IsDefinitionShapeValid(d);
    public static double AdmissionRangeMeters(MobileBladeActionDefinition d)=>(IsDefinitionShapeValid(d)||MobileBladeGloveBasicAttackContract.IsDefinitionShapeValid(d))?3:MobileBladeBladeBasicAttackContract.IsDefinitionShapeValid(d)?3.5:MobileBladeStaffBasicAttackContract.IsDefinitionShapeValid(d)?4.5:throw new ArgumentException("ordinary_definition");
    // Only matching normal197 after195 may acknowledge a source-retired missile
    // which found no collision. It grants no hurt/HP authority.
    public static bool IsCompletedImpactCount(int consumed)=>consumed is 0 or 1;
}
