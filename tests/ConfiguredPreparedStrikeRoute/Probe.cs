using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201.Persistence;
static class Probe
{
 static int checks,serial;static void Check(bool value,string name){if(!value)throw new Exception(name);Console.WriteLine($"PASS {++checks} {name}");}
 static NewConfiguredWorldCatalog catalog=null!;static NewConfiguredPopulationCatalog population=null!;static NewDefaultGenericQuestStartup startup=null!;static MonsterRow target=null!;
 static readonly string config=Path.GetFullPath("config/new-configured-world");
 sealed class Clock:TimeProvider{public long Now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now;}
 sealed class Fault(Action? callback=null,bool throws=true):IQuestStoreFaultInjector{public bool Fired;public void Hit(QuestStoreFaultPoint p){if(p==QuestStoreFaultPoint.AfterCommitPublish){Fired=true;callback?.Invoke();if(throws)throw new IOException("controlled_after_publish");}}}
 internal static void Run()
 {
  catalog=NewConfiguredWorldCatalog.Load(Path.GetFullPath("config/configured-world/maps.NEW168-170.v1.json"),Path.GetFullPath("client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
  population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
  var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));target=registry.Monsters.Values.Where(m=>m.MapId==9&&catalog.Contains(9,m.X,m.Z)).OrderBy(m=>m.EntityId).First();
  Directory.CreateDirectory(Path.GetFullPath("tests/ConfiguredPreparedStrikeRoute/runtime"));
  NewPreparedStrikeRouteRequest Open(long id=1)=>new(1,NewConfiguredPreparedStrikeProtocol.Mode,id,NewPreparedStrikeOperation.Open,null,null);
  byte[] Bytes(NewPreparedStrikeRouteRequest r)=>NewConfiguredPreparedStrikeRouteProtocol.Encode(r);
  NewPreparedStrikeRouteReply Send(NewConfiguredPreparedStrikeRoute route,NewPreparedStrikeRouteRequest request)=>route.Handle(Bytes(request));
  Check(NewConfiguredPreparedStrikeRouteProtocol.Request==63071&&NewConfiguredPreparedStrikeRouteProtocol.Reply==63072,"coordinator-reserved NEW wire identifiers, not original opcode");
  Check(NewConfiguredPreparedStrikeRouteProtocol.Decode(Bytes(Open()))==Open(),"exact open codec roundtrip");
  using(var f=new Fixture())
  {
   using(var disabled=new NewConfiguredPreparedStrikeRoute(f.Gate,f.Session,false,f.Observe,f.Time))Check(!Send(disabled,Open()).Accepted&&f.Session.PreparedStrikeScope is null,"server opt-out never enables owned component");
   using var route=new NewConfiguredPreparedStrikeRoute(f.Gate,f.Session,true,f.Observe,f.Time);
   foreach(string bad in new[]{"{}","null","{\"version\":1,\"version\":1}","{\"version\":1,\"VERSION\":1}","[]"})Check(!route.Handle(System.Text.Encoding.UTF8.GetBytes(bad)).Accepted,"malformed/duplicate/unknown shape rejected: "+bad);
   string validOpen=System.Text.Encoding.UTF8.GetString(Bytes(Open()));Check(!route.Handle(System.Text.Encoding.UTF8.GetBytes(validOpen[..^1]+",\"extra\":1}")).Accepted,"otherwise valid Open unknown property rejected");
   Check(!route.Handle(System.Text.Encoding.UTF8.GetBytes("{\"x\":"+new string('[',9)+"0"+new string(']',9)+"}")).Accepted,"JSON depth greater than8 rejected");
   Check(!route.Handle(new byte[2049]).Accepted,"request byte budget rejects before state mutation");
   var prepare=new NewPreparedStrikeRouteRequest(1,NewConfiguredPreparedStrikeProtocol.Mode,2,NewPreparedStrikeOperation.Prepare,f.Request(),null);
   Check(!Send(route,prepare).Accepted&&f.Session.PreparedStrikeScope is null,"client must explicitly negotiate before preparation");
   f.Roster=false;Check(!Send(route,Open(3)).Accepted&&f.Session.PreparedStrikeScope is null,"open waits actual complete roster acknowledgement");f.Roster=true;
   var opened=Send(route,Open(4));Check(opened.Accepted&&opened.Version==1&&opened.Mode==NewConfiguredPreparedStrikeProtocol.Mode&&opened.Scope==f.Session.PreparedStrikeScope,"double-sided explicit opening returns actual server scope");
   prepare=prepare with{RequestId=5,Start=f.Request()};var forged=prepare with{Start=prepare.Start! with{Scope=prepare.Start!.Scope with{ConnectionGeneration=prepare.Start.Scope.ConnectionGeneration+1}}};
   Check(!Send(route,forged).Accepted,"client forged positive connection scope is not authority");
   prepare=prepare with{RequestId=6};Check(Send(route,prepare).Accepted,"actual owner starts via route");
   var read=new NewPreparedStrikeRouteRequest(1,NewConfiguredPreparedStrikeProtocol.Mode,7,NewPreparedStrikeOperation.Read,null,f.Control());
   Check(Send(route,read).State?.Phase=="Preparing","read reports preparation without settlement");
   f.Time.Now=299;Check(route.Advance() is null,"no premature event");f.Time.Now=300;var done=route.Advance();
   Check(done is{RequiresCommittedReconciliation:true,State.Phase:"Committed"},"one actual committed event requests existing Host reconciliation");
   Check(route.Advance() is null,"repeated tick never republishes committed side effects");
   Check(Send(route,read).State?.Phase=="Committed","duplicate read refreshes terminal, never returns cached Preparing");
   Check(!Send(route,Open(1)).Accepted,"older request watermark cannot reopen/rebind");
  }
  using(var f=new Fixture())
  {
   using var route=new NewConfiguredPreparedStrikeRoute(f.Gate,f.Session,true,f.Observe,f.Time);Send(route,Open());
   var start=f.Request();Send(route,new(1,NewConfiguredPreparedStrikeProtocol.Mode,2,NewPreparedStrikeOperation.Prepare,start,null));
   Send(route,new(1,NewConfiguredPreparedStrikeProtocol.Mode,3,NewPreparedStrikeOperation.Read,null,f.Control()));
   route.Dispose();Check(f.Session.Attack(start.Attack).Code=="Committed","route retirement after Read still cancels active preparation without consuming ordinary sequence");
   Check(!Send(route,Open(4)).Accepted&&route.Advance() is null,"retired route cannot reopen or advance");
  }
  using(var f=new Fixture())
  {
   using var route=new NewConfiguredPreparedStrikeRoute(f.Gate,f.Session,true,f.Observe,f.Time);Send(route,Open());
   Send(route,new(1,NewConfiguredPreparedStrikeProtocol.Mode,2,NewPreparedStrikeOperation.Prepare,f.Request(),null));f.Roster=false;f.Time.Now=300;
   Check(route.Advance() is{RequiresCommittedReconciliation:false,State.Phase:"Cancelled"},"lost roster cancels, not unknown or damage");Check(route.Advance() is null,"cancellation event only once");
  }
  using(var f=new Fixture())
  {
   using var route=new NewConfiguredPreparedStrikeRoute(f.Gate,f.Session,true,f.Observe,f.Time);Send(route,Open());var start=f.Request();
   var request=new NewPreparedStrikeRouteRequest(1,NewConfiguredPreparedStrikeProtocol.Mode,2,NewPreparedStrikeOperation.Prepare,start,null);Send(route,request);
   var fault=new Fault();typeof(FreshCombatQuestStore).GetField("faults",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(f.Save.Aggregate,fault);f.Time.Now=300;
   Check(route.Advance() is{RequiresCommittedReconciliation:false,State.Phase:"OutcomeUnknown"}&&fault.Fired,"actual post-publication unknown is never committed-publication instruction");
   Check(!Send(route,request).Accepted&&f.Session.IsFaulted,"duplicate Prepare after unknown cannot replay earlier accepted Preparing");
   route.Dispose();Check(f.Session.IsFaulted&&f.Session.ReadPreparedStrike(f.Control()).State?.Phase=="OutcomeUnknown","retire cannot cancel away published unknown");
  }
  foreach(string when in new[]{"open","prepare","advance"})using(var f=new Fixture())
  {
   using var route=new NewConfiguredPreparedStrikeRoute(f.Gate,f.Session,true,f.Observe,f.Time);
   if(when!="open")Send(route,Open());
   var start=f.Request();var prepare=new NewPreparedStrikeRouteRequest(1,NewConfiguredPreparedStrikeProtocol.Mode,2,NewPreparedStrikeOperation.Prepare,start,null);
   if(when=="advance")Send(route,prepare);
   var before=f.Save.Aggregate.Read();f.OnObserve=route.Dispose;f.Time.Now=300;
   if(when=="open")Check(!Send(route,Open()).Accepted,"Observe reentrant retirement denies opening");
   if(when=="prepare")Check(!Send(route,prepare).Accepted,"Observe reentrant retirement denies preparation");
   if(when=="advance")Check(route.Advance() is null&&f.Session.ReadPreparedStrike(f.Control()).State?.Phase=="Cancelled","Observe retirement at due cancels before Attack and emits no event");
   Check(ReferenceEquals(before,f.Save.Aggregate.Read()),"no store/HP mutation after Observe retirement: "+when);
   Check(route.Advance() is null&&!Send(route,Open(8)).Accepted,"retirement remains closed: "+when);
  }
  foreach(bool throws in new[]{false,true})using(var f=new Fixture())
  {
   using var route=new NewConfiguredPreparedStrikeRoute(f.Gate,f.Session,true,f.Observe,f.Time);Send(route,Open());
   Send(route,new(1,NewConfiguredPreparedStrikeProtocol.Mode,2,NewPreparedStrikeOperation.Prepare,f.Request(),null));
   var fault=new Fault(route.Dispose,throws);typeof(FreshCombatQuestStore).GetField("faults",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(f.Save.Aggregate,fault);f.Time.Now=300;
   Check(route.Advance() is null&&fault.Fired,"no outgoing event when actual publication callback retires route");
   Check(f.Session.ReadPreparedStrike(f.Control()).State?.Phase==(throws?"OutcomeUnknown":"Committed"),"settlement already entered preserves exact terminal, never fake cancel");
   if(throws)Check(f.Session.IsFaulted,"retired post-publication exception remains unknown locked");
  }
  Console.WriteLine($"PASS {checks} prepared route component checks; explicit negotiation, genuine owner, reserved opcode, no Host registration/UI enablement");
 }
 sealed class Fixture:IDisposable
 {
  internal readonly string Root=Path.GetFullPath("tests/ConfiguredPreparedStrikeRoute/runtime/directory"+(++serial));
  internal readonly NewOrdinaryCharacterDirectory DirectoryOwner;readonly INewCharacterRootSession game;readonly NewCharacterManagementLease management;readonly NewCharacterDirectoryListing listing;readonly NewCharacterDirectoryRow character;
  internal readonly NewConfiguredManualLevelWorldSave Save;internal readonly NewConfiguredManualLevelCombatSession Session;internal readonly Clock Time=new();readonly object gate=new();readonly MemoryStream transport=new();internal NewConfiguredWorldPosition Position;readonly WorldCombatCore core;
  internal Fixture()
  {
   var factory=new NewOrdinaryCharacterWorldRootFactory(catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup);
   string credential=Guid.NewGuid().ToString("N")+Guid.NewGuid().ToString("N"); // fresh isolated fixture only; never log/write plaintext
   DirectoryOwner=NewOrdinaryCharacterDirectory.CreateFresh(Root,factory,credential);management=DirectoryOwner.Authenticate(credential);
   var initial=DirectoryOwner.List(management);var permit=DirectoryOwner.PrepareCreate(management,initial.Revision,Guid.NewGuid(),"技能测"+serial,1);var created=DirectoryOwner.ConfirmCreate(management,permit);
   listing=DirectoryOwner.List(management);character=created.Character!;game=DirectoryOwner.OpenGameplay(management,DirectoryOwner.Select(management,listing.Revision,character.SlotId));Save=game.WorldSave;
   Check(Save.Aggregate.StorageSchemaVersion==14&&Save.Aggregate.IsTrainingDamageProfile&&Save.Position.ClientMapId==25,"actual default factory creates map25 schema14 named root");
   var authorization=new NewOrdinaryCharacterSelectionAuthorization(DirectoryOwner,management,game,transport,listing,character);
   using var wrongStream=new MemoryStream();Check(!Save.AuthorizeDirectorySelection(authorization,wrongStream,authorization.Result.SelectionId,""),"wrong stream cannot consume genuine character authorization");
   Check(Save.AuthorizeDirectorySelection(authorization,transport,authorization.Result.SelectionId,""),"real same-stream one-use directory authorization");
   Check(!Save.AuthorizeDirectorySelection(authorization,transport,authorization.Result.SelectionId,""),"directory authorization cannot be replayed");
   // Trusted test map transition, NOT proof of portal/Host routing. Map25 has no combat source roster.
   Position=new(9,1000009,Save.Position.MapEpoch+1,Save.Position.Revision+1,target.X,target.Z);
   Session=new(gate,Save,catalog,population,()=>Position,Position);core=(WorldCombatCore)typeof(NewConfiguredManualLevelCombatSession).GetField("core",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(Session)!;

  }
  internal bool Roster=true;
  internal object Gate=>gate;
  internal Action? OnObserve;
  internal NewPreparedStrikeHostFrame Observe(){OnObserve?.Invoke();return new(transport,DirectoryOwner.IsCurrentGameplay(management,game,listing.DirectoryId,listing.Revision,character),Roster,false);}
  internal NewPreparedStrikeStart Request(){var targetState=core.Snapshot().Targets.Single(t=>t.Identity.EntityId==target.EntityId);return new(1,NewConfiguredPreparedStrikeProtocol.Mode,NewConfiguredPreparedStrikeProtocol.Slot,1,Session.PreparedStrikeScope??new(Save.Aggregate.Read().CharacterId,Save.ConnectionGeneration,9,Position.MapEpoch,Session.InstanceId,Save.Aggregate.Read().PlayerLife!.LifeSequence),new(1,1,9,Position.MapEpoch,Position.Revision,target.EntityId,targetState.Generation,targetState.Revision){RuntimePoseRevision=Save.Aggregate.Read().OrdinaryPoses!.PoseRevision});}
  internal NewPreparedStrikeControl Control()=>new(1,NewConfiguredPreparedStrikeProtocol.Mode,1,Session.PreparedStrikeScope!);
  public void Dispose(){Session.Dispose();game.Dispose();DirectoryOwner.Dispose();transport.Dispose();}
 }
}
