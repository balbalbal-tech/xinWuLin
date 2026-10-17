using Jianxia2.MobileWorldProtocol;
using LegacyPacket=Jianxia2.Shared.Packet;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private bool HandleMobileEquipmentPreview(Peer peer,LegacyPacket packet)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("mobile_equipment_gate");
        try
        {
            var reader=new PacketReader(packet.Payload);
            uint sourceSlot=reader.U32(),targetSlot=reader.U32();reader.EnsureEnd();
            if(!ReadyRemoteRecipient(peer,out var scope)||!scope.EquipmentPreview||scope.Runtime is null)
            {peer.Close();return true;}
            var lease=scope.PlayerConnection;
            var current=_store.State.MobileEquipmentPreviews[scope.Character];
            bool equip=packet.Opcode==98;
            if(HandleMobileIronSpearEquipment(peer,packet,sourceSlot,targetSlot,equip))return true;
            _store.State.MobileMetricRecords.TryGetValue(scope.Character,out var medicineMetric);
            bool medicineReserved=peer.IronSpearAccepted||medicineMetric?.Medicine is not null;
            bool hpMedicineReserved=peer.IronSpearAccepted||peer.CombatHpMedicineAccepted||medicineMetric?.HpMedicine is not null;
            uint equipSlot,bagSlot;
            if(equip)
            {
                if(sourceSlot>=64||current.Bag[sourceSlot]==0)throw new InvalidDataException("mobile_equipment_source_bag");
                equipSlot=MobileEquipmentPreviewPolicy.Slot(current.Items.Single(i=>i.Guid==current.Bag[sourceSlot]).TypeId);
                bagSlot=sourceSlot;
            }
            else
            {
                equipSlot=sourceSlot;
                int cell=targetSlot==uint.MaxValue?Enumerable.Range(0,current.Bag.Length).FirstOrDefault(i=>current.Bag[i]==0&&(!medicineReserved||i!=6)&&(!hpMedicineReserved||i!=7),-1):targetSlot<64?(int)targetSlot:-1;
                if(medicineReserved&&cell==6||hpMedicineReserved&&cell==7)throw new InvalidDataException("mobile_equipment_medicine_slot_reserved");
                if(cell>=0)targetSlot=(uint)cell;
                if(cell<0)throw new InvalidDataException("mobile_equipment_bag_full");
                bagSlot=(uint)cell;
            }
            bool Authority()=>ReadyRemoteRecipient(peer,out var actual)&&ReferenceEquals(actual,scope)&&ReferenceEquals(actual.PlayerConnection,lease)&&actual.Runtime is not null;
            var saved=_store.CommitMobileEquipmentPreview(scope.Character,current.Generation,sourceSlot,targetSlot,equip,Authority);
            // Publication follows the durable replacement. Each receiver retains its own
            // current lease/selection authority; the source record supplies actual items.
            if(!Authority())return true;
            var swap=new PacketWriter();swap.I32(equip?1:0);swap.U32(equip?bagSlot:equipSlot);swap.I32(equip?0:1);swap.U32(equip?equipSlot:bagSlot);
            SendMobile(peer,new(106,swap.ToArray()));
            SendMobile(peer,new(equip?(ushort)99:(ushort)101,Array.Empty<byte>()));
            var reload=MobileWorldCodec.EncodeEquipmentReload(new(scope.Hero,MobileEquipmentPreviewPolicy.Equipped(saved)));
            SendMobile(peer,reload);
            foreach(var recipient in _peers.Values)
            {
                if(ReferenceEquals(recipient,peer)||!ReadyRemoteRecipient(recipient,out var observer)||!observer.EquipmentPreview||observer.Instance!=scope.Instance||
                    !observer.KnownPlayers.TryGetValue(scope.Character,out var known)||!ReferenceEquals(known,scope))continue;
                SendMobile(recipient,reload);
            }
        }
        catch(Exception error) when(error is ProtocolException or InvalidDataException or OverflowException)
        {peer.Close();}
        catch(InvalidOperationException)
        {if(_store.WholeTransitionUnpublished||_store.WholeTransitionReplacementAttempted)EnterMobileGlobalRecovery();else peer.Close();}
        catch(IOException)
        {
            // A storage replacement failure is never acknowledged as a successful equip.
            EnterMobileGlobalRecovery();
        }
        return true;
    }
}
