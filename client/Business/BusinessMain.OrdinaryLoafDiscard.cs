using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
// NEW integration candidate: Main and reciprocal item-write gates are included; not yet released.
public partial class BusinessMain
{
 private sealed record LoafIntent(string Account,uint Character,int Generation,string Id,OrdinaryLoafDiscardIntent Wire);
 private sealed class LoafPending
 {
  public required string Account; public required string Id; public required ushort Op; public required Versioned Request;
  public required uint Character; public required int Generation; public required string Session; public required int Map;
  public required long Epoch,Connection,Authentication; public required GameConnection Transport;
  public required Pending Registration; public required ulong At; public LoafIntent? Intent;
  public long ViewTicket; public bool Sent;
 }
 private OrdinaryLoafDiscardState? _loafState;
 private LoafPending? _loafPending;
 private LoafIntent? _loafUnknown;
 private long _loafEpoch,_loafViewTicket;
 private bool _loafShownFresh;
 private sealed record LoafViewScope(string Account,uint Character,int Generation,GameConnection Transport,long Connection,long Authentication,string Session,int Map);
 private LoafViewScope? _loafViewScope;
 private bool LoafViewScopeCurrent(LoafViewScope s)=>s.Account==_adventureAccount&&s.Character==_selected&&s.Generation==_cachedBusinessState?.Generation&&ReferenceEquals(s.Transport,_connection)&&s.Connection==_connectionGeneration&&s.Authentication==_authenticationGeneration&&s.Session==_adventureMovement?.Session&&s.Map==_adventureMovement?.GsMap;
 private bool LoafOwner=>LegacyGameplayEnabled&&_inAdventure&&!_combatTestMode&&_authenticated&&!_leaving&&_selected!=0&&_cachedBusinessState is{Generation:>0,Adventure:not null}&&_cachedBusinessState.CharacterId==_selected&&_ui.Page=="adventure"&&AdventureWorldScopeReady&&_adventureMovement is {GsMap:100 or 204};
 private bool LoafReadReady=>LoafOwner&&_connection.Connected&&_loafPending is null;
 private bool LoafReady=>LoafReadReady&&AdventureGameplayReady&&!OrdinaryCombatDeathBlocked&&_pendingAdventureMovement is null&&_adventureMovement is{Saved:true,Moving:false};
 private bool LoafUnknownHere=>_loafUnknown is{} u&&u.Account==_adventureAccount&&u.Character==_selected&&u.Generation==_cachedBusinessState?.Generation;
 private static bool LoafItemWriteOpcode(ushort op)=>op is NoviceHuntingOp.Pickup or StarterStoryOp.Accept or StarterStoryOp.Finish or StarterStoryOp.Equip or StarterStoryOp.Unequip or StarterStoryOp.UseHeadgear or OrdinaryBandageUseOp.Use or OrdinaryBandagePocketDiscardOp.Discard or OrdinaryStorageOp.Transfer or OrdinaryBandageDiscardOp.Discard or OrdinaryBagMoveOp.Move or OrdinaryBagEmptyMoveOp.Move or OrdinaryCraftingOp.Start or OrdinaryCraftingOp.Cancel or OrdinaryRestOp.Start or OrdinaryRestOp.Cancel or OrdinaryHeadgearFocusOp.Change;
 private bool LoafBlocksItemOpcode(ushort op)=>OrdinaryLoafDiscardBlocksWrites&&LoafItemWriteOpcode(op);
 private bool OrdinaryLoafDiscardBlocksWrites=>_loafPending is{Op:OrdinaryLoafDiscardOp.Discard or OrdinaryLoafDiscardOp.Check}||_loafUnknown is not null;
 // Existing item families. Reciprocal gates in their send methods are a prerequisite to registration.
 private bool LoafForeignWrite=>_pending.Values.Any(p=>LoafItemWriteOpcode(p.Opcode))||_bandagePending is not null||_bandageUnknown is not null||PocketDiscardBlocksWrites||_pendingOrdinaryStorage is not null||BandageDiscardUnresolved||BagMoveUnresolved||BagEmptyMoveUnresolved||_pendingOrdinaryCrafting is not null||_restMutation.Blocked||_ordinaryCraftingState?.Pending is not null||_pendingStarterStory is not null||_pendingStarterTraining is not null||_pendingNoviceHunting is not null||_pendingOrdinaryGrowth is not null||_headgearWire is not null||_headgearAttempt.Command is not null;
 private bool LoafFresh=>LoafReady&&_loafState is{Saved:true} s&&s.CharacterId==_selected&&s.Generation==_cachedBusinessState?.Generation&&s.ActorRevision==_cachedBusinessState.Revision&&s.PlayerRevision==_adventureMovement!.PositionRevision&&s.PositionRevision==_adventureMovement.PositionRevision&&s.MovementSession==_adventureMovement.Session&&s.GsMap==_adventureMovement.GsMap;
 private bool OrdinaryLoafRecoveryInput(InputEvent input)
 {
  if(!LoafUnknownHere||!LoafOwner||_ui.TextFocused||input is not InputEventKey{Pressed:true,Echo:false,Keycode:Key.F4,CtrlPressed:false,AltPressed:false,MetaPressed:false,ShiftPressed:false})return false;
  if(_ui.OrdinaryLoafDiscardOpen)return true;
  if(!_ui.OrdinaryLoafRecoveryCanOpen||OrdinaryMapChatCapturesInput())
  {_ui.SetStatus("请先关闭当前窗口，再按 F4 核对原窝头丢弃请求；不会自动发送。",true);return true;}
  ShowLoaf("F4 仅重开面板；请明确点击核对原请求，不会自动重发丢弃。");
  return true;
 }
 private void InitializeOrdinaryLoafDiscard()
 {
  _ui.StarterLoafDiscardReadRequested+=ReadLoafFromInventory;
  _ui.StarterLoafDiscardPanelRequested+=ReadLoafPanelFromInventory;
  _ui.OrdinaryLoafDiscardOpenRequested+=OpenOrdinaryLoafDiscard;
  _ui.OrdinaryLoafDiscardRefreshRequested+=s=>{if(ReferenceEquals(s,_loafState))OpenOrdinaryLoafDiscard();};
  _ui.OrdinaryLoafDiscardRequested+=DiscardOrdinaryLoaf;
  _ui.OrdinaryLoafDiscardCheckRequested+=()=>
  {
   if(!LoafUnknownHere||_loafUnknown is not{} u)return;
   SendLoaf(OrdinaryLoafDiscardOp.Check,new OrdinaryLoafDiscardCheckRequest{RequestId=Guid.NewGuid().ToString("N"),OriginalRequestId=u.Id,Intent=u.Wire},u);
  };
 }
 private void ShowLoaf(string notice)
 {
  if(!LoafOwner||_cachedBusinessState is not{} a||_adventureMovement is not{} m)return;
  _loafViewScope=new(_adventureAccount,_selected,a.Generation,_connection,_connectionGeneration,_authenticationGeneration,m.Session,m.GsMap);
  var epoch=_loafEpoch;var transport=_connection;var auth=_authenticationGeneration;
  _ui.BindOrdinaryLoafDiscardScope(_selected,a.Generation,m.Session,m.GsMap);
  if(epoch!=_loafEpoch||!ReferenceEquals(transport,_connection)||auth!=_authenticationGeneration||!ReferenceEquals(a,_cachedBusinessState)||!ReferenceEquals(m,_adventureMovement))return;
  _loafShownFresh=LoafFresh&&!LoafForeignWrite;
  _ui.ShowOrdinaryLoafDiscard(_loafState,_loafPending is not null,_loafShownFresh,LoafUnknownHere,notice);
  if(epoch==_loafEpoch&&ReferenceEquals(transport,_connection))_loafViewTicket=_ui.OrdinaryLoafDiscardViewTicket;
 }
 private void OpenOrdinaryLoafDiscard()
 {
  if(_loafUnknown is not null){ShowLoaf(LoafUnknownHere?"结果未知：只能核对原请求。关闭后可按 F4 重开。":"另一角色有未确认丢弃，请返回原角色核对。");return;}
  if(!LoafReadReady||LoafForeignWrite){ShowLoaf("请停止行走并核实原物品操作；未发送。");return;}
  SendLoaf(OrdinaryLoafDiscardOp.Read,new OrdinaryLoafDiscardReadRequest{RequestId=Guid.NewGuid().ToString("N"),Generation=_cachedBusinessState!.Generation,MovementSession=_adventureMovement!.Session},null);
 }
 private void DiscardOrdinaryLoaf(OrdinaryLoafDiscardState s,OrdinaryLoafDiscardItem item)
 {
  if(_loafUnknown is not null||LoafForeignWrite||!LoafFresh||!ReferenceEquals(s,_loafState)||!s.CanDiscard||!s.Items.Any(i=>ReferenceEquals(i,item))){ShowLoaf("状态变化，请显式重新读取；未丢弃。");return;}
  var command=new OrdinaryLoafDiscardCommand(s.Generation,s.PlayerRevision,s.ActorRevision,s.DiscardRevision,item.InstanceId,item.Generation,item.BagCell);
  var intent=new OrdinaryLoafDiscardIntent{Command=command,AdmissionToken=s.AdmissionToken,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision,GsMap=s.GsMap};
  if(!OrdinaryLoafDiscardEnvelope.IntentValid(intent))return;
  var q=new OrdinaryLoafDiscardRequest{RequestId=Guid.NewGuid().ToString("N"),Intent=intent};
  SendLoaf(OrdinaryLoafDiscardOp.Discard,q,new(_adventureAccount,_selected,s.Generation,q.RequestId,intent));
 }
 private bool LoafCurrent(LoafPending p)=>p.Account==_adventureAccount&&ReferenceEquals(p.Transport,_connection)&&p.Connection==_connectionGeneration&&p.Authentication==_authenticationGeneration&&p.Epoch==_loafEpoch&&p.Character==_selected&&p.Generation==_cachedBusinessState?.Generation&&p.Session==_adventureMovement?.Session&&p.Map==_adventureMovement?.GsMap;
 private bool LoafRegistered(LoafPending p)=>_pending.TryGetValue(p.Id,out var r)&&ReferenceEquals(r,p.Registration);
 private void RemoveLoafRegistration(LoafPending p){if(LoafRegistered(p))_pending.Remove(p.Id);}
 private void SendLoaf(ushort op,Versioned request,LoafIntent? intent)
 {
  if(!(op==OrdinaryLoafDiscardOp.Discard?LoafReady:LoafReadReady)||_pending.Count>=32||op!=OrdinaryLoafDiscardOp.Check&&(_loafUnknown is not null||LoafForeignWrite)){ShowLoaf("当前不能发送；不会自动重试。");return;}
  var actor=_cachedBusinessState!;var movement=_adventureMovement!;var state=_loafState;
  var registration=new Pending(op,_connectionGeneration,_authenticationGeneration,_selected);
  var p=new LoafPending{Account=_adventureAccount,Id=request.RequestId,Op=op,Request=request,Intent=intent,Character=_selected,Generation=actor.Generation,Session=movement.Session,Map=movement.GsMap,Epoch=_loafEpoch,Transport=_connection,Connection=_connectionGeneration,Authentication=_authenticationGeneration,Registration=registration,At=Time.GetTicksMsec()};
  if(FrameCodec.EncodeJson(op,request).Length-4>OrdinaryLoafDiscardContract.RequestBytes)return;
  _loafPending=p;_pending.Add(p.Id,registration);ShowLoaf(op==OrdinaryLoafDiscardOp.Check?"核对原请求，不重发丢弃。":"等待服务端确认。");
  p.ViewTicket=_ui.OrdinaryLoafDiscardViewTicket;
  if(!ReferenceEquals(p,_loafPending)||!p.Transport.Connected||!LoafCurrent(p)||!LoafRegistered(p)||!ReferenceEquals(actor,_cachedBusinessState)||!ReferenceEquals(movement,_adventureMovement)||op==OrdinaryLoafDiscardOp.Discard&&(_pendingAdventureMovement is not null||!ReferenceEquals(state,_loafState)||LoafForeignWrite))
  {RemoveLoafRegistration(p);if(ReferenceEquals(p,_loafPending)){_loafPending=null;if(LoafCurrent(p)&&_ui.OrdinaryLoafDiscardViewCurrent(p.ViewTicket))ShowLoaf("确认期间状态改变，未发送。");}return;}
  p.Sent=true;_=ObserveLoafSend(p.Transport.SendAsync(op,request));
 }
 private static async System.Threading.Tasks.Task ObserveLoafSend(System.Threading.Tasks.Task task){try{await task.ConfigureAwait(false);}catch(Exception){/* pending owns unknown; no off-thread UI or retry */}}
 private bool HandleOrdinaryLoafDiscard(Packet packet)
 {
  if(_loafPending is{} failed&&LoafCurrent(failed)&&LoafRegistered(failed)&&packet.Opcode==Op.Result&&TryDecodeWantedLifecycleAction(packet,out var failure)&&!failure.Success&&failure.RequestId==failed.Id&&failure.RequestOpcode==failed.Op)
  {
   if(failure.Error is "authentication_required" or "session_expired_or_revoked"){HandleAction(failure);return true;}
   if(failed.Op==OrdinaryLoafDiscardOp.Read){RemoveLoafRegistration(failed);_loafPending=null;_loafState=null;if(_ui.OrdinaryLoafDiscardViewCurrent(failed.ViewTicket))ShowLoaf(failure.Error);}
   else UnknownLoaf(failed);
   return true;
  }
  if(packet.Opcode!=OrdinaryLoafDiscardOp.Reply)return false;
  if(_loafPending is not{} p||!LoafCurrent(p)||!LoafRegistered(p)||!OrdinaryLoafDiscardEnvelope.TryRead(packet,out var r)||r.RequestId!=p.Id||r.RequestOpcode!=p.Op)return true;
  if(r.State is{} s&&(s.CharacterId!=p.Character||s.Generation!=p.Generation||s.MovementSession!=p.Session||s.GsMap!=p.Map))return true;
  if(r.State is{} next&&_loafState is{} old&&(next.PlayerRevision<old.PlayerRevision||next.ActorRevision<old.ActorRevision||next.DiscardRevision<old.DiscardRevision))return true;
  if(r.Outcome is "committed" or "not_committed")
  {if(p.Intent is not{} intent||r.Acknowledgement is not{} ack||ack.OriginalRequestId!=intent.Id||ack.Intent!=intent.Wire)return true;}
  if(r.Outcome=="unknown"||p.Op!=OrdinaryLoafDiscardOp.Read&&!r.Saved||p.Op==OrdinaryLoafDiscardOp.Discard&&r.Outcome=="rejected"){UnknownLoaf(p);return true;}
  bool visible=_ui.OrdinaryLoafDiscardViewCurrent(p.ViewTicket);
  RemoveLoafRegistration(p);_loafPending=null;_loafState=r.State;
  if(p.Op==OrdinaryLoafDiscardOp.Check&&r.Outcome is "committed" or "not_committed")_loafUnknown=null;
  if(visible)ShowLoaf(r.Outcome=="committed"?"原请求已确认永久丢弃，零返还。":r.Outcome=="not_committed"?"原请求未执行；请重新读取后明确选择。":r.Code);
  return true;
 }
 private void UnknownLoaf(LoafPending p)
 {
  if(!ReferenceEquals(p,_loafPending))return;
  RemoveLoafRegistration(p);_loafPending=null;
  if(p.Sent&&p.Intent is not null)_loafUnknown=p.Intent;
  if(LoafCurrent(p)&&_ui.OrdinaryLoafDiscardViewCurrent(p.ViewTicket))ShowLoaf("结果未确认；不会自动重发。手动重连后按 F4 重开核对。");
  if(p.Sent&&p.Intent is not null&&LoafCurrent(p))RetireUnknownLegacyMove(p.Transport,p.Connection,p.Authentication,message:"窝头丢弃结果未确认。请手动重连后按 F4 重开面板，明确核对原请求。");
 }
 private void RetireOrdinaryLoafDiscard()
 {
  if(_loafPending is{} p){RemoveLoafRegistration(p);if(p.Sent&&p.Intent is not null)_loafUnknown=p.Intent;}
  _loafPending=null;_loafState=null;_loafViewScope=null;++_loafEpoch;_ui?.ResetOrdinaryLoafDiscard();
 }
 private bool ProcessOrdinaryLoafDiscard()
 {
  var transport=_connection;var conn=_connectionGeneration;var auth=_authenticationGeneration;var epoch=_loafEpoch;
  if(_loafViewScope is{} view&&!LoafViewScopeCurrent(view)){RetireOrdinaryLoafDiscard();return false;}
  if(_loafPending is{} p){if(!LoafCurrent(p)){RetireOrdinaryLoafDiscard();return false;}var now=Time.GetTicksMsec();if(now>=p.At&&now-p.At>=10000)UnknownLoaf(p);}
  if(_loafPending is null&&_ui.OrdinaryLoafDiscardViewCurrent(_loafViewTicket)&&_loafShownFresh!=(LoafFresh&&!LoafForeignWrite))ShowLoaf("状态已变化，请显式读取；未自动丢弃。");
  return ReferenceEquals(transport,_connection)&&conn==_connectionGeneration&&auth==_authenticationGeneration&&epoch==_loafEpoch;
 }
}
