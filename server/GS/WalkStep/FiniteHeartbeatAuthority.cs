using System.Collections.ObjectModel;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkDispatch;
using Jianxia2.Server.GS.IdleContinuation;
using Jianxia2.Server.GS.HeartbeatMaintenance;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    /// <summary>NEW explicit CURRENT observation import; this is not native606d74 or
    /// template initialization. The caller must have observed both exact values on this
    /// live root. Fresh construction alone cannot authorize an owner-link observation.</summary>
    public void ImportFiniteHeartbeatCurrentObservation(Recovered_NpcFreshConstruction observedAttributeOwner,
        int observedTemplate14D0,long expectedRevision,string provenance)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(provenance);
        lock(state.Gate)
        {
            RefuseReentry(); RequireLiveHeldBinding();
            if(heldRoot is null || !ReferenceEquals(heldRoot,observedAttributeOwner) || revision!=expectedRevision)
                throw new InvalidOperationException("Exact current held owner/revision required.");
            if(revision==long.MaxValue)throw new OverflowException("Revision exhausted.");
            heldRoot.NewImportFiniteHeartbeatObservation(owner,observedTemplate14D0,observedAttributeOwner);
            pending=null;revision++;
        }
    }

    /// <summary>Opt-in actual finite ordinary heartbeat. One accepted source frame and
    /// one nonreentrant owner gate span prefix/action/maintenance/tail. Stage preflights
    /// are NEW safety policy; unsupported later stages retain committed earlier stages.</summary>
    public FiniteHeartbeatResult ContinueHeldFiniteHeartbeatAndApply(AcceptedCoreFrame frame,FiniteHeartbeatObservations observations,Action<OrdinaryNpcDeathEvent>? onDeath=null)
    {
        if(metric is not null)throw new InvalidOperationException("Metric owner requires named metric heartbeat.");
        return ContinueHeartbeatCore(frame,observations,onDeath);
    }
    private FiniteHeartbeatResult ContinueHeartbeatCore(AcceptedCoreFrame frame,FiniteHeartbeatObservations observations,Action<OrdinaryNpcDeathEvent>? onDeath=null)
    {
        ArgumentNullException.ThrowIfNull(frame);ArgumentNullException.ThrowIfNull(observations);
        lock(state.Gate)
        {
            Enter();
            HeldPrefixResult? prefix=null;IdlePlan? idle=null;MaintenancePlan? maintenance=null;
            var trace=new List<FiniteHeartbeatTrace>();
            var stage=FiniteHeartbeatDisposition.UnsupportedPrefixOrAction;
            FiniteHeartbeatResult Finish(FiniteHeartbeatDisposition disposition,uint pc,string reason)=>
                new(disposition,pc,reason,prefix,idle,maintenance,trace.AsReadOnly(),Capture());
            try
            {
                Need(heldRoot is not null && registrationLive && !heldDisposed,0,"Live held binding required.");
                Need(ReferenceEquals(observations.RootLifetime,heldRoot) && observations.ExpectedRevision==revision &&
                    !string.IsNullOrWhiteSpace(observations.Provenance),0,"Pre-invocation lifetime/revision/provenance mismatch.");
                if(revision>long.MaxValue-8)throw new OverflowException("Revision reservation exhausted before full invocation.");
                ReserveMetricFrame(frame);
                prefix=ContinueHeldPrefixCore(frame,true,onDeath,observations.GlobalAiTimeout126F94);
                if(prefix.Disposition==HeldPrefixDisposition.SourceReturned)
                    return Finish(FiniteHeartbeatDisposition.SourceReturned,prefix.BoundaryPc,prefix.Reason);
                if(prefix.Disposition==HeldPrefixDisposition.UnsupportedDispatchOrAction &&
                    prefix.Command?.Preparation.DispatchVisit is { ActionStatus:ActionStatus.Unsupported,
                        Boundary:{ PC:0x5bc880,Kind:UnsupportedKind.IdleRegeneration } })
                {
                    stage=FiniteHeartbeatDisposition.UnsupportedIdle;
                    idle=FiniteIdleContinuation.PlanAt5bc85e(state.Data);
                    if(!idle.CanApply)throw new FiniteHeartbeatStop(idle.Boundary!.PC,idle.Boundary.Reason);
                    Need(IdleCommitPreparation.TryPrepare(idle,state.Data,out var commits),0x5bc85e,"Idle preparation changed.");
                    var validatedIdle=ValidateIdlePreparedStage(commits);
                    foreach(var commit in validatedIdle.Commits) {state.Data=commit.RootAfter;trace.Add(new(commit.Effect.PC,"idle.commit",-1));}
                    revision++;
                }
                else if(prefix.Disposition!=HeldPrefixDisposition.TailPending5aaada)
                    return Finish(FiniteHeartbeatDisposition.UnsupportedPrefixOrAction,prefix.BoundaryPc,prefix.Reason);
                stage=FiniteHeartbeatDisposition.UnsupportedMaintenance;
                if((ReadHeld(0x1448,4,0x5aaada)&0x80)!=0)
                {
                    Need(ordinaryDeathEnabled && (state.Data.Flags138.Value&2)!=0 && state.Data.Action140.Value is 5 or 6,
                        0x5aaada,"Flag80 skip requires the admitted ordinary death owner.");
                    trace.Add(new(0x5aaada,"source.flag80.skip-maintenance",0x1448));
                    stage=FiniteHeartbeatDisposition.UnsupportedOuterTail;
                    uint deathReturn=ApplyFiniteOuterTail(observations,trace);
                    return Finish(FiniteHeartbeatDisposition.SourceReturned,deathReturn,"Finite ordinary death action/tail returned after source notification opportunity.");
                }
                // Source32 counter is explicitly reinterpreted signed for signed native idiv.
                int sourceFrame=unchecked((int)(uint)frame.Context.Frame);
                var observed=CaptureMaintenance(observations);
                var preparation=FiniteMaintenance.Prepare(state.Data,observed,sourceFrame);
                if(preparation.Plan is null)throw new FiniteHeartbeatStop(preparation.Boundary!.PC,preparation.Boundary.Reason);
                maintenance=preparation.Plan;
                var prepared=MaintenanceCommitPreparation.Prepare(maintenance,state.Data,observed,sourceFrame);
                Need(prepared is not null,0x5afb1a,"Maintenance preparation changed.");
                var validatedMaintenance=ValidateMaintenancePreparedStage(prepared!.Writes);
                foreach(var write in validatedMaintenance.Writes)
                {
                    switch(write.Effect.Target)
                    {
                        case MaintenanceTarget.Attribute:
                        case MaintenanceTarget.Flags1448:state.Data=write.RootAfter;break;
                        case MaintenanceTarget.Counter18D4:heldRoot!.NewWriteMaintenanceCounter18D4(owner,write.Counter18D4After);break;
                        case MaintenanceTarget.Word18B4:heldRoot!.NewWriteMaintenanceWord18B4(owner,write.Word18B4After);break;
                        default:throw new InvalidOperationException("Unvalidated maintenance target.");
                    }
                    trace.Add(new(write.Effect.PC,"maintenance.commit",write.Effect.Index,write.Effect.After));
                }
                revision++;
                stage=FiniteHeartbeatDisposition.UnsupportedOuterTail;
                uint returnPc=ApplyFiniteOuterTail(observations,trace);
                return Finish(FiniteHeartbeatDisposition.SourceReturned,returnPc,"Finite ordinary source return; no admission or live-host readiness claim.");
            }
            catch(FiniteHeartbeatStop stop)
            {trace.Add(new(stop.PC,"unsupported",-1));return Finish(stage,stop.PC,stop.Message);}
            finally {busy=false;}
        }
    }
    private sealed class FiniteHeartbeatStop(uint pc,string reason):Exception(reason) {internal uint PC=>pc;}
    private static void Need(bool condition,uint pc,string reason)
    {if(!condition)throw new FiniteHeartbeatStop(pc,reason);}
    private static T K<T>(Known<T> value,uint pc,string name)
    {Need(value.IsKnown,pc,"Unknown "+name);return value.Value;}
    private ulong ReadHeld(int offset,int width,uint pc)
    {Need(heldRoot!.NewTryReadScalar(owner,offset,width,out ulong value),pc,$"Unknown held field +{offset:x}");return value;}
    private Known<int> D(int offset)=>Known<int>.Of(unchecked((int)(uint)ReadHeld(offset,4,0x5afb1a)));
    private MaintenanceObservations CaptureMaintenance(FiniteHeartbeatObservations o)
    {
        ulong address=K(o.RootAddress,0x5afb1a,"root address");
        Need(address!=0 && address<=ulong.MaxValue-Recovered_NpcFreshConstruction.RepresentedExtent,0x5afb1a,"Root address range invalid.");
        Known<ulong> P(int offset)
        {Need(heldRoot!.NewTryReadPointerAddress(owner,offset,address,out var value),0x5afb1a,$"Unknown actual pointer +{offset:x}");return Known<ulong>.Of(value);}
        VectorHeader V(int offset)=>new(P(offset),P(offset+8),P(offset+16));
        ListHeader L(int offset)=>new(P(offset+8),P(offset+16),P(offset+32),P(offset+40));
        MaintenancePlayer? player=null;
        if((K(state.Data.Flags138,0x4b9eee,"flags138")&0x200)!=0)
        {
            var p=ResolveFinitePlayer(o);
            player=new(){Index13C=p.Index13C,PoolCount=p.PoolCount,ExpectedPlayerLifetime=p.PlayerLifetime,
                PoolSlotPlayerLifetime=p.PoolSlotPlayerLifetime,Field6008=p.Field6008,Field6010=p.Field6010};
        }
        return new()
        {
            RootLifetime=heldRoot!,Revision=revision,Provenance=o.Provenance,RootAddress=o.RootAddress,
            Field138C=Known<short>.Of(unchecked((short)ReadHeld(0x138c,2,0x5afb1a))),
            FieldD2=Known<byte>.Of((byte)ReadHeld(0xd2,1,0x5afb1a)),FieldF24=D(0xf24),Field14D0=D(0x14d0),
            Target12B8=D(0x12b8),Target12BC=D(0x12bc),Target12C0=D(0x12c0),Counter18D4=D(0x18d4),
            Word18B4=Known<ushort>.Of((ushort)ReadHeld(0x18b4,2,0x5afb1a)),GlobalR12EF08=o.GlobalR12EF08,Player=player,
            Collections=new(){RootLifetime=heldRoot!,ObservedRevision=revision,Provenance=o.Provenance,
                RingA50=new(P(0xa50),P(0xa58)),VectorA78=V(0xa78),VectorA90=V(0xa90),VectorAA8=V(0xaa8),
                ListC58=L(0xc58),ListC88=L(0xc88),TreeAC0=new(D(0xac8),P(0xad0),P(0xad8),P(0xae0),P(0xae8))}
        };
    }
    private FiniteHeartbeatPlayerObservations ResolveFinitePlayer(FiniteHeartbeatObservations o)
    {
        var p=o.Player;Need(p is not null,0x5ffb94,"Current player observations missing.");
        int index=K(state.Data.OwnerIndex,0x5ffb94,"canonical13c"), count=K(p!.PoolCount,0x4d4f3c,"player pool count");
        Need(index==K(p.Index13C,0x5ffb94,"observed13c") && index>=0 && index<count && p.PlayerLifetime is not null &&
            ReferenceEquals(p.PlayerLifetime,p.PoolSlotPlayerLifetime),0x4d4f3c,"Bounded player slot/lifetime mismatch.");
        return p;
    }
}
