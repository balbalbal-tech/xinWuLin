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
 sealed class Fault:IQuestStoreFaultInjector{public bool Fired;public void Hit(QuestStoreFaultPoint p){if(p==QuestStoreFaultPoint.AfterCommitPublish){Fired=true;throw new IOException("controlled_after_publish");}}}
 internal static void Run()
 {
  string here=Path.GetFullPath("tests/ConfiguredPreparedStrikeCurrentOwner/bin/Release/net8.0");
  Check(Path.GetDirectoryName(typeof(FreshCombatQuestStore).Assembly.Location)==here,"actual newly compiled current Store assembly");
  Check(Path.GetDirectoryName(typeof(XinWuLin.GenericNewQuest.Deployment).Assembly.Location)==here,"actual newly compiled current Generic assembly");
  Check(typeof(NewConfiguredManualLevelWorldSave).Assembly==typeof(Probe).Assembly&&typeof(NewConfiguredManualLevelCombatSession).Assembly==typeof(Probe).Assembly,"current WorldSave/session same compile unit");
  catalog=NewConfiguredWorldCatalog.Load(Path.GetFullPath("config/configured-world/maps.NEW168-170.v1.json"),Path.GetFullPath("client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
  population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);
  startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
  Check(startup.GuideBinding!.QuestIds.SequenceEqual(new uint[]{1206,1209}),"actual ordinary reviewed-six startup not older four-task input");
  var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));target=registry.Monsters.Values.Where(m=>m.MapId==9&&catalog.Contains(9,m.X,m.Z)).OrderBy(m=>m.EntityId).First();
  Directory.CreateDirectory(Path.GetFullPath("tests/ConfiguredPreparedStrikeCurrentOwner/runtime"));
  using(var f=new Fixture())
  {
   var request=f.Request();var before=f.Save.Aggregate.Read();
   Check(f.Session.StartPreparedStrike(request).Accepted,"prepared on real current directory-authorized default14 owner");
   Check(f.Save.Aggregate.Read().AggregateSha256==before.AggregateSha256,"preparation does not mutate actual default root");
   Check(f.Session.Attack(request.Attack).Code=="Rejected:prepared_strike_busy","ordinary gate shared with current default owner");
   f.Time.Now=301;Check(f.Session.CancelPreparedStrike(f.Control()).State?.Phase=="Cancelled","current default cancellation before due dispatch");
   Check(f.Session.Attack(request.Attack).Code=="Committed","cancel did not consume ordinary request sequence");
  }
  using(var f=new Fixture())
  {
   var request=f.Request();f.Session.StartPreparedStrike(request);var root=f.Save.Aggregate.Read();
   root=f.Save.Aggregate.ClaimTrainingWeapon(f.Save.OwnerLease!,root,Guid.NewGuid().ToString("N"));
   root=f.Save.Aggregate.EquipTrainingWeapon(f.Save.OwnerLease!,root,Guid.NewGuid().ToString("N"));
   string hash=root.AggregateSha256;var weapon=root.Equipment!.Instance;
   f.Time.Now=300;var done=f.Session.AdvancePreparedStrike()!;NewConfiguredPreparedStrikeProtocol.Validate(done);
   Check(done.Phase=="Committed","current default equipped prepared settlement committed");
   var after=f.Save.Aggregate.Read();var binding=after.Maps[9].DamageBinding!;
   Check(binding.BeforeAggregateSha256==hash&&binding.Source!.Weapon==weapon,"current store captured equipment-after authority");
   Check(f.Session.AdvancePreparedStrike()==done&&ReferenceEquals(f.Save.Aggregate.Read(),after),"terminal replay no duplicate default store mutation");
  }
  using(var f=new Fixture())
  {
   var request=f.Request();f.Session.StartPreparedStrike(request);var fault=new Fault();
   typeof(FreshCombatQuestStore).GetField("faults",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(f.Save.Aggregate,fault);
   f.Time.Now=300;var result=f.Session.AdvancePreparedStrike();
   Check(fault.Fired&&result?.Phase=="OutcomeUnknown"&&f.Session.IsFaulted,"current actual store post-publication failure unknown locked");
   Check(!f.Session.CancelPreparedStrike(f.Control()).Accepted&&!f.Session.StartPreparedStrike(request with{PreparationSequence=2}).Accepted,"current default unknown never cancels or re-prepares");
   string aggregateDirectory=Directory.GetDirectories(Path.Combine(f.Root,"characters"),"aggregate",SearchOption.AllDirectories).Single();
   string last=Directory.GetFiles(aggregateDirectory,"commit-*.json").Order().Last();using var commit=JsonDocument.Parse(File.ReadAllBytes(last));
   using var root=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(aggregateDirectory,commit.RootElement.GetProperty("aggregateFile").GetString()!)));
   string hash=root.RootElement.GetProperty("mapHashes").GetProperty("9").GetString()!;using var map=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(aggregateDirectory,"map-"+hash+".json")));
   Check(map.RootElement.GetProperty("kind").GetString()=="Damage","current unknown has actual published damage mutation");
   int damage=map.RootElement.GetProperty("damage").GetInt32();
   Check(map.RootElement.GetProperty("after").GetProperty("targets").EnumerateArray().Single(t=>t.GetProperty("identity").GetProperty("entityId").GetUInt32()==target.EntityId).GetProperty("hp").GetInt32()==100-damage&&map.RootElement.TryGetProperty("damageBinding",out _),"current published source-bound settlement retained even if legitimate miss, despite unknown");
  }
  Console.WriteLine($"PASS {checks} current default14 factory/Store prepared-owner checks; no Host/TCP/UI launch");
 }
 sealed class Fixture:IDisposable
 {
  internal readonly string Root=Path.GetFullPath("tests/ConfiguredPreparedStrikeCurrentOwner/runtime/directory"+(++serial));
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
   Check(Session.EnablePreparedStrike(gate,true,NewConfiguredPreparedStrikeProtocol.Mode,()=>new(transport,DirectoryOwner.IsCurrentGameplay(management,game,listing.DirectoryId,listing.Revision,character),true,false),Time),"explicit current genuine directory/gameplay owner enables preparation");
  }
  internal NewPreparedStrikeStart Request(){var targetState=core.Snapshot().Targets.Single(t=>t.Identity.EntityId==target.EntityId);return new(1,NewConfiguredPreparedStrikeProtocol.Mode,NewConfiguredPreparedStrikeProtocol.Slot,1,Session.PreparedStrikeScope!,new(1,1,9,Position.MapEpoch,Position.Revision,target.EntityId,targetState.Generation,targetState.Revision){RuntimePoseRevision=Save.Aggregate.Read().OrdinaryPoses!.PoseRevision});}
  internal NewPreparedStrikeControl Control()=>new(1,NewConfiguredPreparedStrikeProtocol.Mode,1,Session.PreparedStrikeScope!);
  public void Dispose(){Session.Dispose();game.Dispose();DirectoryOwner.Dispose();transport.Dispose();}
 }
}
