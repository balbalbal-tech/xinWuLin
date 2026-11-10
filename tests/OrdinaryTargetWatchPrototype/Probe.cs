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
 sealed class Fault:IQuestStoreFaultInjector{public bool Fired;public void Hit(QuestStoreFaultPoint point){if(point==QuestStoreFaultPoint.AfterCommitPublish){Fired=true;throw new IOException("controlled watch publish unknown");}}}
 internal static void Run(string ignored)
 {
  catalog=NewConfiguredWorldCatalog.Load(Path.GetFullPath("config/configured-world/maps.NEW168-170.v1.json"),Path.GetFullPath("client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));source=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json")).Monsters[100013604];
  using(var f=new Fixture(true))
  {
   Check(!f.Valid(null),"null opaque token fails closed");var w=f.Capture();Check(f.Valid(w),"current14 exact owner target capture valid");var replacement=f.Capture();Check(!f.Valid(w)&&f.Valid(replacement),"successful second capture permanently retires first token");w=replacement;
   var before=f.Save.Aggregate.Read();f.WritePose(f.Pose);Check(ReferenceEquals(before,f.Save.Aggregate.Read())&&f.Valid(w),"zero-op pose neither commits nor invalidates");
   var other=before.Combat!.Targets.First(t=>t.Identity.EntityId!=source.EntityId&&catalog.Contains(3,t.Identity.X,t.Identity.Z));f.WritePose(f.Shift(other));Check(f.Valid(w),"unrelated real target movement preserves watched target");
   var beforeReceipt=f.Save.Aggregate.Read();var receipt=f.Save.Aggregate.ClaimTrainingWeapon(f.Save.OwnerLease!,beforeReceipt,Guid.NewGuid().ToString("N"));Check(receipt.AggregateSha256!=beforeReceipt.AggregateSha256&&f.Valid(w),"unrelated actual training receipt changes root SHA/revision without invalidating target");
   var original=f.Pose;f.WritePose(f.Shift(f.Target));f.WritePose(original);Check(!f.Valid(w),"two real committed target moves A-B-A permanently invalidate without intermediate sampling");
   var next=f.Capture();Check(!f.Valid(w)&&f.Valid(next),"invalid old token never becomes replacement token");f.Save.Aggregate.ReleaseOrdinaryTargetWatch(next);Check(!f.Valid(next),"explicit release retires token");
  }
  using(var f=new Fixture(true))
  {
   var w=f.Capture();var r=f.Save.Aggregate.Read();f.Position=f.Position with{Revision=f.Position.Revision+1};f.Save.Commit(f.Position);Check(!f.Valid(w),"committed full owner position revision invalidates even same coordinates");
   w=f.Capture();var original=f.Position;var shifted=f.Shift(f.Target);f.Position=f.Position with{X=shifted.X,Z=shifted.Z,Revision=f.Position.Revision+1};f.Save.Commit(f.Position);f.Position=original with{Revision=f.Position.Revision+1};f.Save.Commit(f.Position);Check(!f.Valid(w),"player actual committed position A-B-A invalidates despite restored coordinates");
   w=f.Capture();r=f.Save.Aggregate.Read();f.Save.Aggregate.DamageOrdinaryPlayer(f.Save.OwnerLease!,r,r.PlayerLife!.LifeSequence,r.PlayerLife.HealthRevision,25);Check(!f.Valid(w),"explicit conservative nonlethal player damage invalidates full PlayerLife watch");
  }
  using(var f=new Fixture(true))
  {var w=f.Capture();var r=f.Save.Aggregate.Read();while(r.PlayerLife!.Hp>0)r=f.Save.Aggregate.DamageOrdinaryPlayer(f.Save.OwnerLease!,r,r.PlayerLife.LifeSequence,r.PlayerLife.HealthRevision,25);Check(!f.Valid(w),"actual player death permanently invalidates");}
  using(var f=new Fixture(true))
  {var w=f.Capture();var journal=f.Session.TalkFamilyOwnedJournal;var expected=f.Save.Aggregate.Read();f.Session.Dispose();Check(!f.Save.Aggregate.IsOrdinaryTargetWatchCurrent(w,f.Save.OwnerLease!,journal,expected),"actual journal retirement invalidates token without another commit");}
  using(var f=new Fixture(true))
  {
   var w=f.Capture();var journal=f.Session.TalkFamilyOwnedJournal;var expected=f.Save.Aggregate.Read();var fault=new Fault();typeof(FreshCombatQuestStore).GetField("faults",BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(f.Save.Aggregate,fault);bool unknown=false;try{f.WritePose(f.Shift(f.Target));}catch(QuestStoreFaultedException){unknown=true;}Check(unknown&&fault.Fired&&f.Save.Aggregate.IsFaulted,"post-publication actual failure latches Store unknown");bool blocked=false;try{f.Save.Aggregate.IsOrdinaryTargetWatchCurrent(w,f.Save.OwnerLease!,journal,expected);}catch(QuestStoreFaultedException){blocked=true;}Check(blocked,"unknown cannot validate or recover live watch");
  }
  using(var f=new Fixture(true))
  {
   var w=f.Capture();var lease=f.Save.OwnerLease!;var journal=f.Session.TalkFamilyOwnedJournal;var aggregate=f.Save.Aggregate;string directory=(string)typeof(FreshCombatQuestStore).GetField("root",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(aggregate)!;var policy=f.Save.Policy;var registry=f.Save.Registry;f.Dispose();
   using var reopened=FreshCombatQuestStore.OpenTrainingDamageGeneric(directory,policy,registry,startup.Binding.Deployment,f.Creation);bool foreign=false;try{reopened.IsOrdinaryTargetWatchCurrent(w,lease,journal,reopened.Read());}catch(QuestStoreConflictException){foreign=true;}Check(foreign,"actual disk reopen has no old lease/watch authority");
  }
  Console.WriteLine($"PASS {count} current Store target watch checks; observation only no prepared v2 route");
 }
 sealed class Fixture:IDisposable
 {
  bool closed;internal readonly OrdinaryGenericFreshCreationPolicy Creation;
  internal readonly NewOrdinaryCharacterDirectory DirectoryOwner;readonly INewCharacterRootSession game;readonly NewCharacterManagementLease management;readonly MemoryStream transport=new();internal readonly NewConfiguredManualLevelWorldSave Save;internal readonly NewConfiguredManualLevelCombatSession Session;internal NewConfiguredWorldPosition Position;readonly object gate=new();internal uint SelectedEntity=source.EntityId;
  internal Fixture(bool pilot)
  {
   string root=Path.GetFullPath($"tests/OrdinaryTargetWatchPrototype/runtime/{flavor}/{++serial}");
   Directory.CreateDirectory(Path.GetDirectoryName(root)!); // Parent only; actual character root must remain absent.
   var factory=new NewOrdinaryCharacterWorldRootFactory(catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,pilot?NewConfiguredOrdinaryProximityPolicy.Pilot:null);
   Creation=factory.CreatePolicy("返位测"+serial,1);
   string credential=Guid.NewGuid().ToString("N")+Guid.NewGuid().ToString("N");DirectoryOwner=NewOrdinaryCharacterDirectory.CreateFresh(root,factory,credential);management=DirectoryOwner.Authenticate(credential);
   var list=DirectoryOwner.List(management);var permit=DirectoryOwner.PrepareCreate(management,list.Revision,Guid.NewGuid(),"返位测"+serial,1);var created=DirectoryOwner.ConfirmCreate(management,permit);list=DirectoryOwner.List(management);var character=created.Character!;game=DirectoryOwner.OpenGameplay(management,DirectoryOwner.Select(management,list.Revision,character.SlotId));Save=game.WorldSave;
   var auth=new NewOrdinaryCharacterSelectionAuthorization(DirectoryOwner,management,game,transport,list,character);Check(Save.AuthorizeDirectorySelection(auth,transport,auth.Result.SelectionId,""),"actual fresh default14 directory selection authority");Check(Save.Aggregate.StorageSchemaVersion==14,"current actual Store schema14");
   Position=new(3,1000003,Save.Position.MapEpoch+1,Save.Position.Revision+1,source.X,source.Z);Session=new(gate,Save,catalog,population,()=>Position,Position);
   bool found=false;for(int i=0;i<32;i++){double angle=i*Math.PI/16,x=Math.Cos(angle),z=Math.Sin(angle);if(catalog.ContainsSegment(3,source.X,source.Z,source.X+x*13,source.Z+z*13)){found=true;break;}}
   Check(found,"actual source map navigation supports bounded test direction; no synthetic mesh");
  }
  internal TargetState Target=>Save.Aggregate.Read().Combat!.Targets.Single(t=>t.Identity.EntityId==SelectedEntity);
  internal int Hp=>Target.Hp;internal OrdinaryTargetPose Pose=>Save.Aggregate.ReadOrdinaryPose(Save.Aggregate.Read(),Target);internal double Distance=>Math.Sqrt(Math.Pow(Pose.X-source.X,2)+Math.Pow(Pose.Z-source.Z,2));
  internal OrdinaryTargetWatch Capture(){var r=Save.Aggregate.Read();var t=Target;return Save.Aggregate.CaptureOrdinaryTargetWatch(Save.OwnerLease!,Session.TalkFamilyOwnedJournal,r,t.Identity.EntityId,t.Generation,t.Revision,r.OrdinaryPoses!.PoseRevision);}
  internal bool Valid(OrdinaryTargetWatch? watch)=>Save.Aggregate.IsOrdinaryTargetWatchCurrent(watch,Save.OwnerLease!,Session.TalkFamilyOwnedJournal,Save.Aggregate.Read());
  internal void WritePose(OrdinaryTargetPose pose){var r=Save.Aggregate.Read();Save.Aggregate.CommitOrdinaryPoses(Save.OwnerLease!,Session.TalkFamilyOwnedJournal,r,r.OrdinaryPoses!.PoseRevision,[pose]);}
  internal OrdinaryTargetPose Shift(TargetState target){var r=Save.Aggregate.Read();var pose=Save.Aggregate.ReadOrdinaryPose(r,target);for(int i=0;i<32;i++){double angle=i*Math.PI/16,x=pose.X+Math.Cos(angle)*.2,z=pose.Z+Math.Sin(angle)*.2;if(catalog.ContainsSegment(3,pose.X,pose.Z,x,z))return pose with{X=x,Z=z,Moving=true};}throw new Exception("NOT_COVERED actual navigation shift");}
  public void Dispose(){if(closed)return;Session.Dispose();game.Dispose();DirectoryOwner.Dispose();transport.Dispose();closed=true;}
 }
}
