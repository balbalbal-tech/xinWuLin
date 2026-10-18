namespace Jianxia2.Shared.Diagnostics;

// NEW optional local diagnostics. No wire fields, clock owner, actor identifiers,
// persistence, callbacks, authority writes, or event history. Callers serialize
// access and normally keep their recorder reference null (disabled).
public readonly record struct MobilePathTimingPoint(double X,double Z)
{
    internal bool Valid=>double.IsFinite(X)&&double.IsFinite(Z)&&Math.Abs(X)<=100000&&Math.Abs(Z)<=100000;
    internal static double Distance(MobilePathTimingPoint a,MobilePathTimingPoint b)=>Math.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Z-b.Z)*(a.Z-b.Z));
}

public sealed record MobileServerPathTimingSummary
{
    public long RouteNumber {get;init;}
    public long TimestampFrequency {get;init;}
    public string Outcome {get;init;}="active";
    public long Accepted47Ticks {get;init;}
    public long? StartedCommand2Ticks {get;init;}
    // Handler/receive-queue consumption, explicitly NOT socket arrival time.
    public long? Consumed49Ticks {get;init;}
    public long? AppliedCommand1Ticks {get;init;}
    public long? LastWalkCallbackTicks {get;init;}
    public ulong? FirstWalkCallbackFrame {get;init;}
    public ulong? LastWalkCallbackFrame {get;init;}
    public long WalkCallbackCount {get;init;}
    public MobilePathTimingPoint AcceptedOrigin {get;init;}
    public MobilePathTimingPoint Target {get;init;}
    public MobilePathTimingPoint? ActualPosition {get;init;}
    public double? EndpointDistance {get;init;}
    public double? RemainingRouteLengthBeforeStop {get;init;}
}

public sealed class MobileServerPathTimingRecorder
{
    private readonly long frequency;
    private object? scope;
    private MobileServerPathTimingSummary? active;
    private ulong observedFrame;
    private long lastTicks,nextRoute;
    public MobileServerPathTimingSummary? LastSummary {get;private set;}
    public MobileServerPathTimingSummary? ActiveSummary=>active;
    public MobileServerPathTimingRecorder(long timestampFrequency)
    {if(timestampFrequency<=0)throw new ArgumentOutOfRangeException(nameof(timestampFrequency));frequency=timestampFrequency;}

    // Only an actually accepted47 with a previously idle metric/empty FIFO may
    // begin an isolated trace. An overlapping request invalidates the active
    // decomposition; it is never attributed to the newest route by guesswork.
    public bool Accepted47(object scopeIdentity,long ticks,MobilePathTimingPoint origin,MobilePathTimingPoint target,bool wasIdleWithEmptyQueue)
    {
        if(active is not null){Finish("overlap_not_decomposable");return false;}
        if(scopeIdentity is null||ticks<0||!origin.Valid||!target.Valid||!wasIdleWithEmptyQueue||nextRoute==long.MaxValue)return false;
        scope=scopeIdentity;lastTicks=ticks;observedFrame=0;
        active=new(){RouteNumber=++nextRoute,TimestampFrequency=frequency,Accepted47Ticks=ticks,AcceptedOrigin=origin,Target=target};
        return true;
    }
    public bool StartedCommand2(object scopeIdentity,long ticks,ulong lastAcceptedFrame,MobilePathTimingPoint position,double remainingRouteLength)
    {
        if(!Match(scopeIdentity))return false;
        if(!Time(ticks))return false;
        var current=active!;
        if(current.StartedCommand2Ticks is not null||!position.Valid||!Length(remainingRouteLength))return Invalid();
        observedFrame=lastAcceptedFrame;
        active=current with{StartedCommand2Ticks=ticks,ActualPosition=position,EndpointDistance=MobilePathTimingPoint.Distance(position,current.Target),RemainingRouteLengthBeforeStop=remainingRouteLength};return true;
    }
    // Called once after ContinueMetric returns. A changed LastAcceptedFrame
    // means one actual metric walk callback; a frame-number gap is NOT a count.
    public bool WalkCallback(object scopeIdentity,long ticks,ulong beforeFrame,ulong afterFrame,MobilePathTimingPoint position,double remainingRouteLength)
    {
        if(!Match(scopeIdentity))return false;
        if(beforeFrame==afterFrame)return false;
        if(!Time(ticks))return false;
        var current=active!;
        if(current.StartedCommand2Ticks is null||beforeFrame!=observedFrame||afterFrame<=beforeFrame||!position.Valid||!Length(remainingRouteLength)||current.WalkCallbackCount==long.MaxValue)return Invalid();
        observedFrame=afterFrame;
        active=current with{LastWalkCallbackTicks=ticks,FirstWalkCallbackFrame=current.FirstWalkCallbackFrame??afterFrame,LastWalkCallbackFrame=afterFrame,
            WalkCallbackCount=current.WalkCallbackCount+1,ActualPosition=position,EndpointDistance=MobilePathTimingPoint.Distance(position,current.Target),RemainingRouteLengthBeforeStop=remainingRouteLength};return true;
    }
    public bool Consumed49(object scopeIdentity,long ticks)
    {
        if(!Match(scopeIdentity))return false;
        if(!Time(ticks))return false;
        var current=active!;if(current.Consumed49Ticks is not null)return Invalid();
        active=current with{Consumed49Ticks=ticks};return true;
    }
    public bool AppliedCommand1(object scopeIdentity,long ticks,ulong lastAcceptedFrame,MobilePathTimingPoint position)
    {
        if(!Match(scopeIdentity))return false;
        if(!Time(ticks))return false;
        var current=active!;
        if(current.StartedCommand2Ticks is null||current.Consumed49Ticks is null||lastAcceptedFrame!=observedFrame||!position.Valid||current.ActualPosition!=position)return Invalid();
        active=current with{AppliedCommand1Ticks=ticks,ActualPosition=position,EndpointDistance=MobilePathTimingPoint.Distance(position,current.Target)};
        Finish("stop_applied");return true;
    }
    public void Retire(object scopeIdentity){if(Match(scopeIdentity))Finish("scope_retired");}
    private bool Match(object identity)=>active is not null&&ReferenceEquals(scope,identity);
    private bool Time(long ticks){if(ticks<lastTicks)return Invalid();lastTicks=ticks;return true;}
    private static bool Length(double length)=>double.IsFinite(length)&&length>=0&&length<=256.000001;
    private bool Invalid(){Finish("invalid_observation");return false;}
    private void Finish(string outcome){LastSummary=active! with{Outcome=outcome};active=null;scope=null;}
}

public sealed record MobileClientPathTimingSummary
{
    public long RouteNumber {get;init;}
    public long TimestampFrequency {get;init;}
    public string Outcome {get;init;}="active";
    public long Started47Ticks {get;init;}
    public long? Finished49Ticks {get;init;}
    public long AdvanceCalls {get;init;}
    public double InputDeltaSeconds {get;init;}
    // Sum of per-call min(delta,.125), NOT exact movement-consumed time: the
    // final call may reach the endpoint without consuming its entire budget.
    public double CappedBudgetSeconds {get;init;}
    public MobilePathTimingPoint Target {get;init;}
    public MobilePathTimingPoint? PredictedStop {get;init;}
}
public sealed class MobileClientPathTimingRecorder
{
    private readonly long frequency;
    private object? operation;
    private MobileClientPathTimingSummary? active;
    private long lastTicks,nextRoute;
    public MobileClientPathTimingSummary? LastSummary {get;private set;}
    public MobileClientPathTimingSummary? ActiveSummary=>active;
    public MobileClientPathTimingRecorder(long timestampFrequency)
    {if(timestampFrequency<=0)throw new ArgumentOutOfRangeException(nameof(timestampFrequency));frequency=timestampFrequency;}
    public bool Started47(object operationIdentity,long ticks,MobilePathTimingPoint target)
    {
        if(active is not null){Finish("overlap_not_decomposable");return false;}
        if(operationIdentity is null||ticks<0||!target.Valid||nextRoute==long.MaxValue)return false;
        operation=operationIdentity;lastTicks=ticks;active=new(){RouteNumber=++nextRoute,TimestampFrequency=frequency,Started47Ticks=ticks,Target=target};return true;
    }
    public bool Advance(object operationIdentity,long ticks,double callerDeltaSeconds)
    {
        if(!Match(operationIdentity))return false;
        if(!Time(ticks))return false;
        var current=active!;
        if(!double.IsFinite(callerDeltaSeconds)||callerDeltaSeconds<0||current.AdvanceCalls==long.MaxValue)return Invalid();
        double raw=current.InputDeltaSeconds+callerDeltaSeconds,capped=current.CappedBudgetSeconds+Math.Min(callerDeltaSeconds,.125);
        if(!double.IsFinite(raw)||!double.IsFinite(capped))return Invalid();
        active=current with{AdvanceCalls=current.AdvanceCalls+1,InputDeltaSeconds=raw,CappedBudgetSeconds=capped};return true;
    }
    public bool Finished49(object operationIdentity,long ticks,MobilePathTimingPoint predictedStop,bool reached)
    {
        if(!Match(operationIdentity))return false;
        if(!Time(ticks))return false;
        if(!predictedStop.Valid)return Invalid();
        active=active! with{Finished49Ticks=ticks,PredictedStop=predictedStop};Finish(reached?"local_endpoint":"explicit_stop");return true;
    }
    public void Retire(object operationIdentity){if(Match(operationIdentity))Finish("scope_retired");}
    private bool Match(object identity)=>active is not null&&ReferenceEquals(operation,identity);
    private bool Time(long ticks){if(ticks<lastTicks)return Invalid();lastTicks=ticks;return true;}
    private bool Invalid(){Finish("invalid_observation");return false;}
    private void Finish(string outcome){LastSummary=active! with{Outcome=outcome};active=null;operation=null;}
}
