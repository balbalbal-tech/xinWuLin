using Jianxia2.Shared;
using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    // No new wire field, durable schema or request hash. ExpectedPlayerRevision
    // must refer to a real eligible medicine view issued to this exact peer.
    // Its StateSequence is retained internally, with the original 60s deadline.
    private sealed record RootMedicinePublishedView(long Medicine,long Player,long Actor,string Fingerprint,long Started,object Lease,object Runtime);
    private void RememberRootMedicineSupplyView(Peer peer,MobileSelection scope,RootMedicineSession session,MobileRootMedicineState view)
    {
        if(!view.CanSupply&&!view.CanSupplyConfigured)return;
        if(session.Views.Count>=16)session.Views.Remove(session.Views.Keys.Min());
        session.Views[view.StateSequence]=new(view.Revision,view.PlayerRevision,view.PositionRevision,RootPublishedSemanticFingerprint(_store.State,scope.Character),
            _time.GetTimestamp(),scope.PlayerConnection!,scope.Runtime!);
    }
    private long RequireRootMedicineSupplyView(Peer peer,MobileSelection scope,RootMedicineSession session,MobileRootMedicineRequest request)
    {
        var player=_store.State.AdventurePlayers[scope.Character];var actor=_store.State.Gameplay.Actors[scope.Character];
        if(request.ExpectedPlayerRevision<=0||request.ExpectedPlayerRevision>player.Revision)throw new InvalidOperationException(MobileRootMedicineContract.StaleError);
        var issued=session.Views.Values.Where(v=>v.Player==request.ExpectedPlayerRevision&&v.Medicine==request.ExpectedMedicineRevision).ToArray();
        if(issued.Length==0)throw new InvalidOperationException("root_medicine_view_required");
        var live=issued.Where(v=>ReferenceEquals(v.Lease,scope.PlayerConnection)&&ReferenceEquals(v.Runtime,scope.Runtime)&&
            _time.GetElapsedTime(v.Started,_time.GetTimestamp()).TotalSeconds is>=0 and<60).ToArray();
        if(live.Length==0)throw new InvalidOperationException("root_medicine_view_expired");
        string fingerprint=RootPublishedSemanticFingerprint(_store.State,scope.Character);
        if(!live.Any(v=>v.Actor==actor.Revision&&v.Fingerprint==fingerprint))throw new InvalidOperationException(MobileRootMedicineContract.StaleError);
        // Store still checks the exact current revision. Only the server's
        // issued-view/source-idle proof authorizes replacing the request's
        // older bookkeeping revision; the request hash remains original.
        return player.Revision;
    }
    private string? CaptureRootMedicineIdleAdvance(Peer peer,MobileSelection scope,NewMobileRuntimeHandle runtime,NewMobileMetricSnapshot before)
    {
        if(!peer.BladeRootMedicineAccepted||!_mobileRootMedicineSessions.TryGetValue(peer.Id,out var session)||session.Views.Count==0||
            !ReferenceEquals(session.Scope,scope))return null;
        return CaptureRootPublishedIdleAdvance(peer,scope,runtime,before);
    }
    private void AdvanceRootMedicineIdleViews(Peer peer,MobileSelection scope,NewMobileRuntimeHandle runtime,NewMobileMetricSnapshot before,NewMobileMetricSnapshot after,string? proof)
    {
        if(!_mobileRootMedicineSessions.TryGetValue(peer.Id,out var session)||!ReferenceEquals(session.Scope,scope))return;
        string? updated=AdvanceRootPublishedIdleFingerprint(peer,scope,runtime,before,after,proof);
        if(updated is null)return;
        foreach(var (sequence,view) in session.Views.ToArray())
            if(view.Fingerprint==proof&&ReferenceEquals(view.Lease,scope.PlayerConnection)&&ReferenceEquals(view.Runtime,runtime)&&
                _time.GetElapsedTime(view.Started,_time.GetTimestamp()).TotalSeconds is>=0 and<60)
                session.Views[sequence]=view with{Fingerprint=updated};
    }
}
