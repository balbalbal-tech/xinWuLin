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
  string config=Path.Combine(args[0],"config/new-configured-world"),dir=Path.GetFullPath(args[1]);Check("fresh pure boundary",!Directory.Exists(dir));Directory.CreateDirectory(dir);
  var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));var bytes=File.ReadAllBytes(Path.Combine(config,"talk-family-source-deployment.v1.json"));using var doc=JsonDocument.Parse(bytes);Deployment=XinWuLin.GenericNewQuest.Deployment.Load(bytes,XinWuLin.GenericNewQuest.Policy.HashText(System.Text.Encoding.UTF8.GetString(bytes)),doc.RootElement.GetProperty("registrySha256").GetString()!);
  Creation=S.OrdinaryGenericFreshCreationPolicy.Create(2);string final;
  using(var f=new Fixture(Path.Combine(dir,"career2"),policy,registry,1))
  {
   var r=f.Store.Read();Check("normal fresh career2 HP100 no XP items",r.Quest.Genesis.CareerEnum==2&&r.PlayerLife!.Hp==100&&r.TotalExperience==0&&r.Inventory.Count==0);using var raw=JsonDocument.Parse(f.Store.ReadCommittedBytes());Check("schema12 ordinary root",raw.RootElement.GetProperty("schemaVersion").GetInt32()==12);
   var w=new QuestWorld(f);w.Refresh();f.Store.AttachGeneric(f.Lease,r,w,w);var q=Deployment.Get(1204);
   void Act(XinWuLin.GenericNewQuest.ActionKind a,XinWuLin.GenericNewQuest.NpcIdentity n){w.Refresh();var before=f.Store.Read();var cap=f.Store.PrepareGeneric(f.Lease,before,1204,a,n);Check("actual generic "+a,f.Store.ConfirmGeneric(f.Lease,before,cap).Status=="Applied");}
   Act(XinWuLin.GenericNewQuest.ActionKind.Accept,q.Publishers[0]);r=f.Store.Read();w.Refresh();var stale=f.Store.PrepareGeneric(f.Lease,r,1204,XinWuLin.GenericNewQuest.ActionKind.Talk,q.TalkTargets[0]);f.Store.DamageOrdinaryPlayer(f.Lease,r,r.PlayerLife!.LifeSequence,r.PlayerLife.HealthRevision,25);
   Reject("damage invalidates prepared whole-root capability",()=>f.Store.ConfirmGeneric(f.Lease,f.Store.Read(),stale));Check("stale confirm no XP",f.Store.Read().TotalExperience==0);
   Act(XinWuLin.GenericNewQuest.ActionKind.Talk,q.TalkTargets[0]);Act(XinWuLin.GenericNewQuest.ActionKind.Submit,q.Verifiers[0]);r=f.Store.Read();Check("reward once same root preserves HP inventory",r.TotalExperience==70&&r.PlayerLife!.Hp==75&&r.Inventory.Count==0&&r.Quest.Experience==0);
   Reject("generic70 cannot skip actual1201 and1202 receipts for1203",()=>f.Store.PrepareQuest1203Action(f.Lease,r,S.GuideAction.Accept,new S.GuideWorldFence(r.Position,r.ConnectionGeneration,true),null));
   Check("rejected1203 preserves generic70 HP75 root",f.Store.Read().AggregateSha256==r.AggregateSha256);
   Reject("duplicate submit cannot reward twice",()=>f.Store.PrepareGeneric(f.Lease,r,1204,XinWuLin.GenericNewQuest.ActionKind.Submit,q.Verifiers[0]));
   var g=r.GenericRoot;f.Move(.1);Check("ordinary pose preserves generic reward",JsonSerializer.Serialize(f.Store.Read().GenericRoot)==JsonSerializer.Serialize(g)&&f.Store.Read().TotalExperience==70);
   r=f.Store.Read();f.Store.DamageOrdinaryPlayer(f.Lease,r,r.PlayerLife!.LifeSequence,r.PlayerLife.HealthRevision,75);r=f.Store.Read();Reject("dead prepare rejected",()=>f.Store.PrepareGeneric(f.Lease,r,1204,XinWuLin.GenericNewQuest.ActionKind.Submit,q.Verifiers[0]));Check("dead retains generic reward",r.TotalExperience==70&&r.PlayerLife!.Hp==0);final=r.AggregateSha256;
  }
  using(var reopened=S.FreshCombatQuestStore.OpenOrdinaryGeneric(Path.Combine(dir,"career2"),policy,registry,Deployment,Creation)){
   Check("both history validators cold recover dead generic root",reopened.Read().AggregateSha256==final&&reopened.Read().TotalExperience==70&&reopened.Read().PlayerLife!.Hp==0);
   var root=reopened.Read();var lease=reopened.BindAuthenticatedOwner(root.CharacterId);Reject("dead reconnect Attach deferred without invented Alive",()=>reopened.AttachGeneric(lease,root,null!,null!));Check("dead attach leaves exact root",reopened.Read().AggregateSha256==final);
  }
  Reject("invalid career0 normal creation rejected",()=>S.OrdinaryGenericFreshCreationPolicy.Create(0));
  Reject("invalid career3 normal creation rejected",()=>S.OrdinaryGenericFreshCreationPolicy.Create(3));
  Reject("wrong creation career cannot reopen",()=>{using var s=S.FreshCombatQuestStore.OpenOrdinaryGeneric(Path.Combine(dir,"career2"),policy,registry,Deployment,S.OrdinaryGenericFreshCreationPolicy.Create());});
  Creation=S.OrdinaryGenericFreshCreationPolicy.Create();using(var f=new Fixture(Path.Combine(dir,"career1"),policy,registry,1)){var w=new QuestWorld(f);w.Refresh();f.Store.AttachGeneric(f.Lease,f.Store.Read(),w,w);Reject("defaultCareer1 cannot accept1204",()=>f.Store.PrepareGeneric(f.Lease,f.Store.Read(),1204,XinWuLin.GenericNewQuest.ActionKind.Accept,Deployment.Get(1204).Publishers[0]));Check("default stays Career1 XP0",f.Store.Read().Quest.Genesis.CareerEnum==1&&f.Store.Read().TotalExperience==0);}
  Console.WriteLine($"PASS TOTAL {Names.Count} PURE_STORE_GENERIC_ACTUAL_SOURCE_PERMISSIVE_CONTACT_NOT_HOST");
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
