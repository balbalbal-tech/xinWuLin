using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using S=XinWuLin.All31ManualLevel.Persistence;
using C=XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;

static class Program
{
 static int checks;static readonly List<string> Names=[];
 static void Check(string name,bool value){if(!value)throw new Exception(name);checks++;Names.Add(name);Console.WriteLine("PASS "+checks+" "+name);}
 static void Reject(string name,Action action){try{action();}catch(Exception e)when(e is InvalidOperationException or InvalidDataException){Check(name,true);return;}throw new Exception("accepted:"+name);}
 static void Main(string[] args)
 {
  string config=Path.Combine(args[0],"config/new-configured-world"),output=Path.GetFullPath(args[1]);Directory.CreateDirectory(output);
  var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));
  string dir=Path.Combine(output,"largest-map");
  string savedPoseHash;uint entity;double movedX;long poseRevision;
  using(var f=new Fixture(dir,policy,registry,36))
  {
   var first=f.Store.Read();entity=f.Target.Identity.EntityId;var source=f.Target.Identity;var beforeCheckpoint=f.Core.Checkpoint;var mapPayload=Directory.GetFiles(dir,"map-*.json").Single();var oldPayload=File.ReadAllBytes(mapPayload);
   Check("fresh schema11 explicit profile",JsonNode.Parse(File.ReadAllText(Path.Combine(dir,S.FreshCombatQuestStore.MarkerName)))!["schemaVersion"]!.GetValue<int>()==11);
   Check("largest-map 930 defaults no overrides",first.Combat!.Targets.Length==930&&first.OrdinaryPoses!.Entries.Length==0&&first.OrdinaryPoses.PoseRevision==1);
   Check("missing expected pose revision rejects",f.Core.Attack(f.Owner,f.Intent()).Code=="Rejected:runtime_pose_policy");
   var moved=f.Move(.4);var after=f.Store.Read();movedX=moved.X;
   Check("pose-only one aggregate revision",after.StoreRevision==first.StoreRevision+1&&after.OrdinaryPoses!.PoseRevision==2);
   Check("pose-only same health object and checkpoint",ReferenceEquals(first.Maps[36],after.Maps[36])&&f.Core.Checkpoint==beforeCheckpoint);
   Check("pose-only no new health payload bytes",Directory.GetFiles(dir,"map-*.json").Length==1&&oldPayload.SequenceEqual(File.ReadAllBytes(mapPayload)));
   Check("pose-only source row immutable",f.Target.Identity==source&&f.Target.Identity.X!=moved.X);
   Check("pose-only inventory XP player life preserved",after.Inventory.SequenceEqual(first.Inventory)&&after.TotalExperience==first.TotalExperience&&after.PlayerLife==first.PlayerLife);
   Check("root omits health targets",!System.Text.Encoding.UTF8.GetString(f.Store.ReadCommittedBytes()).Contains("canonicalDecodedSpawnSha256",StringComparison.Ordinal));
   Check("small single-target root below 8KiB",f.Store.ReadCommittedBytes().Length<8192);
   Check("stale pose revision rejects without HP",f.Core.AttackAtRuntimePose(f.Owner,f.Intent(),1).Code=="Rejected:runtime_pose"&&f.Target.Hp==100);
   Reject("stale root CAS",()=>f.Store.CommitOrdinaryPoses(f.Lease,f.Journal,first,1,[moved]));
   Reject("stale pose CAS",()=>f.Store.CommitOrdinaryPoses(f.Lease,f.Journal,after,1,[moved]));
   foreach(var (name,bad) in new[]{("generation",moved with{Generation=2}),("NaN",moved with{X=double.NaN}),("large step",moved with{X=moved.X+1}),("leash",moved with{X=source.X+13}),("foreign entity",moved with{EntityId=uint.MaxValue})})Reject(name,()=>f.Put(bad));
   Reject("duplicate batch",()=>f.Store.CommitOrdinaryPoses(f.Lease,f.Journal,f.Store.Read(),f.Store.Read().OrdinaryPoses!.PoseRevision,[moved,moved]));
   f.Geometry.Movement=false;Reject("blocked navigation no commit",()=>f.Move(.4));f.Geometry.Movement=true;
   Check("all failed poses preserved root",f.Store.Read().AggregateSha256==after.AggregateSha256);
   for(int i=0;i<5;i++)f.Move(.4);
   Check("live pose rather than source drives range",f.Core.AttackAtRuntimePose(f.Owner,f.Intent(),f.Store.Read().OrdinaryPoses!.PoseRevision).Code=="Rejected:range");
   f.MoveOwner(f.Pose.X+.2,f.Pose.Z);var firstHit=f.Hit();Check("hit moved pose commits ("+firstHit.Code+")",firstHit.Code=="Committed"&&f.Target.Hp==75);
   Check("durable runtime hit bound to current ordinary pose",f.Store.Read().Combat!.Targets.Single(t=>t.Identity.EntityId==entity).Hp==75&&f.Store.Read().Maps[36].RuntimeHit!.PolicyId==C.OrdinaryRuntimeCombatPolicy.Id&&f.Store.Read().Maps[36].RuntimeHit!.Target.X==f.Pose.X);
   f.Clock.Advance(750);f.Geometry.Hit=false;Check("hit geometry denies",f.Hit().Code=="Rejected:geometry");f.Geometry.Hit=true;
   var root=f.Store.Read();savedPoseHash=root.AggregateSha256;movedX=f.Pose.X;poseRevision=root.OrdinaryPoses!.PoseRevision;
   f.Store.VerifyHistoryBytes();Check("exact history bytes before reopen",true);
  }
  using(var store=S.FreshCombatQuestStore.OpenOrdinaryPlayerLife(dir,policy,registry))
  {
   var root=store.Read();var target=root.Combat!.Targets.Single(t=>t.Identity.EntityId==entity);
   Check("cold reopen preserves committed pose and HP",root.AggregateSha256==savedPoseHash&&store.ReadOrdinaryPose(root,target).X==movedX&&target.Hp==75&&root.OrdinaryPoses!.PoseRevision==poseRevision);
   var lease=store.BindAuthenticatedOwner(root.CharacterId);var pos=root.Position with{MapEpoch=root.Position.MapEpoch+1,Revision=root.Position.Revision+1};var geometry=new Geometry();var registryMap=C.CombatMapRegistry.ForMap(registry,36);
   using var journal=store.PrepareMapEntry(lease,root,()=>new(root.CharacterId,2,pos,true),geometry);
   using var core=C.WorldCombatCore.RestoreCommitted(registryMap,root.CharacterId,pos.MapEpoch,journal,geometry,new Clock());
   var resumed=store.Read();var t=core.Snapshot().Targets.Single(t=>t.Identity.EntityId==entity);
   Check("new epoch resets source idle no heal",resumed.OrdinaryPoses!.PoseRevision==1&&resumed.OrdinaryPoses.Entries.Length==0&&store.ReadOrdinaryPose(resumed,t).X==t.Identity.X&&t.Hp==75&&t.Generation==1);
   store.VerifyHistoryBytes();Check("entry reset history verifies",true);
  }
  using(var opened=S.FreshCombatQuestStore.OpenOrdinaryPlayerLife(dir,policy,registry))Check("reset cold reopen exact",opened.Read().OrdinaryPoses!.Entries.Length==0);
  using(var f=new Fixture(Path.Combine(output,"respawn"),policy,registry,1))
  {
   f.Move(.4);var stale=f.Intent();for(int i=0;i<4;i++){Check("kill hit "+i,f.Hit().Code=="Committed");f.Clock.Advance(750);}
   var p=f.Pose;Check("death projects idle without losing position",!p.Moving&&p.X!=f.Target.Identity.X);
   Reject("dead target cannot move",()=>f.Put(p with{X=p.X+.4}));long oldRevision=f.Store.Read().OrdinaryPoses!.PoseRevision;
   f.Clock.Advance(30000);Check("respawn commits",f.Core.Tick(f.Position.MapEpoch).Count==1);
   Check("respawn resets override generation pose fence",f.Target.Generation==2&&f.Pose.X==f.Target.Identity.X&&f.Store.Read().OrdinaryPoses!.PoseRevision==oldRevision+1&&f.Store.Read().OrdinaryPoses!.Entries.Length==0);
   Check("old generation rejected",f.Core.AttackAtRuntimePose(f.Owner,stale with{RequestSequence=100},f.Store.Read().OrdinaryPoses!.PoseRevision).Code=="Rejected:life_revision");
  }
  using(var f=new Fixture(Path.Combine(output,"dead-player"),policy,registry,1))
  {
   f.Move(.4);var s=f.Store.Read();f.Store.DamageOrdinaryPlayer(f.Lease,s,1,1,100);
   Check("dead player projects all target idle",!f.Pose.Moving);Reject("dead player cannot advance pose",()=>f.Put(f.Pose with{X=f.Pose.X+.4}));
  }
  foreach(string name in new[]{"respawn","dead-player"})using(var opened=S.FreshCombatQuestStore.OpenOrdinaryPlayerLife(Path.Combine(output,name),policy,registry)){opened.VerifyHistoryBytes();Check("cold history "+name,true);}
  using(var old=S.FreshCombatQuestStore.Create(Path.Combine(output,"legacy-separate"),policy,new(1,1,0,0,0,0),registry))Check("unrelated static profile has no ordinary pose",old.Read().OrdinaryPoses is null&&!old.UsesOrdinaryTargetPoses);
  Reject("schema11 cannot open as static",()=>{using var ignored=S.FreshCombatQuestStore.Open(dir,policy,registry);});
  using(var f=new Fixture(Path.Combine(output,"no-64-whitelist"),policy,registry,36))
  {
   foreach(var batch in f.Core.Snapshot().Targets.Take(65).Chunk(16))
   {
    var root=f.Store.Read();var updates=batch.Select(t=>f.Store.ReadOrdinaryPose(root,t)).Select(p=>p with{X=p.X+.1,Moving=true}).ToArray();
    f.Store.CommitOrdinaryPoses(f.Lease,f.Journal,root,root.OrdinaryPoses!.PoseRevision,updates);
   }
   Check("65th source candidate not a hidden whitelist",f.Store.Read().OrdinaryPoses!.Entries.Length==65&&Directory.GetFiles(Path.Combine(output,"no-64-whitelist"),"map-*.json").Length==1);
  }
  using(var f=new Fixture(Path.Combine(output,"pose-race"),policy,registry,1))
  {
   long revision=f.Store.Read().OrdinaryPoses!.PoseRevision;
   f.Geometry.HitCallback=()=>f.Move(.4);
   Check("pose changes during hit geometry reject stale commit",f.Hit().Code=="Rejected:commit"&&f.Target.Hp==100&&f.Store.Read().OrdinaryPoses!.PoseRevision==revision+1&&!f.Core.IsFaulted);
   Check("after race fresh expected pose commits",f.Hit().Code=="Committed");
  }
  using(var field=S.FreshCombatQuestStore.CreateRuntimeField(Path.Combine(output,"field-isolated"),policy,new(3,1,0,0,0,0),registry))Check("Field profile never opts into ordinary poses",!field.UsesOrdinaryTargetPoses&&field.Read().OrdinaryPoses is null);
  FaultTests(output,policy,registry);TamperTests(output,dir,policy,registry);TamperHitTests(output,policy,registry);
  File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,names=Names},new JsonSerializerOptions{WriteIndented=true}));
 }
 static void FaultTests(string output,PinnedPolicy policy,All31Registry registry)
 {
  foreach(var point in new[]{QuestStoreFaultPoint.BeforeCommitPublish,QuestStoreFaultPoint.AfterCommitPublish})
  {
   string dir=Path.Combine(output,"fault-"+point);using(var f=new Fixture(dir,policy,registry,1)){}
   var fault=new Fault(point);using(var f=new Fixture(dir,policy,registry,1,true,fault))
   {
    fault.Armed=true;try{f.Move(.4);throw new Exception("fault not injected");}catch(QuestStoreFaultedException){Check("pose fault latched "+point,f.Store.IsFaulted);}
   }
   using var store=S.FreshCombatQuestStore.OpenOrdinaryPlayerLife(dir,policy,registry);var root=store.Read();
   Check("pose fault cold atomic "+point,root.OrdinaryPoses!.Entries.Length==(point==QuestStoreFaultPoint.AfterCommitPublish?1:0)&&root.Combat!.Targets.All(t=>t.Hp==100));
  }
 }
 static void TamperHitTests(string output,PinnedPolicy policy,All31Registry registry)
 {
  string saved=Path.Combine(output,"hit-history-source");using(var f=new Fixture(saved,policy,registry,1)){f.Move(.4);Check("hit history fixture",f.Hit().Code=="Committed");}
  foreach(string attack in new[]{"coordinate","revision"})
  {
   string copy=Path.Combine(output,"tamper-hit-"+attack);Directory.CreateDirectory(copy);foreach(string file in Directory.GetFiles(saved))if(!file.EndsWith(".lease",StringComparison.Ordinal))File.Copy(file,Path.Combine(copy,Path.GetFileName(file)));
   string commit=Directory.GetFiles(copy,"commit-*.json").Order(StringComparer.Ordinal).Last();var record=JsonNode.Parse(File.ReadAllBytes(commit))!.AsObject();var state=JsonNode.Parse(File.ReadAllBytes(Path.Combine(copy,record["aggregateFile"]!.GetValue<string>())))!.AsObject();
   var options=new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase};string mapHash=state["mapHashes"]!["1"]!.GetValue<string>();
   var mutation=JsonSerializer.Deserialize<C.CombatMutation>(File.ReadAllBytes(Path.Combine(copy,"map-"+mapHash+".json")),options)!;var target=mutation.RuntimeHit!.Target;
   target=attack=="coordinate"?target with{X=target.X+.1}:target with{PoseRevision=target.PoseRevision+1};mutation=mutation with{RuntimeHit=mutation.RuntimeHit with{Target=target},MutationSha256=""};mutation=mutation with{MutationSha256=C.NewCombatPolicy.Hash(mutation)};
   byte[] payload=JsonSerializer.SerializeToUtf8Bytes(mutation,options);string hash=Convert.ToHexString(SHA256.HashData(payload)).ToLowerInvariant();File.WriteAllBytes(Path.Combine(copy,"map-"+hash+".json"),payload);state["mapHashes"]!["1"]=hash;
   byte[] rootBytes=System.Text.Encoding.UTF8.GetBytes(state.ToJsonString());string rootHash=Convert.ToHexString(SHA256.HashData(rootBytes)).ToLowerInvariant();File.WriteAllBytes(Path.Combine(copy,"state-"+rootHash+".json"),rootBytes);record["aggregateSha256"]=rootHash;record["aggregateFile"]="state-"+rootHash+".json";File.WriteAllText(commit,record.ToJsonString());
   try{using var ignored=S.FreshCombatQuestStore.OpenOrdinaryPlayerLife(copy,policy,registry);throw new Exception("accepted rehashed hit "+attack);}
   catch(QuestStoreConflictException e){Check("rehashed hit must equal predecessor pose "+attack,e.Message=="ordinary_hit_history_same_root_pose");}
  }
 }
 static void TamperTests(string output,string saved,PinnedPolicy policy,All31Registry registry)
 {
  foreach(string attack in new[]{"foreign-epoch","missing-pose","pose-version-regression"})
  {
   string copy=Path.Combine(output,"tamper-"+attack);Directory.CreateDirectory(copy);foreach(string file in Directory.GetFiles(saved))if(!file.EndsWith(".lease",StringComparison.Ordinal))File.Copy(file,Path.Combine(copy,Path.GetFileName(file)));
   string commit=Directory.GetFiles(copy,"commit-*.json").Order(StringComparer.Ordinal).Last();var r=JsonNode.Parse(File.ReadAllBytes(commit))!.AsObject();var a=JsonNode.Parse(File.ReadAllBytes(Path.Combine(copy,r["aggregateFile"]!.GetValue<string>())))!.AsObject();
   if(attack=="foreign-epoch")a["ordinaryPoses"]!["mapEpoch"]=999;else if(attack=="missing-pose")a.Remove("ordinaryPoses");else a["ordinaryPoses"]!["poseRevision"]=0;
   byte[] bytes=System.Text.Encoding.UTF8.GetBytes(a.ToJsonString());string hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();File.WriteAllBytes(Path.Combine(copy,"state-"+hash+".json"),bytes);r["aggregateFile"]="state-"+hash+".json";r["aggregateSha256"]=hash;File.WriteAllText(commit,r.ToJsonString());
   Reject("rehashed "+attack,()=>{using var ignored=S.FreshCombatQuestStore.OpenOrdinaryPlayerLife(copy,policy,registry);});
  }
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
