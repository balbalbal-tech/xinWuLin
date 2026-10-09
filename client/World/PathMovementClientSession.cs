using System.Numerics;
using Jianxia2.Shared;
namespace Jianxia2.Client.World;

public enum PathClientPhase { Disabled, Negotiating, Active, NeedsAuthority }
public enum PathClientRecovery { None, Legacy, FreshAuthority, ConnectionRequired }

// Read-only receipt for controller action ownership. It carries no mutable route
// array and deliberately does not invent a legacy movement service sequence.
public sealed record PathInputAcceptance(long InputSequence,string RouteId,long RouteGeneration,
    PathPoint Destination,long PositionRevision);

/// <summary>
/// NEW transport/presentation owner. No timer, task, renderer or store is hidden
/// here: the main-thread owner supplies monotonic time and a bounded transport.
/// A heartbeat keeps the session alive, never grants more predicted travel.
/// </summary>
public sealed class PathMovementClientSession
{
    public const int PredictionWindowMilliseconds=500, HeartbeatMilliseconds=1000, NegotiationMilliseconds=2000;
    private readonly NavigationMesh _mesh;
    private readonly string _semantics;
    private readonly Action<PathWireMessage> _send;
    private readonly Func<long> _clock;
    private readonly bool _allowed;
    private PathMovementSessionFence? _fence;
    private PredictedPathAdapter? _adapter;
    private PathNegotiate? _negotiation;
    private long _began,_lastAlive,_lastAuthority,_lastHeartbeat,_acknowledgedInput;
    private int _lease=5000;
    private readonly HashSet<string> _heartbeats=[];
    private readonly Dictionary<string,(ushort Opcode,long Input)> _commands=[];
    public PathClientPhase Phase {get;private set;}
    public string Reason {get;private set;}="";
    public PathClientRecovery Recovery {get;private set;}
    public bool NegotiatedOnce {get;private set;}
    public bool PredictionFrozen {get;private set;}
    public bool OwnsPresentation=>Phase==PathClientPhase.Active;
    public Vector3 Position=>_adapter?.Motion.Position??Vector3.Zero;
    public Vector3 Direction=>_adapter?.Motion.Direction??Vector3.Zero;
    public bool WantsLocomotion=>OwnsPresentation&&!PredictionFrozen&&_adapter is {} adapter&&(adapter.Motion.HasPath||adapter.Motion.CorrectingStop);
    // Immutable saved idle snapshot actually used to create this prediction
    // origin. A newer World cannot vouch for an older Begin's origin.
    public AdventureMovementState? ActivationAuthority {get;private set;}
    public PathInputAcceptance? AcceptedInput {get;private set;}
    public long AuthorityInputSequence {get;private set;}
    public long LastRejectedInputSequence {get;private set;}
    public PathAuthorityCursor? Authority {get;private set;}
    public PathAuthorityCursor? ResetCursor {get;private set;}
    public PathBinding? Binding=>_fence?.Binding;
    public long LastInputSequence=>_fence?.LastInputSequence??0;
    public long LastServerSequence=>_fence?.LastServerSequence??0;
    public string CorrectionPolicy=>_adapter?.LastCorrectionPolicy??"";
    public PathMovementClientSession(NavigationMesh mesh,string semantics,Action<PathWireMessage> send,Func<long> monotonicMilliseconds,bool enabled=false)
    {_mesh=mesh;_semantics=semantics;_send=send;_clock=monotonicMilliseconds;_allowed=enabled;}
    public bool Begin(AdventureMovementState state)
    {
        // A fresh saved idle World/State is the activation seam. Never take over
        // an in-flight legacy command or silently restore a disconnected route.
        if(!_allowed||Recovery==PathClientRecovery.ConnectionRequired||Phase is PathClientPhase.Active or PathClientPhase.Negotiating||!state.Saved||state.Moving||
            !double.IsFinite(state.Speed)||state.Speed<=.01||state.Speed>PathMovementLimits.MaximumSpeed||!state.Position.IsFinite||!_mesh.Contains(state.Position.X,state.Position.Z))return false;
        var request=new PathNegotiate{Version=1,RequestId=Guid.NewGuid().ToString("N"),RequestedMode=PathMovementLimits.Mode,
            Binding=new(){CharacterId=state.CharacterId,Generation=state.CharacterGeneration,Session=state.Session,WorldEpoch="",
                GsMap=state.GsMap,ClientMap=state.ClientMap,Coordinates=PathMovementLimits.Coordinates,NavigationSemantics=_semantics}};
        PathMovementCodec.Validate(request);
        _fence=new(request);_adapter=new(_mesh,_fence,new(state.Position.X,0,state.Position.Z),state.Speed);_negotiation=request;
        ActivationAuthority=state;AcceptedInput=null;AuthorityInputSequence=LastRejectedInputSequence=0;Authority=null;ResetCursor=null;_heartbeats.Clear();_commands.Clear();_acknowledgedInput=0;PredictionFrozen=false;Reason="";Recovery=PathClientRecovery.None;_lease=5000;
        _began=_lastAlive=_lastAuthority=_lastHeartbeat=Now();Phase=PathClientPhase.Negotiating;
        Send(request);return Phase==PathClientPhase.Negotiating;
    }
    public bool Receive(Packet packet)
    {
        PathWireMessage message;
        try{message=PathMovementCodec.DecodeServerUpdate(packet);}
        catch(InvalidDataException){return false;}
        if(Phase==PathClientPhase.Negotiating&&message is PathNegotiated reply)
        {
            if(Now()-_began>=NegotiationMilliseconds){Invalidate("negotiation_timeout",PathClientRecovery.FreshAuthority);return false;}
            if(_negotiation is null||reply.RequestId!=_negotiation.RequestId||(reply.Binding with{WorldEpoch=""})!=_negotiation.Binding)return false;
            if(!_fence!.ApplyNegotiation(reply)){Invalidate(reply.Code.Length>0?reply.Code:"negotiation_rejected",IsAuthorityFatal(reply.Code)?PathClientRecovery.ConnectionRequired:NegotiatedOnce?PathClientRecovery.FreshAuthority:PathClientRecovery.Legacy);return true;}
            _lastAlive=_lastAuthority=_lastHeartbeat=Now();NegotiatedOnce=true;Phase=PathClientPhase.Active;return true;
        }
        if(Phase!=PathClientPhase.Active||_adapter is null||_fence is null)return false;
        if(message is PathHeartbeatAck ack&&!_heartbeats.Contains(ack.RequestId))return false;
        if(!_adapter.Apply(message))return false;
        if(message is PathAccepted acceptedInput)
            AcceptedInput=new(acceptedInput.InputSequence,acceptedInput.RouteId,acceptedInput.RouteGeneration,acceptedInput.Destination,acceptedInput.Cursor.PositionRevision);
        if(message is PathRejected rejectedInput)
        {LastRejectedInputSequence=Math.Max(LastRejectedInputSequence,rejectedInput.InputSequence);if(AcceptedInput?.InputSequence==rejectedInput.InputSequence)AcceptedInput=null;}
        long now=Now();_lastAlive=now;
        PathAuthorityCursor? cursor=message switch{PathServerMessage server=>server.Cursor,PathRejected rejected=>rejected.Cursor,PathReset reset=>reset.Cursor,_=>null};
        if(cursor is not null){AuthorityInputSequence=message is PathServerMessage owned?owned.InputSequence:message is PathRejected denied?denied.InputSequence:0;Authority=cursor;_lastAuthority=now;PredictionFrozen=false;}
        if(message is PathReset pathReset){ResetCursor=pathReset.Cursor;Authority=pathReset.Cursor;}
        if(message is PathServerMessage s)_acknowledgedInput=Math.Max(_acknowledgedInput,s.InputSequence);
        if(message is PathRejected r)_acknowledgedInput=Math.Max(_acknowledgedInput,r.InputSequence);
        foreach(string id in _commands.Where(p=>p.Value.Input<=_acknowledgedInput).Select(p=>p.Key).ToArray())_commands.Remove(id);
        if(message is PathHeartbeatAck heartbeat){_heartbeats.Remove(heartbeat.RequestId);_lease=heartbeat.LeaseMilliseconds;}
        if(!_fence.Enabled||message is PathReset||cursor is {Saved:false})
            Invalidate(message is PathReset resetMessage?resetMessage.Code:"authority_reset_required",
                message is PathReset fatalReset&&IsAuthorityFatal(fatalReset.Code)?PathClientRecovery.ConnectionRequired:
                message is PathReset{Code:"path_legacy_handoff",Cursor:{Saved:true}}?PathClientRecovery.Legacy:PathClientRecovery.FreshAuthority);
        return true;
    }
    // Explicit durable-publication barriers only. Ordinary business rejections
    // retain their existing recovery path; an unknown error is never fatal.
    private static bool IsAuthorityFatal(string code)=>code is "path_authority_unpublished" or "business_cold_reload_required";
    public bool ReceiveFailure(ActionResult failure)
    {
        if(failure.Success)return false;
        if(Phase==PathClientPhase.Negotiating&&failure.RequestOpcode==PathMovementOp.Negotiate&&failure.RequestId==_negotiation?.RequestId)
        {
            bool explicitlyUnavailable=failure.Error=="operation_unavailable_in_business_profile";
            Invalidate(failure.Error,IsAuthorityFatal(failure.Error)?PathClientRecovery.ConnectionRequired:
                explicitlyUnavailable&&!NegotiatedOnce?PathClientRecovery.Legacy:PathClientRecovery.FreshAuthority);return true;
        }
        if(Phase==PathClientPhase.Active&&failure.RequestOpcode==PathMovementOp.Heartbeat&&
            _heartbeats.Contains(failure.RequestId)&&IsAuthorityFatal(failure.Error))
        {Invalidate(failure.Error,PathClientRecovery.ConnectionRequired);return true;}
        if(Phase!=PathClientPhase.Active||!_commands.TryGetValue(failure.RequestId,out var command)||command.Opcode!=failure.RequestOpcode)return false;
        // Generic failures have no authority cursor. Do not invent a position or
        // resume an older route; require a fresh authoritative world instead.
        Invalidate(failure.Error,IsAuthorityFatal(failure.Error)?PathClientRecovery.ConnectionRequired:PathClientRecovery.FreshAuthority);return true;
    }
    public bool Click(PathPoint destination)
    {
        Poll();if(Phase!=PathClientPhase.Active||_adapter is null)return false;
        // A previously confirmed idle route may begin a new bounded prediction
        // under its still-valid session lease. Retargeting cannot renew a gap.
        bool idle=!_adapter.Motion.HasPath&&!_adapter.Motion.CorrectingStop&&LastInputSequence==_acknowledgedInput&&Authority?.Moving!=true;
        if(idle){_lastAuthority=Now();PredictionFrozen=false;}
        if(PredictionFrozen)return false;
        return _adapter.Click(destination,Send);
    }
    public bool Stop()
    {Poll();return Phase==PathClientPhase.Active&&_adapter is not null&&_adapter.Stop(Send);}
    public Vector3 Step(double delta,long frame)
    {
        Poll();
        if(!OwnsPresentation||PredictionFrozen||_adapter is null)return Position;
        return _adapter.Step(delta,frame);
    }
    public void Poll()
    {
        long now=Now();
        if(Phase==PathClientPhase.Negotiating&&now-_began>=NegotiationMilliseconds){Invalidate("negotiation_timeout",PathClientRecovery.FreshAuthority);return;}
        if(Phase!=PathClientPhase.Active||_fence?.Binding is not {} binding)return;
        if(now-_lastAlive>=_lease){Invalidate("session_lease_expired");return;}
        PredictionFrozen=now-_lastAuthority>=PredictionWindowMilliseconds;
        if(now-_lastHeartbeat>=HeartbeatMilliseconds)
        {
            _lastHeartbeat=now;
            string request=Guid.NewGuid().ToString("N");if(_heartbeats.Count>=8)_heartbeats.Remove(_heartbeats.First());_heartbeats.Add(request);
            Send(new PathHeartbeat{Version=1,RequestId=request,Binding=binding,
                LastAcknowledgedServerSequence=_fence.LastServerSequence,LastInputSequence=_fence.LastInputSequence});
        }
    }
    public void Invalidate(string reason,PathClientRecovery recovery=PathClientRecovery.FreshAuthority)
    {
        AcceptedInput=null;_adapter?.Invalidate();Phase=_allowed?PathClientPhase.NeedsAuthority:PathClientPhase.Disabled;PredictionFrozen=true;Reason=reason;
        Recovery=Recovery==PathClientRecovery.ConnectionRequired?Recovery:_allowed?recovery:PathClientRecovery.None;
        if(Recovery==PathClientRecovery.ConnectionRequired){Authority=null;ResetCursor=null;}
    }
    private void Send(PathWireMessage message)
    {
        if(message is PathStop){AcceptedInput=null;_commands.Clear();}
        if(message is PathIntent intent){AcceptedInput=null;_commands[intent.RequestId]=(PathMovementOp.Intent,intent.InputSequence);}
        if(message is PathStop stop)_commands[stop.RequestId]=(PathMovementOp.Stop,stop.InputSequence);
        try{_send(message);}catch{Invalidate("send_failed");throw;}
    }
    private long Now()
    {long value=_clock();if(value<0)throw new InvalidOperationException("negative_monotonic_time");return value;}
}
