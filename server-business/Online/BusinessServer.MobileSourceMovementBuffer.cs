using Jianxia2.MobileSourceMovementOrder;
using Jianxia2.MobileWorldProtocol;
using FrameCodec=Jianxia2.Shared.FrameCodec;
using Jianxia2.Server.GS.Lifecycle;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private readonly New_GlobalDrainClock _mobileMovementDrain=new();
    private long _mobileMovementMainObservations,_mobileMovementOuterObservations;
    private sealed record New_SourceWalkEnvelope(uint Uid,object Creation,New_DispatchProvenance Proof);
    // Bounded read-only evidence of this exact source lane, not a second event log.
    // Admission is distinct from write completion; the actual TCP consumer still
    // has to observe the matching packet before a test can claim it was delivered.
    internal sealed record SourceChaseAdmission(long Count,long PeerId,uint Uid,object Creation,object NpcRoot,
        long AcceptedFrame,ushort Opcode,long PeerAdmitted);
    private SourceChaseAdmission? _mobileLastSourceChaseAdmission;
    internal SourceChaseAdmission? InspectSourceChaseAdmission()
    {lock(_gate)return _mobileLastSourceChaseAdmission;}

    internal sealed record SourceMovementPeerSnapshot(long Id,long Admitted,long Written,long HeldAtAdmission,
        int ReservedFrames,int ReservedBytes,int PeakFrames,bool Closed,long ReleasedAtOpportunity,long ReleasedByBarrier);
    internal (bool Enabled,long Main,long Outer,byte Toggle,IReadOnlyList<SourceMovementPeerSnapshot> Peers) InspectSourceMovementBuffer()
    {
        lock(_gate)return(_mobileOptions?.EnableSourceMovementBuffer==true,_mobileMovementMainObservations,
            _mobileMovementOuterObservations,_mobileMovementDrain.OuterToggle,_peers.Values.Select(p=>p.SourceMovementSnapshot()).ToArray());
    }
    private void PublishSourceMovementMainTail(CoreBreatheResult result)
    {
        if(_mobileOptions?.EnableSourceMovementBuffer!=true)return;
        if(!Monitor.IsEntered(_gate)||!result.Advanced)throw new InvalidOperationException("source_buffer_main_owner");
        var observation=_mobileMovementDrain.AcceptedMainTail(result.Frame);
        _mobileMovementMainObservations++;
        foreach(var peer in _peers.Values)peer.ObserveSourceDrain(observation);
    }
    private void PublishSourceMovementOuterReturn(CoreBreatheResult result)
    {
        if(_mobileOptions?.EnableSourceMovementBuffer!=true)return;
        // Production SourceLoop calls only after normal accepted-tail return and
        // after releasing its main gate. No await/wait/socket operation here.
        lock(_gate)
        {
            if(_disposed||_stop.IsCancellationRequested)return;
            if(!result.Advanced)throw new InvalidOperationException("source_buffer_outer_not_accepted");
            var observation=_mobileMovementDrain.NormalAcceptedOuterReturn(result.Frame);
            _mobileMovementOuterObservations++;
            foreach(var peer in _peers.Values)peer.ObserveSourceDrain(observation);
        }
    }
    private static bool SourceMovementWanderProfile(MobileBootstrapOptions options)=>
        options.MobileMapId is 25 or 8&&options.Audience==MobileBootstrapAudience.GodotEquipmentCrossMapAdmission&&
        options.EnableCombatPractice&&options.EnableCombatWander&&options.EnableCombatDensity==options.EnableCombatDensityWander&&
        options.EnableCombatField==options.EnableCombatFieldWander&&(!options.EnableCombatField||options.EnableCombatDensity)&&
        !options.EnableCombatChase&&!options.EnableCombatDensityChase;
    private static bool SourceMovementSingleChaseProfile(MobileBootstrapOptions options)=>
        options.MobileMapId is 25 or 8&&options.Audience==MobileBootstrapAudience.GodotEquipmentCrossMapAdmission&&
        options.EnableCombatPractice&&options.EnableCombatWander&&options.EnableCombatRetaliation&&options.EnableCombatChase&&
        !options.EnableCombatDensity&&!options.EnableCombatDensityWander&&!options.EnableCombatField&&
        !options.EnableCombatFieldWander&&!options.EnableCombatDensityChase;
    private static bool SourceMovementPracticeProfile(MobileBootstrapOptions options)=>
        SourceMovementWanderProfile(options)||SourceMovementSingleChaseProfile(options);
    private void SendSourceWalkDemo(Peer peer,Packet packet,New_CanonicalCreatureState.WalkNotice notice)
    {
        if(_mobileOptions?.EnableSourceMovementBuffer!=true){SendMobile(peer,packet);return;}
        if(!MobileNpcWalkDemoEnabled)throw new InvalidOperationException("source_walk_demo_profile_required");
        SendProvenSourceMovement(peer,packet,notice);
    }
    private void SendSourceWander(Peer peer,Packet packet,New_CanonicalCreatureState.WalkNotice notice,MobileOrdinaryMapEntry entry)
    {
        // The actual source callback proves dispatch, not the NEW scheduler.
        // All NEW Chase stops and natural arrivals have no proof and keep the
        // immediate prefix barrier. A current Chase can only admit its walk215.
        if(_mobileOptions is not {EnableSourceMovementBuffer:true} options||!SourceMovementPracticeProfile(options)||
            !MobileCombatWanderTarget(notice.Guid.Uid)||notice.SourceDispatch is null)
        {SendMobile(peer,packet);return;}
        bool chaseOwned=MobileCombatChaseOwns(entry);
        if(chaseOwned&&
            (!SourceMovementSingleChaseProfile(options)||notice.Guid.Uid!=28732||packet.Opcode!=215||
             !MobileCombatChasePeerAccepted(peer,28732)||
             !_mobileChaseNpcOwners.TryGetValue(28732,out var held)||held.Chase is not {} chase||
             !ReferenceEquals(held.AttackerCreation,notice.CreationIdentity)||
             notice.SuccessfulCommand is not {} callback||!ReferenceEquals(chase.NpcRoot,callback.RootLifetime)))
        {SendMobile(peer,packet);return;}
        long admittedBefore=chaseOwned?peer.SourceMovementSnapshot().Admitted:0;
        SendProvenSourceMovement(peer,packet,notice);
        if(chaseOwned)
        {
            var admittedAfter=peer.SourceMovementSnapshot();
            // Failed admission, closing/revoked-ticket refusal or capacity failure
            // does not create this observation. No control or writer decision uses it.
            if(admittedAfter.Admitted>admittedBefore&&!admittedAfter.Closed&&!peer.IsClosing)
                _mobileLastSourceChaseAdmission=new((_mobileLastSourceChaseAdmission?.Count??0)+1,
                    peer.Id,notice.Guid.Uid,notice.CreationIdentity,notice.SuccessfulCommand!.RootLifetime,
                    notice.SourceDispatch.Observation.AcceptedFrame,packet.Opcode,admittedAfter.Admitted);
        }
    }
    private void SendProvenSourceMovement(Peer peer,Packet packet,New_CanonicalCreatureState.WalkNotice notice)
    {
        if(!Monitor.IsEntered(_gate)||notice.SourceDispatch is not{} proof||
            proof.MobileOpcode!=packet.Opcode||proof.Observation.SourceUid!=notice.Guid.Uid||
            !ReferenceEquals(proof.Observation.Creation,notice.CreationIdentity)||proof.Observation.AcceptedFrame!=_mobileCore!.Frame)
            throw new InvalidOperationException("source_walk_actual_dispatch_required");
        peer.Enqueue(FrameCodec.Encode(packet.Opcode,packet.Payload),source:new(notice.Guid.Uid,notice.CreationIdentity,proof));
    }
    private sealed partial class Peer
    {
        private readonly New_MovementSendOrder? _sourceOrder=sourceMovementBuffer?new():null;
        private readonly object _sourceConnectionAuthority=new();
        private TaskCompletionSource _sourceWake=new(TaskCreationOptions.RunContinuationsAsynchronously);
        private long _sourceAdmitted,_sourceWritten,_sourceHeldAtAdmission,_sourceReleasedAtOpportunity,_sourceReleasedByBarrier;
        private int _sourcePeakFrames;
        internal SourceMovementPeerSnapshot SourceMovementSnapshot()
        {
            lock(_sendGate)return new(Id,_sourceAdmitted,_sourceWritten,_sourceHeldAtAdmission,
                _sourceOrder?.ReservedFrames??0,_sourceOrder?.ReservedBytes??0,_sourcePeakFrames,_sourceOrder?.Closed??false,_sourceReleasedAtOpportunity,_sourceReleasedByBarrier);
        }
        // Called under the existing send gate after every unchanged outbound
        // capability, recovery/travel and exact selection/ticket capture gate.
        private bool EnqueueSourceOrdered(OutboundFrame frame,New_SourceWalkEnvelope? source)
        {
            if(!Monitor.IsEntered(_sendGate)||_sourceOrder is null)throw new InvalidOperationException("source_enqueue_gate");
            ushort opcode=System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(frame.Bytes.AsSpan(2));
            var authority=new New_SendAuthority(frame.SelectionStamp,frame.SelectionStamp,
                frame.ExactTicket??_sourceConnectionAuthority,frame.SessionStamp);
            string id=checked(_sourceOrder.LastEnqueuedSequence+1).ToString(System.Globalization.CultureInfo.InvariantCulture);
            int heldBefore=source is null?_sourceOrder.HeldSourceFrames:0;
            bool accepted=source is null?_sourceOrder.EnqueueImmediate(id,frame.Bytes.Length,opcode,authority):
                _sourceOrder.EnqueueSource(id,frame.Bytes.Length,opcode,authority,source.Uid,source.Creation,source.Proof);
            if(!accepted){Close(MobileCloseReason.OutboundCapacity);return false;}
            _sourceReleasedByBarrier+=heldBefore;
            long sequence=_sourceOrder.LastEnqueuedSequence;
            if(source is not null){_sourceAdmitted++;_sourceHeldAtAdmission++;}
            _sourcePeakFrames=Math.Max(_sourcePeakFrames,_sourceOrder.ReservedFrames);
            Interlocked.Add(ref _queuedBytes,frame.Bytes.Length);
            if(!_out.Writer.TryWrite(frame with{SourceOrderSequence=sequence}))
            {Interlocked.Add(ref _queuedBytes,-frame.Bytes.Length);Close(MobileCloseReason.OutboundCapacity);return false;}
            if(source is null)WakeSourceOrder();
            return true;
        }
        internal void ObserveSourceDrain(New_GlobalDrainObservation observation)
        {
            if(_sourceOrder is null)return;
            lock(_sendGate)
            {
                int held=observation.Drain?_sourceOrder.HeldSourceFrames:0;
                _sourceOrder.AtObservedDrain(observation);
                _sourceReleasedAtOpportunity+=held;
                if(observation.Drain)WakeSourceOrder();
            }
        }
        private void WakeSourceOrder()
        {
            if(!Monitor.IsEntered(_sendGate))throw new InvalidOperationException("source_wake_gate");
            var prior=_sourceWake;_sourceWake=new(TaskCreationOptions.RunContinuationsAsynchronously);prior.TrySetResult();
        }
        private async ValueTask<bool> WaitSourceOrderAsync(OutboundFrame frame,CancellationToken cancellationToken)
        {
            if(_sourceOrder is null)return true;
            while(true)
            {
                Task wake;
                lock(_sendGate)
                {
                    if(_sourceOrder.Closed)return false;
                    if(_sourceOrder.ExactHeadReleased(frame.SourceOrderSequence))return true;
                    wake=_sourceWake.Task; // Observe condition and generation together.
                }
                await wake.WaitAsync(cancellationToken);
            }
        }
        private New_OrderedWrite? BeginSourceOrder(OutboundFrame frame)
        {
            if(_sourceOrder is null)return null;
            if(!Monitor.IsEntered(_sendGate))throw new InvalidOperationException("source_write_gate");
            return _sourceOrder.BeginExactWrite(frame.SourceOrderSequence);
        }
        private void CompleteSourceOrder(OutboundFrame frame,New_OrderedWrite? write,bool success)
        {
            if(_sourceOrder is null)return;
            lock(_sendGate)
            {
                if(write is not null)
                {
                    _sourceOrder.CompleteWrite(write,success);
                    if(success&&write.Provenance is not null)_sourceWritten++;
                }
                else _sourceOrder.RetireExactHead(frame.SourceOrderSequence);
                WakeSourceOrder();
            }
        }
        private void CloseSourceOrder()
        {
            if(_sourceOrder is null)return;
            lock(_sendGate){_sourceOrder.Close("peer_closed_no_replay");WakeSourceOrder();}
        }
    }
}
