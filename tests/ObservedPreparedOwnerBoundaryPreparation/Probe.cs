using Jianxia2.Shared.ConfiguredWorld;
using System.Reflection;
using Jianxia2.BusinessHost.ConfiguredWorld;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201.Persistence;
static class Probe
{
 static int count,serial;static string flavor=Environment.GetEnvironmentVariable("WATCH_RUN")??"first";static void Check(bool value,string message){if(!value)throw new Exception(message);Console.WriteLine($"PASS {++count} {message}");}
 static readonly string config=Path.GetFullPath("config/new-configured-world");static NewConfiguredWorldCatalog catalog=null!;static NewConfiguredPopulationCatalog population=null!;static NewDefaultGenericQuestStartup startup=null!;static MonsterRow source=null!;
 sealed class Clock:TimeProvider{public long Now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now;}
 sealed class Fault(QuestStoreFaultPoint selected):IQuestStoreFaultInjector {public bool Fired;public void Hit(QuestStoreFaultPoint point){if(point==selected){Fired=true;throw new IOException("controlled observed commit publication failure");}}}
 sealed class Geometry(IServerHitGeometry original,Action callback):IServerHitGeometry {bool called;public bool Admits(HitSegment query){if(!called){called=true;callback();}return original.Admits(query);}}
 static bool Conflict(Action action){try{action();return false;}catch(QuestStoreConflictException){return true;}}
 internal static void Run(string ignored)
 {
  catalog=NewConfiguredWorldCatalog.Load(Path.GetFullPath("config/configured-world/maps.NEW168-170.v1.json"),Path.GetFullPath("client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));source=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json")).Monsters[100013604];
  using(var f=new LegacyFixture())
  {
   var before=f.Save.Aggregate.Read();int observers=0;
   Check(f.Save.Aggregate.StorageSchemaVersion==11,"actual legacy Store schema11, no reflected schema mutation");
   Check(!f.Session.EnableObservedPreparedStrike(f.Gate,true,NewConfiguredObservedPreparedStrikeProtocol.Mode,()=>{observers++;return new(f,true,true,false);},f.Time),"actual schema11 rejects v2 opt-in");
   Check(observers==0&&ReferenceEquals(before,f.Save.Aggregate.Read()),"schema11 v2 rejection does not observe or write");
   Check(f.Session.EnablePreparedStrike(f.Gate,true,NewConfiguredPreparedStrikeProtocol.Mode,()=>new(f,true,true,false),f.Time),"schema11 original v1 admission remains supported");
  }
  using(var f=new Fixture(true))
  {
   var request=f.Request();var before=f.Save.Aggregate.Read();int hp=f.Target.Hp;
   Check(f.Session.StartObservedPreparedStrike(request).Accepted,"actual current14 v2 starts before clock rollback");
   f.Time.Now=299;Check(f.Session.AdvanceObservedPreparedStrike()?.Phase=="Preparing","299ms remains uncommitted before rollback");
   f.Time.Now=100;var stopped=f.Session.AdvanceObservedPreparedStrike();
   Check(stopped?.Phase=="Cancelled"&&stopped.Code=="Cancelled:clock","monotonic rollback explicitly retires preparation");
   Check(ReferenceEquals(before,f.Save.Aggregate.Read())&&f.Target.Hp==hp,"rollback retirement publishes no Store or target mutation");
   f.Time.Now=500;Check(f.Session.AdvanceObservedPreparedStrike()==stopped&&ReferenceEquals(before,f.Save.Aggregate.Read()),"later clock recovery never resumes retired preparation");
   Check(!f.Session.StartObservedPreparedStrike(request with{PreparationSequence=2}).Accepted,"retired owner does not accept new preparation after rollback");
   Check(f.Session.ReadObservedPreparedStrike(f.Control()).State==stopped,"read retains cancelled clock terminal");
  }
  Console.WriteLine($"PASS {count} real legacy admission and clock boundaries; no Host/TCP");
 }
 sealed class LegacyFixture:IDisposable
 {
  internal readonly object Gate=new();internal readonly Clock Time=new();internal readonly NewConfiguredManualLevelWorldSave Save;internal readonly NewConfiguredManualLevelCombatSession Session;internal readonly NewConfiguredWorldPosition Position;
  internal LegacyFixture()
  {
   string path=Path.GetFullPath($"tests/ObservedPreparedOwnerBoundaryPreparation/runtime/{flavor}/legacy11");Directory.CreateDirectory(Path.GetDirectoryName(path)!);
   Save=new(path,catalog,3,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256);
   // Same explicit outer-auth seam as original legacy foundation fixture, NOT directory authentication.
   typeof(NewConfiguredManualLevelWorldSave).GetMethod("BindAuthorizedOwner",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(Save,null);
   Position=Save.Position with{MapEpoch=Save.Position.MapEpoch+1,Revision=Save.Position.Revision+1,X=source.X,Z=source.Z};Session=new(Gate,Save,catalog,population,()=>Position,Position);
  }
  public void Dispose(){Session.Dispose();Save.Dispose();}
 }
 sealed class Fixture:IDisposable
 {
  bool closed,sessionClosed;internal readonly OrdinaryGenericFreshCreationPolicy Creation;
  internal readonly NewOrdinaryCharacterDirectory DirectoryOwner;readonly INewCharacterRootSession game;readonly NewCharacterManagementLease management;readonly MemoryStream transport=new();internal readonly NewConfiguredManualLevelWorldSave Save;internal readonly NewConfiguredManualLevelCombatSession Session;internal NewConfiguredWorldPosition Position;readonly object gate=new();internal uint SelectedEntity=source.EntityId;
  internal readonly Clock Time=new();internal bool HostActive=true;
  internal Fixture(bool pilot,bool v1=false)
  {
   string root=Path.GetFullPath($"tests/ObservedPreparedOwnerBoundaryPreparation/runtime/{flavor}/{++serial}");
   Directory.CreateDirectory(Path.GetDirectoryName(root)!); // Parent only; actual character root must remain absent.
   var factory=new NewOrdinaryCharacterWorldRootFactory(catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,pilot?NewConfiguredOrdinaryProximityPolicy.Pilot:null);
   Creation=factory.CreatePolicy("返位测"+serial,1);
   string credential=Guid.NewGuid().ToString("N")+Guid.NewGuid().ToString("N");DirectoryOwner=NewOrdinaryCharacterDirectory.CreateFresh(root,factory,credential);management=DirectoryOwner.Authenticate(credential);
   var list=DirectoryOwner.List(management);var permit=DirectoryOwner.PrepareCreate(management,list.Revision,Guid.NewGuid(),"返位测"+serial,1);var created=DirectoryOwner.ConfirmCreate(management,permit);list=DirectoryOwner.List(management);var character=created.Character!;game=DirectoryOwner.OpenGameplay(management,DirectoryOwner.Select(management,list.Revision,character.SlotId));Save=game.WorldSave;
   var auth=new NewOrdinaryCharacterSelectionAuthorization(DirectoryOwner,management,game,transport,list,character);Check(Save.AuthorizeDirectorySelection(auth,transport,auth.Result.SelectionId,""),"actual fresh default14 directory selection authority");Check(Save.Aggregate.StorageSchemaVersion==14,"current actual Store schema14");
   Position=new(3,1000003,Save.Position.MapEpoch+1,Save.Position.Revision+1,source.X,source.Z);Session=new(gate,Save,catalog,population,()=>Position,Position);
   bool found=false;for(int i=0;i<32;i++){double angle=i*Math.PI/16,x=Math.Cos(angle),z=Math.Sin(angle);if(catalog.ContainsSegment(3,source.X,source.Z,source.X+x*13,source.Z+z*13)){found=true;break;}}
   Check(found,"actual source map navigation supports bounded test direction; no synthetic mesh");
   if(v1)Check(Session.EnablePreparedStrike(gate,true,NewConfiguredPreparedStrikeProtocol.Mode,()=>{Check(!TryObservedEnable(),"v1 observer reentrant v2 enable rejected");return new(transport,HostActive,true,false);},Time),"explicit v1 owner enables unchanged");
   else Check(Session.EnableObservedPreparedStrike(gate,true,NewConfiguredObservedPreparedStrikeProtocol.Mode,()=>{Check(!EnableOther(),"v2 observer reentrant v1 enable rejected");return new(transport,HostActive,true,false);},Time),"explicit observed v2 schema14 owner enables");
  }
  internal WorldCombatCore Core=>(WorldCombatCore)typeof(NewConfiguredManualLevelCombatSession).GetField("core",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(Session)!;
  internal WorldCombatCore.OwnerHandle CoreOwner=>(WorldCombatCore.OwnerHandle)typeof(NewConfiguredManualLevelCombatSession).GetField("owner",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(Session)!;
  internal MapJournal Journal=>Session.TalkFamilyOwnedJournal;
  internal ObservedAttackRequest RawRequest(long sequence=1){var root=Save.Aggregate.Read();var target=Target;return new(new(sequence,3,Position.MapEpoch,Position.Revision,target.Identity.EntityId,target.Generation,target.Revision),root.OrdinaryPoses!.PoseRevision);}
  internal NewObservedPreparedStrikeStart Request(){var t=Target;return new(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,NewConfiguredObservedPreparedStrikeProtocol.Slot,1,Session.ObservedPreparedStrikeScope!,new(1,1,3,Position.MapEpoch,Position.Revision,t.Identity.EntityId,t.Generation,t.Revision){RuntimePoseRevision=Save.Aggregate.Read().OrdinaryPoses!.PoseRevision});}
  internal NewObservedPreparedStrikeControl Control()=>new(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,1,Session.ObservedPreparedStrikeScope!);
  internal bool TryObservedEnable()=>Session.EnableObservedPreparedStrike(gate,true,NewConfiguredObservedPreparedStrikeProtocol.Mode,()=>new(transport,HostActive,true,false),Time);
  internal bool EnableOther()=>Session.EnablePreparedStrike(gate,true,NewConfiguredPreparedStrikeProtocol.Mode,()=>new(transport,HostActive,true,false),Time);
  internal TargetState Target=>Save.Aggregate.Read().Combat!.Targets.Single(t=>t.Identity.EntityId==SelectedEntity);
  internal int Hp=>Target.Hp;internal OrdinaryTargetPose Pose=>Save.Aggregate.ReadOrdinaryPose(Save.Aggregate.Read(),Target);internal double Distance=>Math.Sqrt(Math.Pow(Pose.X-source.X,2)+Math.Pow(Pose.Z-source.Z,2));
  internal OrdinaryTargetWatch Capture(){var r=Save.Aggregate.Read();var t=Target;return Save.Aggregate.CaptureOrdinaryTargetWatch(Save.OwnerLease!,Session.TalkFamilyOwnedJournal,r,t.Identity.EntityId,t.Generation,t.Revision,r.OrdinaryPoses!.PoseRevision);}
  internal bool Valid(OrdinaryTargetWatch? watch)=>Save.Aggregate.IsOrdinaryTargetWatchCurrent(watch,Save.OwnerLease!,Session.TalkFamilyOwnedJournal,Save.Aggregate.Read());
  internal void WritePose(OrdinaryTargetPose pose){var r=Save.Aggregate.Read();Save.Aggregate.CommitOrdinaryPoses(Save.OwnerLease!,Session.TalkFamilyOwnedJournal,r,r.OrdinaryPoses!.PoseRevision,[pose]);}
  internal OrdinaryTargetPose Shift(TargetState target){var r=Save.Aggregate.Read();var pose=Save.Aggregate.ReadOrdinaryPose(r,target);for(int i=0;i<32;i++){double angle=i*Math.PI/16,x=pose.X+Math.Cos(angle)*.2,z=pose.Z+Math.Sin(angle)*.2;if(catalog.ContainsSegment(3,pose.X,pose.Z,x,z))return pose with{X=x,Z=z,Moving=true};}throw new Exception("NOT_COVERED actual navigation shift");}
  internal void RetireSession(){if(sessionClosed)return;Session.Dispose();sessionClosed=true;}
  public void Dispose(){if(closed)return;RetireSession();game.Dispose();DirectoryOwner.Dispose();transport.Dispose();closed=true;}
 }
}
