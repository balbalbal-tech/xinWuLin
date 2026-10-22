namespace Jianxia2.Shared;

// Closed admitted-catalog requirements. This is not a generic resource or equipment registration API.
public sealed record MobileBladeCastRequirement(string PolicyId,int Version,uint WeaponType,string CostKind,int Amount);
public sealed record MobileBladeGasState(string PolicyId,int Version,int Current,int Maximum,long Revision);
public static class MobileLuohanRootContract
{
    public const string RequirementPolicyId="NEW-root-defined-weapon-resource-v1";
    public const string GasPolicyId="NEW-root-gas10-no-refill-v1";
    public const string CooldownPolicyId="NEW-luohan35-cooldown-utc-ms-v1";
    public const int InitialGas=10,GasCost=1;
    public const string GasInsufficientError="blade_root_gas_insufficient";
    public const string WeaponRequiredError="blade_root_definition_weapon_required";
    public const string CanonicalRules="catalog13|closed-seven-real1001-MP-and-one35-real1005-Gas1|"+
        "NEW-initial-Gas10-no-refill|accepted-wholecommit|cancel-no-refund|replay-no-charge|cold-no-reset|"+
        "source35-Type1-X95-PB20|real-source1005-0,0,3|NEW-L1-route0-fivebase10|"+
        "NEW-single-known-target-first-impact-on195|source-stages0,166,300,0|NEW-stop1000-preserves-serialized1s|"+
        "key-tail466.6667ms|NEW-cooldown2000ms|no-fetter177178-or-original-learning-claim";
    public static MobileBladeCastRequirement? RequirementForDefinitionId(string? id)=>MobileBladeManaV2Contract.IsV2(id)?MobileBladeManaV2Contract.RequirementFor(id):id==MobileBladeStaffBasicAttackContract.DefinitionId?MobileBladeStaffBasicAttackContract.Requirement:id==MobileBladeGloveBasicAttackContract.DefinitionId?MobileBladeGloveBasicAttackContract.Requirement:id==MobileBladeBladeBasicAttackContract.DefinitionId?MobileBladeBladeBasicAttackContract.Requirement:id==MobileBladeBasicAttackContract.DefinitionId?MobileBladeBasicAttackContract.Requirement:MobileBladeRootAdmissionShapes.RequirementFor(id);
    public static bool IsRequirementValid(MobileBladeActionDefinition? d)=>
        MobileSkillCostDomains.IsConfigured(d?.DefinitionId)?MobileSkillCostDomains.MatchesDefinition(d):
        MobileAggregatedQiRecoveryContract.MatchesDefinition(d)||MobileAggregatedQiExtensionContract.MatchesDefinition(d)||MobileAggregatedQiRootContract.MatchesDefinition(d)||MobileBladeBasicAttackContract.IsOrdinaryDefinitionShapeValid(d)||d is not null&&RequirementForDefinitionId(d.DefinitionId) is{} expected&&d.Requirement==expected&&
        (expected.CostKind=="mp"?d.ManaCost==expected.Amount:d.SourceSkillId is 35 or 36 or 38 or 39 or 41 or 42&&d.ManaCost==0);
    public static bool IsGasStateValid(MobileBladeGasState? gas)=>MobileBladeGasSupplyContract.IsGasStateValid(gas);
    public static bool MatchesEquipment(MobileBladeActionDefinition? d,MobileTumoWeaponState? weapon)=>
        IsRequirementValid(d)&&weapon is{Known:true,Approved:true}&&weapon.Type==d!.Requirement!.WeaponType;
    public static bool HasResources(MobileBladeActionDefinition? d,int currentMp,MobileBladeGasState? gas,MobileAggregatedQiView? qi=null)=>
        IsRequirementValid(d)&&IsGasStateValid(gas)&&currentMp>=0&&
        (MobileAggregatedQiRecoveryContract.IsResourceDefinition(d!.DefinitionId)?MobileAggregatedQiRecoveryContract.HasResources(d,qi)&&currentMp>=d.ManaCost:MobileAggregatedQiExtensionContract.IsResourceDefinition(d!.DefinitionId)?MobileAggregatedQiExtensionContract.HasResources(d,qi)&&currentMp>=d.ManaCost:MobileAggregatedQiRootContract.IsResourceDefinition(d!.DefinitionId)?MobileAggregatedQiRootContract.HasResources(d,qi)&&currentMp>=d.ManaCost:
        d.Requirement!.CostKind=="mp"?currentMp>=d.Requirement.Amount:gas!.Current>=d.Requirement.Amount);
}
