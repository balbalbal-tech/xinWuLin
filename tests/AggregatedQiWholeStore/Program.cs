using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("checkout historical-private-save fresh-evidence-dir");
string root=Path.GetFullPath(args[0]),old=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
var oldBytes=File.ReadAllBytes(old);int checks=0;var names=new List<string>();
string Json<T>(T s)=>JsonSerializer.Serialize(s,BusinessStore.Json);
T Clone<T>(T s)=>JsonSerializer.Deserialize<T>(Json(s),BusinessStore.Json)!;
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;names.Add(name);Console.WriteLine("PASS "+name);}
void Reject(Action f,string code,string name)
{
 try{f();throw new Exception("not rejected: "+name);}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or JsonException)
 {Check(e.Message.Contains(code,StringComparison.Ordinal),name+" exact="+code);}
}
var navs=new Dictionary<uint,MetricNavigation>();
foreach(uint id in new uint[]{25,8})
{
 var map=MobileMapDefinition.Resolve(id,true);navs[id]=MetricNavigation.Load(Path.Combine(root,map.NavigationRelativePath),map);
}
BusinessStore Open(string dir)=>new(dir,WantedLifecycleWorlds.Default.Append(105).ToHashSet(),portalNavigations:navs,bladeRootEnduranceEnabled:true);
string Seed(string name){string d=Path.Combine(output,name);Directory.CreateDirectory(d);File.WriteAllBytes(Path.Combine(d,"business-world.json"),oldBytes);return d;}
uint Id(OnlineState s)=>s.Characters.Keys.Single();
StoredMobileTumoCast Last(OnlineState s)=>s.MobileTumoCasts![Id(s)].Casts[^1];
StoredAggregatedQiOwner Qi(OnlineState s)=>s.MobileAggregatedQi![Id(s)];
long Now(OnlineState s)=>Math.Max(Last(s).AcceptedMs+2000,Last(s).EndedMs+2000);
const string Session="ABCDEF0123456789ABCDEF0123456789";
StoredMobileTumoCast Accept(OnlineState s,bool lieyang=false,long? time=null)
{
 uint id=Id(s);long seq=s.MobileTumoCasts![id].NextSequence;var m=s.MobileMetricRecords[id];
 var d=MobileAggregatedQiDefinitions.Find(s,lieyang?AggregatedQiReducer.LieyangDefinition:AggregatedQiReducer.YangyanDefinition)!;
 return MobileTumoDemoPolicy.StageAccept(s,id,1,Hash(System.Text.Encoding.ASCII.GetBytes("qi-cast-"+seq)),new string('B',64),checked((uint)seq+500),time??Now(s),m.Resources.Mp,m.Resources.MaxMp,7,d,Session,28732,aggregatedQiMovementSession:Session);
}
StoredMobileBladeRootImpact Hit(OnlineState s,int ordinal=1,long? elapsed=null)
{
 var c=Last(s);uint id=Id(s);var prior=MobileBladeRootCombatPolicy.Impacts(c).LastOrDefault();int hp=prior?.Trace.HpAfter??MobileBladeRootEnduranceContract.TargetHealth.MaxHp;
 return MobileLieyangTwoPolicy.Is(c)?MobileBladeRootCombatPolicy.StageLieyangImpact(s,id,1,c.Sequence,c.AcceptedMs+(ordinal==1?333:599),checked((uint)(100+ordinal)),Session,7,ordinal,hp,28732,ordinal,elapsed??(ordinal==1?333:599)):
     MobileBladeRootCombatPolicy.StageImpact(s,id,1,c.Sequence,c.AcceptedMs+633,100,Session,7,1,hp,28732);
}
void End(OnlineState s,bool cancel=false){var c=Last(s);MobileTumoDemoPolicy.StageEnd(s,Id(s),c.Sequence,c.AcceptedMs+1000,cancel,cancel?"test_cancel":"root_combat_complete");}
void Publish(BusinessStore b,OnlineState n)
{
 uint id=Id(n);b.State.AdventurePlayers[id].Revision=n.AdventurePlayers[id].Revision;b.State.Gameplay.Actors[id].Revision=n.Gameplay.Actors[id].Revision;
 b.State.MobileMetricRecords[id]=n.MobileMetricRecords[id];b.State.MobileTumoCasts=n.MobileTumoCasts;b.State.MobileBladeRootCombats=n.MobileBladeRootCombats;
 b.State.MobileDachengPassives=n.MobileDachengPassives;b.State.MobileAggregatedQi=n.MobileAggregatedQi;
}
void Commit(BusinessStore b,OnlineState n,Action? validate=null)
{
 var live=b.State.AdventurePlayers[Id(n)];long revision=live.Revision;
 b.CommitMobileTumoCastProposal(n,()=>Publish(b,n),()=>{if(!ReferenceEquals(b.State.AdventurePlayers[Id(n)],live)||live.Revision!=revision)throw new InvalidOperationException("fixture_owner_stale");validate?.Invoke();});
}
void WholeEqual(BusinessStore b,string dir,string name)=>Check(Json(b.State)==Json(JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(dir,"business-world.json")),BusinessStore.Json)!),name);

// Real disk lease and production full-state validator, not a fake JSON repository.
string normal=Seed("private-normal");string historicalSemantic;
using(var store=Open(normal))
{
 historicalSemantic=Json(store.State);Check(store.State.MobileAggregatedQi is null,"old_save_has_no_inferred_qi");
 Check(File.ReadAllBytes(Path.Combine(normal,"business-world.json")).SequenceEqual(oldBytes),"cold_old_save_bytes_not_rewritten");
 var id=Id(store.State);var priorOwner=store.State.MobileTumoCasts![id];var oldCasts=priorOwner.Casts.Select(Json).ToArray();
 var legacy=BladeRootEnduranceDefinitions.Find(MobilePlayerRootBatch2Contract.YangyanDefinitionId)!;
 var v2=MobileAggregatedQiDefinitions.Find(store.State,AggregatedQiReducer.YangyanDefinition)!;
 Check(legacy.DefinitionId!=v2.DefinitionId&&legacy.ConfigurationDigest!=v2.ConfigurationDigest,"v1_v2_exact_identity_and_digest_separate");
 Check(BladeRootEnduranceDefinitions.Find(11926)==v2&&BladeRootEnduranceDefinitions.Find(11931) is not null&&MobileBladeRootCombatContract.ActionCatalogVersion==27,"joint_catalog27_retains_explicit_qi_roots");
 Check(MobileTumoDemoPolicy.ReadyAt(store.State,id,v2)==MobileTumoDemoPolicy.ReadyAt(store.State,id,legacy),"v2_respects_last_legacy_family_cooldown");
 var n=Clone(store.State);int mp=n.MobileMetricRecords[id].Resources.Mp;int? gas=n.MobileTumoCasts![id].Gas;
 var accepted=Accept(n);BusinessStore.Validate(n);
 Check(Qi(n) is{Current:1,Revision:0,Receipts.Length:0}&&Qi(n).Activation.FirstCastSequence==accepted.Sequence,"accept_activation_initial1_empty_ledger_same_proposal");
 Check(n.MobileMetricRecords[id].Resources.Mp==mp-1&&n.MobileTumoCasts[id].Gas==gas&&store.State.MobileAggregatedQi is null,"mp1_no_shaolin_gas_alias_no_live_partial_mutation");
 Commit(store,n);WholeEqual(store,normal,"activation_and_accepted_mp188_persisted_together");
 Check(store.State.MobileTumoCasts[id].Casts.Take(oldCasts.Length).Select(Json).SequenceEqual(oldCasts),"all_old_cast_afterimages_unchanged");
 n=Clone(store.State);var replay=MobileTumoDemoPolicy.StageAccept(n,id,1,accepted.OperationId,accepted.RequestHash,accepted.Serial,0,0,0,accepted.TargetCreation,v2,Session,28732);
 Check(replay==accepted&&Json(n)==Json(store.State),"accepted_replay_before_resources_time_without_qi_regrant");
 n=Clone(store.State);var impact=Hit(n);BusinessStore.Validate(n);
 Check(Qi(n).Current==2&&Qi(n).Revision==1&&Qi(n).Receipts[0].Parent.OperationId==accepted.OperationId&&Qi(n).Receipts[0].Parent.ParentWitnessDigest.Length==64,"primary_real_trace_bound_plus1");
 Check(Qi(n).Receipts[0].Parent.MovementSession==Session&&Qi(n).Receipts[0].Parent.TargetSession==Session,"uppercase_actual_identity_preserved");
 Commit(store,n);WholeEqual(store,normal,"resource_gain_and_trace_rng_same_whole_replace");
 n=Clone(store.State);Reject(()=>Hit(n),"blade_root_first_impact_plan","duplicate_hit_cannot_award_twice");Check(Json(n)==Json(store.State),"duplicate_does_not_mutate_private_proposal");
 n=Clone(store.State);End(n);Commit(store,n);
 for(int i=0;i<2;i++){n=Clone(store.State);Accept(n);Commit(store,n);n=Clone(store.State);Hit(n);Commit(store,n);n=Clone(store.State);End(n);Commit(store,n);}
 Check(Qi(store.State).Current==3&&Qi(store.State).Receipts[^1].AppliedDelta==0,"cap3_zero_delta_receipt_preserved");
 n=Clone(store.State);Accept(n,true);BusinessStore.Validate(n);Check(Qi(n).Current==2&&Qi(n).Receipts[^1].RequestedDelta==-1,"1056_source_cost1_not_free_same_accept_proposal");Commit(store,n);
 n=Clone(store.State);Reject(()=>Hit(n,1,332),"lieyang_early_stale_or_duplicate","lieyang333_early_rejected");Check(Json(n)==Json(store.State),"early_schedule_failure_no_resource_or_rng_change");
 n=Clone(store.State);var first=Hit(n);Commit(store,n);
 n=Clone(store.State);Reject(()=>Hit(n,2,598),"lieyang_early_stale_or_duplicate","lieyang599_second_early_rejected");Check(Json(n)==Json(store.State),"second_early_no_trace_rng_or_cost_change");
 n=Clone(store.State);Reject(()=>MobileTumoDemoPolicy.StageEnd(n,id,Last(n).Sequence,Last(n).AcceptedMs+1000,false,"complete"),"blade_root_completion_requires_impact_plan","one_nonlethal_lieyang_cannot_resolve");
 n=Clone(store.State);var second=Hit(n,2);Commit(store,n);
 Check(first.Trace.SourceSkillId==1056&&second.Trace.SourceSkillId==1069&&second.Trace.SeedBefore==first.Trace.SeedAfter&&second.Trace.PhysicalAttack!.ExternalSeedBefore==first.Trace.PhysicalAttack!.ExternalSeedAfter,"two_real_source_ordinals_continuous_rng");
 Check(Qi(store.State).Current==2&&Last(store.State).LieyangTwo!.Impacts.Length==2,"no_slow_proc1201_or_second_cost");n=Clone(store.State);End(n);Commit(store,n);
 // Early cancellation keeps activation/current; accepted1056 cost is never refunded.
 n=Clone(store.State);Accept(n,true);Commit(store,n);n=Clone(store.State);End(n,true);Commit(store,n);Check(Qi(store.State).Current==1,"cancel_after1056_accept_no_refund");
 n=Clone(store.State);Accept(n,true);Commit(store,n);n=Clone(store.State);End(n,true);Commit(store,n);Check(Qi(store.State).Current==0,"second_cost_reaches_zero");
 n=Clone(store.State);var untouched=Json(n);Reject(()=>Accept(n,true),"aggregated_qi_insufficient","zero_qi_reject_before_accept_commit");Check(Json(n)==untouched,"insufficient_no_partial_qi_mp_cd_cast_changes");
 n=Clone(store.State);Accept(n);Commit(store,n);n=Clone(store.State);End(n,true);Commit(store,n);Check(Qi(store.State).Current==0,"preprimary_cancel_has_no_gain");
 Check(MobileTumoDemoPolicy.ReadyAt(store.State,id,legacy)==MobileTumoDemoPolicy.ReadyAt(store.State,id,v2),"legacy_lookup_cannot_bypass_v2_cooldown");
 n=Clone(store.State);Reject(()=>MobileTumoDemoPolicy.StageAccept(n,id,1,new('C',64),new('D',64),900,Now(n),n.MobileMetricRecords[id].Resources.Mp,n.MobileMetricRecords[id].Resources.MaxMp,7,legacy,Session,28732),"blade_action_cast_definition","old_definition_not_current_public_admission");
 WholeEqual(store,normal,"final_live_and_disk_exact");
}
byte[] coldBytes=File.ReadAllBytes(Path.Combine(normal,"business-world.json"));
using(var cold=Open(normal)){Check(Qi(cold.State).Current==0,"cold_zero_not_reset_initial1");Check(File.ReadAllBytes(Path.Combine(normal,"business-world.json")).SequenceEqual(coldBytes),"cold_read_only_no_rewrite");}

// Fresh initial1056: Activate1 and debit1 are one actual durable acceptance.
string firstLieyang=Seed("private-first-lieyang");
using(var b=Open(firstLieyang)){var n=Clone(b.State);Accept(n,true);Commit(b,n);Check(Qi(b.State) is{Current:0,Revision:1,Receipts.Length:1},"first1056_atomic_activation_and_cost");}
using(var b=Open(firstLieyang))Check(Qi(b.State).Current==0,"first1056_cold_pending_no_regrant");

// Actual deterministic owner stream is advanced normally until a legal miss,
// never changed/seeded to manufacture an outcome. Both hit and miss use StageImpact.
string missDir=Seed("private-legal-miss");
using(var b=Open(missDir))
{
 bool found=false;int attempts=0;
 while(!found&&attempts++<80)
 {
  var n=Clone(b.State);Accept(n);Commit(b,n);n=Clone(b.State);long before=Qi(n).Revision;var impact=Hit(n);Commit(b,n);
  if(!impact.Trace.HitDraw.Passed)
  {
   found=true;Check(impact.Trace.Damage==0&&Qi(b.State).Revision==before+1&&Qi(b.State).Receipts[^1].Parent.Outcome==AggregatedQiPrimaryOutcome.Miss,"legal_miss_commits_one_qi_event_not_damage_gated");
   Check(Qi(b.State).Receipts[^1].RequestedDelta==1,"legal_miss_requests_source_plus1_at_cap_or_below");
  }
  n=Clone(b.State);End(n);Commit(b,n);
 }
 Check(found,"unchanged_real_rng_stream_exercised_legal_miss");
}
// The real whole-state stale check still guards resource dictionary publication.
string staleDir=Seed("private-fingerprint-stale");
using(var b=Open(staleDir))
{
 var n=Clone(b.State);Accept(n,true);byte[] disk=File.ReadAllBytes(Path.Combine(staleDir,"business-world.json"));bool published=false;
 b.BeforeReplace=()=>b.State.AdventurePlayers[Id(b.State)].Revision++;
 Reject(()=>b.CommitMobileTumoCastProposal(n,()=>{published=true;Publish(b,n);},()=>{}),"whole_proposal_stale_before_replace","whole_fingerprint_includes_external_owner_change");
 Check(!published&&b.State.MobileAggregatedQi is null&&!b.WholeTransitionUnpublished&&!b.HasPreparedWholeHold,"stale_external_owner_never_publishes_qi_and_releases_hold");
 Check(File.ReadAllBytes(Path.Combine(staleDir,"business-world.json")).SequenceEqual(disk)&&Directory.GetFiles(staleDir,"*.tmp").Length==0,"stale_owner_disk_unchanged_temporary_removed");
}
using(var b=Open(staleDir))Check(b.State.MobileAggregatedQi is null,"stale_owner_cold_no_activation");

// Actual production BeforeReplace / AfterWholeTransitionReplace failures.
foreach(bool gain in new[]{false,true})foreach(string fault in new[]{"before","after","context","context-after"})
{
 string d=Seed("private-fault-"+(gain?"gain":"accept")+"-"+fault);string beforeSemantic;byte[] beforeDisk;bool published=false;
 using(var b=Open(d))
 {
  if(gain){var a=Clone(b.State);Accept(a);Commit(b,a);}
  beforeSemantic=Json(b.State);beforeDisk=File.ReadAllBytes(Path.Combine(d,"business-world.json"));var n=Clone(b.State);if(gain)Hit(n);else Accept(n,true);
  bool post=fault is "after" or "context-after";int calls=0;Action validation=()=>{calls++;if(fault=="context"&&calls>=2||fault=="context-after"&&calls>=3)throw new InvalidOperationException("test_context_stale");};
  if(fault=="before")b.BeforeReplace=()=>throw new InvalidOperationException("test_before_replace");
  if(fault=="after")b.AfterWholeTransitionReplace=()=>throw new InvalidOperationException("test_after_replace");
  Reject(()=>b.CommitMobileTumoCastProposal(n,()=>{published=true;Publish(b,n);},validation),post?"mobile_tumo_cast_cold_reload_required":fault=="before"?"test_before_replace":"test_context_stale","whole_"+gain+"_"+fault+"_failure_code");
  Check(!published&&Json(b.State)==beforeSemantic,"whole_"+gain+"_"+fault+"_no_live_publication");
  if(post)
  {
   Check(b.WholeTransitionUnpublished&&b.WholeTransitionReplacementAttempted,"postreplace_latches_uncertain_recovery_"+gain);
   Check(Json(JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(d,"business-world.json")),BusinessStore.Json)!)==Json(n),"postreplace_disk_contains_whole_proposal_"+gain);
   Reject(b.Save,"whole_proposal_unpublished_snapshot_write_forbidden","stale_save_cannot_overwrite_committed_qi_"+gain);
  }
  else Check(!b.WholeTransitionUnpublished&&!b.HasPreparedWholeHold&&File.ReadAllBytes(Path.Combine(d,"business-world.json")).SequenceEqual(beforeDisk),"prereplace_exact_disk_and_hold_rollback_"+gain);
 }
 Check(Directory.GetFiles(d,"*.tmp").Length==0,"all_temporary_proposals_cleaned_"+gain+"_"+fault);
 using(var cold=Open(d))Check(fault is "after" or "context-after"?(gain?Qi(cold.State).Current==2:Qi(cold.State).Current==0):Json(cold.State)==beforeSemantic,"fault_cold_actual_durable_outcome_"+gain+"_"+fault);
}

// Schema and cross-journal corruption are rejected before cold writes.
var final=JsonSerializer.Deserialize<OnlineState>(coldBytes,BusinessStore.Json)!;
foreach(string mutation in new[]{"missing-owner","missing-current","missing-zero-revision","bad-policy","missing-stamp","deleted-receipt","wrong-parent","false-initial"})
{
 var node=JsonNode.Parse(coldBytes)!;string id=Id(final).ToString();var qi=node["MobileAggregatedQi"]![id]!;var cs=node["MobileTumoCasts"]![id]!["Casts"]!.AsArray();var cast=cs.First(c=>c!["DefinitionId"]!.GetValue<string>()==AggregatedQiReducer.YangyanDefinition)!;
 switch(mutation)
 {
  case "missing-owner":node.AsObject().Remove("MobileAggregatedQi");break;
  case "missing-current":qi.AsObject().Remove("Current");break;
  case "missing-zero-revision":qi["Receipts"]![0]!.AsObject().Remove("RevisionBefore");break;
  case "bad-policy":qi["PolicyId"]="wrong";break;
  case "missing-stamp":cast.AsObject().Remove("AggregatedQi");break;
  case "deleted-receipt":qi["Receipts"]!.AsArray().RemoveAt(0);break;
  case "wrong-parent":qi["Receipts"]![0]!["Parent"]!["TargetCreation"]=8;break;
  case "false-initial":qi["Current"]=1;break;
 }
 string d=Path.Combine(output,"private-tamper-"+mutation);Directory.CreateDirectory(d);byte[] data=System.Text.Encoding.UTF8.GetBytes(node.ToJsonString());File.WriteAllBytes(Path.Combine(d,"business-world.json"),data);
 string expected=mutation switch{"missing-owner"=>"aggregated_qi_owner_missing_for_cast","missing-current"=>"Current","missing-zero-revision"=>"RevisionBefore","bad-policy"=>"aggregated_qi_owner_shape","missing-stamp"=>"aggregated_qi_cast_binding","deleted-receipt"=>"aggregated_qi_owner_shape","wrong-parent"=>"aggregated_qi_receipt_history","false-initial"=>"aggregated_qi_owner_history",_=>throw new Exception()};
 Reject(()=>{using var invalid=Open(d);},expected,"cold_tamper_rejected_"+mutation);Check(File.ReadAllBytes(Path.Combine(d,"business-world.json")).SequenceEqual(data),"cold_tamper_never_repaired_or_rewritten_"+mutation);
}
Check(File.ReadAllBytes(old).SequenceEqual(oldBytes),"original_private_fixture_never_changed");
File.WriteAllText(Path.Combine(output,"report.json"),JsonSerializer.Serialize(new{status="PASS",checks,names,policyId=AggregatedQiReducer.PolicyId,policySha256=AggregatedQiReducer.PolicySha256,actualStoreWholeReplace=true,ordinaryTcp=false,liveNpcHp=false,publicCatalogChanged=false,privateSaveDirectoriesExcludedFromDelivery=true},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine("FINALPASS AGGREGATED_QI_WHOLE_STORE "+checks);
