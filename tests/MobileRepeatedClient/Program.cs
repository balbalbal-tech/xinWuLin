using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Jianxia2.Client.Networking.MobileBootstrap;
using System.Text.Json;
using Packet = Jianxia2.MobileWorldProtocol.Packet;

int count = 0;
void Check(bool value, string name) { if (!value) throw new Exception(name); count++; }
void Reject(Action action, string name)
{
    try { action(); }
    catch (Exception e) when (e is InvalidOperationException or InvalidDataException) { count++; return; }
    throw new Exception("accepted " + name);
}
Packet[] Packets(IReadOnlyList<MobilePathWriterAction> actions) => actions.Where(a => !a.FlushProof).Select(a => a.Packet!).ToArray();
void Order(IReadOnlyList<MobilePathWriterAction> actions, params ushort[] expected)
{
    var packets = Packets(actions);
    Check(packets.Select(p => p.Opcode).SequenceEqual(expected), "wire action order " + string.Join(",", expected));
    for (int i = 0; i < actions.Count; i++)
        if (actions[i].Packet is { Opcode: 47 or 49 }) Check(i > 0 && actions[i - 1].FlushProof, "proof barrier before movement");
}
var hero = ObjGuid.Create(37, 11, 9);
var origin = new Vector3f(10, 0, 10);
var facing = new Vector3f(0, 0, 1);
var speed = new MobileSpeedSettings(0xfedcba98, 0x87654321, 4);
// Synthetic native-shaped single square: deterministic unit geometry, NOT evidence of real scene provenance.
using var navJson = JsonDocument.Parse("""
{"kind":"unity-native-navmesh-v16","vertices":[0,0,100,0,100,100,0,100],"polygons":[{"vertices":[0,1,2,3]}],"portals":[]}
""");
var nav = NavigationMesh.FromJson(navJson.RootElement);
MobileRepeatedPathState New()
{
    var state = new MobileRepeatedPathState(hero, origin, facing);
    state.SetNavigation(nav); state.Install(speed);
    var initial = state.DrainActions(); Order(initial, 57);
    Check(MobileWorldCodec.DecodeSpeedAcknowledgment(Packets(initial)[0]) == new MobileSpeedAcknowledgment(speed.SpeedEpoch, speed.AckKey), "57 unchanged");
    state.AcknowledgmentQueued(); return state;
}
MobilePathOperation Walk(MobileRepeatedPathState state, Vector3f target) => state.TryWalk(target) ?? throw new Exception("walk rejected");

var notReady = new MobileRepeatedPathState(hero, origin, facing);
Check(!notReady.CanClick && notReady.TryWalk(new(11, 0, 10)) is null, "before install closed");
notReady.Install(speed); Reject(notReady.AcknowledgmentQueued, "ack before FIFO transfer");
notReady.DrainActions(); notReady.AcknowledgmentQueued(); Check(!notReady.CanClick, "nav required");
notReady.SetNavigation(nav); Check(notReady.CanClick, "ready after nav");
Reject(() => notReady.Install(speed), "duplicate speed");
Reject(() => new MobileRepeatedPathState(hero, origin, facing).Install(speed with { Speed = 8 }), "NEW speed4 restriction");

var replace = New();
var a = Walk(replace, new(20, 0, 10)); replace.Advance(a, 1d / 18);
var captured = replace.Motion;
var b = Walk(replace, new(10, 0, 20));
var replacement = replace.DrainActions(); Order(replacement, 47, 47);
var b47 = MobileWorldCodec.DecodeWalkRequest(Packets(replacement)[1]);
Check(b47.Position == captured.Position && b47.Direction == captured.Direction, "replacement47 snapshots old displayed P/D");
Check(replace.Motion.Direction.Z > 0 && replace.Motion.Direction.X < 0, "local B direction changes immediately");
Check(!replace.TryComplete(a), "old A completion suppressed");
replace.Advance(a, 1); Check(replace.Motion.Position == captured.Position, "old frame cannot advance B");
Check(ReferenceEquals(replace.ActiveOperation, b) && replace.Motion.Moving && replace.DrainActions().Count == 0, "old completion cleanup cannot clear B");
Check(!replace.TryComplete(b) && ReferenceEquals(replace.ActiveOperation, b), "premature completion cannot teleport or stop");

void Frames(MobileRepeatedPathState state, MobilePathOperation op, double seconds)
{ for(int i=0;i<(int)(seconds*60);i++) state.Advance(op,1d/60); }
var completed = New(); var ca = Walk(completed, new(11, 0, 10));
Frames(completed, ca, 1);
Check(completed.ActiveOperation is null && !completed.Motion.Moving && completed.CanClick, "local completion immediately reopens click");
var finalA = completed.Motion;
var cb = Walk(completed, new(11, 0, 20));
var completionThenClick = completed.DrainActions(); Order(completionThenClick, 47, 49, 47);
var a49 = MobileWorldCodec.DecodeStopRequest(Packets(completionThenClick)[1]);
Check(a49.Position == finalA.Position && a49.Direction == finalA.Direction && !a49.IsKeepServerMoving, "49 immutable completion snapshot");
Check(!completed.TryComplete(ca) && ReferenceEquals(completed.ActiveOperation, cb), "duplicate Last completion cannot clear B");
Check(completed.DrainActions().Count == 0, "duplicate completion emits nothing");

var stopped = New(); var sa = Walk(stopped, new(20, 0, 10)); stopped.Advance(sa, 1d / 18);
var atStop = stopped.Motion;
Check(stopped.RequestStop() && !stopped.RequestStop(), "explicit stop exactly once");
var sb = Walk(stopped, new(10, 0, 20));
var stopThenClick = stopped.DrainActions(); Order(stopThenClick, 47, 49, 47);
var explicitStop = MobileWorldCodec.DecodeStopRequest(Packets(stopThenClick)[1]);
Check(explicitStop.Position == atStop.Position && explicitStop.Direction == atStop.Direction, "stop uses current P/D not A target or B target");
Check(!stopped.TryComplete(sa) && ReferenceEquals(stopped.ActiveOperation, sb), "stop invalidates old completion");

var delayed = New(); var da = Walk(delayed, new(11, 0, 10)); Frames(delayed, da, 1);
var firstBatch = delayed.DrainActions(); // writer blocked here; no send yet
Walk(delayed, new(12, 0, 10)); var secondBatch = delayed.DrainActions();
Order(firstBatch.Concat(secondBatch).ToArray(), 47, 49, 47);
Check(Packets(firstBatch)[1].Payload.Length == 29, "queued49 remains legal despite newer operation");
var action49 = firstBatch.Single(x => x.Packet?.Opcode == 49);
var mutableCopy = action49.Packet!; Array.Fill(mutableCopy.Payload, (byte)0);
Check(MobileWorldCodec.DecodeStopRequest(action49.Packet!).Position == new Vector3f(11, 0, 10), "consumer cannot mutate action snapshot");
Check(delayed.DrainActions().Count == 0, "drain transfers exactly once");

var zero = New(); var za = Walk(zero, origin);
Check(!zero.Motion.Moving && zero.ActiveOperation is null && zero.CanClick, "zero-length settles without ACK");
Walk(zero, new(11, 0, 10)); var zeroActions = zero.DrainActions(); Order(zeroActions, 47, 49, 47);
Check(MobileWorldCodec.DecodeStopRequest(Packets(zeroActions)[1]).Position == origin, "zero49 captures origin");
Check(!zero.TryComplete(za), "late zero callback no effect");

var race = New(); var ra = Walk(race, new(11, 0, 10)); var rb = Walk(race, new(12, 0, 10));
race.Advance(ra, 1); Check(!race.TryComplete(ra), "click wins completion race");
Order(race.DrainActions(), 47, 47);
Frames(race, rb, 1); Check(!race.RequestStop(), "natural completion wins stop race"); Order(race.DrainActions(), 49);
var inverse = New(); var ia = Walk(inverse, new(11, 0, 10));
Check(inverse.RequestStop(), "stop wins completion race"); inverse.Advance(ia, 1); Check(!inverse.TryComplete(ia), "old completion after stop"); Order(inverse.DrainActions(), 47, 49);

var retired = New(); var oldToken = Walk(retired, new(11, 0, 10)); retired.Retire(); retired.Retire();
Check(retired.IsRetired && !retired.CanClick && !retired.Motion.Moving && retired.ActiveOperation is null, "retire clears local scope");
Check(retired.DrainActions().Count == 0 && !retired.RequestStop() && retired.TryWalk(origin) is null, "retire drops only untransferred scope actions");
retired.Advance(oldToken, 1); Check(!retired.TryComplete(oldToken), "retired callbacks ignored");
Reject(() => retired.Install(speed), "retired cannot reinstall"); Reject(() => retired.SetNavigation(nav), "retired cannot attach nav");
var nextScope = New(); var nextToken = Walk(nextScope, new(11, 0, 10));
nextScope.Advance(oldToken, 1); Check(!nextScope.TryComplete(oldToken) && ReferenceEquals(nextScope.ActiveOperation, nextToken), "cross-scope token rejected");

var invalid = New();
Check(invalid.TryWalk(new(float.NaN, 0, 10)) is null && invalid.TryWalk(new(101, 0, 10)) is null && invalid.TryWalk(new(10, 1, 10)) is null, "invalid or blocked target rejected");
var good = Walk(invalid, new(11, 0, 10)); var before = invalid.Motion;
invalid.Advance(good, double.NaN); invalid.Advance(good, -1); invalid.Advance(good, double.PositiveInfinity);
Check(invalid.Motion == before, "invalid clocks ignored");
Check(invalid.TryWalk(new(101, 0, 10)) is null && ReferenceEquals(invalid.ActiveOperation, good), "invalid replacement preserves A");
Reject(() => invalid.SetNavigation(nav), "navigation frozen after first walk");
Exception? wrongThread = null;
var thread = new Thread(() => { try { invalid.RequestStop(); } catch (Exception e) { wrongThread = e; } }); thread.Start(); thread.Join();
Check(wrongThread is InvalidOperationException && ReferenceEquals(invalid.ActiveOperation, good), "wrong-thread event rejected before mutation");

var pressure = New(); MobilePathOperation? last = null;
for (int i = 0; i < 128; i++) last = Walk(pressure, new(20, 0, 10));
Reject(() => pressure.TryWalk(new(30, 0, 10)), "outbox backpressure before replacement");
Check(ReferenceEquals(pressure.ActiveOperation, last), "backpressure leaves active operation unchanged");
Reject(() => pressure.RequestStop(), "full outbox cannot lose stop49");
Reject(() => pressure.Advance(last!, 1), "full outbox cannot advance past unqueueable completion");
Check(ReferenceEquals(pressure.ActiveOperation, last) && pressure.Motion.Position == origin, "backpressure preserves stop state and pose");
var queued = pressure.DrainActions(); Check(Packets(queued).Length == 128 && Packets(queued).All(p => p.Opcode == 47), "no coalescing of queued starts");
Check(pressure.RequestStop(), "stop succeeds after ordered transfer"); Order(pressure.DrainActions(), 49);

var repeat = New();
for (int i = 1; i <= 3; i++)
{
    var token = Walk(repeat, new(10 + i, 0, 10)); Frames(repeat, token, 1);
    Check(repeat.CanClick && !repeat.Motion.Moving, "repeated completion has no terminal ACK latch");
}
Order(repeat.DrainActions(), 47, 49, 47, 49, 47, 49);
var zeroReplace = New(); var previous = Walk(zeroReplace, new(20, 0, 10)); Walk(zeroReplace, origin);
Order(zeroReplace.DrainActions(), 47, 47, 49);
Check(!zeroReplace.TryComplete(previous) && !zeroReplace.RequestStop(), "zero replacement never manufactures old A stop");

// Wire remains stock47/49: local identity never enters payload.
Check(Packets(replacement).All(p => p.Payload.Length == 64), "47 stock single-point payload64");
Check(Packets(stopThenClick)[1].Payload.Length == 29 && b47.PathIndex == 0 && b47.Points.Count == 1 && b47.SpeedEpoch == speed.SpeedEpoch, "stock fields unchanged");
int originalChecks=count;
Check(originalChecks==119,"retained original119 semantic checks");
foreach(int fps in new[]{60,144})
{
 var smooth=New();var op=Walk(smooth,new(18,0,10));smooth.DrainActions();float lastX=10;
 for(int frame=0;frame<fps;frame++)
 {
  smooth.Advance(op,1d/fps);float x=smooth.Motion.Position.X;
  Check(x>lastX,"every render frame advances at "+fps);lastX=x;
 }
 Check(Math.Abs(smooth.Motion.Position.X-14)<0.00001,"one render second distance4 at "+fps);
 for(int frame=0;frame<fps+2;frame++){smooth.Advance(op,1d/fps);Check(smooth.Motion.Position.X<=18,"no endpoint overshoot");}
 Check(!smooth.Motion.Moving&&smooth.Motion.Position.X==18,"exact endpoint");Order(smooth.DrainActions(),49);
 Check(!smooth.TryComplete(op)&&!smooth.RequestStop()&&smooth.DrainActions().Count==0,"render completion49 once");
}
var capped=New();var cappedOp=Walk(capped,new(20,0,10));capped.DrainActions();capped.Advance(cappedOp,10);
Check(capped.Motion.Position.X==10.5f,"source Hero125ms cap limits speed4 to0.5");capped.Advance(cappedOp,0);
Check(capped.Motion.Position.X==10.5f,"large delta leaves no catchup budget");
count += OwnerGoalCases.Run();
count += OwnerCreationCases.Run();
Console.WriteLine($"PASS MobileRepeatedClient {count} checks; synthetic clear-segment unit fixture; no facade/server/GS integration claim");
