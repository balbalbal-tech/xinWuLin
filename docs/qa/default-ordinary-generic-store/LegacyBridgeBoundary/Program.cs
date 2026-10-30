using System.Text.Json;
using System.Text.Json.Nodes;
using S=XinWuLin.All31ManualLevel.Persistence;
using C=XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
static class Program
{
 static readonly List<string> Names=[];
 static void Check(string name,bool value){if(!value)throw new Exception(name);Names.Add(name);Console.WriteLine($"PASS {Names.Count} {name}");}
 static void Reject(string name,Action action){try{action();}catch(Exception e)when(e is InvalidOperationException or InvalidDataException){Check(name,true);return;}throw new Exception("accepted:"+name);}
 static string Preserved(byte[] bytes){var n=JsonNode.Parse(bytes)!.AsObject();n.Remove("storeRevision");n.Remove("ordinaryPoses");return n.ToJsonString();}
 static XinWuLin.GenericNewQuest.Deployment Deployment=null!;
 static S.OrdinaryGenericFreshCreationPolicy Creation=null!;
 sealed class QuestWorld(Fixture f):XinWuLin.GenericNewQuest.ITrustedWorld,XinWuLin.GenericNewQuest.IMonotonicClock
 {
  public long Milliseconds=>1000;
  XinWuLin.GenericNewQuest.WorldContext cached=null!;
  public void Refresh(){var r=f.Store.Read();cached=new(r.CharacterId,r.ConnectionGeneration,(uint)r.Position.MapId,r.Position.MapEpoch,r.Position.Revision,r.DerivedLevel,r.Quest.Genesis.CareerEnum,r.Quest.Genesis.Sect,0,0,r.PlayerLife!.Hp>0);}
  public XinWuLin.GenericNewQuest.WorldContext Read()=>cached;
  public bool IsContact(XinWuLin.GenericNewQuest.NpcIdentity n)=>n.MapId==f.Position.MapId;
 }
 static void Main(string[] args)
 {
  string config=Path.Combine(args[0],"config/new-configured-world"),dir=Path.GetFullPath(args[1]);Check("fresh actual legacy boundary",!Directory.Exists(dir));var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));var bytes=File.ReadAllBytes(Path.Combine(config,"talk-family-source-deployment.v1.json"));using var doc=JsonDocument.Parse(bytes);Deployment=XinWuLin.GenericNewQuest.Deployment.Load(bytes,XinWuLin.GenericNewQuest.Policy.HashText(System.Text.Encoding.UTF8.GetString(bytes)),doc.RootElement.GetProperty("registrySha256").GetString()!);Creation=S.OrdinaryGenericFreshCreationPolicy.Create();string final;
  using(var f=new Fixture(dir,policy,registry,1))
  {
   foreach(var action in new[]{QuestAction.Accept,QuestAction.Talk,QuestAction.Submit})
   {
    var npc=action==QuestAction.Accept?policy.Publisher:policy.Verifier;f.MoveOwner(npc.Position.X,npc.Position.Z);var s=f.Store.Read();var req=new Request{SchemaVersion=1,QuestId=1201,Action=action,OperationId=Guid.NewGuid().ToString("N"),ExpectedRevision=s.Quest.Revision,MapId=1,Epoch=f.Position.MapEpoch,Generation=1,EntityId=npc.EntityId,SpawnId=npc.SpawnId,PrototypeId=npc.PrototypeId,SourceRecordSha256=npc.SourceRecordSha256,ConditionIndex=action==QuestAction.Talk?0:-1,DialogueGroupId=action==QuestAction.Talk?1201200u:0};var ctx=new TrustedWorldContext(1,f.Position.MapEpoch,1,s.Position.Point,npc,s.Inventory);var outcome=QuestModel.Apply(policy,s.Quest,req,ctx);Check("actual1201 "+action,outcome.Success);f.Store.CommitQuest(s,outcome);
   }
   Check("actual1201 receipt XP70",f.Store.Read().TotalExperience==70);var s0=f.Store.Read();f.Store.ActivateQuest1202(f.Lease,s0,new(Guid.NewGuid().ToString("N"),S.FreshCombatQuestStore.Quest1202SourceSha256,policy.Verifier,1,f.Position.MapEpoch));
   long sequence=0;foreach(var t in f.Core.Snapshot().Targets.Where(t=>t.Identity.PrototypeId==1087).Take(3).ToArray())
   {
    f.MoveOwner(t.Identity.X,t.Identity.Z);for(int i=0;i<4;i++){f.Clock.Advance(800);var target=f.Core.Snapshot().Targets.Single(v=>v.Identity.EntityId==t.Identity.EntityId);var result=f.Core.AttackAtRuntimePose(f.Owner,new(++sequence,1,f.Position.MapEpoch,f.Position.Revision,t.Identity.EntityId,target.Generation,target.Revision),f.Store.Read().OrdinaryPoses!.PoseRevision);Check("actualkill hit "+sequence,result.Code=="Committed");}
   }
   Check("three committed kills ready",f.Store.Read().KillQuest.Count==3);f.MoveOwner(policy.Verifier.Position.X,policy.Verifier.Position.Z);var contact=new S.TrustedQuest1202Activation(Guid.NewGuid().ToString("N"),S.FreshCombatQuestStore.Quest1202SourceSha256,policy.Verifier,1,f.Position.MapEpoch);var before=f.Store.Read();var cap=f.Store.PrepareQuest1202Submit(f.Lease,before,contact);f.Store.SubmitQuest1202(f.Lease,before,cap);Check("actual1202 receipt total270",f.Store.Read().TotalExperience==270);
   foreach(var action in new[]{S.GuideAction.Accept,S.GuideAction.Explore,S.GuideAction.Submit})
   {
    double x=action==S.GuideAction.Accept?-26.689899444580078:action==S.GuideAction.Explore?-34.79999923706055:-27.14739990234375,z=action==S.GuideAction.Accept?-26.454599380493164:action==S.GuideAction.Explore?-10.699999809265137:0.3445959985256195;f.MoveOwner(x,z);var s=f.Store.Read();bool accept=action==S.GuideAction.Accept;uint spawn=accept?13420u:13548u;S.TrustedGuideNpc? npc=action==S.GuideAction.Explore?null:new(100000000+spawn,spawn,accept?1002u:1067u,"Npc","creature_spawn",accept?"4afaf8687a00c1e56a65e732041631b229408b7b9f2c679ef1b576b7122b2fa4":"67b43b9122fb5dc96479ac8d2cf5a0bc1ae2c7ff412d29c4f8134e122554dc94",1,f.Position.MapEpoch,1,true);var world=new S.GuideWorldFence(s.Position,s.ConnectionGeneration,true);var g=f.Store.PrepareQuest1203Action(f.Lease,s,action,world,npc);f.Store.ConfirmQuest1203(f.Lease,s,g,world,npc);Check("actual1203 "+action,true);
   }
   var last=f.Store.Read();Check("one legacy XP authority total920 HP100 genericnull",last.TotalExperience==920&&last.PlayerLife!.Hp==100&&last.GenericRoot is null&&last.Inventory.Count==0);final=last.AggregateSha256;
  }
  using(var s=S.FreshCombatQuestStore.OpenOrdinaryGeneric(dir,policy,registry,Deployment,Creation))Check("schema12 cold legacy receipts exact",s.Read().AggregateSha256==final&&s.Read().TotalExperience==920);
  Console.WriteLine($"PASS TOTAL {Names.Count} PURE_STORE_ACTUAL_LEGACY_CHAIN_FAKE_GEOMETRY_CLOCK_NOT_HOST");
 }
 sealed class Clock:TimeProvider {long now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>now;public void Advance(long value)=>now+=value;}
 sealed class Geometry:C.IServerHitGeometry,C.IServerOrdinaryMovementGeometry {public bool Hit=true,Movement=true;public Action? HitCallback;public bool Admits(C.HitSegment segment){var call=HitCallback;HitCallback=null;call?.Invoke();return Hit;}public bool AdmitsOrdinaryStep(C.HitSegment step)=>Movement;}
 sealed class Fault(QuestStoreFaultPoint target):IQuestStoreFaultInjector {public bool Armed;public void Hit(QuestStoreFaultPoint point){if(Armed&&point==target){Armed=false;throw new IOException("controlled pose publication fault");}}}
 sealed class Fixture:IDisposable
 {
  public readonly S.FreshCombatQuestStore Store;public readonly S.AggregateLease Lease;public readonly S.MapJournal Journal;public readonly C.WorldCombatCore Core;public readonly C.WorldCombatCore.OwnerHandle Owner;public readonly Geometry Geometry=new();public readonly Clock Clock=new();public QuestWorldPosition Position;readonly uint id;long sequence;
  public Fixture(string directory,PinnedPolicy policy,All31Registry registry,uint map,bool open=false,IQuestStoreFaultInjector? fault=null)
  {
   var registryMap=C.CombatMapRegistry.ForMap(registry,map);var row=registryMap.Monsters.Values.OrderBy(r=>r.EntityId).First(r=>r.Respawn);id=row.EntityId;
   Store=open?S.FreshCombatQuestStore.OpenOrdinaryPlayerLife(directory,policy,registry,fault):S.FreshCombatQuestStore.CreateOrdinaryGeneric(directory,policy,new((int)map,1,0,row.X,row.Y,row.Z),registry,Deployment,Creation);
   var before=Store.Read();Lease=Store.BindAuthenticatedOwner(before.CharacterId);Position=new((int)map,before.Position.MapEpoch+1,before.Position.Revision+1,row.X,row.Y,row.Z);
   Journal=Store.PrepareMapEntry(Lease,before,()=>new(before.CharacterId,open?2:1,Position,Store.Read().PlayerLife!.Hp>0),Geometry);
   Core=open?C.WorldCombatCore.RestoreCommitted(registryMap,before.CharacterId,Position.MapEpoch,Journal,Geometry,Clock):C.WorldCombatCore.CreateFresh(registryMap,registryMap.Monsters.Values.Select(r=>new C.RuntimeMonsterObservation(r,1,true)).ToArray(),Position.MapEpoch,before.CharacterId,Journal,Geometry,Clock);
   Owner=Core.BindAuthenticatedOwner(before.CharacterId);Core.UpdateOwner(Owner,map,Position.MapEpoch,Position.Revision,Position.X,Position.Z,true);
  }
  public C.TargetState Target=>Core.Snapshot().Targets.Single(t=>t.Identity.EntityId==id);
  public S.OrdinaryTargetPose Pose=>Store.ReadOrdinaryPose(Store.Read(),Target);
  public C.AttackIntent Intent()=>new(++sequence,(uint)Position.MapId,Position.MapEpoch,Position.Revision,id,Target.Generation,Target.Revision);
  public C.AttackOutcome Hit()=>Core.AttackAtRuntimePose(Owner,Intent(),Store.Read().OrdinaryPoses!.PoseRevision);
  public void Put(S.OrdinaryTargetPose pose){var s=Store.Read();Store.CommitOrdinaryPoses(Lease,Journal,s,s.OrdinaryPoses!.PoseRevision,[pose]);}
  public S.OrdinaryTargetPose Move(double dx){var p=Pose with{X=Pose.X+dx,Moving=true};Put(p);return p;}
  public void MoveOwner(double x,double z){Position=Position with{Revision=Position.Revision+1,X=x,Z=z};Store.UpdateWorld(Lease,Store.Read(),Position);Core.UpdateOwner(Owner,(uint)Position.MapId,Position.MapEpoch,Position.Revision,x,z,true);}
  public void Dispose(){Core.Dispose();Journal.Dispose();Store.Dispose();}
 }
}
