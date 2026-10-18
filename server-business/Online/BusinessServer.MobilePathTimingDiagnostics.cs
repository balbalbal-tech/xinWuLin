using System.Diagnostics;
using Jianxia2.MobileMetric;
using Jianxia2.Shared.Diagnostics;
using Jianxia2.Server.GS.WalkStep;

namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private MobileServerPathTimingRecorder? _mobilePathTiming;
    private MobileSelection? _mobilePathTimingScope;
    // Test-only opt-in, before connections. No CLI/client capability is added.
    internal void EnableMobilePathTimingForTest()
    {
        lock(_gate)
        {
            if(_disposed||_peers.Count!=0||_mobilePathTiming is not null||
               _mobileOptions is not {Audience:MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission,MobileMapId:25,EnableMultiCornerPath:true})
                throw new InvalidOperationException("path_timing_single25_before_connection_required");
            _mobilePathTiming=new(Stopwatch.Frequency);
        }
    }
    internal MobileServerPathTimingSummary? CaptureMobilePathTimingForTest()
    {
        lock(_gate)
        {
            RetireStaleMobilePathTiming();
            return _mobilePathTiming?.ActiveSummary??_mobilePathTiming?.LastSummary;
        }
    }
    private void RetireStaleMobilePathTiming()
    {
        if(_mobilePathTimingScope is {} old&&!_peers.Values.Any(p=>ReferenceEquals(p.MobileWorld,old)&&!p.IsClosing&&MobileAuthority(p)))
        {_mobilePathTiming?.Retire(old);_mobilePathTimingScope=null;}
    }
    private bool MobilePathTimingCanBegin(Peer peer,MobileSelection scope,NewMobileRuntimeHandle runtime)
    {
        if(_mobilePathTiming is null||!peer.MultiCornerPathAccepted)return false;
        RetireStaleMobilePathTiming();
        return !scope.Registry.CaptureMetric(runtime).State.Moving&&scope.Registry.InspectMetricQueue(runtime).PendingCount==0;
    }
    private void ObserveMobilePath47(Peer peer,MobileSelection scope,MetricPoint origin,MetricPoint target,bool isolated)
    {
        if(_mobilePathTiming is not {} recorder||!peer.MultiCornerPathAccepted)return;
        if(recorder.Accepted47(scope,Stopwatch.GetTimestamp(),TimingPoint(origin),TimingPoint(target),isolated))_mobilePathTimingScope=scope;
        else if(recorder.ActiveSummary is null)_mobilePathTimingScope=null;
    }
    private void ObserveMobilePath49(MobileSelection scope)
    {
        if(ReferenceEquals(_mobilePathTimingScope,scope))_mobilePathTiming?.Consumed49(scope,Stopwatch.GetTimestamp());
    }
    private bool ObservesMobilePath(MobileSelection scope)=>_mobilePathTiming is not null&&ReferenceEquals(_mobilePathTimingScope,scope);
    private void ObserveMobilePathCommand(MobileSelection scope,int command,NewMobileMetricSnapshot snapshot)
    {
        if(!ObservesMobilePath(scope))return;
        var recorder=_mobilePathTiming!;var state=snapshot.State;long ticks=Stopwatch.GetTimestamp();
        if(command==2)recorder.StartedCommand2(scope,ticks,state.LastAcceptedFrame,TimingPoint(state.Position),TimingRemainingLength(state));
        else if(command==1)recorder.AppliedCommand1(scope,ticks,state.LastAcceptedFrame,TimingPoint(state.Position));
        if(recorder.ActiveSummary is null)_mobilePathTimingScope=null;
    }
    private void ObserveMobilePathStep(MobileSelection scope,MetricState before,MetricState after)
    {
        if(!ObservesMobilePath(scope)||before.LastAcceptedFrame==after.LastAcceptedFrame)return;
        var recorder=_mobilePathTiming!;
        recorder.WalkCallback(scope,Stopwatch.GetTimestamp(),before.LastAcceptedFrame,after.LastAcceptedFrame,TimingPoint(after.Position),TimingRemainingLength(after));
        if(recorder.ActiveSummary is null)_mobilePathTimingScope=null;
    }
    private static MobilePathTimingPoint TimingPoint(MetricPoint point)=>new(point.X,point.Z);
    private static double TimingRemainingLength(MetricState state)
    {
        double length=0;var point=state.Position;
        foreach(var next in state.RemainingWaypoints){length+=MetricPoint.Distance(point,next);point=next;}
        return length;
    }
}
