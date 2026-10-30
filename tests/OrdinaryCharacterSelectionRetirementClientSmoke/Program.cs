using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business;
using XinWuLin.NewQuest1201.Persistence.Durability;
static class Program
{
 static int checks;static void Check(string n,bool value){if(!value)throw new Exception(n);Console.WriteLine($"PASS {++checks} {n}");}
 static int Port(){var x=new TcpListener(IPAddress.Loopback,0);x.Start();int p=((IPEndPoint)x.LocalEndpoint).Port;x.Stop();return p;}
 static async Task Main(string[] args)
 {
  string stage=Path.GetFullPath(args[0]),fresh=Path.GetFullPath(args[1]),maps=Path.GetFullPath(args[2]);Check("fresh actual-client wire roots",!Directory.Exists(fresh));Directory.CreateDirectory(fresh);QuestStoreDurability.SyncDirectory(Path.GetDirectoryName(fresh)!);
  string config=Path.Combine(stage,"config/new-configured-world"),policy=Path.Combine(config,"quest1201-new-policy.v1.json"),registry=Path.Combine(config,"all31-monster-registry.v1.json");
  var startup=NewDefaultGenericQuestStartup.Load(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(stage,"config/configured-world/maps.NEW168-170.v1.json"),maps,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);
  var portals=population.AllEntities.Where(e=>e.IsPortal).Select(e=>new NewConfiguredPortal("NEW-source-portal:"+e.ClientMapId+":"+e.SourceId,e.ClientMapId,e.SourceId,e.PrototypeId,e.Name,e.X,e.Z,e.DestinationMapId??0,e.ArrivalPointId??0,e.ArrivalX??0,e.ArrivalZ??0,"NEW-worlddb-retained-portal-link-v1",e.SourceMapType,e.DestinationMapType??1));var travel=new NewConfiguredWorldTravel(catalog,portals,true);
  var factory=new NewOrdinaryCharacterWorldRootFactory(catalog,25,policy,registry,population.IdentitySha256,startup.NpcSource.IdentitySha256,startup);string root=Path.Combine(fresh,"directory"),key=Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();using var directory=NewOrdinaryCharacterDirectory.CreateFresh(root,factory,key);using var stop=new CancellationTokenSource();using var deadline=new CancellationTokenSource(TimeSpan.FromSeconds(90));var ct=deadline.Token;int port=Port();var host=NewOrdinaryCharacterLobbyHost.RunAsync(port,directory,catalog,population,travel,startup.NpcSource,stop.Token);
  TcpClient? socket=null;NetworkStream? stream=null;object? transport=null;int sent=0;NewCharacterLobbyRequest? lastSent=null;NewCharacterLobbyResult? lastReply=null;
  var wire=new NewNamedLobbyWireClient((owner,packet)=>{if(!ReferenceEquals(owner,transport)||stream is null)throw new InvalidOperationException("fixture_wrong_transport");sent++;lastSent=packet;FrameCodec.WriteJsonAsync(stream,NewOrdinaryCharacterLobbyProtocol.Request,packet,ct).GetAwaiter().GetResult();});
  async Task Connect(){socket=new(){NoDelay=true};await socket.ConnectAsync(IPAddress.Loopback,port,ct);stream=socket.GetStream();transport=new object();wire.Authenticate(transport,key);await ReadReply();}
  async Task ReadReply(){var packet=await FrameCodec.ReadAsync(stream!,ct)??throw new Exception("lobby closed");lastReply=NewOrdinaryCharacterLobbyProtocol.DecodeResult(packet.Payload);Check("actual wire adapter admits real exact response",packet.Opcode==NewOrdinaryCharacterLobbyProtocol.Result&&wire.Admit(transport!,packet.Payload));}
  try
  {
   await Connect();Check("actual adapter authenticated owned empty directory",wire.IsAuthenticated&&wire.State.Selector.Current!.Rows.Length==0);
   wire.State.ShowCreator();var create=wire.State.Creator.Current!;Check("actual creator grants legal Career2 named request",wire.State.Creator.CanCreate(create,2,"界面乙侠客"));wire.State.Creator.RequestCreate(create,2,"界面乙侠客");var pending=wire.State.PendingMutation!;Guid operation=pending.OperationId;Check("actual reducer records sent mutating request",pending.Sent&&operation!=Guid.Empty);
   // Drop the real transport without admitting the already-sent response.
   object oldTransport=transport!;wire.Disconnect(oldTransport);socket!.Dispose();stream=null;transport=null;Check("disconnect retains exact unknown create operation",wire.State.PendingMutation==pending&&pending.Unknown);
   while(!File.Exists(Path.Combine(root,"directory-0000000000000002.json"))){ct.ThrowIfCancellationRequested();await Task.Delay(20,ct);}
   await Connect();Check("reauth cannot invent completion for old unknown create",wire.State.PendingMutation==pending&&pending.Unknown&&lastSent!.RetireSelection is null&&lastReply!.RetiredSelection is null);
   Check("actual reducer issues same-operation outcome query",wire.State.RequestOutcome() is not null);await ReadReply();var b=wire.State.LastCreated!;Check("real committed receipt settles exact old unknown mutation",wire.State.PendingMutation is null&&b.Name=="界面乙侠客"&&b.Career==2&&wire.State.NeedsListing);
   Check("late old transport bytes cannot restore old request",!wire.Admit(oldTransport,"{}"u8.ToArray()));
   wire.State.RequestList();await ReadReply();wire.State.ShowCreator();create=wire.State.Creator.Current!;wire.State.Creator.RequestCreate(create,1,"界面甲侠客");await ReadReply();var a=wire.State.LastCreated!;Check("second actual creator obtains distinct Career1 root",a.Career==1&&a.Name=="界面甲侠客"&&a.CharacterId!=b.CharacterId);
   wire.State.RequestList();await ReadReply();wire.State.ShowSelector();var beforeLoss=wire.State.Selector.Current!;
   wire.State.Selector.RequestSelect(beforeLoss,b.SlotId);var lostSelect=wire.State.PendingMutation!;var oldSelectPacket=lastSent!;
   var dropped=await FrameCodec.ReadAsync(stream!,ct)??throw new Exception("missing real selected response");Check("real selected reply withheld from actual reducer",dropped.Opcode==NewOrdinaryCharacterLobbyProtocol.Result&&NewOrdinaryCharacterLobbyProtocol.DecodeResult(dropped.Payload).Selection!.Character.CharacterId==b.CharacterId&&wire.AwaitingGameplay is null&&!lostSelect.Settled);
   object lostLease=transport!;wire.Disconnect(lostLease);socket!.Dispose();stream=null;transport=null;Check("actual disconnect preserves exact old unknown Select",ReferenceEquals(wire.State.PendingMutation,lostSelect)&&lostSelect.Unknown);
   await Connect();var hint=lastSent!.RetireSelection;var proof=lastReply!.RetiredSelection;
   Check("actual new Auth sends exact old wire scope not local sequence guess",hint is not null&&hint.SessionId==oldSelectPacket.SessionId&&hint.SelectRequestId==oldSelectPacket.RequestId&&hint.DirectoryId==oldSelectPacket.DirectoryId&&hint.DirectoryRevision==oldSelectPacket.DirectoryRevision&&hint.SlotId==b.SlotId);
   Check("real retirement proof releases only exact old SelectUnknown",proof is not null&&proof.RetiredSessionId==hint!.SessionId&&proof.SelectRequestId==hint.SelectRequestId&&proof.AuthenticatedSessionId==lastReply.SessionId&&lostSelect.Settled&&wire.State.PendingMutation is null&&!wire.EnteredWorld);
   Check("late real old selected reply cannot recreate handoff on old or new transport",!wire.Admit(lostLease,dropped.Payload)&&!wire.Admit(transport!,dropped.Payload)&&wire.AwaitingGameplay is null&&wire.State.PendingMutation is null);
   wire.State.ShowSelector();var selection=wire.State.Selector.Current!;Check("actual selector presents two trusted rows",selection.Rows.Length==2&&wire.State.Selector.CanSelect(selection,b.SlotId));wire.State.Selector.RequestSelect(selection,b.SlotId);var selectedRequest=wire.State.PendingMutation!;await ReadReply();var handoff=wire.AwaitingGameplay!;
   Check("selected reply stays pending until real gameplay admission",handoff is not null&&!wire.EnteredWorld&&wire.State.PendingMutation==selectedRequest&&!selectedRequest.Settled);
   var normal=new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"ignored","ignored",catalog.IdentitySha256,"",startup.NpcSource.IdentitySha256,XinWuLin.NewQuest1201.PinnedPolicy.Load(File.ReadAllBytes(policy)).Sha256,NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistrySha256,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId,NewConfiguredManualLevelProtocol.Mode){DefaultGenericBindingIdentity=startup.Identity};
   Check("old transport cannot consume selected handoff",wire.ConsumeGameplayJoin(oldTransport,handoff!,normal) is null);
   var join=wire.ConsumeGameplayJoin(transport!,handoff!,normal)!;Check("actual adapter creates one empty-token exact-selection Join",join.AccessToken==""&&join.DirectorySelectionId==handoff!.SelectionId&&wire.ConsumeGameplayJoin(transport!,handoff!,normal) is null);
   await FrameCodec.WriteJsonAsync(stream!,NewConfiguredWorldContract.JoinRequest,join,ct);NewConfiguredWorldJoinResult? admitted=null;NewOrdinaryPlayerLifeState? life=null;bool full=false;
   while(life is null||!full)
   {
    var packet=await FrameCodec.ReadAsync(stream!,ct)??throw new Exception("gameplay closed");switch(packet.Opcode)
    {
     case NewConfiguredWorldContract.JoinResult:admitted=JsonSerializer.Deserialize<NewConfiguredWorldJoinResult>(packet.Payload,NewConfiguredWorldContract.Json)!;Check("actual server selected join agrees catalog policy and character",admitted.Accepted&&admitted.CatalogSha256==catalog.IdentitySha256&&admitted.NpcSourceSha256==startup.NpcSource.IdentitySha256&&admitted.QuestPolicySha256==normal.QuestPolicySha256&&admitted.DefaultGenericBindingIdentity==startup.Identity&&admitted.OrdinaryPlayerLifeCharacterId==b.CharacterId);break;
     case NewConfiguredWorldContract.Roster:var roster=JsonSerializer.Deserialize<NewConfiguredWorldRosterPage>(packet.Payload,NewConfiguredWorldContract.Json)!;await FrameCodec.WriteJsonAsync(stream!,NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(roster.MapEpoch,roster.Page),ct);break;
     case NewConfiguredOrdinaryPoseProtocol.State:var pose=JsonSerializer.Deserialize<NewOrdinaryMonsterPosePage>(packet.Payload,NewConfiguredWorldContract.Json)!;if(pose.Page==pose.Pages-1)full=true;break;
     case NewConfiguredOrdinaryPlayerLifeProtocol.State:life=JsonSerializer.Deserialize<NewOrdinaryPlayerLifeMessage>(packet.Payload,NewConfiguredWorldContract.Json)!.State;break;
    }
   }
   Check("actual gameplay lives in selected named character root",life.Scope.CharacterId==b.CharacterId&&life.Hp==100&&admitted!.Position!.ClientMapId==25);
   // This console does not pretend to be Main's complete normal capability admission.
   // Deliberately do not call ObserveAdmittedGameplayJoin with a partial surrogate.
   Check("Main admission gate remains closed in console evidence",!wire.EnteredWorld&&wire.State.PendingMutation==selectedRequest&&!selectedRequest.Settled);
   Check("two roots only despite real reply loss",Directory.GetDirectories(Path.Combine(root,"characters")).Length==2);
  }
  finally{if(transport is not null)wire.Disconnect(transport);socket?.Dispose();stop.Cancel();try{await host;}catch(OperationCanceledException){}}
  Console.WriteLine($"ACTUAL_SELECTION_RETIREMENT_CLIENT_WIRE {checks} PASS; actual source reducer and TCP, Main completion intentionally not claimed; sent={sent}");
 }
}
