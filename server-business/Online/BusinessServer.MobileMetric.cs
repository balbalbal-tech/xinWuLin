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
    private static Vector3f MetricWire(MetricPoint p)=>new((float)p.X,0,(float)p.Z);
    private static Vector3f MetricWire(MetricFacing p)=>new((float)p.X,0,(float)p.Z);
    private static bool MetricInputDomain(Vector3f p)=>p.Y==0&&float.IsFinite(p.X)&&float.IsFinite(p.Z)&&Math.Abs(p.X)<=100000&&Math.Abs(p.Z)<=100000;
    private bool HandleMobileMetricInput(Peer peer,LegacyPacket packet)
    {
        try
        {
            if(!MobileAuthority(peer)||peer.MobileWorld is not {Ready:true,Runtime:{} runtime} scope||!_mobileRegistry!.IsLive(runtime))
            {peer.Close();return true;}
            if(packet.Opcode==57)
            {
                var ack=MobileWorldCodec.DecodeSpeedAcknowledgment(new(57,packet.Payload));
                if(ack.SpeedEpoch!=scope.SpeedEpoch||ack.AckKey!=scope.AckKey){peer.Close();return true;}
                scope.SpeedReady=true;return true;
            }
            if(!scope.SpeedReady){peer.Close();return true;}
            if(packet.Opcode==47)
            {
                var walk=MobileWorldCodec.DecodeWalkRequest(new(47,packet.Payload));
                if(walk.SpeedEpoch!=scope.SpeedEpoch||walk.KeepDistance!=0||!MetricInputDomain(walk.Position)||!MetricInputDomain(walk.Direction)||
                    !MetricInputDomain(walk.Target)||walk.Points.Any(p=>!MetricInputDomain(p))) {peer.Close();return true;}
                // Exactly ONE accepted path in this selected lifetime. Terminal49 is
                // not a cross-direction input ordering barrier or a new path token.
                if(scope.PathAccepted)return true;
                var origin=_mobileRegistry.CaptureMetric(runtime).State.Position;
                var target=new MetricPoint(walk.Target.X,walk.Target.Z);
                if(MetricPoint.Distance(origin,target)>256||!_mobileMetricNavigation!.ContainsSegment(origin,target)){peer.Close();return true;}
                var result=_mobileRegistry.EnqueueMetricWalk(runtime,walk.SpeedEpoch,target);
                if(result.Accepted)scope.PathAccepted=true;else peer.Close();
                return true;
            }
            var stop=MobileWorldCodec.DecodeStopRequest(new(49,packet.Payload));
            if(stop.SpeedEpoch!=scope.SpeedEpoch||stop.OffMesh||!MetricInputDomain(stop.Position)||!MetricInputDomain(stop.Direction))
            {peer.Close();return true;}
            if(!scope.PathAccepted||scope.StopQueued||scope.LastTerminalIdentity!=0)return true;
            if(_mobileRegistry.EnqueueMetricStop(runtime,stop.SpeedEpoch).Accepted)scope.StopQueued=true;
        }
        catch(ProtocolException){peer.Close();}
        return true;
    }
    private void ContinueMobileMetric(Peer peer,MobileSelection scope,NewMobileRuntimeHandle runtime,AcceptedCoreFrame frame,long sourceFrame)
    {
        try
        {
            var result=_mobileRegistry!.ContinueMetric(runtime,frame);
            MobileLastMetricHeartbeatResult=result;MobileLastHeartbeatResult=result.Heartbeat;
            _mobileHeartbeats++;_mobileLastHeartbeatFrame=sourceFrame;
            if(result.Heartbeat.Disposition!=FiniteHeartbeatDisposition.SourceReturned||result.Heartbeat.BoundaryPc!=0x5aaec4)
                throw new InvalidOperationException("mobile_metric_heartbeat_refused:"+result.Heartbeat.Reason);
            var terminals=result.Events.Where(e=>e.Kind=="stopped").ToArray();
            if(terminals.Length>1||terminals.Any(e=>e.Identity==0||scope.LastTerminalIdentity!=0||e.Position!=result.Snapshot.State.Position||e.Facing!=result.Snapshot.State.Facing))
                throw new InvalidOperationException("metric_terminal_identity_invalid");
            _store.SaveMobileMetric(scope.Character,result.Snapshot);
            // Outbox permissions appear only after the combined canonical/resources/mirrors replacement.
            scope.Position=MetricWire(result.Snapshot.State.Position);scope.Direction=MetricWire(result.Snapshot.State.Facing);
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
            _unpublishedRecoveryRequired=true;
            foreach(var other in _peers.Values)other.EnterRecoveryMode();
            _mobileRegistry!.Retire(runtime);scope.Runtime=null;peer.Close();
        }
    }
}
