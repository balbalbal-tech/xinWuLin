namespace Jianxia2.MobileWorldProtocol;

// GameSessionHandler.HandleRename733-744 / registration69: GUID then string.
// NetBuffer.Read(string)255-266 uses U16 byte length, UTF8, zero means null.
public sealed record RenameMessage(ObjGuid Guid, string? Name);

public static partial class MobileWorldCodec
{
    public static Packet EncodeRename(RenameMessage value, ProtocolLimits? limits = null) =>
        Encode(69, w => { w.Guid(value.Guid); w.String16(value.Name); }, limits);
    public static RenameMessage DecodeRename(Packet packet, ProtocolLimits? limits = null) =>
        Decode(packet, 69, r => new RenameMessage(r.Guid(), r.String16()), limits);
}
