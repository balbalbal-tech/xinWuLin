using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;
using System.Buffers.Binary;
using Packet = Jianxia2.MobileWorldProtocol.Packet;
int count = 0;
void Check(bool condition, string name) { if (!condition) throw new Exception(name); count++; }
void Reject(Action action, string name) { try { action(); } catch (Exception e) when (e is ProtocolException or InvalidDataException or InvalidOperationException) { count++; return; } throw new Exception("accepted " + name); }
var p = new Vector3f(1.25f, 0, 2.5f); var d = new Vector3f(0, 0, 1); var t = new Vector3f(3.25f, 0, 6.5f);
var speed = new MobileSpeedSettings(0xfedcba98, 0x87654321, 4);
var b56 = MobileWorldCodec.EncodeSpeedSettings(speed);
Check(b56.Payload.Length == 12 && Convert.ToHexString(b56.Payload) == "98BADCFE2143658700008040", "wire56 golden little endian");
Check(MobileWorldCodec.DecodeSpeedSettings(b56) == speed, "56 roundtrip");
var ack = new MobileSpeedAcknowledgment(speed.SpeedEpoch, speed.AckKey);
var b57 = MobileWorldCodec.EncodeSpeedAcknowledgment(ack);
Check(b57.Payload.Length == 8 && MobileWorldCodec.DecodeSpeedAcknowledgment(b57) == ack, "57 exact pair");
var walk = new MobileWalkRequest(speed.SpeedEpoch, p, d, t, 0, 0, new[] { t });
var b47 = MobileWorldCodec.EncodeWalkRequest(walk); var read = MobileWorldCodec.DecodeWalkRequest(b47);
Check(b47.Payload.Length == 64 && read.Position == p && read.Target == t && read.KeepDistance == 0 && read.Points.Single() == t, "47 exact layout");
Check(BinaryPrimitives.ReadUInt32LittleEndian(b47.Payload.AsSpan(48, 4)) == 1, "N at48");
var stop = new MobileStopRequest(speed.SpeedEpoch, p, d, false); var b49 = MobileWorldCodec.EncodeStopRequest(stop);
Check(b49.Payload.Length == 29 && MobileWorldCodec.DecodeStopRequest(b49) == stop, "client49 bool29");
var hero = ObjGuid.Create(37, 11, 9); var done = new MobileStopNotification(hero, speed.SpeedEpoch, t, d); var s49 = MobileWorldCodec.EncodeStopNotification(done);
Check(s49.Payload.Length == 36 && MobileWorldCodec.DecodeStopNotification(s49) == done, "server49 full guid no bool");
Reject(() => MobileWorldCodec.DecodeStopNotification(b49), "wrong49 direction");
Reject(() => MobileWorldCodec.DecodeStopRequest(s49), "wrong49 reverse direction");
foreach (var tuple in new (Packet Packet, Action<Packet> Read)[] {
    (b56, x => MobileWorldCodec.DecodeSpeedSettings(x)), (b57, x => MobileWorldCodec.DecodeSpeedAcknowledgment(x)),
    (b47, x => MobileWorldCodec.DecodeWalkRequest(x)), (b49, x => MobileWorldCodec.DecodeStopRequest(x)), (s49, x => MobileWorldCodec.DecodeStopNotification(x)) })
{
    for (int i = 0; i < tuple.Packet.Payload.Length; i++)
        Reject(() => tuple.Read(new(tuple.Packet.Opcode, tuple.Packet.Payload[..i])), "truncation");
    Reject(() => tuple.Read(new(tuple.Packet.Opcode, tuple.Packet.Payload.Concat(new byte[] { 0 }).ToArray())), "trailing");
}
Reject(() => MobileWorldCodec.EncodeSpeedSettings(speed with { Speed = float.NaN }), "nan speed");
Reject(() => MobileWorldCodec.EncodeWalkRequest(walk with { Target = new(float.PositiveInfinity, 0, 1) }), "infinite target");
Reject(() => MobileWorldCodec.EncodeWalkRequest(walk with { KeepDistance = float.NaN }), "nan K");
Reject(() => MobileWorldCodec.EncodeWalkRequest(walk with { PathIndex = uint.MaxValue }), "I overflow");
byte[] badN = (byte[])b47.Payload.Clone(); BinaryPrimitives.WriteUInt32LittleEndian(badN.AsSpan(48, 4), uint.MaxValue);
Reject(() => MobileWorldCodec.DecodeWalkRequest(new(47, badN)), "N allocation overflow");
var state = new MobileOnePathState(hero, p, d);
Check(!state.CanClick && state.TryWalk(t) is null, "no click before speed nav");
var installed = state.Install(speed); Check(installed.Opcode == 57 && state.Settings == speed && !state.Ready, "install before queue enable");
state.AcknowledgmentQueued(); Check(state.Ready && !state.CanClick, "nav still required");
Reject(() => state.Install(speed), "duplicate56");
Reject(() => state.ApplyStop(done), "unsolicited terminal");
state.Retire(); Check(!state.Ready && state.RequestStop() is null, "retire closes commands");
if (args.Length > 0)
{
    var nav = MobileOnePathState.LoadNavigation(args[0]);
    Vector3f? start = null, target = null;
    // Find a real clear segment rather than assuming fixture geometry remains frozen.
    for (int x = 20; x < 150 && start is null; x++)
        for (int z = 20; z < 120 && start is null; z++)
            if (nav.ContainsSegment(new(x, 0, z), new(x + 1, 0, z)))
            { start = new(x, 0, z); target = new(x + 1, 0, z); }
    Check(start.HasValue && target.HasValue, "fixture clear segment");
    var origin = start ?? throw new Exception("missing fixture origin");
    var destination = target ?? throw new Exception("missing fixture target");
    var one = new MobileOnePathState(hero, origin, d); one.SetNavigation(nav); one.Install(speed); one.AcknowledgmentQueued();
    Check(one.CanClick && one.TryWalk(destination)?.Opcode == 47 && !one.CanClick, "exactly one47");
    one.Advance(1d / 18); double distance = Math.Sqrt(Math.Pow(one.Motion.Position.X - origin.X, 2) + Math.Pow(one.Motion.Position.Z - origin.Z, 2));
    Check(Math.Abs(distance - 4d / 18) < .00002, "4/18 metric prediction");
    Check(one.TryWalk(origin) is null, "overlap refused"); one.Advance(1);
    Check(!one.Motion.Moving && !one.Finished && !one.CanClick, "local arrival no server success or next path");
    one.ApplyStop(new(hero, speed.SpeedEpoch, destination, d));
    Check(one.Finished && one.RequestStop() is null && !one.CanClick, "terminal no echo no next path");
    one.ApplyStop(new(hero, speed.SpeedEpoch, destination, d)); Check(one.Finished, "redundant idle49 harmless");
    var two = new MobileOnePathState(hero, origin, d); two.SetNavigation(nav); two.Install(speed); two.AcknowledgmentQueued(); two.TryWalk(destination);
    Check(two.RequestStop() is { Payload.Length: 29 } genuine && !MobileWorldCodec.DecodeStopRequest(genuine).IsKeepServerMoving && two.RequestStop() is null, "genuine stop exactly once");
    two.Retire(); two.Advance(1); Check(two.TryWalk(origin) is null, "disposed no async mutation");
}
Console.WriteLine($"PASS MobileMovementClient {count} checks");
