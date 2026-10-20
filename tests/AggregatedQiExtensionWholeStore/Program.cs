using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using C=Jianxia2.Shared.MobileAggregatedQiExtensionContract;
if(args.Length!=4)throw new ArgumentException("checkout private-old22-world private-old23-world fresh-evidence-dir");
string checkout=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[3]);if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
int count=0;var labels=new List<string>();string Json<T>(T x)=>JsonSerializer.Serialize(x,BusinessStore.Json);T Clone<T>(T x)=>JsonSerializer.Deserialize<T>(Json(x),BusinessStore.Json)!;
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
void Check(bool pass,string label){if(!pass)throw new InvalidDataException("TEST "+label);count++;labels.Add(label);Console.WriteLine("PASS QI_EXTENSION_STORE "+label);}
void Reject(Action f,string expected,string label){try{f();throw new Exception("not rejected "+label);}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or JsonException){Check(e.Message.Contains(expected,StringComparison.Ordinal),label+" exact="+expected);}}
var navs=new Dictionary<uint,MetricNavigation>();foreach(uint id in new uint[]{25,8}){var map=MobileMapDefinition.Resolve(id,true);navs[id]=MetricNavigation.Load(Path.Combine(checkout,map.NavigationRelativePath),map);}
BusinessStore Open(string dir)=>new(dir,WantedLifecycleWorlds.Default.Append(105).ToHashSet(),portalNavigations:navs,bladeRootEnduranceEnabled:true);
uint Id(OnlineState s)=>s.MobileTumoCasts!.Single(x=>x.Value.Casts.Count>0).Key;StoredMobileTumoCast Last(OnlineState s)=>s.MobileTumoCasts![Id(s)].Casts[^1];StoredAggregatedQiExtensionOwner Qi(OnlineState s)=>s.MobileAggregatedQiExtensions![Id(s)];
long Now(OnlineState s)=>Math.Max(Last(s).AcceptedMs,Last(s).EndedMs)+5000;
const string Session="ABCDEF0123456789ABCDEF0123456789";
StoredMobileTumoCast Accept(OnlineState s,string definition,bool published=true,long? now=null){uint id=Id(s);long sequence=s.MobileTumoCasts![id].NextSequence;var m=s.MobileMetricRecords[id];return MobileTumoDemoPolicy.StageAccept(s,id,s.AdventurePlayers[id].CharacterGeneration,Hash(Encoding.ASCII.GetBytes("extension-cast-"+sequence)),new('B',64),checked((uint)sequence+500),now??Now(s),m.Resources.Mp,m.Resources.MaxMp,77,MobileAggregatedQiExtensionDefinitions.Find(s,definition)!,Session,28732,aggregatedQiMovementSession:Session,aggregatedQiPublicationComplete:published);}
StoredMobileBladeRootImpact Hit(OnlineState s,long elapsed=866){var c=Last(s);uint id=Id(s);return MobileJingangRootPolicy.Is(c)?MobileBladeRootCombatPolicy.StageJingangCleanupImpact(s,id,s.AdventurePlayers[id].CharacterGeneration,c.Sequence,c.AcceptedMs+elapsed,200,Session,77,1,1440,28732,elapsed):MobileBladeRootCombatPolicy.StageImpact(s,id,s.AdventurePlayers[id].CharacterGeneration,c.Sequence,c.AcceptedMs+133,100,Session,77,1,1440,28732);}
void End(OnlineState s,bool cancel=false){var c=Last(s);MobileTumoDemoPolicy.StageEnd(s,Id(s),c.Sequence,c.AcceptedMs+1000,cancel,cancel?"test_cancel":"root_combat_complete");}
void Publish(BusinessStore b,OnlineState n){uint id=Id(n);b.State.AdventurePlayers[id].Revision=n.AdventurePlayers[id].Revision;b.State.Gameplay.Actors[id].Revision=n.Gameplay.Actors[id].Revision;b.State.MobileMetricRecords[id]=n.MobileMetricRecords[id];b.State.MobileTumoCasts=n.MobileTumoCasts;b.State.MobileBladeRootCombats=n.MobileBladeRootCombats;b.State.MobileDachengPassives=n.MobileDachengPassives;b.State.MobileAggregatedQi=n.MobileAggregatedQi;b.State.MobileAggregatedQiExtensions=n.MobileAggregatedQiExtensions;}
void Commit(BusinessStore b,OnlineState n){var p=b.State.AdventurePlayers[Id(n)];long r=p.Revision;b.CommitMobileTumoCastProposal(n,()=>Publish(b,n),()=>{if(!ReferenceEquals(p,b.State.AdventurePlayers[Id(n)])||p.Revision!=r)throw new InvalidOperationException("test_stale_owner");});}
MobileJingangRootPolicy.ValidateSourceContract();Check(C.JingangValueSha256==MobileJingangRootPolicy.ValueHash,"typed_provider_and_explicit_value_hashes_exact");
Check(MobileBladeRootCombatContract.ActionCatalogVersion==28&&BladeRootCombatDefinitions.All.Count==22&&BladeRootCombatDefinitions.Catalog23All.Count==20,"common28_new22_exact_old23_twenty");
Check(MobileBladeRootCombatContract.IsCatalogShapeValid(BladeRootCombatDefinitions.All)&&MobileBladeRootEnduranceContract.IsCatalogShapeValid(BladeRootEnduranceDefinitions.All),"both_current_catalog_shapes");
Check(MobileBladeRootCombatPolicy.Hash=="33d1393d5471bcc119569c7bb9caac0552b71c921a3eba9a3e546c653edf61f9"&&MobileBladeRootCombatPolicy.EnduranceHash=="00ce7a640820db434bd09332f1230f08bb7cf5e86a09aa69cfe3daab1ee52105","world48_50_exact_history_hash");
foreach(var d in BladeRootCombatDefinitions.Catalog23All)Check(BladeRootCombatDefinitions.Find(d.DefinitionId)==d,"old23_definition_exact_"+d.SourceSkillId);
foreach(var d in BladeRootEnduranceDefinitions.Catalog23All)Check(BladeRootEnduranceDefinitions.Find(d.DefinitionId)==d,"old23_endurance_exact_"+d.SourceSkillId);
Check(MobileBladeObserverContract.IsDefinitionValid(C.Jingang())&&MobileBladeObserverContract.RequiresCompleteCapability(C.Jingang()),"jingang_observer_typed_admission");
Check(C.Jingang().AggregatedQiCost is{Amount:2}&&C.Jingang().ManaCost==0&&C.Jingang().ChannelMilliseconds==266&&C.Jingang().CastMilliseconds==600&&C.JingangCleanupMilliseconds==866,"source_cost2_cleanup866_not_cast266");
var saves=new List<(string Path,byte[] Bytes)>();
foreach(var (source,label) in new[]{(args[1],"old22-no-qi"),(args[2],"old23-with-qi")})
{
 var bytes=File.ReadAllBytes(source);saves.Add((source,bytes));string dir=Path.Combine(output,label);Directory.CreateDirectory(dir);File.WriteAllBytes(Path.Combine(dir,"business-world.json"),bytes);
 using(var b=Open(dir))
 {
  var id=Id(b.State);string oldLegacy=Json(b.State.MobileAggregatedQi);string[] prefix=b.State.MobileTumoCasts![id].Casts.Select(Json).ToArray();var historical=b.State.MobileTumoCasts[id].Casts.Last(c=>c.SourceSkillId==2374);
  int opening=b.State.MobileAggregatedQi?.GetValueOrDefault(id)?.Current??1;long revision=b.State.MobileAggregatedQi?.GetValueOrDefault(id)?.Revision??0;
  Check(b.State.MobileAggregatedQiExtensions is null&&File.ReadAllBytes(Path.Combine(dir,"business-world.json")).SequenceEqual(bytes),label+"_cold_no_upgrade_or_write");
  var original=Json(b.State);var n=Clone(b.State);
  Reject(()=>Accept(n,C.MeihuaDefinitionId,false),"aggregated_qi_extension_publication_incomplete",label+"_incomplete_publication_no_upgrade");Check(Json(n)==original,label+"_incomplete_no_mutation");
  if(opening<2){n=Clone(b.State);Reject(()=>Accept(n,C.JingangDefinitionId),"aggregated_qi_insufficient",label+"_cost2_insufficient");Check(Json(n)==original,label+"_insufficient_no_upgrade_MP_CD_rng");}
  n=Clone(b.State);int mp=n.MobileMetricRecords[id].Resources.Mp;int? gas=n.MobileTumoCasts![id].Gas;var accepted=Accept(n,C.MeihuaDefinitionId);BusinessStore.Validate(n);
  Check(Qi(n).OpeningCurrent==opening&&Qi(n).OpeningRevision==revision&&Qi(n).Current==opening&&Qi(n).Revision==revision&&Qi(n).Receipts.Length==0,label+"_upgrade_exact_balance_no_reset");
  Check((Qi(n).Upgrade.Legacy is null)==(b.State.MobileAggregatedQi is null)&&Qi(n).Upgrade.FirstSequence==accepted.Sequence,label+"_explicit_legacy_anchor_first_accept");
  Check(n.MobileMetricRecords[id].Resources.Mp==mp-1&&n.MobileTumoCasts![id].Gas==gas&&n.MobileTumoCasts![id].MeihuaValuePolicyId==MobileMeihuaRootContract.ValuePolicyId,label+"_MP1_Gas_untouched_old_value_policy_exact");
  Commit(b,n);n=Clone(b.State);var pending=Json(n);Reject(()=>Accept(n,C.MeihuaDefinitionId),"mobile_tumo_cast_busy_or_capacity",label+"_pending_blocks_new_upgradecast");Check(Json(n)==pending,label+"_pending_no_mutation");
  n=Clone(b.State);var hit=Hit(n);Commit(b,n);Check(Qi(b.State).Current==Math.Min(3,opening+1)&&Qi(b.State).Revision==revision+1&&Qi(b.State).Receipts[^1].Parent.ParentDefinitionId==C.MeihuaDefinitionId&&Last(b.State).AggregatedQiExtension!.PrimaryGainSourceSkill==2377,label+"_actual2374_trace_samecommit_2377_plus1");
  Check(hit.Trace.SourceSkillId==2374&&Last(b.State).MeihuaSnapshot is not null&&Last(b.State).MagicAttack is null&&Last(b.State).PhysicalAttack is null,label+"_own_five_attributes_no_X30_snapshot");
  n=Clone(b.State);End(n);Commit(b,n);
  if(Qi(b.State).Current<2){n=Clone(b.State);Accept(n,C.MeihuaDefinitionId);Commit(b,n);n=Clone(b.State);Hit(n);Commit(b,n);n=Clone(b.State);End(n);Commit(b,n);}
  n=Clone(b.State);int before=Qi(n).Current;int mp2=n.MobileMetricRecords[id].Resources.Mp;accepted=Accept(n,C.JingangDefinitionId);Commit(b,n);
  Check(Qi(b.State).Current==before-2&&Last(b.State).JingangSnapshot is not null&&Last(b.State).JingangCleanup is null&&Last(b.State).RootImpact is null&&b.State.MobileMetricRecords[id].Resources.Mp==mp2,label+"_2376_accept_atomic_cost2_no_MP_no_damage");
  foreach(long early in new long[]{0,266,865}){n=Clone(b.State);string untouched=Json(n);Reject(()=>Hit(n,early),"jingang_cleanup_early_stale_or_duplicate",label+"_cleanup_reject_early_"+early);Check(Json(n)==untouched,label+"_early_no_HP_RNG_change_"+early);}
  n=Clone(b.State);var ji=Hit(n);Commit(b,n);Check(ji.Trace.SourceSkillId==2376&&ji.Trace.DisplaySkillId==11065&&ji.Trace.Contract==JingangRootCombatArithmetic.Contract&&Last(b.State).JingangCleanup is{SourcePhase:3,Ordinal:1,ElapsedFromAcceptanceMs:866},label+"_cleanup866_own_source_actual_trace");
  n=Clone(b.State);Reject(()=>Hit(n),"jingang_cleanup_early_stale_or_duplicate",label+"_cleanup_duplicate_rejected");
  n=Clone(b.State);End(n);Commit(b,n);
  Check(Json(b.State.MobileAggregatedQi)==oldLegacy&&b.State.MobileTumoCasts[id].Casts.Take(prefix.Length).Select(Json).SequenceEqual(prefix),label+"_all_old_cast_and_v3_owner_prefix_immutable");
  var newMei=MobileAggregatedQiExtensionDefinitions.Find(b.State,C.MeihuaDefinitionId)!;var oldMei=BladeRootEnduranceDefinitions.Find(MobileMeihuaRootContract.DefinitionId)!;
  Check(MobileTumoDemoPolicy.ReadyAt(b.State,id,newMei)==MobileTumoDemoPolicy.ReadyAt(b.State,id,oldMei),label+"_crossversion_family_CD_same_max");
  n=Clone(b.State);string beforeReplay=Json(n);var replay=MobileTumoDemoPolicy.StageAccept(n,id,b.State.AdventurePlayers[id].CharacterGeneration,historical.OperationId,historical.RequestHash,historical.Serial,0,0,0,historical.TargetCreation,oldMei,historical.TargetSessionEpoch,historical.TargetUid);
  Check(replay.OperationId==historical.OperationId&&Json(n)==beforeReplay&&MobileAggregatedQiStorePolicy.View(n,id).Current==Qi(n).Current,label+"_old_operation_replay_no_legacy_balance_overwrite");
  n=Clone(b.State);Reject(()=>MobileTumoDemoPolicy.StageAccept(n,id,b.State.AdventurePlayers[id].CharacterGeneration,new('C',64),new('D',64),999,Now(n),n.MobileMetricRecords[id].Resources.Mp,n.MobileMetricRecords[id].Resources.MaxMp,77,oldMei,Session,28732),"blade_action_cast_definition",label+"_old_family_new_accept_denied");
 }
 byte[] cold=File.ReadAllBytes(Path.Combine(dir,"business-world.json"));using(var b=Open(dir)){Check(b.State.MobileAggregatedQiExtensions is not null&&File.ReadAllBytes(Path.Combine(dir,"business-world.json")).SequenceEqual(cold),label+"_cold_suffix_replayed_without_write");}
 foreach(string mutation in new[]{"bad-policy","anchor-balance","missing-accepted-revision","missing-owner","wrong-source","foreign-v3-stamp","cleanup265","foreign-snapshot"})
 {
  var node=JsonNode.Parse(cold)!;string id=node["MobileAggregatedQiExtensions"]!.AsObject().Single().Key;var owner=node["MobileAggregatedQiExtensions"]![id]!;var casts=node["MobileTumoCasts"]![id]!["Casts"]!.AsArray();var mei=casts.First(x=>x!["DefinitionId"]!.GetValue<string>()==C.MeihuaDefinitionId)!;var ji=casts.First(x=>x!["DefinitionId"]!.GetValue<string>()==C.JingangDefinitionId)!;
  switch(mutation){case "bad-policy":owner["PolicyId"]="wrong";break;case "anchor-balance":owner["OpeningCurrent"]=7;break;case "missing-accepted-revision":mei["AggregatedQiExtension"]!.AsObject().Remove("AcceptedPlayerRevisionBefore");break;case "missing-owner":node.AsObject().Remove("MobileAggregatedQiExtensions");break;case "wrong-source":mei["AggregatedQiExtension"]!["PrimaryGainSourceSkill"]=2481;break;case "foreign-v3-stamp":mei["AggregatedQi"]=JsonNode.Parse(Json(new StoredAggregatedQiCast(1,AggregatedQiReducer.PolicyId,AggregatedQiReducer.PolicySha256,Session,1,null)));break;case "cleanup265":ji["JingangCleanup"]!["ElapsedFromAcceptanceMs"]=265;break;case "foreign-snapshot":mei["JingangSnapshot"]=ji["JingangSnapshot"]!.DeepClone();break;}
  string bad=Path.Combine(output,label+"-tamper-"+mutation);Directory.CreateDirectory(bad);byte[] badBytes=JsonSerializer.SerializeToUtf8Bytes(node,new JsonSerializerOptions{WriteIndented=true});File.WriteAllBytes(Path.Combine(bad,"business-world.json"),badBytes);
  bool rejected=false;try{using var b=Open(bad);}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or JsonException){rejected=true;Console.WriteLine("EXPECTED_COLD_REJECT "+mutation+" "+e.Message);}
  Check(rejected,label+"_actual_constructor_reject_"+mutation);Check(File.ReadAllBytes(Path.Combine(bad,"business-world.json")).SequenceEqual(badBytes)&&File.ReadAllBytes(Path.Combine(dir,"business-world.json")).SequenceEqual(cold),label+"_tamper_bytes_not_rewritten_"+mutation);
 }
}
// Genuine whole-store replacement hooks. These are component fault injection,
// not positive TCP state substitution. Failed pre-replace bytes never migrate;
// post-replace outcome is recovered only by cold load, never stale publication.
foreach(bool gain in new[]{false,true})foreach(bool post in new[]{false,true})
{
 string dir=Path.Combine(output,"fault-"+(gain?"gain":"cost2")+"-"+(post?"after":"before"));Directory.CreateDirectory(dir);File.WriteAllBytes(Path.Combine(dir,"business-world.json"),File.ReadAllBytes(args[1]));
 string expected="",before="";byte[] disk=[];
 using(var b=Open(dir))
 {
  var n=Clone(b.State);Accept(n,C.MeihuaDefinitionId);Commit(b,n);
  if(!gain){n=Clone(b.State);Hit(n);Commit(b,n);n=Clone(b.State);End(n);Commit(b,n);}
  before=Json(b.State);disk=File.ReadAllBytes(Path.Combine(dir,"business-world.json"));n=Clone(b.State);if(gain)Hit(n);else Accept(n,C.JingangDefinitionId);expected=Json(n);bool published=false;
  if(post)b.AfterWholeTransitionReplace=()=>throw new InvalidOperationException("TEST_after_replace");else b.BeforeReplace=()=>throw new InvalidOperationException("TEST_before_replace");
  Reject(()=>b.CommitMobileTumoCastProposal(n,()=>{published=true;Publish(b,n);},()=>{}),post?"mobile_tumo_cast_cold_reload_required":"TEST_before_replace","fault_exact_outcome_"+gain+"_"+post);
  Check(!published&&Json(b.State)==before,"fault_no_live_suffix_or_HP_publication_"+gain+"_"+post);
  if(post){Check(b.WholeTransitionUnpublished&&b.WholeTransitionReplacementAttempted,"postreplace_recovery_latched_"+gain);Reject(b.Save,"whole_proposal_unpublished_snapshot_write_forbidden","stale_save_cannot_erase_cost_or_gain_"+gain);}
  else Check(!b.WholeTransitionUnpublished&&!b.HasPreparedWholeHold&&File.ReadAllBytes(Path.Combine(dir,"business-world.json")).SequenceEqual(disk),"prereplace_all_bytes_unchanged_"+gain);
 }
 using(var cold=Open(dir))Check(Json(cold.State)==(post?expected:before),"fault_cold_exact_durable_outcome_"+gain+"_"+post);
 Check(Directory.GetFiles(dir,"*.tmp").Length==0,"fault_temporary_files_cleaned_"+gain+"_"+post);
}
// Removing a real old v3 owner cannot turn its surviving casts into Opening1.
{
 string dir=Path.Combine(output,"missing-legacy-owner");Directory.CreateDirectory(dir);var node=JsonNode.Parse(File.ReadAllBytes(args[2]))!;node.AsObject().Remove("MobileAggregatedQi");byte[] bad=JsonSerializer.SerializeToUtf8Bytes(node);File.WriteAllBytes(Path.Combine(dir,"business-world.json"),bad);
 bool rejected=false;try{using var b=Open(dir);}catch(InvalidDataException){rejected=true;}
 Check(rejected&&File.ReadAllBytes(Path.Combine(dir,"business-world.json")).SequenceEqual(bad),"actual_old_v3_cast_without_owner_constructor_reject_no_initial1");
}
foreach(var s in saves)Check(File.ReadAllBytes(s.Path).SequenceEqual(s.Bytes),"original_private_save_never_written_"+Hash(s.Bytes));
File.WriteAllText(Path.Combine(output,"summary.json"),Json(new{checks=count,labels,Scope="component whole-store; explicit test timestamps, not TCP; original private cloud fixtures read-only"}));Console.WriteLine("AGGREGATED_QI_EXTENSION_WHOLE_STORE_PASS "+count);
