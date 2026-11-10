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
  using(var f=new Fixture(true,true))
  {
   var t=f.Target;var request=new NewPreparedStrikeStart(1,NewConfiguredPreparedStrikeProtocol.Mode,NewConfiguredPreparedStrikeProtocol.Slot,1,f.Session.PreparedStrikeScope!,new(1,1,3,f.Position.MapEpoch,f.Position.Revision,t.Identity.EntityId,t.Generation,t.Revision){RuntimePoseRevision=f.Save.Aggregate.Read().OrdinaryPoses!.PoseRevision});
   Check(!f.TryObservedEnable(),"v1 binding excludes later v2 enable");Check(f.Session.StartPreparedStrike(request).Accepted,"original v1 start remains valid");f.Time.Now=299;Check(f.Session.AdvancePreparedStrike()?.Phase=="Preparing","v1 waits299");f.Time.Now=300;Check(f.Session.AdvancePreparedStrike()?.Phase=="Committed","v1 real owner commits300 with observed candidate present");
  }
  for(int mode=0;mode<12;mode++)using(var f=new Fixture(true))
  {
   var store=f.Save.Aggregate;var request=f.Request();int hp=f.Target.Hp;var before=store.Read();
   Check(!f.EnableOther(),"v2 binding excludes later v1 enable");
   bool nullRejected=false;try{NewConfiguredObservedPreparedStrikeProtocol.Validate(request with{Attack=request.Attack with{RuntimePoseRevision=null}});}catch(InvalidDataException){nullRejected=true;}Check(nullRejected,"v2 protocol explicitly rejects null pose revision");
   Check(f.Session.StartObservedPreparedStrike(request).Accepted,"actual v2 preparation captured");
   Check(ReferenceEquals(before,store.Read()),"capture changes no persistent root");
   Check(f.Session.StartObservedPreparedStrike(request).Code=="Replay","same request replays without recapture");
   Check(!f.Session.StartObservedPreparedStrike(request with{Attack=request.Attack with{RequestSequence=2}}).Accepted,"same preparation sequence different request rejected");
   Check(f.Session.Attack(request.Attack).Code.StartsWith("Rejected:"),"ordinary attack blocked while v2 pending");
   f.Time.Now=299;Check(f.Session.AdvanceObservedPreparedStrike()?.Phase=="Preparing","299ms advance preserves preparation");
   Check(f.Session.ReadObservedPreparedStrike(f.Control()).State?.Phase=="Preparing"&&ReferenceEquals(before,store.Read()),"read remains snapshot only");
   if(mode==1){var other=store.Read().Combat!.Targets.First(t=>t.Identity.EntityId!=source.EntityId&&catalog.Contains(3,t.Identity.X,t.Identity.Z));f.WritePose(f.Shift(other));}
   if(mode==2){var a=f.Pose;f.WritePose(f.Shift(f.Target));f.WritePose(a);}
   if(mode==3){var root=store.Read();store.DamageOrdinaryPlayer(f.Save.OwnerLease!,root,root.PlayerLife!.LifeSequence,root.PlayerLife.HealthRevision,1);}
   if(mode==4){f.Time.Now=301;var beforeRead=store.Read();Check(f.Session.ReadObservedPreparedStrike(f.Control()).State?.Phase=="Preparing"&&ReferenceEquals(beforeRead,store.Read()),"301ms Read never settles or mutates root");Check(f.Session.CancelObservedPreparedStrike(f.Control()).State?.Phase=="Cancelled","cancel wins after due before dispatch");Check(f.Session.Attack(request.Attack).Code=="Committed","cancel releases gate without consuming ordinary request");continue;}
   if(mode==5){var root=store.ClaimTrainingWeapon(f.Save.OwnerLease!,store.Read(),Guid.NewGuid().ToString("N"));store.EquipTrainingWeapon(f.Save.OwnerLease!,root,Guid.NewGuid().ToString("N"));}
   Fault? fault=null;if(mode is 6 or 7){fault=new(mode==6?QuestStoreFaultPoint.BeforeCommitPublish:QuestStoreFaultPoint.AfterCommitPublish);typeof(FreshCombatQuestStore).GetField("faults",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(store,fault);}
   if(mode==8)f.HostActive=false;
   if(mode==9)f.Position=f.Position with{Revision=f.Position.Revision+1};
   if(mode==11)
   {
    var external=new Fault(QuestStoreFaultPoint.AfterCommitPublish);typeof(FreshCombatQuestStore).GetField("faults",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(store,external);
    var root=store.Read();bool threw=false;try{store.DamageOrdinaryPlayer(f.Save.OwnerLease!,root,root.PlayerLife!.LifeSequence,root.PlayerLife.HealthRevision,1);}catch(IOException){threw=true;}
    Check(threw&&external.Fired&&store.IsFaulted,"actual independent player-damage publication faults Store before owner observation");
    f.RetireSession();var retained=f.Session.ReadObservedPreparedStrike(f.Control()).State;
    Check(retained?.Phase=="OutcomeUnknown"&&retained.Code=="OutcomeUnknown:owner_fault","direct Dispose preserves external Store uncertainty instead of cancelled");
    Check(!f.Session.CancelObservedPreparedStrike(f.Control()).Accepted&&!f.Session.StartObservedPreparedStrike(request with{PreparationSequence=2}).Accepted,"disposed externally-faulted owner cannot cancel or restart");continue;
   }
   if(mode==10){f.RetireSession();Check(f.Session.ReadObservedPreparedStrike(f.Control()).State?.Phase=="Cancelled","dispose retires pending observed owner");continue;}
   f.Time.Now=300;var done=f.Session.AdvanceObservedPreparedStrike()!;NewConfiguredObservedPreparedStrikeProtocol.Validate(done);
   if(mode is 6 or 7){Check(fault!.Fired&&done.Phase=="OutcomeUnknown"&&f.Session.IsFaulted,"real publication fault locks owner unknown");Check(!f.Session.CancelObservedPreparedStrike(f.Control()).Accepted&&!f.Session.StartObservedPreparedStrike(request with{PreparationSequence=2}).Accepted,"unknown cannot cancel or retry");continue;}
   if(mode is 2 or 3 or 8 or 9){Check(done.Phase is "Rejected" or "Cancelled","ABA/player-life/owner/position change rejects");Check(f.Target.Hp==hp,"invalid preparation did not damage target");continue;}
   Check(done.Phase=="Committed","299ms advance then300ms actual settlement commits");var after=store.Read();Check(after.Maps[3].Kind=="Damage"&&after.Combat!.Revision>before.Combat!.Revision,"real damage mutation persisted, not status-only success");
   Check(f.Target.Hp==hp-after.Maps[3].Damage,"actual authoritative damage including legal miss");
   Check(f.Session.AdvanceObservedPreparedStrike()==done&&ReferenceEquals(after,store.Read()),"terminal advance cannot publish twice");Check(f.Session.StartObservedPreparedStrike(request).Code=="Replay"&&ReferenceEquals(after,store.Read()),"terminal start replay cannot publish twice");
  }
  Console.WriteLine($"PASS {count} actual observed owner checks; no Host or default mode");
 }
 sealed class Fixture:IDisposable
 {
  bool closed,sessionClosed;internal readonly OrdinaryGenericFreshCreationPolicy Creation;
  internal readonly NewOrdinaryCharacterDirectory DirectoryOwner;readonly INewCharacterRootSession game;readonly NewCharacterManagementLease management;readonly MemoryStream transport=new();internal readonly NewConfiguredManualLevelWorldSave Save;internal readonly NewConfiguredManualLevelCombatSession Session;internal NewConfiguredWorldPosition Position;readonly object gate=new();internal uint SelectedEntity=source.EntityId;
  internal readonly Clock Time=new();internal bool HostActive=true;
  internal Fixture(bool pilot,bool v1=false)
  {
   string root=Path.GetFullPath($"tests/ObservedPreparedStrikeOwner/runtime/{flavor}/{++serial}");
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
