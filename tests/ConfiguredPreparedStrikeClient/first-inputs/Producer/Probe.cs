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
 internal static void Run()
 {
  catalog=NewConfiguredWorldCatalog.Load(Path.GetFullPath("config/configured-world/maps.NEW168-170.v1.json"),Path.GetFullPath("client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
  population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
  var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));target=registry.Monsters.Values.Where(m=>m.MapId==9&&catalog.Contains(9,m.X,m.Z)).OrderBy(m=>m.EntityId).First();
  Directory.CreateDirectory("tests/ConfiguredPreparedStrikeClient/runtime/producer");
  var scenarios=new List<object>();
  foreach(bool settle in new[]{false,true})
  {
   using var f=new Fixture();using var route=new NewConfiguredPreparedStrikeRoute(f.Gate,f.Session,true,f.Observe,f.Time);
   NewPreparedStrikeRouteReply Send(NewPreparedStrikeRouteRequest req)=>route.Handle(NewConfiguredPreparedStrikeRouteProtocol.Encode(req));
   var open=Send(new(1,NewConfiguredPreparedStrikeProtocol.Mode,1,NewPreparedStrikeOperation.Open,null,null));
   var start=f.Request();var preparing=Send(new(1,NewConfiguredPreparedStrikeProtocol.Mode,2,NewPreparedStrikeOperation.Prepare,start,null));
   NewPreparedStrikeRouteReply? evt=null;
   if(settle){f.Time.Now=300;var actual=route.Advance()??throw new Exception("expected terminal");var state=actual.State;evt=new(0,state.Phase is "Committed" or "Cancelled",state.Code,state.Scope,state);}
   var cancelled=Send(new(1,NewConfiguredPreparedStrikeProtocol.Mode,3,NewPreparedStrikeOperation.Cancel,null,f.Control()));
   Check(open.Code=="Opened"&&preparing.Code=="Preparing"&&cancelled.Code==(settle?"Terminal":"Cancelled"),"actual route produces operation-specific envelope");
   byte[] Wire(NewPreparedStrikeRouteReply reply)=>Jianxia2.Shared.WireJson.Encode(reply);
   scenarios.Add(new{settle,start,open=Wire(open),preparing=Wire(preparing),cancelled=Wire(cancelled),terminal=evt is null?null:Wire(evt)});
  }
  File.WriteAllBytes("tests/ConfiguredPreparedStrikeClient/runtime/route-wire.json",JsonSerializer.SerializeToUtf8Bytes(scenarios,new JsonSerializerOptions(JsonSerializerDefaults.Web)));
  Console.WriteLine("PASS two actual default14 route/session wire scenarios; fixture saves remain private locally");
 }
 sealed class Fixture:IDisposable
 {
  internal readonly string Root=Path.GetFullPath("tests/ConfiguredPreparedStrikeClient/runtime/producer/directory"+(++serial));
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
  internal Action? OnObserve = null;
  internal NewPreparedStrikeHostFrame Observe(){OnObserve?.Invoke();return new(transport,DirectoryOwner.IsCurrentGameplay(management,game,listing.DirectoryId,listing.Revision,character),Roster,false);}
  internal NewPreparedStrikeStart Request(){var targetState=core.Snapshot().Targets.Single(t=>t.Identity.EntityId==target.EntityId);return new(1,NewConfiguredPreparedStrikeProtocol.Mode,NewConfiguredPreparedStrikeProtocol.Slot,1,Session.PreparedStrikeScope??new(Save.Aggregate.Read().CharacterId,Save.ConnectionGeneration,9,Position.MapEpoch,Session.InstanceId,Save.Aggregate.Read().PlayerLife!.LifeSequence),new(1,1,9,Position.MapEpoch,Position.Revision,target.EntityId,targetState.Generation,targetState.Revision){RuntimePoseRevision=Save.Aggregate.Read().OrdinaryPoses!.PoseRevision});}
  internal NewPreparedStrikeControl Control()=>new(1,NewConfiguredPreparedStrikeProtocol.Mode,1,Session.PreparedStrikeScope!);
  public void Dispose(){Session.Dispose();game.Dispose();DirectoryOwner.Dispose();transport.Dispose();}
 }
}
