namespace Jianxia2.MobileWorldProtocol;

// Payload-only jian2Code contracts. These APIs do not install a timer, update a
// runtime clock, acknowledge JSON keepalive, or enable any host/client opcode.
public sealed record MobilePong(long ServerUnixMilliseconds);
public sealed record MobileSystemTime(int SourceTimezoneOffsetSeconds, long ServerStartUnixSeconds);
// 6/7 belong to MoveProver's independent clock, not AppTime's Unix clock.
public sealed record MobileMovementClockAnchor(ulong ServerSystemMilliseconds);
public sealed record MobileMovementClockSample(float FrameDeltaSeconds, float SurplusSeconds, ulong ServerSystemMilliseconds);

public static partial class MobileWorldCodec
{
    public static Packet EncodePing(ProtocolLimits? limits = null) => Encode(3, _ => { }, limits);
    public static void DecodePing(Packet packet, ProtocolLimits? limits = null) => Decode(packet, 3, _ => true, limits);
    public static Packet EncodePong(MobilePong value, ProtocolLimits? limits = null) =>
        Encode(4, w => w.I64(value.ServerUnixMilliseconds), limits);
    public static MobilePong DecodePong(Packet packet, ProtocolLimits? limits = null) =>
        Decode(packet, 4, r => new MobilePong(r.I64()), limits);
    public static Packet EncodeSystemTime(MobileSystemTime value, ProtocolLimits? limits = null) =>
        Encode(5, w => { w.I32(value.SourceTimezoneOffsetSeconds); w.I64(value.ServerStartUnixSeconds); }, limits);
    public static MobileSystemTime DecodeSystemTime(Packet packet, ProtocolLimits? limits = null) =>
        Decode(packet, 5, r => new MobileSystemTime(r.I32(), r.I64()), limits);
    public static Packet EncodeMovementClockAnchor(MobileMovementClockAnchor value, ProtocolLimits? limits = null) =>
        Encode(6, w => w.U64(value.ServerSystemMilliseconds), limits);
    public static MobileMovementClockAnchor DecodeMovementClockAnchor(Packet packet, ProtocolLimits? limits = null) =>
        Decode(packet, 6, r => new MobileMovementClockAnchor(r.U64()), limits);
    public static Packet EncodeMovementClockSample(MobileMovementClockSample value, ProtocolLimits? limits = null) =>
        Encode(7, w => { w.F32(value.FrameDeltaSeconds); w.F32(value.SurplusSeconds); w.U64(value.ServerSystemMilliseconds); }, limits);
    public static MobileMovementClockSample DecodeMovementClockSample(Packet packet, ProtocolLimits? limits = null) =>
        Decode(packet, 7, r => new MobileMovementClockSample(r.F32(), r.F32(), r.U64()), limits);
}
