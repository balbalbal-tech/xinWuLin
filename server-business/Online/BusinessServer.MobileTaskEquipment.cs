using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private void HandleMobileTaskEquipment(Peer peer,Packet packet,string id)
    {
        var r=Read<MobileTaskEquipmentRequest>(packet);var caller=StarterCaller(peer);
        string? code=!HasMobileTaskFlow(peer)||_mobileTaskFlowV2Catalog?.EquipmentEnabled!=true||r.TaskFlowVersion!=MobileTaskFlowContract.Version||
            r.CatalogIdentity!=_mobileTaskFlowV2Catalog.Identity?"task_equipment_capability":caller is null?"starter_owner_required":MobileStarter261Admission(caller);
        if(code is null&&(!_mobileStarter261Menus.TryGetValue(peer.Id,out var menu)||r.MenuSession!=menu.Token||
            r.NpcKey!=menu.Proof.NpcKey||r.ExpectedRevision!=menu.IssuedRevision||!ValidateMobileStarter261Menu(peer,menu)))code="task_equipment_contact_session";
        if(code is null)code=MobileTaskInventoryCode(peer,caller!,r.Session,r.ExpectedRevision);
        if(code is not null){SendMobileTaskFlow(peer,packet.Opcode,id,false,code,caller);return;}
        var result=ExecuteMobileTaskFlow(peer,()=>_starterStory!.EquipMobileTask(caller!,r.InstanceId,r.ItemGeneration,
            packet.Opcode==StarterStoryOp.Equip,_store.State.AdventurePlayers[caller!.CharacterId].Revision,id));
        if(result.Accepted){_mobileStarter261Menus.Remove(peer.Id);_mobileStarter261StateReceipts.Remove(peer.Id);_mobileTaskInventorySessions.Remove(peer.Id);}
        SendMobileTaskFlow(peer,packet.Opcode,id,result.Accepted,result.Code,caller,result.Saved,
            result.Effects.Select(e=>new Jianxia2.Shared.StarterStoryEffect(e.Kind,e.SourceId,e.Before,e.After,e.Detail)).ToArray());
    }
}
