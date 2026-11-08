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
 Reject("real level1 cannot open accept store",()=>{using var bad=NewGuide1267AcceptStore.Create(Path.Combine(fresh,"low-level"),binding,save,birthCombat,catalog);});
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
var npc=binding.Require(1267).Publisher;await Move(npc.X,npc.Z);var before=save.Aggregate.Read();string directory=Path.Combine(fresh,"independent-accept");G.Aggregate acceptedState;
using(var journal=NewGuide1267AcceptStore.Create(directory,binding,save,combat,catalog))
{
 var core=new G.QuestEngine(binding.Deployment,journal,journal,journal,journal);Check("independent Genesis real level3 context",core.ReadAcknowledged().World.Level==3&&core.ReadAcknowledged().TotalEarned==0);
 Reject("1268 original predecessor cannot be bypassed",()=>core.Prepare(1268,G.ActionKind.Accept,binding.Require(1268).Publisher.Identity));
 Reject("source acceptance pages cannot be skipped",()=>core.Prepare(1267,G.ActionKind.Accept,npc.Identity));
 var sourcePages=binding.Require(1267).AcceptancePages;Reject("out of order page refused",()=>journal.AcknowledgePage(1,sourcePages[1].GroupId,sourcePages[1].DialogueId,sourcePages[1].TextIdentity));
 for(int i=0;i<sourcePages.Length;i++){var p=sourcePages[i];journal.AcknowledgePage(i,p.GroupId,p.DialogueId,p.TextIdentity);}
 var cap=core.Prepare(1267,G.ActionKind.Accept,npc.Identity);var result=core.Confirm(cap);Check("real1267 Core Accept durably applied",result.Status=="Applied");acceptedState=core.ReadAcknowledged();
 Check("exact active instance progress0 reward0",acceptedState.Quests.Length==1&&acceptedState.Quests[0].QuestId==1267&&acceptedState.Quests[0].Phase==G.QuestPhase.Active&&acceptedState.Quests[0].Progress==0&&acceptedState.TotalEarned==0&&acceptedState.Rewards.IsEmpty&&acceptedState.GuideVisits.IsEmpty);
 Reject("duplicate Accept rejected",()=>core.Prepare(1267,G.ActionKind.Accept,npc.Identity));Reject("spent acceptance capability cannot replay",()=>core.Confirm(cap));Reject("GuideVisit still disabled",()=>core.PrepareGuideVisit(1267));Reject("Active cannot submit or grant650",()=>core.Prepare(1267,G.ActionKind.Submit,binding.Require(1267).Verifier.Identity));
}
for(int i=0;i<2;i++)Check("cold two-record acceptance replay "+i,G.Policy.Hash(NewGuide1267AcceptStore.ReadCold(directory,binding,save,combat))==G.Policy.Hash(acceptedState));
Check("independent acceptance did not mutate real source root",G.Policy.Hash(save.Aggregate.Read())==G.Policy.Hash(before));
Check("legacy task remains1207 only and original earned70",save.Aggregate.Read().GenericRoot!.Transaction.After.Quests.All(q=>q.QuestId==1207)&&save.Aggregate.Read().TotalExperience==70);
Console.WriteLine($"PASS TOTAL {checks} ACTUAL_TALK70_LEVEL3_NATIVE_MOVEMENT_GUIDE1267_ACCEPT_AND_COLD_STORE_NO_TCP");
