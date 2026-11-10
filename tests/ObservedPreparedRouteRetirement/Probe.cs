using System.Text;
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
 sealed class RetireFault(QuestStoreFaultPoint point,Action retire,bool throws):IQuestStoreFaultInjector
 {
  internal int Calls;public void Hit(QuestStoreFaultPoint actual){if(actual!=point)return;Calls++;retire();if(throws)throw new IOException("controlled retirement plus publication fault");}
 }
 static NewObservedPreparedStrikeRouteReply Send(NewConfiguredObservedPreparedStrikeRoute route,NewObservedPreparedStrikeRouteRequest request)=>route.Handle(NewConfiguredObservedPreparedStrikeRouteProtocol.Encode(request));
 internal static void Run(string ignored)
 {
  catalog=NewConfiguredWorldCatalog.Load(Path.GetFullPath("config/configured-world/maps.NEW168-170.v1.json"),Path.GetFullPath("client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));source=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json")).Monsters[100013604];
  for(int mode=0;mode<4;mode++)using(var f=new Fixture(true,false,false))using(var route=f.Route(true))
  {
   var opened=Send(route,new(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,1,NewObservedPreparedStrikeOperation.Open,null,null));Check(opened.Accepted,"actual owner route explicitly opened before retirement fixture");
   var request=f.Request();Check(Send(route,new(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,2,NewObservedPreparedStrikeOperation.Prepare,request,null)).Accepted,"actual pending preparation before publication callback");
   string aggregate=Directory.GetDirectories(f.Root,"aggregate",SearchOption.AllDirectories).Single();int before=Directory.GetFiles(aggregate,"commit-*.json").Length;var old=f.Save.Aggregate.Read();int oldHp=f.Target.Hp;
   var point=mode%2==0?QuestStoreFaultPoint.BeforeCommitPublish:QuestStoreFaultPoint.AfterCommitPublish;bool throws=mode>=2;var hook=new RetireFault(point,route.Dispose,throws);typeof(FreshCombatQuestStore).GetField("faults",BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(f.Save.Aggregate,hook);
   f.Time.Now=300;var emitted=route.Advance();Check(hook.Calls==1,"selected actual publication hook ran once");Check(emitted is null,"retirement during publication suppresses outgoing terminal event");
   var terminal=f.Session.ReadObservedPreparedStrike(f.Control()).State;int commits=Directory.GetFiles(aggregate,"commit-*.json").Length;
   if(!throws)
   {
    Check(terminal?.Phase=="Committed"&&!f.Session.IsFaulted&&!f.Save.Aggregate.IsFaulted,"retiring route does not undo or relabel a committed owned attack");var current=f.Save.Aggregate.Read();Check(commits==before+1&&current.Maps[3].Kind=="Damage"&&current.Combat!.Revision>old.Combat!.Revision,"actual single durable Damage remains after event suppression");Check(f.Target.Hp==oldHp-current.Maps[3].Damage,"authoritative damage including legal miss retained");
    Check(route.Advance() is null&&ReferenceEquals(current,f.Save.Aggregate.Read()),"closed route does not repeat completed mutation");
   }
   else
   {
    Check(terminal?.Phase=="OutcomeUnknown"&&f.Session.IsFaulted&&f.Save.Aggregate.IsFaulted,"retirement plus actual publication fault remains owner Unknown");Check(commits==before+(point==QuestStoreFaultPoint.AfterCommitPublish?1:0),"real before/after durable commit-file boundary preserved");Check(route.Advance() is null,"retired uncertain route does not retry settlement");Check(!f.Session.CancelObservedPreparedStrike(f.Control()).Accepted,"uncertainty cannot be cancelled into certainty");
   }
   Check(!Send(route,new(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,3,NewObservedPreparedStrikeOperation.Read,null,f.Control())).Accepted,"retired route rejects further requests without new publication");Check(Directory.GetFiles(aggregate,"commit-*.json").Length==commits&&hook.Calls==1,"post-retirement calls make no second publication attempt");
  }
  Console.WriteLine($"PASS {count} actual publication callback route-retirement checks; not arbitrary Session Dispose reentrancy");
 }
 sealed class Fixture:IDisposable
 {
  internal readonly string Root;bool closed,sessionClosed;internal readonly OrdinaryGenericFreshCreationPolicy Creation;
  internal readonly NewOrdinaryCharacterDirectory DirectoryOwner;readonly INewCharacterRootSession game;readonly NewCharacterManagementLease management;readonly MemoryStream transport=new();internal readonly NewConfiguredManualLevelWorldSave Save;internal readonly NewConfiguredManualLevelCombatSession Session;internal NewConfiguredWorldPosition Position;readonly object gate=new();internal uint SelectedEntity=source.EntityId;
  internal readonly Clock Time=new();internal bool HostActive=true;
  internal Fixture(bool pilot,bool v1=false,bool enable=true)
  {
   string root=Root=Path.GetFullPath($"tests/ObservedPreparedRouteRetirement/runtime/{flavor}/{++serial}");
   Directory.CreateDirectory(Path.GetDirectoryName(root)!); // Parent only; actual character root must remain absent.
   var factory=new NewOrdinaryCharacterWorldRootFactory(catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,pilot?NewConfiguredOrdinaryProximityPolicy.Pilot:null);
   Creation=factory.CreatePolicy("返位测"+serial,1);
   string credential=Guid.NewGuid().ToString("N")+Guid.NewGuid().ToString("N");DirectoryOwner=NewOrdinaryCharacterDirectory.CreateFresh(root,factory,credential);management=DirectoryOwner.Authenticate(credential);
   var list=DirectoryOwner.List(management);var permit=DirectoryOwner.PrepareCreate(management,list.Revision,Guid.NewGuid(),"返位测"+serial,1);var created=DirectoryOwner.ConfirmCreate(management,permit);list=DirectoryOwner.List(management);var character=created.Character!;game=DirectoryOwner.OpenGameplay(management,DirectoryOwner.Select(management,list.Revision,character.SlotId));Save=game.WorldSave;
   var auth=new NewOrdinaryCharacterSelectionAuthorization(DirectoryOwner,management,game,transport,list,character);Check(Save.AuthorizeDirectorySelection(auth,transport,auth.Result.SelectionId,""),"actual fresh default14 directory selection authority");Check(Save.Aggregate.StorageSchemaVersion==14,"current actual Store schema14");
   Position=new(3,1000003,Save.Position.MapEpoch+1,Save.Position.Revision+1,source.X,source.Z);Session=new(gate,Save,catalog,population,()=>Position,Position);
   bool found=false;for(int i=0;i<32;i++){double angle=i*Math.PI/16,x=Math.Cos(angle),z=Math.Sin(angle);if(catalog.ContainsSegment(3,source.X,source.Z,source.X+x*13,source.Z+z*13)){found=true;break;}}
   Check(found,"actual source map navigation supports bounded test direction; no synthetic mesh");
   if(!enable)return;
   if(v1)Check(Session.EnablePreparedStrike(gate,true,NewConfiguredPreparedStrikeProtocol.Mode,()=>{Check(!TryObservedEnable(),"v1 observer reentrant v2 enable rejected");return new(transport,HostActive,true,false);},Time),"explicit v1 owner enables unchanged");
   else Check(Session.EnableObservedPreparedStrike(gate,true,NewConfiguredObservedPreparedStrikeProtocol.Mode,()=>{Check(!EnableOther(),"v2 observer reentrant v1 enable rejected");return new(transport,HostActive,true,false);},Time),"explicit observed v2 schema14 owner enables");
  }
  internal WorldCombatCore Core=>(WorldCombatCore)typeof(NewConfiguredManualLevelCombatSession).GetField("core",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(Session)!;
  internal WorldCombatCore.OwnerHandle CoreOwner=>(WorldCombatCore.OwnerHandle)typeof(NewConfiguredManualLevelCombatSession).GetField("owner",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(Session)!;
  internal MapJournal Journal=>Session.TalkFamilyOwnedJournal;
  internal ObservedAttackRequest RawRequest(long sequence=1){var root=Save.Aggregate.Read();var target=Target;return new(new(sequence,3,Position.MapEpoch,Position.Revision,target.Identity.EntityId,target.Generation,target.Revision),root.OrdinaryPoses!.PoseRevision);}
  internal NewConfiguredObservedPreparedStrikeRoute Route(bool enabled,Action? observe=null)=>new(gate,Session,enabled,()=>{observe?.Invoke();return new(transport,HostActive,true,false);},Time);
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
