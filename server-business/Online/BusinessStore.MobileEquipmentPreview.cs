using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.BusinessHost;

// NEW appearance-only inventory. It does not enroll GS combat equipment or attributes.
internal sealed class StoredMobileEquipmentPreview
{
    [JsonRequired] public int Version { get; set; } = 1;
    [JsonRequired] public uint Character { get; set; }
    [JsonRequired] public int Generation { get; set; }
    [JsonRequired] public long Revision { get; set; } = 1;
    [JsonRequired] public List<StoredMobilePreviewItem> Items { get; set; } = [];
    [JsonRequired] public uint[] Bag { get; set; } = new uint[64];
    [JsonRequired] public Dictionary<uint,uint> Equipment { get; set; } = [];
}
internal sealed record StoredMobilePreviewItem(
    [property:JsonRequired] uint SerialNumber,[property:JsonRequired] uint Guid,
    [property:JsonRequired] uint TypeId,[property:JsonRequired] uint Count,
    [property:JsonRequired] uint Owner,[property:JsonRequired] uint Creator,
    [property:JsonRequired] uint Status,[property:JsonRequired] int Generation);

internal static class MobileEquipmentPreviewPolicy
{
    internal const string Profile = "new-mobile-two-player-equipment-preview-v1";
    // Existing source-pinned GS/Unity display-equivalence witnesses. No model guessing.
    internal static readonly uint[] Types = [1001,1010,2249,2171,2177,7595];
    internal static uint Slot(uint type) => type == 7595 ? 2u : Types.Contains(type) ? 10u : throw new InvalidDataException("mobile_equipment_type");
    internal static StoredMobileEquipmentPreview Create(uint character,int generation)
    {
        var value=new StoredMobileEquipmentPreview{Character=character,Generation=generation};
        for(int i=0;i<Types.Length;i++)
        {
            uint identity=checked((character-1)*6+(uint)i+1);
            value.Items.Add(new(identity,identity,Types[i],1,character,character,0,generation));
            value.Bag[i]=identity;
        }
        return value;
    }
    internal static void Validate(OnlineState state)
    {
        if(state.MobileEquipmentPreviews is null)throw new InvalidDataException("mobile_equipment_records_missing");
        foreach(var (id,value) in state.MobileEquipmentPreviews)
        {
            if(value is null||!state.AdventurePlayers.TryGetValue(id,out var player)||value.Character!=id||value.Generation!=player.CharacterGeneration||
                value.Version!=1||value.Revision<1||value.Items is not {Count:6}||value.Bag is not {Length:64}||value.Equipment is null||value.Equipment.Count>2)
                throw new InvalidDataException("mobile_equipment_owner_or_version");
            var expected=Create(id,player.CharacterGeneration);
            if(!value.Items.SequenceEqual(expected.Items))throw new InvalidDataException("mobile_equipment_instance_identity");
            var located=new HashSet<uint>();
            foreach(uint item in value.Bag.Where(i=>i!=0))if(!value.Items.Any(i=>i.Guid==item)||!located.Add(item))throw new InvalidDataException("mobile_equipment_bag_location");
            foreach(var (slot,guid) in value.Equipment)
            {
                var item=value.Items.SingleOrDefault(i=>i.Guid==guid);
                if(item is null||Slot(item.TypeId)!=slot||!located.Add(guid))throw new InvalidDataException("mobile_equipment_slot_location");
            }
            if(located.Count!=6)throw new InvalidDataException("mobile_equipment_unlocated_item");
        }
    }
    internal static ItemProp Prop(StoredMobilePreviewItem item)=>new(){SerialNumber=item.SerialNumber,Guid=item.Guid,TypeId=item.TypeId,Count=item.Count,Owner=item.Owner,Creator=item.Creator,Status=item.Status};
    internal static List<ItemInSlot> Equipped(StoredMobileEquipmentPreview value)=>value.Equipment.OrderBy(p=>p.Key).Select(p=>new ItemInSlot{Slot=p.Key,Item=Prop(value.Items.Single(i=>i.Guid==p.Value))}).ToList();
    internal static List<ItemInSlot> Bag(StoredMobileEquipmentPreview value)=>value.Bag.Select((guid,index)=>(guid,index)).Where(p=>p.guid!=0).Select(p=>new ItemInSlot{Slot=(uint)p.index,Item=Prop(value.Items.Single(i=>i.Guid==p.guid))}).ToList();
}

internal sealed partial class BusinessStore
{
    internal bool MobileEquipmentPreviewEnabled { get; set; }
    internal StoredMobileEquipmentPreview CommitMobileEquipmentPreview(uint character,int generation,uint sourceSlot,uint targetSlot,bool equip,Func<bool> authority)
    {
        if(!MobileEquipmentPreviewEnabled||!authority()||!State.MobileEquipmentPreviews.TryGetValue(character,out var current)||current.Generation!=generation)
            throw new InvalidOperationException("mobile_equipment_authority");
        var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(State,Json),Json)!;
        var value=next.MobileEquipmentPreviews[character];
        if(equip)
        {
            if(sourceSlot>=value.Bag.Length||value.Bag[sourceSlot]==0)throw new InvalidDataException("mobile_equipment_source_bag");
            uint guid=value.Bag[sourceSlot];var item=value.Items.Single(i=>i.Guid==guid);uint slot=MobileEquipmentPreviewPolicy.Slot(item.TypeId);
            // Original request uses attach enum, not the zero-based equipment storage slot.
            if(targetSlot!=uint.MaxValue&&targetSlot!=slot+1)throw new InvalidDataException("mobile_equipment_target_slot");
            value.Bag[sourceSlot]=value.Equipment.GetValueOrDefault(slot);value.Equipment[slot]=guid;
        }
        else
        {
            if(!value.Equipment.TryGetValue(sourceSlot,out uint guid))throw new InvalidDataException("mobile_equipment_source_slot");
            int cell=targetSlot==uint.MaxValue?Array.IndexOf(value.Bag,0u):targetSlot<64?(int)targetSlot:-1;
            if(cell<0||value.Bag[cell]!=0)throw new InvalidDataException("mobile_equipment_target_bag");
            value.Bag[cell]=guid;value.Equipment.Remove(sourceSlot);
        }
        value.Revision=checked(value.Revision+1);
        if(!authority())throw new InvalidOperationException("mobile_equipment_authority_changed");
        var resolved=Jianxia2.BusinessHost.WantedQuest.WantedMapEntryPersistence.RemoveResolved(next);
        string before=Jianxia2.BusinessHost.ActiveSkills.PreparedWholeTransition.Fingerprint(State);
        Write(next,validateWholeContext:()=>{if(!authority()||Jianxia2.BusinessHost.ActiveSkills.PreparedWholeTransition.Fingerprint(State)!=before)throw new InvalidOperationException("mobile_equipment_stale_before_replace");});
        State.MobileEquipmentPreviews[character]=value;
        foreach(var movement in resolved)State.WantedMapEntries.Remove(movement.CharacterId);
        return value;
    }
}
