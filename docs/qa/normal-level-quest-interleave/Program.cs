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
  string config=args[0],source=args[1],dir=args[2];Check("new isolated clone directory",!Directory.Exists(dir));Directory.CreateDirectory(dir);
  var sourceFiles=Directory.GetFiles(source).Where(p=>Path.GetFileName(p)=="combat-quest.profile.json"||new[]{"commit-","state-","map-"}.Any(prefix=>Path.GetFileName(p).StartsWith(prefix,StringComparison.Ordinal))).ToArray();var originals=sourceFiles.ToDictionary(p=>p,p=>System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(p)));foreach(var path in sourceFiles)File.Copy(path,Path.Combine(dir,Path.GetFileName(path)));
  Check("production prefix byte identical without secrets leases",sourceFiles.All(p=>File.ReadAllBytes(p).SequenceEqual(File.ReadAllBytes(Path.Combine(dir,Path.GetFileName(p))))));
  var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));var bytes=File.ReadAllBytes(args[3]);using var doc=JsonDocument.Parse(bytes);Deployment=XinWuLin.GenericNewQuest.Deployment.Load(bytes,XinWuLin.GenericNewQuest.Policy.HashText(System.Text.Encoding.UTF8.GetString(bytes)),doc.RootElement.GetProperty("registrySha256").GetString()!);Creation=S.OrdinaryGenericFreshCreationPolicy.Create(2);string reward="",quest="",final="";
  using(var f=new Fixture(dir,policy,registry,1,true)){
   var w=new QuestWorld(f);w.Refresh();f.Store.AttachGeneric(f.Lease,f.Store.Read(),w,w);var r=f.Store.Read();Check("actual existing source receipts270 no fabricated XP",r.TotalExperience==270&&r.DerivedLevel==1&&r.SpentExperience==0&&r.GenericRoot!.Transaction.After.Rewards.Length==2);reward=JsonSerializer.Serialize(r.GenericRoot!.Transaction.After.Rewards);quest=JsonSerializer.Serialize(r.GenericRoot.Transaction.After.Quests);
   var world=new S.GuideWorldFence(r.Position,r.ConnectionGeneration,true);var stale=f.Store.PrepareLevelUpgrade(f.Lease,r,world);f.MoveOwner(r.Position.X+.1,r.Position.Z);var moved=f.Store.Read();Reject("movement invalidates prepared level capability",()=>f.Store.ConfirmLevelUpgrade(f.Lease,moved,stale,new(moved.Position,moved.ConnectionGeneration,true)));Check("stale upgrade no spend",f.Store.Read().SpentExperience==0);
   r=f.Store.Read();world=new(r.Position,r.ConnectionGeneration,true);var cap=f.Store.PrepareLevelUpgrade(f.Lease,r,world);var after=f.Store.ConfirmLevelUpgrade(f.Lease,r,cap,world);Check("real270 upgrade2 cost10 available260",after.TotalExperience==270&&after.DerivedLevel==2&&after.SpentExperience==10&&after.AvailableExperience==260);Check("upgrade preserves reward quests HP life",reward==JsonSerializer.Serialize(after.GenericRoot!.Transaction.After.Rewards)&&quest==JsonSerializer.Serialize(after.GenericRoot.Transaction.After.Quests)&&after.PlayerLife==r.PlayerLife);
   Reject("repeat level confirm no double spend",()=>f.Store.ConfirmLevelUpgrade(f.Lease,after,cap,world));w.Refresh();f.Store.ReconcileGenericCommittedDeaths(f.Lease,f.Store.Read());Check("completed kill replay after upgrade unchanged",f.Store.Read().AggregateSha256==after.AggregateSha256);final=after.AggregateSha256;
  }
  using(var f=new Fixture(dir,policy,registry,1,true)){
   Check("cold level history survives normal entry",f.Store.Read().DerivedLevel==2&&f.Store.Read().SpentExperience==10&&f.Store.Read().AvailableExperience==260);var w=new QuestWorld(f);w.Refresh();f.Store.AttachGeneric(f.Lease,f.Store.Read(),w,w);var r=f.Store.Read();Check("RootResume publishes real level2 not obsolete level1",r.GenericRoot!.Transaction.After.World.Level==2);Check("reconnect reward and quest instances exact",reward==JsonSerializer.Serialize(r.GenericRoot!.Transaction.After.Rewards)&&quest==JsonSerializer.Serialize(r.GenericRoot.Transaction.After.Quests));
   Reject("completed1205 cannot submit again after level reconnect",()=>f.Store.PrepareGeneric(f.Lease,r,1205,XinWuLin.GenericNewQuest.ActionKind.Submit,Deployment.Get(1205).Verifiers[0]));Check("failed task check no XP spend change",f.Store.Read().AggregateSha256==r.AggregateSha256&&r.TotalExperience==270&&r.SpentExperience==10);final=r.AggregateSha256;
  }
  using(var s=S.FreshCombatQuestStore.OpenOrdinaryGeneric(dir,policy,registry,Deployment,Creation)){Check("final cold dualhistory level2 270earned10spent260available",s.Read().AggregateSha256==final&&s.Read().DerivedLevel==2&&s.Read().TotalExperience==270&&s.Read().SpentExperience==10&&s.Read().AvailableExperience==260);}
  Check("source frozen save untouched",originals.All(kv=>System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(kv.Key)).SequenceEqual(kv.Value)));
  Console.WriteLine($"PASS TOTAL {Names.Count} PURE_STORE_REAL270_RECEIPTS_LEVEL_RECONNECT_NOT_MAIN");
 }
 sealed class Clock:TimeProvider {long now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>now;public void Advance(long value)=>now+=value;}
 sealed class Geometry:C.IServerHitGeometry,C.IServerOrdinaryMovementGeometry {public bool Hit=true,Movement=true;public Action? HitCallback;public bool Admits(C.HitSegment segment){var call=HitCallback;HitCallback=null;call?.Invoke();return Hit;}public bool AdmitsOrdinaryStep(C.HitSegment step)=>Movement;}
 sealed class Fault(QuestStoreFaultPoint target):IQuestStoreFaultInjector {public bool Armed;public void Hit(QuestStoreFaultPoint point){if(Armed&&point==target){Armed=false;throw new IOException("controlled pose publication fault");}}}
 sealed class Fixture:IDisposable
 {
  public readonly S.FreshCombatQuestStore Store;public readonly S.AggregateLease Lease;public readonly S.MapJournal Journal;public readonly C.WorldCombatCore Core;public readonly C.WorldCombatCore.OwnerHandle Owner;public readonly Geometry Geometry=new();public readonly Clock Clock=new();public QuestWorldPosition Position;uint id;long sequence;
  public Fixture(string directory,PinnedPolicy policy,All31Registry registry,uint map,bool open=false,IQuestStoreFaultInjector? fault=null)
  {
   var registryMap=C.CombatMapRegistry.ForMap(registry,map);var row=registryMap.Monsters.Values.OrderBy(r=>r.EntityId).First(r=>r.Respawn&&r.PrototypeId==1087);id=row.EntityId;
   Store=open?S.FreshCombatQuestStore.OpenOrdinaryGeneric(directory,policy,registry,Deployment,Creation,fault):S.FreshCombatQuestStore.CreateOrdinaryGeneric(directory,policy,new((int)map,1,0,row.X,row.Y,row.Z),registry,Deployment,Creation);
   var before=Store.Read();Lease=Store.BindAuthenticatedOwner(before.CharacterId);Position=new((int)map,before.Position.MapEpoch+1,before.Position.Revision+1,row.X,row.Y,row.Z);
   Journal=Store.PrepareMapEntry(Lease,before,()=>new(before.CharacterId,open?before.ConnectionGeneration+1:1,Position,Store.Read().PlayerLife!.Hp>0),Geometry);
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
