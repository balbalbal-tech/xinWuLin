using System.Diagnostics;using System.Text;using System.Text.Json;using System.Text.Json.Nodes;using System.Security.Cryptography;
using Jianxia2.BusinessHost.ConfiguredWorld;using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31Combat;using XinWuLin.All31ManualLevel.Persistence;using XinWuLin.All31SourceMonsters;using XinWuLin.NewQuest1201;using XinWuLin.NewQuest1201.Persistence;
using G=XinWuLin.GenericNewQuest;
using Jianxia2.BusinessHost.SourceItems;
string repo=Path.GetFullPath(args[0]),fresh=Path.GetFullPath(args[1]),config=Path.Combine(repo,"config/new-configured-world");if(Directory.Exists(fresh))throw new Exception("fresh required");Directory.CreateDirectory(fresh);
int checks=0;void Check(string n,bool b){if(!b)throw new Exception(n);Console.WriteLine($"PASS {++checks} {n}");}void Reject(string n,Action a){try{a();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or IOException){Check(n,true);return;}throw new Exception("accepted "+n);}
var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));var startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));var normal=startup.GuideBinding!.Deployment;
var binding=NewGuide1267SourceBinding.Compile(File.ReadAllBytes(Path.Combine(repo,"config/reviewed-task-candidates/guide1267-1269-admission.v1.json")),File.ReadAllBytes(Path.Combine(config,"npc-readonly-source.v1.json.gz")));var reviewed=binding.Deployment;
var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(repo,"config/configured-world/maps.NEW168-170.v1.json"),Path.Combine(repo,"client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);
var factory=new NewRebindCharacterWorldRootFactory(catalog,1,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,Path.Combine(repo,"config/reviewed-task-candidates/guide1267-1269-admission.v1.json"));
using var directory=NewOrdinaryCharacterDirectory.CreateFresh(Path.Combine(fresh,"directory"),factory,new string('a',64));var manager=directory.Authenticate(new string('a',64));var listing=directory.List(manager);_=directory.ConfirmCreate(manager,directory.PrepareCreate(manager,listing.Revision,Guid.NewGuid(),"任务服务",3));listing=directory.List(manager);using var game=directory.OpenGameplay(manager,directory.Select(manager,listing.Revision,listing.Rows.Single().SlotId));using var transport=new MemoryStream();using var wrongTransport=new MemoryStream();var authorization=new NewOrdinaryCharacterSelectionAuthorization(directory,manager,game,transport,listing,listing.Rows.Single());var save=game.WorldSave;var store=save.Aggregate;var beforeEntry=store.Read();var p=save.Position with{MapEpoch=save.Position.MapEpoch+1,Revision=save.Position.Revision+1};bool active=true;object gate=new();
Reject("old16 map identity cannot authorize18",()=>RebindMapEntrySession.Enter(transport,save,authorization,authorization.Result.SelectionId,CombinedMapEntrySession.IdentitySha256,gate,catalog,population,()=>p,()=>active));Reject("client-like displaced pose cannot enter",()=>RebindMapEntrySession.Enter(transport,save,authorization,authorization.Result.SelectionId,RebindMapEntrySession.IdentitySha256,gate,catalog,population,()=>p with{X=p.X+1},()=>active));
Reject("wrong connection cannot consume execution selection",()=>RebindMapEntrySession.Enter(wrongTransport,save,authorization,authorization.Result.SelectionId,RebindMapEntrySession.IdentitySha256,gate,catalog,population,()=>p,()=>active));Check("wrong stream preserves root and no lease",store.Read().AggregateSha256==beforeEntry.AggregateSha256&&save.OwnerLease is null);
using var entered=RebindMapEntrySession.Enter(transport,save,authorization,authorization.Result.SelectionId,RebindMapEntrySession.IdentitySha256,gate,catalog,population,()=>p,()=>active);var lease=save.OwnerLease!;Check("real selected MapJournal enters source spawn",entered.ReadCurrent().ConnectionGeneration==beforeEntry.ConnectionGeneration+1&&store.Read().Position.MapId==1&&store.Read().StoreRevision>beforeEntry.StoreRevision);
var clock=new Clock();using var service=new NewRebindGuideContactService(entered,catalog,binding,clock);var rootBeforeRequest=store.Read();Reject("level1 request cannot create guide genesis",()=>service.Begin1267(1,rootBeforeRequest.StoreRevision,rootBeforeRequest.AggregateSha256,binding.Require(1267).Publisher.Identity.EntityId));Check("rejected low level leaves actual root exact",store.Read().AggregateSha256==rootBeforeRequest.AggregateSha256);
var world=new World(catalog);world.Refresh(store.Read());string equipment=G.Policy.Hash(store.Read().MultiEquipment);store.AttachGeneric(lease,store.Read(),world,clock);
async Task Move(double x,double z)
{
 var route=catalog.FindAuthoritativePath(p.ClientMapId,p.X,p.Z,x,z)??throw new Exception("native route");var points=new Queue<NewConfiguredWorldPathPoint>(route);p=p with{Revision=p.Revision+1};double last=Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency;int steps=0;
 while(points.Count>0){await Task.Delay(25);double now=Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency,remaining=Math.Min(.25,Math.Max(0,now-last))*NewConfiguredWorldContract.Speed;last=now;
 while(points.TryPeek(out var target)&&remaining>0){double dx=target.X-p.X,dz=target.Z-p.Z,d=Math.Sqrt(dx*dx+dz*dz);double x1=d<=remaining?target.X:p.X+dx/d*remaining,z1=d<=remaining?target.Z:p.Z+dz/d*remaining;if(!catalog.TryResolveMovementStep(p.ClientMapId,p.X,p.Z,x1,z1,out var step))throw new Exception("native step");p=p with{X=step.X,Z=step.Z};steps++;if(d<=remaining){remaining-=d;points.Dequeue();}else remaining=0;}}
 store.UpdateWorld(lease,store.Read(),NewConfiguredQuest1201Save.Stored(p));world.Refresh(store.Read());Check("native timed position CAS",steps>0);
}
void NormalAction(G.ActionKind action,G.NpcIdentity npc)
{world.Refresh(store.Read());var cap=store.PrepareGeneric(lease,store.Read(),1207,action,npc);world.Refresh(store.Read());var result=store.ConfirmGeneric(lease,store.Read(),cap);Check("real root1207 "+action,result.Status=="Applied");}
var talk=startup.Binding.Get(1207);world.Set(talk.Publisher.Identity,talk.Publisher.X,talk.Publisher.Y,talk.Publisher.Z);await Move(talk.Publisher.X,talk.Publisher.Z);NormalAction(G.ActionKind.Accept,talk.Publisher.Identity);
await Move(talk.Verifier.X,talk.Verifier.Z);world.Set(talk.Verifier.Identity,talk.Verifier.X,talk.Verifier.Y,talk.Verifier.Z);
Check("original1207 complete source dialogue pages available",talk.Pages.Length>0&&talk.Pages.All(page=>page.TextSha256==G.Policy.HashText(page.Text)));NormalAction(G.ActionKind.Talk,talk.Verifier.Identity);NormalAction(G.ActionKind.Submit,talk.Verifier.Identity);
for(int level=2;level<=3;level++){var s=store.Read();var fence=new GuideWorldFence(s.Position,s.ConnectionGeneration,true);var cap=store.PrepareLevelUpgrade(lease,s,fence);var after=store.ConfirmLevelUpgrade(lease,s,cap,fence);Check("actual manual level"+level,after.DerivedLevel==level);}
Check("actual70 earned30 spent",store.Read().TotalExperience==70&&store.Read().SpentExperience==30);
var pub=binding.Require(1267).Publisher;var far=store.Read();Reject("actual level3 far NPC request denied",()=>service.Begin1267(2,far.StoreRevision,far.AggregateSha256,pub.Identity.EntityId));await Move(pub.X,pub.Z);var current=store.Read();Reject("client wrong entity cannot create genesis",()=>service.Begin1267(3,current.StoreRevision,current.AggregateSha256,1));var pages=service.Begin1267(4,current.StoreRevision,current.AggregateSha256,pub.Identity.EntityId);Check("actual service creates Genesis and returns four pinned pages",store.Read().ReviewedGuides1267!.Revision==1&&pages.Length==4);current=store.Read();Reject("request replay denied",()=>service.Begin1267(4,current.StoreRevision,current.AggregateSha256,pub.Identity.EntityId));
long seq=5;foreach(var (page,index) in pages.Select((page,index)=>(page,index)))service.Acknowledge(seq++,current.StoreRevision,current.AggregateSha256,index,page.GroupId,page.DialogueId,page.TextIdentity);
var result=service.Accept1267(seq++,current.StoreRevision,current.AggregateSha256);var accepted=store.Read();Check("authenticated selection actual MapJournal and source pages reach Active",result.Status=="Applied"&&accepted.ReviewedGuides1267!.Revision==2&&accepted.ReviewedGuides1267.Transactions[^1].Transaction.After.Quests.Single().Phase==G.QuestPhase.Active);Check("service no reward equipment or fake level",accepted.TotalExperience==70&&accepted.DerivedLevel==3&&G.Policy.Hash(accepted.MultiEquipment)==equipment);Reject("old root request cannot double accept",()=>service.Accept1267(seq++,current.StoreRevision,current.AggregateSha256));Check("rejected replay preserves root",store.Read().AggregateSha256==accepted.AggregateSha256);// Dispose every old authority before an actual directory/gameplay cold reopen.
var business=G.Policy.Hash(accepted.ReviewedGuides1267!.Transactions);
service.Dispose();entered.Dispose();game.Dispose();
listing=directory.List(manager);
using var resumedGame=directory.OpenGameplay(manager,directory.Select(manager,listing.Revision,listing.Rows.Single().SlotId));
using var resumedTransport=new MemoryStream();
var resumedAuthorization=new NewOrdinaryCharacterSelectionAuthorization(directory,manager,resumedGame,resumedTransport,listing,listing.Rows.Single());
var resumedSave=resumedGame.WorldSave;store=resumedSave.Aggregate;
Check("actual cold reopen retains business root",G.Policy.Hash(store.Read().ReviewedGuides1267!.Transactions)==business);
p=resumedSave.Position with{MapEpoch=resumedSave.Position.MapEpoch+1,Revision=resumedSave.Position.Revision+1};
using var resumedMap=RebindMapEntrySession.Enter(resumedTransport,resumedSave,resumedAuthorization,resumedAuthorization.Result.SelectionId,RebindMapEntrySession.IdentitySha256,gate,catalog,population,()=>p,()=>active);
lease=resumedSave.OwnerLease!;
using var restored=new NewRebindGuideContactService(resumedMap,catalog,binding,clock);
var beforeRestore=store.Read();var bytes=store.ReadCommittedBytes();
Reject("existing active root cannot implicitly begin",()=>restored.Begin1267(1,beforeRestore.StoreRevision,beforeRestore.AggregateSha256,pub.Identity.EntityId));
Check("implicit restore rejection is read only",store.ReadCommittedBytes().SequenceEqual(bytes));
Reject("stale restore root is rejected",()=>restored.Restore(2,accepted.StoreRevision,accepted.AggregateSha256));
Check("stale restore preserves durable bytes",store.ReadCommittedBytes().SequenceEqual(bytes));
var rebound=restored.Restore(3,beforeRestore.StoreRevision,beforeRestore.AggregateSha256);var afterRestore=store.Read();
Check("explicit service restore binds actual new connection",rebound.BoundState.World.Connection==afterRestore.ConnectionGeneration&&afterRestore.ConnectionGeneration>accepted.ConnectionGeneration);
Check("restore appends only owner binding",afterRestore.StoreRevision==beforeRestore.StoreRevision+1&&afterRestore.ReviewedGuides1267!.OwnerBindings!.Value.Length==1&&G.Policy.Hash(afterRestore.ReviewedGuides1267.Transactions)==business);
Check("restore preserves XP equipment and upgrade history",afterRestore.TotalExperience==70&&G.Policy.Hash(afterRestore.MultiEquipment)==equipment&&G.Policy.Hash(afterRestore.LevelProgress)==G.Policy.Hash(accepted.LevelProgress));
Reject("same service cannot restore twice",()=>restored.Restore(4,afterRestore.StoreRevision,afterRestore.AggregateSha256));
Check("duplicate restore does not append",store.Read().AggregateSha256==afterRestore.AggregateSha256);
var guide=binding.Require(1267);var visit=guide.Quest.Guide!;
await Move(visit.X,visit.Z);
var visitRoot=store.Read();var visited=restored.Visit1267(5,visitRoot.StoreRevision,visitRoot.AggregateSha256);
Check("restored actual active core reaches Ready",visited.Status=="Applied");
await Move(guide.Verifier.X,guide.Verifier.Z);var ready=store.Read();
restored.BeginSubmit1267(6,ready.StoreRevision,ready.AggregateSha256,guide.Verifier.Identity.EntityId);
var submitted=restored.Submit1267(7,ready.StoreRevision,ready.AggregateSha256);var paid=store.Read();
Check("restored service original NPC submits once",submitted.Status=="Applied"&&paid.TotalExperience==720&&paid.ReviewedGuides1267!.Transactions.Length==4&&paid.ReviewedGuides1267.Transactions[^1].Transaction.After.Rewards.Length==1);
Reject("paid service cannot begin another reward",()=>restored.BeginSubmit1267(8,paid.StoreRevision,paid.AggregateSha256,guide.Verifier.Identity.EntityId));
Check("paid rejection leaves exact root",store.Read().AggregateSha256==paid.AggregateSha256);
var paidBytes=store.ReadCommittedBytes();restored.Dispose();resumedMap.Dispose();resumedGame.Dispose();
listing=directory.List(manager);using var finalGame=directory.OpenGameplay(manager,directory.Select(manager,listing.Revision,listing.Rows.Single().SlotId));
var finalStore=finalGame.WorldSave.Aggregate;
Check("actual second cold open preserves reward and binding",finalStore.ReadCommittedBytes().SequenceEqual(paidBytes)&&finalStore.Read().TotalExperience==720&&finalStore.Read().ReviewedGuides1267!.OwnerBindings!.Value.Length==1);
finalStore.VerifyHistoryBytes();Check("complete persisted history verifies",true);
Console.WriteLine($"PASS TOTAL {checks} ACTUAL_DIRECTORY_MAPJOURNAL_EXPLICIT_RESTORE");
sealed class Clock:G.IMonotonicClock{public long Milliseconds=>Environment.TickCount64;}
sealed class World(NewConfiguredWorldCatalog catalog):G.ITrustedWorld
{
 CombatQuestSnapshot current=null!;G.NpcIdentity? npc;double x,y,z;internal bool Enabled=true;internal void Refresh(CombatQuestSnapshot s)=>current=s;internal void Set(G.NpcIdentity n,double a,double b,double c){npc=n;x=a;y=b;z=c;}
 public G.WorldContext Read()=>new(current.CharacterId,current.ConnectionGeneration,(uint)current.Position.MapId,current.Position.MapEpoch,current.Position.Revision,current.DerivedLevel,current.Quest.Genesis.CareerEnum,current.Quest.Genesis.Sect,0,0,current.PlayerLife!.Hp>0);
 public bool IsContact(G.NpcIdentity n){var p=current.Position;return Enabled&&n==npc&&n.MapId==p.MapId&&Math.Pow(p.X-x,2)+Math.Pow(p.Y-y,2)+Math.Pow(p.Z-z,2)<=2.25&&catalog.ContainsSegment((uint)p.MapId,p.X,p.Z,x,z);}
}
sealed class Geometry(NewConfiguredWorldCatalog catalog,Func<NewConfiguredWorldPosition> position):IServerHitGeometry,IServerOrdinaryMovementGeometry
{public bool Admits(HitSegment s){var p=position();return s.MapId==p.ClientMapId&&s.MapEpoch==p.MapEpoch&&s.OwnerX==p.X&&s.OwnerZ==p.Z&&catalog.ContainsSegment(s.MapId,s.OwnerX,s.OwnerZ,s.TargetX,s.TargetZ);}public bool AdmitsOrdinaryStep(HitSegment s){var p=position();return s.MapId==p.ClientMapId&&s.MapEpoch==p.MapEpoch&&catalog.ContainsSegment(s.MapId,s.OwnerX,s.OwnerZ,s.TargetX,s.TargetZ);}}

sealed class ContactClock:G.IMonotonicClock{internal long Value=Environment.TickCount64;public long Milliseconds=>Value;}
