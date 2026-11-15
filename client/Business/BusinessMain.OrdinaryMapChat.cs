using Godot;
using System.Text;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.Networking;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
 private OrdinaryMapChatScope? _ordinaryChatScope;
 private GameConnection? _ordinaryChatTransport;
 private long _ordinaryChatConnection,_ordinaryChatAuthentication,_ordinaryChatToken,_ordinaryChatSequence,_ordinaryChatInbound;
 private readonly Queue<string> _ordinaryChatHistory=[];
 private int _ordinaryChatBytes;
 private string _ordinaryChatNotice="";
 private sealed record MapChatPending(OrdinaryMapChatSend Request,GameConnection Transport,long Connection,long Authentication,long Token,ulong Sent,Pending Owner);
 private MapChatPending? _ordinaryChatPending;
 private bool _ordinaryChatWasReady;
 private void InitializeOrdinaryMapChat()
 {
  _ui.OrdinaryMapChatOpenRequested+=token=>
  {
   if(token!=_ordinaryChatToken||!OrdinaryMapChatAllowed()||_ui.ModalOpen)return;
   // Retire only unsent mouse gestures. Never cancel accepted casts or target selection.
   CancelOrdinaryTargetGesture();_rabbitPressedTarget=0;_rabbitTrainingClick.Cancel();
   _starterPressedNpc="";_starterNpcClick.Cancel();_adventureClick.Cancel();_stationClick.Cancel();_starterTrainingClick.Cancel();
   _ui.ShowOrdinaryMapChat(token);
  };
  _ui.OrdinaryMapChatClosed+=token=>{if(token!=_ordinaryChatToken)return;_ordinaryChatHistory.Clear();_ordinaryChatBytes=0;PublishOrdinaryMapChat();};
  _ui.OrdinaryMapChatSubmitRequested+=SubmitOrdinaryMapChat;
 }
 // Does not require combat lessons, a stopped actor or unchanged position revisions.
 private OrdinaryMapChatScope? CurrentOrdinaryMapChatScope()
 {
  if(!LegacyGameplayEnabled||MobileBootstrapEnabled||_combatTestMode||!OrdinaryCombatOwner||!_connection.Connected||
   TravelGeometrySuppressed||PathConnectionFaulted||_adventureMovement is not{} m||_travelState is not{Phase:"ready" or "disabled"} t||
   _cachedBusinessState is not{} a||a.Generation!=m.CharacterGeneration||!FactionTravelEnvelope.Matches(t,m)||t.Enabled&&!_adventure.ReadyFor(m,_authenticationGeneration,t.MapEpoch))return null;
  var scope=new OrdinaryMapChatScope(_selected,a.Generation,m.Session,m.GsMap,m.ClientMap,t.MapEpoch);
  return OrdinaryMapChatBoundary.ScopeValid(scope)?scope:null;
 }
 private bool OrdinaryMapChatAllowed()=>CurrentOrdinaryMapChatScope() is not null;
 private bool ChatPendingCurrent(MapChatPending p)=>ReferenceEquals(p.Transport,_connection)&&p.Connection==_connectionGeneration&&
  p.Authentication==_authenticationGeneration&&p.Token==_ordinaryChatToken&&p.Request.Scope==_ordinaryChatScope&&
  _authenticated&&_selected==p.Request.Scope.CharacterId&&
  (_cachedBusinessState is null||_cachedBusinessState.CharacterId==p.Request.Scope.CharacterId&&_cachedBusinessState.Generation==p.Request.Scope.CharacterGeneration)&&
  (_adventureMovement is null||_adventureMovement.CharacterId==p.Request.Scope.CharacterId&&_adventureMovement.CharacterGeneration==p.Request.Scope.CharacterGeneration&&
   _adventureMovement.Session==p.Request.Scope.MovementSession&&_adventureMovement.GsMap==p.Request.Scope.GsMap&&_adventureMovement.ClientMap==p.Request.Scope.ClientMap)&&
  (_travelState is null||_travelState.CharacterId!=p.Request.Scope.CharacterId||_travelState.MovementSession!=p.Request.Scope.MovementSession||_travelState.MapEpoch==p.Request.Scope.MapEpoch);
 private bool ChatGenericCurrent(MapChatPending p)=>_pending.TryGetValue(p.Request.RequestId,out var owner)&&ReferenceEquals(owner,p.Owner)&&
  Match(p.Request.RequestId,OrdinaryMapChatOp.Send,out var tracked)&&ReferenceEquals(tracked,p.Owner);
 private void RetireOrdinaryMapChat()
 {
  if(_ordinaryChatPending is{} p&&ChatGenericCurrent(p))_pending.Remove(p.Request.RequestId);
  _ordinaryChatPending=null;_ordinaryChatScope=null;_ordinaryChatTransport=null;
  _ordinaryChatSequence=_ordinaryChatInbound=0;_ordinaryChatHistory.Clear();_ordinaryChatBytes=0;_ordinaryChatNotice="";_ordinaryChatWasReady=false;
  ++_ordinaryChatToken;_ui?.ResetOrdinaryMapChat();
 }
 private bool ProcessOrdinaryMapChat()
 {
  var transport=_connection;long connection=_connectionGeneration,authentication=_authenticationGeneration;uint character=_selected;
  ProcessOrdinaryMapChatCore();
  return ReferenceEquals(transport,_connection)&&connection==_connectionGeneration&&authentication==_authenticationGeneration&&character==_selected;
 }
 private void ProcessOrdinaryMapChatCore()
 {
  // Missing/temporarily loading state is not proof of a new scope. Preserve counters and in-flight intent.
  if(_ordinaryChatScope is{} old)
  {
   bool different=!ReferenceEquals(_ordinaryChatTransport,_connection)||_ordinaryChatConnection!=_connectionGeneration||_ordinaryChatAuthentication!=_authenticationGeneration||
    !_authenticated||!_connection.Connected||_selected!=old.CharacterId||
    _cachedBusinessState is{} a&&(a.CharacterId!=old.CharacterId||a.Generation!=old.CharacterGeneration)||
    _adventureMovement is{} m&&(m.CharacterId!=old.CharacterId||m.CharacterGeneration!=old.CharacterGeneration||m.Session!=old.MovementSession||m.GsMap!=old.GsMap||m.ClientMap!=old.ClientMap)||
    _travelState is{} t&&t.CharacterId==old.CharacterId&&t.Generation==old.CharacterGeneration&&t.MovementSession==old.MovementSession&&t.MapEpoch!=old.MapEpoch;
   if(different){RetireOrdinaryMapChat();return;}
  }
  var scope=CurrentOrdinaryMapChatScope();
  if(scope is not null&&_ordinaryChatScope is null)
  {_ordinaryChatScope=scope;_ordinaryChatTransport=_connection;_ordinaryChatConnection=_connectionGeneration;_ordinaryChatAuthentication=_authenticationGeneration;++_ordinaryChatToken;PublishOrdinaryMapChat();return;}
  if(_ordinaryChatPending is{} p&&Time.GetTicksMsec()>=p.Sent&&Time.GetTicksMsec()-p.Sent>=10000)
  {FinishOrdinaryMapChat(p,"发送结果未确认，不会自动重发。再次发送是新的消息。");return;}
  bool ready=scope is not null&&scope==_ordinaryChatScope;
  if(ready!=_ordinaryChatWasReady)PublishOrdinaryMapChat();
 }
 private void PublishOrdinaryMapChat()
 {
  if(_ordinaryChatScope is null)return;
  bool ready=CurrentOrdinaryMapChatScope()==_ordinaryChatScope;_ordinaryChatWasReady=ready;
  _ui.BindOrdinaryMapChat(_ordinaryChatToken,ready,_ordinaryChatPending is not null,string.Join("\n",_ordinaryChatHistory),_ordinaryChatNotice);
 }
 private void SubmitOrdinaryMapChat(long token,string text)
 {
  if(token!=_ordinaryChatToken||_ordinaryChatPending is not null||_ordinaryChatScope is not{} scope||CurrentOrdinaryMapChatScope()!=scope)return;
  if(!OrdinaryMapChatBoundary.TextValid(text)){_ordinaryChatNotice="请输入1–160个有效字符的单行纯文本";PublishOrdinaryMapChat();return;}
  if(_pending.Count>=32||_ordinaryChatSequence==long.MaxValue){_ordinaryChatNotice="当前不能发送；未自动重试";PublishOrdinaryMapChat();return;}
  var request=new OrdinaryMapChatSend{RequestId=Guid.NewGuid().ToString("N"),Scope=scope,ClientSequence=++_ordinaryChatSequence,Text=text};
  if(FrameCodec.EncodeJson(OrdinaryMapChatOp.Send,request).Length-4>OrdinaryMapChatBoundary.RequestBytes){_ordinaryChatNotice="编码后的消息过长，未发送";PublishOrdinaryMapChat();return;}
  var owner=new Pending(OrdinaryMapChatOp.Send,_connectionGeneration,_authenticationGeneration,scope.CharacterId);
  var p=new MapChatPending(request,_connection,_connectionGeneration,_authenticationGeneration,token,Time.GetTicksMsec(),owner);
  _ordinaryChatPending=p;_pending.Add(request.RequestId,owner);
  _ordinaryChatNotice="等待服务器接纳（不保证所有人已显示）";PublishOrdinaryMapChat();
  if(!ReferenceEquals(p,_ordinaryChatPending))return;
  if(!ChatPendingCurrent(p)||CurrentOrdinaryMapChatScope()!=scope||!ChatGenericCurrent(p))
  {FinishOrdinaryMapChat(p,"会话在提交期间改变，消息未发送");return;}
  _=ObserveOrdinaryMapChatWrite(p.Transport.SendAsync(OrdinaryMapChatOp.Send,request));
  // Clear only this submitted draft. No optimistic successful history entry.
  if(ReferenceEquals(p,_ordinaryChatPending)&&ChatPendingCurrent(p))_ui.ClearOrdinaryMapChatDraft(token);
 }
 private static async System.Threading.Tasks.Task ObserveOrdinaryMapChatWrite(System.Threading.Tasks.Task write)
 {
  // Observe transport faults without touching Godot off-thread or treating a completed write as delivery.
  // The exact pending ACK/timeout path remains authoritative; no automatic retry.
  try{await write.ConfigureAwait(false);}catch(Exception){ }
 }
 private void FinishOrdinaryMapChat(MapChatPending p,string notice)
 {
  if(!ReferenceEquals(p,_ordinaryChatPending))return;
  _ordinaryChatPending=null;
  if(ChatGenericCurrent(p))_pending.Remove(p.Request.RequestId);
  if(!ChatPendingCurrent(p))return;
  _ordinaryChatNotice=notice;PublishOrdinaryMapChat();
 }
 private bool HandleOrdinaryMapChat(Packet packet)
 {
  if(packet.Opcode==Op.Result)
  {
   if(_ordinaryChatPending is{} p&&ChatPendingCurrent(p)&&TryDecodeWantedLifecycleAction(packet,out var result)&&!result.Success&&
    result.RequestId==p.Request.RequestId&&result.RequestOpcode==OrdinaryMapChatOp.Send&&ChatGenericCurrent(p))
   {
    // Preserve generic registration for the existing authentication-loss handler.
    // Returning to later dispatch is unsafe while travel geometry suppresses packets.
    if(result.Error is "authentication_required" or "session_expired_or_revoked"){HandleAction(result);return true;}
    FinishOrdinaryMapChat(p,"未获服务器接纳："+result.Error);return true;
   }
   return false;
  }
  if(packet.Opcode is not(OrdinaryMapChatOp.Reply or OrdinaryMapChatOp.Line))return false;
  try
  {
   if(packet.Payload.Length>OrdinaryMapChatBoundary.LineBytes)return true;
   using var document=JsonDocument.Parse(packet.Payload);var root=document.RootElement;
   string scopeKey=packet.Opcode==OrdinaryMapChatOp.Reply?"scope":"recipientScope";
   if(!root.TryGetProperty(scopeKey,out var scopeJson)||!AdventureEnvelope.Object(scopeJson,"characterId","characterGeneration","movementSession","gsMap","clientMap","mapEpoch"))return true;
   if(packet.Opcode==OrdinaryMapChatOp.Reply)
   {
    if(!AdventureEnvelope.Object(root,"version","requestId","scope","clientSequence","accepted","code","messageSequence"))return true;
    var reply=packet.Json<OrdinaryMapChatReply>();
    if(reply.Version!=1||!OrdinaryMapChatBoundary.ScopeValid(reply.Scope)||reply.Code is not{Length:<=256}||reply.Accepted!=(reply.MessageSequence>0)||reply.MessageSequence<0||
     _ordinaryChatPending is not{} p||!ChatPendingCurrent(p)||reply.RequestId!=p.Request.RequestId||reply.ClientSequence!=p.Request.ClientSequence||reply.Scope!=p.Request.Scope||
     !ChatGenericCurrent(p))return true;
    FinishOrdinaryMapChat(p,reply.Accepted?"服务器已接纳；不保证所有收件人已显示":"未获接纳："+reply.Code);return true;
   }
   if(!AdventureEnvelope.Object(root,"version","requestId","recipientScope","messageSequence","unixMs","senderCharacterId","senderGeneration","senderName","text"))return true;
   var line=packet.Json<OrdinaryMapChatLine>();
   if(line.Version!=1||line.RequestId!=""||!OrdinaryMapChatBoundary.ScopeValid(line.RecipientScope)||line.RecipientScope!=_ordinaryChatScope||
    !ReferenceEquals(_ordinaryChatTransport,_connection)||_ordinaryChatConnection!=_connectionGeneration||_ordinaryChatAuthentication!=_authenticationGeneration||
    CurrentOrdinaryMapChatScope()!=line.RecipientScope||line.MessageSequence<=_ordinaryChatInbound||line.UnixMs<=0||line.SenderCharacterId==0||line.SenderGeneration<1||
    !OrdinaryMapChatBoundary.TextValid(line.Text)||!OrdinaryMapChatBoundary.TextValid(line.SenderName))return true;
   _ordinaryChatInbound=line.MessageSequence;
   string row=$"{line.SenderName}：{line.Text}";int bytes=Encoding.UTF8.GetByteCount(row)+1;
   _ordinaryChatHistory.Enqueue(row);_ordinaryChatBytes+=bytes;
   while(_ordinaryChatHistory.Count>OrdinaryMapChatBoundary.HistoryLines||_ordinaryChatBytes>OrdinaryMapChatBoundary.HistoryBytes)_ordinaryChatBytes-=Encoding.UTF8.GetByteCount(_ordinaryChatHistory.Dequeue())+1;
   PublishOrdinaryMapChat();return true;
  }
  catch(Exception error)when(error is JsonException or InvalidOperationException or FormatException or OverflowException){return true;}
 }
 // Main _Input must return before gameplay gesture observation, without marking handled: GUI/IME still receives input.
 private bool OrdinaryMapChatCapturesInput()=>_ui.OrdinaryMapChatOpen;
 // Main _UnhandledInput calls this before all gameplay hotkeys. GUI already had its editing opportunity.
 private bool OrdinaryMapChatUnhandledInput(InputEvent input)
 {
  if(!_ui.OrdinaryMapChatOpen)return false;
  GetViewport().SetInputAsHandled();
  if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape})_ui.CloseOrdinaryMapChat();
  return true;
 }
}
