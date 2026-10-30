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
 static int checks;static void Check(string name,bool value){if(!value)throw new Exception(name);Console.WriteLine($"PASS {++checks} {name}");}
 static string Key()=>Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
 // Only immutable published gameplay/directory state. Never print or snapshot token files.
 static string SafeTree(string dir)=>string.Join("\n",Directory.GetFiles(dir,"*",SearchOption.AllDirectories).Where(p=>Path.GetFileName(p).StartsWith("directory-")||Path.GetFileName(p).StartsWith("commit-")||Path.GetFileName(p).StartsWith("state-")||Path.GetFileName(p).StartsWith("map-")||p.EndsWith(".profile.json")).Order().Select(p=>Path.GetRelativePath(dir,p)+":"+Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)))));
 static int Port(){var l=new TcpListener(IPAddress.Loopback,0);l.Start();int p=((IPEndPoint)l.LocalEndpoint).Port;l.Stop();return p;}
 static async Task WaitFile(string path,CancellationToken ct){while(!File.Exists(path)){ct.ThrowIfCancellationRequested();await Task.Delay(20,ct);}}
 static async Task Main(string[] args)
 {
  string stage=Path.GetFullPath(args[0]),fresh=Path.GetFullPath(args[1]),maps=Path.GetFullPath(args[2]);Check("fresh explicit lobby suite",!Directory.Exists(fresh));Directory.CreateDirectory(fresh);QuestStoreDurability.SyncDirectory(Path.GetDirectoryName(fresh)!);
  string config=Path.Combine(stage,"config/new-configured-world"),policy=Path.Combine(config,"quest1201-new-policy.v1.json"),registry=Path.Combine(config,"all31-monster-registry.v1.json");
  var startup=NewDefaultGenericQuestStartup.Load(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
  var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(stage,"config/configured-world/maps.NEW168-170.v1.json"),maps,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);
  var portals=population.AllEntities.Where(e=>e.IsPortal).Select(e=>new NewConfiguredPortal("NEW-source-portal:"+e.ClientMapId+":"+e.SourceId,e.ClientMapId,e.SourceId,e.PrototypeId,e.Name,e.X,e.Z,e.DestinationMapId??0,e.ArrivalPointId??0,e.ArrivalX??0,e.ArrivalZ??0,"NEW-worlddb-retained-portal-link-v1",e.SourceMapType,e.DestinationMapType??1));var travel=new NewConfiguredWorldTravel(catalog,portals,true);
  var factory=new NewOrdinaryCharacterWorldRootFactory(catalog,25,policy,registry,population.IdentitySha256,startup.NpcSource.IdentitySha256,startup);
  using var suite=new CancellationTokenSource(TimeSpan.FromSeconds(150));var ct=suite.Token;string root=Path.Combine(fresh,"directory"),credential=Key();
  using var directory=NewOrdinaryCharacterDirectory.CreateFresh(root,factory,credential);using var stop=new CancellationTokenSource();int port=Port();var host=NewOrdinaryCharacterLobbyHost.RunAsync(port,directory,catalog,population,travel,startup.NpcSource,stop.Token);
  NewCharacterDirectoryRow a,b;Guid opA=Guid.NewGuid(),opB=Guid.NewGuid();string directoryId;NewConfiguredWorldPosition movedA;long generationA;string selectionA;
  try
  {
   string pristine=SafeTree(root);
   using(var bad=await Client.Connect(port,ct)){var rejected=await bad.Auth(Key(),ct);Check("bad management credential rejected without directory writes",!rejected.Accepted&&rejected.Code=="authentication_rejected"&&SafeTree(root)==pristine);}
   using(var menu=await Client.Connect(port,ct))
   {
    var authenticated=await menu.Auth(credential,ct);Check("authenticated lobby exposes only empty owned listing",authenticated.Accepted&&menu.Listing!.Rows.Length==0);directoryId=menu.Listing!.DirectoryId;
    foreach(var pair in new[]{(" 张三",1),("合法姓名",3),("a\u0301",1)}){var result=await menu.Send(menu.Request(NewCharacterLobbyOperation.ConfirmCreate) with{DirectoryRevision=0,OperationId=Guid.NewGuid(),Name=pair.Item1,Career=pair.Item2},ct);Check("invalid Name or Career rejected before root creation",!result.Accepted&&(result.Code is "name_invalid_whitespace" or "career_not_supported" or "name_requires_nfc")&&SafeTree(root)==pristine);}
    var wrongDirectory=await menu.Send(menu.Request(NewCharacterLobbyOperation.List) with{DirectoryId=Guid.NewGuid().ToString("N")},ct);Check("foreign directory scope rejected without writes",!wrongDirectory.Accepted&&SafeTree(root)==pristine);
    var created=await menu.Send(menu.Request(NewCharacterLobbyOperation.ConfirmCreate) with{DirectoryRevision=0,OperationId=opA,Name="甲侠客",Career=1},ct);a=created.Creation!.Character!;Check("first actual named career1 creation receipt",created.Accepted&&a.Name=="甲侠客"&&a.Career==1&&created.Creation.State=="Committed");
    string once=SafeTree(root);var again=await menu.Send(menu.Request(NewCharacterLobbyOperation.ConfirmCreate) with{DirectoryRevision=0,OperationId=opA,Name="甲侠客",Career=1},ct);Check("same operation original revision retry same receipt no writes",again.Creation==created.Creation&&SafeTree(root)==once);
    var conflict=await menu.Send(menu.Request(NewCharacterLobbyOperation.ConfirmCreate) with{DirectoryRevision=0,OperationId=opA,Name="乙侠客",Career=2},ct);Check("same operation changed payload cannot create another root",!conflict.Accepted&&SafeTree(root)==once);
    await menu.Send(menu.Request(NewCharacterLobbyOperation.List),ct);
    var missing=await menu.Send(menu.Request(NewCharacterLobbyOperation.Select) with{DirectoryRevision=menu.Listing!.Revision,SlotId=Guid.NewGuid().ToString("N")},ct);Check("unowned opaque slot denied",!missing.Accepted&&SafeTree(root)==once);
    var stale=await menu.Send(menu.Request(NewCharacterLobbyOperation.Select) with{DirectoryRevision=0,SlotId=a.SlotId},ct);Check("stale selection revision denied without gameplay entry",!stale.Accepted&&SafeTree(root)==once);
    // Real send then lost response: the next connection recovers by the same operation.
    await menu.SendOnly(menu.Request(NewCharacterLobbyOperation.ConfirmCreate) with{DirectoryRevision=menu.Listing.Revision,OperationId=opB,Name="乙侠客",Career=2},ct);
   }
   await WaitFile(Path.Combine(root,"directory-0000000000000004.json"),ct);
   using(var recover=await Client.Connect(port,ct))
   {
    await recover.Auth(credential,ct);Check("lost creation response persisted two owned roots",recover.Listing!.Rows.Length==2);
    var outcome=await recover.Send(recover.Request(NewCharacterLobbyOperation.Outcome) with{OperationId=opB},ct);b=outcome.Creation!.Character!;Check("lost reply queried committed real career2 identity",outcome.Creation.State=="Committed"&&b.Name=="乙侠客"&&b.Career==2&&b.CharacterId!=a.CharacterId);
    string before=SafeTree(root);var retry=await recover.Send(recover.Request(NewCharacterLobbyOperation.ConfirmCreate) with{DirectoryRevision=2,OperationId=opB,Name="乙侠客",Career=2},ct);Check("lost reply retry original nonce does not rebuild",retry.Creation==outcome.Creation&&SafeTree(root)==before);
    var selected=await recover.Select(a.SlotId,ct);selectionA=selected.Selection!.SelectionId;Check("Select result confirms actual selected row but no entry write",selected.Code=="selected_awaiting_gameplay_join"&&selected.Selection.Character==a&&SafeTree(root)==before);
    var rejected=await recover.JoinRejected(selected.Selection,catalog,startup,policy,credential,ct);Check("management credential cannot substitute selected root authorization",!rejected.Accepted&&SafeTree(root)==before);
   }
   using(var wrong=await Client.Connect(port,ct))
   {
    await wrong.Auth(credential,ct);var selected=await wrong.Select(a.SlotId,ct);string before=SafeTree(root);
    var rejected=await wrong.JoinRejected(selected.Selection! with{SelectionId=selectionA},catalog,startup,policy,"",ct);Check("prior connection selection ID cannot authorize a new stream",!rejected.Accepted&&SafeTree(root)==before);
   }
   using(var sequence=await Client.Connect(port,ct))
   {await sequence.Auth(credential,ct);string before=SafeTree(root);var rejected=await sequence.Send(sequence.Request(NewCharacterLobbyOperation.List) with{RequestId=1},ct);Check("replayed request sequence has no writes",!rejected.Accepted&&rejected.Code=="request_sequence"&&SafeTree(root)==before);}
   using(var session=await Client.Connect(port,ct))
   {await session.Auth(credential,ct);string before=SafeTree(root);var rejected=await session.Send(session.Request(NewCharacterLobbyOperation.List) with{SessionId=Guid.NewGuid().ToString("N")},ct);Check("wrong lobby session cannot read or mutate owned root",!rejected.Accepted&&rejected.Code=="session_rejected"&&SafeTree(root)==before);}
   string bBefore=SafeTree(Path.Combine(root,"characters",b.SlotId));
   using(var first=await Client.Connect(port,ct))
   {
    await first.Auth(credential,ct);var selected=await first.Select(a.SlotId,ct);await first.Join(selected.Selection!,catalog,startup,policy,ct);
    Check("real gameplay enters selected career1 CharacterId",first.Life!.Scope.CharacterId==a.CharacterId&&first.Life.Hp==100);
    generationA=first.Life.Scope.ConnectionGeneration;var entry=first.Position!;var choices=new[]{(entry.X-1,entry.Z),(entry.X+1,entry.Z),(entry.X,entry.Z+1)};var goal=choices.Select(x=>catalog.FindAuthoritativePath(entry.ClientMapId,entry.X,entry.Z,x.Item1,x.Item2)).First(x=>x is{Count:>0})![^1];
    await first.Move(goal.X,goal.Z,ct);movedA=first.Position!;var manual=await first.Manual(ct);Check("selected real character moves and reads normal ledger",manual.Accepted&&manual.State!.Scope.CharacterId==a.CharacterId&&first.Life.Hp==100);
    Check("other named root unaffected by first gameplay",SafeTree(Path.Combine(root,"characters",b.SlotId))==bBefore);
   }
   string aAfter=SafeTree(Path.Combine(root,"characters",a.SlotId));
   using(var second=await Client.Connect(port,ct))
   {
    await second.Auth(credential,ct);var selected=await second.Select(b.SlotId,ct);await second.Join(selected.Selection!,catalog,startup,policy,ct);var entry=catalog.Entry(25);
    Check("second named career2 actual distinct entry scope",second.Life!.Scope.CharacterId==b.CharacterId&&second.Life.Scope.CharacterId!=a.CharacterId&&second.Position!.X==entry.X&&second.Position.Z==entry.Z&&second.Life.Hp==100);
    var manual=await second.Manual(ct);Check("second normal ledger not borrowed from first",manual.Accepted&&manual.State!.Scope.CharacterId==b.CharacterId);
    Check("second entry does not write first root",SafeTree(Path.Combine(root,"characters",a.SlotId))==aAfter);
   }
   using(var reconnect=await Client.Connect(port,ct))
   {
    await reconnect.Auth(credential,ct);var selected=await reconnect.Select(a.SlotId,ct);await reconnect.Join(selected.Selection!,catalog,startup,policy,ct);
    Check("reconnect selects original actual character and persisted position",reconnect.Life!.Scope.CharacterId==a.CharacterId&&reconnect.Life.Scope.ConnectionGeneration>generationA&&reconnect.Position!.X==movedA.X&&reconnect.Position.Z==movedA.Z&&reconnect.Life.Hp==100);
   }
  }
  finally{stop.Cancel();try{await host;}catch(OperationCanceledException){}}
  // Legacy token path is a separate explicit listener, not a bypass inside Lobby.
  using(var old=factory.Open(Path.Combine(root,"characters",a.SlotId),XinWuLin.All31ManualLevel.Persistence.OrdinaryGenericFreshCreationPolicy.CreateNamed(a.Name,a.Career)))
  using(var oldStop=new CancellationTokenSource())
  {
   int p=Port();string token=File.ReadAllText(Path.Combine(root,"characters",a.SlotId,NewConfiguredManualLevelWorldSave.TokenFile)).Trim();var running=NewConfiguredWorldHost.RunAsync(p,catalog,population,travel,old.WorldSave,oldStop.Token,startup.NpcSource);
   try
   {
    string before=SafeTree(root);using(var bad=await Client.Connect(p,ct)){var reject=await bad.JoinRejected(null,catalog,startup,policy,credential,ct);Check("management token is not legacy root token",!reject.Accepted&&SafeTree(root)==before);}
    using(var bad=await Client.Connect(p,ct)){var reject=await bad.JoinRejected(new(Guid.NewGuid().ToString("N"),directoryId,4,a),catalog,startup,policy,token,ct);Check("legacy listener rejects unauthenticated selection extension",!reject.Accepted&&SafeTree(root)==before);}
    using(var valid=await Client.Connect(p,ct)){await valid.DirectJoin(catalog,startup,policy,token,ct);Check("legacy direct root token still authorizes original branch",valid.Life!.Scope.CharacterId==a.CharacterId&&valid.Life.Hp==100);}
   }
   finally{oldStop.Cancel();try{await running;}catch(OperationCanceledException){}}
  }
  // Actual-root pure authority check: one-use and transport identity, no fake save.
  {
   var owner=directory.Authenticate(credential);var listing=directory.List(owner);using var game=directory.OpenGameplay(owner,directory.Select(owner,listing.Revision,a.SlotId));using var stream=new MemoryStream();using var other=new MemoryStream();var bridge=new NewOrdinaryCharacterSelectionAuthorization(directory,owner,game,stream,listing,a);string before=SafeTree(root);
   Check("same ID on different transport cannot consume bridge",!game.WorldSave.AuthorizeDirectorySelection(bridge,other,bridge.Result.SelectionId,""));
   Check("correct transport consumes authority once only",game.WorldSave.AuthorizeDirectorySelection(bridge,stream,bridge.Result.SelectionId,"")&&!game.WorldSave.AuthorizeDirectorySelection(bridge,stream,bridge.Result.SelectionId,""));
   Check("authority consumption alone creates no gameplay commit",SafeTree(root)==before);
   var expired=new NewOrdinaryCharacterSelectionAuthorization(directory,owner,game,stream,listing,a);long generation=game.WorldSave.ConnectionGeneration;await Task.Delay(15100,ct);
   Check("actual wall-clock expired bridge cannot bind owner",!game.WorldSave.AuthorizeDirectorySelection(expired,stream,expired.Result.SelectionId,"")&&game.WorldSave.ConnectionGeneration==generation);
   Check("expired bridge leaves actual root unchanged",SafeTree(root)==before);
  }
  // Actual completed child / uncertain receipt through the TCP dispatcher, then cold restart.
  string uncertainRoot=Path.Combine(fresh,"uncertain"),uncertainKey=Key();Guid uncertainOp=Guid.NewGuid();string completeChild,completeBefore;
  using(var uncertain=NewOrdinaryCharacterDirectory.CreateFresh(uncertainRoot,factory,uncertainKey,faults:p=>{if(p==NewCharacterDirectoryFaultPoint.AfterRootBeforeReceipt)throw new IOException("controlled_write_boundary");}))
  {
   int p=Port();var running=NewOrdinaryCharacterLobbyHost.RunAsync(p,uncertain,catalog,population,travel,startup.NpcSource,ct);
   using var c=await Client.Connect(p,ct);await c.Auth(uncertainKey,ct);var r=await c.Send(c.Request(NewCharacterLobbyOperation.ConfirmCreate) with{DirectoryRevision=0,OperationId=uncertainOp,Name="恢复侠客",Career=2},ct);
   Check("wire uncertain I/O is not a definitive create rejection",!r.Accepted&&r.Code=="outcome_unknown"&&r.Creation is null);await running;
   completeChild=Directory.GetDirectories(Path.Combine(uncertainRoot,"characters")).Single();completeBefore=SafeTree(completeChild);
  }
  using(var reopened=NewOrdinaryCharacterDirectory.Open(uncertainRoot,factory))
  using(var stopRecovery=new CancellationTokenSource())
  {
   int p=Port();var running=NewOrdinaryCharacterLobbyHost.RunAsync(p,reopened,catalog,population,travel,startup.NpcSource,stopRecovery.Token);
   try{using var c=await Client.Connect(p,ct);await c.Auth(uncertainKey,ct);var pending=await c.Send(c.Request(NewCharacterLobbyOperation.Outcome) with{OperationId=uncertainOp},ct);Check("cold wire observes pending journal not a false empty result",pending.Creation!.State=="Pending");var done=await c.Send(c.Request(NewCharacterLobbyOperation.ConfirmCreate) with{DirectoryRevision=0,OperationId=uncertainOp,Name="恢复侠客",Career=2},ct);Check("cold wire same operation recovers one complete actual root",done.Accepted&&done.Creation!.State=="Committed"&&Directory.GetDirectories(Path.Combine(uncertainRoot,"characters")).Length==1&&SafeTree(completeChild)==completeBefore);}
   finally{stopRecovery.Cancel();try{await running;}catch(OperationCanceledException){}}
  }
  var wrongOperation=new NewCharacterLobbyResult(1,NewOrdinaryCharacterLobbyProtocol.Mode,2,NewCharacterLobbyOperation.List,false,"create_rejected",Guid.NewGuid().ToString("N"));
  Check("shared result rejects wrong operation error-code combination",!NewOrdinaryCharacterLobbyProtocol.Shape(wrongOperation));
  Check("shared result rejects unknown wire version",!NewOrdinaryCharacterLobbyProtocol.Shape(wrongOperation with{Version=2,Operation=NewCharacterLobbyOperation.ConfirmCreate}));
  Console.WriteLine($"CHARACTER_LOBBY_WIRE {checks} PASS; explicit local TCP, same-stream actual WorldSave, no shared-world multiplayer/default Main enable.");
 }
 sealed class Client:IDisposable
 {
  readonly TcpClient client;readonly NetworkStream stream;long requestId,manualId;public string? Session;public NewCharacterDirectoryListing? Listing;public NewConfiguredWorldPosition? Position;public NewOrdinaryPlayerLifeState? Life;NewConfiguredWorldJoinResult? join;long poseWorld=-1;bool full;readonly Dictionary<long,NewManualLevelReply> manuals=[];
  Client(TcpClient c){client=c;stream=c.GetStream();}
  public static async Task<Client> Connect(int port,CancellationToken ct){var c=new TcpClient(){NoDelay=true};await c.ConnectAsync(IPAddress.Loopback,port,ct);return new(c);}
  public NewCharacterLobbyRequest Request(NewCharacterLobbyOperation op)=>new(1,NewOrdinaryCharacterLobbyProtocol.Mode,++requestId,op,SessionId:Session,DirectoryId:Listing?.DirectoryId);
  public async Task<NewCharacterLobbyResult> Auth(string key,CancellationToken ct)=>await Send(new(1,NewOrdinaryCharacterLobbyProtocol.Mode,++requestId,NewCharacterLobbyOperation.Authenticate,Credential:key),ct);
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
