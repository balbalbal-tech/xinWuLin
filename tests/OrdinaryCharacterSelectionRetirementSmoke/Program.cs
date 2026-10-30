using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.NewQuest1201.Persistence.Durability;
static class Program
{
 static string baselineShared="";
 static int checks;static void Check(string name,bool value){if(!value)throw new Exception(name);Console.WriteLine($"PASS {++checks} {name}");}
 static string Key()=>Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
 // Only immutable published gameplay/directory state. Never print or snapshot token files.
 static string SafeTree(string dir)=>string.Join("\n",Directory.GetFiles(dir,"*",SearchOption.AllDirectories).Where(p=>Path.GetFileName(p).StartsWith("directory-")||Path.GetFileName(p).StartsWith("commit-")||Path.GetFileName(p).StartsWith("state-")||Path.GetFileName(p).StartsWith("map-")||p.EndsWith(".profile.json")).Order().Select(p=>Path.GetRelativePath(dir,p)+":"+Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)))));
 static int Port(){var l=new TcpListener(IPAddress.Loopback,0);l.Start();int p=((IPEndPoint)l.LocalEndpoint).Port;l.Stop();return p;}
 static async Task WaitFile(string path,CancellationToken ct){while(!File.Exists(path)){ct.ThrowIfCancellationRequested();await Task.Delay(20,ct);}}
 static async Task Main(string[] args)
 {
  baselineShared=Path.GetFullPath(args[3]);
  string stage=Path.GetFullPath(args[0]),fresh=Path.GetFullPath(args[1]),maps=Path.GetFullPath(args[2]);Check("fresh explicit lobby suite",!Directory.Exists(fresh));Directory.CreateDirectory(fresh);QuestStoreDurability.SyncDirectory(Path.GetDirectoryName(fresh)!);
  string config=Path.Combine(stage,"config/new-configured-world"),policy=Path.Combine(config,"quest1201-new-policy.v1.json"),registry=Path.Combine(config,"all31-monster-registry.v1.json");
  var startup=NewDefaultGenericQuestStartup.Load(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
  var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(stage,"config/configured-world/maps.NEW168-170.v1.json"),maps,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);
  var portals=population.AllEntities.Where(e=>e.IsPortal).Select(e=>new NewConfiguredPortal("NEW-source-portal:"+e.ClientMapId+":"+e.SourceId,e.ClientMapId,e.SourceId,e.PrototypeId,e.Name,e.X,e.Z,e.DestinationMapId??0,e.ArrivalPointId??0,e.ArrivalX??0,e.ArrivalZ??0,"NEW-worlddb-retained-portal-link-v1",e.SourceMapType,e.DestinationMapType??1));var travel=new NewConfiguredWorldTravel(catalog,portals,true);
  var factory=new NewOrdinaryCharacterWorldRootFactory(catalog,25,policy,registry,population.IdentitySha256,startup.NpcSource.IdentitySha256,startup);
  using var suite=new CancellationTokenSource(TimeSpan.FromSeconds(150));var ct=suite.Token;string root=Path.Combine(fresh,"directory"),credential=Key();
  using var directory=NewOrdinaryCharacterDirectory.CreateFresh(root,factory,credential);using var stop=new CancellationTokenSource();int port=Port();var host=NewOrdinaryCharacterLobbyHost.RunAsync(port,directory,catalog,population,travel,startup.NpcSource,stop.Token);

  NewCharacterDirectoryRow row;NewCharacterSelectionRetirementRequest lost,played;NewConfiguredWorldPosition moved;long generation;string oldSelection;
  NewCharacterSelectionRetirementRequest Scope(Client c,NewCharacterLobbyRequest request)=>new(1,NewOrdinaryCharacterLobbyProtocol.SelectionRetirementMode,c.Listing!.DirectoryId,request.DirectoryRevision!.Value,c.Session!,request.RequestId,request.SlotId!);
  try
  {
   using(var first=await Client.Connect(port,ct))
   {
    var auth=await first.Auth(credential,ct);Check("ordinary Auth without hint has no proof",auth.Accepted&&auth.RetiredSelection is null);
    var made=await first.Send(first.Request(NewCharacterLobbyOperation.ConfirmCreate)with{DirectoryRevision=0,OperationId=Guid.NewGuid(),Name="恢复侠客",Career=2},ct);row=made.Creation!.Character!;await first.Send(first.Request(NewCharacterLobbyOperation.List),ct);
    var select=first.Request(NewCharacterLobbyOperation.Select)with{DirectoryRevision=first.Listing!.Revision,SlotId=row.SlotId};lost=Scope(first,select);
    await first.SendOnly(select,ct); // Intentionally never read/admit its reply.
   }
   string createdOnly=SafeTree(root);
   foreach(var hint in new[]{lost with{DirectoryId=Guid.NewGuid().ToString("N")},lost with{SessionId=Guid.NewGuid().ToString("N")},lost with{SelectRequestId=lost.SelectRequestId+1},lost with{DirectoryRevision=lost.DirectoryRevision+1},lost with{SlotId=Guid.NewGuid().ToString("N")}})
   {using var bad=await Client.Connect(port,ct);var auth=await bad.Auth(credential,ct,hint);Check("mismatched exact old selection scope gives no proof and no writes",auth.Accepted&&auth.RetiredSelection is null&&SafeTree(root)==createdOnly);}
   using(var current=await Client.Connect(port,ct))
   {
    var auth=await current.Auth(credential,ct,lost);var proof=auth.RetiredSelection;
    Check("actual lost Select reply retires only after real wrapper closes",proof is not null&&proof.RetiredSessionId==lost.SessionId&&proof.SelectRequestId==lost.SelectRequestId&&proof.SlotId==row.SlotId&&proof.DirectoryRevision==lost.DirectoryRevision&&proof.DirectoryId==lost.DirectoryId&&proof.AuthenticatedSessionId==auth.SessionId&&proof.AuthenticatedSessionId!=lost.SessionId&&SafeTree(root)==createdOnly);
    var listed=await current.Send(current.Request(NewCharacterLobbyOperation.List),ct);Check("ordinary List cannot stand in for retirement proof",listed.Accepted&&listed.RetiredSelection is null);
    var select=current.Request(NewCharacterLobbyOperation.Select)with{DirectoryRevision=current.Listing!.Revision,SlotId=row.SlotId};played=Scope(current,select);var result=await current.Send(select,ct);oldSelection=result.Selection!.SelectionId;
    await current.Join(result.Selection,catalog,startup,policy,ct);Check("recovered selection enters actual same named character",current.Life!.Scope.CharacterId==row.CharacterId&&current.Life.Hp==100);
    generation=current.Life!.Scope.ConnectionGeneration;var entry=current.Position!;var goal=new[]{(entry.X-1,entry.Z),(entry.X+1,entry.Z),(entry.X,entry.Z+1)}.Select(v=>catalog.FindAuthoritativePath(25,entry.X,entry.Z,v.Item1,v.Item2)).First(v=>v is{Count:>0})![^1];await current.Move(goal.X,goal.Z,ct);moved=current.Position!;
   }
   NewCharacterSelectionRetirementRequest rejectedScope;
   string beforeRejected=SafeTree(root);
   using(var rejectedSelect=await Client.Connect(port,ct))
   {
    await rejectedSelect.Auth(credential,ct);var badRequest=rejectedSelect.Request(NewCharacterLobbyOperation.Select)with{DirectoryRevision=0,SlotId=row.SlotId};rejectedScope=Scope(rejectedSelect,badRequest);
    var result=await rejectedSelect.Send(badRequest,ct);Check("stale Select is rejected before opening root",!result.Accepted&&result.Code=="selection_rejected"&&SafeTree(root)==beforeRejected);
   }
   using(var noRecord=await Client.Connect(port,ct))
   {var auth=await noRecord.Auth(credential,ct,rejectedScope);Check("failed-before-OpenGameplay selection has no invented retirement record",auth.Accepted&&auth.RetiredSelection is null&&SafeTree(root)==beforeRejected);}
   string afterMovement=SafeTree(root);
   using(var resumed=await Client.Connect(port,ct))
   {
    var auth=await resumed.Auth(credential,ct,played);Check("retirement proof does not reset earlier actual Join or movement",auth.RetiredSelection is not null&&SafeTree(root)==afterMovement);
    var selected=await resumed.Select(row.SlotId,ct);var rejected=await resumed.JoinRejected(selected.Selection!with{SelectionId=oldSelection},catalog,startup,policy,"",ct);Check("old transport selection ID cannot authorize a later stream",!rejected.Accepted&&SafeTree(root)==afterMovement);
   }
   using(var resumed=await Client.Connect(port,ct))
   {
    var auth=await resumed.Auth(credential,ct,played);var selected=await resumed.Select(row.SlotId,ct);await resumed.Join(selected.Selection!,catalog,startup,policy,ct);
    Check("fresh reselection uses real RootResume latest identity and movement",resumed.Life!.Scope.CharacterId==row.CharacterId&&resumed.Life.Scope.ConnectionGeneration>generation&&resumed.Position!.X==moved.X&&resumed.Position.Z==moved.Z&&resumed.Life.Hp==100);
   }
   // A separate owned directory is not a retirement authority for this character.
   using(var foreign=NewOrdinaryCharacterDirectory.CreateFresh(Path.Combine(fresh,"foreign"),factory,credential))using(var foreignStop=new CancellationTokenSource())
   {
    int otherPort=Port();var otherHost=NewOrdinaryCharacterLobbyHost.RunAsync(otherPort,foreign,catalog,population,travel,startup.NpcSource,foreignStop.Token);string before=SafeTree(root),foreignBefore=SafeTree(Path.Combine(fresh,"foreign"));
    try{using var other=await Client.Connect(otherPort,ct);var auth=await other.Auth(credential,ct,lost);Check("actual different directory Auth never attests this old selection",auth.Accepted&&auth.RetiredSelection is null&&auth.Listing!.DirectoryId!=lost.DirectoryId&&SafeTree(root)==before&&SafeTree(Path.Combine(fresh,"foreign"))==foreignBefore);}
    finally{foreignStop.Cancel();try{await otherHost;}catch(OperationCanceledException){}}
   }
   // Shared shape and production ledger pure boundaries, separate from TCP evidence.
   var listing=new NewCharacterDirectoryListing(lost.DirectoryId,lost.DirectoryRevision,new[]{row});var ledger=new NewOrdinaryCharacterSelectionRetirements();string session=Guid.NewGuid().ToString("N");
   Check("pure unknown selection has no proof",ledger.Prove(lost,session,listing) is null);
   try{ledger.DisposeAndRecord(new FailingSession(),lost);throw new Exception("failed Dispose accepted");}catch(IOException){}
   Check("controlled disposal failure cannot record retirement",ledger.Prove(lost,session,listing) is null);
   ledger.RecordRetired(lost);Check("pure same old/new session cannot attest retirement",ledger.Prove(lost,lost.SessionId,listing) is null);
   var valid=ledger.Prove(lost,session,listing)!;var response=new NewCharacterLobbyResult(1,NewOrdinaryCharacterLobbyProtocol.Mode,1,NewCharacterLobbyOperation.Authenticate,true,"authenticated",session,listing){RetiredSelection=valid};
   Check("pure proof is bound to exact accepted new Auth",NewOrdinaryCharacterLobbyProtocol.Shape(response)&&!NewOrdinaryCharacterLobbyProtocol.Shape(response with{Operation=NewCharacterLobbyOperation.List,Code="listed"})&&!NewOrdinaryCharacterLobbyProtocol.Shape(response with{SessionId=Guid.NewGuid().ToString("N")})&&!NewOrdinaryCharacterLobbyProtocol.Shape(response with{Accepted=false,Code="authentication_rejected"}));
   Check("pure hint cannot appear on ConfirmCreate",!NewOrdinaryCharacterLobbyProtocol.Shape(new NewCharacterLobbyRequest(1,NewOrdinaryCharacterLobbyProtocol.Mode,2,NewCharacterLobbyOperation.ConfirmCreate,SessionId:session,DirectoryId:listing.DirectoryId,DirectoryRevision:listing.Revision,OperationId:Guid.NewGuid(),Name:"恢复侠客",Career:2){RetireSelection=lost}));
   for(int i=0;i<NewOrdinaryCharacterSelectionRetirements.MaximumRecords;i++)ledger.RecordRetired(lost with{SessionId=Guid.NewGuid().ToString("N")});
   Check("pure memory budget eviction remains unknown rather than fabricated proof",ledger.Prove(lost,session,listing) is null);
   OldWireBytes(stage,credential,session,listing.DirectoryId);
  }
  finally{stop.Cancel();try{await host;}catch(OperationCanceledException){}}
  using(var restartedStop=new CancellationTokenSource())
  {
   int restartedPort=Port();var restarted=NewOrdinaryCharacterLobbyHost.RunAsync(restartedPort,directory,catalog,population,travel,startup.NpcSource,restartedStop.Token);string before=SafeTree(root);
   try{using var freshSession=await Client.Connect(restartedPort,ct);var auth=await freshSession.Auth(credential,ct,lost);Check("new listener lifetime has no historical retirement proof and no writes",auth.Accepted&&auth.RetiredSelection is null&&SafeTree(root)==before);}
   finally{restartedStop.Cancel();try{await restarted;}catch(OperationCanceledException){}}
  }
  Console.WriteLine($"CHARACTER_SELECTION_RETIREMENT {checks} PASS; actual TCP plus explicitly pure ledger/shape boundaries; no Main/UI unknown-lock claims; restart remains conservative.");
 }
 sealed class FailingSession:INewCharacterRootSession
 {public NewCharacterRootDescriptor Descriptor=>throw new NotSupportedException();public NewConfiguredManualLevelWorldSave WorldSave=>throw new NotSupportedException();public void Dispose()=>throw new IOException("controlled fixture disposal failure");}
 static void OldWireBytes(string stage,string key,string session,string directory)
 {
  string baseline=baselineShared;
  var context=new System.Runtime.Loader.AssemblyLoadContext("old-lobby-wire",true);try
  {
   var assembly=context.LoadFromAssemblyPath(baseline);var op=assembly.GetType("Jianxia2.Shared.ConfiguredWorld.NewCharacterLobbyOperation")!;var type=assembly.GetType("Jianxia2.Shared.ConfiguredWorld.NewCharacterLobbyRequest")!;
   object oldRequest=Activator.CreateInstance(type,new object?[]{1,NewOrdinaryCharacterLobbyProtocol.Mode,1L,Enum.ToObject(op,1),key,null,null,null,null,null,null,null})!;
   var current=new NewCharacterLobbyRequest(1,NewOrdinaryCharacterLobbyProtocol.Mode,1,NewCharacterLobbyOperation.Authenticate,Credential:key);
   Check("actual old Shared no-hint request bytes exactly unchanged",JsonSerializer.SerializeToUtf8Bytes(oldRequest,type,NewConfiguredWorldContract.Json).SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(current,NewConfiguredWorldContract.Json)));
   var result=assembly.GetType("Jianxia2.Shared.ConfiguredWorld.NewCharacterLobbyResult")!;object oldReply=Activator.CreateInstance(result,new object?[]{1,NewOrdinaryCharacterLobbyProtocol.Mode,1L,Enum.ToObject(op,1),false,"authentication_rejected",null,null,null,null})!;
   var reply=new NewCharacterLobbyResult(1,NewOrdinaryCharacterLobbyProtocol.Mode,1,NewCharacterLobbyOperation.Authenticate,false,"authentication_rejected");
   Check("actual old Shared no-proof reply bytes exactly unchanged",JsonSerializer.SerializeToUtf8Bytes(oldReply,result,NewConfiguredWorldContract.Json).SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(reply,NewConfiguredWorldContract.Json)));
   var listingType=assembly.GetType("Jianxia2.Shared.ConfiguredWorld.NewCharacterDirectoryListing")!;var rowType=assembly.GetType("Jianxia2.Shared.ConfiguredWorld.NewCharacterDirectoryRow")!;
   object oldListing=Activator.CreateInstance(listingType,new object?[]{directory,0L,Array.CreateInstance(rowType,0),1})!;
   object oldAuthenticated=Activator.CreateInstance(result,new object?[]{1,NewOrdinaryCharacterLobbyProtocol.Mode,1L,Enum.ToObject(op,1),true,"authenticated",session,oldListing,null,null})!;
   var authenticated=new NewCharacterLobbyResult(1,NewOrdinaryCharacterLobbyProtocol.Mode,1,NewCharacterLobbyOperation.Authenticate,true,"authenticated",session,new NewCharacterDirectoryListing(directory,0,Array.Empty<NewCharacterDirectoryRow>()));
   Check("actual old Shared successful no-hint Auth bytes exactly unchanged",JsonSerializer.SerializeToUtf8Bytes(oldAuthenticated,result,NewConfiguredWorldContract.Json).SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(authenticated,NewConfiguredWorldContract.Json)));

  }
  finally{context.Unload();}
 }
 sealed class Client:IDisposable
 {
  readonly TcpClient client;readonly NetworkStream stream;long requestId,manualId;public string? Session;public NewCharacterDirectoryListing? Listing;public NewConfiguredWorldPosition? Position;public NewOrdinaryPlayerLifeState? Life;NewConfiguredWorldJoinResult? join;long poseWorld=-1;bool full;readonly Dictionary<long,NewManualLevelReply> manuals=[];
  Client(TcpClient c){client=c;stream=c.GetStream();}
  public static async Task<Client> Connect(int port,CancellationToken ct){var c=new TcpClient(){NoDelay=true};await c.ConnectAsync(IPAddress.Loopback,port,ct);return new(c);}
  public NewCharacterLobbyRequest Request(NewCharacterLobbyOperation op)=>new(1,NewOrdinaryCharacterLobbyProtocol.Mode,++requestId,op,SessionId:Session,DirectoryId:Listing?.DirectoryId);
  public async Task<NewCharacterLobbyResult> Auth(string key,CancellationToken ct,NewCharacterSelectionRetirementRequest? hint=null)=>await Send(new NewCharacterLobbyRequest(1,NewOrdinaryCharacterLobbyProtocol.Mode,++requestId,NewCharacterLobbyOperation.Authenticate,Credential:key){RetireSelection=hint},ct);
  public Task SendOnly(NewCharacterLobbyRequest r,CancellationToken ct)=>FrameCodec.WriteJsonAsync(stream,NewOrdinaryCharacterLobbyProtocol.Request,r,ct);
  public async Task<NewCharacterLobbyResult> Send(NewCharacterLobbyRequest r,CancellationToken ct)
  {await SendOnly(r,ct);var packet=await FrameCodec.ReadAsync(stream,ct)??throw new Exception("lobby closed");if(packet.Opcode!=NewOrdinaryCharacterLobbyProtocol.Result)throw new Exception("lobby result opcode");var value=NewOrdinaryCharacterLobbyProtocol.DecodeResult(packet.Payload);if(value.RequestId!=r.RequestId||value.Operation!=r.Operation)throw new Exception("lobby response owner");if(Session is not null&&value.SessionId!=Session)throw new Exception("lobby session changed");Session=value.SessionId;if(value.Listing is not null)Listing=value.Listing;return value;}
  public Task<NewCharacterLobbyResult> Select(string slot,CancellationToken ct)=>Send(Request(NewCharacterLobbyOperation.Select) with{DirectoryRevision=Listing!.Revision,SlotId=slot},ct);
  async Task SendJoin(NewCharacterLobbySelectionResult? selected,NewConfiguredWorldCatalog catalog,NewDefaultGenericQuestStartup startup,string policy,string access,CancellationToken ct)
  {var request=new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"ignored-account","ignored-character-name",catalog.IdentitySha256,access,startup.NpcSource.IdentitySha256,XinWuLin.NewQuest1201.PinnedPolicy.Load(File.ReadAllBytes(policy)).Sha256,NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistrySha256,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId,NewConfiguredManualLevelProtocol.Mode){DefaultGenericBindingIdentity=startup.Identity,DirectorySelectionId=selected?.SelectionId};await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinRequest,request,ct);}
  public async Task<NewConfiguredWorldJoinResult> JoinRejected(NewCharacterLobbySelectionResult? selected,NewConfiguredWorldCatalog catalog,NewDefaultGenericQuestStartup startup,string policy,string access,CancellationToken ct){await SendJoin(selected,catalog,startup,policy,access,ct);var p=await FrameCodec.ReadAsync(stream,ct)??throw new Exception("missing join rejection");if(p.Opcode!=NewConfiguredWorldContract.JoinResult)throw new Exception("join result opcode");return JsonSerializer.Deserialize<NewConfiguredWorldJoinResult>(p.Payload,NewConfiguredWorldContract.Json)!;}
  public async Task Join(NewCharacterLobbySelectionResult selected,NewConfiguredWorldCatalog catalog,NewDefaultGenericQuestStartup startup,string policy,CancellationToken ct){await SendJoin(selected,catalog,startup,policy,"",ct);await Until(()=>join?.Accepted==true&&Life is not null&&full,ct);}
  public async Task DirectJoin(NewConfiguredWorldCatalog catalog,NewDefaultGenericQuestStartup startup,string policy,string access,CancellationToken ct){await SendJoin(null,catalog,startup,policy,access,ct);await Until(()=>join?.Accepted==true&&Life is not null&&full,ct);}
  static T Read<T>(Packet p)=>JsonSerializer.Deserialize<T>(p.Payload,NewConfiguredWorldContract.Json)!;
  public async Task Until(Func<bool> done,CancellationToken ct)
  {
   while(!done())
   {
    var p=await FrameCodec.ReadAsync(stream,ct)??throw new Exception("gameplay closed");switch(p.Opcode)
    {
     case NewConfiguredWorldContract.JoinResult:join=Read<NewConfiguredWorldJoinResult>(p);if(!join.Accepted)throw new Exception("gameplay join rejected");Position=join.Position;break;
     case NewConfiguredWorldContract.Roster:var roster=Read<NewConfiguredWorldRosterPage>(p);await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(roster.MapEpoch,roster.Page),ct);break;
     case NewConfiguredWorldContract.State:Position=Read<NewConfiguredWorldState>(p).Position;break;
     case NewConfiguredOrdinaryPoseProtocol.State:var pose=Read<NewOrdinaryMonsterPosePage>(p);if(pose.Page==pose.Pages-1){poseWorld=pose.WorldRevision;full=true;}break;
     case NewConfiguredOrdinaryPlayerLifeProtocol.State:Life=Read<NewOrdinaryPlayerLifeMessage>(p).State;break;
     case NewConfiguredManualLevelProtocol.State:case NewConfiguredManualLevelProtocol.Reply:var m=Read<NewManualLevelReply>(p);manuals[m.RequestId]=m;break;
     case NewConfiguredWorldContract.Rejected:throw new Exception("gameplay action rejected");
    }
   }
  }
  public async Task Move(double x,double z,CancellationToken ct){var p=Position!;await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(p.MapEpoch,p.Revision,x,z),ct);await Until(()=>Position!.Revision>p.Revision&&Position.X==x&&Position.Z==z&&poseWorld==Position.Revision,ct);}
  public async Task<NewManualLevelReply> Manual(CancellationToken ct){var p=Position!;long id=++manualId;await FrameCodec.WriteJsonAsync(stream,NewConfiguredManualLevelProtocol.Action,new NewManualLevelRequest(1,id,p.ClientMapId,p.MapEpoch,p.Revision,NewManualLevelOperation.Read,Guid.Empty),ct);await Until(()=>manuals.ContainsKey(id),ct);return manuals[id];}
  public void Dispose()=>client.Dispose();
 }
}
