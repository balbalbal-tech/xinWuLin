using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;

int checks=0;
void Check(bool value,string label)
{
    if(!value)throw new InvalidDataException(label);
    Console.WriteLine("PASS COMBINED "+label);checks++;
}
void Reject(Action action,string code)
{
    try{action();throw new Exception("not_rejected_"+code);}
    catch(InvalidDataException e)when(e.Message==code){Check(true,"reject_"+code);}
}
StoredMobileTumoCast Receipt(MobileBladeActionDefinition d,long sequence=1)=>new()
{
    Sequence=sequence,DefinitionId=d.DefinitionId,ConfigurationDigest=d.ConfigurationDigest,
    SourceSkillId=d.SourceSkillId,DisplaySkillId=d.DisplaySkillId,SkillLevel=d.Level,ManaCost=d.ManaCost,
    AcceptedMs=1000,Cooldown=d.Cooldown,CooldownReadyAtMs=1000+d.Cooldown!.DurationMs
};
OnlineState World(bool endurance)=>new()
{
    MobileTumoWorld=new(){Version=endurance?50:48,
        Policy=endurance?MobileBladeRootEnduranceContract.RuntimeMode:MobileBladeRootCombatContract.RuntimeMode,
        Sha256=endurance?MobileBladeRootCombatPolicy.EnduranceHash:MobileBladeRootCombatPolicy.Hash}
};
Check(MobileBladeRootCombatContract.ActionCatalogVersion==23,"combined_version23");
foreach(int old in new[]{0,18,19,20,21,22,24})
    Check(!MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,old),"root_rejects_other_version_"+old);
Check(MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,23),"root_accepts23");
Check(MobilePlayerRootExtensionContract.AcceptsClientCatalog(false,0),"unrelated_profile_keeps_zero");
var historical=JsonSerializer.Deserialize<Dictionary<string,MobileBladeActionDefinition[]>>(
    File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"catalog20-definitions.json")))!;
foreach(var (name,definitions) in historical)
foreach(var d in definitions)
    Check((name.Contains("ndurance")?BladeRootEnduranceDefinitions.Find(d.DefinitionId):
        BladeRootCombatDefinitions.Find(d.DefinitionId))==d,"source_fixture_exact_"+name+"_"+d.SourceSkillId);

foreach(bool endurance in new[]{false,true})
{
    string prefix=endurance?"endurance":"standard";
    var world=World(endurance);
    var current=endurance?BladeRootEnduranceDefinitions.All:BladeRootCombatDefinitions.All;
    var c19=endurance?BladeRootEnduranceDefinitions.Catalog19All:BladeRootCombatDefinitions.Catalog19All;
    var c20=endurance?BladeRootEnduranceDefinitions.Catalog20All:BladeRootCombatDefinitions.Catalog20All;
    var c21=endurance?BladeRootEnduranceDefinitions.Catalog21All:BladeRootCombatDefinitions.Catalog21All;
    var c22=endurance?BladeRootEnduranceDefinitions.Catalog22All:BladeRootCombatDefinitions.Catalog22All;
    Check(current.Count==20&&c21.Count==18&&c22.Count==19,prefix+"_separate_frozen_counts");
    Check(c22.Take(c21.Count).SequenceEqual(c21),prefix+"_exact21_prefix_in22");
    Check(c22[^1].DefinitionId==MobileMeihuaRootContract.DefinitionId,prefix+"_22_meihua_identity");
    Check(current.Select(x=>x.DefinitionId).Distinct().Count()==20&&current.Select(x=>x.DisplaySkillId).Distinct().Count()==20,prefix+"_unique_current_ids");
    Check(endurance?MobileBladeRootEnduranceContract.IsCatalogShapeValid(current):
        MobileBladeRootCombatContract.IsCatalogShapeValid(current),prefix+"_ordered_current_shape");
    Check(!(endurance?MobileBladeRootEnduranceContract.IsCatalogShapeValid(c22):
        MobileBladeRootCombatContract.IsCatalogShapeValid(c22)),prefix+"_old22_is_history_not_current_wire");
    var reversed=current.Reverse().ToArray();
    Check(!(endurance?MobileBladeRootEnduranceContract.IsCatalogShapeValid(reversed):
        MobileBladeRootCombatContract.IsCatalogShapeValid(reversed)),prefix+"_catalog_order_rejected");
    foreach(var d in c19.Concat(c20).Concat(c21).Concat(c22).Distinct())
        Check(MobileTumoDemoPolicy.DefinitionFor(world,Receipt(d))==d,prefix+"_historical_receipt_"+d.DefinitionId);
    foreach(var d in current)
    {
        Check(MobileTumoDemoPolicy.DefinitionFor(world,Receipt(d))==d,prefix+"_current_receipt_"+d.SourceSkillId);
        Check(MobileBladeObserverContract.IsDefinitionValid(d),prefix+"_observer_"+d.SourceSkillId);
        Check(MobileBladeRootCombatContract.IsDefinitionShapeValid(d),prefix+"_owner_"+d.SourceSkillId);
        Check(!MobileBladeObserverContract.IsDefinitionValid(d with{DisplaySkillId=d.DisplaySkillId+1}),prefix+"_observer_wrong_display_"+d.SourceSkillId);
        if(d.SourceSkillId!=1056)
            Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(d with{AggregatedQiCost=MobileAggregatedQiRootContract.LieyangCost}),prefix+"_foreign_qi_cost_"+d.SourceSkillId);
    }
    var oldYangyan=c22.Single(d=>d.SourceSkillId==2458);
    var newYangyan=current.Single(d=>d.SourceSkillId==2458);
    Check(oldYangyan.DefinitionId!=newYangyan.DefinitionId&&oldYangyan.ConfigurationDigest!=newYangyan.ConfigurationDigest,prefix+"_yangyan_distinct_history");
    Check(current.Where(d=>d.SourceSkillId is not(2458 or 1056)).SequenceEqual(c22.Where(d=>d.SourceSkillId!=2458)),prefix+"_unrelated_roots_unchanged");
    world.MobileTumoCasts=new(){{1,new(){Character=1,Casts=[Receipt(oldYangyan)],NextSequence=2}}};
    Check(MobileTumoDemoPolicy.ReadyAt(world,1,newYangyan)==2500,prefix+"_v1_to_v2_family_cooldown");
    world.MobileTumoCasts[1]=world.MobileTumoCasts[1] with{Casts=[Receipt(newYangyan)]};
    Check(MobileTumoDemoPolicy.ReadyAt(world,1,oldYangyan)==2500,prefix+"_v2_to_v1_family_cooldown");
    var meihua=current.Single(d=>d.SourceSkillId==2374);
    var lieyang=current.Single(d=>d.SourceSkillId==1056);
    Check(MobileBladeRootCombatContract.ExpectedImpactCount(meihua)==1&&
        MobileBladeRootCombatContract.ExpectedImpactCount(lieyang)==2&&
        MobileBladeRootCombatContract.ExpectedImpactCount(current.Single(d=>d.SourceSkillId==42))==3,prefix+"_three_distinct_plan_counts");
    var owner=new StoredMobileTumoCasts{Casts=[Receipt(meihua),Receipt(newYangyan,2),Receipt(lieyang,3)],NextSequence=4};
    owner=MobileMeihuaRootPolicy.Activated(owner,meihua);
    MobileMeihuaRootPolicy.ValidateMarker(owner);
    Check(owner.MeihuaValuePolicyFirstSequence==1&&owner.MeihuaValuePolicyId==MobileMeihuaRootContract.ValuePolicyId,prefix+"_meihua_marker_ignores_qi_roots");
    Reject(()=>MobileLieyangTwoPolicy.Validate(Receipt(meihua) with{LieyangTwo=MobileLieyangTwoPolicy.Create()},28732,
        endurance?MobileBladeRootEnduranceContract.TargetHealth:new("NEW-test",1,144,1,144)),"lieyang_plan_forbidden");
    Reject(()=>MobileMeihuaRootPolicy.ValidateMarker(owner with{MeihuaValuePolicyFirstSequence=2}),"meihua_value_receipt_policy");
}
Check(MobileBladeRootCombatPolicy.Hash=="33d1393d5471bcc119569c7bb9caac0552b71c921a3eba9a3e546c653edf61f9"&&
    MobileBladeRootCombatPolicy.EnduranceHash=="00ce7a640820db434bd09332f1230f08bb7cf5e86a09aa69cfe3daab1ee52105","world_identity_not_reinterpreted");
Console.WriteLine("PLAYER_ROOT_COMBINED_CATALOG_PASS "+checks);
