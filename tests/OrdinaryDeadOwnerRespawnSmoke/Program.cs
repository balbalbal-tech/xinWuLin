using System.Text.Json;
using S=XinWuLin.All31ManualLevel.Persistence;
using C=XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
static class Program
{
 static readonly List<string> Passed=[];
 static void Check(string name,bool value){if(!value)throw new Exception(name);Passed.Add(name);Console.WriteLine($"PASS {Passed.Count} {name}");}
 static void Reject(string name,Action action){try{action();}catch(Exception e)when(e is InvalidOperationException or InvalidDataException){Check(name,true);return;}throw new Exception("accepted: "+name);}
 static void Main(string[] args)
 {
  string config=Path.Combine(args[0],"config/new-configured-world"),dir=Path.GetFullPath(args[1]);Check("fresh isolated compound fixture",!Directory.Exists(dir));
  var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));
  var map=C.CombatMapRegistry.ForMap(registry,1);var source=map.Monsters.Values.OrderBy(x=>x.EntityId).First(x=>x.Respawn);var geometry=new Geometry();string deadNonce="",respawnHash="";long respawnRev=0;C.AttackIntent? oldGeneration=null;
  using(var store=S.FreshCombatQuestStore.CreateOrdinaryPlayerLife(dir,policy,new(1,1,1,source.X,source.Y,source.Z),registry))
  {
   var start=store.Read();var lease=store.BindAuthenticatedOwner(start.CharacterId);var pos=start.Position with{MapEpoch=2,Revision=2};var clock=new Clock();
   using var journal=store.PrepareMapEntry(lease,start,()=>new(start.CharacterId,1,pos,store.Read().PlayerLife!.Hp>0),geometry);
   using var core=C.WorldCombatCore.CreateFresh(map,map.Monsters.Values.Select(x=>new C.RuntimeMonsterObservation(x,1,true)).ToArray(),pos.MapEpoch,start.CharacterId,journal,geometry,clock);
   var owner=core.BindAuthenticatedOwner(start.CharacterId);Check("server owner initialized",core.UpdateOwner(owner,1,2,2,pos.X,pos.Z,true));
   C.TargetState Target()=>core.Snapshot().Targets.Single(t=>t.Identity.EntityId==source.EntityId);
   var root=store.Read();var p=store.ReadOrdinaryPose(root,Target()) with{X=source.X+.4,Moving=true};store.CommitOrdinaryPoses(lease,journal,root,root.OrdinaryPoses!.PoseRevision,[p]);
   for(int i=1;i<=4;i++){var t=Target();var intent=new C.AttackIntent(i,1,2,2,source.EntityId,t.Generation,t.Revision);oldGeneration??=intent;Check("kill setup hit "+i,core.AttackAtRuntimePose(owner,intent,store.Read().OrdinaryPoses!.PoseRevision).Code=="Committed");if(i<4)clock.Advance(750);}
   root=store.Read();var bothDead=store.DamageOrdinaryPlayer(lease,root,root.PlayerLife!.LifeSequence,root.PlayerLife.HealthRevision,100);deadNonce=bothDead.PlayerLife!.DeathNonce!;
   Check("both owner and moved target dead",bothDead.PlayerLife.Hp==0&&Target().Hp==0&&!store.ReadOrdinaryPose(bothDead,Target()).Moving&&bothDead.OrdinaryPoses!.Entries.Single().X!=source.X);
   clock.Advance(29999);Check("one millisecond before due does not mutate",core.Tick(2).Code=="NoChange"&&store.Read().AggregateSha256==bothDead.AggregateSha256);
   clock.Advance(1);var outcome=core.Tick(2);Check("due monster respawns while owner remains dead",outcome.Code=="Committed"&&outcome.Count==1&&Target().Hp==100&&Target().Generation==2);
   var after=store.Read();respawnHash=after.AggregateSha256;respawnRev=after.StoreRevision;
   Check("respawn preserves exact dead life and world",after.PlayerLife==bothDead.PlayerLife&&after.Position==bothDead.Position&&after.ConnectionGeneration==bothDead.ConnectionGeneration);
   Check("respawn removes old-generation pose and bumps fence",after.OrdinaryPoses!.PoseRevision==bothDead.OrdinaryPoses!.PoseRevision+1&&after.OrdinaryPoses.Entries.Length==0&&store.ReadOrdinaryPose(after,Target()).X==source.X&&!store.ReadOrdinaryPose(after,Target()).Moving);
   Check("respawn does not add kill credit inventory or XP",after.KillQuest.Deaths.SequenceEqual(bothDead.KillQuest.Deaths)&&after.KillQuest.Count==bothDead.KillQuest.Count&&after.Inventory.SequenceEqual(bothDead.Inventory)&&after.TotalExperience==bothDead.TotalExperience);
   Check("old generation remains rejected while owner dead",core.AttackAtRuntimePose(owner,oldGeneration! with{RequestSequence=100},after.OrdinaryPoses.PoseRevision).Code=="Rejected:life_revision");
   var now=Target();Check("stale server alive cannot hit respawn as dead owner",core.AttackAtRuntimePose(owner,new(101,1,2,2,source.EntityId,now.Generation,now.Revision),after.OrdinaryPoses.PoseRevision).Code=="Rejected:commit"&&!core.IsFaulted);
   Reject("dead owner cannot move respawned target",()=>store.CommitOrdinaryPoses(lease,journal,after,after.OrdinaryPoses.PoseRevision,[store.ReadOrdinaryPose(after,Target()) with{X=source.X+.4,Moving=true}]));
   Check("rejected post-respawn actions preserve exact root",store.Read().AggregateSha256==respawnHash&&store.Read().StoreRevision==respawnRev);store.VerifyHistoryBytes();Check("compound history validates before close",true);
  }
  string finalHash;
  using(var store=S.FreshCombatQuestStore.OpenOrdinaryPlayerLife(dir,policy,registry))
  {
   var recovered=store.Read();var t=recovered.Combat!.Targets.Single(t=>t.Identity.EntityId==source.EntityId);
   Check("cold reopen exact dead owner and respawned generation",recovered.AggregateSha256==respawnHash&&recovered.StoreRevision==respawnRev&&recovered.PlayerLife!.Hp==0&&recovered.PlayerLife.DeathNonce==deadNonce&&t.Hp==100&&t.Generation==2&&store.ReadOrdinaryPose(recovered,t).X==source.X&&!store.ReadOrdinaryPose(recovered,t).Moving);
   var lease=store.BindAuthenticatedOwner(recovered.CharacterId);Reject("cold respawn does not authorize revive without entry",()=>store.ReviveOrdinaryPlayer(lease,recovered,1,2,deadNonce,recovered.Position));
   var pos=recovered.Position with{MapEpoch=recovered.Position.MapEpoch+1,Revision=recovered.Position.Revision+1};
   using var journal=store.PrepareMapEntry(lease,recovered,()=>new(recovered.CharacterId,2,pos,store.Read().PlayerLife!.Hp>0),geometry);
   using var core=C.WorldCombatCore.RestoreCommitted(map,recovered.CharacterId,pos.MapEpoch,journal,geometry,new Clock());
   var entry=store.Read();Check("dead resume preserves respawned monster and dead owner",entry.PlayerLife==recovered.PlayerLife&&entry.Combat!.Targets.Single(t=>t.Identity.EntityId==source.EntityId)==t&&entry.OrdinaryPoses!.PoseRevision==1&&entry.OrdinaryPoses.Entries.Length==0);
   var revived=store.ReviveOrdinaryPlayer(lease,entry,1,2,deadNonce,pos);Check("explicit revive advances only player life after dead entry",revived.PlayerLife==new S.OrdinaryPlayerLife(2,3,100,100,null)&&revived.Maps[1]==entry.Maps[1]&&revived.OrdinaryPoses==entry.OrdinaryPoses);
   var owner=core.BindAuthenticatedOwner(revived.CharacterId);Check("revived current owner initialized",core.UpdateOwner(owner,1,pos.MapEpoch,pos.Revision,pos.X,pos.Z,true));
   Check("revive cannot revive old monster generation request",core.AttackAtRuntimePose(owner,oldGeneration! with{RequestSequence=200,MapEpoch=pos.MapEpoch,WorldRevision=pos.Revision},revived.OrdinaryPoses!.PoseRevision).Code=="Rejected:life_revision");
   var live=core.Snapshot().Targets.Single(t=>t.Identity.EntityId==source.EntityId);Check("new generation attack after revive commits normally",core.AttackAtRuntimePose(owner,new(201,1,pos.MapEpoch,pos.Revision,source.EntityId,live.Generation,live.Revision),revived.OrdinaryPoses!.PoseRevision).Code=="Committed");
   store.VerifyHistoryBytes();finalHash=store.Read().AggregateSha256;Check("full compound lifecycle history validates",true);
  }
  using(var store=S.FreshCombatQuestStore.OpenOrdinaryPlayerLife(dir,policy,registry))Check("second cold reopen preserves revived player and generation2 HP75",store.Read().AggregateSha256==finalHash&&store.Read().PlayerLife!.Hp==100&&store.Read().PlayerLife!.LifeSequence==2&&store.Read().Combat!.Targets.Single(t=>t.Identity.EntityId==source.EntityId) is{Hp:75,Generation:2});
  File.WriteAllText(Path.Combine(Path.GetDirectoryName(dir)!,"result.json"),JsonSerializer.Serialize(new{status="PASS",scope="isolated pure Store/Core compound lifecycle; not TCP or original Main",checks=Passed.Count,names=Passed},new JsonSerializerOptions{WriteIndented=true}));
 }
 sealed class Clock:TimeProvider{long now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>now;public void Advance(long ms)=>now+=ms;}
 sealed class Geometry:C.IServerHitGeometry,C.IServerOrdinaryMovementGeometry{public bool Admits(C.HitSegment step)=>true;public bool AdmitsOrdinaryStep(C.HitSegment step)=>true;}
}
