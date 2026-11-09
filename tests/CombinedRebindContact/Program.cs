using System.Diagnostics;using System.Text;using System.Text.Json;using System.Text.Json.Nodes;using System.Security.Cryptography;
using Jianxia2.BusinessHost.ConfiguredWorld;using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31Combat;using XinWuLin.All31ManualLevel.Persistence;using XinWuLin.All31SourceMonsters;using XinWuLin.NewQuest1201;using XinWuLin.NewQuest1201.Persistence;
using G=XinWuLin.GenericNewQuest;
string repo=Path.GetFullPath(args[0]),fresh=Path.GetFullPath(args[1]),config=Path.Combine(repo,"config/new-configured-world");if(Directory.Exists(fresh))throw new Exception("fresh required");Directory.CreateDirectory(fresh);
int checks=0;void Check(string n,bool b){if(!b)throw new Exception(n);Console.WriteLine($"PASS {++checks} {n}");}void Reject(string n,Action a){try{a();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or IOException){Check(n,true);return;}throw new Exception("accepted "+n);}
var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));var startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));var normal=startup.GuideBinding!.Deployment;
var binding=NewGuide1267SourceBinding.Compile(File.ReadAllBytes(Path.Combine(repo,"config/reviewed-task-candidates/guide1267-1269-admission.v1.json")),File.ReadAllBytes(Path.Combine(config,"npc-readonly-source.v1.json.gz")));var reviewed=binding.Deployment;
var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(repo,"config/configured-world/maps.NEW168-170.v1.json"),Path.Combine(repo,"client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
var creation=OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2("根任务验证",3);string root=Path.Combine(fresh,"source");

using(var created=FreshCombatQuestStore.CreateCombinedGuideRebinding(root,policy,NewConfiguredQuest1201Save.Stored(catalog.Entry(25)),registry,normal,reviewed,creation)){}
string oldProfileRoot=Path.Combine(fresh,"old16");using(var old=FreshCombatQuestStore.CreateCombinedGuideEquipment(oldProfileRoot,policy,NewConfiguredQuest1201Save.Stored(catalog.Entry(25)),registry,normal,reviewed,creation)){}Reject("new18 open cannot migrate old16",()=>{using var denied=FreshCombatQuestStore.OpenCombinedGuideRebinding(oldProfileRoot,policy,registry,normal,reviewed,creation);});
var store=FreshCombatQuestStore.OpenCombinedGuideRebinding(root,policy,registry,normal,reviewed,creation);var initial=store.Read();var lease=store.BindAuthenticatedOwner(initial.CharacterId);long connection=initial.ConnectionGeneration+1;var p=catalog.Entry(25);var clock=new Clock();var world=new World(catalog);world.Refresh(initial);string equipment=G.Policy.Hash(initial.MultiEquipment);
Geometry geometry=new(catalog,()=>p);MapJournal Enter(NewConfiguredWorldPosition entry,out WorldCombatCore core)
{
 var before=store.Read();p=entry;var journal=store.PrepareMapEntry(lease,before,()=>new(before.CharacterId,connection,NewConfiguredQuest1201Save.Stored(p),true),geometry);var map=CombatMapRegistry.ForMap(registry,p.ClientMapId);
 core=before.Maps.ContainsKey(p.ClientMapId)?WorldCombatCore.RestoreCommitted(map,before.CharacterId,p.MapEpoch,journal,geometry):WorldCombatCore.CreateFresh(map,map.Monsters.Values.Select(x=>new RuntimeMonsterObservation(x,1,true)).ToArray(),p.MapEpoch,before.CharacterId,journal,geometry);var owner=core.BindAuthenticatedOwner(before.CharacterId);if(!core.UpdateOwner(owner,p.ClientMapId,p.MapEpoch,p.Revision,p.X,p.Z,true))throw new Exception("owner pose");return journal;
}
using(var birth=Enter(p with{MapEpoch=initial.Position.MapEpoch+1,Revision=initial.Position.Revision+1},out var birthCore))
{using(birthCore){world.Refresh(store.Read());Reject("level1 cannot attach guide root",()=>store.AttachReviewedGuide1267(lease,store.Read(),world,clock));Check("level gate publishes no quest partition",store.Read().ReviewedGuides1267!.Revision==0);Reject("old16 equipment action cannot authorize18",()=>store.ClaimCombinedTrainingWeapon(lease,store.Read(),Guid.NewGuid().ToString("N")));}}
var travel=new NewConfiguredWorldTravel(catalog,Array.Empty<NewConfiguredPortal>(),true);var proposal=travel.Prepare(p,"NEW-guide:25:1",p.MapEpoch,p.Revision);travel.ValidateCommit(p,proposal);
var journal=Enter(proposal.After,out var combat);using var ownedCombat=combat;
world.Refresh(store.Read());store.AttachGeneric(lease,store.Read(),world,clock);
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
var pub=binding.Require(1267).Publisher;
var contactClock=new ContactClock();using var trusted=new NewCombinedRebindContactWorld(store,lease,journal,catalog,binding,contactClock);
Reject("actual distant NPC cannot authorize contact",()=>trusted.Begin(1267,true,pub.Identity));await Move(pub.X,pub.Z);
Reject("forged source identity rejected",()=>trusted.Begin(1267,true,pub.Identity with{EntityId=1}));
var genesis=trusted.Run(()=>store.AttachReviewedGuide1267(lease,store.Read(),trusted,clock));Check("actual Genesis uses current server world",genesis.World==trusted.Read());
Reject("verifier role cannot bypass acceptance pages",()=>trusted.Begin(1267,false,binding.Require(1267).Verifier.Identity));Reject("next task role cannot bypass predecessor",()=>trusted.Begin(1268,true,binding.Require(1268).Publisher.Identity));
Reject("callback requires external verified command scope",()=>((G.ITrustedWorld)trusted).Read());
var pages=binding.Require(1267).AcceptancePages;
void Ack(){foreach(var (line,index) in pages.Select((line,index)=>(line,index)))trusted.AcknowledgePage(index,line.GroupId,line.DialogueId,line.TextIdentity);}
trusted.Begin(1267,true,pub.Identity);Check("accept contact withheld before all pages",!trusted.IsContact(pub.Identity));Reject("out of order ACK denied",()=>trusted.AcknowledgePage(1,pages[1].GroupId,pages[1].DialogueId,pages[1].TextIdentity));Check("bad page cancels authority",!trusted.IsContact(pub.Identity));
trusted.Begin(1267,true,pub.Identity);Reject("substituted text denied",()=>trusted.AcknowledgePage(0,pages[0].GroupId,pages[0].DialogueId,new string('a',64)));trusted.Begin(1267,true,pub.Identity);Ack();Check("exact original pages grant current contact",trusted.IsContact(pub.Identity));trusted.Cancel();Check("explicit cancel clears authority",!trusted.IsContact(pub.Identity));
trusted.Begin(1267,true,pub.Identity);Ack();contactClock.Value--;Check("clock rollback denies contact",!trusted.IsContact(pub.Identity));contactClock.Value++;
trusted.Begin(1267,true,pub.Identity);Ack();contactClock.Value+=10000;Check("expired contact denied",!trusted.IsContact(pub.Identity));
trusted.Begin(1267,true,pub.Identity);Ack();p=p with{Revision=p.Revision+1};store.UpdateWorld(lease,store.Read(),NewConfiguredQuest1201Save.Stored(p));Check("actual root CAS invalidates page authority",!trusted.IsContact(pub.Identity));Reject("no contact cannot prepare accept",()=>trusted.Run(()=>store.PrepareReviewedGuide1267(lease,store.Read())));
trusted.Begin(1267,true,pub.Identity);Ack();var before=store.Read();var contactCap=trusted.Run(()=>store.PrepareReviewedGuide1267(lease,before));var result=trusted.Run(()=>store.ConfirmReviewedGuide1267(lease,before,contactCap));Check("actual trusted pages authorize same-root Active acceptance",result.Status=="Applied"&&store.Read().ReviewedGuides1267!.Transactions[^1].Transaction.After.Quests.Single().Phase==G.QuestPhase.Active);Check("accept CAS retires contact",!trusted.IsContact(pub.Identity));Check("accept no reward or equipment mutation",store.Read().TotalExperience==70&&G.Policy.Hash(store.Read().MultiEquipment)==equipment);
journal.Dispose();Reject("closed actual MapJournal retires adapter",()=>trusted.Read());combat.Dispose();store.Dispose();Console.WriteLine($"PASS TOTAL {checks} ACTUAL_SCHEMA18_SOURCE_CONTACT_ACCEPT");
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
