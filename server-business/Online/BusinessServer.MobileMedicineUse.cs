using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Packet=Jianxia2.Shared.Packet;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private bool HandleMobileMedicineUse(Peer peer,Packet packet)
    {
        if(!MobileCombatMedicineEnabled||!peer.CombatMedicineAccepted)
        {peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
        bool accepted=false;string code="";
        try
        {
            var request=MobileWorldCodec.DecodeItemUse(new(packet.Opcode,packet.Payload));
            if(request.Storage!=1||request.Slot is not (6 or 7)||request.Count!=1)
                throw new ProtocolException("mobile_medicine_use_shape");
            if(request.Slot==7&&(!MobileCombatHpMedicineEnabled||!peer.CombatHpMedicineAccepted))throw new ProtocolException("mobile_hp_medicine_not_negotiated");
            // Original88 has no serial. This connection-local attempt receipt is
            // explicitly NEW and distinct from the durable successful-use count.
            peer.MedicineUseAttemptSequence=checked(peer.MedicineUseAttemptSequence+1);
            if(MobileMedicineAdmission(peer) is {} denied)throw new InvalidOperationException(denied);
            var view=MobileMedicineView(peer);
            if(request.Slot==7)UseMobileHpMedicine(peer,view);
            else
            {
            if(!view.CanUse||view.Item is not {} item)throw new InvalidOperationException("mobile_medicine_use_unavailable");
            var scope=peer.MobileWorld!;var runtime=scope.Runtime!;var lease=scope.PlayerConnection!;
            var snapshot=scope.Registry.CaptureMetric(runtime);
            int after=MobileMedicineSource.RestoreMana(snapshot.Resources.Mp,snapshot.Resources.MaxMp);
            var recovery=scope.Registry.PrepareMetricManaRecovery(runtime,snapshot.RootRevision,snapshot.Resources.Mp,snapshot.Resources.MaxMp,after);
            void ValidateRecovery()
            {
                if(!ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope.PlayerConnection,lease)||lease.Retired)
                    throw new InvalidOperationException("mobile_medicine_owner_changed");
                scope.Registry.ValidateMetricManaRecovery(recovery);
            }
            var receipt=CommitMobilePractice(peer,next=>
            {
                var staged=_store.StageMobileMedicineUse(next,view.CharacterId,view.Generation,item.SourceInstanceId,item.SourceGeneration,
                    Guid.NewGuid().ToString("N"),Now,recovery.MpBefore,recovery.MaxMp);
                if(staged.MpBefore!=recovery.MpBefore||staged.MaxMp!=recovery.MaxMp||staged.MpAfter!=recovery.MpAfter)
                    throw new InvalidOperationException("mobile_medicine_mana_proposal_mismatch");
                return staged;
            },ValidateRecovery,publishMedicineInventory:true);
            try
            {
                scope.Registry.ApplyMetricManaRecovery(recovery);
                if(receipt.QuantityAfter==0)SendMobile(peer,MobileWorldCodec.EncodeInventoryDelete(new(1,6)));
                else SendMobile(peer,MobileWorldCodec.EncodeInventoryCount(new(1,6,checked((uint)receipt.QuantityAfter),1)));
                PublishMobilePracticeMana(peer,scope,recovery.MpAfter,recovery.MaxMp);
                SendMobile(peer,new(89,Array.Empty<byte>()));
            }
            catch {EnterMobileGlobalRecovery();throw;}
            }
            _mobileMedicineContacts.Remove(peer.Id);accepted=true;
        }
        catch(ProtocolException){peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
        catch(Exception error) when(error is InvalidOperationException or InvalidDataException or OverflowException)
        {code=error.Message;if(_store.WholeTransitionUnpublished)EnterMobileGlobalRecovery();}
        if(!peer.IsClosing)Send(peer,MobileMedicineOp.Reply,new MobileMedicineReply{RequestOpcode=88,Accepted=accepted,Saved=AllBusinessSaved,
            Code=code,UseAttemptSequence=peer.MedicineUseAttemptSequence,State=MobileMedicineView(peer,code:code)});
        return true;
    }
}
