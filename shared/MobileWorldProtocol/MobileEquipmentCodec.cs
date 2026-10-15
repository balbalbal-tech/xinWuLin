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
