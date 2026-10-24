using System.Runtime.CompilerServices;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // Negotiation must set this only after authenticated, source-only version acceptance.
    // Default false keeps every existing client's movement behavior unchanged.
    private readonly bool _sourceOwnerMotionRequested = Environment.GetEnvironmentVariable("SOURCE_OWNER_MOTION_V1") == "1";
    private bool SourceOwnerMotionEnabled => SingleMapPlayerEnabled ? SingleMapOwnerMotionEnabled : SourceWorldEnabled && _sourceOwnerMotionRequested;
    private int SourceOwnerMotionProtocolVersion=>SingleMapOwnerProgressEnabled?2:1;
    private bool ValidateSourceOwnerMotionVersion(int version) => SingleMapPlayerEnabled ? version==(SingleMapOwnerMotionEnabled?SourceOwnerMotionProtocolVersion:0) : version == 0 || version == 1 && SourceWorldEnabled;
    private sealed partial class Peer
    {
        internal bool SourceOwnerMotionAccepted = false;
        internal int SourceOwnerMotionVersion;
        private readonly Queue<SourceOwnerMotionScope> _retiredOwnerMotionScopes=new();
        internal bool RetiredOwnerMotionScope(SourceOwnerMotionScope scope)=>_retiredOwnerMotionScopes.Contains(scope);
        internal void RememberRetiredOwnerMotion(SourceOwnerMotionScope scope)
        {
            if(_retiredOwnerMotionScopes.Count==16)_retiredOwnerMotionScopes.Dequeue();
            _retiredOwnerMotionScopes.Enqueue(scope);
        }
        private byte[]? _sourceOwnerAuthorizedFrame;
        private MobileSelection? _sourceOwnerAuthorizedSelection;
        private bool SourceOwnerFrameAuthorized(byte[] frame) => SourceOwnerMotionAccepted &&
            ReferenceEquals(frame,_sourceOwnerAuthorizedFrame) && ReferenceEquals(MobileWorld,_sourceOwnerAuthorizedSelection) &&
            MobileWorld is {Ready:true} && (System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2)) is SourceOwnerMotionWire.Scope or SourceOwnerMotionWire.Terminal || SourceOwnerMotionVersion==2&&System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2))==SourceOwnerProgressCodec.Opcode);
        internal bool EnqueueSourceOwner(byte[] frame, MobileSelection selected)
        {
            if(!SourceOwnerMotionAccepted||!ReferenceEquals(MobileWorld,selected)||!selected.Ready)return false;
            if(_sourceOwnerAuthorizedFrame is not null)throw new InvalidOperationException("owner_motion_reentrant_send");
            _sourceOwnerAuthorizedFrame=frame;_sourceOwnerAuthorizedSelection=selected;
            try{return Enqueue(frame);}finally{_sourceOwnerAuthorizedFrame=null;_sourceOwnerAuthorizedSelection=null;}
        }
    }
    private void SendSourceOwnerControl(Peer peer,MobileSelection selected,ushort opcode,byte[] payload)
    {
        RequireSourceOwnerGate();
        if(!peer.EnqueueSourceOwner(Jianxia2.Shared.FrameCodec.Encode(opcode,payload),selected))peer.Close(MobileCloseReason.OutboundCapacity);
    }
    private bool HandleSourceOwnerMotionPacket(Peer peer,Jianxia2.Shared.Packet packet)
    {
        try
        {
            if(!SourceOwnerMotionEnabled||!peer.SourceOwnerMotionAccepted)throw new InvalidDataException("owner_motion_not_negotiated");
            var result=AdmitSourceOwnerMotion(peer,packet.Payload);
            if(result.Admission==SourceOwnerMotionAdmission.Completed && result.Replay is { } replay && peer.MobileWorld is { } selected)
                SendSourceOwnerControl(peer,selected,SourceOwnerMotionWire.Terminal,SourceOwnerMotionCodec.EncodeTerminal(replay));
            else if(result.Admission is not (SourceOwnerMotionAdmission.New or SourceOwnerMotionAdmission.Duplicate or SourceOwnerMotionAdmission.Stale))
                throw new InvalidDataException("owner_motion_conflicting_operation");
        }
        catch(Exception error) when(error is InvalidDataException or ProtocolException or InvalidOperationException or ArgumentException or OverflowException)
        { RefuseMetricInput(peer,"owner_motion_input_invalid"); }
        return true;
    }
    private readonly ConditionalWeakTable<MobileSelection, SourceOwnerNativeBinding> _sourceOwnerMotions = new();
    private sealed class SourceOwnerNativeBinding(Peer peer, MobileSelection selection, NewMobileRuntimeHandle runtime,
        SourceOwnerMotionScope scope)
    {
        internal readonly Peer Peer = peer;
        internal readonly MobileSelection Selection = selection;
        internal readonly NewMobileRuntimeHandle Runtime = runtime;
        internal readonly SourceOwnerMotionScope Scope = scope;
        internal readonly SourceOwnerMotionLedger Ledger = new(scope);
        internal ulong ActiveOperation, StartToken;
        internal ulong? StopToken;
        internal ulong ProgressSequence,ProgressFrame;
    }
    // ObjGuid / InstGuid are full ulong Raw identities: MobileWorldProtocol/Common.cs:6,14.
    private SourceOwnerMotionScope BeginSourceOwnerMotion(Peer peer, MobileSelection selection)
    {
        RequireSourceOwnerGate();
        if (!SourceWorldEnabled || !peer.SourceOwnerMotionAccepted || !ReferenceEquals(peer.MobileWorld, selection) ||
            selection.Runtime is not { } runtime || !selection.Registry.IsLive(runtime) || selection.SpeedEpoch == 0)
            throw new InvalidOperationException("owner_motion_begin_scope");
        var scope = new SourceOwnerMotionScope(Guid.NewGuid(), selection.Hero.Raw, selection.Instance.Raw,
            peer.WholeSelectionEpoch, selection.SpeedEpoch);
        _sourceOwnerMotions.Add(selection, new(peer, selection, runtime, scope)); return scope;
    }
    private bool SourceOwnerBindingCurrent(Peer peer, SourceOwnerNativeBinding binding) =>
        SourceWorldEnabled && peer.SourceOwnerMotionAccepted && ReferenceEquals(binding.Peer, peer) &&
        ReferenceEquals(peer.MobileWorld, binding.Selection) && binding.Selection.Ready && binding.Selection.SpeedReady &&
        ReferenceEquals(binding.Selection.Runtime, binding.Runtime) && binding.Selection.Registry.IsLive(binding.Runtime) &&
        peer.WholeSelectionEpoch == binding.Scope.Selection && binding.Selection.SpeedEpoch == binding.Scope.SpeedEpoch;

    // Decoder/dispatcher must retain outer request-rate budgets and reject raw47/49
    // for negotiated peers. This method is not yet attached to a wire opcode.
    private SourceOwnerMotionDecision AdmitSourceOwnerMotion(Peer peer, ReadOnlySpan<byte> payload)
    {
        RequireSourceOwnerGate();
        var command = SourceOwnerMotionCodec.Decode(payload);
        if(peer.RetiredOwnerMotionScope(command.Scope))return new(SourceOwnerMotionAdmission.Stale);
        if (!MobileAuthority(peer) || peer.MobileWorld is not { } selection ||
            !_sourceOwnerMotions.TryGetValue(selection, out var binding) || !SourceOwnerBindingCurrent(peer, binding) ||
            command.Scope != binding.Scope || MobilePlayerIsDead(peer) || !selection.Registry.HasQueuedSourceSuffixProvider)
            throw new InvalidDataException("owner_motion_scope");
        var packet = new Packet(command.OriginalOpcode, command.CopyOriginalPayload());
        MetricPoint target = default;
        if (command.Kind == SourceOwnerMotionKind.Start)
        {
            var walk = MobileWorldCodec.DecodeWalkRequest(packet);
            if (walk.SpeedEpoch != selection.SpeedEpoch || walk.KeepDistance != 0 || walk.PathIndex != 0 ||
                walk.Points.Count != 1 || walk.Points[0] != walk.Target || !MetricInputDomain(walk.Position) ||
                !MetricInputDomain(walk.Direction) || !MetricInputDomain(walk.Target))
                throw new InvalidDataException("owner_motion_walk_shape");
            target = new(walk.Target.X, walk.Target.Z);
        }
        else
        {
            var stop = MobileWorldCodec.DecodeStopRequest(packet);
            if (stop.SpeedEpoch != selection.SpeedEpoch || stop.IsKeepServerMoving ||
                !MetricInputDomain(stop.Position) || !MetricInputDomain(stop.Direction))
                throw new InvalidDataException("owner_motion_stop_shape");
        }
        var decision = binding.Ledger.Check(command);
        if (decision.Admission != SourceOwnerMotionAdmission.New) return decision;
        // Authority comes exclusively from the live runtime, never packet.Position.
        if (command.Kind == SourceOwnerMotionKind.Start)
        {
            var origin = selection.Registry.CaptureMetric(binding.Runtime).State.Position;
            // An E2 start cannot queue behind a still-moving root: the previous exact
            // command must be consumed/idle. A pending goal stays client-side until its terminal.
            if(SingleMapOwnerMotionEnabled&&(!selection.Registry.IsMetricSpatialTransferReady(binding.Runtime)||
                !SingleMapPlayerSegmentAllowed(origin,target)))
                throw new InvalidDataException("single_map_owner_motion_actual_origin_or_collision");
            if (MetricPoint.Distance(origin, target) > (SingleMapOwnerMotionEnabled?SourceSingleMapPlayerContract.AuthoritativeSegmentMetres:SourceOwnerMotionClient.MaximumSegmentMetres) + .02 || !selection.Navigation.ContainsSegment(origin, target))
                throw new InvalidDataException("owner_motion_navigation");
        }
        ulong before = selection.Registry.InspectMetricQueue(binding.Runtime).LastToken;
        // Check overflow before original native admission can change anything.
        ulong expected = checked(before + 1);
        var admitted = command.Kind == SourceOwnerMotionKind.Start
            ? selection.Registry.EnqueueMetricWalk(binding.Runtime, selection.SpeedEpoch, target)
            : selection.Registry.EnqueueMetricStop(binding.Runtime, selection.SpeedEpoch);
        if (!admitted.Accepted || !admitted.SourceSuffixExecuted)
            throw new InvalidOperationException("owner_motion_native_admission");
        ulong token = selection.Registry.InspectMetricQueue(binding.Runtime).LastToken;
        if (token != expected) throw new InvalidOperationException("owner_motion_native_token");
        binding.Ledger.CommitAccepted(command);
        if (command.Kind == SourceOwnerMotionKind.Start)
        { binding.ActiveOperation = command.Operation; binding.StartToken = token; binding.StopToken = null; selection.PathAccepted = true; }
        else { binding.StopToken = token; selection.StopQueued = true; }
        return decision;
    }
    // No additional persistence work: this receives the already committed heartbeat snapshot.
    private void PublishSourceOwnerProgress(Peer peer,MobileSelection selection,NewMobileMetricSnapshot snapshot,StoredMobileMetric saved,long frame)
    {
        RequireSourceOwnerGate();
        if(!SingleMapOwnerProgressEnabled||peer.SourceOwnerMotionVersion!=2||!_sourceOwnerMotions.TryGetValue(selection,out var binding)||
            !SourceOwnerBindingCurrent(peer,binding)||binding.ActiveOperation==0)return;
        if(!ReferenceEquals(_store.State.MobileMetricRecords[selection.Character],saved)||saved.Revision<=0||
            saved.XBits!=MobileMetricStorePolicy.Bits(snapshot.State.Position.X)||saved.ZBits!=MobileMetricStorePolicy.Bits(snapshot.State.Position.Z)||
            saved.FacingXBits!=MobileMetricStorePolicy.Bits(snapshot.State.Facing.X)||saved.FacingZBits!=MobileMetricStorePolicy.Bits(snapshot.State.Facing.Z))
            throw new InvalidOperationException("owner_progress_durable_snapshot");
        var queue=selection.Registry.InspectMetricQueue(binding.Runtime);
        if(queue.CurrentToken!=binding.StartToken && !(binding.StopToken is {} stopToken && queue.CurrentToken==stopToken))return;
        var current=selection.Registry.CaptureMetric(binding.Runtime);
        if(!ReferenceEquals(current.State,snapshot.State)||current.RootRevision!=snapshot.RootRevision||current.WorldRevision!=snapshot.WorldRevision||
            frame<=0||checked((ulong)frame)<=binding.ProgressFrame)throw new InvalidOperationException("owner_progress_current_frame");
        ulong sequence=checked(binding.ProgressSequence+1);
        var progress=new SourceOwnerMotionProgress(binding.Scope,binding.ActiveOperation,sequence,checked((ulong)frame),_mobileClock!.ElapsedMilliseconds,
            new(snapshot.State.Position.X,snapshot.State.Position.Z),new(snapshot.State.Facing.X,snapshot.State.Facing.Z),snapshot.State.Revision,checked((ulong)saved.Revision));
        byte[] payload=SourceOwnerProgressCodec.Encode(progress);
        SendSourceOwnerControl(peer,selection,SourceOwnerProgressCodec.Opcode,payload);
        binding.ProgressSequence=sequence;binding.ProgressFrame=checked((ulong)frame);
    }
    // Call ONLY after SaveMobileMetric has returned successfully for this heartbeat.
    // The returned object must be the exact current store entry, not a boolean saved flag.
    private SourceOwnerMotionTerminal? CompleteSourceOwnerMotion(Peer peer, MobileSelection selection,
        NewMobileMetricSnapshot snapshot, StoredMobileMetric saved)
    {
        RequireSourceOwnerGate();
        if (!_sourceOwnerMotions.TryGetValue(selection, out var binding) || !SourceOwnerBindingCurrent(peer, binding) ||
            binding.ActiveOperation == 0) return null;
        if (!ReferenceEquals(_store.State.MobileMetricRecords[selection.Character], saved) || saved.Revision <= 0 ||
            saved.XBits != MobileMetricStorePolicy.Bits(snapshot.State.Position.X) ||
            saved.ZBits != MobileMetricStorePolicy.Bits(snapshot.State.Position.Z) ||
            saved.FacingXBits != MobileMetricStorePolicy.Bits(snapshot.State.Facing.X) ||
            saved.FacingZBits != MobileMetricStorePolicy.Bits(snapshot.State.Facing.Z))
            throw new InvalidOperationException("owner_motion_durable_snapshot");
        var queue = selection.Registry.InspectMetricQueue(binding.Runtime);
        ulong expectedToken = binding.StopToken ?? binding.StartToken;
        if (queue.CurrentToken != expectedToken || !selection.Registry.IsMetricSpatialTransferReady(binding.Runtime)) return null;
        var current = selection.Registry.CaptureMetric(binding.Runtime);
        if (!ReferenceEquals(current.State, snapshot.State) || current.RootRevision != snapshot.RootRevision ||
            current.WorldRevision != snapshot.WorldRevision) throw new InvalidOperationException("owner_motion_runtime_changed");
        var reason = binding.StopToken is null ? SourceOwnerTerminalReason.WalkCommandCompletedCauseUnknown :
            SourceOwnerTerminalReason.ExplicitStopCommandConsumed;
        var terminal = binding.Ledger.CompleteAfterDurableCommit(binding.ActiveOperation, reason,
            new(snapshot.State.Position.X, snapshot.State.Position.Z), snapshot.State.Revision, checked((ulong)saved.Revision));
        binding.ActiveOperation = 0; binding.StopToken = null; return terminal;
    }
    private void RetireSourceOwnerMotion(MobileSelection selection)
    {
        RequireSourceOwnerGate();
        if (_sourceOwnerMotions.TryGetValue(selection, out var binding))
        { binding.Peer.RememberRetiredOwnerMotion(binding.Scope);binding.Ledger.Retire(); }
        _sourceOwnerMotions.Remove(selection);
    }
    private void RequireSourceOwnerGate()
    { if (!Monitor.IsEntered(_gate)) throw new InvalidOperationException("owner_motion_host_gate"); }
}
