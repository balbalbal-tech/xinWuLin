using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private void UseMobileHpMedicine(Peer peer,MobileMedicineState view)
    {
        if(!MobileCombatHpMedicineEnabled||!peer.CombatHpMedicineAccepted||!view.CanUseHp||view.HpItem is not {} item)
            throw new InvalidOperationException("mobile_hp_medicine_use_unavailable");
        var scope=peer.MobileWorld!;var runtime=scope.Runtime!;var lease=scope.PlayerConnection!;
        var snapshot=scope.Registry.CaptureMetric(runtime);
        int after=MobileHpMedicineSource.RestoreLife(snapshot.Resources.Hp,snapshot.Resources.MaxHp);
        var recovery=scope.Registry.PrepareMetricHealthRecovery(runtime,snapshot.RootRevision,snapshot.Resources.Hp,snapshot.Resources.MaxHp,after);
        void ValidateRecovery()
        {
            if(!ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope.PlayerConnection,lease)||lease.Retired)
                throw new InvalidOperationException("mobile_hp_medicine_owner_changed");
            scope.Registry.ValidateMetricHealthRecovery(recovery);
        }
        var receipt=CommitMobilePractice(peer,next=>
        {
            var staged=_store.StageMobileHpMedicineUse(next,view.CharacterId,view.Generation,item.SourceInstanceId,item.SourceGeneration,
                Guid.NewGuid().ToString("N"),Now,recovery.HpBefore,recovery.MaxHp);
            if(staged.HpBefore!=recovery.HpBefore||staged.MaxHp!=recovery.MaxHp||staged.HpAfter!=recovery.HpAfter)
                throw new InvalidOperationException("mobile_hp_medicine_health_proposal_mismatch");
            return staged;
        },ValidateRecovery,publishMedicineInventory:true);
        try
        {
            scope.Registry.ApplyMetricHealthRecovery(recovery);
            if(receipt.QuantityAfter==0)SendMobile(peer,MobileWorldCodec.EncodeInventoryDelete(new(1,7)));
            else SendMobile(peer,MobileWorldCodec.EncodeInventoryCount(new(1,7,checked((uint)receipt.QuantityAfter),1)));
            PublishMobileRetaliationHealth(peer,scope,recovery.HpAfter,recovery.MaxHp);
            SendMobile(peer,new(89,Array.Empty<byte>()));
        }
        catch{EnterMobileGlobalRecovery();throw;}
    }
}
