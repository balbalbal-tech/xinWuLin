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
 static void Main(string[] args)
 {
  string config=Path.Combine(args[0],"config/new-configured-world"),dir=Path.GetFullPath(args[1]);Check("fresh heading-only fixture",!Directory.Exists(dir));
  var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));
  string hash="";double heading=0;uint entity=0;long poseRevision=0;int mapPayloadCount=0;
  using(var f=new Fixture(dir,policy,registry,1))
  {
   Check("legitimate hit creates damaged health before turn",f.Hit().Code=="Committed"&&f.Target.Hp==75);
   var before=f.Store.Read();var bytes=f.Store.ReadCommittedBytes();var source=f.Target.Identity;var initial=f.Pose;heading=(initial.Heading+90)%360;entity=source.EntityId;var turned=initial with{Heading=heading};mapPayloadCount=Directory.GetFiles(dir,"map-*.json").Length;
   f.Put(turned);var after=f.Store.Read();
   Check("heading only commits pose revision",after.OrdinaryPoses!.PoseRevision==before.OrdinaryPoses!.PoseRevision+1&&after.StoreRevision==before.StoreRevision+1);
   Check("coordinates and idle preserved",f.Pose.X==initial.X&&f.Pose.Y==initial.Y&&f.Pose.Z==initial.Z&&!f.Pose.Moving&&f.Pose.Heading==heading);
   Check("all non-pose aggregate fields byte-preserved",Preserved(bytes)==Preserved(f.Store.ReadCommittedBytes()));
   Check("source identity and damaged HP unchanged",f.Target.Identity==source&&f.Target.Hp==75);
   Check("no extra health payload created",Directory.GetFiles(dir,"map-*.json").Length==mapPayloadCount);
   Check("same-root sparse heading entry present",after.OrdinaryPoses.Entries.Single().Heading==heading);
   f.Put(turned);Check("identical heading no-op exact root",f.Store.Read().AggregateSha256==after.AggregateSha256);
   Reject("stale pose heading rejected",()=>f.Store.CommitOrdinaryPoses(f.Lease,f.Journal,after,before.OrdinaryPoses.PoseRevision,[turned with{Heading=heading+1}]));
   f.Geometry.Movement=false;Reject("denied zero-length geometry rejects turn",()=>f.Put(turned with{Heading=heading+1}));f.Geometry.Movement=true;
   Reject("nonfinite heading rejected",()=>f.Put(turned with{Heading=double.NaN}));
   Check("failed turns preserve exact root",f.Store.Read().AggregateSha256==after.AggregateSha256);
   f.Put(initial);Check("return source heading removes sparse override",f.Store.Read().OrdinaryPoses!.Entries.IsEmpty&&f.Store.Read().OrdinaryPoses!.PoseRevision==after.OrdinaryPoses.PoseRevision+1&&f.Target.Hp==75);
   f.Put(turned);var last=f.Store.Read();hash=last.AggregateSha256;poseRevision=last.OrdinaryPoses!.PoseRevision;
   f.Store.VerifyHistoryBytes();Check("pure turns validate full history",true);
  }
  using(var store=S.FreshCombatQuestStore.OpenOrdinaryPlayerLife(dir,policy,registry))
  {
   var root=store.Read();var target=root.Combat!.Targets.Single(t=>t.Identity.EntityId==entity);
   Check("cold reopen preserves exact heading and HP",root.AggregateSha256==hash&&root.OrdinaryPoses!.PoseRevision==poseRevision&&store.ReadOrdinaryPose(root,target).Heading==heading&&target.Hp==75);
   var lease=store.BindAuthenticatedOwner(root.CharacterId);var pos=root.Position with{MapEpoch=root.Position.MapEpoch+1,Revision=root.Position.Revision+1};var geometry=new Geometry();
   using var journal=store.PrepareMapEntry(lease,root,()=>new(root.CharacterId,2,pos,true),geometry);
   using var core=C.WorldCombatCore.RestoreCommitted(C.CombatMapRegistry.ForMap(registry,1),root.CharacterId,pos.MapEpoch,journal,geometry,new Clock());
   var resumed=store.Read();target=core.Snapshot().Targets.Single(t=>t.Identity.EntityId==entity);
   Check("new epoch resets source heading idle pose1",resumed.OrdinaryPoses!.PoseRevision==1&&resumed.OrdinaryPoses.Entries.IsEmpty&&store.ReadOrdinaryPose(resumed,target).Heading==target.Identity.Heading&&!store.ReadOrdinaryPose(resumed,target).Moving);
   Check("entry heading reset does not heal or change life",target.Hp==75&&target.Generation==1&&resumed.PlayerLife==root.PlayerLife);
   store.VerifyHistoryBytes();Check("reset history validates",true);
  }
  using(var store=S.FreshCombatQuestStore.OpenOrdinaryPlayerLife(dir,policy,registry)){store.VerifyHistoryBytes();Check("second cold reopen keeps source heading",store.Read().OrdinaryPoses!.Entries.IsEmpty);}
  File.WriteAllText(Path.Combine(Path.GetDirectoryName(dir)!,"result.json"),JsonSerializer.Serialize(new{status="PASS",scope="pure Store/Core heading-only, permissive test geometry; not Host/native navigation/Main",checks=Names.Count,names=Names},new JsonSerializerOptions{WriteIndented=true}));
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
   Store=open?S.FreshCombatQuestStore.OpenOrdinaryPlayerLife(directory,policy,registry,fault):S.FreshCombatQuestStore.CreateOrdinaryPlayerLife(directory,policy,new((int)map,1,0,row.X,row.Y,row.Z),registry);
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
