namespace Jianxia2.MobileWorldProtocol;

public sealed record ItemUseRequest(uint Storage,uint Slot,uint Count);
public sealed record InventoryDeleteMessage(int Storage,uint Slot);
public sealed record InventoryCountMessage(int Storage,uint Slot,uint Count,uint Number);
public static partial class MobileWorldCodec
{
    // Original88 supports optional String16 udata; this restored domain has none.
    public static Packet EncodeItemUse(ItemUseRequest value)=>Encode(88,w=>{w.U32(value.Storage);w.U32(value.Slot);w.U32(value.Count);},null);
    public static ItemUseRequest DecodeItemUse(Packet packet)=>Decode(packet,88,r=>new ItemUseRequest(r.U32(),r.U32(),r.U32()),null);
    public static Packet EncodeInventoryDelete(InventoryDeleteMessage value)=>Encode(103,w=>{w.I32(value.Storage);w.U32(value.Slot);},null);
    public static InventoryDeleteMessage DecodeInventoryDelete(Packet packet)=>Decode(packet,103,r=>new InventoryDeleteMessage(r.I32(),r.U32()),null);
    public static Packet EncodeInventoryCount(InventoryCountMessage value)=>Encode(109,w=>{w.I32(value.Storage);w.U32(value.Slot);w.U32(value.Count);w.U32(value.Number);},null);
    public static InventoryCountMessage DecodeInventoryCount(Packet packet)=>Decode(packet,109,r=>new InventoryCountMessage(r.I32(),r.U32(),r.U32(),r.U32()),null);
}
