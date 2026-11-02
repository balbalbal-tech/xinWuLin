using System.Collections.Immutable;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using XinWuLin.GenericNewQuest;
// Synthetic API tests only: never source runtime/save/receipt evidence.
var checks=new List<string>();
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks.Add(name);}
void Reject(Action action,string name){try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or ArgumentException){checks.Add(name);return;}throw new Exception("expected reject: "+name);}
string registry="d226981f9b5a5912cae6f5bb69bec307efd666b0c6dd5b8fa23ab0c89fec2eb0";
var oldBytes=File.ReadAllBytes("qa-current/careers-v2-candidate/config/new-configured-world/ordinary-guide1206-source-deployment.v1.json");
var newBytes=File.ReadAllBytes("next-guide1209-shared/overlay/config/new-configured-world/ordinary-guide1206-1209-source-deployment.v2.json");
Deployment Load(byte[] b)=>Deployment.Load(b,Policy.HashText(Encoding.UTF8.GetString(b)),registry);
var old=Load(oldBytes);var six=Load(newBytes);ReviewedGuideDeployment.Require(old);ReviewedGuideDeployment.Require(six);
Check(old.QuestIds.Length==5&&six.QuestIds.Length==6&&old.PolicyVersion!=six.PolicyVersion,"old five and new six distinct policy domains");
Reject(()=>ReviewedGuideDeployment.RequireGuide(old,1209),"oldfive cannot allow1209 by id");
Reject(()=>ReviewedGuideDeployment.RequireGuide(six,1208),"kill id cannot acquire Guide authority");
byte[] Mutate(Action<JsonObject> change){var n=JsonNode.Parse(newBytes)!.AsObject();change(n);return Encoding.UTF8.GetBytes(n.ToJsonString());}
JsonObject Row(JsonObject root,uint id)=>root["quests"]!.AsArray().Select(x=>x!.AsObject()).Single(x=>JsonNode.Parse(x["sourceJson"]!.GetValue<string>())!["questTypeID"]!.GetValue<uint>()==id);
void RewriteSource(JsonObject row,Action<JsonObject> change){var q=JsonNode.Parse(row["sourceJson"]!.GetValue<string>())!.AsObject();change(q);string text=q.ToJsonString();row["sourceJson"]=text;row["sourceSha256"]=Policy.HashText(text);}
Reject(()=>Load(Mutate(r=>r["policyVersion"]=Policy.Guide1206Version)),"new six cannot claim oldpolicy");
Reject(()=>Load(Mutate(r=>r["quests"]!.AsArray().RemoveAt(5))),"newpolicy cannot drop sixth task");
Reject(()=>Load(Mutate(r=>RewriteSource(Row(r,1209),q=>q["questReqCareer"]=4))),"1209 wrongcareer even selfhashed source rejected");
Reject(()=>Load(Mutate(r=>RewriteSource(Row(r,1209),q=>q["questReqQuests"]=new JsonArray(1205)))),"1209 wrongprerequisite rejected");
Reject(()=>Load(Mutate(r=>Row(r,1209)["guideTarget"]!["SourceIdentity"]=new string('a',64))),"1209 wronglandmark source rejected");
Reject(()=>Load(Mutate(r=>Row(r,1209)["publishers"]![0]!["EntityId"]=100013421)),"1209 publisher identity cannot substitute1206");
Reject(()=>Load(Mutate(r=>RewriteSource(Row(r,1207),q=>q["questReqMinLv"]=2))),"new six pins old four source definitions unchanged");
foreach(var tuple in new[]{(old,2,1204u,1205u,1206u),(six,2,1204u,1205u,1206u),(six,3,1207u,1208u,1209u)})
{
 var(d,career,talk,kill,guide)=tuple;var f=new Fixture(d,career);var core=f.Core;
 Reject(()=>f.Do(guide,ActionKind.Accept),$"{guide}/{d.QuestIds.Length} rejects missing prereq");
 f.Do(talk,ActionKind.Accept);f.Do(talk,ActionKind.Talk);f.Do(talk,ActionKind.Submit);f.Do(kill,ActionKind.Accept);
 foreach(var target in d.Get(kill).KillTargets.Take(3))f.Kill(kill,target);
 Reject(()=>f.Do(guide,ActionKind.Accept),$"{guide} Ready prerequisite without receipt rejected");f.Do(kill,ActionKind.Submit);
 long baseXp=core.ReadAcknowledged().TotalEarned;f.Do(guide,ActionKind.Accept);var active=core.ReadAcknowledged();
 Reject(()=>GuideRootRecovery.Snapshot(d,active with{World=active.World with{Career=career==2?3:2}},f),$"{guide} Active snapshot cannot change immutable career");
 Check(active.Quests.Last().Phase==QuestPhase.Active&&active.GuideVisits.IsEmpty,$"{guide} starts active zero visits");
 Reject(()=>f.Do(guide,ActionKind.Submit),$"{guide} visit required beforeSubmit");
 f.Offset=2;Reject(()=>core.PrepareGuideVisit(guide),$"{guide} outside3d1.5 denied");f.Offset=0;
 var stale=core.PrepareGuideVisit(guide);f.ExtraRoot++;Reject(()=>core.ConfirmGuideVisit(stale),$"{guide} rootCAS stale denied");
 var cap=core.PrepareGuideVisit(guide);var visited=core.ConfirmGuideVisit(cap);Check(visited.Status=="Applied"&&visited.Acknowledged!.TotalEarned==baseXp,$"{guide} valid visit grants zero XP");
 Reject(()=>core.ConfirmGuideVisit(cap),$"{guide} visit single use");var ready=core.ReadAcknowledged();GuideRootRecovery.Snapshot(d,ready,f);
 var visit=ready.GuideVisits.Single();
 GuideVisitCompletion Resign(GuideVisitCompletion v){v=v with{ReceiptId=""};return v with{ReceiptId=Policy.Hash(new{Domain="NEW-guide-root-visit-v3-20261029",Deployment=d.Sha256,Completion=v})};}
 var crossed=Resign(visit with{QuestId=guide==1206?1209u:1206u});Reject(()=>GuideRootRecovery.Snapshot(d,ready with{GuideVisits=[crossed]},f),$"{guide} crossguide sameLandmark resealed receipt rejected");
 var wrongRoleVisit=Resign(visit with{Observation=visit.Observation with{World=visit.Observation.World with{Career=career==2?3:2}}});Reject(()=>GuideRootRecovery.Snapshot(d,ready with{GuideVisits=[wrongRoleVisit]},f),$"{guide} resealed visit from other immutable career rejected");
 var wrongInstance=Resign(visit with{InstanceId=new string('f',32)});Reject(()=>GuideRootRecovery.Snapshot(d,ready with{GuideVisits=[wrongInstance]},f),$"{guide} crossinstance resealed receipt rejected");
 Reject(()=>GuideRootRecovery.Snapshot(d,ready with{GuideVisits=ready.GuideVisits.Add(visit)},f),$"{guide} duplicate visit rejected");
 var beforeSubmit=core.ReadAcknowledged();f.Do(guide,ActionKind.Submit);var completed=core.ReadAcknowledged();Check(completed.TotalEarned==baseXp+650&&completed.Quests.Last().Phase==QuestPhase.Completed,$"{guide} explicit canonical650 only");
 Reject(()=>GuideRootRecovery.Snapshot(d,completed with{World=completed.World with{Career=career==2?3:2}},f),$"{guide} Completed visit and receipt cannot move across immutable career");
 var reward=completed.Rewards.Last();var q=d.Get(guide);var quest=completed.Quests.Last();Check(reward.ReceiptId==Policy.Hash(new{Domain="NEW-generic-quest-reward",completed.CharacterId,q.Id,quest.InstanceId,q.SourceSha256,q.Experience,Deployment=d.Sha256}),$"{guide} canonical reward exact deployment/source/instance");
 Reject(()=>GuideRootRecovery.Snapshot(d,completed with{Rewards=completed.Rewards.SetItem(completed.Rewards.Length-1,reward with{InstanceId=new string('e',32)})},f),$"{guide} wronginstance reward rejected");
 Reject(()=>f.Do(guide,ActionKind.Submit),$"{guide} duplicate submit rejected");
 f.World=f.World with{Connection=f.World.Connection+1,Epoch=f.World.Epoch+1,PoseRevision=f.World.PoseRevision+1};f.Core=QuestEngine.RestoreFromRoot(d,f,f,f,f);Check(f.Core.ReadAcknowledged().TotalEarned==baseXp+650&&f.Core.ReadAcknowledged().GuideVisits.SequenceEqual(completed.GuideVisits),$"{guide} root resume preserves source visits and reward");
}
var wrongCareer=new Fixture(six,2);Reject(()=>wrongCareer.Do(1209,ActionKind.Accept),"career2 cannot acquire1209 even publisher contact");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",count=checks.Count,checks,limits="Synthetic Core API/strict recovery tests only; no Host/Main/ordinary Creator runtime, no migration"}));
sealed class Fixture: ITrustedWorld,IConfirmedDeathReader,IMonotonicClock,IRootBoundQuestJournal,IRootDeathHistory,IGuideRootProofAuthority
{
 public readonly Deployment Deployment;public WorldContext World;public QuestEngine Core;public Aggregate? State;public long ExtraRoot;public double Offset;readonly Dictionary<string,ConfirmedDeath> deaths=[];
 public Fixture(Deployment d,int career){Deployment=d;World=new("synthetic-core-only",1,1,1,1,1,career,0,0,0,true);Core=new(d,this,this,this,this);}
 public WorldContext Read()=>World;public bool IsContact(NpcIdentity n)=>n.MapId==World.MapId;public long LatestSequence{get;private set;}=100;public long Milliseconds=>1000;
 public bool TryRead(object input,out ConfirmedDeath? death){death=input as ConfirmedDeath;return death is not null&&deaths.TryGetValue(death.DeathId,out var owned)&&owned==death;}
 public void Do(uint id,ActionKind action){var q=Deployment.Get(id);var npc=(action==ActionKind.Accept?q.Publishers:action==ActionKind.Talk?q.TalkTargets:q.Verifiers)[0];var result=Core.Confirm(Core.Prepare(id,action,npc));if(result.Status!="Applied")throw new InvalidOperationException("synthetic_commit_"+result.Status);}
 public void Kill(uint id,MonsterIdentity target){var death=new ConfirmedDeath(Guid.NewGuid().ToString("N"),World.CharacterId,World.MapId,World.Epoch,++LatestSequence,target);deaths.Add(death.DeathId,death);if(Core.CreditCommittedRootDeath(id,death).Status!="Applied")throw new InvalidOperationException("synthetic_death_commit");}
 public void RequireCommitted(ConfirmedDeath death){if(!deaths.TryGetValue(death.DeathId,out var owned)||owned!=death)throw new InvalidDataException("synthetic_unowned_death");}
 public JournalAck Commit(QuestTransaction tx){RootRecoveryRules.Transition(Deployment,State,tx,World,this,this);State=tx.After;return new(CommitStatus.Applied,tx.TransactionSha256,tx.AfterSha256);}
 public Aggregate ReadRecovered(string sha){if(sha!=Deployment.Sha256||State is null)throw new InvalidDataException("synthetic_recovery_domain");return State;}
 public void ValidateRootResume(Aggregate a,WorldContext w){if(a!=State||w!=World)throw new InvalidDataException("synthetic_recovery_owner");}
 public GuideRootObservation ReadCurrent(){var t=Deployment.Get(World.Career==2?1206u:1209u).Guide!;return new(World,1000+(State?.Revision??0)+ExtraRoot,Policy.Hash(new{State,ExtraRoot}),t.X+Offset,t.Y,t.Z);}
 public void RequireDirectPreviousRoot(GuideRootObservation expected){if(expected!=ReadCurrent())throw new InvalidOperationException("synthetic_not_direct_root");}
 public void RequireActiveInstance(GuideRootObservation o,uint id,string instance,string source,GuideSourceTarget target){RequireDirectPreviousRoot(o);var q=ReviewedGuideDeployment.RequireGuide(Deployment,id);var a=State??throw new InvalidOperationException();var state=a.Quests.SingleOrDefault(x=>x.QuestId==id);if(state is null||state.InstanceId!=instance||state.SourceSha256!=source||q.SourceSha256!=source||q.Guide!=target||state.Phase!=QuestPhase.Active||state.Progress!=0)throw new InvalidOperationException("synthetic_active_instance");KillRootRecoveryRules.Eligible(q,World,a);}
}
