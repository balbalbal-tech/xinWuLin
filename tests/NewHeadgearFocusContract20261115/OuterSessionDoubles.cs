using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
// Explicit outer session/UI/transport stand-ins. The included production partial
// supplies the actual read/reply handlers. This is not a real Main session.
public partial class BusinessMain
{
 private bool LegacyGameplayEnabled=true,_authenticated=true,_leaving=false;
 private uint _selected=1; private long _connectionGeneration=1,_authenticationGeneration=1;
 private string _adventureAccount="owner",_starterStoryView="";
 private ProbeGeneration? _cachedBusinessState=new(1);
 private object? _pendingStarterStory=null,_pendingAdventureMovement=null;
 private AdventureMovementState? _adventureMovement=null;
 private StarterStoryReply? _starterStoryReply=null;
 private readonly ProbeConnection _connection=new();private readonly ProbeUi _ui=new();
 private readonly Dictionary<string,ProbePending> _pending=[];
 private sealed record ProbeGeneration(int Generation);
 private sealed record ProbePending(ushort Opcode,long Connection,long Authentication,uint Character);
 private bool CanSendStarterStory(ushort opcode)=>throw new InvalidOperationException("UNREACHABLE_OTHER_CONTROLLER");
 private sealed class ProbeConnection
 {
  internal bool Connected=>true;
  internal Task SendAsync(ushort opcode,Versioned request)=>throw new InvalidOperationException("UNREACHABLE_NETWORK_SEND");
 }
 private sealed class ProbeUi
 {
  internal long CombatTestNavigationRevision=0;
  internal OrdinaryHeadgearFocusView? Shown;internal string Notice="";
  internal void SetStatus(string text,bool error){Notice=text;}
  internal void RetireHeadgearFocusUi(){}
  internal void ShowHeadgearFocus(OrdinaryHeadgearFocusView state,bool pending,Action read,Action change,string notice)
  {Shown=state;Notice=notice;} // never invokes callbacks or a game UI
 }
 internal bool ProbeRead(Packet packet,string id)
 {
  _headgearWire=new("owner",id,OrdinaryHeadgearFocusOp.Read,1,1,1,1,0,0);
  HandleHeadgearFocusState(packet);return _headgearView is not null&&_ui.Shown is not null;
 }
 internal OrdinaryHeadgearFocusCommand ProbePrepare(OrdinaryHeadgearFocusView state)
 {
  if(!_headgearAttempt.Prepare("owner",state,true))throw new Exception("probe_prepare");return _headgearAttempt.Command!;
 }
 internal bool ProbeReply(Packet packet,string id)
 {
  _headgearWire=new("owner",id,OrdinaryHeadgearFocusOp.Change,1,1,1,1,0,0);
  HandleHeadgearFocusReply(packet);return _headgearAttempt.Command is null;
 }
}
