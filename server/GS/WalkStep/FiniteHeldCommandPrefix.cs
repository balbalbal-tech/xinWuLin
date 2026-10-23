using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    private Recovered_NpcFreshConstruction? heldRoot;
    private bool registrationLive,heldDisposed;

    /// <summary>NEW single-owner binding of supplied CURRENT observations to a real held
    /// root and its existing queue. This does not prove player admission or registration.
    /// The host is responsible for the observations' real producers and for invalidating
    /// this binding before removal. No source timer or frame stamp is imported/overwritten.</summary>
    public static FiniteWalkAuthority BindHeldRoot(Recovered_NpcFreshConstruction heldRoot,
        WalkInitialState currentObservations,WalkWorldSeed world,WalkRootSeed root,HeldCurrentObservationImport? observationImport=null)
    {
        ArgumentNullException.ThrowIfNull(heldRoot);ArgumentNullException.ThrowIfNull(currentObservations);
        ArgumentNullException.ThrowIfNull(world);ArgumentNullException.ThrowIfNull(root);
        var queue=heldRoot.NewHeldQueue;
        lock(queue.SyncRoot)
        {
            heldRoot.NewAssertUnclaimed();
            if(!currentObservations.SourceId.IsKnown || currentObservations.SourceId.Value==0 ||
                heldRoot.CurrentIdentityAt08!=currentObservations.SourceId.Value ||
                !root.RootPoolIndex0C.IsKnown || heldRoot.CurrentIndexAt0c!=root.RootPoolIndex0C.Value ||
                root.RootPoolIndex0C.Value<=0 || !root.PoolCount.IsKnown || root.RootPoolIndex0C.Value>=root.PoolCount.Value ||
                !root.PoolSlotRootIdentity.IsKnown || root.PoolSlotRootIdentity.Value!=root.Identity ||
                !root.ContextOwnerRootIdentity.IsKnown || root.ContextOwnerRootIdentity.Value!=root.Identity ||
                !ReferenceEquals(heldRoot.CurrentOwnerAt118,heldRoot) ||
                !root.OwnsCurrentOccupancy.IsKnown || !root.OwnsCurrentOccupancy.Value)
                throw new InvalidOperationException("NEW held-root identity, slot, context-owner or occupancy binding is not established.");
            if(currentObservations.Location.IsKnown &&
                (currentObservations.Location.Value.Map!=world.Initial.Map || currentObservations.Location.Value.Region!=world.Initial.Region))
                throw new InvalidOperationException("NEW held-root region does not match the world seed.");
            if(currentObservations.Attributes.Keys.Any(i=>i<0 || i>=0x7cc/4))
                throw new ArgumentException("Source scalar attribute range exceeded.",nameof(currentObservations));
            if(observationImport is not null)ArgumentException.ThrowIfNullOrWhiteSpace(observationImport.Basis);
            // Reconcile before claiming either state or world. A temporary view reads
            // immutable candidate observations only and never writes the held root.
            var candidateState=new WalkState(queue,currentObservations);
            if(observationImport is null)
                ReconcileHeldScalars(heldRoot,candidateState,root);
            return new FiniteWalkAuthority(candidateState,world,root,heldRoot);
        }
    }
    // Internal two-phase handle. No ordinary authority is returned while pending.
    internal sealed class PendingStationaryAuthority
    {
        private readonly FiniteWalkAuthority authority;
        private readonly NewSourceStationaryRegionOwner.PendingRegistration registration;
        private Recovered_NpcFreshConstruction.SourceStationaryRegionCapability? proof;
        private bool terminal;
        internal PendingStationaryAuthority(Recovered_NpcFreshConstruction held,WalkInitialState observed,
            WalkRootSeed seed,NewSourceStationaryRegionOwner.PendingRegistration registration)
        {
            registration.RequireExactRoot(held);
            var worldView=registration.BorrowWorld();
            if(seed.OwnsCurrentOccupancy!=Known<bool>.Of(false)||!observed.Location.IsKnown||
                observed.Kind15C!=Known<int>.Of(0)||observed.Action140!=Known<int>.Of(0)||
                held.CurrentIdentityAt08!=observed.SourceId.Value||held.CurrentIndexAt0c!=seed.RootPoolIndex0C.Value||
                !ReferenceEquals(held.CurrentOwnerAt118,held)||!registration.PoolResolves())
                throw new InvalidOperationException("Pending stationary exact root observations required.");
            var state=new WalkState(held.NewHeldQueue,observed);
            ReconcileHeldScalars(held,state,seed);
            authority=new(state,new WalkWorldSeed(worldView.Capture()),seed,held,worldView,true);
            this.registration=registration;
        }
        internal Jianxia2.Server.GS.IntrusiveLists.Recovered_KNode Materialize()
        {RequirePending();proof??=new(authority.heldRoot!,authority.owner);return authority.heldRoot!.NewMaterializeStationaryRegionNode(authority.owner,proof);}
        internal void ChangeCount(bool add)=>authority.heldRoot!.NewChangeSourceRegionNodeCount(authority.owner,add);
        internal void Sync()=>authority.heldRoot!.NewSyncSourceRegionNodeLinks(authority.owner);
        internal bool Matches(Jianxia2.Server.GS.IntrusiveLists.Recovered_KNode node)=>authority.heldRoot!.NewSourceRegionNodeMatches(authority.owner,node);
        internal FiniteWalkAuthority Commit()
        {
            RequirePending();registration.RequireCommittedFacts();
            if(authority.state.Data.Kind15C!=Known<int>.Of(0)||authority.state.Data.Action140!=Known<int>.Of(0)||authority.state.Queue.Count!=0)
                throw new InvalidOperationException("Stationary domain changed before commit.");
            var liveSeed=authority.root with {OwnsCurrentOccupancy=Known<bool>.Of(true)};
            var liveResolver=new OwnedWalkEstablishmentResolver(authority.state,authority.owner,liveSeed);
            authority.root=liveSeed;authority.resolver=liveResolver;
            authority.registrationLive=true;terminal=true;return authority;
        }
        internal void Abort()
        {if(terminal)throw new InvalidOperationException("Registration already committed.");authority.DisposeHeldRoot();terminal=true;}
        internal void Retire()
        {if(!terminal)throw new InvalidOperationException("Cannot retire pending registration.");authority.InvalidateHeldRegistration();}
        private void RequirePending()
        {if(terminal)throw new InvalidOperationException("Pending registration already terminal.");registration.RequireExactRoot(authority.heldRoot!);}
    }

    private static void ReconcileHeldScalars(Recovered_NpcFreshConstruction held,WalkState state,WalkRootSeed seed)
    {
        // Use the identical byte projector used by every bound current view.
        var bridge=new HeldCurrentBridge(state,new object(),()=>seed.TriggerCache110C);
        var before=held.CopyCurrentRange(0,Recovered_NpcFreshConstruction.RepresentedExtent);
        for(int offset=0;offset<before.Length;offset++)
        {
            // Queue projection is the actual existing queue, not imported observations.
            if(offset>=0x144c && offset<0x14c6)continue;
            if(!bridge.TryRead(offset,out var after))continue;
            var prior=before[offset];
            if(prior.IsKnown!=after.IsKnown || prior.Value!=after.Value || prior.ReferenceTag!=after.ReferenceTag || prior.ReferenceOffset!=after.ReferenceOffset)
                throw new InvalidOperationException($"Current observations differ at root+{offset:x}; explicit NEW observation import required.");
        }
    }
    private void RequireLiveHeldBinding()
    { if(heldRoot is not null && (!registrationLive || heldDisposed))throw new InvalidOperationException("Held-root registration is no longer live."); }
    private void RequireUnboundBoundary()
    { if(heldRoot is not null)throw new InvalidOperationException("Bound held roots require the real source prefix; caller evidence is not proof."); }

    /// <summary>NEW terminal registration invalidation. Call before removing the source
    /// slot or stable region membership. It is not a recovered native stale-ID branch.</summary>
    public void InvalidateHeldRegistration()
    {
        lock(state.Gate)
        {
            RefuseReentry();if(heldRoot is null)throw new InvalidOperationException("No held-root binding.");
            registrationLive=false;pending=null;RetireMetric();
        }
    }
    public void DisposeHeldRoot()
    {
        lock(state.Gate)
        {
            RefuseReentry();if(heldRoot is null)throw new InvalidOperationException("No held-root binding.");
            if(heldDisposed)return;
            registrationLive=false;pending=null;RetireMetric();heldRoot.NewDisposeOwned(owner);heldDisposed=true;
        }
    }

    /// <summary>Entry5aa094 -> finite positive alive prefix -> one dispatch/action on the
    /// SAME Data. Stops after callback at5aaada; it never runs the maintenance tail,
    /// accepts gameplay, advances a clock, or deduplicates an upstream region sampler.</summary>
    public HeldPrefixResult ContinueHeldPrefixAndApply(AcceptedCoreFrame frame)
    { if(metric is not null)throw new InvalidOperationException("Metric owner requires complete metric heartbeat.");return ContinueHeldPrefixCore(frame,false); }
    private HeldPrefixResult ContinueHeldPrefixCore(AcceptedCoreFrame frame,bool alreadyEntered,Action<OrdinaryNpcDeathEvent>? onDeath=null,Known<int> aiTimeout126F94=default)
    {
        ArgumentNullException.ThrowIfNull(frame);
        // NEW checked mapping. The accepted long host counter has no automatic native
        // wrap contract; reject an unrepresentable frame before any source mutation.
        if(frame.Context.Frame<1 || frame.Context.Frame>uint.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(frame),"Accepted frame has no admitted source uint32 representation.");
        uint sourceFrame=checked((uint)frame.Context.Frame);
        lock(state.Gate)
        {
            if(!alreadyEntered)Enter();
            var trace=new List<HeldPrefixObservation>(24);
            Recovered_HeldNpcHeartbeatResult? entry=null;
            HeldPrefixResult Finish(HeldPrefixDisposition kind,uint pc,string why,WalkFrameResult? command=null)
                =>new(kind,pc,entry,trace.AsReadOnly(),command,Capture(),why);
            void Mark(uint pc,string operation,int offset,ulong? bits)=>trace.Add(new(pc,operation,offset,bits));
            uint Read(uint pc,int offset)
            {
                if(!heldRoot!.NewTryReadScalar(owner,offset,4,out ulong bits))throw new PrefixStop(pc,"Unknown source field",offset);
                Mark(pc,"Read",offset,bits);return (uint)bits;
            }
            bool PointerNull(uint pc,int offset)
            {
                bool? result=heldRoot!.NewPointerIsNull(owner,offset);
                if(result is null)throw new PrefixStop(pc,"Unknown source pointer",offset);
                Mark(pc,result.Value?"ReadNullPointer":"ReadNonNullPointer",offset,null);return result.Value;
            }
            try
            {
                if(heldRoot is null)throw new InvalidOperationException("No held-root binding.");
                if(!registrationLive || heldDisposed)
                    return Finish(HeldPrefixDisposition.UnsupportedPrefix,0,"NEW live-registration owner guard rejected before source entry.");
                // Reserve enough revisions for prefix, dispatch and apply before source writes.
                if(revision>long.MaxValue-3)throw new OverflowException("Root revision exhausted before source prefix.");
                state.AssertOwner(owner);heldRoot.NewAssertAuthority(owner);
                pending=null;
                var invocation=new object();
                entry=heldRoot.New_EnterOwnedHeartbeat(owner,sourceFrame);
                if(entry.Value.StampWritten)revision++;
                if(entry.Value.ReachedSourceReturn)
                    return Finish(HeldPrefixDisposition.SourceReturned,(uint)entry.Value.BoundaryPc,entry.Value.Outcome.ToString());
                if(entry.Value.Outcome!=Recovered_HeldNpcHeartbeatOutcome.UnsupportedPositiveIndexBody)
                    return Finish(HeldPrefixDisposition.UnsupportedPrefix,(uint)entry.Value.BoundaryPc,entry.Value.Outcome.ToString());
                // Continue this exact invocation, never re-enter stamped5aa094.
                uint flags=Read(0x5aa8c2,0x1448);
                if((flags&0x200)!=0)return Finish(HeldPrefixDisposition.SourceReturned,0x5aaec4,"Source flags1448&200 return.");
                flags=Read(0x5aa8d9,0x1448);
                if((flags&0x10000000)!=0)
                {
                    if(unchecked((int)Read(0x5aa8ec,0x140))==5)
                        return Finish(HeldPrefixDisposition.SourceReturned,0x5aaec4,"Source special action5 return.");
                    throw new PrefixStop(0x5aa907,"Special action5 installer not recovered",-1);
                }
                uint counter=Read(0x5aa95b,0x18b0);
                uint next=unchecked(counter+1);
                state.Data=state.Data with {Counter18B0=Known<int>.Of(unchecked((int)next))};
                Mark(0x5aa968,"Write",0x18b0,next);
                int hp=unchecked((int)Read(0x5aa980,0x1c8));
                if(hp<=0)AdmitOrdinaryDeathAt5aa992(sourceFrame,Mark);
                if((Read(0x5aaa43,0x138)&2)==0)
                {
                    Mark(0x58b3a8,"StableGlobalFrame",0x1c,sourceFrame);
                    uint stamp=Read(0x58b3b3,0xef8);
                    uint period=Read(0x58b3bb,0xf14);
                    bool due=unchecked(sourceFrame-stamp)>period;
                    Mark(0x58b3c0,"UnsignedStrictGreater",-1,due?1u:0u);
                    if(due)
                    {
                        if(!PointerNull(0x58b3cb,0xfa0) && !PointerNull(0x58b3db,0xfb0))
                            ContinueHeldTable5CommonPrefix(sourceFrame,aiTimeout126F94,Mark);
                        Mark(0x58b427,"StableGlobalFrame",0x1c,sourceFrame);
                        heldRoot.NewWriteTimerStampAt58b432(owner,sourceFrame);
                        Mark(0x58b432,"Write",0xef8,sourceFrame);
                    }
                }
                if(ordinaryDeathEnabled && (state.Data.Action140.Value is 5 or 6 || state.Queue.Recovered_TryPeekRaw(out var deathHead) && deathHead.KindAt0x00==8))
                {
                    ContinueOrdinaryDeathDispatchAndAction(sourceFrame,Mark,onDeath);
                    Mark(0x5aaada,"PostActionTailPending",-1,null);
                    return Finish(HeldPrefixDisposition.TailPending5aaada,0x5aaada,"Finite ordinary death callback completed after source notification opportunity.");
                }
                var reached=new ReachedCommandBoundary(owner,heldRoot,invocation,state,frame,sourceFrame);
                if(!reached.Matches(owner,heldRoot,invocation,state,frame))throw new InvalidOperationException("Invocation binding lost.");
                Mark(0x5aaa6a,"ReachedCommand",-1,sourceFrame);
                if(nativeTable5Pair is not null && nativeTable5Pair.NewTryOriginal701ConsumerPrefix(this,reached,frame,Mark,out var nativeConsumer))
                {
                    if(nativeTable5Pair.NewTryOriginal701CurrentAdmission(this,nativeConsumer,Mark,out var admission))
                    {
                        if(nativeTable5Pair.NewTryOriginal701TargetResolution(this,admission,Mark,out var target))
                        {
                            if(nativeTable5Pair.NewTryOriginal701HandlerRandom(this,target,frame,Mark,out var handler))
                            {
                                if(nativeTable5Pair.NewTryOriginal701Cooldown(this,handler,frame,Mark,out var cooldown))
                                {
                                    if(nativeTable5Pair.NewTryOriginal701TargetAdmission(this,cooldown,Mark,out var skillEntry))
                                        return Finish(HeldPrefixDisposition.UnsupportedDispatchOrAction,skillEntry.BoundaryPc,skillEntry.Detail);
                                    return Finish(HeldPrefixDisposition.UnsupportedDispatchOrAction,cooldown.BoundaryPc,cooldown.Detail);
                                }
                                return Finish(HeldPrefixDisposition.UnsupportedDispatchOrAction,handler.BoundaryPc,handler.Detail);
                            }
                            return Finish(HeldPrefixDisposition.UnsupportedDispatchOrAction,target.BoundaryPc,target.Detail);
                        }
                        return Finish(HeldPrefixDisposition.UnsupportedDispatchOrAction,admission.BoundaryPc,admission.Detail);
                    }
                    return Finish(HeldPrefixDisposition.UnsupportedDispatchOrAction,nativeConsumer.BoundaryPc,nativeConsumer.Detail);
                }
                if(nativeTable5Pair?.NewOriginal701AwaitingConsumer(this)==true)
                    return Finish(HeldPrefixDisposition.UnsupportedDispatchOrAction,0x5aaa6a,"Original AI common loop completed; actual command3 FIFO consumer is not yet restored.");
                var preparation=Prepare(frame,null,reached);
                var apply=preparation.Ticket is null?null:ApplyCore(preparation.Ticket);
                var commandResult=new WalkFrameResult(preparation,apply);
                if(preparation.DispatchVisit.Boundary is not null && apply?.Disposition!=WalkApplyDisposition.Applied)
                    return Finish(HeldPrefixDisposition.UnsupportedDispatchOrAction,
                        preparation.Plan?.Unsupported?.PC ?? preparation.DispatchVisit.Boundary.PC,
                        preparation.Plan?.Unsupported?.Reason ?? preparation.DispatchVisit.Boundary.Reason,commandResult);
                // Source action was selected AFTER dispatch, exactly once. A successful
                // movement application only closes that callback, not5aaada's tail.
                Mark(0x5aaada,"PostActionTailPending",-1,null);
                return Finish(HeldPrefixDisposition.TailPending5aaada,0x5aaada,"Full heartbeat unsupported: post-action maintenance tail is pending.",commandResult);
            }
            catch(PrefixStop ex)
            { Mark(ex.PC,"Unsupported",ex.Offset,null);return Finish(HeldPrefixDisposition.UnsupportedPrefix,ex.PC,ex.Message); }
            finally {if(!alreadyEntered)busy=false;}
        }
    }
    private sealed class PrefixStop(uint pc,string reason,int offset):Exception(reason)
    { public uint PC { get; }=pc;public int Offset { get; }=offset; }
}
