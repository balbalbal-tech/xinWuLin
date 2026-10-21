using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using C=Jianxia2.Shared.MobileLiuheRootContract;
using Q=Jianxia2.Shared.MobileAggregatedQiRecoveryContract;
using W=Jianxia2.Shared.MobileAggregatedQiRecoveryWireContract;
// Source-linked receiving methods with explicit synthetic prefixes/packets.
// These are not negotiated ordinary TCP, runtime admission, or native visuals.
if(args.Length!=1)throw new ArgumentException("actual43 definitions-only JSON required");
int checks=0;
void Check(bool yes,string label){if(!yes)throw new InvalidDataException(label);checks++;Console.WriteLine("PASS44_POLICY_WIRE "+label);}
void Reject(Action action,string code,string label){try{action();}catch(InvalidDataException e){Check(e.Message==code,label);return;}throw new InvalidDataException("unexpected_accept_"+label);}
var expected=JsonSerializer.Deserialize<Dictionary<string,MobileBladeActionDefinition[]>>(File.ReadAllText(args[0]),new JsonSerializerOptions{PropertyNameCaseInsensitive=true})??throw new InvalidDataException("prior43_fixture_missing");
int[] sequence=[2359,2360,24,27,25,28,31,35,36,38,39,41,46,42,51,2458,116,722,2374,1056,2336,2376,2337,107,2367,110];
Check(MobileBladeRootCombatContract.ActionCatalogVersion==44&&MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,44),"unique44_capability");
foreach(int old in new[]{28,36,39,40,41,42,43})Check(!MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,old),"reject_old_handshake_"+old);
Check(MobilePlayerRootExtensionContract.UpgradeError.Contains("v44",StringComparison.Ordinal),"dynamic_upgrade_message_not_old_version");
Check(C.DefinitionId=="gs110-mobile11798-l1-root-primary-recovery-v1"&&C.PolicyId=="NEW-liuhe110-GS-primary-recovery-catalog39-v1","frozen110_identity_not_mechanically_renamed44");
Check(C.AttributeProducerId==LiuheRootCombatArithmetic.ProducerId&&C.AttributeProducerSha256==LiuheRootCombatArithmetic.ProducerHash&&C.ArithmeticRulesSha256==LiuheRootCombatArithmetic.ArithmeticHash,"strict_own110_provider_pins");
Check(MobileChanyuanLearningContract.CapabilitySha256=="b40938079f50dacdd98531d1e212f5abce8d941c1fb2e44acdfd552678143eb2"&&MobileChanyuanContract.PolicySha256=="4c9726c83fcaedd1ce32d9e7d0a7e2f12ac2889d98be9e7da4cc4c36d6ff71c5", "published45_capability_and_rules_exact");
Check(MobileChanyuanContract.MaximumSamples==1024&&MobileChanyuanContract.MaximumTicks==256&&MobileChanyuanContract.WindowMs==10000&&MobileChanyuanContract.ManaPerWindow==40,"45_finite_windows_not_relaxed");
foreach(var (name,mode) in new[]{("standard",MobileBladeRootCombatContract.RuntimeMode),("field",MobileBladeRootFieldContract.RuntimeMode),("endurance",MobileBladeRootEnduranceContract.RuntimeMode)})
{
 bool end=name=="endurance",field=name=="field";
 var current=end?BladeRootEnduranceDefinitions.All:BladeRootCombatDefinitions.All;
 var prior=end?BladeRootEnduranceDefinitions.Catalog43All:BladeRootCombatDefinitions.Catalog43All;
 var old40=end?BladeRootEnduranceDefinitions.Catalog40All:BladeRootCombatDefinitions.Catalog40All;
 var old36=end?BladeRootEnduranceDefinitions.Catalog36All:BladeRootCombatDefinitions.Catalog36All;
 Check(current.Count==26&&current.Select(d=>d.SourceSkillId).SequenceEqual(sequence)&&prior.Count==25,"exact26_sequence_"+name);
 Check(current.Select(d=>d.DefinitionId).Distinct().Count()==26&&current.Select(d=>d.DisplaySkillId).Distinct().Count()==26,"no_duplicate_current_roots_"+name);
 Check(prior.SequenceEqual(expected[name])&&current.Take(25).SequenceEqual(expected[name]),"exact_actual43_all25_prefix_"+name);
 for(int i=0;i<25;i++)Check(current[i]==expected[name][i],"old43_record_"+name+"_"+i);
 Check(current[24].SourceSkillId==2367&&current[25]==C.Definition(end),"2367_index24_and_exact110_index25_"+name);
 Check(old40.Count==25&&old36.Count==24&&old40.Take(24).SequenceEqual(old36)&&old40[24]==current[24],"prior40_36_history_and_Mingjing_unchanged_"+name);
 Check(current.Count(d=>Q.IsResourceDefinition(d.DefinitionId))==4&&W.MatchesCatalog(current,mode),"exact_four_v5_roots_not110_"+name);
 Check(MobileBladeRootCombatContract.IsCatalogShapeValid(current)&&!MobileBladeRootCombatContract.IsCatalogShapeValid(prior),"current26_not_old43_current_shape_"+name);
 Check(!current.Any(d=>d.SourceSkillId is 26 or 53 or 45)&&current.Count+2+1==29,"26attacks_plus26_53_45_menu29_"+name);
 var liuhe=current[25];Check(liuhe.Requirement is{WeaponType:1005,CostKind:"mp",Amount:5}&&liuhe.ManaCost==5&&liuhe.AggregatedQiCost is null,"own110_mp5_not_Qi_Gas_"+name);
 Check(liuhe.Cooldown is{DurationMs:2000}&&liuhe.ChannelMilliseconds==566&&liuhe.CastMilliseconds==300&&liuhe.NormalStopMilliseconds==1000&&MobileBladeRootCombatContract.ExpectedImpactCount(liuhe)==1,"frozen110_timing_and_single_primary_"+name);
 var state=new MobileTumoDemoState{PolicyId=W.StatePolicy(mode)!,ActionCatalogVersion=44,Definitions=current.ToArray(),Enabled=true,Saved=true,CharacterId=42,Generation=1,MovementSession=new string('a',32),MapId=8,StateSequence=1,PlayerRevision=1,Revision=0,ServerTimeMs=100,NextCastSequence=1,TargetUid=field?0u:28732u,TargetKnown=false,TargetCreationGeneration=0,Targets=field?[]:null,Status="ready",Available=true,Weapon=new(){Known=false,Approved=false,BagSlot=-2},DachengPassive=MobileDachengPassiveContract.Grant,Cooldowns=current.Select(d=>new MobileBladeCooldownState(d.DefinitionId,0)).ToArray(),CooldownClockValid=true,Gas=new(MobileLuohanRootContract.GasPolicyId,1,10,10,1),AggregatedQi=Q.Inactive(),TargetHealth=end?MobileBladeRootEnduranceContract.TargetHealth:null};
 Check(W.MatchesState(state,mode),"v5_current44_state_gate_"+name);
 using var h=new Harness(mode);h.Live(state);Check(true,"source_linked_live2961_positive_"+name);h.Retire();Check(h.Drain(state),"source_linked_retired2961_positive_"+name);
 foreach(int old in new[]{42,43})
 {
  var wrong=state with{ActionCatalogVersion=old};
  Reject(()=>h.Live(wrong),"aggregated_qi_recovery_live_definition_pin","live_reject_old_catalog_"+name+"_"+old);
  Check(!h.Drain(wrong),"retired_reject_old_catalog_"+name+"_"+old);
 }
 foreach(int source in new[]{107,2337,2367,110})
 {
  var d=current.Single(x=>x.SourceSkillId==source);var start=h.Start(mode,d,end);
  Check(MobileBladeObserverContract.IsStartValid(start),"observer2964_exact_source_"+name+"_"+source);h.Observer(start);
  var opposite=(end?BladeRootCombatDefinitions.All:BladeRootEnduranceDefinitions.All).Single(x=>x.SourceSkillId==source);
  foreach(string badHash in new[]{new string('f',64),opposite.ConfigurationDigest})
  {
   var bad=d with{ConfigurationDigest=badHash};var forged=state with{Definitions=current.Select(x=>x.DefinitionId==d.DefinitionId?bad:x).ToArray()};
   Reject(()=>h.Live(forged),"mobile_tumo_demo_state_domain","live_exact_world_reject_"+name+"_"+source);
   Check(!h.Drain(forged),"retired_exact_world_reject_"+name+"_"+source);
   Reject(()=>h.Observer(start with{Definition=bad}),"blade_observer_start_shape","observer_exact_world_reject_"+name+"_"+source);
  }
  Reject(()=>h.Observer(start with{RuntimeMode="unknown"}),"blade_observer_start_shape","observer_unknown_world_reject_"+name+"_"+source);
 }
 Check(h.Client.BladeObserverEvents.Count==0&&h.Client.TumoDemoEvents.Count==0,"no_synthetic_receiving_test_presentation_"+name);
 foreach(var d in current.Where(x=>Q.IsResourceDefinition(x.DefinitionId)))Check(W.MatchesDefinition(d,mode),"preserved_v5_exact_domain_"+name+"_"+d.SourceSkillId);
 using var ch=new Harness(mode);ch.ChanyuanAccepted(true);
 Reject(()=>ch.Live(state),"chanyuan_negotiated_state_missing","independent45_missing_still_rejected_"+name);
 var learned=new MobileChanyuanLearningState{Sequence=1,EquipmentRevision=1,PlayerRevision=1,ActorRevision=1,Status="unlearned"};
 ch.Live(state with{Chanyuan=learned});Check(ch.Client.ChanyuanLearning.Value==learned,"valid44_preserves_typed45_view_"+name);
 ch.RetireTumo();Check(ch.Client.ChanyuanLearning.Value is null&&!ch.Client.ChanyuanLearning.Pending,"retirement_preserves45_clear_"+name);
}
Console.WriteLine("LIUHE44_POLICY_SOURCE_LINKED_RECEIVERS_PASS "+checks+"; no negotiated ordinary TCP, actual receiver prefix is explicitly synthetic, no render or cold result");
