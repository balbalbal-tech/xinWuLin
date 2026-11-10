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
 static NewObservedPreparedStrikeRouteRequest Open(long id=1)=>new(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,id,NewObservedPreparedStrikeOperation.Open,null,null);
 static NewObservedPreparedStrikeRouteReply Send(NewConfiguredObservedPreparedStrikeRoute route,NewObservedPreparedStrikeRouteRequest request)=>route.Handle(NewConfiguredObservedPreparedStrikeRouteProtocol.Encode(request));
 static bool Invalid(Action operation){try{operation();return false;}catch(InvalidDataException){return true;}}
 internal static void Run(string ignored)
 {
  var open=Open();var bytes=NewConfiguredObservedPreparedStrikeRouteProtocol.Encode(open);Check(NewConfiguredObservedPreparedStrikeRouteProtocol.Decode(bytes)==open,"v2 codec exact Open roundtrip");
  byte[] exactBudget=Enumerable.Repeat((byte)' ',2048).ToArray();bytes.CopyTo(exactBudget,0);Check(NewConfiguredObservedPreparedStrikeRouteProtocol.Decode(exactBudget)==open,"exact2048B valid JSON including trailing whitespace accepted");Check(Invalid(()=>NewConfiguredObservedPreparedStrikeRouteProtocol.Decode(exactBudget.Concat(new byte[]{(byte)' '}).ToArray())),"2049B valid JSON rejected by byte budget");
  string validDeep="{}";for(int depth=0;depth<10;depth++)validDeep="{\"n\":"+validDeep+"}";using(var parsed=System.Text.Json.JsonDocument.Parse(validDeep,new System.Text.Json.JsonDocumentOptions{MaxDepth=32})){Check(parsed.RootElement.ValueKind==System.Text.Json.JsonValueKind.Object&&Invalid(()=>NewConfiguredObservedPreparedStrikeRouteProtocol.Decode(Encoding.UTF8.GetBytes(validDeep))),"structurally valid depth11 JSON exceeds codec depth8");}
  Check(Invalid(()=>NewConfiguredPreparedStrikeRouteProtocol.Decode(bytes)),"unchanged v1 codec rejects explicit v2 mode");
  var v1=new NewPreparedStrikeRouteRequest(1,NewConfiguredPreparedStrikeProtocol.Mode,1,NewPreparedStrikeOperation.Open,null,null);Check(Invalid(()=>NewConfiguredObservedPreparedStrikeRouteProtocol.Decode(NewConfiguredPreparedStrikeRouteProtocol.Encode(v1))),"v2 codec rejects v1 Open, no silent upgrade");
  foreach(string bad in new[]{"null","{}","[]","{\"version\":1,\"Version\":1}","{\"version\":1,\"mode\":\""+NewConfiguredObservedPreparedStrikeProtocol.Mode+"\",\"requestId\":1,\"operation\":0,\"unknown\":true}",new string(' ',2049),"{\"x\":{\"y\":{\"z\":{\"a\":{\"b\":{\"c\":{\"d\":{\"e\":{\"f\":{}}}}}}}}}}"})Check(Invalid(()=>NewConfiguredObservedPreparedStrikeRouteProtocol.Decode(Encoding.UTF8.GetBytes(bad))),"bounded malformed/unknown/duplicate/deep v2 JSON rejected");
  catalog=NewConfiguredWorldCatalog.Load(Path.GetFullPath("config/configured-world/maps.NEW168-170.v1.json"),Path.GetFullPath("client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));source=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json")).Monsters[100013604];
  using(var f=new LegacyFixture())using(var route=new NewConfiguredObservedPreparedStrikeRoute(f.Gate,f.Session,true,()=>new(f,true,true,false),f.Time)){var before=f.Save.Aggregate.Read();Check(Send(route,Open()).Code=="Rejected:owner_not_admitted","actual schema11 route Open rejected");Check(ReferenceEquals(before,f.Save.Aggregate.Read()),"legacy route denial never mutates root");}
  for(int mode=0;mode<7;mode++)using(var f=new Fixture(true,false,false))
  {
   var root=f.Save.Aggregate.Read();var validScope=new NewObservedPreparedStrikeScope(root.CharacterId,f.Save.ConnectionGeneration,3,f.Position.MapEpoch,root.Combat!.InstanceId,root.PlayerLife!.LifeSequence);
   using(var unopened=f.Route(true)){var premature=new NewObservedPreparedStrikeRouteRequest(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,1,NewObservedPreparedStrikeOperation.Read,null,new(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,1,validScope));Check(Send(unopened,premature).Code=="Rejected:not_negotiated","valid Read cannot bypass explicit route Open");}
   NewConfiguredObservedPreparedStrikeRoute? local=null;local=f.Route(mode!=6,mode==5?()=>local!.Dispose():null);using var route=local;var before=f.Save.Aggregate.Read();
   var opened=Send(route,Open());
   if(mode==5){Check(opened.Code=="Rejected:retired"&&!opened.Accepted,"retirement inside Open observer suppresses stale success");Check(route.Advance() is null&&ReferenceEquals(before,f.Save.Aggregate.Read()),"retired Open has no settlement/root mutation");continue;}
   if(mode==6){Check(opened.Code=="Rejected:server_disabled"&&ReferenceEquals(before,f.Save.Aggregate.Read()),"server-disabled v2 route never enables owner");continue;}
   Check(opened.Accepted&&opened.Code=="Opened"&&opened.Mode==NewConfiguredObservedPreparedStrikeProtocol.Mode,"actual schema14 exact v2 route opened");Check(Send(route,Open()).Code=="Opened","identical Open replay retained");
   var request=f.Request();var prepare=new NewObservedPreparedStrikeRouteRequest(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,2,NewObservedPreparedStrikeOperation.Prepare,request,null);
   byte[] preparedBytes=NewConfiguredObservedPreparedStrikeRouteProtocol.Encode(prepare);string json=Encoding.UTF8.GetString(preparedBytes);string duplicate=json.Replace("\"preparationSequence\":1","\"preparationSequence\":1,\"PreparationSequence\":1");Check(duplicate!=json&&Invalid(()=>NewConfiguredObservedPreparedStrikeRouteProtocol.Decode(Encoding.UTF8.GetBytes(duplicate))),"nested case-insensitive duplicate rejected");
   Check(Invalid(()=>NewConfiguredObservedPreparedStrikeRouteProtocol.Encode(prepare with{Start=request with{Mode=NewConfiguredPreparedStrikeProtocol.Mode}})),"nested v1 start mode rejected by v2 contract");
   Check(Send(route,prepare).Code=="Preparing","route creates actual owner preparation");Check(Send(route,prepare).Code=="Replay","exact Prepare replay does not recapture");Check(Send(route,prepare with{Start=request with{Attack=request.Attack with{RequestSequence=2}}}).Code=="Rejected:sequence","same route requestId different contents rejected");
   f.Time.Now=301;var read=new NewObservedPreparedStrikeRouteRequest(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,3,NewObservedPreparedStrikeOperation.Read,null,f.Control());Check(Send(route,read).State?.Phase=="Preparing"&&ReferenceEquals(before,f.Save.Aggregate.Read()),"route Read afterdue cannot settle");
   if(mode==1){var cancel=read with{RequestId=4,Operation=NewObservedPreparedStrikeOperation.Cancel};Check(Send(route,cancel).State?.Phase=="Cancelled","route late cancel wins before dispatch");Check(route.Advance() is null&&f.Session.Attack(request.Attack).Code=="Committed","cancel event not duplicated and ordinary request remains usable");continue;}
   if(mode==4){route.Dispose();Check(route.Advance() is null&&!Send(route,read with{RequestId=4}).Accepted,"retired pending route emits nothing and rejects further input");Check(f.Session.ReadObservedPreparedStrike(f.Control()).State?.Phase=="Cancelled"&&ReferenceEquals(before,f.Save.Aggregate.Read()),"retirement cancels pending owner without Store mutation");continue;}
   Fault? fault=null;if(mode is 2 or 3){fault=new(mode==2?QuestStoreFaultPoint.BeforeCommitPublish:QuestStoreFaultPoint.AfterCommitPublish);typeof(FreshCombatQuestStore).GetField("faults",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(f.Save.Aggregate,fault);}
   var terminal=route.Advance();Check(terminal is not null,"Advance returns actual owner terminal event");
   if(mode is 2 or 3){Check(fault!.Fired&&terminal!.State.Phase=="OutcomeUnknown"&&!terminal.RequiresCommittedReconciliation&&f.Session.IsFaulted,"actual publication uncertainty is not committed reconciliation");Check(route.Advance() is null,"unknown terminal emitted once, no retry");Check(!Send(route,read with{RequestId=4,Operation=NewObservedPreparedStrikeOperation.Cancel}).Accepted,"unknown route cannot cancel uncertain outcome");continue;}
   Check(terminal!.State.Phase=="Committed"&&terminal.RequiresCommittedReconciliation&&f.Save.Aggregate.Read().Maps[3].Kind=="Damage","Advance commits actual Damage and requests reconciliation once");var after=f.Save.Aggregate.Read();Check(route.Advance() is null&&ReferenceEquals(after,f.Save.Aggregate.Read()),"repeated Advance never publishes or emits twice");
  }
  Console.WriteLine($"PASS {count} no-opcode v2 route component checks; no Host/TCP registration");
 }
 sealed class LegacyFixture:IDisposable
 {
  internal readonly object Gate=new();internal readonly Clock Time=new();internal readonly NewConfiguredManualLevelWorldSave Save;internal readonly NewConfiguredManualLevelCombatSession Session;internal readonly NewConfiguredWorldPosition Position;
  internal LegacyFixture()
  {
   string path=Path.GetFullPath($"tests/ObservedPreparedStrikeRoute/runtime/{flavor}/legacy11");Directory.CreateDirectory(Path.GetDirectoryName(path)!);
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
  internal Fixture(bool pilot,bool v1=false,bool enable=true)
  {
   string root=Path.GetFullPath($"tests/ObservedPreparedStrikeRoute/runtime/{flavor}/{++serial}");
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
