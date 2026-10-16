using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Packet=Jianxia2.Shared.Packet;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private bool MobileCombatMedicineShortcutEnabled=>MobileCombatMedicineEnabled&&_mobileOptions?.EnableCombatMedicineShortcut==true;
    private void PublishMobileMedicineShortcut(Peer peer,bool initialize=false)
    {
        if(!MobileCombatMedicineShortcutEnabled||!peer.CombatMedicineShortcutAccepted||peer.Character is not uint id||
            peer.MobileWorld is not {Ready:true,PlayerConnection:{} lease} scope||
            !_store.State.MobileMetricRecords.TryGetValue(id,out var metric)||metric.Medicine is null)return;
        if(!AllBusinessSaved||!ReferenceEquals(ValidateMobilePlayerSender(lease),peer))throw new InvalidOperationException("medicine_shortcut_publication_owner");
        if(metric.MedicineShortcut is null&&initialize)
        {
            if(MobileMedicineAdmission(peer) is not null)return;
            CommitMobilePractice(peer,next=>_store.StageInitializeMobileMedicineShortcut(next,id,checked((int)lease.CharacterGeneration),Guid.NewGuid().ToString("N"),Now));
            metric=_store.State.MobileMetricRecords[id];
        }
        if(metric.MedicineShortcut is not {} owner)return;
        try{SendMobile(peer,MobileWorldCodec.EncodeClientDataSync([new ClientDataEntry(0,MobileItemShortcutCodec.Format(owner.Slots))]));}
        catch{EnterMobileGlobalRecovery();throw;}
    }
    private bool HandleMobileMedicineShortcut(Peer peer,Packet packet)
    {
        if(!MobileCombatMedicineShortcutEnabled||!peer.CombatMedicineShortcutAccepted)
        {peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
        try
        {
            var request=MobileWorldCodec.DecodeClientDataSet(new(packet.Opcode,packet.Payload));
            if(request.Kind!=0)throw new InvalidDataException("medicine_shortcut_kind_unsupported");
            var slots=MobileItemShortcutCodec.Parse(request.Value);
            if(MobileMedicineAdmission(peer) is {} denial)throw new InvalidOperationException(denial);
            var scope=peer.MobileWorld!;uint id=scope.Character;
            var owner=_store.State.MobileMetricRecords[id].MedicineShortcut??throw new InvalidOperationException("medicine_shortcut_not_initialized");
            // Original433 has no serial. This is a NEW per-received-operation
            // server transaction, not a fabricated wire replay identifier.
            CommitMobilePractice(peer,next=>_store.StageMobileMedicineShortcut(next,id,checked((int)scope.PlayerConnection!.CharacterGeneration),
                owner.Revision,slots,Guid.NewGuid().ToString("N"),Now));
            PublishMobileMedicineShortcut(peer);
        }
        catch(Exception e) when(e is InvalidOperationException or InvalidDataException or OverflowException)
        {
            if(_store.WholeTransitionUnpublished)EnterMobileGlobalRecovery();
            if(!peer.IsClosing)SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement("药品快捷设置未完成："+e.Message));
        }
        return true;
    }
}
