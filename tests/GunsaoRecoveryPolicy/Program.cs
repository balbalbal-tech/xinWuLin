using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
if(args.Length!=1)throw new ArgumentException("read-only actual Gunsao TCP business-world.json");
int count=0;
void Check(bool b,string label){if(!b)throw new InvalidDataException(label);count++;Console.WriteLine("PASS GUNSAO_RECOVERY_POLICY "+label);}
void Reject(Action a,string code){try{a();throw new Exception("expected_"+code);}catch(InvalidDataException e)when(e.Message==code){Check(true,"reject_"+code);}}
string Json(object x)=>JsonSerializer.Serialize(x,BusinessStore.Json);
Check(BladeRootCombatDefinitions.Catalog28All.Count==22&&BladeRootEnduranceDefinitions.Catalog28All.Count==22&&BladeRootCombatDefinitions.All.Count==24&&BladeRootEnduranceDefinitions.All.Count==24,"joint36_append_two_exact_roots_after_twentysecond_base");
Check(BladeRootCombatDefinitions.All.Take(22).SequenceEqual(BladeRootCombatDefinitions.Catalog28All)&&BladeRootEnduranceDefinitions.All.Take(22).SequenceEqual(BladeRootEnduranceDefinitions.Catalog28All),"all22_current28_definition_bytes_unchanged");
foreach(var old in BladeRootCombatDefinitions.Catalog28All)Check(BladeRootCombatDefinitions.Find(old.DefinitionId)==old,"current28_root_digest_"+old.SourceSkillId);
foreach(var old in BladeRootEnduranceDefinitions.Catalog28All)Check(BladeRootEnduranceDefinitions.Find(old.DefinitionId)==old,"current28_endurance_digest_"+old.SourceSkillId);
Check(new[]{2458,1056,2374,2376}.All(gs=>MobileAggregatedQiExtensionContract.MatchesDefinition(BladeRootCombatDefinitions.All.Single(d=>d.SourceSkillId==gs))),"four_exact_Qi_v4_identities_not_reinterpreted_old");
foreach(var old in BladeRootCombatDefinitions.Catalog23All)Check(BladeRootCombatDefinitions.Find(old.DefinitionId)==old,"old_root_digest_"+old.SourceSkillId);
foreach(var old in BladeRootEnduranceDefinitions.Catalog23All)Check(BladeRootEnduranceDefinitions.Find(old.DefinitionId)==old,"old_endurance_digest_"+old.SourceSkillId);
Check(MobileBladeRootCombatPolicy.Hash=="33d1393d5471bcc119569c7bb9caac0552b71c921a3eba9a3e546c653edf61f9"&&MobileBladeRootCombatPolicy.EnduranceHash=="00ce7a640820db434bd09332f1230f08bb7cf5e86a09aa69cfe3daab1ee52105","old_world_hashes_exact");
Check(MobilePlayerRootExtensionContract.Sha256=="9F60512B3298F2E63D8E920CD2FA8AD91580268C506395BEA434A98F7F478734","old_extension_hash_exact");
Check(BladeRootCombatDefinitions.All[^2]==MobileGunsaoRootContract.Definition()&&BladeRootCombatDefinitions.All[^1]==MobileBawangRootContract.Definition(),"current36_two_exact_append_order_gunsao_then_bawang");
Check(MobileGunsaoRootContract.DefinitionId=="gs2337-mobile11803-l1-root-primary-recovery-v2"&&MobileBawangRootContract.DefinitionId=="gs107-mobile11793-l1-root-primary-recovery-v3","private32_and33_source_identity_not_reinterpreted_as_joint36");
Check(MobileGunsaoRootContract.MatchesWorldDefinition(BladeRootEnduranceDefinitions.All[^2],true)&&MobileBawangRootContract.MatchesWorldDefinition(BladeRootEnduranceDefinitions.All[^1],MobileBladeRootEnduranceContract.RuntimeMode),"exact_two_endurance_definition_digests");
var d=BladeRootCombatDefinitions.Find(11803)!;var e=BladeRootEnduranceDefinitions.Find(11803)!;
Check(d==MobileGunsaoRootContract.Definition()&&d.ConfigurationDigest!=e.ConfigurationDigest&&(e with{ConfigurationDigest=d.ConfigurationDigest})==d,"exact_shared_and_world_wrapped_definition");
Check(MobileBladeRootCombatContract.IsCatalogShapeValid(BladeRootCombatDefinitions.All)&&MobileBladeRootEnduranceContract.IsCatalogShapeValid(BladeRootEnduranceDefinitions.All),"strict_current_catalog_shapes");
Check(d.Requirement is{WeaponType:1009,CostKind:"mp",Amount:1}&&d.ManaCost==1&&d.Cooldown!.DurationMs==1000&&d.ChantMilliseconds==0&&d.ChannelMilliseconds==233&&d.CastMilliseconds==700&&d.NormalStopMilliseconds==934,"named_MP1_original_stage_NEW_CD_tail");
Check(MobileBladeObserverContract.IsDefinitionValid(d)&&MobileBladeObserverContract.RequiresCompleteCapability(d)&&MobileBladeRootCombatContract.ExpectedImpactCount(d)==1&&!MobileBladeRootCombatContract.MatchesImpactOrdinal(d,2),"observer_and_single_primary_no_sub2342");
Check(MobileBladeRootCombatContract.ActionCatalogVersion==36&&MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,36)&&!MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,32),"joint36_capability_not_published_claim");
foreach(var bad in new[]{d with{SourceSkillId=116},d with{DisplaySkillId=11806},d with{Level=2},d with{ManaCost=3},d with{ChannelMilliseconds=234},d with{CastMilliseconds=701},d with{NormalStopMilliseconds=933},d with{Requirement=d.Requirement! with{WeaponType=1006}},d with{Cooldown=d.Cooldown! with{DurationMs=999}},d with{ConfigurationDigest="bad"}})
 Check(!MobileGunsaoRootContract.MatchesDefinition(bad)&&!MobileBladeRootCombatContract.IsDefinitionShapeValid(bad),"mutated_shape_rejected_"+count);

Check(MobileGunsaoRootContract.MatchesWorldDefinition(d,false)&&MobileGunsaoRootContract.MatchesWorldDefinition(e,true)&&!MobileGunsaoRootContract.MatchesWorldDefinition(d,true)&&!MobileGunsaoRootContract.MatchesWorldDefinition(e,false),"two_known_world_digests_are_not_interchangeable");
Check(!MobileGunsaoRootContract.MatchesDefinition(d with{ConfigurationDigest=new string('A',64)})&&!MobileBladeObserverContract.IsDefinitionValid(d with{ConfigurationDigest=new string('A',64)}),"arbitrary_valid_hex_is_not_authority");
var start=new MobileBladeObserverStart{PolicyId=MobileBladeObserverContract.PolicyIdFor(d),PolicyVersion=MobileBladeObserverContract.VersionFor(d),PublicationId=new string('A',32),ObserverCharacterId=9,ObserverGeneration=1,ObserverMovementSession=new string('B',32),MapId=8,RuntimeMode=MobileBladeRootCombatContract.RuntimeMode,CasterUid=8,CasterCharacterGeneration=1,CasterCreationGeneration=1,TargetSessionEpoch=new string('C',32),TargetCreationGeneration=1,TargetUid=28732,CastSerial=1,CastInstance=((ulong)8<<32)|1,Definition=d,MaximumHp=144};
Check(MobileBladeObserverContract.IsStartValid(start)&&!MobileBladeObserverContract.IsStartValid(start with{Definition=e}),"standard_Start_rejects_known_endurance_digest");
var enduranceStart=start with{RuntimeMode=MobileBladeRootEnduranceContract.RuntimeMode,Definition=e,TargetHealth=MobileBladeRootEnduranceContract.TargetHealth,MaximumHp=1440};
Check(MobileBladeObserverContract.IsStartValid(enduranceStart)&&!MobileBladeObserverContract.IsStartValid(enduranceStart with{Definition=d}),"endurance_Start_rejects_known_standard_digest");

Check(MobilePlayerRootExtensionContract.UpgradeError=="mobile_player_skill_catalog_upgrade_required：请更新配套客户端（技能目录v36）","upgrade_hint_matches_exact_current_catalog36");
var empty=new StoredMobileTumoCasts{Casts=[new(){Sequence=1,DefinitionId="unrelated-history"}],NextSequence=2};MobileGunsaoRootPolicy.ValidateMarker(empty);
Check(!Json(empty).Contains("gunsao",StringComparison.OrdinalIgnoreCase),"old_owner_new_fields_omitted");
var pending=empty with{Casts=[..empty.Casts,new(){Sequence=2,DefinitionId=d.DefinitionId,SourceSkillId=2337,DisplaySkillId=11803}],NextSequence=3};
Reject(()=>MobileGunsaoRootPolicy.ValidateMarker(pending),"gunsao_first_receipt_policy");var active=MobileGunsaoRootPolicy.Activated(pending,d);MobileGunsaoRootPolicy.ValidateMarker(active);
Check(active.GunsaoPolicyId==MobileGunsaoRootContract.PolicyId&&active.GunsaoPolicyFirstSequence==2&&MobileGunsaoRootPolicy.Activated(active,d)==active,"actual_first_receipt_marker_idempotent");
foreach(var bad in new[]{active with{GunsaoPolicyId="bad"},active with{GunsaoPolicySha256="bad"},active with{GunsaoPolicyFirstSequence=1},active with{GunsaoPolicyFirstSequence=null}})Reject(()=>MobileGunsaoRootPolicy.ValidateMarker(bad),"gunsao_first_receipt_policy");
Reject(()=>MobileGunsaoRootPolicy.ValidateMarker(empty with{GunsaoPolicyId=MobileGunsaoRootContract.PolicyId}),"gunsao_marker_without_receipt");
byte[] bytes=File.ReadAllBytes(args[0]);var state=JsonSerializer.Deserialize<OnlineState>(bytes,BusinessStore.Json)!;BusinessStore.Validate(state);Check(true,"actual_full_state_cold_validation");
uint id=state.Characters.Keys.Single();var c=state.MobileTumoCasts![id].Casts.First(c=>c.SourceSkillId==2337);var s=c.GunsaoSnapshot!;var a=s.Attributes;
MobileGunsaoRootPolicy.ValidateAccepted(state,id,c);Check(c.RootImpact!.Trace.RawFactor==80&&s.Stick.SourceInstanceId==8&&a.Strength==10&&a.RootBone==10&&a.Dexterity==10&&a.Energy==10&&a.Observe==10,"actual_receipt_real8_explicit_five10_not_universal80");
Reject(()=>MobileGunsaoRootPolicy.ValidateAccepted(state,id,c with{DefinitionId="old-root"}),"gunsao_snapshot_for_other_root");
Reject(()=>MobileGunsaoRootPolicy.ValidateAccepted(state,id,c with{GunsaoSnapshot=null}),"gunsao_explicit_attribute_snapshot_required");
Reject(()=>MobileGunsaoRootPolicy.ValidateAccepted(state,id,c with{WeaponGuid=c.WeaponGuid+1}),"gunsao_accepted_weapon_mismatch");
foreach(var changed in new[]{a with{Strength=null},a with{RootBone=null},a with{Dexterity=null},a with{Energy=null},a with{Observe=null},a with{Strength=11},a with{RootBone=11},a with{Dexterity=11},a with{Energy=11},a with{Observe=11},a with{PolicyHash="bad"},a with{Generation=0}})
 Reject(()=>MobileGunsaoRootPolicy.ValidateShape(s with{Attributes=changed}),"gunsao_explicit_attribute_snapshot_required");
foreach(var changed in new[]{a with{ActorRevision=long.MaxValue},a with{PlayerRevision=long.MaxValue}})
 Reject(()=>MobileGunsaoRootPolicy.ValidateAccepted(state,id,c with{GunsaoSnapshot=s with{Attributes=changed}}),"gunsao_historical_attribute_producer_changed");
Reject(()=>MobileGunsaoRootPolicy.ValidateAccepted(state,id,c with{GunsaoSnapshot=s with{Attributes=a with{WorldPolicy="foreign-world"}}}),"gunsao_historical_attribute_producer_changed");
state.Gameplay.Actors[id].Revision+=2;state.AdventurePlayers[id].Revision+=3;state.MobileTumoWeapons![id]=state.MobileTumoWeapons[id] with{Revision=state.MobileTumoWeapons[id].Revision+1};
MobileGunsaoRootPolicy.ValidateAccepted(state,id,c);Check(c.GunsaoSnapshot==s,"history_allows_only_non_decreasing_actual_three_revisions");
var round=JsonSerializer.Deserialize<StoredMobileTumoCast>(Json(c),BusinessStore.Json)!;MobileGunsaoRootPolicy.ValidateAccepted(state,id,round);Check(Json(round)==Json(c),"exact_optional_snapshot_json_roundtrip");
foreach(string field in new[]{"Strength","RootBone","Dexterity","Energy","Observe","WorldHash","Generation","ActorRevision","PlayerRevision","WeaponOwnerRevision"})
{
 var node=JsonNode.Parse(Json(a))!.AsObject();string key=node.Select(p=>p.Key).Single(k=>k.Equals(field,StringComparison.OrdinalIgnoreCase));node.Remove(key);
 try{JsonSerializer.Deserialize<GunsaoAttributeWitness>(node.ToJsonString(),BusinessStore.Json);throw new Exception("missing_required_"+field);}catch(JsonException){Check(true,"omitted_required_field_rejected_"+field);}
}
Check(bytes.SequenceEqual(File.ReadAllBytes(args[0])),"actual_private_save_never_mutated");Console.WriteLine("GUNSAO_RECOVERY_ROOT_POLICY_PASS "+count);
