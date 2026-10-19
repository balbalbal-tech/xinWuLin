using Jianxia2.MobileAttributeProtocol;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    // Own-Hero absolute MP, following actual save/runtime application or a saved
    // source heartbeat. A lifecycle notification does not synthesize MP.
    private void PublishMobilePracticeMana(Peer peer,MobileSelection scope,int mp,int maxMp)
    {
        if(!(MobileCombatFuhuEnabled&&peer.CombatFuhuAccepted)&&!(MobileCombatMedicineEnabled&&peer.CombatMedicineAccepted)&&!(MobileTumoDemoEnabled&&peer.TumoDemoAccepted))return;
        if(!Monitor.IsEntered(_gate)||!ReferenceEquals(peer.MobileWorld,scope)||!scope.Ready||
            scope.Runtime is not{} runtime||scope.PlayerConnection is not{} lease||
            !ReferenceEquals(ValidateMobilePlayerSender(lease),peer))
            throw new InvalidOperationException("mobile_practice_mana_publication_owner");
        var actual=scope.Registry.CaptureMetric(runtime).Resources;
        var saved=_store.State.MobileMetricRecords[scope.Character].Resources;
        int expectedMaximum=MobileDachengPassivePolicy.MaximumMana(_store.State,scope.Character);
        if(mp<0||mp>maxMp||maxMp!=expectedMaximum||actual.Mp!=mp||actual.MaxMp!=maxMp||saved.Mp!=mp||saved.MaxMp!=maxMp)
            throw new InvalidOperationException("mobile_practice_mana_publication_state");
        SendMobile(peer,AttributeCodec.Encode(AttributeCodec.CreateMasked(85,scope.Hero,ObjectPropertyType.Hero,
            [new(5,checked((ulong)mp)),new(6,checked((ulong)maxMp))])));
    }
}
