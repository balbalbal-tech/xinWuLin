using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private sealed partial class Peer
    {
        internal long SourceDiagnosticCommand;
        internal SourceMovementDiagnosticEvent? SourceDiagnosticInput;
    }
    private bool SourceMovementObservationEnabled=>SourceMovementDiagnostics.Enabled(SourceWorldEnabled);
    private static SourceMovementDiagnosticPoint? DiagnosticPoint(double x,double z)=>double.IsFinite(x)&&double.IsFinite(z)&&Math.Abs(x)<=100000&&Math.Abs(z)<=100000?new(x,z):null;
    private void BeginSourceMovementInput(Peer peer,ushort opcode)
    {
        if(!SourceMovementObservationEnabled)return;
        try
        {
            peer.SourceDiagnosticInput=null;
            if(opcode is not(47 or 49))return;
            var scope=peer.MobileWorld;
            peer.SourceDiagnosticInput=new(){Side=SourceMovementDiagnosticSide.Host,Kind=SourceMovementDiagnosticKind.Received,TransportOrdinal=peer.Id,CommandOrdinal=++peer.SourceDiagnosticCommand,ScopeEpoch=peer.WholeSelectionEpoch,MapId=scope?.Instance.MapId??0,Opcode=opcode,Authority=scope is null?null:DiagnosticPoint(scope.Position.X,scope.Position.Z)};
        }
        catch(Exception){}
    }
    private void ObserveSourceWalkInput(Peer peer,MobileWalkRequest walk,MetricPoint origin)
    {
        if(!SourceMovementObservationEnabled)return;
        try
        {
            if(peer.SourceDiagnosticInput is not{} value)return;
            value=value with {SpeedEpoch=walk.SpeedEpoch,Reported=DiagnosticPoint(walk.Position.X,walk.Position.Z),Target=DiagnosticPoint(walk.Target.X,walk.Target.Z),Authority=DiagnosticPoint(origin.X,origin.Z),PointCount=walk.Points.Count};
            peer.SourceDiagnosticInput=value;SourceMovementDiagnostics.Emit(true,value);
        }
        catch(Exception){}
    }
    private void ObserveSourceStopInput(Peer peer,MobileSelection scope,MobileStopRequest stop)
    {
        if(!SourceMovementObservationEnabled)return;
        try
        {
            if(peer.SourceDiagnosticInput is not{} value)return;
            // This extra read is diagnostic only and isolated. Stop authority is
            // still the exact existing EnqueueMetricStop path, never this value.
            var position=scope.Runtime is{} runtime?scope.Registry.CaptureMetric(runtime).State.Position:new MetricPoint(scope.Position.X,scope.Position.Z);
            value=value with{SpeedEpoch=stop.SpeedEpoch,Reported=DiagnosticPoint(stop.Position.X,stop.Position.Z),Authority=DiagnosticPoint(position.X,position.Z)};
            peer.SourceDiagnosticInput=value;SourceMovementDiagnostics.Emit(true,value);
        }
        catch(Exception){}
    }
    private void ObserveSourceMovementDecision(Peer peer,bool accepted,SourceMovementDiagnosticReason reason=SourceMovementDiagnosticReason.None)
    {
        if(!SourceMovementObservationEnabled)return;
        try {if(peer.SourceDiagnosticInput is{} value)SourceMovementDiagnostics.Emit(true,value with{Kind=accepted?SourceMovementDiagnosticKind.Admitted:SourceMovementDiagnosticKind.Rejected,Reason=reason});}catch(Exception){}
    }
    private static SourceMovementDiagnosticReason SourceMovementRefusal(string reason)=>reason switch
    {
        "metric_source_suffix_not_bound"=>SourceMovementDiagnosticReason.SourceSuffixMissing,
        "metric_supplied_path_capability"=>SourceMovementDiagnosticReason.CapabilityMissing,
        "metric_supplied_path_shape"=>SourceMovementDiagnosticReason.PathShape,
        _=>SourceMovementDiagnosticReason.InputInvalid
    };
    private void ObserveSourceMovementStopped(Peer peer,MobileSelection scope,MetricPoint before,MetricPoint after,long sourceFrame)
    {
        if(!SourceMovementObservationEnabled)return;
        try
        {
            // The drain can produce a terminal for an older queued command.
            // No proven input-to-terminal mapping exists here: zero explicitly
            // means uncorrelated, NOT the latest received command ordinal.
            SourceMovementDiagnostics.Emit(true,new(){Side=SourceMovementDiagnosticSide.Host,Kind=SourceMovementDiagnosticKind.StoppedUncorrelated,TransportOrdinal=peer.Id,CommandOrdinal=0,ScopeEpoch=peer.WholeSelectionEpoch,MapId=scope.Instance.MapId,SpeedEpoch=scope.SpeedEpoch,Frame=sourceFrame,Reported=DiagnosticPoint(before.X,before.Z),Authority=DiagnosticPoint(after.X,after.Z)});
        }
        catch(Exception){}
    }
}
