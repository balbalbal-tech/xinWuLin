using System.Text;
namespace Jianxia2.MobileWorldProtocol;

public static partial class MobileWorldCodec
{
    private static readonly UTF8Encoding AnnouncementUtf8 = new(false, true);
    // Original mobile75 plain server-channel subset: sbyte 1, uint32 0,
    // ushort UTF-8 byte length, then text. No formatting arguments or UI flags.
    public static Packet EncodeSystemAnnouncement(string text, ProtocolLimits? limits = null)
    {
        byte[] bytes = AnnouncementBytes(text);
        if (bytes.Length > (limits ?? ProtocolLimits.Default).MaxStringBytes) throw new ProtocolException("System announcement exceeds configured string limit.");
        return Encode(75, w => { w.I8(1); w.U32(0); w.U16(checked((ushort)bytes.Length)); w.Raw(bytes); }, limits);
    }
    public static string DecodeSystemAnnouncement(Packet packet, ProtocolLimits? limits = null) =>
        Decode(packet, 75, r =>
        {
            if (r.I8() != 1 || r.U32() != 0) throw new ProtocolException("Unsupported system announcement channel or flags.");
            int count = r.U16();
            if (count == 0 || count > (limits ?? ProtocolLimits.Default).MaxStringBytes)
                throw new ProtocolException("System announcement text length is outside the finite domain.");
            string text;
            try { text = AnnouncementUtf8.GetString(r.Raw(count)); }
            catch (DecoderFallbackException) { throw new ProtocolException("Invalid system announcement UTF-8."); }
            _ = AnnouncementBytes(text); return text;
        }, limits);
    private static byte[] AnnouncementBytes(string text)
    {
        if (string.IsNullOrEmpty(text) || text.Contains('\0')) throw new ProtocolException("Empty or NUL system announcement.");
        byte[] bytes;
        try { bytes = AnnouncementUtf8.GetBytes(text); }
        catch (EncoderFallbackException) { throw new ProtocolException("Invalid system announcement Unicode."); }
        if (bytes.Length > ushort.MaxValue) throw new ProtocolException("System announcement exceeds String16 capacity.");
        return bytes;
    }
}
