using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;

// Finite managed source-bridge check. The clock is explicit test input here;
// the separate TCP fixture is responsible for actual live scheduling evidence.
internal static class MultiCornerQueueChecks
{
    internal static void Run(MetricNavigation navigation,Action<bool,string> check)
    {
        var origin=new MetricPoint(navigation.Map.SpawnX,navigation.Map.SpawnZ);
        var far=new[]{new MetricPoint(origin.X+2.5,origin.Z),new MetricPoint(origin.X-2.5,origin.Z),
            new MetricPoint(origin.X,origin.Z+2.5),new MetricPoint(origin.X,origin.Z-2.5)}
            .First(point=>navigation.ContainsSegment(origin,point));
        MetricPoint Along(double metres)=>new(origin.X+(far.X-origin.X)*metres/2.5,origin.Z+(far.Z-origin.Z)*metres/2.5);
        var callerPoints=new[]{Along(1),Along(2),far};var expected=(MetricPoint[])callerPoints.Clone();
        check(MetricProjection.TryBusinessMirror(origin,navigation.Map,out var mirror),"queue fixture actual map25 origin has valid mirror");
        using var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(1);
        using var registry=pool.CreateRegistry(navigation,1);
        var handle=registry.PrepareMetric(new("queue-fixture","1",1,"player",1,77,100,mirror.XQ16,mirror.YQ16),
            origin,new(1,0),1,new(77,100,31,100,12,100));
        registry.BindPlayerConnection(handle,new object(),1);registry.Publish(handle);
        var before=registry.CaptureMetric(handle);
        var queued=registry.EnqueueMetricPath(handle,1,far,callerPoints);
        var queue=registry.InspectMetricQueue(handle);
        check(queued.Accepted&&queue.PendingCount==1&&queue.LastToken==1&&queue.ExecutionSequence==0,
            "whole supplied route occupies one real FIFO token before dispatch");
        check(registry.CaptureMetric(handle).State.Position==before.State.Position,
            "route admission does not write canonical position");
        callerPoints[0]=new(-99999,-99999);
        var clock=new QueueClock();var core=new KCoreServerShell(clock,new KSubWorldSet(Array.Empty<WorldLoop>()));core.Init();
        NewMobileMetricHeartbeatResult Tick()
        {
            clock.ElapsedMilliseconds+=100;
            var frame=core.Breathe();
            var result=registry.ContinueMetric(handle,AcceptedCoreFrame.From(frame,clock.ElapsedMilliseconds));
            check(result.Heartbeat.FullHeartbeatCompleted,"actual queued Player source heartbeat returned");
            return result;
        }
        var moved=Tick();
        for(int i=0;i<7&&!moved.Snapshot.State.Moving;i++)moved=Tick();
        queue=registry.InspectMetricQueue(handle);
        check(moved.Snapshot.State.Moving&&queue.PendingCount==0&&queue.CurrentToken==1&&queue.RouteToken==1,
            "one popped token establishes the persistent whole route");
        check(moved.Snapshot.State.RemainingWaypoints.SequenceEqual(expected),
            "dispatch preserves the admitted immutable list after caller mutation");
        check(MetricPoint.Distance(origin,moved.Snapshot.State.Position)>0&&
            MetricPoint.Distance(origin,moved.Snapshot.State.Position)<=MetricAction.FrameBudget+1e-10,
            "one establishment callback consumes at most one existing4/18 budget");
        check(registry.EnqueueMetricStop(handle,1).Accepted,"original stop command queues behind the route");
        var stopped=Tick();
        for(int i=0;i<7&&stopped.Snapshot.State.Moving;i++)stopped=Tick();
        queue=registry.InspectMetricQueue(handle);
        check(!stopped.Snapshot.State.Moving&&stopped.Snapshot.State.RemainingWaypoints.Count==0&&
            queue.PendingCount==0&&queue.RouteToken is null&&queue.CurrentToken==2,
            "actual stop retires the remaining route without a second path token");
        check(stopped.Snapshot.State.Position!=far&&navigation.Contains(stopped.Snapshot.State.Position),
            "early49 stops at actual legal position rather than supplied final target");
        registry.Retire(handle);
        bool rejected=false;
        try{registry.EnqueueMetricPath(handle,1,far,expected);}catch(InvalidOperationException){rejected=true;}
        check(rejected,"retired root cannot replay the old supplied route");
    }
    private sealed class QueueClock:IFrameClock
    {
        public long ElapsedMilliseconds{get;set;}
        public long WallClockSeconds=>0;
    }
}
