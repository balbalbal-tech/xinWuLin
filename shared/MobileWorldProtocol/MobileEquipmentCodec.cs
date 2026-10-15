namespace Jianxia2.MobileWorldProtocol;

/// <summary>Original S2C417 full equipment replacement; item layout is shared with Player82.</summary>
public sealed record EquipmentReloadMessage(ObjGuid Guid, IReadOnlyList<ItemInSlot> Equipment);

public static partial class MobileWorldCodec
{
    public static Packet EncodeEquipmentReload(EquipmentReloadMessage value, ProtocolLimits? limits = null) =>
        Encode(417, w =>
        {
            if (value is null || value.Equipment is null) throw new ProtocolException("Missing equipment replacement.");
            w.Guid(value.Guid);
            w.CheckCount(value.Equipment.Count, ushort.MaxValue);
            w.U16((ushort)value.Equipment.Count);
            foreach (var item in value.Equipment) WriteItemInSlot(w, item);
        }, limits);

    public static EquipmentReloadMessage DecodeEquipmentReload(Packet packet, ProtocolLimits? limits = null) =>
        Decode(packet, 417, r =>
        {
            var guid = r.Guid();
            int count = r.Count(r.U16(), 32); // Same bounded item reader as Player82.
            var items = new List<ItemInSlot>(count);
            for (int i = 0; i < count; i++) items.Add(ReadItemInSlot(r));
            return new EquipmentReloadMessage(guid, items.AsReadOnly());
        }, limits);
}

public sealed record InventoryCreateMessage(int Storage, ItemInSlot Item);
public sealed record InventorySwapMessage(int SourceStorage,uint SourceSlot,int TargetStorage,uint TargetSlot);
public static partial class MobileWorldCodec
{
    public static Packet EncodeEquipmentRequest(bool equip,uint sourceSlot,uint targetSlot=uint.MaxValue)=>
        Encode((ushort)(equip?98:100),w=>{w.U32(sourceSlot);w.U32(targetSlot);},null);
    public static InventoryCreateMessage DecodeInventoryCreate(Packet packet,ProtocolLimits? limits=null)=>
        Decode(packet,102,r=>new InventoryCreateMessage(r.I32(),ReadItemInSlot(r)),limits);
    public static InventorySwapMessage DecodeInventorySwap(Packet packet,ProtocolLimits? limits=null)=>
        Decode(packet,106,r=>new InventorySwapMessage(r.I32(),r.U32(),r.I32(),r.U32()),limits);
    public static Packet EncodeInventoryCreate(InventoryCreateMessage value,ProtocolLimits? limits=null)=>
        Encode(102,w=>{w.I32(value.Storage);WriteItemInSlot(w,value.Item);},limits);
    public static Packet EncodeInventorySwap(InventorySwapMessage value,ProtocolLimits? limits=null)=>
        Encode(106,w=>{w.I32(value.SourceStorage);w.U32(value.SourceSlot);w.I32(value.TargetStorage);w.U32(value.TargetSlot);},limits);
}
