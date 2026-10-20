using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
if(args.Length!=1)throw new ArgumentException("read-only generated-cloud-test business-world.json");
int count=0;
void Check(bool b,string label){if(!b)throw new InvalidDataException(label);count++;Console.WriteLine("PASS MEIHUA_POLICY "+label);}
void Reject(Action a,string code){try{a();throw new Exception("expected_"+code);}catch(InvalidDataException e)when(e.Message==code){Check(true,"reject_"+code);}}
string Json(object x)=>JsonSerializer.Serialize(x,BusinessStore.Json);
var baseline=JsonSerializer.Deserialize<Dictionary<string,MobileBladeActionDefinition[]>>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"catalog20-definitions.json")))!;
foreach(var (name,ds) in baseline)foreach(var historical in ds)
 Check((name.Contains("ndurance")?BladeRootEnduranceDefinitions.Find(historical.DefinitionId):BladeRootCombatDefinitions.Find(historical.DefinitionId))==historical,"exact_history_"+name+"_"+historical.DefinitionId);
Check(BladeRootCombatDefinitions.Catalog21All.Count==18&&BladeRootCombatDefinitions.Catalog22All.Count==19&&BladeRootCombatDefinitions.Catalog23All.Count==20&&BladeRootCombatDefinitions.All.Count==21&&BladeRootEnduranceDefinitions.Catalog21All.Count==18&&BladeRootEnduranceDefinitions.Catalog22All.Count==19&&BladeRootEnduranceDefinitions.Catalog23All.Count==20&&BladeRootEnduranceDefinitions.All.Count==21,"frozen_catalog22_23_and_combined_catalog27");
Check(BladeRootCombatDefinitions.Catalog22All.Take(18).SequenceEqual(BladeRootCombatDefinitions.Catalog21All)&&BladeRootEnduranceDefinitions.Catalog22All.Take(18).SequenceEqual(BladeRootEnduranceDefinitions.Catalog21All),"old_eighteen_prefix_exact");
Check(MobileBladeRootCombatPolicy.Hash=="33d1393d5471bcc119569c7bb9caac0552b71c921a3eba9a3e546c653edf61f9"&&MobileBladeRootCombatPolicy.EnduranceHash=="00ce7a640820db434bd09332f1230f08bb7cf5e86a09aa69cfe3daab1ee52105","world48_50_hashes_not_reinterpreted");
Check(MobilePlayerRootExtensionContract.Sha256=="9F60512B3298F2E63D8E920CD2FA8AD91580268C506395BEA434A98F7F478734","old_extension_policy_exact");
var d=BladeRootCombatDefinitions.Find(11063)!;var e=BladeRootEnduranceDefinitions.Find(11063)!;
Check(d==MobileMeihuaRootContract.Definition()&&MobileBladeRootCombatContract.IsCatalogShapeValid(BladeRootCombatDefinitions.All)&&MobileBladeRootEnduranceContract.IsCatalogShapeValid(BladeRootEnduranceDefinitions.All),"current_typed_catalog_shapes");
Check(d.ConfigurationDigest!=e.ConfigurationDigest&&(e with{ConfigurationDigest=d.ConfigurationDigest})==d,"world_specific_digest_wrap");
Check(d.Requirement is{WeaponType:1005,CostKind:"mp",Amount:1}&&d.Cooldown!.DurationMs==1000&&d.ChantMilliseconds==0&&d.ChannelMilliseconds==133&&d.CastMilliseconds==566&&d.NormalStopMilliseconds==1000,"source_cost_stage_named_NEW_stop_CD");
Check(MobileBladeObserverContract.IsDefinitionValid(d)&&MobileBladeObserverContract.RequiresCompleteCapability(d),"exact_observer_admission");
Check(MobileBladeRootCombatContract.ExpectedImpactCount(d)==1&&!MobileBladeRootCombatContract.MatchesImpactOrdinal(d,2),"no_fake_next2377_damage");
Check(MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,MobileBladeRootCombatContract.ActionCatalogVersion)&&!MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,22),"new_current_capability_proposal");
foreach(string f in new[]{"v1-resolved-owner.json","v1-cancelled-owner.json"})
{
 var owner=JsonSerializer.Deserialize<StoredMobileTumoCasts>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures",f)),BusinessStore.Json)!;string before=Json(owner);
 MobileMeihuaRootPolicy.ValidateMarker(owner);Check(owner.Casts.All(c=>c.MeihuaSnapshot is null)&&!before.Contains("Meihua"),"legacy_null_shape_"+f);
 var world=new OnlineState{MobileTumoWorld=new(){Version=50,Policy=MobileBladeRootEnduranceContract.RuntimeMode,Sha256=MobileBladeRootCombatPolicy.EnduranceHash},MobileTumoCasts=new(){{owner.Character,owner}}};
 foreach(var past in owner.Casts)Check(MobileTumoDemoPolicy.DefinitionFor(world,past).ConfigurationDigest==past.ConfigurationDigest,"legacy_definition_exact_"+f+"_"+past.Sequence);
 var old=owner.Casts.Last(c=>c.SourceSkillId==42);Check(MobileTumoDemoPolicy.ReadyAt(world,owner.Character,BladeRootEnduranceDefinitions.Find(11076)!)==old.CooldownReadyAtMs,"old42_crossversion_CD_"+f);Check(Json(owner)==before,"legacy_no_activation_or_mutation_"+f);
}
var empty=new StoredMobileTumoCasts{Casts=[new(){Sequence=1,DefinitionId="unrelated-history"}],NextSequence=2};MobileMeihuaRootPolicy.ValidateMarker(empty);
Check(!Json(empty).Contains("Meihua"),"old_owner_omits_all_new_fields");
var cnew=new StoredMobileTumoCast{Sequence=2,DefinitionId=d.DefinitionId,SourceSkillId=2374,DisplaySkillId=11063};var pending=empty with{Casts=[..empty.Casts,cnew],NextSequence=3};
Reject(()=>MobileMeihuaRootPolicy.ValidateMarker(pending),"meihua_value_receipt_policy");var activated=MobileMeihuaRootPolicy.Activated(pending,d);MobileMeihuaRootPolicy.ValidateMarker(activated);
Check(activated.MeihuaValuePolicyId=="NEW-root-L1-route0-finite-five10-v1"&&activated.MeihuaValuePolicyFirstSequence==2,"first_actual_new_receipt_activates_named_value_policy");
Check(MobileMeihuaRootPolicy.Activated(activated,d)==activated,"activation_idempotent_without_rewriting_first_sequence");
foreach(var bad in new[]{activated with{MeihuaValuePolicyId="bad"},activated with{MeihuaValuePolicySha256="bad"},activated with{MeihuaValuePolicyFirstSequence=1},activated with{MeihuaValuePolicyFirstSequence=null}})Reject(()=>MobileMeihuaRootPolicy.ValidateMarker(bad),"meihua_value_receipt_policy");
Reject(()=>MobileMeihuaRootPolicy.ValidateMarker(empty with{MeihuaValuePolicyId=MobileMeihuaRootContract.ValuePolicyId}),"meihua_marker_without_receipt");
byte[] bytes=File.ReadAllBytes(args[0]);var state=JsonSerializer.Deserialize<OnlineState>(bytes,BusinessStore.Json)!;BusinessStore.Validate(state);Check(true,"actual_prior_full_state_cold_validation");
uint id=state.Characters.Keys.Single();var snapshot=MobileMeihuaRootPolicy.Capture(state,id);var a=snapshot.Attributes;
Check(a.Strength==10&&a.RootBone==10&&a.Dexterity==10&&a.Energy==10&&a.Observe==10&&a.ProducerId==MeihuaRootCombatArithmetic.ProducerId,"adapter_explicit_five10_provider_never_defaulted");
var c=new StoredMobileTumoCast{DefinitionId=d.DefinitionId,SourceSkillId=2374,DisplaySkillId=11063,SkillLevel=1,ManaCost=1,WeaponGuid=snapshot.Glove.WeaponGuid,WeaponSerial=snapshot.Glove.WeaponSerial,MeihuaSnapshot=snapshot};
MobileMeihuaRootPolicy.ValidateAccepted(state,id,c);Check(true,"accepted_real_owner_and_source_snapshot");
var altered=MeihuaRootCombatArithmetic.Capture(state,id,a with{RootBone=11});
// Fully coherent provider snapshot, not merely a mismatched glove projection.
// The separate public world policy must still reject this otherwise-valid input.
MeihuaRootCombatArithmetic.ValidateSnapshot(state,id,altered);
Reject(()=>MobileMeihuaRootPolicy.ValidateAccepted(state,id,c with{MeihuaSnapshot=altered}),"meihua_attribute_producer_replay");
Reject(()=>MobileMeihuaRootPolicy.ValidateAccepted(state,id,c with{DefinitionId="old-root"}),"meihua_snapshot_for_other_root");
Reject(()=>MobileMeihuaRootPolicy.ValidateAccepted(state,id,c with{MeihuaSnapshot=null}),"meihua_snapshot_required");
Reject(()=>MobileMeihuaRootPolicy.ValidateAccepted(state,id,c with{WeaponGuid=c.WeaponGuid+1}),"meihua_accepted_weapon_mismatch");
var ownerWeapon=state.MobileTumoWeapons![id];state.Gameplay.Actors[id].Revision+=2;state.AdventurePlayers[id].Revision+=3;state.MobileTumoWeapons[id]=ownerWeapon with{Revision=ownerWeapon.Revision+1};
MobileMeihuaRootPolicy.ValidateAccepted(state,id,c);Check(c.MeihuaSnapshot==snapshot,"history_retains_accepted_three_revisions_under_later_live_revisions");
Reject(()=>MobileMeihuaRootPolicy.ValidateAccepted(state,id,c with{MeihuaSnapshot=snapshot with{Attributes=a with{ActorRevision=long.MaxValue}}}),"meihua_attribute_live_owner_mismatch");
var round=JsonSerializer.Deserialize<StoredMobileTumoCast>(Json(c),BusinessStore.Json)!;MobileMeihuaRootPolicy.ValidateAccepted(state,id,round);Check(Json(round)==Json(c),"full_optional_snapshot_exact_JSON_roundtrip");
Check(bytes.SequenceEqual(File.ReadAllBytes(args[0])),"prior_test_save_never_mutated");
Console.WriteLine("MEIHUA_ROOT_POLICY_PASS "+count);
