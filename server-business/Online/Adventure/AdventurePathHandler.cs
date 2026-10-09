using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.Adventure;

// NEW negotiated adapter; Host routes it only through authenticated selection. Every call requires
// the SAME host gameplay gate as AdventureMovementService; owner/id are trusted
// connection context, never taken from a packet. Registry holds no player position.
internal sealed class AdventurePathHandler
{
    private readonly AdventureMovementService _movement;
    private readonly string _semantics;
    private readonly Func<uint,long,AdventureMoveRequest,AdventureMovementReply> _move;
    private readonly Func<uint,long,AdventureStopRequest,AdventureMovementReply> _stop;
    private readonly bool _enabled;
    private readonly TimeProvider _clock;
    private readonly long _started;
    private readonly Dictionary<uint, Entry> _entries = [];
    private sealed class Entry(long owner, PathBinding binding, AdventureMovementState state,long now)
    {
        internal long LastHeard=now;
        internal long Owner=owner, LastInput, ServerSequence, Marker, ServiceSequence=state.LastSequence;
        internal PathBinding Binding=binding;
        internal PathAccepted? Route;
    }
    internal AdventurePathHandler(AdventureMovementService movement,string semantics,bool enabled=false,TimeProvider? clock=null,
        Func<uint,long,AdventureMoveRequest,AdventureMovementReply>? move=null,
        Func<uint,long,AdventureStopRequest,AdventureMovementReply>? stop=null)
    {_movement=movement;_semantics=semantics;_enabled=enabled;_clock=clock??TimeProvider.System;_started=_clock.GetTimestamp();_move=move??movement.Move;_stop=stop??movement.Stop;}
    internal PathNegotiated Negotiate(uint id,long owner,PathNegotiate request)
    {
        PathMovementCodec.Validate(request);
        var state=_movement.State(id,owner)??throw new InvalidOperationException("path_authenticated_session_required");
        var expected=Binding(state,"");
        if(request.Binding!=expected)throw new InvalidDataException("path_context_mismatch");
        // NEW explicit re-negotiation retires the prior capability and its route.
        // It cannot inherit a live route or let a delayed old reset hit the new epoch.
        if(_enabled&&_entries.TryGetValue(id,out var prior)&&prior.Owner==owner)
        {Reset(id,owner,"path_renegotiated");state=_movement.State(id,owner)!;}
        var snapshot=_movement.ReadRoute(id,owner);
        bool enabled=_enabled&&snapshot is{Alive:true,AuthorityMatches:true}&&state.Saved&&!state.Moving&&_movement.IsFullyStopped(id,owner)&&!_entries.ContainsKey(id);
        var binding=expected with{WorldEpoch=Guid.NewGuid().ToString("N")};
        if(enabled)_entries.Add(id,new(owner,binding,state,_clock.GetTimestamp()));
        return new(){Version=1,RequestId=request.RequestId,Binding=binding,Enabled=enabled,
            SelectedMode=enabled?PathMovementLimits.Mode:"legacy",Code=enabled?"":"path_unavailable"};
    }
    private PathBinding Binding(AdventureMovementState s,string world)=>new(){CharacterId=s.CharacterId,Generation=s.CharacterGeneration,
        Session=s.Session,WorldEpoch=world,GsMap=s.GsMap,ClientMap=s.ClientMap,Coordinates=PathMovementLimits.Coordinates,NavigationSemantics=_semantics};
    private (Entry Entry,AdventureRouteSnapshot Snapshot) Context(uint id,long owner,PathWireMessage request)
    {
        PathMovementCodec.Validate(request);
        if(!_entries.TryGetValue(id,out var e)||e.Owner!=owner||request.Binding!=e.Binding)throw new InvalidOperationException("path_not_negotiated");
        if(Expired(id,owner))throw new InvalidOperationException("path_lease_expired");
        return Current(id,owner,e);
    }
    private (Entry Entry,AdventureRouteSnapshot Snapshot) Current(uint id,long owner,Entry e)
    {
        var snap=_movement.ReadRoute(id,owner);
        if(snap is null||!snap.Alive||!snap.AuthorityMatches||!snap.State.Saved||Binding(snap.State,e.Binding.WorldEpoch)!=e.Binding||snap.State.LastSequence!=e.ServiceSequence||
            e.Route is not null&&(snap.RouteGeneration!=e.Marker||!snap.State.Moving&&snap.RemainingWaypoints.Count>0))
        {throw new InvalidOperationException("path_session_invalidated");}
        return(e,snap);
    }
    internal PathWireMessage Intent(uint id,long owner,PathIntent request)
    {
        var(e,before)=Context(id,owner,request);
        if(request.InputSequence<=e.LastInput||request.LastAcknowledgedServerSequence>e.ServerSequence)
            throw new InvalidDataException("path_sequence_stale");
        e.LastInput=request.InputSequence;e.LastHeard=_clock.GetTimestamp();
        var s=before.State;
        var reply=_move(id,owner,new(){Version=1,RequestId=request.RequestId,CharacterId=id,CharacterGeneration=s.CharacterGeneration,
            Session=s.Session,PolicyId=s.PolicyId,PolicyVersion=s.PolicyVersion,Sequence=checked(e.ServiceSequence+1),
            TargetX=request.Destination.X,TargetZ=request.Destination.Z});
        var after=_movement.ReadRoute(id,owner)??throw new InvalidOperationException("path_session_invalidated");
        if(!reply.Accepted)return new PathRejected{Version=1,RequestId=request.RequestId,Binding=e.Binding,InputSequence=request.InputSequence,
            Cursor=Cursor(e,after),Code=reply.Code};
        e.ServiceSequence=after.State.LastSequence;e.Marker=after.RouteGeneration;
        var points=after.RemainingWaypoints.Select(Point).ToArray();
        if(points.Length==0)points=[Point(after.State.Position)];
        var accepted=new PathAccepted{Version=1,RequestId=request.RequestId,Binding=e.Binding,InputSequence=request.InputSequence,
            RouteId=Guid.NewGuid().ToString("N"),RouteGeneration=e.Marker,Origin=Point(s.Position),Points=points,
            Destination=Point(after.State.Destination),Cursor=Cursor(e,after,initial:true)};
        PathMovementCodec.Validate(accepted);e.Route=accepted with{Points=accepted.Points.ToArray()};return accepted;
    }
    internal PathStopped Stop(uint id,long owner,PathStop request)
    {
        var(e,before)=Context(id,owner,request);
        if(request.InputSequence<=e.LastInput)throw new InvalidDataException("path_sequence_stale");
        var s=before.State;
        var reply=_stop(id,owner,new(){Version=1,RequestId=request.RequestId,CharacterId=id,CharacterGeneration=s.CharacterGeneration,
            Session=s.Session,PolicyId=s.PolicyId,PolicyVersion=s.PolicyVersion,Sequence=checked(e.ServiceSequence+1)});
        if(!reply.Accepted)throw new InvalidOperationException(reply.Code);
        var after=_movement.ReadRoute(id,owner)!;e.LastInput=request.InputSequence;e.LastHeard=_clock.GetTimestamp();e.ServiceSequence=after.State.LastSequence;e.Marker=after.RouteGeneration;
        var result=new PathStopped{Version=1,RequestId=request.RequestId,Binding=e.Binding,InputSequence=request.InputSequence,
            RouteId=e.Route?.RouteId??"",RouteGeneration=e.Route?.RouteGeneration??0,Cursor=Cursor(e,after,initial:true),
            CancelThroughInputSequence=request.CancelThroughInputSequence,Code=reply.Code};
        e.Route=null;PathMovementCodec.Validate(result);return result;
    }
    // MustReset means lifecycle/legacy-route barrier: caller must clear prediction and
    // renegotiate after authoritative State. It MUST NOT keep the last prediction.
    // Host transports the barrier as PathReset before retiring the capability.
    internal PathPollResult Poll(uint id,long owner)
    {
        if(!_entries.TryGetValue(id,out var e)||e.Owner!=owner)return new(null,true,_movement.State(id,owner));
        AdventureRouteSnapshot snap;
        try{(_,snap)=Current(id,owner,e);}catch(InvalidOperationException){return new(null,true,_movement.State(id,owner));}
        if(e.Route is null)return new(null,false,null);
        var result=new PathCorrection{Version=1,RequestId=Guid.NewGuid().ToString("N"),Binding=e.Binding,
            InputSequence=e.Route.InputSequence,RouteId=e.Route.RouteId,RouteGeneration=e.Route.RouteGeneration,Cursor=Cursor(e,snap)};
        try{PathMovementCodec.ValidateCursorOnPath(result.Cursor,new[]{e.Route.Origin}.Concat(e.Route.Points).ToArray());}
        catch(InvalidDataException){return new(null,true,snap.State);}
        return new(result,false,null);
    }
    internal IReadOnlyList<(uint Id,long Owner)> Sessions()=>_entries.Select(p=>(p.Key,p.Value.Owner)).ToArray();
    internal bool Expired(uint id,long owner)=>_entries.TryGetValue(id,out var e)&&e.Owner==owner&&
        _clock.GetElapsedTime(e.LastHeard,_clock.GetTimestamp()).TotalMilliseconds>=PathMovementLimits.LeaseMilliseconds;
    internal PathHeartbeatAck Heartbeat(uint id,long owner,PathHeartbeat request)
    {
        var(e,_)=Context(id,owner,request);
        if(request.LastAcknowledgedServerSequence>e.ServerSequence||request.LastInputSequence!=e.LastInput)
            throw new InvalidDataException("path_heartbeat_sequence");
        e.LastHeard=_clock.GetTimestamp();
        return new(){Version=1,RequestId=request.RequestId,Binding=e.Binding,ServerSequence=checked(++e.ServerSequence),
            LastInputSequence=e.LastInput,LeaseMilliseconds=PathMovementLimits.LeaseMilliseconds};
    }
    // An authenticated legacy command is an explicit protocol handoff. Retire
    // metadata without cancelling the legacy route that the shared Host accepted.
    internal PathReset? ReleaseToLegacy(uint id,long owner)
    {
        if(!_entries.TryGetValue(id,out var e)||e.Owner!=owner)return null;
        var snapshot=_movement.ReadRoute(id,owner);
        var cursor=snapshot is null?null:Cursor(e,snapshot,initial:true);
        var reset=new PathReset{Version=1,RequestId=Guid.NewGuid().ToString("N"),Binding=e.Binding,
            ServerSequence=cursor?.ServerSequence??checked(++e.ServerSequence),CancelThroughInputSequence=e.LastInput,
            Code="path_legacy_handoff",Cursor=cursor};
        _entries.Remove(id);PathMovementCodec.Validate(reset);return reset;
    }
    internal PathReset? Reset(uint id,long owner,string code,string? requestId=null,bool authorityUnavailable=false)
    {
        if(!_entries.TryGetValue(id,out var e)||e.Owner!=owner)return null;
        if(authorityUnavailable)_movement.RevokeOwnedRoute(id,owner);
        var state=authorityUnavailable?null:_movement.State(id,owner);
        // Same authenticated Stop entry, never a client-provided position write.
        if(state is not null)
        {
            var stopped=_stop(id,owner,new(){Version=1,RequestId=Guid.NewGuid().ToString("N"),CharacterId=id,CharacterGeneration=state.CharacterGeneration,
                Session=state.Session,PolicyId=state.PolicyId,PolicyVersion=state.PolicyVersion,Sequence=checked(state.LastSequence+1)});
            if(!stopped.Accepted)_movement.RevokeOwnedRoute(id,owner);
        }
        var snapshot=authorityUnavailable?null:_movement.ReadRoute(id,owner);
        PathAuthorityCursor? cursor=snapshot is null?null:Cursor(e,snapshot,initial:true);
        long sequence=cursor?.ServerSequence??checked(++e.ServerSequence);
        var reset=new PathReset{Version=1,RequestId=requestId is{Length:32}&&requestId.All(c=>c is >='0' and <='9' or >='a' and <='f')?requestId:Guid.NewGuid().ToString("N"),Binding=e.Binding,
            ServerSequence=sequence,CancelThroughInputSequence=e.LastInput,Code=code,Cursor=cursor};
        _entries.Remove(id);PathMovementCodec.Validate(reset);return reset;
    }
    internal void Forget(uint id,long owner){if(_entries.TryGetValue(id,out var e)&&e.Owner==owner)_entries.Remove(id);}
    private PathAuthorityCursor Cursor(Entry e,AdventureRouteSnapshot snap,bool initial=false)
    {
        var s=snap.State;int index=0;double distance=0;
        if(!initial&&e.Route is not null){index=e.Route.Points.Length-snap.RemainingWaypoints.Count;
            var from=index==0?e.Route.Origin:e.Route.Points[index-1];distance=index==e.Route.Points.Length?0:Distance(from,Point(s.Position));}
        return new(){ServerSequence=checked(++e.ServerSequence),ServerTimeMilliseconds=Math.Max(0,(long)_clock.GetElapsedTime(_started,_clock.GetTimestamp()).TotalMilliseconds),
            PositionRevision=s.PositionRevision,XQ16=s.XQ16,YQ16=s.YQ16,Position=Point(s.Position),PathIndex=index,SegmentDistance=distance,
            SpeedEpoch=1,Speed=s.Speed,Moving=s.Moving,Saved=s.Saved};
    }
    private static PathPoint Point(Vec3 p)=>new(){X=p.X,Z=p.Z};
    private static double Distance(PathPoint a,PathPoint b)=>Math.Sqrt(Math.Pow(a.X-b.X,2)+Math.Pow(a.Z-b.Z,2));
}

internal sealed record PathPollResult(PathCorrection? Correction,bool MustReset,AdventureMovementState? Authority);
