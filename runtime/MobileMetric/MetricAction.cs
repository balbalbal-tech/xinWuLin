namespace Jianxia2.MobileMetric;

public readonly record struct MetricLifetime(ulong Character, ulong Generation, ulong SelectionEpoch)
{ public bool IsValid => Character!=0 && Generation!=0 && SelectionEpoch!=0; }
public readonly record struct MetricFacing(double X,double Z)
{
    public bool IsValid => double.IsFinite(X) && double.IsFinite(Z) && Math.Abs(X*X+Z*Z-1)<1e-10;
}
public enum MetricPlanKind { EstablishWalk, Stop, AcceptedCallback, ReplaceWalk, RetargetCurrent, ImmediateFacing }

// Inputs describe caller-verified source FIFO/selected callback boundaries; they are NOT capabilities.
public readonly record struct MetricCommandBoundary(MetricLifetime Lifetime, ulong CommandSequence, int CommandNumber);
public readonly record struct MetricFrameBoundary(MetricLifetime Lifetime, ulong AcceptedFrame);

public sealed class MetricState
{
    public MetricLifetime Lifetime { get; }
    public ulong Revision { get; }
    public ulong LastAcceptedFrame { get; }
    public ulong LastCommandSequence { get; }
    public MetricPoint Position { get; }
    public MetricFacing Facing { get; }
    public bool Moving => Route is not null;
    public int WaypointIndex { get; }
    // Immutable remaining route for source-event / creation payload adapters.
    public IReadOnlyList<MetricPoint> RemainingWaypoints => Route is null ? Array.Empty<MetricPoint>() : Array.AsReadOnly(Route.Waypoints.Skip(WaypointIndex).ToArray());
    internal MetricRoute? Route { get; }
    internal MetricState(MetricLifetime lifetime,ulong revision,ulong frame,ulong command,MetricPoint position,MetricFacing facing,MetricRoute? route,int index)
    { Lifetime=lifetime; Revision=revision; LastAcceptedFrame=frame; LastCommandSequence=command; Position=position; Facing=facing; Route=route; WaypointIndex=index; }
    // Pure NEW destination state construction, never permission to transfer a root.
    // Preserve replay fences; map-specific route is required to be absent.
    public static MetricState RelocateIdle(MetricState source,MetricLifetime lifetime,MetricPoint position,MetricFacing facing,MetricNavigation navigation)
    {
        ArgumentNullException.ThrowIfNull(source);ArgumentNullException.ThrowIfNull(navigation);
        if(source.Moving || !lifetime.IsValid || lifetime.Character!=source.Lifetime.Character || lifetime.Generation!=source.Lifetime.Generation ||
           lifetime.SelectionEpoch<=source.Lifetime.SelectionEpoch || !position.IsValid || !facing.IsValid || !navigation.Contains(position))
            throw new InvalidOperationException("invalid_idle_metric_relocation");
        return new(lifetime,checked(source.Revision+1),source.LastAcceptedFrame,source.LastCommandSequence,position,facing,null,0);
    }
    public static MetricState Initial(MetricLifetime lifetime,MetricPoint position,MetricFacing facing,MetricNavigation navigation)
    {
        ArgumentNullException.ThrowIfNull(navigation);
        if(!lifetime.IsValid || !position.IsValid || !facing.IsValid || !navigation.Contains(position)) throw new ArgumentException("invalid_metric_initial_state");
        return new(lifetime,0,0,0,position,facing,null,0);
    }
}

// Immutable proposed transition only. No registry, persistence, queue, event sender or authority writer.
public sealed class MetricActionPlan
{
    public MetricPlanKind Kind { get; }
    public MetricState Expected { get; }
    public MetricState Proposed { get; }
    public bool BecameIdle => Expected.Moving && !Proposed.Moving;
    public double DistanceConsumed { get; }
    internal MetricActionPlan(MetricPlanKind kind,MetricState expected,MetricState proposed,double distance=0)
    { Kind=kind; Expected=expected; Proposed=proposed; DistanceConsumed=distance; }
}

public static class MetricAction
{
    public const string PolicyId="new-mobile-metric-v1";
    public const double Speed=4, FramesPerSecond=18, FrameBudget=Speed/FramesPerSecond;
    private static MetricState Next(MetricState s,MetricPoint position,MetricFacing facing,MetricRoute? route,int index,ulong frame,ulong command) =>
        new(s.Lifetime,checked(s.Revision+1),frame,command,position,facing,route,index);

    public static bool TryEstablish(MetricState state,MetricCommandBoundary boundary,MetricRoute route,out MetricActionPlan? plan,out string code)
    {
        ArgumentNullException.ThrowIfNull(state); ArgumentNullException.ThrowIfNull(route);
        plan=null; code="metric_establishment_boundary";
        if(boundary.Lifetime!=state.Lifetime || boundary.CommandNumber!=2 || boundary.CommandSequence<=state.LastCommandSequence || state.Revision==ulong.MaxValue) return false;
        if(state.Moving) { code="metric_overlapping_intent_unsupported"; return false; }
        if(route.Origin!=state.Position) { code="metric_stale_route"; return false; }
        var next=Next(state,state.Position,state.Facing,route,0,state.LastAcceptedFrame,boundary.CommandSequence);
        plan=new(MetricPlanKind.EstablishWalk,state,next); code=""; return true;
    }
    // NEW opt-in transition. Does not install source action or emit establishment itself.
    public static bool TryReplace(MetricState state,MetricCommandBoundary boundary,MetricRoute route,bool currentCallbackOnly,out MetricActionPlan? plan,out string code)
    {
        ArgumentNullException.ThrowIfNull(state); ArgumentNullException.ThrowIfNull(route);
        plan=null; code="metric_replacement_boundary";
        if(boundary.Lifetime!=state.Lifetime || boundary.CommandNumber!=2 || boundary.CommandSequence<=state.LastCommandSequence || state.Revision==ulong.MaxValue || (currentCallbackOnly && !state.Moving)) return false;
        if(route.Origin!=state.Position) { code="metric_stale_route"; return false; }
        plan=new(currentCallbackOnly?MetricPlanKind.RetargetCurrent:MetricPlanKind.ReplaceWalk,state,
            Next(state,state.Position,state.Facing,route,0,state.LastAcceptedFrame,boundary.CommandSequence));
        code=""; return true;
    }
    public static bool TryStop(MetricState state,MetricCommandBoundary boundary,out MetricActionPlan? plan,out string code)
    {
        ArgumentNullException.ThrowIfNull(state); plan=null; code="metric_stop_boundary";
        if(boundary.Lifetime!=state.Lifetime || boundary.CommandNumber!=1 || boundary.CommandSequence<=state.LastCommandSequence || state.Revision==ulong.MaxValue) return false;
        plan=new(MetricPlanKind.Stop,state,Next(state,state.Position,state.Facing,null,0,state.LastAcceptedFrame,boundary.CommandSequence)); code=""; return true;
    }
    // NEW metric spatial adaptation of immediate source command9. No route,
    // accepted-frame counter, command sequence or position is advanced here.
    public static bool TryFaceIdle(MetricState state,MetricFacing facing,out MetricActionPlan? plan)
    {
        ArgumentNullException.ThrowIfNull(state);plan=null;
        if(state.Moving||!facing.IsValid||state.Revision==ulong.MaxValue)return false;
        plan=new(MetricPlanKind.ImmediateFacing,state,Next(state,state.Position,facing,null,0,state.LastAcceptedFrame,state.LastCommandSequence));
        return true;
    }
    public static bool TryAcceptedCallback(MetricState state,MetricFrameBoundary boundary,out MetricActionPlan? plan,out string code)
    {
        ArgumentNullException.ThrowIfNull(state); plan=null; code="metric_frame_boundary";
        if(boundary.Lifetime!=state.Lifetime || boundary.AcceptedFrame==0 || boundary.AcceptedFrame<=state.LastAcceptedFrame || state.Revision==ulong.MaxValue) return false;
        var route=state.Route; var position=state.Position; var facing=state.Facing; int index=state.WaypointIndex;
        double remaining=FrameBudget,used=0;
        // At most 256 source-provider waypoints. Never a wall-clock or skipped-frame catch-up loop.
        while(route is not null && remaining>0)
        {
            var target=route.Waypoints[index]; double distance=MetricPoint.Distance(position,target);
            if(distance==0) { if(++index==route.Waypoints.Count) { route=null; index=0; } continue; }
            double dx=(target.X-position.X)/distance,dz=(target.Z-position.Z)/distance;
            facing=new(dx,dz); double take=Math.Min(distance,remaining);
            var next=take==distance ? target : new MetricPoint(position.X+dx*take,position.Z+dz*take);
            if(!next.IsValid || !route.Navigation.ContainsSegment(position,next)) { code="metric_step_not_walkable"; return false; }
            position=next; used+=take; remaining-=take;
            if(take==distance && ++index==route.Waypoints.Count) { route=null; index=0; }
        }
        plan=new(MetricPlanKind.AcceptedCallback,state,Next(state,position,facing,route,index,boundary.AcceptedFrame,state.LastCommandSequence),used);
        code=""; return true;
    }
}
