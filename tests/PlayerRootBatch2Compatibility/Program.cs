using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
int checks=0;
void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);checks++;Console.WriteLine("PASS "+name);}
void Reject(Action action,string name){bool rejected=false;try{action();}catch(InvalidDataException){rejected=true;}Check(rejected,name);}
Check(MobilePlayerRootExtensionContract.Sha256=="9F60512B3298F2E63D8E920CD2FA8AD91580268C506395BEA434A98F7F478734","catalog19_policy_hash_exact");
Check(BladeRootCombatDefinitions.Catalog18All.Count==13&&BladeRootCombatDefinitions.Catalog19All.Count==15&&BladeRootCombatDefinitions.All.Count==16,"append_only_history_counts_current16");
Check(BladeRootCombatDefinitions.Catalog18All.SequenceEqual(BladeRootCombatDefinitions.All.Take(13)),"frozen13_records_equal");
Check(MobileBladeRootCombatPolicy.EnduranceHash=="00ce7a640820db434bd09332f1230f08bb7cf5e86a09aa69cfe3daab1ee52105","historical_world50_hash_exact");
var current=BladeRootEnduranceDefinitions.Find(11076)!;
var historical=BladeRootEnduranceDefinitions.Find(MobilePlayerRootExtensionContract.WuyingDefinitionId)!;
Check(current.DefinitionId==MobilePlayerRootBatch2Contract.WuyingDefinitionId&&historical.DefinitionId!=current.DefinitionId,"current_lookup_and_historical_id_separate");
Check(MobileBladeRootCombatContract.ExpectedImpactCount(current)==3&&MobileBladeRootCombatContract.ExpectedImpactCount(historical)==1,"history_single_not_reinterpreted_as_three");
Check(BladeRootEnduranceDefinitions.All.Count(d=>d.DisplaySkillId==11076)==1,"only_one_current42_ui_entry");
Check(MobileBladeRootCombatContract.IsCatalogShapeValid(BladeRootCombatDefinitions.All),"current16_shape");
Check(!MobileBladeRootCombatContract.IsCatalogShapeValid(BladeRootCombatDefinitions.Catalog19All),"old_catalog_not_current_admission");
Check(!MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,0)&&!MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,19)&&MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,20),"handshake_missing19reject20accept");
Check(MobilePlayerRootExtensionContract.AcceptsClientCatalog(false,0)&&!MobilePlayerRootExtensionContract.AcceptsClientCatalog(false,20),"nonroot_handshake_unchanged");
foreach(string filename in new[]{"v1-resolved-owner.json","v1-cancelled-owner.json"})
{
 string raw=File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures",filename));
 var owner=JsonSerializer.Deserialize<StoredMobileTumoCasts>(raw,BusinessStore.Json)!;
 string initial=JsonSerializer.Serialize(owner,BusinessStore.Json);
 MobilePlayerRootExtensionPolicy.Validate(owner);MobilePlayerRootBatch2Policy.Validate(owner);
 var state=new OnlineState{MobileTumoWorld=new(){Version=50,Policy=MobileBladeRootEnduranceContract.RuntimeMode,Sha256=MobileBladeRootCombatPolicy.EnduranceHash},MobileTumoCasts=new(){{owner.Character,owner}}};
 foreach(var c in owner.Casts)
 {
  var d=MobileTumoDemoPolicy.DefinitionFor(state,c);
  Check(d.DefinitionId==c.DefinitionId&&d.ConfigurationDigest==c.ConfigurationDigest,"exact_historical_world_definition_"+filename+"_"+c.Sequence);
  if(c.SourceSkillId==42)Check(MobileBladeRootCombatContract.ExpectedImpactCount(d)==1&&c.WuyingThree is null,"real_old42_stays_single_"+filename+"_"+c.Sequence);
 }
 var old42=owner.Casts.Last(c=>c.SourceSkillId==42);
 Check(MobileTumoDemoPolicy.ReadyAt(state,owner.Character,current)==old42.CooldownReadyAtMs,"new42_respects_old42_cooldown_barrier_"+filename);
 Check(JsonSerializer.Serialize(owner,BusinessStore.Json)==initial&&owner.PlayerSkillBatch2PolicyId is null,"old_owner_no_activation_or_mutation_"+filename);
 var next=old42 with{Sequence=owner.NextSequence,DefinitionId=current.DefinitionId,ConfigurationDigest=current.ConfigurationDigest,AcceptedMs=old42.CooldownReadyAtMs!.Value,Cooldown=current.Cooldown,CooldownReadyAtMs=old42.CooldownReadyAtMs+4000,Status="pending",Reason="",EndedMs=0,RootImpact=null,FollowupImpact=null,WuyingThree=MobileWuyingThreePolicy.Create()};
 var expanded=owner with{NextSequence=owner.NextSequence+1,Casts=[..owner.Casts,next]};
 expanded=MobilePlayerRootBatch2Policy.Activated(expanded,current);
 MobilePlayerRootExtensionPolicy.Validate(expanded);MobilePlayerRootBatch2Policy.Validate(expanded);
 Check(expanded.PlayerSkillExtensionSha256==owner.PlayerSkillExtensionSha256&&expanded.PlayerSkillBatch2FirstSequence==next.Sequence,"separate_append_only_marker_"+filename);
 Reject(()=>MobilePlayerRootBatch2Policy.Validate(expanded with{PlayerSkillBatch2Sha256="bad"}),"batch2_hash_tamper_"+filename);
 Reject(()=>MobilePlayerRootBatch2Policy.Validate(expanded with{PlayerSkillBatch2FirstSequence=next.Sequence-1}),"batch2_first_sequence_tamper_"+filename);
 Reject(()=>MobilePlayerRootBatch2Policy.Validate(expanded with{PlayerSkillBatch2PolicyId=null}),"batch2_marker_missing_"+filename);
 Reject(()=>MobilePlayerRootBatch2Policy.Validate(expanded with{Casts=[..expanded.Casts,old42 with{Sequence=next.Sequence+1}]}),"legacy42_after_v2_activation_forbidden_"+filename);
}
var yang=BladeRootCombatDefinitions.Find(11926)!;
Check(yang.SourceSkillId==2458&&yang.ManaCost==1&&yang.Requirement is{WeaponType:1001,Amount:1,CostKind:"mp"}&&yang.ChannelMilliseconds==633&&yang.CastMilliseconds==366,"yangyan_exact_source_cost_weapon_stage");
Check(MobileBladeObserverContract.IsDefinitionValid(yang)&&MobileBladeObserverContract.RequiresCompleteCapability(yang),"yangyan_exact_observer_admission");
Check(MobileBladeRootCombatContract.IsImpactPlanComplete(current,1,true)&&MobileBladeRootCombatContract.IsImpactPlanComplete(current,2,true)&&MobileBladeRootCombatContract.IsImpactPlanComplete(current,3,false),"three_plan_complete_or_lethal_prefix");
Check(!MobileBladeRootCombatContract.IsImpactPlanComplete(current,2,false)&&!MobileBladeRootCombatContract.IsImpactPlanComplete(current,3,true)&&!MobileBladeRootCombatContract.MatchesImpactOrdinal(current,4),"no_premature_completion_or_fourth_hit");
checks+=GasHistoryChecks.Run();
Console.WriteLine("BATCH2_COMPATIBILITY_FINALPASS "+checks);
