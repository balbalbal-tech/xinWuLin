using Jianxia2.MobileWorldProtocol;

if (args.Length != 0) throw new ArgumentException("No server, source assets or network input required.");
int checks = 0;
void Check(bool ok, string label) { if (!ok) throw new InvalidOperationException(label); checks++; Console.WriteLine("PASS " + label); }
void Reject(Action read, string label)
{
    bool rejected = false;
    try { read(); } catch (ProtocolException) { rejected = true; }
    Check(rejected, label);
}
// Independent struct-calculated golden bytes, not a codec round-trip oracle.
// All payload values are synthetic. These checks do not validate GS authority.
void Wire(Packet packet, ushort opcode, string hex, Action<Packet> decode)
{
    Check(packet.Opcode == opcode && packet.Payload.SequenceEqual(Convert.FromHexString(hex)), "exact " + opcode + " payload");
    Reject(() => decode(new(opcode, packet.Payload[..^1])), opcode + " truncated tail refused");
    Reject(() => decode(new(opcode, [..packet.Payload, 0])), opcode + " unexpected tail refused");
    Reject(() => decode(new(999, packet.Payload)), opcode + " wrong opcode refused");
}
const uint epoch = 0x01020304, key = 0x0a0b0c0d;
const ulong anchor = 0x0102030405060708;
var position = new Vector3f(1, 0, 2); var direction = new Vector3f(1, 0, 0);
var sync = new MobileWalkSyncRequest(epoch, position, direction, 7);
var syncPacket = MobileWorldCodec.EncodeWalkSyncRequest(sync);
Wire(syncPacket, 48, "040302010000803f00000000000000400000803f000000000000000007000000", p => { MobileWorldCodec.DecodeWalkSyncRequest(p); });
Check(syncPacket.Payload.Length == 32 && MobileWorldCodec.DecodeWalkSyncRequest(syncPacket) == sync, "48 C-to-S is exactly32 bytes with no GUID");
Reject(() => MobileWorldCodec.DecodeWalkSyncRequest(new(48, [..new byte[8], ..syncPacket.Payload])), "GUID-prefixed S-to-C shaped48 cannot enter C-to-S codec");
var rawIndex = sync with { PathIndex = uint.MaxValue };
Check(MobileWorldCodec.DecodeWalkSyncRequest(MobileWorldCodec.EncodeWalkSyncRequest(rawIndex)) == rawIndex, "48 preserves full original uint index without interpreting route admission");
Reject(() => MobileWorldCodec.EncodeWalkSyncRequest(sync with { Position = new(float.NaN, 0, 2) }), "48 NEW finite-vector policy");
Reject(() => MobileWorldCodec.EncodeWalkSyncRequest(null!), "48 missing request refused");
var invalidSync = (byte[])syncPacket.Payload.Clone();
BitConverter.GetBytes(float.PositiveInfinity).CopyTo(invalidSync, 16);
Reject(() => MobileWorldCodec.DecodeWalkSyncRequest(new(48, invalidSync)), "48 decoded nonfinite direction refused");

var fragments = new[] { new MobileMovementFragment(position, direction, .125f), new MobileMovementFragment(position, new(0, 0, 1), 0) };
var proof = new MobileMovementProof(.125f, 4, epoch, fragments);
var proofPacket = MobileWorldCodec.EncodeMovementProof(proof);
Wire(proofPacket, 54, "0000003e00008040040302010000803f00000000000000400000803f00000000000000000000003e0000803f000000000000004000000000000000000000803f00000000", p => { MobileWorldCodec.DecodeMovementProof(p); });
var decodedProof = MobileWorldCodec.DecodeMovementProof(proofPacket);
Check(proofPacket.Payload.Length == 12 + 28 * 2 && decodedProof.TotalCostSeconds == .125f && decodedProof.MoveSpeed == 4 && decodedProof.SpeedEpoch == epoch && decodedProof.Fragments.SequenceEqual(fragments), "54 header and two ordered fragments including zero-cost facing");
Reject(() => MobileWorldCodec.EncodeMovementProof(proof with { Fragments = [] }), "54 empty NEW bounded batch refused");
Reject(() => MobileWorldCodec.DecodeMovementProof(new(54, proofPacket.Payload[..12])), "54 header-only batch refused");
Reject(() => MobileWorldCodec.EncodeMovementProof(proof with { TotalCostSeconds = -1 }), "54 negative reported cost refused");
Reject(() => MobileWorldCodec.EncodeMovementProof(proof with { MoveSpeed = float.NaN }), "54 nonfinite reported speed refused");
Reject(() => MobileWorldCodec.EncodeMovementProof(proof with { Fragments = [fragments[0] with { CostSeconds = -1 }] }), "54 negative fragment cost refused");
var atLimit = proof with { Fragments = Enumerable.Repeat(fragments[0], MobileWorldCodec.MaximumMovementProofFragments).ToArray() };
var limitPacket = MobileWorldCodec.EncodeMovementProof(atLimit);
Check(MobileWorldCodec.DecodeMovementProof(limitPacket).Fragments.Count == 256, "54 existing NEW256-fragment read bound includes endpoint");
Reject(() => MobileWorldCodec.DecodeMovementProof(new(54, [..limitPacket.Payload, ..proofPacket.Payload[12..40]])), "54 more than256 complete fragments refused before allocation");
Reject(() => MobileWorldCodec.EncodeMovementProof(proof with { Fragments = Enumerable.Repeat(fragments[0], 257).ToArray() }), "54 more than256 encode refused");
var reportsOnly = MobileWorldCodec.DecodeMovementProof(MobileWorldCodec.EncodeMovementProof(proof with { TotalCostSeconds = 99 }));
Check(reportsOnly.TotalCostSeconds == 99 && reportsOnly.Fragments.SequenceEqual(fragments), "54 parser does not claim aggregate or server movement authority validation");

var clockAnchor = new MobileMovementClockAnchor(anchor);
var clockPacket = MobileWorldCodec.EncodeMovementClockAnchor(clockAnchor);
Wire(clockPacket, 6, "0807060504030201", p => { MobileWorldCodec.DecodeMovementClockAnchor(p); });
Check(MobileWorldCodec.DecodeMovementClockAnchor(clockPacket) == clockAnchor, "6 preserves independent system-millisecond anchor");
var sample = new MobileMovementClockSample(.125f, .0625f, anchor);
var samplePacket = MobileWorldCodec.EncodeMovementClockSample(sample);
Wire(samplePacket, 7, "0000003e0000803d0807060504030201", p => { MobileWorldCodec.DecodeMovementClockSample(p); });
Check(MobileWorldCodec.DecodeMovementClockSample(samplePacket) == sample, "7 preserves two separate float deltas and unsigned anchor");
var unsignedAnchor = new MobileMovementClockAnchor(ulong.MaxValue);
Check(MobileWorldCodec.DecodeMovementClockAnchor(MobileWorldCodec.EncodeMovementClockAnchor(unsignedAnchor)) == unsignedAnchor, "6 payload does not narrow unsigned time to Unix signed clock");

var settings = new MobileSpeedSettings(epoch, key, 4);
var settingsPacket = MobileWorldCodec.EncodeSpeedSettings(settings);
Wire(settingsPacket, 56, "040302010d0c0b0a00008040", p => { MobileWorldCodec.DecodeSpeedSettings(p); });
Check(MobileWorldCodec.DecodeSpeedSettings(settingsPacket) == settings, "56 distinct instance key and float speed");
Reject(() => MobileWorldCodec.EncodeSpeedSettings(settings with { Speed = 0 }), "56 existing positive-speed domain");
var acknowledgment = new MobileSpeedAcknowledgment(epoch, key);
var ackPacket = MobileWorldCodec.EncodeSpeedAcknowledgment(acknowledgment);
Wire(ackPacket, 57, "040302010d0c0b0a", p => { MobileWorldCodec.DecodeSpeedAcknowledgment(p); });
Check(MobileWorldCodec.DecodeSpeedAcknowledgment(ackPacket) == acknowledgment, "57 repeats only both uint fields with no position acknowledgment");
Console.WriteLine($"PASS {checks} original movement payload checks; no live54/7/48 or GS proof authority claim");
