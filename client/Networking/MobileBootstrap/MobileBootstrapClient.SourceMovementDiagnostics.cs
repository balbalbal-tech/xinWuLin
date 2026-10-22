using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared.SourceWorld;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;

namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    private static long _sourceDiagnosticTransportHighWater;
    private long _sourceDiagnosticTransport,_sourceDiagnosticCommand;
    private bool SourceDiagnosticsEnabled=>SourceMovementDiagnostics.Enabled(EnableSourceWorld);
    private long SourceDiagnosticTransport=>_sourceDiagnosticTransport==0?_sourceDiagnosticTransport=Interlocked.Increment(ref _sourceDiagnosticTransportHighWater):_sourceDiagnosticTransport;
    private SourceMovementDiagnosticEvent SourceDiagnosticBase(SourceMovementDiagnosticKind kind,uint map)=>new()
    {Side=SourceMovementDiagnosticSide.Client,Kind=kind,TransportOrdinal=SourceDiagnosticTransport,ScopeEpoch=ScopeEpoch,MapId=map};
    private static SourceMovementDiagnosticPoint SourcePoint(Vector3f p)=>new(p.X,p.Z);
    private SourceMovementDiagnosticEvent? CaptureSourceMovementQueued(MobilePacket packet)
    {
        if(!SourceDiagnosticsEnabled||packet.Opcode is not(47 or 49))return null;
        try
        {
            var value=SourceDiagnosticBase(SourceMovementDiagnosticKind.Queued,EnteredMap?.InstanceGuid.MapId??LoadingMap?.InstanceGuid.MapId??0) with {Opcode=packet.Opcode,CommandOrdinal=++_sourceDiagnosticCommand};
            if(packet.Opcode==47)
            {var walk=MobileWorldCodec.DecodeWalkRequest(packet);value=value with{SpeedEpoch=walk.SpeedEpoch,Reported=SourcePoint(walk.Position),Target=SourcePoint(walk.Target),PointCount=walk.Points.Count};}
            else
            {var stop=MobileWorldCodec.DecodeStopRequest(packet);value=value with{SpeedEpoch=stop.SpeedEpoch,Reported=SourcePoint(stop.Position)};}
            SourceMovementDiagnostics.Emit(true,value);return value;
        }
        catch(Exception){return null;}
    }
    private Task SendSourceMovementObserved(MobilePacket packet,CancellationToken stop,SourceMovementDiagnosticEvent observation)
        =>Connection.SendPacketObservedAsync(new(packet.Opcode,packet.Payload),stop,outcome=>ObserveSourceMovementWrite(observation,outcome));
    private static void ObserveSourceMovementWrite(SourceMovementDiagnosticEvent? captured,GameConnection.BinaryWriteOutcome outcome)
    {
        if(captured is null)return;
        try
        {
            var reason=outcome switch{GameConnection.BinaryWriteOutcome.NotConnected=>SourceMovementDiagnosticReason.NotConnected,GameConnection.BinaryWriteOutcome.CancelledBeforeWrite=>SourceMovementDiagnosticReason.CancelledBeforeWrite,GameConnection.BinaryWriteOutcome.WriteFailed=>SourceMovementDiagnosticReason.WriteFailed,_=>SourceMovementDiagnosticReason.None};
            SourceMovementDiagnostics.Emit(true,captured with{Kind=outcome==GameConnection.BinaryWriteOutcome.SocketWriteCompleted?SourceMovementDiagnosticKind.SocketWriteCompleted:SourceMovementDiagnosticKind.NotSent,Reason=reason});
        }
        catch(Exception){}
    }
    private void ObserveSourceMap(SourceMovementDiagnosticKind kind,uint map)
    {
        if(!SourceDiagnosticsEnabled)return;
        try{SourceMovementDiagnostics.Emit(true,SourceDiagnosticBase(kind,map));}catch(Exception){}
    }
    internal void ObserveSourceReconnect(bool connected)
    {
        if(!SourceDiagnosticsEnabled)return;
        try
        {
            var reason=connected?SourceMovementDiagnosticReason.None:Failure switch
            {"peer_closed"=>SourceMovementDiagnosticReason.PeerClosed,"receive_io_error"=>SourceMovementDiagnosticReason.ReceiveIo,"send_io_error" or "binary_send_io_error"=>SourceMovementDiagnosticReason.SendIo,"path_send_io_error"=>SourceMovementDiagnosticReason.PathSendIo,"keepalive_ack_timeout"=>SourceMovementDiagnosticReason.KeepaliveTimeout,_=>SourceMovementDiagnosticReason.Other};
            SourceMovementDiagnostics.Emit(true,SourceDiagnosticBase(connected?SourceMovementDiagnosticKind.ReconnectConnected:SourceMovementDiagnosticKind.ReconnectBegin,EnteredMap?.InstanceGuid.MapId??0) with{Reason=reason});
        }
        catch(Exception){}
    }
}
