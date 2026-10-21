using Jianxia2.Shared;

namespace Jianxia2.MobileMetric;

// NEW optional metric plan. No source attribute0x99, HP, queue, registry or
// persistence is written here. Only the held NPC source callback may commit it.
public static class MetricNpcSlowAction
{
    public const double FrameBudget = MetricAction.FrameBudget * MobileLieyangSlowContract.SpeedPercent / 100d;
    public static bool TryAcceptedCallback(MetricState state, MetricFrameBoundary boundary,
        MobileLieyangSlowOwner slow, MobileLieyangSlowClock now, out MetricActionPlan? plan, out string code)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(slow);
        ArgumentNullException.ThrowIfNull(now);
        plan = null; code = "metric_slow_owner_boundary";
        if (slow.Target.Uid != 28732 || slow.Target.Map != 8 || slow.Target.RootCharacter != 28732 ||
            state.Lifetime.Character != slow.Target.RootCharacter || state.Lifetime.Generation != slow.Target.RootGeneration ||
            state.Lifetime.SelectionEpoch != slow.Target.RootSelectionEpoch || slow.Lease is not { } lease ||
            now.Boot != slow.Boot || now.Frequency != slow.Frequency || now.Timestamp < slow.LastTimestamp ||
            now.Timestamp < lease.Started || now.Timestamp >= lease.Ends)
            return false;
        code = "metric_slow_frame_boundary";
        if (boundary.Lifetime != state.Lifetime || boundary.AcceptedFrame == 0 ||
            boundary.AcceptedFrame <= state.LastAcceptedFrame || state.Revision == ulong.MaxValue)
            return false;
        var route = state.Route;
        code = "metric_slow_moving_map8_required";
        if (route is null || route.Navigation.Map.MobileMapId != 8) return false;
        var position = state.Position; var facing = state.Facing; int index = state.WaypointIndex;
        double remaining = FrameBudget, used = 0;
        // Same finite provider waypoint/segment algorithm as MetricAction.
        // One source-selected accepted callback consumes one 85% budget only.
        while (route is not null && remaining > 0)
        {
            var target = route.Waypoints[index]; double distance = MetricPoint.Distance(position, target);
            if (distance == 0)
            {
                if (++index == route.Waypoints.Count) { route = null; index = 0; }
                continue;
            }
            double dx = (target.X - position.X) / distance, dz = (target.Z - position.Z) / distance;
            facing = new(dx, dz); double take = Math.Min(distance, remaining);
            var next = take == distance ? target : new MetricPoint(position.X + dx * take, position.Z + dz * take);
            if (!next.IsValid || !route.Navigation.ContainsSegment(position, next))
            { code = "metric_slow_step_not_walkable"; return false; }
            position = next; used += take; remaining -= take;
            if (take == distance && ++index == route.Waypoints.Count) { route = null; index = 0; }
        }
        var proposed = new MetricState(state.Lifetime, checked(state.Revision + 1), boundary.AcceptedFrame,
            state.LastCommandSequence, position, facing, route, index);
        plan = new(MetricPlanKind.AcceptedCallback, state, proposed, used); code = ""; return true;
    }
}
