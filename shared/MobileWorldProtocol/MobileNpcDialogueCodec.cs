namespace Jianxia2.MobileWorldProtocol;

// Original mobile payloads; ownership, NPC identity, menu indexing and RPC lifetime
// are the paired endpoint's responsibility. This codec adds no wire fields.
public sealed record NpcMainRequest(ObjGuid Guid, ulong Sequence);
public sealed record NpcReplyRequest(int ChoiceIndex, ulong Sequence);
public sealed record RpcResponse(byte[] Body, ulong Sequence, int Error, bool EndOfResponse);
public sealed record NpcMenuCommand(ushort Opcode, string? Text = null, int Order = 0);

public static partial class MobileWorldCodec
{
    public static NpcMainRequest DecodeNpcMainRequest(Packet packet, ProtocolLimits? limits = null) =>
        Decode(packet, 241, r => new NpcMainRequest(r.Guid(), r.U64()), limits);
    public static Packet EncodeNpcMainRequest(NpcMainRequest value, ProtocolLimits? limits = null) =>
        Encode(241, w => { w.Guid(value.Guid); w.U64(value.Sequence); }, limits);

    // Explicit bounded subset: no optional String16 user data (InputForm).
    public static NpcReplyRequest DecodeNpcReplyRequest(Packet packet, ProtocolLimits? limits = null) =>
        Decode(packet, 240, r => new NpcReplyRequest(r.I32(), r.U64()), limits);
    public static Packet EncodeNpcReplyRequest(NpcReplyRequest value, ProtocolLimits? limits = null) =>
        Encode(240, w => { w.I32(value.ChoiceIndex); w.U64(value.Sequence); }, limits);

    // RPCUtils reads metadata from the last thirteen bytes, not from a prefix.
    public static RpcResponse DecodeRpcResponse(Packet packet, ProtocolLimits? limits = null) =>
        Decode(packet, 41, r =>
        {
            if (r.Remaining < 13) throw new ProtocolException("Truncated RPC response trailer.");
            byte[] body = r.Raw(r.Remaining - 13);
            return new RpcResponse(body, r.U64(), r.I32(), r.Bool());
        }, limits);
    public static Packet EncodeRpcResponse(RpcResponse value, ProtocolLimits? limits = null) =>
        Encode(41, w =>
        {
            if (value.Body is null) throw new ProtocolException("Missing RPC response body.");
            w.Raw(value.Body); w.U64(value.Sequence); w.I32(value.Error); w.Bool(value.EndOfResponse);
        }, limits);

    private static NpcMenuCommand ValidateNpcMenuCommand(NpcMenuCommand value)
    {
        if (value.Opcode is not (228 or 229 or 230 or 242 or 243))
            throw new ProtocolException("Unsupported NPC menu opcode.");
        if ((value.Opcode != 228 && value.Order != 0) || (value.Opcode is 242 or 243 && value.Text is not null))
            throw new ProtocolException("Fields outside NPC menu opcode schema.");
        return value;
    }
    public static NpcMenuCommand DecodeNpcMenuCommand(Packet packet, ProtocolLimits? limits = null)
    {
        if (packet is null || packet.Opcode is not (228 or 229 or 230 or 242 or 243))
            throw new ProtocolException("Unsupported NPC menu opcode.");
        return Decode(packet, packet.Opcode, r =>
        {
            if (packet.Opcode is 242 or 243) return new NpcMenuCommand(packet.Opcode);
            if (r.Bool()) throw new ProtocolException("NPC text IDs are outside the plain-text subset.");
            string? text = r.String16();
            return new NpcMenuCommand(packet.Opcode, text, packet.Opcode == 228 ? r.I32() : 0);
        }, limits);
    }
    public static Packet EncodeNpcMenuCommand(NpcMenuCommand value, ProtocolLimits? limits = null)
    {
        ValidateNpcMenuCommand(value);
        return Encode(value.Opcode, w =>
        {
            if (value.Opcode is 242 or 243) return;
            w.Bool(false); w.String16(value.Text);
            if (value.Opcode == 228) w.I32(value.Order);
        }, limits);
    }
}
