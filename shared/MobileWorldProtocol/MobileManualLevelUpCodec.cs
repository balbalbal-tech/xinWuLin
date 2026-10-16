namespace Jianxia2.MobileWorldProtocol;

public static partial class MobileWorldCodec
{
    // jian2Code RoleAttrPageForm.SendManualLevelup: one empty622 per intent.
    // No sequence, requested level, success acknowledgement or implied award.
    public static Packet EncodeManualLevelUpRequest(ProtocolLimits? limits = null)
        => Encode(622, _ => { }, limits);

    public static void DecodeManualLevelUpRequest(Packet packet, ProtocolLimits? limits = null)
        => Decode(packet, 622, _ => true, limits);
}
