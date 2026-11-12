using Jianxia2.Shared.ConfiguredWorld;
// Boundary doubles only. No copied State, codec, parser, menu-match or request algorithm.
namespace Godot { public class CanvasLayer {public void AddChild(object child){}} }
namespace Jianxia2.Client.Networking
{
 public sealed class GameConnection
 {
  public enum BinaryWriteOutcome { SocketWriteCompleted }
  public sealed record Lease(bool CanDrain,int Generation);
  public bool Connected=true;public int Generation=1;public readonly List<Jianxia2.Shared.Packet> Sent=[];
  public Lease CaptureReceiveLease()=>new(Connected,Generation);
  public bool IsReceiveGeneration(int value)=>value==Generation;
  public Task SendPacketObservedAsync(Jianxia2.Shared.Packet packet,CancellationToken cancellation,Action<BinaryWriteOutcome> observed)
  {Sent.Add(packet);observed(BinaryWriteOutcome.SocketWriteCompleted);return Task.CompletedTask;}
 }
}
namespace Jianxia2.Client.UI
{
 public sealed class NewDefault1267View
 {
  public string Name="";public int RefreshCount;public Action<string>? Action;public Action? Close;
  public void Configure(Jianxia2.Client.Business.NewDefault1267ClientState state,Action<string> action,Action close){Action=action;Close=close;}
  public void Refresh(){RefreshCount++;}
 }
}
namespace Jianxia2.Client.Business
{
 using Jianxia2.Client.Networking;
 public sealed record NewKillTaskInboundLease(GameConnection Transport,int LocalGeneration,int ReceiveGeneration);
 public static class NewConfiguredWorldClientInputs {public static bool IsRecoverable(Exception e)=>e is IOException or InvalidOperationException;}
 public sealed class NewNamedLobbyHandoff {public NewCharacterDirectoryRow Character=null!;}
 public partial class NewConfiguredWorldMain
 {
  // External Main state/owner/UI collaborators are fixture-seeded. They do not grant server selection.
  internal NewConfiguredWorldClientOptions? options;
  internal string catalogHash=new string('9',64); // Fixed fixture catalog, not a loaded production catalog.
  internal bool LobbyCurrent=true,gracefulExitStarted,exiting=false,ready=true,combatJoined=true,travelSent=false;
  internal long mountedEpoch=1;internal object? commandRevision=null,queuedMove=null,pendingPortal;
  internal long guideServerGeneration=2;internal int generation=1;
  internal GameConnection connection=new();internal NewConfiguredWorldPosition? position;
  internal NewCharacterDirectoryRow? lobbyAdmittedCharacter;
  internal NewNamedLobbyHandoff? lobbyJoining;
  internal sealed class Lobby {public bool EnteredWorld=true;public NewConfiguredWorldJoinRequest? Captured;
   public NewConfiguredWorldJoinRequest? ConsumeGameplayJoin(object lease,NewNamedLobbyHandoff handoff,NewConfiguredWorldJoinRequest request){Captured=request;return request;}}
  internal Lobby? lobbyWire=new();
  internal sealed record LifeScope(string CharacterId,long ConnectionGeneration);
  internal sealed record LifeState(LifeScope Scope);
  internal sealed class Life {public bool WorldAdmitted=true,CanAct=true;public LifeState? State;}
  internal bool OrdinaryLifeWorldCurrent=true;internal Life ordinaryLife=new();
  internal sealed class Manual {public string? AuthenticatedCharacterId;public NewManualLevelState? DisplayState;public int RefreshRequests;public void RequestRefresh(){RefreshRequests++;}}
  internal Manual manualLevel=new();
  internal readonly List<NewConfiguredEntityState> roster=[];
  internal NewConfiguredNpcSourceCatalog? npcSource=null;
  internal NewConfiguredNpcReadClientState npcClient=new();
  internal sealed class Map {public void Close(){}}
  internal Map worldMap=new();
  internal sealed class Label {public string Text="";}
  internal Label status=new();
  internal object? lobbyLease=new();internal GameConnection? lobbyTransport;internal int lobbyGeneration=1,lobbyReceiveGeneration=1;
  internal readonly Dictionary<long,long> lobbyFlights=[];internal readonly TimeProvider combatClock=TimeProvider.System;
  private bool AnyCombat=>true;private string ExpectedCombatMode=>NewConfiguredAll31CombatProtocol.Mode;private string ExpectedCombatRegistry=>NewConfiguredAll31CombatProtocol.RegistrySha256;
  private string? RequestedObservedPreparedStrikeMode=>null;private string? RequestedRecordedQuestLogMode=>null;private string? RequestedOrdinaryWarningMode=>null;
  private string? BeginOrdinaryMotionRequest()=>null;private string DefaultGenericOwnedIdentity=>new string('c',64);
  private bool SourceTalkFamilyEnabled=>false;private bool PlayerHealthTransferRequested=>false;private string ExpectedPlayerHealthMode=>"unused";
  private sealed class IdentityValue {public string Identity="unused";public IdentityValue Composite=>this;}
  private IdentityValue? killTaskInput=null,talkFamilyBinding=null,genericTalkBinding=null,fieldAiV4Bundle=null,fieldAiV3Policy=null,fieldAiV2Policy=null;
  private Task SendLobbyObserved(GameConnection transport,int local,int receive,object lease,ushort opcode,byte[] bytes)
  {transport.Sent.Add(new(opcode,bytes));return Task.CompletedTask;}
  private bool OrdinaryPlayerLifeAllowsAction=true,inventoryNegotiated=true;private sealed class All31 {public bool HasPublished=true;}private All31 all31Client=new();
  internal int OtherPackets;internal string? Fault;
  private void ReceiveLobbyOrOther(NewKillTaskInboundLease lease,Jianxia2.Shared.Packet packet){OtherPackets++;}
  private void CancelClickAttack(){}private void CancelNpcApproach(){}private void ClearBasicAttackSelection(){}
  private void CloseNpc(){CloseDefault1267();npcClient.Cancel();}
  private bool RejectGracefulBusinessEntry(){if(!gracefulExitStarted)return false;Fault="business_request_after_graceful_fence";return true;}
  private void RecordGracefulApplicationFault(string reason){Fault??=reason;}
  // Async tracking/transport fence is a double, not a test of production graceful transport.
  private async Task GuardBusinessSend(Func<Task> send){if(RejectGracefulBusinessEntry())throw new IOException("closing");await send();}
 }
}

namespace Jianxia2.Client.Business.Inventory {public sealed record NewInventoryClientOwner(object Transport,int LocalGeneration,int ReceiveGeneration,NewInventoryReadRequestOwner Source);}
