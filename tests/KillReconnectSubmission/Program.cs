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
 static XinWuLin.GenericNewQuest.Deployment Deployment=null!;
 static S.OrdinaryGenericFreshCreationPolicy Creation=null!;
 sealed class QuestWorld(Fixture f):XinWuLin.GenericNewQuest.ITrustedWorld,XinWuLin.GenericNewQuest.IMonotonicClock
 {
  public long Milliseconds{get;set;}=1000;
  XinWuLin.GenericNewQuest.WorldContext cached=null!;
  public void Refresh(){var r=f.Store.Read();cached=new(r.CharacterId,r.ConnectionGeneration,(uint)r.Position.MapId,r.Position.MapEpoch,r.Position.Revision,r.DerivedLevel,r.Quest.Genesis.CareerEnum,r.Quest.Genesis.Sect,0,0,r.PlayerLife!.Hp>0);}
  public XinWuLin.GenericNewQuest.WorldContext Read()=>cached;
  public bool IsContact(XinWuLin.GenericNewQuest.NpcIdentity n)=>n.MapId==f.Position.MapId;
 }
 static void Main(string[] args)
 {
  if(args.Length!=3)throw new ArgumentException("config directory, nonexistent isolated Store, source deployment required");
  string config=args[0],dir=args[1];Check("fresh directory",!Directory.Exists(dir));
  var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));var bytes=File.ReadAllBytes(args[2]);using var doc=JsonDocument.Parse(bytes);Deployment=XinWuLin.GenericNewQuest.Deployment.Load(bytes,XinWuLin.GenericNewQuest.Policy.HashText(System.Text.Encoding.UTF8.GetString(bytes)),doc.RootElement.GetProperty("registrySha256").GetString()!);Creation=S.OrdinaryGenericFreshCreationPolicy.Create(2);
  void Act(Fixture f,QuestWorld w,uint id,XinWuLin.GenericNewQuest.ActionKind a,XinWuLin.GenericNewQuest.NpcIdentity npc){w.Refresh();var r=f.Store.Read();var cap=f.Store.PrepareGeneric(f.Lease,r,id,a,npc);Check("source action "+id+" "+a,f.Store.ConfirmGeneric(f.Lease,r,cap).Status=="Applied");}
  using(var f=new Fixture(dir,policy,registry,1)){
   var w=new QuestWorld(f);w.Refresh();f.Store.AttachGeneric(f.Lease,f.Store.Read(),w,w);var talk=Deployment.Get(1204);var kill=Deployment.Get(1205);
   Reject("Guide1206 cannot bypass1205 prerequisite",()=>f.Store.PrepareGeneric(f.Lease,f.Store.Read(),1206,XinWuLin.GenericNewQuest.ActionKind.Accept,Deployment.Get(1206).Publishers[0]));
   Act(f,w,1204,XinWuLin.GenericNewQuest.ActionKind.Accept,talk.Publishers[0]);Act(f,w,1204,XinWuLin.GenericNewQuest.ActionKind.Talk,talk.TalkTargets[0]);Act(f,w,1204,XinWuLin.GenericNewQuest.ActionKind.Submit,talk.Verifiers[0]);Check("actual70 prerequisite",f.Store.Read().TotalExperience==70);
   var ids=kill.KillTargets.Take(4).Select(t=>checked((uint)t.EntityId)).ToArray();f.Kill(ids[0]);w.Refresh();f.Store.ReconcileGenericCommittedDeaths(f.Lease,f.Store.Read());Check("preaccept ordinary runtime death no credit",f.Store.Read().GenericRoot!.Transaction.After.Deaths.Length==0);
   long floor=f.Store.Read().StoreRevision;Act(f,w,1205,XinWuLin.GenericNewQuest.ActionKind.Accept,kill.Publishers[0]);Check("accept exact before root floor",f.Store.Read().GenericRoot!.Transaction.After.Quests.Single(q=>q.QuestId==1205).AcceptedDeathFloor==floor);
   f.Kill(ids[1]);w.Refresh();f.Store.ReconcileGenericCommittedDeaths(f.Lease,f.Store.Read());Check("moved runtime death once",f.Store.Read().GenericRoot!.Transaction.After.Deaths.Length==1);
   var stable=f.Store.Read().AggregateSha256;w.Refresh();f.Store.ReconcileGenericCommittedDeaths(f.Lease,f.Store.Read());Check("repeat reconcile no root",f.Store.Read().AggregateSha256==stable);
   f.Clock.Advance(30001);f.Core.Tick(f.Position.MapEpoch);f.Kill(ids[1]);Check("same entity actual generation2 new lethal",f.Target.Generation==2&&f.Target.Hp==0);f.Kill(ids[2]);Check("two committed deaths pending not fabricated progress",f.Store.Read().GenericRoot!.Transaction.After.Deaths.Length==1&&f.Store.Read().KillQuest.Deaths.Length==4);
   var living=f.Store.Read();f.Store.DamageOrdinaryPlayer(f.Lease,living,living.PlayerLife!.LifeSequence,living.PlayerLife.HealthRevision,100);w.Refresh();var dead=f.Store.Read();Reject("dead pending reconciliation rejected",()=>f.Store.ReconcileGenericCommittedDeaths(f.Lease,dead));Check("dead no fabricated credit or root",f.Store.Read().AggregateSha256==dead.AggregateSha256);
  }
  using(var f=new Fixture(dir,policy,registry,1,true)){
   Check("cold open preserves pending floor and one credit",f.Store.Read().GenericRoot!.Transaction.After.Deaths.Length==1&&f.Store.Read().PlayerLife!.Hp==0);var w=new QuestWorld(f);w.Refresh();Reject("dead reconnect defers first attach",()=>f.Store.AttachGeneric(f.Lease,f.Store.Read(),w,w));var dead=f.Store.Read();f.Store.ReviveOrdinaryPlayer(f.Lease,dead,dead.PlayerLife!.LifeSequence,dead.PlayerLife.HealthRevision,dead.PlayerLife.DeathNonce!,f.Position);w.Refresh();f.Store.AttachGeneric(f.Lease,f.Store.Read(),w,w);var r=f.Store.Read();var g=r.GenericRoot!.Transaction.After;Check("new connection replays exactly two missed runtime deaths",g.Deaths.Length==3&&g.Quests.Single(q=>q.QuestId==1205).Progress==3);Check("sameentity generation1 and2 distinct credits",g.Deaths.Select(d=>d.Evidence.DeathId).Distinct().Count()==3&&g.Deaths.GroupBy(d=>d.Evidence.Identity.EntityId).Any(v=>v.Count()==2));Check("preaccept death still excluded",g.Deaths.All(d=>d.Evidence.ServerSequence>g.Quests.Single(q=>q.QuestId==1205).AcceptedDeathFloor));
   Act(f,w,1205,XinWuLin.GenericNewQuest.ActionKind.Submit,Deployment.Get(1205).Verifiers[0]);
   var submitted=f.Store.Read();w.Refresh();Reject("completed task cannot prepare second reward",()=>f.Store.PrepareGeneric(f.Lease,f.Store.Read(),1205,XinWuLin.GenericNewQuest.ActionKind.Submit,Deployment.Get(1205).Verifiers[0]));Check("duplicate submit preparation leaves root unchanged",ReferenceEquals(submitted,f.Store.Read()));Check("single200 total270 HP100",f.Store.Read().TotalExperience==270&&f.Store.Read().PlayerLife!.Hp==100);
   var hash=f.Store.Read().AggregateSha256;w.Refresh();f.Store.ReconcileGenericCommittedDeaths(f.Lease,f.Store.Read());Check("completed replay unchanged",f.Store.Read().AggregateSha256==hash);
  }
  using(var opened=S.FreshCombatQuestStore.OpenOrdinaryGeneric(dir,policy,registry,Deployment,Creation)){Check("final cold dual history exact270",opened.Read().TotalExperience==270&&opened.Read().GenericRoot!.Transaction.After.Deaths.Length==3);
   var g=opened.Read().GenericRoot!.Transaction.After;
   Check("cold exact two unique source receipts",g.Rewards.Length==2&&g.Rewards.Select(x=>x.ReceiptId).Distinct().Count()==2&&g.Rewards.Single(x=>x.QuestId==1204).Experience==70&&g.Rewards.Single(x=>x.QuestId==1205).Experience==200);
   Check("cold source1205 completed once",g.Quests.Single(x=>x.QuestId==1205).Phase==XinWuLin.GenericNewQuest.QuestPhase.Completed&&g.Quests.Single(x=>x.QuestId==1205).Progress==3);
   opened.VerifyHistoryBytes();Check("real complete persisted history verified",!opened.IsFaulted);}
  Console.WriteLine($"PASS TOTAL {Names.Count} ACTUAL_STORE_CORE_RECONNECT_SUBMISSION_PERMISSIVE_CONTACT_GEOMETRY_TEST_CLOCK");
 }
 sealed class Clock:TimeProvider {long now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>now;public void Advance(long value)=>now+=value;}
 sealed class Geometry:C.IServerHitGeometry,C.IServerOrdinaryMovementGeometry {public bool Admits(C.HitSegment segment)=>true;public bool AdmitsOrdinaryStep(C.HitSegment step)=>true;}
 sealed class Fixture:IDisposable
 {
  public readonly S.FreshCombatQuestStore Store;public readonly S.AggregateLease Lease;public readonly S.MapJournal Journal;public readonly C.WorldCombatCore Core;public readonly C.WorldCombatCore.OwnerHandle Owner;public readonly Geometry Geometry=new();public readonly Clock Clock=new();public QuestWorldPosition Position;uint id;long sequence;
  public Fixture(string directory,PinnedPolicy policy,All31Registry registry,uint map,bool open=false)
  {
   var registryMap=C.CombatMapRegistry.ForMap(registry,map);var row=registryMap.Monsters.Values.OrderBy(r=>r.EntityId).First(r=>r.Respawn&&r.PrototypeId==1087);id=row.EntityId;
   Store=open?S.FreshCombatQuestStore.OpenOrdinaryGeneric(directory,policy,registry,Deployment,Creation):S.FreshCombatQuestStore.CreateOrdinaryGeneric(directory,policy,new((int)map,1,0,row.X,row.Y,row.Z),registry,Deployment,Creation);
   var before=Store.Read();Lease=Store.BindAuthenticatedOwner(before.CharacterId);Position=new((int)map,before.Position.MapEpoch+1,before.Position.Revision+1,row.X,row.Y,row.Z);
   Journal=Store.PrepareMapEntry(Lease,before,()=>new(before.CharacterId,before.ConnectionGeneration+1,Position,Store.Read().PlayerLife!.Hp>0),Geometry);
   Core=open?C.WorldCombatCore.RestoreCommitted(registryMap,before.CharacterId,Position.MapEpoch,Journal,Geometry,Clock):C.WorldCombatCore.CreateFresh(registryMap,registryMap.Monsters.Values.Select(r=>new C.RuntimeMonsterObservation(r,1,true)).ToArray(),Position.MapEpoch,before.CharacterId,Journal,Geometry,Clock);
   Owner=Core.BindAuthenticatedOwner(before.CharacterId);Core.UpdateOwner(Owner,map,Position.MapEpoch,Position.Revision,Position.X,Position.Z,Store.Read().PlayerLife!.Hp>0);
  }
  public void Select(uint value){id=value;var t=Target;MoveOwner(t.Identity.X,t.Identity.Z);}
  public void Kill(uint value){Select(value);Move(.4);for(int i=0;i<4;i++){Clock.Advance(800);var o=Hit();if(o.Code!="Committed")throw new Exception("hit "+o.Code);}}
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
