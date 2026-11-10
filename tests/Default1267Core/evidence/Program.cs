using System.Diagnostics;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31Combat;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using G=XinWuLin.GenericNewQuest;
SourceIdentity.Verify();
string repo=Path.GetFullPath(args[0]),fresh=Path.GetFullPath(args[1]);if(Directory.Exists(fresh)||File.Exists(fresh))throw new IOException("fresh_run_directory_required");Directory.CreateDirectory(fresh);
int checks=0;void Check(string n,bool b){if(!b)throw new Exception(n);Console.WriteLine($"PASS {++checks} {n}");}
void Reject(string n,Action a){try{a();}catch(Exception e)when(e is InvalidOperationException or InvalidDataException or IOException){Check(n,true);return;}throw new Exception("accepted "+n);}
string Durable(string directory)=>string.Join("\n",Directory.GetFiles(directory).Where(x=>!x.EndsWith(".lease",StringComparison.Ordinal)).Order(StringComparer.Ordinal).Select(p=>Path.GetFileName(p)+":"+Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)))));
QuestWorldPosition Stored(NewConfiguredWorldPosition p)=>new((int)p.ClientMapId,p.MapEpoch,p.Revision,p.X,0,p.Z);
string config=Path.Combine(repo,"config/new-configured-world");
var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));
var startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));var normal=startup.GuideBinding!.Deployment;
var binding=NewGuide1267SourceBinding.Compile(File.ReadAllBytes(Path.Combine(repo,"config/reviewed-task-candidates/guide1267-1269-admission.v1.json")),File.ReadAllBytes(Path.Combine(config,"npc-readonly-source.v1.json.gz")));var reviewed=binding.Deployment;
var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(repo,"config/configured-world/maps.NEW168-170.v1.json"),Path.Combine(repo,"client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
var creation=OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2("同根任务核验",3);string root=Path.Combine(fresh,"schema22");
Default1267CandidateChecks.CoreChecks.ProtocolChecks();Check("strict request protocol checks",true);
using(var created=FreshCombatQuestStore.CreateDefault1267Fresh(root,policy,Stored(catalog.Entry(25)),registry,normal,reviewed,creation))Check("real fresh level1 no reward or reviewed transaction",created.Read().DerivedLevel==1&&created.Read().TotalExperience==0&&created.Read().ReviewedGuides1267 is{Revision:0});
// Explicit opposite directions, new independent private roots only. No old user save.
AggregateLease? foreignLease=null;
foreach(int schema in new[]{14,18})
{
 string path=Path.Combine(fresh,"foreign"+schema);using(var old=schema==14?FreshCombatQuestStore.CreateTrainingDamageGeneric(path,policy,Stored(catalog.Entry(25)),registry,normal,creation):FreshCombatQuestStore.CreateCombinedGuideRebinding(path,policy,Stored(catalog.Entry(25)),registry,normal,reviewed,creation)){if(schema==18)foreignLease=old.BindAuthenticatedOwner(old.Read().CharacterId);}
 string prior=Durable(path);Reject("22 opener rejects private schema"+schema,()=>{using var bad=FreshCombatQuestStore.OpenDefault1267Fresh(path,policy,registry,normal,reviewed,creation);});Check("foreign durable unchanged",prior==Durable(path));
}
Reject("14 opener rejects22",()=>{using var bad=FreshCombatQuestStore.OpenTrainingDamageGeneric(root,policy,registry,normal,creation);});
Reject("18 opener rejects22",()=>{using var bad=FreshCombatQuestStore.OpenCombinedGuideRebinding(root,policy,registry,normal,reviewed,creation);});
using var store=FreshCombatQuestStore.OpenDefault1267Fresh(root,policy,registry,normal,reviewed,creation);var initial=store.Read();var lease=store.BindAuthenticatedOwner(initial.CharacterId);var p=catalog.Entry(25);var clock=new Clock();var world=new World(catalog);world.Refresh(initial);string equipment=G.Policy.Hash(initial.Equipment);
Reject("foreign18 opaque lease rejected",()=>store.UpdateWorld(foreignLease!,store.Read(),store.Read().Position));Check("foreign lease attempt unchanged",store.Read().AggregateSha256==initial.AggregateSha256);
Geometry geometry=new(catalog,()=>p);MapJournal Enter(NewConfiguredWorldPosition entry,out WorldCombatCore core)
{
 var before=store.Read();p=entry;var journal=store.PrepareMapEntry(lease,before,()=>new(before.CharacterId,1,Stored(p),true),geometry);var map=CombatMapRegistry.ForMap(registry,p.ClientMapId);
 core=WorldCombatCore.CreateFresh(map,map.Monsters.Values.Select(x=>new RuntimeMonsterObservation(x,1,true)).ToArray(),p.MapEpoch,before.CharacterId,journal,geometry);var owner=core.BindAuthenticatedOwner(before.CharacterId);if(!core.UpdateOwner(owner,p.ClientMapId,p.MapEpoch,p.Revision,p.X,p.Z,true))throw new Exception("owner pose");return journal;
}
using(var birth=Enter(p with{MapEpoch=initial.Position.MapEpoch+1,Revision=initial.Position.Revision+1},out var birthCore))
{using(birthCore){world.Refresh(store.Read());Reject("level1 cannot attach1267",()=>store.AttachReviewedGuide1267(lease,store.Read(),world,clock));Check("level gate no partition write",store.Read().ReviewedGuides1267!.Revision==0);}}
var travel=new NewConfiguredWorldTravel(catalog,Array.Empty<NewConfiguredPortal>(),true);var proposal=travel.Prepare(p,"NEW-guide:25:1",p.MapEpoch,p.Revision);travel.ValidateCommit(p,proposal);
using var journal=Enter(proposal.After,out var combat);using var ownedCombat=combat;world.Refresh(store.Read());store.AttachGeneric(lease,store.Read(),world,clock);
async Task Move(double x,double z)
{
 var route=catalog.FindAuthoritativePath(p.ClientMapId,p.X,p.Z,x,z)??throw new Exception("source_native_route");var points=new Queue<NewConfiguredWorldPathPoint>(route);p=p with{Revision=p.Revision+1};double last=Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency;int steps=0;
 while(points.Count>0){await Task.Delay(25);double now=Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency,remaining=Math.Min(.25,Math.Max(0,now-last))*NewConfiguredWorldContract.Speed;last=now;
 while(points.TryPeek(out var target)&&remaining>0){double dx=target.X-p.X,dz=target.Z-p.Z,d=Math.Sqrt(dx*dx+dz*dz);double x1=d<=remaining?target.X:p.X+dx/d*remaining,z1=d<=remaining?target.Z:p.Z+dz/d*remaining;if(!catalog.TryResolveMovementStep(p.ClientMapId,p.X,p.Z,x1,z1,out var step))throw new Exception("native_step");p=p with{X=step.X,Z=step.Z};steps++;if(d<=remaining){remaining-=d;points.Dequeue();}else remaining=0;}}
 store.UpdateWorld(lease,store.Read(),Stored(p));world.Refresh(store.Read());Check("source-native timed movement committed to real root",steps>0&&store.Read().Position==Stored(p));
}
void NormalAction(G.ActionKind action,G.NpcIdentity npc){world.Refresh(store.Read());var cap=store.PrepareGeneric(lease,store.Read(),1207,action,npc);world.Refresh(store.Read());Check("real ordinary1207 "+action,store.ConfirmGeneric(lease,store.Read(),cap).Status=="Applied");}
var talk=startup.Binding.Get(1207);world.Set(talk.Publisher.Identity,talk.Publisher.X,talk.Publisher.Y,talk.Publisher.Z);await Move(talk.Publisher.X,talk.Publisher.Z);NormalAction(G.ActionKind.Accept,talk.Publisher.Identity);await Move(talk.Verifier.X,talk.Verifier.Z);world.Set(talk.Verifier.Identity,talk.Verifier.X,talk.Verifier.Y,talk.Verifier.Z);Check("ordinary source pages available",talk.Pages.All(x=>x.TextSha256==G.Policy.HashText(x.Text)));NormalAction(G.ActionKind.Talk,talk.Verifier.Identity);NormalAction(G.ActionKind.Submit,talk.Verifier.Identity);
for(int level=2;level<=3;level++){var s=store.Read();var f=new GuideWorldFence(s.Position,s.ConnectionGeneration,true);var cap=store.PrepareLevelUpgrade(lease,s,f);Check("actual manual level "+level,store.ConfirmLevelUpgrade(lease,s,cap,f).DerivedLevel==level);}
Check("real70 earned30 spent",store.Read().TotalExperience==70&&store.Read().SpentExperience==30);
var source=binding.Require(1267);
var negotiation=new NewDefault1267Negotiation(1,NewDefault1267Protocol.Mode,22,NewDefault1267Protocol.Profile,FreshCombatQuestStore.Default1267Manifest,binding.Identity,store.Read().CharacterId,store.Read().ConnectionGeneration,store.Read().Position.MapEpoch);
var packet=new NewDefault1267Reply(1,NewDefault1267Protocol.Mode,1267,negotiation.ManifestIdentity,negotiation.BindingIdentity,negotiation.CharacterId,negotiation.ConnectionGeneration,negotiation.MapEpoch,1,"Page","",store.Read().StoreRevision,store.Read().AggregateSha256,"NotAccepted",0,70,"",false,"",0,new(0,4,source.AcceptancePages[0].GroupId,source.AcceptancePages[0].DialogueId,source.AcceptancePages[0].Text,source.AcceptancePages[0].TextIdentity,new string('a',64)));
var encoded=NewDefault1267ReplyCodec.Encode(packet,negotiation,1);Check("response exact source page roundtrip",NewDefault1267ReplyCodec.Decode(encoded,negotiation,1)==packet);
Check("response late request rejected",!NewDefault1267ReplyCodec.Shape(packet,negotiation,2));Check("Completed requires progress1 realshape receipt",!NewDefault1267ReplyCodec.Shape(packet with{Phase="Completed",Progress=0},negotiation,1));
await Move(source.Publisher.X,source.Publisher.Z);
using var contact=new NewDefault1267ContactWorld(store,lease,journal,catalog,binding,clock);
contact.RequireSourceContact(1267,true,source.Publisher.Identity);contact.Run(()=>store.AttachReviewedGuide1267(lease,store.Read(),contact,clock));
contact.Begin(1267,true,source.Publisher.Identity);Check("exact4 source accept pages",source.AcceptancePages.Length==4);
Reject("accept before4 ACK rejected",()=>contact.Run(()=>store.PrepareReviewedGuide1267(lease,store.Read())));
for(int i=0;i<source.AcceptancePages.Length;i++){var page=source.AcceptancePages[i];contact.AcknowledgePage(i,page.GroupId,page.DialogueId,page.TextIdentity);Check("ack source1267 page "+i,true);}
var beforeAccept=store.Read();var ac=contact.Run(()=>store.PrepareReviewedGuide1267(lease,beforeAccept));Check("source accept Active",contact.Run(()=>store.ConfirmReviewedGuide1267(lease,beforeAccept,ac)).Status=="Applied");contact.Cancel();
Reject("1268 forbidden",()=>contact.Run(()=>store.PrepareReviewedGuide1268(lease,store.Read())));
Reject("actual position outside landmark rejected",()=>contact.Run(()=>store.PrepareReviewedGuide1267Visit(lease,store.Read())));
var target=reviewed.Get(1267).Guide!;await Move(target.X,target.Z);var beforeVisit=store.Read();var visit=contact.Run(()=>store.PrepareReviewedGuide1267Visit(lease,beforeVisit));Check("actual journal-root landmark Ready",contact.Run(()=>store.ConfirmReviewedGuide1267Visit(lease,beforeVisit,visit)).Status=="Applied"&&store.Read().ReviewedGuides1267!.Revision==3);Check("visit zero reward",store.Read().TotalExperience==70);
Reject("wrong verifier position",()=>contact.Begin(1267,false,source.Verifier.Identity));await Move(source.Verifier.X,source.Verifier.Z);contact.Begin(1267,false,source.Verifier.Identity);var beforeSubmit=store.Read();var capSubmit=contact.Run(()=>store.PrepareReviewedGuide1267Submit(lease,beforeSubmit));var paidResult=contact.Run(()=>store.ConfirmReviewedGuide1267(lease,beforeSubmit,capSubmit));var paid=store.Read();string instance=paid.ReviewedGuides1267!.Transactions[^1].Transaction.After.Quests.Single().InstanceId;
var receipt=store.ReadReviewedGuide1267Submit(lease,paid,instance);Check("oneCAS650 deterministic NEW reward",paidResult.Status=="Applied"&&paid.StoreRevision==beforeSubmit.StoreRevision+1&&paid.TotalExperience==720&&paid.AvailableExperience==690&&paid.ReviewedGuides1267.Revision==4&&receipt is{Receipt.Experience:650});
Check("equipment and ordinary ledger preserved",G.Policy.Hash(paid.Equipment)==equipment&&paid.MultiEquipment is null&&G.Policy.Hash(paid.GenericRoot)==G.Policy.Hash(beforeSubmit.GenericRoot));
Reject("duplicate capability never pays",()=>contact.Run(()=>store.ConfirmReviewedGuide1267(lease,paid,capSubmit)));Reject("no fifth1268 transaction",()=>contact.Run(()=>store.PrepareReviewedGuide1268(lease,paid)));Check("repeat rejects preserve exactroot",store.Read().AggregateSha256==paid.AggregateSha256);
var bytes=store.ReadCommittedBytes();contact.Dispose();journal.Dispose();combat.Dispose();store.Dispose();
using(var cold=FreshCombatQuestStore.OpenDefault1267Fresh(root,policy,registry,normal,reviewed,creation)){cold.VerifyHistoryBytes();var s=cold.Read();var owner=cold.BindAuthenticatedOwner(s.CharacterId);Check("cold exact paid720 no rewrite",cold.ReadCommittedBytes().SequenceEqual(bytes)&&s.TotalExperience==720&&s.ReviewedGuides1267!.Revision==4);Check("cold exact durable receipt",cold.ReadReviewedGuide1267Submit(owner,s,instance)==receipt);}
Console.WriteLine($"PASS TOTAL {checks} SCHEMA22_FRESH_SOURCE1267_650_COLDREAD_NO_HOST_UI");
sealed class Clock:G.IMonotonicClock{public long Milliseconds=>Environment.TickCount64;}
sealed class World(NewConfiguredWorldCatalog catalog):G.ITrustedWorld
{
 CombatQuestSnapshot current=null!;G.NpcIdentity? npc;double x,y,z;internal void Refresh(CombatQuestSnapshot s)=>current=s;internal void Set(G.NpcIdentity n,double a,double b,double c){npc=n;x=a;y=b;z=c;}
 public G.WorldContext Read()=>new(current.CharacterId,current.ConnectionGeneration,(uint)current.Position.MapId,current.Position.MapEpoch,current.Position.Revision,current.DerivedLevel,current.Quest.Genesis.CareerEnum,current.Quest.Genesis.Sect,0,0,current.PlayerLife!.Hp>0);
 public bool IsContact(G.NpcIdentity n){var p=current.Position;return n==npc&&n.MapId==p.MapId&&Math.Pow(p.X-x,2)+Math.Pow(p.Y-y,2)+Math.Pow(p.Z-z,2)<=2.25&&catalog.ContainsSegment((uint)p.MapId,p.X,p.Z,x,z);}
}
sealed class Geometry(NewConfiguredWorldCatalog catalog,Func<NewConfiguredWorldPosition> position):IServerHitGeometry,IServerOrdinaryMovementGeometry
{public bool Admits(HitSegment s){var p=position();return s.MapId==p.ClientMapId&&s.MapEpoch==p.MapEpoch&&s.OwnerX==p.X&&s.OwnerZ==p.Z&&catalog.ContainsSegment(s.MapId,s.OwnerX,s.OwnerZ,s.TargetX,s.TargetZ);}public bool AdmitsOrdinaryStep(HitSegment s){var p=position();return s.MapId==p.ClientMapId&&s.MapEpoch==p.MapEpoch&&catalog.ContainsSegment(s.MapId,s.OwnerX,s.OwnerZ,s.TargetX,s.TargetZ);}}
