namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private bool MobileCombatLuohanStopEnabled=>MobileCombatLuohanTimingEnabled&&_mobileOptions?.EnableCombatLuohanStop==true;
    private bool MobileLuohanStopFor(Peer peer)=>MobileCombatLuohanStopEnabled&&peer.CombatLuohanStopAccepted;
    private void PublishMobileLuohanStop(Peer peer,MobileLuohanPresentation held,MobilePracticeRootReceipt? root)
        =>PublishMobilePracticeStop(peer,35,held.Context,held.Stage,held.AcceptedMs,held.CastPublished,root);
}
