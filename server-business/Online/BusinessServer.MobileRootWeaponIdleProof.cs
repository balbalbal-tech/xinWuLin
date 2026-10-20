using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    // This is not a counter-insensitive comparison. Only a successful actual
    // source idle heartbeat may advance a previously exact full fingerprint.
    // The request keeps the original issued sequence, lease and 60s deadline.
    private string? CaptureRootWeaponIdleAdvance(Peer peer,MobileSelection scope,NewMobileRuntimeHandle runtime,NewMobileMetricSnapshot before)
    {
        if(!_mobileRootWeaponSupplySessions.TryGetValue(peer.Id,out var session)||session.Views.Count==0||!ReferenceEquals(session.Scope,scope)||
            !ReadyMobileRootWeaponSupply(peer,out var actual)||!ReferenceEquals(actual,scope)||RootMedicineBusy(peer,scope)||before.State.Moving||
            _store.State.MobileMetricRecords[scope.Character].Resources!=StoredMobileMetricResources.From(before.Resources))return null;
        var queue=scope.Registry.InspectMetricQueue(runtime);
        return queue.PendingCount==0&&queue.RouteToken is null?RootWeaponSemanticFingerprint(_store.State,scope.Character):null;
    }
    private void AdvanceRootWeaponIdleViews(Peer peer,MobileSelection scope,NewMobileRuntimeHandle runtime,NewMobileMetricSnapshot before,NewMobileMetricSnapshot after,string? proof)
    {
        if(proof is null||!_mobileRootWeaponSupplySessions.TryGetValue(peer.Id,out var session)||!ReferenceEquals(session.Scope,scope)||
            before.State.Moving||after.State.Moving||before.State.Position!=after.State.Position||before.State.Facing!=after.State.Facing||RootMedicineBusy(peer,scope))return;
        var a=before.Resources;var b=after.Resources;var queue=scope.Registry.InspectMetricQueue(runtime);
        // Four source counters may advance only as the result of this already
        // admitted SourceReturned/0x5aaec4 heartbeat. All actual resources and
        // status-word bits remain exact, and the whole other semantic state is
        // checked below (including any future serialized fields).
        if(a.Hp!=b.Hp||a.MaxHp!=b.MaxHp||a.Mp!=b.Mp||a.MaxMp!=b.MaxMp||a.Third!=b.Third||a.MaxThird!=b.MaxThird||a.Word18B4!=b.Word18B4||
            queue.PendingCount!=0||queue.RouteToken is not null||_store.State.MobileMetricRecords[scope.Character].Resources!=StoredMobileMetricResources.From(b)||
            RootWeaponSemanticFingerprint(_store.State,scope.Character,StoredMobileMetricResources.From(a))!=proof)return;
        string updated=RootWeaponSemanticFingerprint(_store.State,scope.Character);
        foreach(var (sequence,view) in session.Views.ToArray())
            if(view.Fingerprint==proof&&ReferenceEquals(view.Lease,scope.PlayerConnection)&&ReferenceEquals(view.Runtime,runtime)&&
                _time.GetElapsedTime(view.Started,_time.GetTimestamp()).TotalSeconds is>=0 and<60)
                session.Views[sequence]=view with{Fingerprint=updated};
    }
}
