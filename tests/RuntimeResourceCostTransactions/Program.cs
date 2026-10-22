using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using Jianxia2.MobileMetric;
if(args.Length!=4)throw new ArgumentException("actual-tcp-before actual-tcp-pending source-root fresh-output");
int checks=0;void Check(bool ok,string why){if(!ok)throw new Exception(why);checks++;Console.WriteLine("PASS "+why);}
void Reject(Action action,string why){try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException){Check(true,why);return;}throw new Exception("accepted "+why);}
OnlineState Read(string path)=>JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(path),BusinessStore.Json)!;
OnlineState Clone(OnlineState state)=>JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json),BusinessStore.Json)!;
var originalFixtureBytes=new[]{File.ReadAllBytes(args[0]),File.ReadAllBytes(args[1])};
var before=Read(args[0]);var pending=Read(args[1]);string root=Path.GetFullPath(args[2]),output=Path.GetFullPath(args[3]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
BusinessStore.Validate(before);BusinessStore.Validate(pending);uint id=pending.MobileTumoCasts!.Single().Key;var accepted=pending.MobileTumoCasts![id].Casts.Last();var d=MobileTumoDemoPolicy.DefinitionFor(pending,accepted);var cost=ConfiguredSkillResourceCost.Require(d);
Check(cost.Kind is "gas" or "aggregated_qi"&&accepted.Status=="pending"&&accepted.RootImpact is null,"actual source-backed paid non-MP pre-impact fixture");
Check(pending.MobileTumoCasts[id].Casts.Count==before.MobileTumoCasts![id].Casts.Count+1&&before.MobileTumoCasts[id].Casts.All(c=>c.Status!="pending"),"actual before-to-accept transaction delta");
Check(accepted.MpBefore==accepted.MpAfter&&d.ManaCost==0&&accepted.Requirement!.Amount==cost.Amount,"cost not zero-MP alias");
var nav=MetricNavigation.Load(Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),MobileMapDefinition.Resolve(25,true));
var west=MetricNavigation.Load(Path.Combine(root,"server-business/Online/CombatTestMap/Resources/quanzhou-west-navigation.json.gz"),MobileMapDefinition.Resolve(8,true));
string file=Path.Combine(output,"business-world.json");File.WriteAllBytes(file,JsonSerializer.SerializeToUtf8Bytes(before,BusinessStore.Json));
using var store=new BusinessStore(output,permittedWorlds:Jianxia2.BusinessHost.WantedQuest.WantedLifecycleWorlds.Default.Append(105).ToHashSet(),portalNavigations:new Dictionary<uint,MetricNavigation>{{25,nav},{8,west}},bladeRootEnduranceEnabled:true);
var live=store.State;var heldGas=live.MobileTumoCasts![id];var heldQi=live.MobileAggregatedQiRecovery?.GetValueOrDefault(id);var heldMetric=live.MobileMetricRecords[id];var heldPlayer=live.AdventurePlayers[id];
void ValidateOwner(){if(!ReferenceEquals(heldGas,live.MobileTumoCasts![id])||!ReferenceEquals(heldQi,live.MobileAggregatedQiRecovery?.GetValueOrDefault(id))||!ReferenceEquals(heldMetric,live.MobileMetricRecords[id])||!ReferenceEquals(heldPlayer,live.AdventurePlayers[id]))throw new InvalidOperationException("test owner CAS changed");}
byte[] diskBefore=File.ReadAllBytes(file);string memoryBefore=JsonSerializer.Serialize(live,BusinessStore.Json);bool published=false;
store.BeforeReplace=()=>throw new IOException("definite pre-replacement fault");bool failed=false;
try{store.CommitMobileTumoCastProposal(Clone(pending),()=>published=true,ValidateOwner);}catch(IOException){failed=true;}
Check(failed&&!published&&!store.WholeTransitionUnpublished&&diskBefore.SequenceEqual(File.ReadAllBytes(file))&&memoryBefore==JsonSerializer.Serialize(live,BusinessStore.Json),"durable failure leaves cost all owners and live MP unchanged");store.BeforeReplace=null;
Reject(()=>store.CommitMobileTumoCastProposal(Clone(pending),()=>published=true,()=>throw new InvalidOperationException("stale owner CAS")),"stale owner CAS refuses durable publication");
Check(!published&&diskBefore.SequenceEqual(File.ReadAllBytes(file))&&memoryBefore==JsonSerializer.Serialize(live,BusinessStore.Json),"CAS failure no partial gas Qi MP or ledger mutation");
var proposal=Clone(pending);
store.CommitMobileTumoCastProposal(proposal,()=>
{
 published=true;live.AdventurePlayers=proposal.AdventurePlayers;live.Gameplay=proposal.Gameplay;live.MobileMetricRecords=proposal.MobileMetricRecords;live.MobileTumoCasts=proposal.MobileTumoCasts;live.MobileTumoWeapons=proposal.MobileTumoWeapons;live.MobileBladeRootCombats=proposal.MobileBladeRootCombats;live.MobileDachengPassives=proposal.MobileDachengPassives;live.MobileAggregatedQi=proposal.MobileAggregatedQi;live.MobileAggregatedQiExtensions=proposal.MobileAggregatedQiExtensions;live.MobileAggregatedQiRecovery=proposal.MobileAggregatedQiRecovery;
},ValidateOwner);
Check(published&&live.MobileMetricRecords[id].Resources.Mp==before.MobileMetricRecords[id].Resources.Mp,"durable whole cost owner publication without any MP debit");
var cold=Read(file);BusinessStore.Validate(cold);Check(JsonSerializer.Serialize(cold.MobileTumoCasts,BusinessStore.Json)==JsonSerializer.Serialize(pending.MobileTumoCasts,BusinessStore.Json)&&JsonSerializer.Serialize(cold.MobileAggregatedQiRecovery,BusinessStore.Json)==JsonSerializer.Serialize(pending.MobileAggregatedQiRecovery,BusinessStore.Json),"cold exact paid receipt and owner math preserved");
string coldBefore=JsonSerializer.Serialize(cold,BusinessStore.Json);
var replay=MobileTumoDemoPolicy.StageAccept(cold,id,cold.AdventurePlayers[id].CharacterGeneration,accepted.OperationId,accepted.RequestHash,accepted.Serial,accepted.AcceptedMs,accepted.MpBefore,accepted.MaxMp,accepted.TargetCreation,d,accepted.TargetSessionEpoch,accepted.TargetUid,accepted.TargetDefense);
Check(replay==cold.MobileTumoCasts![id].Casts.Last()&&coldBefore==JsonSerializer.Serialize(cold,BusinessStore.Json),"same operation replay no second debit");
Reject(()=>MobileTumoDemoPolicy.StageAccept(cold,id,cold.AdventurePlayers[id].CharacterGeneration,accepted.OperationId,new('a',64),accepted.Serial,accepted.AcceptedMs,accepted.MpBefore,accepted.MaxMp,accepted.TargetCreation,d,accepted.TargetSessionEpoch,accepted.TargetUid,accepted.TargetDefense),"same operation conflicting request refuses replay");
// Store-only boundary trace, starting from unmodified real TCP before state.
// Spend exclusively through current exact StageAccept and cancellation APIs;
// never assign a positive gas/Qi balance, edit RNG, or claim these are TCP casts.
var boundary=Clone(before);int boundarySequence=0;
string Hash(string value)=>Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(value)));
StoredMobileTumoCast StageBoundary(OnlineState state,MobileBladeActionDefinition def)
{
 int n=++boundarySequence;var metric=state.MobileMetricRecords[id];
 var receipt=MobileTumoDemoPolicy.StageAccept(state,id,state.AdventurePlayers[id].CharacterGeneration,Hash("resource-boundary-op-"+n),Hash("resource-boundary-request-"+n),checked(accepted.Serial+(uint)n),checked(accepted.AcceptedMs+n*100000L),metric.Resources.Mp,metric.Resources.MaxMp,accepted.TargetCreation,def,accepted.TargetSessionEpoch,accepted.TargetUid,def.SourceSkillId==41?accepted.TargetDefense:null,aggregatedQiMovementSession:accepted.AggregatedQiRecovery?.MovementSession,aggregatedQiPublicationComplete:true);
 return MobileLieyangSlowStorePolicy.StageAccepted(state,id,receipt,accepted.LieyangSlowPlan?.ChaseEnabledAtAcceptance??false);
}
void SpendCancelled(MobileBladeActionDefinition def)
{
 var receipt=StageBoundary(boundary,def);MobileTumoDemoPolicy.StageEnd(boundary,id,receipt.Sequence,receipt.AcceptedMs+1,true,"cost-boundary-store-only-cancel");BusinessStore.Validate(boundary);
}
if(cost.Kind=="gas")
{
 var unit=BladeRootEnduranceDefinitions.All.First(x=>x.Requirement is{CostKind:"gas",Amount:1});
 while(boundary.MobileTumoCasts![id].Gas>d.Requirement!.Amount)SpendCancelled(unit);
 Check(boundary.MobileTumoCasts![id].Gas==cost.Amount,"legal cost-only cancelled prefix reaches exact gas price");
}
else
{
 while(MobileAggregatedQiRecoveryStorePolicy.View(boundary,id).Current>cost.Amount)SpendCancelled(d);
 Check(MobileAggregatedQiRecoveryStorePolicy.View(boundary,id).Current==cost.Amount,"actual supplied Qi reaches exact price through legal cancellation");
}
SpendCancelled(d);
Check((cost.Kind=="gas"?boundary.MobileTumoCasts![id].Gas:MobileAggregatedQiRecoveryStorePolicy.View(boundary,id).Current)==0,"exact balance succeeds once; cancellation does not refund");
Check(!MobileLuohanRootContract.HasResources(d,boundary.MobileMetricRecords[id].Resources.Mp,MobileTumoDemoPolicy.Gas(boundary,id),MobileAggregatedQiRecoveryStorePolicy.View(boundary,id)),"legally exhausted owner fails current resource preflight");
Check(boundary.MobileMetricRecords[id].Resources==before.MobileMetricRecords[id].Resources&&JsonSerializer.Serialize(boundary.MobileBladeRootCombats,BusinessStore.Json)==JsonSerializer.Serialize(before.MobileBladeRootCombats,BusinessStore.Json),"legal paid cancellations leave MP HP and combat RNG unchanged");
string exhausted=JsonSerializer.Serialize(boundary,BusinessStore.Json);
Reject(()=>StageBoundary(Clone(boundary),d),"below-price proposal refuses accepted cost");
Check(exhausted==JsonSerializer.Serialize(boundary,BusinessStore.Json),"discarded insufficient proposal leaves complete live owner unchanged");
foreach(var wrong in new[]{accepted with{GasCost=accepted.GasCost+1},accepted with{Requirement=accepted.Requirement! with{Amount=cost.Amount+1}},accepted with{DefinitionId=accepted.DefinitionId+"x"},accepted with{ConfigurationDigest=new('0',64)},accepted with{MpAfter=accepted.MpAfter-1}})
 {var bad=Clone(pending);var ledger=bad.MobileTumoCasts![id];bad.MobileTumoCasts[id]=ledger with{Casts=[..ledger.Casts.Take(ledger.Casts.Count-1),wrong]};Reject(()=>BusinessStore.Validate(bad),"cold cost or identity receipt tamper rejects");}
if(cost.Kind=="aggregated_qi")
{
 var bad=Clone(pending);var owner=bad.MobileAggregatedQiRecovery![id];var rs=owner.Receipts.ToArray();rs[^1]=rs[^1] with{RequestedDelta=-99};bad.MobileAggregatedQiRecovery[id]=owner with{Receipts=rs};Reject(()=>BusinessStore.Validate(bad),"cold Qi requested amount tamper rejects");
 Check(owner.Receipts.Last().RequestedDelta==-cost.Amount,"Qi owner validates configured debit not old constant");
 foreach(int mutation in Enumerable.Range(0,4))
 {
  bad=Clone(pending);owner=bad.MobileAggregatedQiRecovery![id];rs=owner.Receipts.ToArray();
  if(mutation==0)rs[^1]=rs[^1] with{AppliedDelta=rs[^1].AppliedDelta-1};
  else if(mutation==1)owner=owner with{Current=owner.Current+1};
  else if(mutation==2)owner=owner with{Revision=owner.Revision+1};
  else rs[^1]=rs[^1] with{Parent=rs[^1].Parent with{ParentDefinitionId=rs[^1].Parent.ParentDefinitionId+"x"}};
  bad.MobileAggregatedQiRecovery[id]=owner with{Receipts=rs};Reject(()=>BusinessStore.Validate(bad),"cold Qi applied/current/revision/parent tamper rejects "+mutation);
 }
}
else Check(accepted.GasBefore!.Current-accepted.GasAfter!.Current==cost.Amount&&accepted.GasAfter.Revision==accepted.GasBefore.Revision+1,"gas owner exact amount and revision");
Check(originalFixtureBytes[0].SequenceEqual(File.ReadAllBytes(args[0]))&&originalFixtureBytes[1].SequenceEqual(File.ReadAllBytes(args[1])),"actual source fixture bytes remain unchanged");
Console.WriteLine("FINALPASS RuntimeResourceCostTransactions "+checks+" source="+d.SourceSkillId+" owner="+cost.Kind+" amount="+cost.Amount);
