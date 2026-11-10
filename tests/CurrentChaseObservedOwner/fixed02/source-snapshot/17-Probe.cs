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
 static int checks,serial;static void Check(bool value,string name){if(!value)throw new Exception("NOT_COVERED_OR_FAILED: "+name);Console.WriteLine($"PASS {++checks} {name}");}
 static NewConfiguredWorldCatalog catalog=null!;static NewConfiguredPopulationCatalog population=null!;static NewDefaultGenericQuestStartup startup=null!;static MonsterRow target=null!;
 static readonly string config=Path.GetFullPath("config/new-configured-world");
 sealed class Clock:TimeProvider{public long Now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now;}
 static NewConfiguredObservedPreparedStrikeRoute Open(Fixture f){var r=new NewConfiguredObservedPreparedStrikeRoute(f.Gate,f.Session,true,f.Observe,f.Time);Check(r.Handle(NewConfiguredObservedPreparedStrikeRouteProtocol.Encode(new(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,1,NewObservedPreparedStrikeOperation.Open,null,null))).Accepted,"real owner exactv2 Open");return r;}
 static void Prepare(Fixture f,NewConfiguredObservedPreparedStrikeRoute r){Check(r.Handle(NewConfiguredObservedPreparedStrikeRouteProtocol.Encode(new(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,2,NewObservedPreparedStrikeOperation.Prepare,f.Request(),null))).Accepted,"actual preparation accepted not damage permission");}
 static void RejectWatch(Fixture f,NewConfiguredWorldPosition p,NewObservedPreparedStrikeScope scope,int hp){Check(f.Position==p&&f.Session.ObservedPreparedStrikeScope==scope,"fixed player and preparation scope");f.Time.Now=300;var s=f.Session.AdvanceObservedPreparedStrike();Check(s?.Phase=="Rejected"&&s.Code=="Rejected:observed_context","exact final watch binding rejects before range gate");Check(f.Target.Hp==hp,"no attack damage from watched motion");var root=f.Save.Aggregate.Read().AggregateSha256;Check(f.Session.AdvanceObservedPreparedStrike()==s&&f.Save.Aggregate.Read().AggregateSha256==root,"repeated final advance no commit");}
 internal static void Run()
 {
  catalog=NewConfiguredWorldCatalog.Load(Path.GetFullPath("config/configured-world/maps.NEW168-170.v1.json"),Path.GetFullPath("client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
  population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
  Directory.CreateDirectory(Path.GetFullPath("tests/CurrentChaseObservedOwner/runtime/fixed02"));
  using(var f=new Fixture()){
   f.FindDirection();f.Session.TickOrdinaryChase(0);Check(f.Chasing,"real Pilot proximity acquired source at home");f.Move(4);using var route=Open(f);Prepare(f,route);var p=f.Position;var scope=f.Session.ObservedPreparedStrikeScope!;var old=f.Pose;var root=f.Save.Aggregate.Read();int hp=f.Target.Hp;
   var pages=f.Session.TickOrdinaryChase(200);Check(pages.Length>0&&f.Pose!=old&&f.Distance>0,"actual current Route chasing durable pose");Check(f.Save.Aggregate.Read().OrdinaryPoses!.PoseRevision>root.OrdinaryPoses!.PoseRevision&&f.Save.Aggregate.Read().AggregateSha256!=root.AggregateSha256,"chase root and pose revision actually changed");RejectWatch(f,p,scope,hp);
  }
  using(var f=new Fixture()){
   f.FindDirection();f.Session.TickOrdinaryChase(0);Check(f.Chasing,"real return predecessor acquired at home");f.Move(4);for(int i=1;i<=20;i++)f.Session.TickOrdinaryChase(i*200);Check(f.Distance>1&&f.Chasing,"bounded actual chase displaced retained source");f.Move(13);using var route=Open(f);Prepare(f,route);var p=f.Position;var scope=f.Session.ObservedPreparedStrikeScope!;double d=f.Distance;var pose=f.Pose;var root=f.Save.Aggregate.Read();int hp=f.Target.Hp;
   var pages=f.Session.TickOrdinaryChase(4200);Check(f.Returning&&!f.Chasing&&pages.Length>0,"real lifecycle Chasing to Return");Check(f.Pose!=pose&&f.Distance<d&&f.Distance>0,"real return moves toward home");Check(f.Save.Aggregate.Read().OrdinaryPoses!.PoseRevision>root.OrdinaryPoses!.PoseRevision&&f.Save.Aggregate.Read().AggregateSha256!=root.AggregateSha256,"return durable root/revision changed");RejectWatch(f,p,scope,hp);
  }
  using(var f=new Fixture()){
   f.FindDirection();using var route=Open(f);Prepare(f,route);f.Move(.2);f.Time.Now=300;var cancelled=f.Session.AdvanceObservedPreparedStrike();Check(cancelled?.Phase=="Cancelled"&&cancelled.Code=="Cancelled:position","separate seq1 real position retirement not counted watch case");
   f.Move(0);f.Session.TickOrdinaryChase(0);Check(f.Chasing,"real stable source acquired after return to source position");Check(f.Target.Hp==100,"cancelled first preparation did not damage target");
   var request=f.Request() with{PreparationSequence=2,Attack=f.Request().Attack with{RequestSequence=2}};
   Check(route.Handle(NewConfiguredObservedPreparedStrikeRouteProtocol.Encode(new(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,3,NewObservedPreparedStrikeOperation.Prepare,request,null))).Accepted,"normal fresh seq2 preparation after seq1 retirement, no reset");
   var pose=f.Pose;var root=f.Save.Aggregate.Read();var position=f.Position;var scope=f.Session.ObservedPreparedStrikeScope;
   Check(f.Session.TickOrdinaryChase(200).Length==0&&f.Pose==pose&&f.Save.Aggregate.Read().AggregateSha256==root.AggregateSha256,"no-change actual AI tick preserves target/root");Check(f.Position==position&&f.Session.ObservedPreparedStrikeScope==scope,"stable seq2 fixed position and scope");f.Time.Now=600;var state=f.Session.AdvanceObservedPreparedStrike();Check(state?.Phase=="Committed"&&state.AttackResult?.Code=="Committed"&&state.PreparationSequence==2&&state.AttackSequence==2,"stable target seq2 real ordinary commit");var after=f.Save.Aggregate.Read().AggregateSha256;Check(f.Session.AdvanceObservedPreparedStrike()==state&&f.Save.Aggregate.Read().AggregateSha256==after,"stable terminal only once");
  }
  Console.WriteLine($"PASS {checks} current Chase observed Owner lifecycle checks; legacy helpers, no fullHost/TCP/cache-branch claim");
 }
 sealed class Fixture:IDisposable
 {
  internal readonly string Root=Path.GetFullPath("tests/CurrentChaseObservedOwner/runtime/fixed02/directory"+(++serial));
  internal readonly NewOrdinaryCharacterDirectory DirectoryOwner;readonly INewCharacterRootSession game;readonly NewCharacterManagementLease management;readonly NewCharacterDirectoryListing listing;readonly NewCharacterDirectoryRow character;
  internal readonly NewConfiguredManualLevelWorldSave Save;internal readonly NewConfiguredManualLevelCombatSession Session;internal readonly Clock Time=new();readonly object gate=new();readonly MemoryStream transport=new();internal NewConfiguredWorldPosition Position;readonly WorldCombatCore core;
  internal Fixture(uint map=3)
  {
   Check(serial<=3,"fixed02 maximum three new roots");
   Check(Directory.EnumerateDirectories(Path.GetFullPath("tests/CurrentChaseObservedOwner/runtime"),"characters",SearchOption.AllDirectories).Count()<4,"target cumulative maximum four roots before creation");
   var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));target=registry.Monsters[100013604];Check(target.MapId==3&&target.PrototypeId==1183&&target.ModelId==4058&&catalog.Contains(3,target.X,target.Z),"exact map3 source witness");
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
  internal double Dx,Dz;
  internal void FindDirection(){bool found=false;for(int i=0;i<32;i++){double a=i*Math.PI/16,x=Math.Cos(a),z=Math.Sin(a);if(catalog.ContainsSegment(3,target.X,target.Z,target.X+x*13,target.Z+z*13)){Dx=x;Dz=z;found=true;break;}}Check(found,"bounded32 actual map3 direction to13");}
  internal void Move(double distance){Position=Position with{Revision=Position.Revision+1,X=target.X+Dx*distance,Z=target.Z+Dz*distance};Save.Commit(Position);}
  internal TargetState Target=>Save.Aggregate.Read().Combat!.Targets.Single(x=>x.Identity.EntityId==target.EntityId);
  internal OrdinaryTargetPose Pose=>Save.Aggregate.ReadOrdinaryPose(Save.Aggregate.Read(),Target);
  internal double Distance=>Math.Sqrt(Math.Pow(Pose.X-target.X,2)+Math.Pow(Pose.Z-target.Z,2));
  internal bool Returning=>typeof(NewConfiguredManualLevelCombatSession).GetField("ordinaryReturn",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(Session) is not null;
  internal bool Chasing=>((System.Collections.IDictionary)typeof(NewConfiguredManualLevelCombatSession).GetField("retaliators",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(Session)!).Contains(target.EntityId);
  internal bool Roster=true;
  internal object Gate=>gate;
  internal Action? OnObserve = null;
  internal NewObservedPreparedStrikeHostFrame Observe(){OnObserve?.Invoke();return new(transport,DirectoryOwner.IsCurrentGameplay(management,game,listing.DirectoryId,listing.Revision,character),Roster,false);}
  internal NewObservedPreparedStrikeStart Request(){var targetState=core.Snapshot().Targets.Single(t=>t.Identity.EntityId==target.EntityId);return new(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,NewConfiguredObservedPreparedStrikeProtocol.Slot,1,Session.ObservedPreparedStrikeScope??new(Save.Aggregate.Read().CharacterId,Save.ConnectionGeneration,Position.ClientMapId,Position.MapEpoch,Session.InstanceId,Save.Aggregate.Read().PlayerLife!.LifeSequence),new(1,1,Position.ClientMapId,Position.MapEpoch,Position.Revision,target.EntityId,targetState.Generation,targetState.Revision){RuntimePoseRevision=Save.Aggregate.Read().OrdinaryPoses!.PoseRevision});}
  internal NewObservedPreparedStrikeControl Control()=>new(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,1,Session.ObservedPreparedStrikeScope!);
  public void Dispose(){Session.Dispose();game.Dispose();DirectoryOwner.Dispose();transport.Dispose();}
 }
}
