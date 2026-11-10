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
 sealed class Fault(QuestStoreFaultPoint selected):IQuestStoreFaultInjector {public bool Fired;public void Hit(QuestStoreFaultPoint point){if(point==selected){Fired=true;throw new IOException("controlled observed commit publication failure");}}}
 sealed class Geometry(IServerHitGeometry original,Action callback):IServerHitGeometry {bool called;public bool Admits(HitSegment query){if(!called){called=true;callback();}return original.Admits(query);}}
 static bool Conflict(Action action){try{action();return false;}catch(QuestStoreConflictException){return true;}}
 internal static void Run(string ignored)
 {
  catalog=NewConfiguredWorldCatalog.Load(Path.GetFullPath("config/configured-world/maps.NEW168-170.v1.json"),Path.GetFullPath("client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));source=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json")).Monsters[100013604];

  for(int mode=0;mode<8;mode++)using(var f=new Fixture(true))
  {
   var store=f.Save.Aggregate;var lease=f.Save.OwnerLease!;var journal=f.Journal;var original=f.Request();bool geometryFired=false;var playerBefore=store.Read().PlayerLife!;var context=store.CaptureObservedCommitContext(lease,journal,store.Read(),original);
   if(mode==0)
   {
    var other=store.Read().Combat!.Targets.First(t=>t.Identity.EntityId!=source.EntityId&&catalog.Contains(3,t.Identity.X,t.Identity.Z));long beforePose=store.Read().OrdinaryPoses!.PoseRevision;f.WritePose(f.Shift(other));Check(store.Read().OrdinaryPoses!.PoseRevision>beforePose,"unrelated NPC movement really advances durable global pose revision");
   }
   if(mode==1)
   {
    var a=f.Pose;f.WritePose(f.Shift(f.Target));f.WritePose(a);
    Check(Conflict(()=>store.BindObservedSettlement(context,lease,journal,store.Read())),"actual target ABA permanently rejects bind");store.RetireObservedCommitContext(context);continue;
   }
   var settlement=store.BindObservedSettlement(context,lease,journal,store.Read());
   Check(settlement.Intent==original.Intent&&settlement.PoseRevision==store.Read().OrdinaryPoses!.PoseRevision,"exact original intent preserved and only server current global pose selected");
   Check(Conflict(()=>store.BindObservedSettlement(context,lease,journal,store.Read())),"context binds only once");
   if(mode==2)
   {
    var field=typeof(MapJournal).GetField("Geometry",BindingFlags.NonPublic|BindingFlags.Instance)!;var geometry=(IServerHitGeometry)field.GetValue(journal)!;
    field.SetValue(journal,new Geometry(geometry,()=>{geometryFired=true;var root=store.Read();store.DamageOrdinaryPlayer(lease,root,root.PlayerLife!.LifeSequence,root.PlayerLife.HealthRevision,1);}));
   }
   if(mode==3)store.ClaimTrainingWeapon(lease,store.Read(),Guid.NewGuid().ToString("N"));
   if(mode==4)
   {
    var malformed=settlement with{Intent=settlement.Intent with{RequestSequence=2}};
    Check(f.Core.AttackObservedAtRuntimePose(f.CoreOwner,original,malformed,context).Code.StartsWith("Rejected:"),"mismatched settlement sequence rejected before publish");
    store.RetireObservedCommitContext(context);Check(Conflict(()=>store.BindObservedSettlement(context,lease,journal,store.Read())),"owner finally retirement prevents early rejected context reuse");Check(f.Core.AttackAtRuntimePose(f.CoreOwner,original.Intent,original.PoseRevision).Code=="Committed","early observed rejection does not consume original sequence; unchanged plain v1 publish commits");continue;
   }
   Fault? fault=null;if(mode>=6){fault=new(mode==6?QuestStoreFaultPoint.BeforeCommitPublish:QuestStoreFaultPoint.AfterCommitPublish);typeof(FreshCombatQuestStore).GetField("faults",BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(store,fault);}
   int hp=f.Target.Hp;var result=f.Core.AttackObservedAtRuntimePose(f.CoreOwner,original,settlement,context);
   if(mode>=6)
   {Check(fault!.Fired&&result.Code=="CommitOutcomeUnknown"&&f.Core.IsFaulted&&store.IsFaulted,"real publication fault retains core and Store unknown");store.RetireObservedCommitContext(context);continue;}
   if(mode==2)Check(geometryFired&&store.Read().PlayerLife!.Hp==playerBefore.Hp-1&&store.Read().PlayerLife!.HealthRevision>playerBefore.HealthRevision,"actual final journal geometry callback commits nonlethal player damage and health revision");
   if(mode is 2 or 3)
   {Check(result.Code.StartsWith("Rejected:")&&f.Target.Hp==hp,"geometry player damage or bound root change rejects without target damage");store.RetireObservedCommitContext(context);continue;}
   Check(result.Code=="Committed","actual core observed publish commits at final Store gate");
   var mutation=store.Read().Combat!;Check(mutation.Targets.Single(x=>x.Identity.EntityId==source.EntityId).Hp==hp-result.Damage,"target HP equals actual authoritative resolved damage including legal miss");
   var after=store.Read();var repeated=f.Core.AttackObservedAtRuntimePose(f.CoreOwner,original,settlement,context);Check(repeated.Code.StartsWith("Rejected:")&&ReferenceEquals(after,store.Read()),"duplicate original sequence cannot publish twice");
   Check(Conflict(()=>store.BindObservedSettlement(context,lease,journal,store.Read())),"consumed context cannot bind again");store.RetireObservedCommitContext(context);store.RetireObservedCommitContext(null);
  }
  Console.WriteLine($"PASS {count} explicit final context checks; trusted server API only, no v2 mode or Host");
 }
 sealed class Fixture:IDisposable
 {
  bool closed;internal readonly OrdinaryGenericFreshCreationPolicy Creation;
  internal readonly NewOrdinaryCharacterDirectory DirectoryOwner;readonly INewCharacterRootSession game;readonly NewCharacterManagementLease management;readonly MemoryStream transport=new();internal readonly NewConfiguredManualLevelWorldSave Save;internal readonly NewConfiguredManualLevelCombatSession Session;internal NewConfiguredWorldPosition Position;readonly object gate=new();internal uint SelectedEntity=source.EntityId;
  internal Fixture(bool pilot)
  {
   string root=Path.GetFullPath($"tests/ObservedFinalCommitContext/runtime/{flavor}/{++serial}");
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
  internal WorldCombatCore Core=>(WorldCombatCore)typeof(NewConfiguredManualLevelCombatSession).GetField("core",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(Session)!;
  internal WorldCombatCore.OwnerHandle CoreOwner=>(WorldCombatCore.OwnerHandle)typeof(NewConfiguredManualLevelCombatSession).GetField("owner",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(Session)!;
  internal MapJournal Journal=>Session.TalkFamilyOwnedJournal;
  internal ObservedAttackRequest Request(long sequence=1){var root=Save.Aggregate.Read();var target=Target;return new(new(sequence,3,Position.MapEpoch,Position.Revision,target.Identity.EntityId,target.Generation,target.Revision),root.OrdinaryPoses!.PoseRevision);}
  internal TargetState Target=>Save.Aggregate.Read().Combat!.Targets.Single(t=>t.Identity.EntityId==SelectedEntity);
  internal int Hp=>Target.Hp;internal OrdinaryTargetPose Pose=>Save.Aggregate.ReadOrdinaryPose(Save.Aggregate.Read(),Target);internal double Distance=>Math.Sqrt(Math.Pow(Pose.X-source.X,2)+Math.Pow(Pose.Z-source.Z,2));
  internal OrdinaryTargetWatch Capture(){var r=Save.Aggregate.Read();var t=Target;return Save.Aggregate.CaptureOrdinaryTargetWatch(Save.OwnerLease!,Session.TalkFamilyOwnedJournal,r,t.Identity.EntityId,t.Generation,t.Revision,r.OrdinaryPoses!.PoseRevision);}
  internal bool Valid(OrdinaryTargetWatch? watch)=>Save.Aggregate.IsOrdinaryTargetWatchCurrent(watch,Save.OwnerLease!,Session.TalkFamilyOwnedJournal,Save.Aggregate.Read());
  internal void WritePose(OrdinaryTargetPose pose){var r=Save.Aggregate.Read();Save.Aggregate.CommitOrdinaryPoses(Save.OwnerLease!,Session.TalkFamilyOwnedJournal,r,r.OrdinaryPoses!.PoseRevision,[pose]);}
  internal OrdinaryTargetPose Shift(TargetState target){var r=Save.Aggregate.Read();var pose=Save.Aggregate.ReadOrdinaryPose(r,target);for(int i=0;i<32;i++){double angle=i*Math.PI/16,x=pose.X+Math.Cos(angle)*.2,z=pose.Z+Math.Sin(angle)*.2;if(catalog.ContainsSegment(3,pose.X,pose.Z,x,z))return pose with{X=x,Z=z,Moving=true};}throw new Exception("NOT_COVERED actual navigation shift");}
  public void Dispose(){if(closed)return;Session.Dispose();game.Dispose();DirectoryOwner.Dispose();transport.Dispose();closed=true;}
 }
}
