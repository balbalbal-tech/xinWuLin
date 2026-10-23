using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkDispatch;

namespace Jianxia2.Server.GS.WalkStep;

/// <summary>NEW managed finite command-boundary owner. One WalkState.Data and one owned region.
/// It never creates a frame, ticks a heartbeat, samples regions, or admits an actor.</summary>
public sealed partial class FiniteWalkAuthority
{
    private readonly WalkState state;
    private readonly object owner=new();
    private readonly OwnedWalkWorld world;
    private WalkRootSeed root;
    private OwnedWalkEstablishmentResolver resolver;
    private long revision;
    private Known<int> triggerCache;
    private bool busy;
    private PendingWalk? pending;
    private sealed record PendingWalk(WalkApplyTicket Ticket,StepPlan Plan,WalkVisitResult Visit,
        WalkAuthoritySnapshot Snapshot,WalkRootSeed Observations);
    public FiniteWalkAuthority(WalkState state,WalkWorldSeed world,WalkRootSeed root):this(state,world,root,null){}
    private FiniteWalkAuthority(WalkState state,WalkWorldSeed world,WalkRootSeed root,Recovered_NpcFreshConstruction? held,OwnedWalkWorld? sharedView=null,bool pendingRegistration=false)
    {
        ArgumentNullException.ThrowIfNull(state); ArgumentNullException.ThrowIfNull(world); ArgumentNullException.ThrowIfNull(root);
        ArgumentException.ThrowIfNullOrWhiteSpace(root.Identity); ArgumentException.ThrowIfNullOrWhiteSpace(root.Basis);
        if(root.Revision<0) throw new ArgumentOutOfRangeException(nameof(root));
        this.state=state; this.root=root with { }; revision=root.Revision; triggerCache=root.TriggerCache110C;
        // Allocate before either exclusive claim. A failed second-state claim never consumes the seed.
        this.world=sharedView??new OwnedWalkWorld(world.Initial);
        resolver=new OwnedWalkEstablishmentResolver(state,owner,this.root);
        // Prepare the bridge and its delegate before any exclusive ownership commit.
        // No allocation or user callback remains after the first claim below.
        var heldBridge=held is null?null:new HeldCurrentBridge(this);
        lock(state.Gate) lock(world.ClaimGate)
        {
            if(world.Owner is not null) throw new InvalidOperationException("World seed already bound to an authority.");
            if(held is not null)
            {
                held.NewAssertUnclaimed();
                if(!ReferenceEquals(held.NewHeldQueue,state.Queue))throw new InvalidOperationException("Held FIFO differs from state FIFO.");
            }
            state.ClaimOwner(owner); world.Owner=owner;
            if(held is not null)
            {
                held.NewClaimCurrentAuthority(heldBridge!);
                heldRoot=held;registrationLive=!pendingRegistration;
            }
        }
    }
    public Recovered_RawCommandStoreResult Enqueue(Recovered_RawNpcCommand command)
    { lock(state.Gate) { RefuseReentry(); RequireLiveHeldBinding(); if(metric is not null)throw new InvalidOperationException("Metric commands require typed metadata."); return state.Queue.Recovered_StoreRaw(command); } }
    public WalkAuthoritySnapshot Snapshot()
    { lock(state.Gate) { RefuseReentry(); RequireLiveHeldBinding(); return Capture(); } }
    public WalkPreparation PrepareAtCommandBoundary(AcceptedCoreFrame frame,CommandBoundaryEvidence boundary)
    {
        lock(state.Gate)
        {
            Enter();
            try { RequireUnboundBoundary(); return Prepare(frame,boundary); }
            catch { pending=null; throw; }
            finally { busy=false; }
        }
    }
    public WalkApplyResult Apply(WalkApplyTicket? ticket)
    {
        lock(state.Gate)
        {
            Enter();
            try { RequireUnboundBoundary(); return ApplyCore(ticket); }
            catch { pending=null; throw; }
            finally { busy=false; }
        }
    }
    public WalkFrameResult ContinueAndApplyAtCommandBoundary(AcceptedCoreFrame frame,CommandBoundaryEvidence boundary)
    {
        lock(state.Gate)
        {
            Enter();
            try
            {
                RequireUnboundBoundary();
                var preparation=Prepare(frame,boundary);
                return new(preparation,preparation.Ticket is null?null:ApplyCore(preparation.Ticket));
            }
            catch { pending=null; throw; }
            finally { busy=false; }
        }
    }
    private WalkPreparation Prepare(AcceptedCoreFrame frame,CommandBoundaryEvidence? boundary,ReachedCommandBoundary? reached=null)
    {
        pending=null; // Even an unsupported later visit supersedes older work.
        ArgumentNullException.ThrowIfNull(frame);
        if(reached is null) ArgumentNullException.ThrowIfNull(boundary);
        if(revision>long.MaxValue-2) throw new OverflowException("Root revision exhausted before dispatch/commit.");
        state.AssertOwner(owner);
        if(state.Queue.Count>0 && state.Queue.MutationVersion==long.MaxValue)
            throw new OverflowException("FIFO mutation version exhausted before dispatch.");
        var dispatchWorld=world.Capture();
        resolver.Begin(new object(),dispatchWorld);
        WalkVisitResult visit;
        // Reserve/consume the dispatch revision even if a source prefix later becomes unsupported.
        revision++;
        try { visit=reached is null ? WalkDispatcher.DispatchOwned(frame,state,boundary!,owner,resolver) : WalkDispatcher.DispatchReached(frame,state,reached,owner,resolver,metricAdapter); }
        finally { resolver.End(); }
        if(visit.ActionStatus!=ActionStatus.Unsupported || visit.Boundary is not { Kind:UnsupportedKind.ActionStep, PC:0x5bbd96 } || visit.Trace.Count==0)
            return new(visit,null,null,resolver.LastResolution);
        if(metric is not null)throw new InvalidOperationException("Metric mode cannot enter native stepping.");
        var expected=visit.Trace[^1].Snapshot;
        var captured=Capture(expected);
        var evidence=new WalkStepEvidence
        {
            DispatchVisit=visit,RootIdentity=root.Identity,RootRevision=revision,
            WorldIdentity=captured.World.Identity,WorldRevision=captured.World.Revision,Basis=root.Basis,
            RootPoolIndex0C=root.RootPoolIndex0C,PoolCount=root.PoolCount,PoolSlotRootIdentity=root.PoolSlotRootIdentity,
            ContextOwnerRootIdentity=root.ContextOwnerRootIdentity,OwnsCurrentOccupancy=root.OwnsCurrentOccupancy,
            TriggerCache110C=triggerCache
        };
        var plan=FiniteWalkStep.PlanAt5bbd96(expected,captured.World,evidence);
        if(!plan.CanApply) return new(visit,plan,null,resolver.LastResolution);
        var ticket=new WalkApplyTicket(owner,plan,visit,captured);
        pending=new(ticket,plan,visit,captured,root with { });
        return new(visit,plan,ticket,resolver.LastResolution);
    }
    private WalkApplyResult ApplyCore(WalkApplyTicket? ticket)
    {
        if(metric is not null)throw new InvalidOperationException("Metric mode cannot apply native plans.");
        WalkApplyResult Rejected(WalkApplyDisposition disposition)=>new(disposition,Capture());
        if(ticket is null) return Rejected(WalkApplyDisposition.Unsupported);
        if(!ReferenceEquals(ticket.Owner,owner)) return Rejected(WalkApplyDisposition.ForeignTicket);
        if(ticket.Consumed) return Rejected(WalkApplyDisposition.AlreadyConsumed);
        if(pending is null || !ReferenceEquals(pending.Ticket,ticket)) return Rejected(WalkApplyDisposition.Superseded);
        if(!ReferenceEquals(pending.Plan,ticket.Plan) || !ReferenceEquals(pending.Visit,ticket.Visit) ||
            !ReferenceEquals(pending.Snapshot,ticket.Captured)) return Rejected(WalkApplyDisposition.InvalidEffects);
        var plan=ticket.Plan;
        var captured=ticket.Captured;
        if(!plan.CanApply) return Rejected(WalkApplyDisposition.Unsupported);
        if(!ReferenceEquals(plan.BoundarySnapshot,captured.Root) || !ReferenceEquals(plan.BoundaryWorld,captured.World) || ticket.Visit.Trace.Count==0 ||
            !ReferenceEquals(ticket.Visit.Trace[^1].Snapshot,captured.Root) ||
            plan.Frame!=ticket.Visit.Frame || plan.ExpectedRoot.QueueCount!=captured.Root.QueueCount ||
            plan.RootIdentity!=root.Identity || plan.ExpectedRootRevision!=captured.RootRevision ||
            plan.WorldIdentity!=captured.World.Identity || plan.ExpectedWorldRevision!=captured.World.Revision)
            return Rejected(WalkApplyDisposition.InvalidEffects);
        state.AssertOwner(owner);
        var current=state.ReadOwned(owner);
        if(root!=pending.Observations || revision!=captured.RootRevision || !WalkRootComparison.Equal(current,captured.Root) ||
            triggerCache!=captured.TriggerCache110C || !WalkRootComparison.Equal(plan.ExpectedRoot,captured.Root))
            return Rejected(WalkApplyDisposition.StaleRoot);
        if(!world.Matches(captured.World)) return Rejected(WalkApplyDisposition.StaleWorld);
        var queue=state.Queue.Capture();
        if(queue.MutationVersion!=captured.QueueMutationVersion || queue.Count!=captured.Root.QueueCount ||
            queue.RawHeadIndex!=captured.QueueHeadIndex || !queue.Pending.SequenceEqual(captured.PendingCommands))
            return Rejected(WalkApplyDisposition.StaleQueue);
        if(!WalkEffectValidation.TryValidate(plan,current,triggerCache,captured.World,out var validated,out _) || validated is null)
            return Rejected(WalkApplyDisposition.InvalidEffects);
        // Validation is allocation-only in this owner profile; retain a final ABA fence before writes.
        if(state.Queue.MutationVersion!=captured.QueueMutationVersion)
            return Rejected(WalkApplyDisposition.StaleQueue);
        if(revision==long.MaxValue) throw new OverflowException("Root revision exhausted before commit.");
        world.ReserveRevision(validated.HasWorldWrites);
        // Prevalidation allocated every intermediate root and checked every bounded byte. No
        // source kernel, terrain query, external callback or observer executes in this commit.
        foreach(var commit in validated.Commits)
        {
            if(commit.RootAfter is not null) state.ApplyPreparedRootEffects(owner,commit.RootAfter);
            if(commit.Occupancy is { } occupancy) world.CommitByte(occupancy.RegionByteOffset,occupancy.After);
            if(commit.TriggerAfter is { } cache) triggerCache=cache;
        }
        revision++; world.CommitRevision(validated.HasWorldWrites);
        ticket.Consumed=true; pending=null;
        return new(WalkApplyDisposition.Applied,Capture());
    }
    private WalkAuthoritySnapshot Capture(WalkSnapshot? exactBoundary=null)
    {
        var queue=state.Queue.Capture();
        return new(exactBoundary??state.Snapshot(),metric is null||ordinaryWanderPoint is not null?world.Capture():UnavailableNativeWorld(),revision,triggerCache,
            queue.MutationVersion,queue.RawHeadIndex,Array.AsReadOnly(queue.Pending.ToArray()));
    }
    private void RefuseReentry()
    { if(busy || state.Visiting) throw new InvalidOperationException("Authority is nonreentrant."); }
    private void Enter() { RefuseReentry(); busy=true; }
}
