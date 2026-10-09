namespace Jianxia2.Shared;

// NEW two-plane fence: consumed authority updates need not replace newer local
// prediction. Callers MUST inspect Disposition before changing presentation.
public enum PathUpdateDisposition { Ignored, AuthorityOnly, Reconcile, ResetRequired }
public sealed class PathMovementSessionFence
{
    private readonly PathNegotiate _request;
    private sealed record Pending(string RequestId,bool Stop);
    private readonly Dictionary<long,Pending> _pending=[];
    private long _routeGeneration,_speedEpoch,_serverTime=-1;
    private double _speed;
    private bool _negotiationFinished;
    public bool Enabled {get;private set;}
    public PathBinding? Binding {get;private set;}
    public long LastInputSequence {get;private set;}
    public long LastServerSequence {get;private set;}
    public long CancelThrough {get;private set;}
    private PathAccepted? _authorityRoute;
    public PathAccepted? AuthorityRoute
    {
        get=>_authorityRoute is null?null:_authorityRoute with{Points=_authorityRoute.Points.ToArray()};
        private set=>_authorityRoute=value is null?null:value with{Points=value.Points.ToArray()};
    }
    public PathAuthorityCursor? AuthorityCursor {get;private set;}
    public PathUpdateDisposition Disposition {get;private set;}
    public PathMovementSessionFence(PathNegotiate request){PathMovementCodec.Validate(request);_request=request;}
    public bool ApplyNegotiation(PathNegotiated reply)
    {
        PathMovementCodec.Validate(reply);
        if(_negotiationFinished||reply.RequestId!=_request.RequestId||(reply.Binding with{WorldEpoch=""})!=_request.Binding)return false;
        _negotiationFinished=true;if(!reply.Enabled)return false;Enabled=true;Binding=reply.Binding;return true;
    }
    public void FallBackToLegacy(){_negotiationFinished=true;Enabled=false;Binding=null;_pending.Clear();AuthorityRoute=null;AuthorityCursor=null;Disposition=PathUpdateDisposition.ResetRequired;}
    public bool Register(PathWireMessage command)
    {
        PathMovementCodec.Validate(command);if(!Enabled||command.Binding!=Binding)return false;
        long sequence=command switch{PathIntent i=>i.InputSequence,PathStop s=>s.InputSequence,_=>0};
        if(sequence<=LastInputSequence)return false;
        if(command is PathIntent intent&&(intent.LastAcknowledgedServerSequence!=LastServerSequence||_pending.Count>=8))return false;
        LastInputSequence=sequence;
        if(command is PathStop stop){CancelThrough=stop.CancelThroughInputSequence;RetireThrough(sequence);}
        _pending.Add(sequence,new(command.RequestId,command is PathStop));return true;
    }
    private void RetireThrough(long input){foreach(long key in _pending.Keys.Where(k=>k<=input).ToArray())_pending.Remove(key);}
    private bool Matches(long input,string id,bool stop)=>_pending.TryGetValue(input,out var pending)&&pending.RequestId==id&&pending.Stop==stop;
    private static bool OnRoute(PathAuthorityCursor cursor,PathAccepted route)
    {try{PathMovementCodec.ValidateCursorOnPath(cursor,new[]{route.Origin}.Concat(route.Points).ToArray());return true;}catch(InvalidDataException){return false;}}
    public bool Apply(PathWireMessage message)
    {
        Disposition=PathUpdateDisposition.Ignored;PathMovementCodec.Validate(message);
        if(!Enabled||message.Binding!=Binding)return false;
        if(message is PathReset barrier)
        {
            if(barrier.ServerSequence<=LastServerSequence)return false;
            LastServerSequence=barrier.ServerSequence;CancelThrough=Math.Max(CancelThrough,barrier.CancelThroughInputSequence);
            FallBackToLegacy();AuthorityCursor=barrier.Cursor;return true;
        }
        if(message is PathHeartbeatAck heartbeat)
        {
            if(heartbeat.ServerSequence<=LastServerSequence||heartbeat.LastInputSequence>LastInputSequence)return false;
            LastServerSequence=heartbeat.ServerSequence;Disposition=PathUpdateDisposition.AuthorityOnly;return true;
        }
        long input;PathAuthorityCursor cursor;
        if(message is PathServerMessage server){input=server.InputSequence;cursor=server.Cursor;}
        else if(message is PathRejected rejected){input=rejected.InputSequence;cursor=rejected.Cursor;}
        else return false;
        if(input<CancelThrough||input>LastInputSequence||cursor.ServerSequence<=LastServerSequence||cursor.ServerTimeMilliseconds<_serverTime||
            cursor.SpeedEpoch<_speedEpoch||cursor.SpeedEpoch==_speedEpoch&&cursor.Speed!=_speed)return false;
        bool reset=false;
        switch(message)
        {
            case PathAccepted accepted:
                if(!Matches(input,message.RequestId,false)||accepted.RouteGeneration<=_routeGeneration)return false;
                AuthorityRoute=accepted;_routeGeneration=accepted.RouteGeneration;RetireThrough(input);break;
            case PathCorrection correction:
                if(AuthorityRoute is not {} route||input!=route.InputSequence||correction.RouteId!=route.RouteId||
                    correction.RouteGeneration!=route.RouteGeneration||!OnRoute(cursor,route))return false;
                break;
            case PathStopped stopped:
                if(!Matches(input,message.RequestId,true)||stopped.CancelThroughInputSequence!=input)return false;
                AuthorityRoute=null;_routeGeneration=Math.Max(_routeGeneration,stopped.RouteGeneration);RetireThrough(input);break;
            case PathRejected:
                if(!Matches(input,message.RequestId,false))return false;
                RetireThrough(input);
                reset=cursor.Moving&&(AuthorityRoute is null||!OnRoute(cursor,AuthorityRoute));break;
            default:return false;
        }
        AuthorityCursor=cursor;LastServerSequence=cursor.ServerSequence;_serverTime=cursor.ServerTimeMilliseconds;_speedEpoch=cursor.SpeedEpoch;_speed=cursor.Speed;
        Disposition=_pending.Keys.Any(k=>k>input)?PathUpdateDisposition.AuthorityOnly:reset?PathUpdateDisposition.ResetRequired:PathUpdateDisposition.Reconcile;
        return true;
    }
}
