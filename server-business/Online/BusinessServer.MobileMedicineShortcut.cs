using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Packet=Jianxia2.Shared.Packet;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private bool MobileCombatMedicineShortcutEnabled=>MobileCombatMedicineEnabled&&_mobileOptions?.EnableCombatMedicineShortcut==true;
    private bool MobileCombatHpMedicineShortcutEnabled=>MobileCombatMedicineShortcutEnabled&&MobileCombatHpMedicineEnabled&&_mobileOptions?.EnableCombatHpMedicineShortcut==true;
    private void PublishMobileMedicineShortcut(Peer peer,bool initialize=false)
    {
        if(!MobileCombatMedicineShortcutEnabled||!peer.CombatMedicineShortcutAccepted||peer.Character is not uint id||
            peer.MobileWorld is not {Ready:true,PlayerConnection:{} lease} scope||
            !_store.State.MobileMetricRecords.TryGetValue(id,out var metric))return;
        bool hpAccepted=MobileCombatHpMedicineShortcutEnabled&&peer.CombatHpMedicineShortcutAccepted;
        if(metric.HpMedicineShortcut is not null&&!hpAccepted)throw new InvalidOperationException("hp_medicine_shortcut_not_negotiated");
        if(metric.Medicine is null&&(!hpAccepted||metric.HpMedicine is null))return;
        if(!AllBusinessSaved||!ReferenceEquals(ValidateMobilePlayerSender(lease),peer))throw new InvalidOperationException("medicine_shortcut_publication_owner");
        if(initialize&&(metric.Medicine is not null&&metric.MedicineShortcut is null||hpAccepted&&metric.HpMedicine is not null&&metric.HpMedicineShortcut is null))
        {
            if(MobileMedicineAdmission(peer) is not null)return;
            CommitMobilePractice(peer,next=>
            {
                int count=0;int generation=checked((int)lease.CharacterGeneration);long now=Now;
                if(next.MobileMetricRecords[id].Medicine is not null&&next.MobileMetricRecords[id].MedicineShortcut is null)
                {_store.StageInitializeMobileMedicineShortcut(next,id,generation,Guid.NewGuid().ToString("N"),now);count++;}
                if(hpAccepted&&next.MobileMetricRecords[id].HpMedicine is not null&&next.MobileMetricRecords[id].HpMedicineShortcut is null)
                {_store.StageInitializeMobileHpMedicineShortcut(next,id,generation,Guid.NewGuid().ToString("N"),now);count++;}
                return count;
            });
            metric=_store.State.MobileMetricRecords[id];
        }
        if(BusinessStore.ComposeMobileMedicineShortcut(metric) is not {} slots)return;
        try{SendMobile(peer,MobileWorldCodec.EncodeClientDataSync([new ClientDataEntry(0,MobileItemShortcutCodec.Format(slots))]));}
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
            var metric=_store.State.MobileMetricRecords[id];
            // Original433 has no serial. This is a NEW per-received-operation
            // server transaction, not a fabricated wire replay identifier.
            CommitMobilePractice(peer,next=>_store.StageMobileMedicineShortcutView(next,id,checked((int)scope.PlayerConnection!.CharacterGeneration),
                metric.MedicineShortcut?.Revision,metric.HpMedicineShortcut?.Revision,slots,Guid.NewGuid().ToString("N"),Now,
                MobileCombatHpMedicineShortcutEnabled&&peer.CombatHpMedicineShortcutAccepted));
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
