using System.Diagnostics;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Authority;
using G=XinWuLin.GenericNewQuest;
int checks=0;void Check(string n,bool b){if(!b)throw new Exception(n);Console.WriteLine($"PASS {++checks} {n}");}
void Reject(string n,Action a){try{a();}catch(Exception e)when(e is InvalidOperationException or InvalidDataException or IOException){Check(n,true);return;}throw new Exception("accepted "+n);}
string stage=Path.GetFullPath(args[0]),fresh=Path.GetFullPath(args[1]);Check("fresh fixture",!Directory.Exists(fresh));Directory.CreateDirectory(fresh);
string config=Path.Combine(stage,"config/new-configured-world");var startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(stage,"config/configured-world/maps.NEW168-170.v1.json"),Path.Combine(stage,"client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);
var factory=new NewOrdinaryCharacterWorldRootFactory(catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup);
var creation=factory.CreatePolicy("任务接取验证",3);string world=Path.Combine(fresh,"actual-world");factory.Create(world,creation);
using var owner=(NewOrdinaryCharacterWorldRootFactory.Session)factory.Open(world,creation);var save=owner.WorldSave;Check("own real fixture authorization",save.Authorize(File.ReadAllText(Path.Combine(world,NewConfiguredManualLevelWorldSave.TokenFile)).Trim()));
var binding=NewGuide1267SourceBinding.Compile(File.ReadAllBytes(Path.Combine(stage,"config/reviewed-task-candidates/guide1267-1269-admission.v1.json")),File.ReadAllBytes(Path.Combine(config,"npc-readonly-source.v1.json.gz")));
object gate=new();var current=save.Position with{MapEpoch=save.Position.MapEpoch+1,Revision=save.Position.Revision+1};
using(var birthCombat=new NewConfiguredManualLevelCombatSession(gate,save,catalog,population,()=>current,current))
{
 Reject("real level1 cannot open accept store",()=>{using var bad=NewGuide1267VisitStore.Create(Path.Combine(fresh,"low-level"),binding,save,birthCombat,catalog);});
 Check("level rejection publishes nothing",!Directory.Exists(Path.Combine(fresh,"low-level")));
}
var travel=new NewConfiguredWorldTravel(catalog,Array.Empty<NewConfiguredPortal>(),true);var proposal=travel.Prepare(current,"NEW-guide:25:1",current.MapEpoch,current.Revision);travel.ValidateCommit(current,proposal);current=proposal.After;
using var combat=new NewConfiguredManualLevelCombatSession(gate,save,catalog,population,()=>current,current);
using var actors=NewConfiguredPopulationSession.Create(population,1,current.MapEpoch);
using var normal=new NewDefaultGenericQuestHostSession(gate,save,startup.Binding,startup.KillBinding,catalog,()=>current,()=>actors.Snapshot(),()=>combat.TalkFamilyOwnedJournal,()=>true,startup.GuideBinding);
normal.CompleteRosterAcknowledgement();Check("real normal travel and map journal enter1",save.Aggregate.Read().Position.MapId==1&&save.Aggregate.Read().ConnectionGeneration==save.ConnectionGeneration);
async Task Move(double x,double z)
{
 normal.Invalidate();var route=catalog.FindAuthoritativePath(current.ClientMapId,current.X,current.Z,x,z)??throw new Exception("real navigation has no path");var path=new Queue<NewConfiguredWorldPathPoint>(route);current=current with{Revision=current.Revision+1};double previous=Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency;int steps=0;
 while(path.Count>0)
 {
  await Task.Delay(25);double now=Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency,remaining=Math.Min(.25,Math.Max(0,now-previous))*NewConfiguredWorldContract.Speed;previous=now;
  while(path.TryPeek(out var target)&&remaining>0)
  {
   double dx=target.X-current.X,dz=target.Z-current.Z,d=Math.Sqrt(dx*dx+dz*dz);double nx=d<=remaining?target.X:current.X+dx/d*remaining,nz=d<=remaining?target.Z:current.Z+dz/d*remaining;
   if(!catalog.TryResolveMovementStep(current.ClientMapId,current.X,current.Z,nx,nz,out var step))throw new Exception("authoritative movement step refused");
   current=current with{X=step.X,Z=step.Z};steps++;if(d<=remaining){remaining-=d;path.Dequeue();}else remaining=0;
  }
 }
 save.Commit(current);Check("real timed native movement committed",steps>0&&save.Aggregate.Read().Position.X==current.X&&save.Aggregate.Read().Position.Z==current.Z);
}
long sequence=0;
NewTalkFamilyReply Inspect(NewTalkFamilyNpc npc)
{var n=npc.Identity;var r=save.Aggregate.Read();var entity=actors.Snapshot().Entities.Single(e=>e.Entity.EntityId==n.EntityId);return normal.Handle(new(1,NewConfiguredTalkFamily.Mode,startup.Binding.Identity,1207,++sequence,NewTalkFamilyOperation.Inspect,new(1207,r.CharacterId,save.ConnectionGeneration,current.ClientMapId,current.MapEpoch,current.Revision,(uint)n.EntityId,n.SpawnId,n.PrototypeId,entity.Generation,n.SourceSha256,-1,"")));}
NewTalkFamilyReply Execute(NewTalkFamilyReply r)=>normal.Handle(new(1,NewConfiguredTalkFamily.Mode,startup.Binding.Identity,1207,++sequence,NewTalkFamilyOperation.Execute,r.Scope!,r.Capability!.Action,r.Capability.Token));
var talk=startup.Binding.Get(1207);await Move(talk.Publisher.X,talk.Publisher.Z);var accept=Inspect(talk.Publisher);Check("real1207 source Accept capability",accept.Capability?.Action=="Accept");Check("actual1207 accepted",Execute(accept).Status=="Committed");
await Move(talk.Verifier.X,talk.Verifier.Z);var read=Inspect(talk.Verifier);Check("real1207 Talk capability",read.Capability?.Action=="Talk");var reply=Execute(read);int pages=0;
while(reply.Status=="Page")
{var p=reply.Page!;pages++;reply=normal.Handle(new(1,NewConfiguredTalkFamily.Mode,startup.Binding.Identity,1207,++sequence,NewTalkFamilyOperation.Acknowledge,reply.Scope!,"Talk",DeliveryId:p.DeliveryId,ConditionIndex:p.ConditionIndex,GroupId:p.GroupId,DialogueId:p.DialogueId,PageIndex:p.Index,CompletionNonce:p.CompletionNonce));}
Check("actual original1207 final page ACK no XP",pages>0&&reply.Status=="Committed"&&save.Aggregate.Read().TotalExperience==0);
var submit=Inspect(talk.Verifier);Check("actual1207 source submit once",submit.Capability?.Action=="Submit"&&Execute(submit).Status=="Committed"&&save.Aggregate.Read().TotalExperience==70);
using var level=new ManualLevelSession(gate,save.Aggregate,save.OwnerLease!,()=>new(save.Aggregate.Read().CharacterId,save.ConnectionGeneration,true,true,save.Aggregate.Read().Position),save.Aggregate.Read().CharacterId,save.ConnectionGeneration,normalGeneric:true);
long levelSequence=0;
for(int target=2;target<=3;target++)
{
 var open=level.Handle(new(1,++levelSequence,current.ClientMapId,current.MapEpoch,current.Revision,NewManualLevelOperation.Open,Guid.Empty));Check("actual upgrade prompt "+target,open.Accepted&&open.Prompt is not null);
 var done=level.Handle(new(1,++levelSequence,current.ClientMapId,current.MapEpoch,current.Revision,NewManualLevelOperation.Confirm,open.Prompt!.Capability));Check("actual upgrade receipt "+target,done.Accepted&&save.Aggregate.Read().DerivedLevel==target);
}
Check("source ledger70 earned30 spent40 available",save.Aggregate.Read().TotalExperience==70&&save.Aggregate.Read().SpentExperience==30&&save.Aggregate.Read().AvailableExperience==40&&save.Aggregate.Read().LevelProgress.Receipts.Length==2);
var npc=binding.Require(1267).Publisher;await Move(npc.X,npc.Z);var before=save.Aggregate.Read();string directory=Path.Combine(fresh,"independent-visit");G.Aggregate acceptedState;G.Aggregate visitedState;string visitSourceRoot="";
using(var journal=NewGuide1267VisitStore.Create(directory,binding,save,combat,catalog))
{
 var core=new G.QuestEngine(binding.Deployment,journal,journal,journal,journal);Check("independent Genesis real level3 context",core.ReadAcknowledged().World.Level==3&&core.ReadAcknowledged().TotalEarned==0);
 Reject("1268 original predecessor cannot be bypassed",()=>core.Prepare(1268,G.ActionKind.Accept,binding.Require(1268).Publisher.Identity));
 Reject("source acceptance pages cannot be skipped",()=>core.Prepare(1267,G.ActionKind.Accept,npc.Identity));
 var sourcePages=binding.Require(1267).AcceptancePages;Reject("out of order page refused",()=>journal.AcknowledgePage(1,sourcePages[1].GroupId,sourcePages[1].DialogueId,sourcePages[1].TextIdentity));
 for(int i=0;i<sourcePages.Length;i++){var p=sourcePages[i];journal.AcknowledgePage(i,p.GroupId,p.DialogueId,p.TextIdentity);}
 var cap=core.Prepare(1267,G.ActionKind.Accept,npc.Identity);var result=core.Confirm(cap);Check("real1267 Core Accept durably applied",result.Status=="Applied");acceptedState=core.ReadAcknowledged();
 Check("exact active instance progress0 reward0",acceptedState.Quests.Length==1&&acceptedState.Quests[0].QuestId==1267&&acceptedState.Quests[0].Phase==G.QuestPhase.Active&&acceptedState.Quests[0].Progress==0&&acceptedState.TotalEarned==0&&acceptedState.Rewards.IsEmpty&&acceptedState.GuideVisits.IsEmpty);
 Reject("duplicate Accept rejected",()=>core.Prepare(1267,G.ActionKind.Accept,npc.Identity));Reject("spent acceptance capability cannot replay",()=>core.Confirm(cap));Reject("outside original landmark radius cannot visit",()=>core.PrepareGuideVisit(1267));Reject("Active cannot submit or grant650",()=>core.Prepare(1267,G.ActionKind.Submit,binding.Require(1267).Verifier.Identity));
 var target=binding.Require(1267).Quest.Guide!;await Move(target.X,target.Z);var firstArrival=save.Aggregate.Read();
 Check("original landmark8 exact target retained",target.LandmarkId==8&&target.X==-30.892200469970703&&target.Y==0&&target.Z==10.029999732971191);
 var stale=core.PrepareGuideVisit(1267);await Move(npc.X,npc.Z);
 Reject("moving away invalidates exact prior root capability",()=>core.ConfirmGuideVisit(stale));
 Check("stale visit causes no durable progress",core.ReadAcknowledged().Quests[0].Phase==G.QuestPhase.Active&&!File.Exists(Path.Combine(directory,"02.json")));
 await Move(target.X,target.Z);var actualVisitRoot=save.Aggregate.Read();visitSourceRoot=actualVisitRoot.AggregateSha256;
 Check("return arrival has a distinct real root",actualVisitRoot.StoreRevision>firstArrival.StoreRevision&&actualVisitRoot.AggregateSha256!=firstArrival.AggregateSha256);
 var visit=core.PrepareGuideVisit(1267);var visitResult=core.ConfirmGuideVisit(visit);Check("real Core GuideVisit durably applied",visitResult.Status=="Applied");visitedState=core.ReadAcknowledged();
 Check("Ready1 and zero rewards",visitedState.Quests[0].Phase==G.QuestPhase.Ready&&visitedState.Quests[0].Progress==1&&visitedState.TotalEarned==0&&visitedState.Rewards.IsEmpty&&visitedState.GuideVisits.Length==1);
 var evidence=visitedState.GuideVisits[0];Check("visit binds exact source target and real3D root",evidence.Target==target&&evidence.Observation.AggregateSha256==actualVisitRoot.AggregateSha256&&evidence.Observation.StoreRevision==actualVisitRoot.StoreRevision&&evidence.Observation.X==actualVisitRoot.Position.X&&evidence.Observation.Y==actualVisitRoot.Position.Y&&evidence.Observation.Z==actualVisitRoot.Position.Z);
 Reject("visit capability cannot replay",()=>core.ConfirmGuideVisit(visit));Reject("Ready cannot visit twice",()=>core.PrepareGuideVisit(1267));Reject("1268 still requires completed1267 reward",()=>core.Prepare(1268,G.ActionKind.Accept,binding.Require(1268).Publisher.Identity));
 Check("durable visit readback matches acknowledged Core",G.Policy.Hash(journal.ReadPublishedVisit())==G.Policy.Hash(visitedState));
 Check("GuideVisit does not mutate source movement root",G.Policy.Hash(save.Aggregate.Read())==G.Policy.Hash(actualVisitRoot));
 using(var recorded=System.Text.Json.JsonDocument.Parse(File.ReadAllBytes(Path.Combine(directory,"02.json"))))
 {
  var tx=System.Text.Json.JsonSerializer.Deserialize<G.QuestTransaction>(recorded.RootElement.GetProperty("Transaction").GetRawText())!;
  try{G.GuideOnly1267VisitRecovery.Transaction(binding.Deployment,acceptedState,tx,evidence.Observation with{Y=evidence.Observation.Y+2},journal);throw new Exception("vertical spoof accepted");}
  catch(InvalidDataException error)when(error.Message.EndsWith("actual_root_scope_and_3d_target",StringComparison.Ordinal)){Check("sameXZ but false vertical coordinate rejected by3D gate",true);}
  var forged=tx with{After=tx.After with{Rewards=[new(1267,acceptedState.Quests[0].InstanceId,binding.Require(1267).Quest.SourceSha256,650,new string('a',64))]}};
  forged=forged with{AfterSha256=G.Policy.Hash(forged.After),TransactionSha256=""};forged=forged with{TransactionSha256=G.Policy.Hash(forged)};
  try{G.GuideOnly1267VisitRecovery.Transaction(binding.Deployment,acceptedState,forged,evidence.Observation,journal);throw new Exception("visit reward injection accepted");}
  catch(InvalidDataException error)when(error.Message.EndsWith("exact_zero_reward_visit",StringComparison.Ordinal)){Check("rehashed Visit cannot inject650 reward",true);}
 }

}
using(var persisted=System.Text.Json.JsonDocument.Parse(File.ReadAllBytes(Path.Combine(directory,"02.json"))))
 Check("third immutable record exists after lease close",persisted.RootElement.GetProperty("Transaction").GetProperty("Kind").GetString()=="GuideVisit"&&persisted.RootElement.GetProperty("SourceRoot").GetString()==visitSourceRoot);
Check("movement did not change level or reward ledger",save.Aggregate.Read().DerivedLevel==before.DerivedLevel&&save.Aggregate.Read().TotalExperience==before.TotalExperience&&save.Aggregate.Read().SpentExperience==before.SpentExperience);
Check("legacy task remains1207 only and original earned70",save.Aggregate.Read().GenericRoot!.Transaction.After.Quests.All(q=>q.QuestId==1207)&&save.Aggregate.Read().TotalExperience==70);

var liveRead=NewGuide1267ColdVisit.Read(directory,binding,save,catalog);
Check("closed sidecar read replays exact actual historical visit",G.Policy.Hash(liveRead)==G.Policy.Hash(visitedState));
Reject("old connection cannot create resume",()=>{using var denied=NewGuide1267ResumeStore.Create(Path.Combine(fresh,"old-connection"),directory,binding,save,combat,catalog);});
Check("old connection rejection creates no receipt",!Directory.Exists(Path.Combine(fresh,"old-connection")));
normal.Dispose();level.Dispose();actors.Dispose();combat.Dispose();owner.Dispose();
using(var reopened=(NewOrdinaryCharacterWorldRootFactory.Session)factory.Open(world,creation))
{
 var cold=reopened.WorldSave;Check("cold source authenticates actual owner",cold.Authorize(File.ReadAllText(Path.Combine(world,NewConfiguredManualLevelWorldSave.TokenFile)).Trim()));
 var sourceBefore=cold.Aggregate.Read();var recovered=NewGuide1267ColdVisit.Read(directory,binding,cold,catalog);
 Check("cold full three-record replay equals live acknowledged state",G.Policy.Hash(recovered)==G.Policy.Hash(visitedState));
 Check("cold Ready1 retains exact original landmark8 evidence",recovered.Quests.Single().Phase==G.QuestPhase.Ready&&recovered.GuideVisits.Single().Target.LandmarkId==8&&recovered.TotalEarned==0);
 Check("repeated cold read idempotent without reward",G.Policy.Hash(NewGuide1267ColdVisit.Read(directory,binding,cold,catalog))==G.Policy.Hash(recovered));
 string record=Path.Combine(directory,"02.json");var bytes=File.ReadAllBytes(record);
 try{File.WriteAllBytes(record,bytes.Concat(new byte[]{32}).ToArray());Reject("noncanonical altered sidecar rejected",()=>NewGuide1267ColdVisit.Read(directory,binding,cold,catalog));}finally{File.WriteAllBytes(record,bytes);}
 var node=System.Text.Json.Nodes.JsonNode.Parse(bytes)!.AsObject();node["SourceRoot"]=before.AggregateSha256;node["SourceRevision"]=before.StoreRevision;node["Identity"]="";node["Identity"]=G.Policy.Hash(node);
 try{File.WriteAllBytes(record,System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(node));try{NewGuide1267ColdVisit.Read(directory,binding,cold,catalog);throw new Exception("forged root accepted");}catch(InvalidDataException e)when(e.Message.EndsWith("actual_root_scope_and_3d_target",StringComparison.Ordinal)){Check("rehashed visit cannot substitute real publisher root for landmark",true);}}finally{File.WriteAllBytes(record,bytes);}
 Check("negative fixtures restored and replay still exact",G.Policy.Hash(NewGuide1267ColdVisit.Read(directory,binding,cold,catalog))==G.Policy.Hash(recovered));
 Check("cold replay never mutates source XP or position",G.Policy.Hash(cold.Aggregate.Read())==G.Policy.Hash(sourceBefore)&&sourceBefore.TotalExperience==70&&sourceBefore.SpentExperience==30);
 Reject("unentered owner cannot create resume",()=>{using var denied=NewGuide1267ResumeStore.Create(Path.Combine(fresh,"unentered"),directory,binding,cold,combat,catalog);});
 var entered=cold.Position with{MapEpoch=cold.Position.MapEpoch+1,Revision=cold.Position.Revision+1};
 using var active=new NewConfiguredManualLevelCombatSession(gate,cold,catalog,population,()=>entered,entered);
 var enteredRoot=cold.Aggregate.Read();string resumeDirectory=Path.Combine(fresh,"resume");
 using(var journal=NewGuide1267ResumeStore.Create(resumeDirectory,directory,binding,cold,active,catalog))
 {
  var restored=G.QuestEngine.RestoreGuide1267(binding.Deployment,journal,journal,journal,journal);var now=restored.ReadAcknowledged();
  Check("Core resume binds real new connection and map epoch",now.Revision==3&&now.World.Connection==cold.ConnectionGeneration&&now.World.Connection>recovered.World.Connection&&now.World.Epoch==entered.MapEpoch);
  Check("resume preserves exact task and original visit evidence",G.Policy.Hash(now.Quests)==G.Policy.Hash(recovered.Quests)&&G.Policy.Hash(now.GuideVisits)==G.Policy.Hash(recovered.GuideVisits)&&now.Rewards.IsEmpty&&now.TotalEarned==0);
  Reject("same owner cannot replay Core resume",()=>G.QuestEngine.RestoreGuide1267(binding.Deployment,journal,journal,journal,journal));
  Reject("Submit unavailable without reward authority",()=>restored.Prepare(1267,G.ActionKind.Submit,binding.Require(1267).Verifier.Identity));
  using var receiptDocument=System.Text.Json.JsonDocument.Parse(File.ReadAllBytes(Path.Combine(resumeDirectory,"resume.json")));
  var tx=System.Text.Json.JsonSerializer.Deserialize<G.QuestTransaction>(receiptDocument.RootElement.GetProperty("Transaction").GetRawText())!;
  Check("resume persisted actual source root",receiptDocument.RootElement.GetProperty("SourceRoot").GetString()==enteredRoot.AggregateSha256&&tx.Kind=="RootResume");
  var forged=tx with{After=tx.After with{Rewards=[new(1267,recovered.Quests[0].InstanceId,binding.Require(1267).Quest.SourceSha256,650,new string('a',64))]}};forged=forged with{AfterSha256=G.Policy.Hash(forged.After),TransactionSha256=""};forged=forged with{TransactionSha256=G.Policy.Hash(forged)};
  Reject("rehashed resume cannot grant650",()=>G.GuideOnly1267Resume.Transaction(binding.Deployment,recovered,forged,now.World));
  Check("actual source retains earned70 spent30 and exact position",G.Policy.Hash(cold.Aggregate.Read())==G.Policy.Hash(enteredRoot)&&enteredRoot.TotalExperience==70&&enteredRoot.SpentExperience==30);
 Reject("published resume directory cannot be reused",()=>{using var denied=NewGuide1267ResumeStore.Create(resumeDirectory,directory,binding,cold,active,catalog);});
  active.Dispose();Reject("retired map owner cannot read resume session",()=>journal.Read());
 }


}
Console.WriteLine($"PASS TOTAL {checks} ACTUAL_GUIDE1267_COLD_LIVE_OWNER_RESUME_NO_REWARD_OR_TCP");
