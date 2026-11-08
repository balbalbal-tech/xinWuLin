using Jianxia2.Client.Business;
using System.Net;using System.Net.Sockets;using System.Net.Security;using System.Security.Cryptography.X509Certificates;using Jianxia2.Shared;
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
using var rsa=RSA.Create(2048);var certRequest=new CertificateRequest("CN=localhost",rsa,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1);using var cert=certRequest.CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-1),DateTimeOffset.UtcNow.AddHours(1));using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();var accepting=listener.AcceptTcpClientAsync();using var client=new TcpClient();await client.ConnectAsync(IPAddress.Loopback,((IPEndPoint)listener.LocalEndpoint).Port);using var server=await accepting;using var resumedTransport=new SslStream(server.GetStream(),false);using var clientTls=new SslStream(client.GetStream(),false,(_,c,_,_)=>c?.GetCertHashString()==cert.GetCertHashString());await Task.WhenAll(resumedTransport.AuthenticateAsServerAsync(new SslServerAuthenticationOptions{ServerCertificate=cert}),clientTls.AuthenticateAsClientAsync(new SslClientAuthenticationOptions{TargetHost="localhost"}));

using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(95));
var selecting=NewRebindTaskTlsSelection.AcceptAsync(resumedTransport,directory,factory,stop.Token);
var intent=new NewRebindTaskSessionIntent(1,NewRebindTaskSessionIntentProtocol.Mode,factory.Identity,NewRebindTaskSessionIntentProtocol.Capability,false);
await FrameCodec.WriteAsync(clientTls,NewRebindTaskSessionIntentProtocol.Request,NewRebindTaskSessionIntentProtocol.Encode(intent),stop.Token);
var ack=await FrameCodec.ReadAsync(clientTls,stop.Token);Check("actual TLS explicit task intent",ack?.Opcode==NewRebindTaskSessionIntentProtocol.Acknowledgement);
long lobbySequence=0;string? session=null,dirId=null;long dirRevision=0;
async Task<NewCharacterLobbyResult> Lobby(NewCharacterLobbyOperation op,string? slot=null)
{
 var r=new NewCharacterLobbyRequest(1,NewOrdinaryCharacterLobbyProtocol.Mode,++lobbySequence,op,Credential:op==NewCharacterLobbyOperation.Authenticate?new string('a',64):null,SessionId:op==NewCharacterLobbyOperation.Authenticate?null:session,DirectoryId:op==NewCharacterLobbyOperation.Authenticate?null:dirId,DirectoryRevision:op==NewCharacterLobbyOperation.Select?dirRevision:null,SlotId:slot);
 await FrameCodec.WriteJsonAsync(clientTls,NewOrdinaryCharacterLobbyProtocol.Request,r,stop.Token);var f=await FrameCodec.ReadAsync(clientTls,stop.Token);if(f?.Opcode!=NewOrdinaryCharacterLobbyProtocol.Result)throw new Exception("lobby_reply");return NewOrdinaryCharacterLobbyProtocol.DecodeResult(f.Payload);
}
var logged=await Lobby(NewCharacterLobbyOperation.Authenticate);Check("real credential lists prepared character",logged.Accepted&&logged.Listing!.Rows.Length==1);session=logged.SessionId;dirId=logged.Listing!.DirectoryId;dirRevision=logged.Listing.Revision;
var picked=await Lobby(NewCharacterLobbyOperation.Select,logged.Listing.Rows.Single().SlotId);using var selection=await selecting??throw new Exception("selection");Check("real TLS selected exact prepared root",picked.Accepted&&selection.Game.WorldSave.Aggregate.Read().CharacterId==accepted.CharacterId);
var serving=RebindUnifiedFrameRoute.AcceptAsync(resumedTransport,selection,catalog,population,binding,clock,stop.Token);
using var selected=await NewRebindUnifiedSelectedClient.OpenAsync(clientTls,RebindUnifiedFrameRoute.Identity(binding),NewRebindGuideFrameRoute.Identity(binding),RebindMovementFrameRoute.IdentitySha256,selection.Authorization.Result.SelectionId,()=>active,stop.Token);using var route=await serving;
store=selection.Game.WorldSave.Aggregate;
using var exchange=new NewRebindUnifiedGuideExchange(selected);using var lifetime=new NewRebindTaskSessionLifetime(exchange);
Reject("second presentation cannot own same receiver",()=>new NewRebindUnifiedGuideExchange(selected));
Check("new unified entry does not auto restore",store.Read().ReviewedGuides1267!.OwnerBindings!.Value.IsEmpty);
async Task<T> Round<T>(Func<Task<T>> action){var receiving=route.ProcessNextAsync(stop.Token);var result=await action();Check("single actual outer receiver",await receiving);return result;}
async Task Run(Func<Task> action){var receiving=route.ProcessNextAsync(stop.Token);await action();Check("single actual presentation receiver",await receiving);}
// Invalid local arguments are never sent and cannot consume the shared sequence.
var beforeInvalid=selected.Current;var rootBeforeInvalid=store.ReadCommittedBytes();
foreach(var invalid in new[]{((NewRebindMovementOperation)(-1),0d,0d),((NewRebindMovementOperation)99,0d,0d),(NewRebindMovementOperation.Destination,double.NaN,0d),(NewRebindMovementOperation.Destination,0d,double.PositiveInfinity),(NewRebindMovementOperation.Destination,double.NegativeInfinity,0d),(NewRebindMovementOperation.Advance,1d,0d),(NewRebindMovementOperation.Stop,0d,1d),(NewRebindMovementOperation.Read,1d,1d)})
{
 bool rejected=false;
 try{await selected.MoveAsync(beforeInvalid,invalid.Item1,invalid.Item2,invalid.Item3,stop.Token);}catch(NewRebindUnifiedSelectedClient.InvalidIntentException){rejected=true;}
 Check("invalid movement rejected locally without retiring receiver",rejected&&ReferenceEquals(selected.Current,beforeInvalid));
}
Check("invalid movement preserves committed task root",store.ReadCommittedBytes().SequenceEqual(rootBeforeInvalid));
var restore=lifetime.PrepareRestore();var captured=selected.Current;
await Round(()=>selected.MoveAsync(captured,NewRebindMovementOperation.Read,0,0,stop.Token));
Check("first valid movement consumes exactly one shared sequence",selected.Current.Sequence==beforeInvalid.Sequence+1);
Check("same root movement read invalidates recovery intent",!lifetime.IsCurrent(restore)&&!await lifetime.RestoreAsync(restore,stop.Token));
restore=lifetime.PrepareRestore();Check("explicit lifetime restores actual old Active root",await Round(()=>lifetime.RestoreAsync(restore,stop.Token))&&lifetime.LastRestoreOutcome==NewRebindGuideCode.Restored);
Check("restore does not reward",store.Read().TotalExperience==70&&store.Read().ReviewedGuides1267!.OwnerBindings!.Value.Length==1);
await Run(()=>lifetime.ShowTasksAsync(1267,stop.Token));var shown=lifetime.Tasks.Current!;Check("original task adapter reads actual Active",lifetime.Tasks.IsCurrent(shown)&&shown.ConditionText.Contains("已接取"));
await Round(()=>selected.MoveAsync(selected.Current,NewRebindMovementOperation.Read,0,0,stop.Token));Check("movement observation retires task display even without root write",!lifetime.Tasks.IsCurrent(shown));
async Task Navigate(double x,double z)
{
 var plan=await Round(()=>selected.MoveAsync(selected.Current,NewRebindMovementOperation.Destination,x,z,stop.Token));Check("real unified source route planned",plan.Code==NewRebindMovementCode.Planned);
 int count=0;while(true){await Task.Delay(250,stop.Token);var step=await Round(()=>selected.MoveAsync(selected.Current,NewRebindMovementOperation.Advance,0,0,stop.Token));if(!step.State!.Moving){Check("server movement reached requested source point",Math.Abs(step.State.X-x)<.001&&Math.Abs(step.State.Z-z)<.001);break;}if(++count>180)throw new Exception("route_steps");}
}
async Task<NewRebindGuideReply> Action(NewRebindGuideOperation op,long entity=0)=>await Round(()=>selected.TaskAsync(selected.Current,op,entity,stop.Token));
var completion=new NewRebindGuideCompletionController(selected);
foreach(uint quest in new uint[]{1267,1268,1269})
{
 var source=binding.Require(quest);
 if(quest!=1267)
 {
  await Navigate(source.Publisher.X,source.Publisher.Z);
  Check("unified lifetime opens original source pages",await Round(()=>lifetime.BeginDialogueAsync(quest,source.Publisher.Identity.EntityId,stop.Token)));
  var oldDisplay=lifetime.Dialogue!;
  await Round(()=>selected.MoveAsync(selected.Current,NewRebindMovementOperation.Read,0,0,stop.Token));Check("movement invalidates old original page without sending ACK",lifetime.Dialogue is null&&!await lifetime.ConfirmDialogueAsync(oldDisplay,stop.Token));
  Check("explicit contact reopens after movement",await Round(()=>lifetime.BeginDialogueAsync(quest,source.Publisher.Identity.EntityId,stop.Token)));
  for(int n=0;n<source.AcceptancePages.Length;n++){var display=lifetime.Dialogue!;Check("exact original page displayed",display.Text==source.AcceptancePages[n].Text);Check("actual lifetime ACK",await Round(()=>lifetime.ConfirmDialogueAsync(display,stop.Token)));Check("old ACK cannot be repeated",!await lifetime.ConfirmDialogueAsync(display,stop.Token));}
  var accept=lifetime.Dialogue!;Check("last ACK requires explicit acceptance",accept.Step==NewRebindDialogueStep.Accept);Check("same receiver explicit acceptance",await Round(()=>lifetime.ConfirmDialogueAsync(accept,stop.Token))&&lifetime.LastDialogueOutcome==NewRebindGuideCode.Applied);
 }
 var landmark=source.Quest.Guide!;await Navigate(landmark.X,landmark.Z);
 var visit=completion.PrepareVisit(quest);
 Check("completion refuses copied visit without sending",!await completion.ExecuteAsync(visit with{},stop.Token));
 Check("completion does not confirm a visit",!await completion.ConfirmAsync(visit,stop.Token));
 Check("actual landmark reaches Ready",await Round(()=>completion.ExecuteAsync(visit,stop.Token))&&completion.LastReply?.Code==NewRebindGuideCode.Visited);
 Check("completion visit intent is one use",!await completion.ExecuteAsync(visit,stop.Token));
 await Navigate(source.Verifier.X,source.Verifier.Z);
 var submitContact=completion.PrepareSubmission(quest,source.Verifier.Identity.EntityId);
 Check("original NPC submit contact",await Round(()=>completion.ExecuteAsync(submitContact,stop.Token))&&completion.LastReply?.Code==NewRebindGuideCode.SubmitReady);
 var dismissed=completion.Confirmation!;completion.Dismiss();
 Check("dismissed payout is unsent and connection remains live",!await completion.ConfirmAsync(dismissed,stop.Token)&&ReferenceEquals(selected.Current,dismissed.Observation));
 submitContact=completion.PrepareSubmission(quest,source.Verifier.Identity.EntityId);
 Check("explicit submit contact after dismissal",await Round(()=>completion.ExecuteAsync(submitContact,stop.Token)));
 var staleConfirmation=completion.Confirmation!;
 await Round(()=>selected.MoveAsync(selected.Current,NewRebindMovementOperation.Read,0,0,stop.Token));
 Check("same-root movement invalidates payout confirmation",completion.Confirmation is null&&!await completion.ConfirmAsync(staleConfirmation,stop.Token));
 submitContact=completion.PrepareSubmission(quest,source.Verifier.Identity.EntityId);
 Check("explicit submit contact after movement",await Round(()=>completion.ExecuteAsync(submitContact,stop.Token)));
 var confirmation=completion.Confirmation!;
 Check("contact does not pay reward",store.Read().TotalExperience==70+650*(quest-1267));
 Check("copied payout confirmation is unsent",!await completion.ConfirmAsync(confirmation with{},stop.Token));
 Check("generic execute cannot pay reward",!await completion.ExecuteAsync(confirmation,stop.Token));
 Check("explicit completion confirmation",await Round(()=>completion.ConfirmAsync(confirmation,stop.Token)));
 var reward=completion.LastReply!;
 Check("actual single-root receipt and 650 reward",reward.Code==NewRebindGuideCode.Submitted&&reward.ReceiptId.Length==64&&store.Read().TotalExperience==70+650*(quest-1266));
 Check("payout confirmation cannot repeat",!await completion.ConfirmAsync(confirmation,stop.Token));
 Check("no duplicated reward",(await Action(quest switch{1267=>NewRebindGuideOperation.Submit1267,1268=>NewRebindGuideOperation.Submit1268,_=>NewRebindGuideOperation.Submit1269})).Code==NewRebindGuideCode.Rejected);
}
await Run(()=>lifetime.ShowTasksAsync(1269,stop.Token));Check("original task adapter displays confirmed receipt",lifetime.Tasks.Current is not null&&lifetime.Tasks.IsCurrent(lifetime.Tasks.Current));
var paidBytes=store.ReadCommittedBytes();route.Dispose();var coldOwner=directory.Authenticate(new string('a',64));listing=directory.List(coldOwner);using var finalGame=directory.OpenGameplay(coldOwner,directory.Select(coldOwner,listing.Revision,listing.Rows.Single().SlotId));var finalStore=finalGame.WorldSave.Aggregate;
Check("unified route cold root exact",finalStore.ReadCommittedBytes().SequenceEqual(paidBytes)&&finalStore.Read().TotalExperience==2020&&finalStore.Read().SpentExperience==30&&G.Policy.Hash(finalStore.Read().MultiEquipment)==equipment);finalStore.VerifyHistoryBytes();Check("all business and owner history verifies",true);
Console.WriteLine($"PASS TOTAL {checks} ACTUAL_UNIFIED_PRESENTATION_AND_MOVEMENT");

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
