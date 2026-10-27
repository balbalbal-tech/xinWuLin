using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
string root=Path.GetFullPath(args[0]),task=Path.Combine(root,"new-world-quest1203-host-20261026");
var checks=new List<object>();void Need(bool b,string name){checks.Add(new{name,passed=b});if(!b)throw new Exception(name);}
string base170=Path.Combine(root,"experimental-road170-profile-integration-20261026");
var catalog=NewConfiguredWorldCatalog.Compile(File.ReadAllBytes(Path.Combine(base170,"overlay/config/configured-world/maps.NEW168-170.v1.json")),m=>File.ReadAllBytes(Path.Combine(root,"full-world-asset-materialization-20261026/client/assets/maps",m.ResourceName,"navigation.json.gz")),m=>File.ReadAllBytes(Path.Combine(base170,"overlay/client/assets/maps",m.ResourceName,NewConfiguredRoadProfileRegistry.Require(m.ClientMapId).ArtifactFile)),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest);
var population=NewConfiguredPopulationCatalog.Load(Path.Combine(root,"semantic-integration-20261025/src/config/new-configured-world/population.packed.v1.json"));
var source=NewConfiguredNpcSourceCatalog.Load(Path.Combine(root,"population-task-acceptance-matrix-20261026/runtime-source-v1/npc-readonly-source.v1.json.gz"));
string policy=Path.Combine(root,"new-world-quest-execution-source-20261026/config/quest1201-new-policy.v1.json"),directory=Path.Combine(task,"results/pure-store-"+Guid.NewGuid().ToString("N"));
string registry=Path.Combine(root,"new-world-authoritative-combat-core-20261026/config/monster1087-registry.v1.json");
var save=new NewConfiguredCombatWorldSave(directory,catalog,1,policy,registry,population.IdentitySha256,source.IdentitySha256);
Need(save.Authorize(File.ReadAllText(Path.Combine(directory,NewConfiguredCombatWorldSave.TokenFile)).Trim()),"auth aggregate");
var pos=save.Position;var clock=new ManualClock();using var roster=NewConfiguredPopulationSession.Create(population,1,pos.MapEpoch);
var publisher=roster.Snapshot().Entities.Single(e=>e.Entity.SourceId==13154&&e.Entity.IsNpc);var verifier=roster.Snapshot().Entities.Single(e=>e.Entity.SourceId==13420&&e.Entity.IsNpc);
using var combat=new NewConfiguredCombatSession(save,catalog,population,()=>pos,clock);
using var session=new NewConfiguredQuest1201Session(save,()=>pos,roster.Snapshot,source,clock);
long seq=0;NewConfiguredQuest1201Result? response=null;
NewConfiguredQuest1201Request Req(NewConfiguredEntityState n,bool fence=false){var e=n.Entity;return new(1,++seq,pos.MapEpoch,pos.Revision,pos.ClientMapId,e.EntityId,e.SourceId,e.PrototypeId,n.Generation,NewConfiguredQuest1201Protocol.PolicySha256,1201,fence?response!.Scope!.QuestRevision:-1,fence?response!.Scope!.CheckpointSha256:"");}
NewConfiguredQuest1201Result Inspect(NewConfiguredEntityState n)=>response=session.Handle(NewConfiguredQuest1201Protocol.Inspect,Req(n));
NewConfiguredQuest1201Request Act(NewConfiguredEntityState n,string action)=>Req(n,true) with{Action=action,Capability=response!.Snapshot!.Capability!.OpaqueToken};
void Contact(NewConfiguredEntityState n){session.Invalidate();pos=pos with{X=n.Entity.X,Z=n.Entity.Z,Revision=pos.Revision+1};save.Commit(pos);}
Need(Inspect(publisher).Status=="Rejected","far actual publisher rejected");Contact(publisher);
long storeBefore=save.QuestStore.Read().StoreRevision;Need(Inspect(publisher).Snapshot?.Phase=="NotAccepted","fresh inspect pinned publisher");Need(save.QuestStore.Read().StoreRevision==storeBefore,"stationary inspect no persistence write");
var forged=Req(publisher) with{PrototypeId=13154};Need(session.Handle(63011,forged).Status=="Rejected","spawn cannot stand for prototype");
Inspect(publisher);var accept=Act(publisher,"Accept");Need(session.Handle(63012,accept with{Capability=new string('a',64)}).Status=="Rejected","foreign readonly shape token rejected");Need(session.Handle(63012,accept with{RequestId=++seq}).Status=="Rejected","bad token attempt consumes action lease");
Inspect(publisher);accept=Act(publisher,"Accept");clock.Advance(31);Need(session.Handle(63012,accept).Status=="Rejected","action lease expires monotonic");
Inspect(publisher);accept=Act(publisher,"Accept");response=session.Handle(63012,accept);Need(response.Status=="Committed"&&response.Snapshot?.Phase=="Active"&&response.Snapshot.Experience==0,"accept committed aggregate no reward");Need(session.Handle(63012,accept).Status=="Rejected","accept packet replay denied");
Contact(verifier);Inspect(verifier);var begin=Act(verifier,"BeginTalk");var page=session.Handle(63013,begin);Need(page.Status=="PageIssued"&&page.Page?.SourceGroupId==1201200,"server condition source group page issued");
var ack=Req(verifier,true) with{DeliveryId=page.Page!.DeliveryId,CompletionNonce=new string('A',43)};Need(session.Handle(63014,ack).Status=="Rejected","wrong nonce denied");Need(session.Handle(63015,Req(verifier) with{CancelThroughRequestId=begin.RequestId}).Status=="Cancelled","cancel after bad nonce");Need(session.Handle(63014,Req(verifier,true) with{DeliveryId=page.Page.DeliveryId,CompletionNonce=page.Page.CompletionNonce}).Status=="Rejected","cancel invalidates original actual nonce");
Inspect(verifier);Need(response!.Snapshot!.Phase=="Active","cancellation not condition progress");
begin=Act(verifier,"BeginTalk");page=session.Handle(63013,begin);ack=Req(verifier,true) with{DeliveryId=page.Page!.DeliveryId,CompletionNonce=page.Page.CompletionNonce};response=session.Handle(63014,ack);Need(response.Status=="Committed"&&response.Snapshot?.Phase=="Ready"&&response.Snapshot.ConditionProgress==1&&response.Snapshot.Experience==0,"actual issued lastpage acknowledgement committed ready");Need(session.Handle(63014,ack).Status=="Rejected","ack replay denied");
Inspect(verifier);var submit=Act(verifier,"Submit");response=session.Handle(63012,submit);Need(response.Status=="Committed"&&response.Snapshot?.Phase=="Completed"&&response.Snapshot.Experience==70&&response.Snapshot.Receipt?.ExperienceDelta==70,"submit durable once70");Need(session.Handle(63012,submit).Status=="Rejected","submit replay denied");
var state=save.QuestStore.Read();Need(state.Quest.Receipts.Length==3&&state.Inventory.Count==0&&state.Quest.Experience==70,"single aggregate exactly3 transitions inventory unchanged");
session.Dispose();
var kills=new NewConfiguredQuest1202Session(save,()=>pos,roster.Snapshot,source);long kseq=0;
NewConfiguredQuest1202Action K(string action,string token="")=>new(1,++kseq,pos.MapEpoch,pos.Revision,verifier.Entity.EntityId,verifier.Generation,action,token);
var ki=kills.Handle(K("Inspect"));Need(ki.CapabilityAction=="Accept","1202 cap accept after genuine1201");
var accepted=kills.Handle(K("Accept",ki.Capability));Need(accepted.Phase=="Active"&&accepted.TotalExperience==70,"1202 accept no reward");
var initial=combat.Health();File.WriteAllText(Path.Combine(task,"results/actual-genesis-health.json"),JsonSerializer.Serialize(initial,NewConfiguredWorldContract.Json));Need(initial.Length==7&&initial.Sum(p=>p.Rows.Length)==210,"initial210health7pages");
var projected=combat.ProjectRoster(roster.Snapshot().Entities);File.WriteAllText(Path.Combine(task,"results/actual-genesis-roster.json"),JsonSerializer.Serialize(projected,NewConfiguredWorldContract.Json));Need(projected.Count(e=>e.Entity.IsMonster&&e.Entity.PrototypeId==1087&&e.Alive)==210,"project initial210alive");
var selected=save.Registry.Monsters.Values.Where(m=>catalog.ContainsSegment(1,m.X,m.Z,m.X,m.Z)).Take(3).ToArray();long aseq=0;
foreach(var monster in selected)
{
 kills.Invalidate();pos=pos with{X=monster.X,Z=monster.Z,Revision=pos.Revision+1};save.Commit(pos);
 for(int hit=0;hit<4;hit++)
 {
 var row=combat.Health().SelectMany(p=>p.Rows).Single(r=>r.EntityId==monster.EntityId);
 var result=combat.Attack(new(1,++aseq,pos.MapEpoch,pos.Revision,row.EntityId,row.Generation,row.TargetRevision));Need(result.Code=="Committed","durable attack"+aseq);clock.Advance(1);
 }
 Need(!combat.ProjectRoster(roster.Snapshot().Entities).Single(e=>e.Entity.EntityId==monster.EntityId).Alive,"roster death projects committed HP");
}
Need(save.Aggregate.Read().KillQuest.Count==3&&save.Aggregate.Read().TotalExperience==70,"three committed deaths progress only");
Contact(verifier);ki=kills.Handle(K("Inspect"));Need(ki.CapabilityAction=="Submit","ready gives submit capability");
var submitted=kills.Handle(K("Submit",ki.Capability));Need(submitted.Phase=="Completed"&&submitted.TotalExperience==270&&submitted.RewardReceipt?.ExperienceDelta==200,"durable Submit200 total270");
Need(kills.Handle(K("Submit",ki.Capability)).Code.StartsWith("Rejected"),"Submit token cannot replay");
clock.Advance(31);Need(combat.Tick(),"real aggregate committed respawn");
var reset=combat.ProjectRoster(roster.Snapshot().Entities);Need(selected.All(m=>reset.Single(r=>r.Entity.EntityId==m.EntityId) is{Alive:true,Generation:2}),"respawn projected generation2 not source generation1");
var bad=roster.Snapshot().Entities.ToArray();int index=Array.FindIndex(bad,r=>r.Entity.EntityId==selected[0].EntityId);bad[index]=bad[index] with{Entity=bad[index].Entity with{Role="Portal"}};bool collision=false;try{combat.ProjectRoster(bad);}catch(InvalidDataException){collision=true;}Need(collision,"prototype portal collision denied");
combat.Dispose();save.Dispose();using var reopened=new NewConfiguredCombatWorldSave(directory,catalog,1,policy,registry,population.IdentitySha256,source.IdentitySha256);
Need(reopened.Authorize(File.ReadAllText(Path.Combine(directory,NewConfiguredCombatWorldSave.TokenFile)).Trim()),"reopen owner");pos=reopened.Position with{MapEpoch=reopened.Position.MapEpoch+1,Revision=reopened.Position.Revision+1};
using var restored=new NewConfiguredCombatSession(reopened,catalog,population,()=>pos,clock);Need(reopened.Aggregate.Read().TotalExperience==270&&reopened.Aggregate.Read().KillQuest.Phase.ToString()=="Completed","reopen270 completed");
Need(restored.Health().SelectMany(p=>p.Rows).Where(r=>selected.Any(m=>m.EntityId==r.EntityId)).All(r=>r.Generation==2&&r.Hp==100),"restore persisted life2 no genesis");
var cleanup=new NewConfiguredQuest1202Session(reopened,()=>pos,roster.Snapshot,source);
typeof(XinWuLin.NewWorldCombat.Persistence.FreshCombatQuestStore).GetProperty("IsFaulted")!.SetValue(reopened.Aggregate,true);
cleanup.Invalidate();Need(cleanup.Handle(new(1,1,pos.MapEpoch,pos.Revision,0,0,"Cancel")).Code=="CommitOutcomeUnknown","simulated fault latch cleanup no reread or thrown cancellation");
var report=new{passed=true,checks,store=directory,totalExperience=270,engineExecuted=false};File.WriteAllText(Path.Combine(task,"results/compat1202-tests.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine("PASS "+checks.Count);
sealed class ManualClock:TimeProvider{private long ticks;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>ticks;public override DateTimeOffset GetUtcNow()=>DateTimeOffset.UnixEpoch.AddMilliseconds(ticks);public void Advance(int seconds)=>ticks+=seconds*1000;}
