using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private string? CaptureRootWeaponIdleAdvance(Peer peer,MobileSelection scope,NewMobileRuntimeHandle runtime,NewMobileMetricSnapshot before)
    {
        if(!_mobileRootWeaponSupplySessions.TryGetValue(peer.Id,out var session)||session.Views.Count==0||!ReferenceEquals(session.Scope,scope)||
            !ReadyMobileRootWeaponSupply(peer,out var actual)||!ReferenceEquals(actual,scope))return null;
        return CaptureRootPublishedIdleAdvance(peer,scope,runtime,before);
    }
    private void AdvanceRootWeaponIdleViews(Peer peer,MobileSelection scope,NewMobileRuntimeHandle runtime,NewMobileMetricSnapshot before,NewMobileMetricSnapshot after,string? proof)
    {
        if(!_mobileRootWeaponSupplySessions.TryGetValue(peer.Id,out var session)||!ReferenceEquals(session.Scope,scope))return;
        string? updated=AdvanceRootPublishedIdleFingerprint(peer,scope,runtime,before,after,proof);
        if(updated is null)return;
        foreach(var (sequence,view) in session.Views.ToArray())
            if(view.Fingerprint==proof&&ReferenceEquals(view.Lease,scope.PlayerConnection)&&ReferenceEquals(view.Runtime,runtime)&&
                _time.GetElapsedTime(view.Started,_time.GetTimestamp()).TotalSeconds is>=0 and<60)
                session.Views[sequence]=view with{Fingerprint=updated};
    }
}
