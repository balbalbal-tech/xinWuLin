using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

// NEW presentation only: no packet, timer, retry, inventory edit or release of the original Busy fence.
internal sealed class MobileEquipmentFeedback
{
    private sealed record Pending(MobileEquipmentState Owner,long Sequence,long Revision,long AppearanceRevision,
        uint Guid,uint Serial,uint Type,string Name,int DestinationStorage);
    private Pending? _pending;
    private long _sequence;
    internal const string NotSubmitted="装备操作未提交，请检查当前连接、角色状态与装备同步状态。";
    internal const string Unconfirmed="装备操作结果尚未确认，请以重新进入后的服务器库存为准；不会自动重试。";
    internal void Reset()=>_pending=null;
    internal string? Dispatched(MobileEquipmentState state,MobileEquipmentItem item,bool queued)
    {
        if(!queued)return NotSubmitted; // Do not clear an earlier still-pending operation.
        if(!state.Active||!state.Busy||!state.Items.Contains(item))return Unconfirmed;
        _pending=new(state,checked(++_sequence),state.Revision,state.AppearanceRevision,
            item.Guid,item.SerialNumber,item.TypeId,item.Name,item.Storage==1?0:1);
        return null; // The existing disabled controls and “同步中” label remain the waiting indicator.
    }
    internal string? Observe(MobileEquipmentState state)
    {
        if(_pending is not {} pending)return null;
        if(!ReferenceEquals(state,pending.Owner)||!state.Active||pending.Sequence!=_sequence)
        {Reset();return null;}
        if(state.Busy)return null;
        Reset();
        // Only the original CheckVisible releases Busy after its matching99/101 ACK and full417 check.
        // Require a later completed presentation plus the exact dispatched instance's actual inventory location.
        var item=state.Items.SingleOrDefault(x=>x.Guid==pending.Guid&&x.SerialNumber==pending.Serial&&x.TypeId==pending.Type);
        if(state.Revision<=pending.Revision||state.AppearanceRevision<=pending.AppearanceRevision||
            item is null||item.Storage!=pending.DestinationStorage)return Unconfirmed;
        if(item.Storage==0)
        {
            if(item.Slot!=item.EquipmentSlot||!state.AppearanceEquipment.Any(x=>x.Slot==item.Slot&&x.Item.Guid==item.Guid&&x.Item.SerialNumber==item.SerialNumber))return Unconfirmed;
            return "服务器已确认装备："+pending.Name+"（"+(item.IsWeapon?"武器位":"护甲位")+"）。";
        }
        return "服务器已确认卸下："+pending.Name+"，位于背包第"+(item.Slot+1).ToString(System.Globalization.CultureInfo.InvariantCulture)+"格。";
    }
}
