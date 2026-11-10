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
  Directory.CreateDirectory(Path.GetFullPath("tests/ConfiguredPreparedStrikeHost/runtime"));
  NewConfiguredPreparedStrikeRoute Open(Fixture f)
  {
   var route=new NewConfiguredPreparedStrikeRoute(f.Gate,f.Session,true,f.Observe,f.Time);var reply=route.Handle(NewConfiguredPreparedStrikeRouteProtocol.Encode(new(1,NewConfiguredPreparedStrikeProtocol.Mode,1,NewPreparedStrikeOperation.Open,null,null)));Check(reply.Accepted,"genuine default14 Open for Host integration component");return route;
  }
  void Prepare(Fixture f,NewConfiguredPreparedStrikeRoute route)=>Check(route.Handle(NewConfiguredPreparedStrikeRouteProtocol.Encode(new(1,NewConfiguredPreparedStrikeProtocol.Mode,2,NewPreparedStrikeOperation.Prepare,f.Request(),null))).Accepted,"real prepared request accepted");
  bool Publish(Fixture f,NewPreparedStrikeRouteEvent evt,List<string> trace)
  {
   using var stream=new MemoryStream();var state=evt.State;var reply=new NewPreparedStrikeRouteReply(0,state.Phase is "Committed" or "Cancelled",state.Code,state.Scope,state);
   Task Step(string name){trace.Add(name);return Task.CompletedTask;}
   bool ok=ExtractedHostCalls.Publish(state,reply,stream,CancellationToken.None,f.Session,()=>{Check(stream.Length>0,"actual prepared frame written before death reconciliation");trace.Add("reconcile");},()=>Step("health"),()=>Step("progress"),()=>Step("state"),()=>Step("reaction")).GetAwaiter().GetResult();
   stream.Position=0;var packet=Jianxia2.Shared.FrameCodec.ReadAsync(stream).GetAwaiter().GetResult();Check(packet?.Opcode==63072,"actual verbatim Host publication serializes reserved NEW reply");return ok;
  }
  using(var f=new Fixture())
  {
   using var route=Open(f);Prepare(f,route);var request=f.Request();
   var blocked=ExtractedHostCalls.Attack(f.Gate,f.Session,request.Attack,f.Position);
   Check(blocked.Result.Code=="Rejected:prepared_strike_busy"&&blocked.Clears==0&&blocked.Invalidations==0,"actual Host dispatch refuses ordinary before any ClearPath/grant effect");
   route.Handle(NewConfiguredPreparedStrikeRouteProtocol.Encode(new(1,NewConfiguredPreparedStrikeProtocol.Mode,3,NewPreparedStrikeOperation.Cancel,null,f.Control())));
   var normal=ExtractedHostCalls.Attack(f.Gate,f.Session,request.Attack,f.Position);
   Check(normal.Result.Code=="Committed"&&normal.Clears==1&&normal.Invalidations==9,"after cancel ordinary original side effects and authoritative attack run once");
  }
  using(var f=new Fixture())
  {
   using var route=Open(f);Prepare(f,route);f.Time.Now=300;var order=new List<string>();
   var evt=ExtractedHostCalls.Tick(f.Gate,route,()=>{order.Add("ordinary-ai-complete");return Task.CompletedTask;}).GetAwaiter().GetResult()!;
   Check(order.SequenceEqual(new[]{"ordinary-ai-complete"})&&evt.State.Phase=="Committed","production awaited ordinary callback before real prepared settlement");
   var effects=ExtractedHostCalls.Effects(f.Gate,evt);Check(effects is{Clears:1,Invalidations:9},"actual prepared known-commit statement retires all old grants");
   var trace=new List<string>();Check(Publish(f,evt,trace)&&trace.SequenceEqual(new[]{"reconcile","health","progress","state","reaction"}),"actual prepared caller preserves reconcile Health Progress State reaction order");
   Check(ExtractedHostCalls.Tick(f.Gate,route,()=>Task.CompletedTask).GetAwaiter().GetResult() is null,"later Host tick does not republish prior commit");
  }
  using(var f=new Fixture())
  {
   using var route=Open(f);Prepare(f,route);var root=f.Save.Aggregate.Read();var other=root.Maps[9].After.Targets.First(x=>x.Identity.EntityId!=target.EntityId);
   var pose=f.Save.Aggregate.ReadOrdinaryPose(root,other);var beforeTarget=root.Maps[9].After.Targets.Single(x=>x.Identity.EntityId==target.EntityId);
   f.Save.Aggregate.CommitOrdinaryPoses(f.Save.OwnerLease!,f.Session.TalkFamilyOwnedJournal,root,root.OrdinaryPoses!.PoseRevision,new[]{pose with{Heading=pose.Heading+1}});
   Check(f.Save.Aggregate.Read().OrdinaryPoses!.PoseRevision>root.OrdinaryPoses.PoseRevision&&f.Save.Aggregate.Read().Maps[9].After.Targets.Single(x=>x.Identity.EntityId==target.EntityId)==beforeTarget,"unrelated real pose commit advances global revision without changing selected target");
   f.Time.Now=300;var evt=ExtractedHostCalls.Tick(f.Gate,route,()=>Task.CompletedTask).GetAwaiter().GetResult()!;
   Check(evt.State.Code=="Cancelled:target_pose"&&!evt.RequiresCommittedReconciliation,"existing conservative global-pose fence cancels even unrelated movement");
   Check(ExtractedHostCalls.Effects(f.Gate,evt) is{Clears:0,Invalidations:0},"cancelled preparation does not clear path or old grants");
   var trace=new List<string>();Check(Publish(f,evt,trace)&&trace.SequenceEqual(new[]{"state"}),"cancel sends state only, no death/health/progress/reaction synthesis");
  }
  using(var f=new Fixture(3))
  {
   using var life=new NewConfiguredOrdinaryPlayerLifeSession(f.Gate,f.Save,()=>f.Position,()=>f.Session.InstanceId,()=>f.Session.OrdinaryLifeCheckpoint,()=>true);
   long tick=Environment.TickCount64;f.Session.TickOrdinaryChase(tick);var policy=NewConfiguredOrdinaryRetaliationPolicy.Current;
   for(int i=0;i<3;i++){var damage=f.Session.TryOrdinaryRetaliation(life,tick+policy.FirstDelayMilliseconds+i*policy.CooldownMilliseconds);Check(damage.Length==1,"actual default map3/1183 proximity retaliator matures");}
   Check(life.Snapshot().Hp==25,"actual ordinary AI committed three player hits before preparation");
   using var route=Open(f);Prepare(f,route);f.Time.Now=300;
   var evt=ExtractedHostCalls.Tick(f.Gate,route,()=>
   {
    long due=tick+policy.FirstDelayMilliseconds+3*policy.CooldownMilliseconds;f.Session.TickOrdinaryChase(due);var damage=f.Session.TryOrdinaryRetaliation(life,due);Check(damage.Length==1&&damage[0].State.Hp==0,"same deadline real ordinary AI publishes lethal health first");return Task.CompletedTask;
   }).GetAwaiter().GetResult()!;
   Check(evt.State.Phase=="Cancelled"&&life.Snapshot().Hp==0&&f.Save.Aggregate.Read().Maps[3].After.Targets.Single(x=>x.Identity.EntityId==target.EntityId).Hp==100,"prepared due rereads death after actual AI; no postmortem target damage");
  }
  using(var f=new Fixture())
  {
   using var route=Open(f);Prepare(f,route);var fault=new Fault();typeof(FreshCombatQuestStore).GetField("faults",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(f.Save.Aggregate,fault);f.Time.Now=300;
   var evt=ExtractedHostCalls.Tick(f.Gate,route,()=>Task.CompletedTask).GetAwaiter().GetResult()!;Check(evt.State.Phase=="OutcomeUnknown"&&fault.Fired,"actual publication fault reaches Host as unknown");
   Check(ExtractedHostCalls.Effects(f.Gate,evt) is{Clears:0,Invalidations:0},"unknown is not treated as confirmed clear/invalidate");
   var trace=new List<string>();Check(!Publish(f,evt,trace)&&trace.Count==0,"unknown reply then stop without reconciliation or state unlocked");
  }
  Console.WriteLine($"PASS {checks} actual Host partial/call integration checks; source syntax/static full Host only, no full Host/Client or PowerShell execution");
 }
 sealed class Fixture:IDisposable
 {
  internal readonly string Root=Path.GetFullPath("tests/ConfiguredPreparedStrikeHost/runtime/directory"+(++serial));
  internal readonly NewOrdinaryCharacterDirectory DirectoryOwner;readonly INewCharacterRootSession game;readonly NewCharacterManagementLease management;readonly NewCharacterDirectoryListing listing;readonly NewCharacterDirectoryRow character;
  internal readonly NewConfiguredManualLevelWorldSave Save;internal readonly NewConfiguredManualLevelCombatSession Session;internal readonly Clock Time=new();readonly object gate=new();readonly MemoryStream transport=new();internal NewConfiguredWorldPosition Position;readonly WorldCombatCore core;
  internal Fixture(uint map=9)
  {
   var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));target=registry.Monsters.Values.Where(m=>m.MapId==map&&(map!=3||m.PrototypeId==1183&&m.ModelId==4058)&&catalog.Contains(map,m.X,m.Z)).OrderBy(m=>m.EntityId).First();
   var factory=new NewOrdinaryCharacterWorldRootFactory(catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,NewConfiguredOrdinaryProximityPolicy.Pilot);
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
   Position=new(map,checked((int)(1000000+map)),Save.Position.MapEpoch+1,Save.Position.Revision+1,target.X,target.Z);
   Session=new(gate,Save,catalog,population,()=>Position,Position);core=(WorldCombatCore)typeof(NewConfiguredManualLevelCombatSession).GetField("core",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(Session)!;

  }
  internal bool Roster=true;
  internal object Gate=>gate;
  internal Action? OnObserve = null;
  internal NewPreparedStrikeHostFrame Observe(){OnObserve?.Invoke();return new(transport,DirectoryOwner.IsCurrentGameplay(management,game,listing.DirectoryId,listing.Revision,character),Roster,false);}
  internal NewPreparedStrikeStart Request(){var targetState=core.Snapshot().Targets.Single(t=>t.Identity.EntityId==target.EntityId);return new(1,NewConfiguredPreparedStrikeProtocol.Mode,NewConfiguredPreparedStrikeProtocol.Slot,1,Session.PreparedStrikeScope??new(Save.Aggregate.Read().CharacterId,Save.ConnectionGeneration,Position.ClientMapId,Position.MapEpoch,Session.InstanceId,Save.Aggregate.Read().PlayerLife!.LifeSequence),new(1,1,Position.ClientMapId,Position.MapEpoch,Position.Revision,target.EntityId,targetState.Generation,targetState.Revision){RuntimePoseRevision=Save.Aggregate.Read().OrdinaryPoses!.PoseRevision});}
  internal NewPreparedStrikeControl Control()=>new(1,NewConfiguredPreparedStrikeProtocol.Mode,1,Session.PreparedStrikeScope!);
  public void Dispose(){Session.Dispose();game.Dispose();DirectoryOwner.Dispose();transport.Dispose();}
 }
}
