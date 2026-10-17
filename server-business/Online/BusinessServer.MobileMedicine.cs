using System.Security.Cryptography;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Packet=Jianxia2.Shared.Packet;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private bool MobileCombatMedicineEnabled=>MobileCombatPracticeEnabled&&_mobileOptions?.EnableCombatMedicine==true;
    private bool MobileCombatHpMedicineEnabled=>MobileCombatMedicineEnabled&&_mobileOptions?.EnableCombatHpMedicine==true;
    private readonly Dictionary<long,MobilePracticeLesson> _mobileMedicineContacts=[];
    private static bool MobileMedicineOpcode(ushort op)=>op is MobileMedicineOp.StateRequest or MobileMedicineOp.Open or MobileMedicineOp.Claim;
    private void RetireMobileMedicine(Peer peer)=>_mobileMedicineContacts.Remove(peer.Id);
    private string? MobileMedicineAdmission(Peer peer)
    {
        if(!MobileCombatMedicineEnabled||!peer.CombatMedicineAccepted)return "mobile_medicine_disabled";
        if(MobilePracticeAdmission(peer,true) is {} denied)return denied;
        var skill=_store.State.MobileMetricRecords[peer.Character!.Value].PracticeSkill;
        if(skill is null)return "mobile_medicine_requires_learned35";
        if(skill.Casts.LastOrDefault()?.Status=="pending")return "mobile_medicine_cast_pending";
        return null;
    }
    private MobileMedicineInventoryItem? MobileMedicineItem(uint id,bool hp=false)
    {
        var m=_store.State.MobileMetricRecords[id];
        var grant=hp?m.HpMedicine?.Grant:m.Medicine?.Grant;
        if(grant is null)return null;
        int count=hp?MobileHpMedicinePolicy.Remaining(m.HpMedicine!):MobileMedicinePolicy.Remaining(m.Medicine!);
        if(count==0)return null;
        return new(grant.InstanceId,grant.Generation,grant.WireGuid,grant.WireGuid,1,grant.WireSlot,checked((uint)count),hp?34501u:34511u);
    }
    private static ItemInSlot MobileMedicineWireItem(MobileMedicineInventoryItem item,uint character)=>new()
    {Slot=item.Slot,Item=new(){Guid=item.WireGuid,SerialNumber=item.SerialNumber,TypeId=item.DisplayTypeId,Count=item.Count,Owner=character,Creator=character,Status=0}};
    private MobileMedicineState MobileMedicineView(Peer peer,string requestId="",string code="")
    {
        if(peer.Character is not uint id||peer.MobileWorld is null||!_store.State.MobileMetricRecords.TryGetValue(id,out var metric))
            return new(){RequestId=requestId,Code="mobile_medicine_owner_required",UseAttemptSequence=peer.MedicineUseAttemptSequence};
        var player=_store.State.AdventurePlayers[id];var actor=_store.State.Gameplay.Actors[id];
        string session=MobilePracticeSession(peer);
        bool contact=_mobileMedicineContacts.TryGetValue(peer.Id,out var menu)&&menu.Session==session&&
            _time.GetElapsedTime(menu.Started,_time.GetTimestamp()).TotalSeconds is >=0 and <60;
        if(contact)try{contact=SameMobileStarter261(menu!.Proof,ResolveMobileStarter261(peer));}catch(InvalidOperationException){contact=false;}
        bool admitted=MobileMedicineAdmission(peer) is null;
        var item=MobileMedicineItem(id);
        bool hpEnabled=MobileCombatHpMedicineEnabled&&peer.CombatHpMedicineAccepted;
        var hpItem=hpEnabled?MobileMedicineItem(id,true):null;
        bool freeSlot=_store.State.MobileEquipmentPreviews.TryGetValue(id,out var preview)&&preview.Bag[6]==0&&preview.Items.All(i=>i.Guid<0x80000000);
        bool freeHpSlot=preview is not null&&preview.Bag[7]==0&&preview.Items.All(i=>i.Guid<0x80000000);
        return new(){RequestId=requestId,CharacterId=id,Generation=player.CharacterGeneration,MovementSession=session,
            Revision=metric.Revision,LastUseSequence=metric.Medicine?.Uses.Count??0,UseAttemptSequence=peer.MedicineUseAttemptSequence,
            ActorRevision=actor.Revision,PlayerRevision=contact?menu!.PlayerRevision:player.Revision,PositionRevision=actor.Revision,
            Enabled=MobileCombatMedicineEnabled&&peer.CombatMedicineAccepted,Saved=AllBusinessSaved,Claimed=metric.Medicine is not null,
            CanClaim=admitted&&contact&&metric.Medicine is null&&freeSlot&&id<0x80000000&&MobileMedicineInventoryPolicy.GuidAvailable(_store.State,MobileMedicinePolicy.WireGuid(id)),
            HpClaimed=hpEnabled&&metric.HpMedicine is not null,HpLastUseSequence=hpEnabled?metric.HpMedicine?.Uses.Count??0:0,
            CanClaimHp=hpEnabled&&admitted&&contact&&metric.HpMedicine is null&&freeHpSlot&&id<0x40000000&&MobileMedicineInventoryPolicy.GuidAvailable(_store.State,MobileHpMedicinePolicy.WireGuid(id)),
            CanUseHp=hpEnabled&&admitted&&hpItem is not null&&metric.Resources.MaxHp==100&&metric.Resources.Hp is >0 and <100,HpItem=hpItem,
            CanUse=admitted&&item is not null&&metric.Resources.MaxMp==100&&metric.Resources.Mp<100,
            LearningToken=contact?menu!.Token:"",ContactExpiresUnixMs=contact?menu!.Expires:0,Code=code,Item=item};
    }
    private void HandleMobileMedicine(Peer peer,Packet packet,string requestId)
    {
        if(!MobileCombatMedicineEnabled||!peer.CombatMedicineAccepted){peer.Close(MobileCloseReason.ProtocolInvalid);return;}
        bool accepted=false;string code="";
        try
        {
            if(packet.Opcode==MobileMedicineOp.StateRequest)
            {PublishMobileMedicineShortcut(peer,initialize:true);Send(peer,MobileMedicineOp.State,MobileMedicineView(peer,requestId));return;}
            var view=MobileMedicineView(peer);
            if(MobileMedicineAdmission(peer) is {} denied)throw new InvalidOperationException(denied);
            if(packet.Opcode==MobileMedicineOp.Open)
            {
                var request=Read<MobileMedicineOpenRequest>(packet);
                if(request.Generation!=view.Generation||request.MovementSession!=view.MovementSession||request.PositionRevision!=view.PositionRevision)
                    throw new InvalidOperationException("mobile_medicine_contact_stale");
                var proof=ResolveMobileStarter261(peer);
                _mobileMedicineContacts[peer.Id]=new(proof,Convert.ToHexString(RandomNumberGenerator.GetBytes(32)),view.MovementSession,
                    _store.State.AdventurePlayers[view.CharacterId].Revision,_time.GetTimestamp(),checked(Now+60000));
                accepted=true;
            }
            else if(packet.Opcode==MobileMedicineOp.Claim)
            {
                var request=Read<MobileMedicineClaimRequest>(packet);
                if(request.HpMedicine&&(!MobileCombatHpMedicineEnabled||!peer.CombatHpMedicineAccepted))throw new InvalidOperationException("mobile_hp_medicine_disabled");
                if(!(request.HpMedicine?view.CanClaimHp:view.CanClaim)||request.Generation!=view.Generation||request.MovementSession!=view.MovementSession||
                    request.PositionRevision!=view.PositionRevision||request.ExpectedActorRevision!=view.ActorRevision||
                    request.ExpectedPlayerRevision!=view.PlayerRevision||request.LearningToken!=view.LearningToken)
                    throw new InvalidOperationException("mobile_medicine_claim_stale");
                var menu=_mobileMedicineContacts[peer.Id];
                var validate=CaptureMobilePracticeContactValidator(peer,menu,()=>_mobileMedicineContacts.GetValueOrDefault(peer.Id));
                var contact=new MobilePracticeSupplyContact(view.MovementSession,24849,PracticeCreation(menu.Proof.Creation));
                CommitMobilePractice(peer,next=>request.HpMedicine
                    ?_store.StageMobileHpMedicineGrant(next,view.CharacterId,view.Generation,Guid.NewGuid().ToString("N"),Now,contact)
                    :_store.StageMobileMedicineGrant(next,view.CharacterId,view.Generation,Guid.NewGuid().ToString("N"),Now,contact),validate,publishMedicineInventory:true);
                try
                {
                    var item=MobileMedicineItem(view.CharacterId,request.HpMedicine)??throw new InvalidOperationException("mobile_medicine_committed_item_missing");
                    SendMobile(peer,MobileWorldCodec.EncodeInventoryCreate(new(1,MobileMedicineWireItem(item,view.CharacterId))));
                }
                catch {EnterMobileGlobalRecovery();throw;}
                _mobileMedicineContacts.Remove(peer.Id);PublishMobileMedicineShortcut(peer,initialize:true);accepted=true;
            }
            else throw new InvalidOperationException("mobile_medicine_opcode");
        }
        catch(Exception error) when(error is InvalidOperationException or InvalidDataException or OverflowException)
        {code=error.Message;if(_store.WholeTransitionUnpublished)EnterMobileGlobalRecovery();}
        if(peer.IsClosing)return;
        Send(peer,MobileMedicineOp.Reply,new MobileMedicineReply{RequestId=requestId,RequestOpcode=packet.Opcode,Accepted=accepted,
            Saved=AllBusinessSaved,Code=code,UseAttemptSequence=peer.MedicineUseAttemptSequence,State=MobileMedicineView(peer,code:code)});
    }
}
