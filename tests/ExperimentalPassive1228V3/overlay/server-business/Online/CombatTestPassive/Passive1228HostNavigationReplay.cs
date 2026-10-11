using System.Diagnostics.CodeAnalysis;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.CombatTestPassive;

// Re-executes the original native navigation kernel against independently captured
// Q16 positions and accepted destinations. A claimed displacement/budget is never
// sufficient. Only the real admission producer can supply a new route.
internal sealed class Passive1228HostNavigationReplay
{
    private readonly AdventureMapCatalog maps;
    private readonly Queue<Vec3> waypoints=[];
    private AdventurePosition? position;
    private long generation;
    private string session;
    private long sequence;
    private (double X,double Z) destination;
    internal Passive1228HostNavigationReplay(AdventureMapCatalog maps,Passive1228HostCanonical initial)
    {
        this.maps=maps;Need(!initial.Movement.Moving,"initial_stopped");
        session=initial.Movement.Session;sequence=initial.Movement.Sequence;
        destination=(initial.Movement.X,initial.Movement.Z);
    }
    internal void Apply(Passive1228HostSourceRecord r)
    {
        var before=r.Before;var after=r.After;var b=before.Movement;var a=after.Movement;
        Need(b.Session==session&&b.Sequence==sequence&&before.Context.Map==after.Context.Map,"before_owner");
        if(r.Kind==Passive1228HostSourceKind.CapacityStop)
        {
            var q=r.CapacityStop!;
            Need(position is not null&&position.Value==q.Position&&b.Moving&&waypoints.Count>0&&
                q.BeforeRouteGeneration==generation&&q.AfterRouteGeneration==checked(generation+1)&&
                q.OriginalWaypoints.SequenceEqual(waypoints)&&q.NavigationSha256==maps.Descriptor(before.Context.Map).NavigationSha256,
                "capacity_stop_existing_route");
            generation=q.AfterRouteGeneration;waypoints.Clear();
            var point=AdventureMapCatalog.Project(position.Value);destination=(point.X,point.Z);
        }
        else if(r.Kind==Passive1228HostSourceKind.MovementAdmission)
        {
            var q=r.MovementAdmission!;var actual=q.StartPosition;
            Need(actual.Map==before.Context.Map&&maps.Contains(actual)&&AdventureMapCatalog.Project(actual)==q.ActualStart&&
                q.ActualStart.X==b.X&&q.ActualStart.Y==0&&q.ActualStart.Z==b.Z&&(position is null||position.Value==actual),"admission_origin");
            var request=(AdventureMovementCommand?)q.Move??q.Stop!;var descriptor=maps.Descriptor(actual.Map);
            Need(request.Version==1&&request.PolicyId==descriptor.PolicyId&&request.PolicyVersion==descriptor.PolicyRevision&&
                q.NavigationSha256==descriptor.NavigationSha256&&q.RouteGeneration>generation,"original_policy_and_generation");
            waypoints.Clear();position=actual;generation=q.RouteGeneration;
            if(q.Move is{} move)
            {
                Need(maps.TryPlan(actual,move.TargetX,move.TargetZ,out var plan,out _)&&plan is not null,"original_plan_rejected");
                Need(plan.Destination==q.PlannedDestination&&plan.Waypoints.SequenceEqual(q.PlannedWaypoints),"original_plan_mismatch");
                foreach(var p in plan.Waypoints)waypoints.Enqueue(p);destination=(plan.Destination.X,plan.Destination.Z);
            }
            else destination=(q.ActualStart.X,q.ActualStart.Z);
            sequence=request.Sequence;
        }
        else
        {
            var q=r.Movement!;
            Need(position is not null&&waypoints.Count>0&&b.Moving&&q.Session==session&&q.Sequence==sequence&&
                q.RouteGeneration==generation&&q.NavigationSha256==maps.Descriptor(before.Context.Map).NavigationSha256,"checkpoint_route");
            double budget=q.ConsumedSeconds*AdventureNavigation.Speed;
            for(int i=0;i<q.Segments.Count;i++)
            {
                var s=q.Segments[i];Need(waypoints.Count>0&&s.FromPosition==position.Value&&
                    s.Waypoint==waypoints.Peek()&&s.From==AdventureMapCatalog.Project(position.Value)&&
                    Math.Abs(s.BudgetBefore-budget)<=1e-8,"step_source");
                var step=maps.TryAdvance(position.Value,waypoints.Peek(),budget);
                double used=AdventureNavigation.Distance(AdventureMapCatalog.Project(position.Value),AdventureMapCatalog.Project(step.Position));
                Need(step.Code.Length==0&&s.Code==step.Code&&step.Position==s.ToPosition&&
                    s.To==AdventureMapCatalog.Project(step.Position)&&s.Reached==step.Reached&&Math.Abs(used-s.DistanceUsed)<=1e-8,
                    "original_step_mismatch");
                position=step.Position;budget=Math.Max(0,budget-used);if(step.Reached)waypoints.Dequeue();
                Need(i==q.Segments.Count-1||step.Changed||step.Reached,"invalid_extra_step");
            }
            // A producer may stop only at the same bounded per-tick work/budget
            // endpoint as the original scheduler, never hide unused route motion.
            Need(waypoints.Count==0||budget<=.0001||q.Segments.Count==AdventureNavigation.MaximumTickWaypoints||
                q.Segments[^1].FromPosition==q.Segments[^1].ToPosition,"truncated_checkpoint");
        }
        Need(position is not null&&a.Session==session&&a.Sequence==sequence&&a.X==AdventureMapCatalog.Project(position.Value).X&&
            a.Z==AdventureMapCatalog.Project(position.Value).Z&&a.Moving==(waypoints.Count>0),"after_route");
        if(waypoints.Count==0)
        {var point=AdventureMapCatalog.Project(position.Value);destination=(point.X,point.Z);}
        Need(a.DestinationX==destination.X&&a.DestinationZ==destination.Z,"after_destination");
    }
    internal void Observe(Passive1228HostSourceRecord r)
    {
        if(r.Before.Context.Map!=r.After.Context.Map||r.Before.Movement.Session!=r.After.Movement.Session||
            r.Kind==Passive1228HostSourceKind.Lifecycle&&!r.After.Context.Online)
        {
            Need(!r.After.Movement.Moving,"boundary_stopped");waypoints.Clear();position=null;generation=0;
            session=r.After.Movement.Session;sequence=r.After.Movement.Sequence;
            destination=(r.After.Movement.X,r.After.Movement.Z);
        }
        else Need(r.Before.Movement==r.After.Movement,"unrecorded_route_change");
    }
    private static void Need([DoesNotReturnIf(false)]bool valid,string code)
    {if(!valid)throw new InvalidDataException("passive1228_navigation_"+code);}
}
