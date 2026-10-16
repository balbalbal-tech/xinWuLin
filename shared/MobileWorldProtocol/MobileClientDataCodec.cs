using System.Globalization;
namespace Jianxia2.MobileWorldProtocol;
public sealed record ClientDataEntry(byte Kind,string Value);
public static partial class MobileWorldCodec
{
    public static Packet EncodeClientDataSet(ClientDataEntry entry)=>Encode(433,w=>{w.U8(entry.Kind);w.String16(entry.Value);},null);
    public static ClientDataEntry DecodeClientDataSet(Packet packet)=>Decode(packet,433,r=>new ClientDataEntry(r.U8(),r.String16()??""),null);
    public static Packet EncodeClientDataSync(IReadOnlyList<ClientDataEntry> entries)=>Encode(434,w=>{if(entries.Count>255)throw new ProtocolException("client_data_count");w.U8((byte)entries.Count);foreach(var e in entries){w.U8(e.Kind);w.String16(e.Value);}},null);
    public static IReadOnlyList<ClientDataEntry> DecodeClientDataSync(Packet packet)=>Decode(packet,434,r=>{int n=r.U8();var result=new List<ClientDataEntry>(n);for(int i=0;i<n;i++)result.Add(new(r.U8(),r.String16()??""));return (IReadOnlyList<ClientDataEntry>)result.AsReadOnly();},null);
}
// Explicit bounded parser for the original comma-pair item shortcut string.
// Opaque other-slot prototype IDs are preserved; they are not usable-item grants.
public static class MobileItemShortcutCodec
{
    public const int SlotCount=33,MedicineSlot=30;
    public static IReadOnlyList<uint?> Parse(string text)
    {
        if(text.Length>462||text.Any(c=>c!=','&&(c<'0'||c>'9')))throw new ProtocolException("shortcut_text_domain");
        var slots=new uint?[SlotCount];
        if(text.Length==0)return Array.AsReadOnly(slots);
        if(text[^1]!=',')throw new ProtocolException("shortcut_trailing_delimiter");
        var parts=text[..^1].Split(',');
        if(parts.Length%2!=0||parts.Length>SlotCount*2)throw new ProtocolException("shortcut_pair_count");
        for(int i=0;i<parts.Length;i+=2)
        {
            if(!int.TryParse(parts[i],NumberStyles.None,CultureInfo.InvariantCulture,out int slot)||slot<0||slot>=SlotCount||slots[slot].HasValue||!uint.TryParse(parts[i+1],NumberStyles.None,CultureInfo.InvariantCulture,out uint type)||type==0)throw new ProtocolException("shortcut_pair_domain");
            slots[slot]=type;
        }
        return Array.AsReadOnly(slots);
    }
    public static string Format(IReadOnlyList<uint?> slots)
    {
        if(slots.Count!=SlotCount)throw new ProtocolException("shortcut_slot_count");
        var text=new System.Text.StringBuilder();
        for(int i=0;i<slots.Count;i++)if(slots[i] is {} type){if(type==0)throw new ProtocolException("shortcut_zero_type");text.Append(i.ToString(CultureInfo.InvariantCulture)).Append(',').Append(type.ToString(CultureInfo.InvariantCulture)).Append(',');}
        return text.ToString();
    }
}
