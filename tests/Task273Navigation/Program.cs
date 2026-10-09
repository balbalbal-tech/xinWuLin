using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.Business;

int assertions = 0;
void Check(bool result, string label) { assertions++; if (!result) throw new InvalidDataException(label); }
var task = new StarterStoryTaskState(273,"牛刀小试","martial-teacher","martial-teacher",true,false,false,false,false,"starter_wrong_npc","starter_wrong_npc",[],[]);
var story = new StarterStoryState(1,1,10,1,0,0,64,0,1000,11,0,[task],[],1,"fixture","fixture")
{ StarterTraining = new(StarterTrainingEnvelope.Policy,StarterTrainingEnvelope.Catalog,true,0,3,false,1) };
var movement = new AdventureMovementState {CharacterId=1,CharacterGeneration=1,PositionRevision=10,Session=new string('a',32),LastSequence=5,
    PolicyId=AdventureEnvelope.MovementPolicy,PolicyVersion=1,NavigationSha256=AdventureEnvelope.NavigationHash,GsMap=100,ClientMap=10025,
    Position=new(63,0,78),Saved=true,Moving=false,Code=""};
var world = new AdventureWorldState {CharacterId=1,CharacterGeneration=1,Saved=true,GsMap=100,ClientMap=10025,
    PolicyId=movement.PolicyId,PolicyVersion=1,NavigationSha256=movement.NavigationSha256,Movement=movement,
    Self=new(){CharacterId=1,CharacterGeneration=1,Revision=10,Hp=100,MaxHp=100},
    Npcs=[new("martial-teacher","武师","npc_10094",new(66.9769f,0,79.5917f),180,false,true)]};
var training = new StarterTrainingState {CharacterId=1,CharacterGeneration=1,Revision=10,PositionRevision=10,MovementSession=movement.Session,
    PolicyId=StarterTrainingEnvelope.Policy,SourceCatalogSha256=StarterTrainingEnvelope.Catalog,Adopted=true,QuestAccepted=true,
    RequiredKills=3,AttackDamage=10,AttackCooldownMs=700,AttackRange=1.5,ServerUnixMs=10000,
    Targets=StarterTrainingEnvelope.Anchors.Select((position,i)=>new StarterTrainingTarget(i+1,1,"新手练功木桩",100,10025,position,30,30,false)).ToArray()};
TaskJournalPracticeNavigationResult Resolve(StarterStoryState? s=null, AdventureWorldState? w=null, AdventureMovementState? m=null, StarterTrainingState? t=null)=>
    TaskJournalPracticeNavigation.Resolve(s??story,273,w??world,m??movement,t??training);
void Deny(TaskJournalPracticeNavigationResult result,string label) => Check(!result.CanNavigate && result.Destination is null && result.Code.Length>0,label);
Check(StarterTrainingEnvelope.StateValid(training),"real legacy envelope admits fixture");
Check(TaskJournalModel.UsesPracticeTargets(task),"only accepted unfinished273 uses targets");
Check(TaskJournalModel.Contact(task,world.Npcs) is null,"unfinished273 no misleading teacher route");
Check(TaskJournalModel.Detail(task,world.Npcs).Contains("尚未击倒")&&TaskJournalModel.Detail(task,world.Npcs).Contains("不会自动攻击"),"objective intent explained");
var first=Resolve();Check(first.CanNavigate&&first.Destination!.TargetId==1&&first.Destination.Position==training.Targets[0].Position,"nearest living target1");
foreach(int target in Enumerable.Range(1,3)) {
    var origin=movement with{Position=training.Targets[target-1].Position};var w=world with{Movement=origin};
    Check(Resolve(w:w,m:origin).Destination?.TargetId==target,"each target nearest"+target);
}
var tie=movement with{Position=new(64.5f,0,77)};
Check(Resolve(w:world with{Movement=tie},m:tie).Destination?.TargetId==1,"exact nearest tie chooses lower ID");
Check(Resolve(w:world with{Movement=tie},m:tie,t:training with{Targets=training.Targets.Reverse().ToArray()}).Destination?.TargetId==1,"source array order does not break tie");
var dead1=training with {KillCount=1,Targets=training.Targets.Select(t=>t.TargetId==1?t with{Hp=0,DeathCredited=true}:t).ToArray()};
var oneKilled=story with{StarterTraining=story.StarterTraining! with{KillCount=1}};
Check(Resolve(s:oneKilled,t:dead1).Destination?.TargetId==2,"dead target excluded");
foreach(int missing in Enumerable.Range(1,3)) Deny(Resolve(t:training with{Targets=training.Targets.Where(t=>t.TargetId!=missing).ToArray()}),"despawn fails closed"+missing);
Deny(Resolve(t:training with{Targets=[]}),"zero targets safe");
Deny(TaskJournalPracticeNavigation.Resolve(story,273,world,movement,null),"missing targets safe");
foreach(int wrong in new[]{0,2,-1}) {
    Deny(Resolve(t:training with{CharacterGeneration=wrong}),"foreign/stale generation"+wrong);
    Deny(Resolve(t:training with{CharacterId=(uint)Math.Max(0,wrong)}),"foreign/zero owner"+wrong);
}
foreach(long revision in new[]{0L,9L,11L}) {
    Deny(Resolve(t:training with{Revision=revision}),"stale/future target revision"+revision);
    Deny(Resolve(t:training with{PositionRevision=revision}),"stale target movement"+revision);
    Deny(Resolve(s:story with{Revision=revision}),"stale displayed story"+revision);
    Deny(Resolve(w:world with{Self=world.Self with{Revision=revision}}),"stale world owner"+revision);
}
Deny(Resolve(t:training with{MovementSession=new string('b',32)}),"stale target movement session");
Deny(Resolve(t:training with{PolicyId="unknown"}),"unknown target policy");
Deny(Resolve(t:training with{SourceCatalogSha256=new string('0',64)}),"wrong source catalog");
Deny(Resolve(t:training with{Adopted=false,QuestAccepted=false}),"unadopted targets");
Deny(Resolve(t:training with{QuestAccepted=false,QuestCompleted=true}),"completed target scope");
Deny(Resolve(t:training with{Targets=training.Targets.Select(t=>t.TargetId==1?t with{Generation=2}:t).ToArray()}),"retired target generation");
foreach(int foreignMap in new[]{204,0,-1}) {
    Deny(Resolve(t:training with{Targets=training.Targets.Select(t=>t.TargetId==1?t with{GsMap=foreignMap}:t).ToArray()}),"foreign target GSmap"+foreignMap);
    Deny(Resolve(w:world with{GsMap=foreignMap}),"foreign world GSmap"+foreignMap);
}
Deny(Resolve(t:training with{Targets=training.Targets.Select(t=>t.TargetId==1?t with{ClientMap=10007}:t).ToArray()}),"blocked map target rejected");
Deny(Resolve(t:training with{Targets=training.Targets.Select(t=>t.TargetId==1?t with{Position=new(float.NaN,0,0)}:t).ToArray()}),"NaN target rejected");
Deny(Resolve(t:training with{Targets=training.Targets.Select(t=>t.TargetId==1?t with{Position=new(640,0,780)}:t).ToArray()}),"unverified location rejected");
Deny(Resolve(t:training with{Targets=training.Targets.Select(t=>t.TargetId==1?t with{Hp=0,DeathCredited=false}:t).ToArray()}),"incoherent death rejected");
Deny(Resolve(t:training with{Targets=[training.Targets[0],training.Targets[0],training.Targets[2]]}),"duplicate target rejected");
Deny(Resolve(w:world with{Saved=false}),"unsaved world rejected");
Deny(Resolve(w:world with{Movement=null}),"world position absent");
Deny(Resolve(w:world with{Self=world.Self with{Hp=0}}),"dead player no route");
Deny(Resolve(m:movement with{Moving=true}),"moving origin rejected");
Deny(Resolve(m:movement with{Saved=false}),"unsaved origin rejected");
Deny(Resolve(m:movement with{Code="path_failed"}),"movement failure rejected");
Deny(Resolve(m:movement with{Position=new(float.PositiveInfinity,0,0)}),"nonfinite origin rejected");
Deny(Resolve(w:world with{Movement=movement with{LastSequence=6}}),"world sequence changed");
Deny(Resolve(w:world with{Movement=movement with{Position=new(63,0,79)}}),"world origin differs");
Deny(Resolve(w:world with{Movement=movement with{Session=new string('b',32)}}),"world session differs");
Deny(Resolve(s:story with{StarterTraining=null}),"no authoritative story objective");
Deny(Resolve(s:story with{StarterTraining=story.StarterTraining! with{KillCount=1}}),"cross-snapshot credit mismatch");
Deny(Resolve(s:story with{StarterTraining=story.StarterTraining! with{RequiredKills=4}}),"invented required kills rejected");
var doneTask=task with{ObjectiveMet=true};var doneTraining=training with{KillCount=3,TriggerCompleted=true,Targets=training.Targets.Select(t=>t with{Hp=0,DeathCredited=true}).ToArray()};
var done=story with{Tasks=[doneTask],StarterTraining=story.StarterTraining! with{KillCount=3,TriggerCompleted=true}};
Check(!TaskJournalModel.UsesPracticeTargets(doneTask)&&TaskJournalModel.Contact(doneTask,world.Npcs)?.Key=="martial-teacher","3of3 routes teacher");
Deny(Resolve(s:done,t:doneTraining),"completed objective never redirects to dead target");
Deny(Resolve(t:doneTraining),"stale unmet goal with all dead targets safe");
var completed=doneTask with{Completed=true,Accepted=false};Check(TaskJournalModel.Contact(completed,world.Npcs) is null,"completed history no repeat route");
Check(!TaskJournalModel.UsesPracticeTargets(task with{Accepted=false}),"unaccepted273 unchanged");
Check(!TaskJournalModel.UsesPracticeTargets(task with{TaskId=279}),"rabbit quest deliberately unchanged");
Deny(Resolve(s:story with{Tasks=[task,task]}),"duplicate displayed task rejected");
string before=JsonSerializer.Serialize(new{story,world,movement,training});
for(int i=0;i<100;i++) Check(Resolve().Destination==first.Destination,"repeated read is deterministic"+i);
Check(before==JsonSerializer.Serialize(new{story,world,movement,training}),"selection cannot attack credit move or reward");
// An explicit second click after refreshed death data resolves a new target;
// neither this function nor refresh holds a deferred movement/attack callback.
Check(Resolve(s:oneKilled,t:dead1).Destination?.TargetId!=first.Destination!.TargetId,"fresh click never reuses dead destination");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_MODEL_ONLY",assertions,sourceTask=273,automaticAttack=false,questOrRewardMutation=false,controllerRuntime="NOT_RUN",godotOrNative="NOT_RUN"}));
