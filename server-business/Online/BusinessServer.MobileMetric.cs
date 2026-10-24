using Jianxia2.Shared.SourceWorld;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkDispatch;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.WalkStep;
using LegacyPacket=Jianxia2.Shared.Packet;

namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private void EnterMobileGlobalRecovery()
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("mobile_global_recovery_gate_required");
        _unpublishedRecoveryRequired=true;
        foreach(var peer in _peers.Values){peer.EnterRecoveryMode();peer.Close();}
    }

    internal Action<uint>? BeforeMobileMetricHeartbeatForTest {get;set;}
    private static Vector3f MetricWire(MetricPoint p)=>new((float)p.X,0,(float)p.Z);
    private static Vector3f MetricWire(MetricFacing p)=>new((float)p.X,0,(float)p.Z);
    private static bool MetricInputDomain(Vector3f p)=>p.Y==0&&float.IsFinite(p.X)&&float.IsFinite(p.Z)&&Math.Abs(p.X)<=100000&&Math.Abs(p.Z)<=100000;
    private bool HandleMobileMetricInput(Peer peer,LegacyPacket packet)
    {
        try
        {
            if(TryDiscardPortalRetiredInput(peer,packet))return true;
            BeginSourceMovementInput(peer,packet.Opcode);
            if(!MobileAuthority(peer)||peer.MobileWorld is not {Ready:true,Runtime:{} runtime} scope||!scope.Registry.IsLive(runtime))
            {RefuseMetricInput(peer,"metric_input_invalid",SourceMovementDiagnosticReason.ScopeInvalid);return true;}
            if(packet.Opcode==57)
            {
                var ack=MobileWorldCodec.DecodeSpeedAcknowledgment(new(57,packet.Payload));
                if(ack.SpeedEpoch!=scope.SpeedEpoch||ack.AckKey!=scope.AckKey){RefuseMetricInput(peer,"metric_input_invalid");return true;}
                scope.SpeedReady=true;return true;
            }
            if(MobilePlayerIsDead(peer)){SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement("mobile_player_dead"));return true;}
            if(!scope.SpeedReady){RefuseMetricInput(peer,"metric_input_invalid");return true;}
            if(!scope.Registry.HasQueuedSourceSuffixProvider){RefuseMetricInput(peer,"metric_source_suffix_not_bound");return true;}
            if(packet.Opcode==51)return HandleMobileIdleTurn(peer,scope,runtime,packet);
            if(packet.Opcode==47)
            {
                var walk=MobileWorldCodec.DecodeWalkRequest(new(47,packet.Payload));
                if(walk.SpeedEpoch!=scope.SpeedEpoch||walk.KeepDistance!=0||!MetricInputDomain(walk.Position)||!MetricInputDomain(walk.Direction)||
                    !MetricInputDomain(walk.Target)||walk.Points.Any(p=>!MetricInputDomain(p))) {RefuseMetricInput(peer,"metric_input_invalid");return true;}
                // The original opt-in onepath latch remains isolated; repeated preserves every admitted command.
                if(!MobileRepeatedEnabled&&scope.PathAccepted)return true;
                var captured=scope.Registry.CaptureMetric(runtime);
                if(SingleMapPlayerEnabled)
                {
                    var queued=scope.Registry.InspectMetricQueue(runtime);
                    if(captured.State.Moving||queued.PendingCount!=0||queued.RouteToken is not null)
                    {
                        SingleMapRejectedInputForTest?.Invoke(captured,queued);
                        RefuseMetricInput(peer,"single_map_player_target_already_in_flight",SourceMovementDiagnosticReason.WalkAdmission);return true;
                    }
                }
                var origin=captured.State.Position;
                ObserveSourceWalkInput(peer,walk,origin);
                var target=new MetricPoint(walk.Target.X,walk.Target.Z);
                if(SingleMapPlayerEnabled&&!SingleMapPlayerSegmentAllowed(origin,target)){RefuseMetricInput(peer,"single_map_player_segment_occupied_or_invalid",SourceMovementDiagnosticReason.SegmentInvalid);return true;}
                NewMobileQueueResult result;
                bool isolatedTimingStart=false;
                if(MobileMultiCornerPathEnabled&&!peer.MultiCornerPathAccepted&&!MobileMultiCornerPathMixedAudience)
                {RefuseMetricInput(peer,"metric_supplied_path_capability");return true;}
                if(MobileMultiCornerPathEnabled&&peer.MultiCornerPathAccepted)
                {
                    // Only this peer's accepted capability admits fresh original47
                    // points. A legacy EquipmentCrossMap peer keeps target-only input.
                    if(!MobileMultiCornerPathScopeSupported(scope) || walk.PathIndex!=0 || walk.Points.Count is <1 or >MetricNavigation.MaximumWaypoints)
                    {RefuseMetricInput(peer,"metric_supplied_path_shape");return true;}
                    var points=walk.Points.Select(p=>new MetricPoint(p.X,p.Z)).ToArray();
                    if(!scope.Navigation.TryAcceptPath(origin,target,points,out _,out var reason))
                    {RefuseMetricInput(peer,reason);return true;}
                    isolatedTimingStart=MobilePathTimingCanBegin(peer,scope,runtime);
                    result=scope.Registry.EnqueueMetricPath(runtime,walk.SpeedEpoch,target,points);
                }
                else
                {
                    if(MetricPoint.Distance(origin,target)>256){RefuseMetricInput(peer,"metric_input_invalid",SourceMovementDiagnosticReason.DistanceLimit);return true;}
                    if(!scope.Navigation.ContainsSegment(origin,target)){RefuseMetricInput(peer,"metric_input_invalid",SourceMovementDiagnosticReason.SegmentInvalid);return true;}
                    result=scope.Registry.EnqueueMetricWalk(runtime,walk.SpeedEpoch,target);
                }
                if(result.Accepted&&!result.SourceSuffixExecuted)throw new InvalidOperationException("metric_queued_source_suffix_not_executed");
                if(result.Accepted){ObserveSourceMovementDecision(peer,true);ObserveMobilePath47(peer,scope,origin,target,isolatedTimingStart);scope.PathAccepted=true;MarkMobilePracticeMovement(peer);MarkMobileTumoMovement(peer);}else RefuseMetricInput(peer,"metric_walk_admission:"+result.Code,SourceMovementDiagnosticReason.WalkAdmission);
                return true;
            }
            var stop=MobileWorldCodec.DecodeStopRequest(new(49,packet.Payload));
            if(stop.SpeedEpoch!=scope.SpeedEpoch||stop.IsKeepServerMoving||!MetricInputDomain(stop.Position)||!MetricInputDomain(stop.Direction))
            {RefuseMetricInput(peer,"metric_input_invalid");return true;}
            if(!MobileRepeatedEnabled&&(!scope.PathAccepted||scope.StopQueued||scope.LastTerminalIdentity!=0))return true;
            ObserveSourceStopInput(peer,scope,stop);
            ObserveMobilePath49(scope); // diagnostic consumption boundary; never socket arrival or authority position
            var stopResult=scope.Registry.EnqueueMetricStop(runtime,stop.SpeedEpoch);
            if(stopResult.Accepted&&!stopResult.SourceSuffixExecuted)throw new InvalidOperationException("metric_queued_source_suffix_not_executed");
            if(stopResult.Accepted){ObserveSourceMovementDecision(peer,true);scope.StopQueued=true;}
            else if(MobileRepeatedEnabled)RefuseMetricInput(peer,"metric_stop_admission:"+stopResult.Code,SourceMovementDiagnosticReason.StopAdmission);
        }
        catch(Exception error) when(error is ProtocolException || ((MobileRepeatedEnabled || peer.MobileWorld?.Registry.HasQueuedSourceSuffixProvider==true) && (error is InvalidOperationException or ArgumentException or OverflowException))){RefuseMetricInput(peer,"metric_input_invalid:"+error.Message);}
        return true;
    }
    private void RefuseMetricInput(Peer peer,string reason,SourceMovementDiagnosticReason diagnosticReason=SourceMovementDiagnosticReason.None)
    {
        ObserveSourceMovementDecision(peer,false,diagnosticReason==SourceMovementDiagnosticReason.None?SourceMovementRefusal(reason):diagnosticReason);
        peer.RecordCloseReason(peer.MobileWorld is not {Ready:true}?MobileCloseReason.ScopeExpired:MobileCloseReason.InputRejected);
        if(MobileRepeatedEnabled)
        {
            _mobileLastFailure=reason;
            peer.EnterRecoveryMode(); // revoke not-yet-started actor writes on this refused connection
            // Cancel while the exact captured scope/lease still exists. Local
            // writer revocation is preserved; durable failure remains recovery.
            CommitMobilePracticeDeparture(peer);
            CommitMobileBladeRootDeparture(peer);
            if(peer.MobileWorld is { } scope)
            {
                scope.Ready=false;scope.SpeedReady=false;
                RetireMobileSelection(peer); // synchronous FIFO lifetime and sampler retirement before buffered input/poll
            }
        }
        peer.Close();
    }
    private void ContinueMobileMetric(Peer peer,MobileSelection scope,NewMobileRuntimeHandle runtime,AcceptedCoreFrame frame,long sourceFrame)
    {
        try
        {
            BeforeMobileMetricHeartbeatForTest?.Invoke(uint.Parse(runtime.Input.CharacterId));
            var beforeMetric=scope.Registry.CaptureMetric(runtime);
            var chanyuanIdleProof=CaptureChanyuanIdleAdvance(peer,scope,runtime,beforeMetric);
            var rootWeaponIdleProof=CaptureRootWeaponIdleAdvance(peer,scope,runtime,beforeMetric);
            var rootMedicineIdleProof=CaptureRootMedicineIdleAdvance(peer,scope,runtime,beforeMetric);
            var previous=beforeMetric.State.Position;
            var remoteMotion=new List<RemoteMotionDelivery>();
            var result=scope.Registry.ContinueMetric(runtime,frame,MobileTwoPlayersEnabled||ObservesMobilePath(scope)
                ?(command,snapshot)=>{ObserveMobilePathCommand(scope,command,snapshot);if(MobileTwoPlayersEnabled)CaptureRemotePlayerMotion(peer,scope,command,snapshot,remoteMotion);}:null);
            MobileLastMetricHeartbeatResult=result;MobileLastHeartbeatResult=result.Heartbeat;
            _mobileHeartbeats++;_mobileLastHeartbeatFrame=sourceFrame;
            if(result.Heartbeat.Disposition==FiniteHeartbeatDisposition.NewPracticeDeadHold)
            {
                if(!MobilePlayerIsDead(peer)||!(peer.CombatReviveAccepted||peer.BladeRootEnemyCombatAccepted)||result.Snapshot.Resources.Hp!=0)
                    throw new InvalidOperationException("mobile_player_dead_hold_mismatch");
                ObserveMobileChanyuanDeath(peer);
                // NEW typed dead hold preserves the last durable position/resources.
                return;
            }
            if(result.Heartbeat.Disposition!=FiniteHeartbeatDisposition.SourceReturned||result.Heartbeat.BoundaryPc!=0x5aaec4)
                throw new InvalidOperationException("mobile_metric_heartbeat_refused:"+result.Heartbeat.Reason);
            ObserveMobilePathStep(scope,beforeMetric.State,result.Snapshot.State);
            var terminals=result.Events.Where(e=>e.Kind=="stopped").ToArray();
            if(!MobileRepeatedEnabled&&(terminals.Length>1||terminals.Any(e=>e.Identity==0||scope.LastTerminalIdentity!=0||e.Position!=result.Snapshot.State.Position||e.Facing!=result.Snapshot.State.Facing)))
                throw new InvalidOperationException("metric_terminal_identity_invalid");
            var savedMetric=_store.SaveMobileMetric(scope.Character,result.Snapshot);
            PublishSourceOwnerProgress(peer,scope,result.Snapshot,savedMetric,sourceFrame);
            var ownerTerminal=CompleteSourceOwnerMotion(peer,scope,result.Snapshot,savedMetric);
            if(ownerTerminal is not null)SendSourceOwnerControl(peer,scope,SourceOwnerMotionWire.Terminal,SourceOwnerMotionCodec.EncodeTerminal(ownerTerminal));
            foreach(var terminal in terminals)ObserveSourceMovementStopped(peer,scope,beforeMetric.State.Position,terminal.Position,sourceFrame);
            AdvanceChanyuanIdleViews(peer,scope,runtime,beforeMetric,result.Snapshot,chanyuanIdleProof);
            AdvanceRootWeaponIdleViews(peer,scope,runtime,beforeMetric,result.Snapshot,rootWeaponIdleProof);
            AdvanceRootMedicineIdleViews(peer,scope,runtime,beforeMetric,result.Snapshot,rootMedicineIdleProof);
            if((peer.CombatRetaliationAccepted||peer.CombatHpMedicineAccepted||MobileBladeRootCombatEnabled&&TumoOwner(peer,out var passiveScope)&&ReferenceEquals(passiveScope,scope))&&(beforeMetric.Resources.Hp!=result.Snapshot.Resources.Hp||beforeMetric.Resources.MaxHp!=result.Snapshot.Resources.MaxHp))
                PublishMobileRetaliationHealth(peer,scope,result.Snapshot.Resources.Hp,result.Snapshot.Resources.MaxHp);
            if((peer.CombatFuhuAccepted||peer.CombatMedicineAccepted||peer.TumoDemoAccepted)&&(beforeMetric.Resources.Mp!=result.Snapshot.Resources.Mp||beforeMetric.Resources.MaxMp!=result.Snapshot.Resources.MaxMp))
                PublishMobilePracticeMana(peer,scope,result.Snapshot.Resources.Mp,result.Snapshot.Resources.MaxMp);
            // Outbox permissions appear only after the combined canonical/resources/mirrors replacement.
            scope.Position=MetricWire(result.Snapshot.State.Position);scope.Direction=MetricWire(result.Snapshot.State.Facing);
            // Repeated source events remain in MobileLastMetricHeartbeatResult diagnostics.
            // NEW adapter policy: no ordinary owner47/48/49, not a claim that GS is observer-only.
            if(MobileTwoPlayersEnabled)PublishRemotePlayerMotion(scope,remoteMotion);
            if(MobileCrossMapEnabled)ObserveMobilePortalArrival(peer,scope,runtime,result.Snapshot,previous);
            ObserveMobileChanyuan(peer,scope,runtime);
            if(MobileRepeatedEnabled)return;
            foreach(var e in result.Events)
                if(e.Kind=="stopped"&&e.Identity!=scope.LastTerminalIdentity)
                {
                    if(e.Identity==0||scope.LastTerminalIdentity!=0)throw new InvalidOperationException("metric_terminal_identity_invalid");
                    scope.LastTerminalIdentity=e.Identity;
                    SendMobile(peer,MobileWorldCodec.EncodeStopNotification(new(scope.Hero,scope.SpeedEpoch,MetricWire(e.Position),MetricWire(e.Facing))));
                }
        }
        catch(Exception error)
        {
            _mobileLastFailure=error.Message;
            // Source stages already committed are diagnostic only. No retry, no
            // further callback and no pending actor packet may publish afterward.
            EnterMobileGlobalRecovery();
            try {RetireMobilePlayerConnection(scope);}
            finally {scope.Registry.Retire(runtime);scope.Runtime=null;peer.Close();}
        }
    }
}
