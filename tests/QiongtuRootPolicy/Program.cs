using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
if(args.Length!=1)throw new ArgumentException("read-only actual Qiongtu TCP business-world.json");
int count=0;
void Check(bool b,string label){if(!b)throw new InvalidDataException(label);count++;Console.WriteLine("PASS QIONGTU_POLICY "+label);}
void Reject(Action a,string code){try{a();throw new Exception("expected_"+code);}catch(InvalidDataException e)when(e.Message==code){Check(true,"reject_"+code);}}
string Json(object x)=>JsonSerializer.Serialize(x,BusinessStore.Json);
Check(BladeRootCombatDefinitions.Catalog23All.Count==20&&BladeRootEnduranceDefinitions.Catalog23All.Count==20&&BladeRootCombatDefinitions.All.Count==22&&BladeRootEnduranceDefinitions.All.Count==22,"joint28_exact_twentytwo");
Check(BladeRootCombatDefinitions.All.Where(d=>d.SourceSkillId is not (2458 or 1056 or 2374 or 2376 or 2336)).SequenceEqual(BladeRootCombatDefinitions.Catalog23All.Where(d=>d.SourceSkillId is not (2458 or 1056 or 2374)))&&BladeRootEnduranceDefinitions.All.Where(d=>d.SourceSkillId is not (2458 or 1056 or 2374 or 2376 or 2336)).SequenceEqual(BladeRootEnduranceDefinitions.Catalog23All.Where(d=>d.SourceSkillId is not (2458 or 1056 or 2374))),"joint28_only_three_named_Qi_replacements_one_new_root");
Check(new[]{2458,1056,2374,2376}.All(gs=>MobileAggregatedQiExtensionContract.MatchesDefinition(BladeRootCombatDefinitions.All.Single(d=>d.SourceSkillId==gs))),"four_exact_Qi_v4_identities_not_reinterpreted_old");
foreach(var old in BladeRootCombatDefinitions.Catalog23All)Check(BladeRootCombatDefinitions.Find(old.DefinitionId)==old,"old_root_digest_"+old.SourceSkillId);
foreach(var old in BladeRootEnduranceDefinitions.Catalog23All)Check(BladeRootEnduranceDefinitions.Find(old.DefinitionId)==old,"old_endurance_digest_"+old.SourceSkillId);
Check(MobileBladeRootCombatPolicy.Hash=="33d1393d5471bcc119569c7bb9caac0552b71c921a3eba9a3e546c653edf61f9"&&MobileBladeRootCombatPolicy.EnduranceHash=="00ce7a640820db434bd09332f1230f08bb7cf5e86a09aa69cfe3daab1ee52105","old_world_hashes_exact");
Check(MobilePlayerRootExtensionContract.Sha256=="9F60512B3298F2E63D8E920CD2FA8AD91580268C506395BEA434A98F7F478734","old_extension_hash_exact");
var d=BladeRootCombatDefinitions.Find(11802)!;var e=BladeRootEnduranceDefinitions.Find(11802)!;
Check(d==MobileQiongtuRootContract.Definition()&&d.ConfigurationDigest!=e.ConfigurationDigest&&(e with{ConfigurationDigest=d.ConfigurationDigest})==d,"exact_shared_and_world_wrapped_definition");
Check(MobileBladeRootCombatContract.IsCatalogShapeValid(BladeRootCombatDefinitions.All)&&MobileBladeRootEnduranceContract.IsCatalogShapeValid(BladeRootEnduranceDefinitions.All),"strict_current_catalog_shapes");
Check(d.Requirement is{WeaponType:1009,CostKind:"mp",Amount:1}&&d.ManaCost==1&&d.Cooldown!.DurationMs==1000&&d.ChantMilliseconds==0&&d.ChannelMilliseconds==166&&d.CastMilliseconds==166&&d.NormalStopMilliseconds==834,"named_MP1_original_stage_NEW_CD_tail");
Check(MobileBladeObserverContract.IsDefinitionValid(d)&&MobileBladeObserverContract.RequiresCompleteCapability(d)&&MobileBladeRootCombatContract.ExpectedImpactCount(d)==1&&!MobileBladeRootCombatContract.MatchesImpactOrdinal(d,2),"observer_and_single_primary_no_sub2340");
Check(MobileBladeRootCombatContract.ActionCatalogVersion==28&&MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,28)&&!MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,27),"joint28_capability_not_published_claim");
foreach(var bad in new[]{d with{SourceSkillId=116},d with{DisplaySkillId=11806},d with{Level=2},d with{ManaCost=3},d with{ChannelMilliseconds=167},d with{CastMilliseconds=167},d with{NormalStopMilliseconds=833},d with{Requirement=d.Requirement! with{WeaponType=1006}},d with{Cooldown=d.Cooldown! with{DurationMs=999}},d with{ConfigurationDigest="bad"}})
 Check(!MobileQiongtuRootContract.MatchesDefinition(bad)&&!MobileBladeRootCombatContract.IsDefinitionShapeValid(bad),"mutated_shape_rejected_"+count);
var empty=new StoredMobileTumoCasts{Casts=[new(){Sequence=1,DefinitionId="unrelated-history"}],NextSequence=2};MobileQiongtuRootPolicy.ValidateMarker(empty);
Check(!Json(empty).Contains("qiongtu",StringComparison.OrdinalIgnoreCase),"old_owner_new_fields_omitted");
var pending=empty with{Casts=[..empty.Casts,new(){Sequence=2,DefinitionId=d.DefinitionId,SourceSkillId=2336,DisplaySkillId=11802}],NextSequence=3};
Reject(()=>MobileQiongtuRootPolicy.ValidateMarker(pending),"qiongtu_first_receipt_policy");var active=MobileQiongtuRootPolicy.Activated(pending,d);MobileQiongtuRootPolicy.ValidateMarker(active);
Check(active.QiongtuPolicyId==MobileQiongtuRootContract.PolicyId&&active.QiongtuPolicyFirstSequence==2&&MobileQiongtuRootPolicy.Activated(active,d)==active,"actual_first_receipt_marker_idempotent");
foreach(var bad in new[]{active with{QiongtuPolicyId="bad"},active with{QiongtuPolicySha256="bad"},active with{QiongtuPolicyFirstSequence=1},active with{QiongtuPolicyFirstSequence=null}})Reject(()=>MobileQiongtuRootPolicy.ValidateMarker(bad),"qiongtu_first_receipt_policy");
Reject(()=>MobileQiongtuRootPolicy.ValidateMarker(empty with{QiongtuPolicyId=MobileQiongtuRootContract.PolicyId}),"qiongtu_marker_without_receipt");
byte[] bytes=File.ReadAllBytes(args[0]);var state=JsonSerializer.Deserialize<OnlineState>(bytes,BusinessStore.Json)!;BusinessStore.Validate(state);Check(true,"actual_full_state_cold_validation");
uint id=state.Characters.Keys.Single();var c=state.MobileTumoCasts![id].Casts.First(c=>c.SourceSkillId==2336);var s=c.QiongtuSnapshot!;var a=s.Attributes;
MobileQiongtuRootPolicy.ValidateAccepted(state,id,c);Check(c.RootImpact!.Trace.RawFactor==215&&s.Stick.SourceInstanceId==8&&a.Strength==10&&a.RootBone==10&&a.Dexterity==10&&a.Energy==10&&a.Observe==10,"actual_receipt_real8_explicit_five10_not_universal215");
Reject(()=>MobileQiongtuRootPolicy.ValidateAccepted(state,id,c with{DefinitionId="old-root"}),"qiongtu_snapshot_for_other_root");
Reject(()=>MobileQiongtuRootPolicy.ValidateAccepted(state,id,c with{QiongtuSnapshot=null}),"qiongtu_explicit_attribute_snapshot_required");
Reject(()=>MobileQiongtuRootPolicy.ValidateAccepted(state,id,c with{WeaponGuid=c.WeaponGuid+1}),"qiongtu_accepted_weapon_mismatch");
foreach(var changed in new[]{a with{Strength=null},a with{RootBone=null},a with{Dexterity=null},a with{Energy=null},a with{Observe=null},a with{Strength=11},a with{RootBone=11},a with{Dexterity=11},a with{Energy=11},a with{Observe=11},a with{PolicyHash="bad"},a with{Generation=0}})
 Reject(()=>MobileQiongtuRootPolicy.ValidateShape(s with{Attributes=changed}),"qiongtu_explicit_attribute_snapshot_required");
foreach(var changed in new[]{a with{ActorRevision=long.MaxValue},a with{PlayerRevision=long.MaxValue}})
 Reject(()=>MobileQiongtuRootPolicy.ValidateAccepted(state,id,c with{QiongtuSnapshot=s with{Attributes=changed}}),"qiongtu_historical_attribute_producer_changed");
Reject(()=>MobileQiongtuRootPolicy.ValidateAccepted(state,id,c with{QiongtuSnapshot=s with{Attributes=a with{WorldPolicy="foreign-world"}}}),"qiongtu_historical_attribute_producer_changed");
state.Gameplay.Actors[id].Revision+=2;state.AdventurePlayers[id].Revision+=3;state.MobileTumoWeapons![id]=state.MobileTumoWeapons[id] with{Revision=state.MobileTumoWeapons[id].Revision+1};
MobileQiongtuRootPolicy.ValidateAccepted(state,id,c);Check(c.QiongtuSnapshot==s,"history_allows_only_non_decreasing_actual_three_revisions");
var round=JsonSerializer.Deserialize<StoredMobileTumoCast>(Json(c),BusinessStore.Json)!;MobileQiongtuRootPolicy.ValidateAccepted(state,id,round);Check(Json(round)==Json(c),"exact_optional_snapshot_json_roundtrip");
foreach(string field in new[]{"Strength","RootBone","Dexterity","Energy","Observe","WorldHash","Generation","ActorRevision","PlayerRevision","WeaponOwnerRevision"})
{
 var node=JsonNode.Parse(Json(a))!.AsObject();string key=node.Select(p=>p.Key).Single(k=>k.Equals(field,StringComparison.OrdinalIgnoreCase));node.Remove(key);
 try{JsonSerializer.Deserialize<QiongtuAttributeWitness>(node.ToJsonString(),BusinessStore.Json);throw new Exception("missing_required_"+field);}catch(JsonException){Check(true,"omitted_required_field_rejected_"+field);}
}
Check(bytes.SequenceEqual(File.ReadAllBytes(args[0])),"actual_private_save_never_mutated");Console.WriteLine("QIONGTU_ROOT_POLICY_PASS "+count);
