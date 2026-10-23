using Jianxia2.Shared.SourceWorld;

int checks = 0;
void Check(bool value, string description) { checks++; if (!value) throw new Exception(description); }
void Reject(Action action) { checks++; try { action(); } catch (InvalidDataException) { return; } throw new Exception("expected malformed rejection"); }
var scope = new SourceOwnerMotionScope(Guid.Parse("acb1d61c-b254-4ad1-a82e-349c82a00ffc"), 0x0001000b0000002a, 0x0001000800000001, 17, 9);
var changed = scope with { Lease = Guid.Parse("c7790e45-3203-49f3-a33f-fb5415d6f75c") };
// Pure ledger/codec tests intentionally use opaque payload fixtures, not a claim
// that this byte array is a valid original 47. Host validates original payloads.
SourceOwnerMotionCommand Command(ulong id, SourceOwnerMotionKind kind, byte data = 1) => new(scope, id, kind, new byte[] { data });
var start = Command(1, SourceOwnerMotionKind.Start);
var stop = Command(1, SourceOwnerMotionKind.Stop);
var decoded = SourceOwnerMotionCodec.Decode(SourceOwnerMotionCodec.Encode(start));
Check(decoded.Scope == scope && decoded.Operation == 1 && decoded.Digest == start.Digest, "command roundtrip preserves complete scope");
var copy = start.CopyOriginalPayload(); copy[0] = 22;
Check(start.CopyOriginalPayload()[0] == 1, "payload defensive copy");
Reject(() => SourceOwnerMotionCodec.Decode(new byte[9000]));
var malformed = SourceOwnerMotionCodec.Encode(start); malformed[54] = 2;
Reject(() => SourceOwnerMotionCodec.Decode(malformed));
var terminal = new SourceOwnerMotionTerminal(scope, 1, SourceOwnerTerminalReason.WalkCommandCompletedCauseUnknown,
    new(53.200000000001, 45.408000000003), 7, 91);
Check(SourceOwnerMotionCodec.DecodeTerminal(SourceOwnerMotionCodec.EncodeTerminal(terminal)) == terminal, "double terminal and separate revisions roundtrip");
Reject(() => SourceOwnerMotionCodec.EncodeTerminal(terminal with { Position = new(double.NaN, 0) }));
var ledger = new SourceOwnerMotionLedger(scope);
Check(ledger.Check(start).Admission == SourceOwnerMotionAdmission.New, "new start");
ledger.CommitAccepted(start);
Check(ledger.Check(start).Admission == SourceOwnerMotionAdmission.Duplicate, "duplicate start no enqueue");
Check(ledger.Check(Command(1, SourceOwnerMotionKind.Start, 2)).Admission == SourceOwnerMotionAdmission.Conflict, "altered duplicate start");
Check(ledger.Check(Command(2, SourceOwnerMotionKind.Start)).Admission == SourceOwnerMotionAdmission.Busy, "one active operation");
ledger.CommitAccepted(stop);
Check(ledger.Check(stop).Admission == SourceOwnerMotionAdmission.Duplicate, "duplicate stop no enqueue");
var completed = ledger.CompleteAfterDurableCommit(1, SourceOwnerTerminalReason.ExplicitStopCommandConsumed, new(1, 2), 4, 27);
ledger.CommitAccepted(Command(2, SourceOwnerMotionKind.Start));
Check(ledger.Check(stop) == new SourceOwnerMotionDecision(SourceOwnerMotionAdmission.Completed, completed), "late old stop replays old receipt, never stops operation2");
Check(ledger.Check(Command(1, SourceOwnerMotionKind.Stop, 2)).Admission == SourceOwnerMotionAdmission.Conflict, "altered old stop rejected");
Check(ledger.Check(Command(2, SourceOwnerMotionKind.Start)).Admission == SourceOwnerMotionAdmission.Duplicate, "operation2 still active");
Check(ledger.Check(new(changed, 2, SourceOwnerMotionKind.Stop, new byte[] { 1 })).Admission == SourceOwnerMotionAdmission.WrongScope, "retired lease cannot affect current");
ledger.Retire();
Check(ledger.Check(Command(2, SourceOwnerMotionKind.Stop)).Admission == SourceOwnerMotionAdmission.Retired, "retired ledger fenced");
var natural = new SourceOwnerMotionLedger(scope); natural.CommitAccepted(start);
var naturalEnd = natural.CompleteAfterDurableCommit(1, SourceOwnerTerminalReason.WalkCommandCompletedCauseUnknown, new(3, 4), 5, 29);
natural.CommitAccepted(Command(2, SourceOwnerMotionKind.Start));
Check(natural.Check(stop).Replay == naturalEnd, "first late stop after natural completion cannot enqueue");
Check(natural.Check(Command(1, SourceOwnerMotionKind.Stop, 2)).Admission == SourceOwnerMotionAdmission.Conflict, "first late stop digest cached");
var client = new SourceOwnerMotionClient(scope, new(0, 0));
var clientFirst=client.Click(new(1,2));Check(clientFirst?.Operation == 1, "first client start");
client.PredictedArrival(1);
Check(client.WaitingForAuthority, "prediction does not complete operation");
Check(client.Click(new(3, 4)) is null, "replacement waits for bounded segment, no stop");
Check(client.Click(new(5, 6)) is null, "newest target replaces pending without second stop");
Check(!client.ApplyTerminal(terminal with { Scope = changed }, out _), "wrong lease terminal ignored");
var clientEnd=terminal with {Position=clientFirst!.Value.Target!.Value};
Check(client.ApplyTerminal(clientEnd, out var next) && next is { Operation: 2, Kind: SourceOwnerMotionKind.Start }, "matching terminal starts toward latest target");
Check(next!.Value.Target is { } step && Math.Abs(Math.Sqrt(Math.Pow(step.X-clientEnd.Position.X,2)+Math.Pow(step.Z-clientEnd.Position.Z,2))-2)<.000001 && step.X>clientEnd.Position.X && step.Z>clientEnd.Position.Z, "next segment is bounded to 2m");
Check(client.Stop()?.Kind == SourceOwnerMotionKind.Stop && client.Stop() is null, "explicit stop sends once");
Check(!client.ApplyTerminal(completed, out _), "duplicate old terminal cannot clear operation2");
client.Retire();
Check(client.Click(new(8, 9)) is null && !client.ApplyTerminal(terminal with { Operation = 2 }, out _), "retired client immutable");
var segments = new SourceOwnerMotionClient(scope,new(0,0),1);
var first=segments.Click(new(20,0));
Check(first is {Target:{X:1,Z:0}}, "long destination first segment bounded");
segments.Click(new(0,5));
Check(segments.ApplyTerminal(terminal with {Position=new(1,0)},out var redirected) && redirected is {Operation:2}, "latest target replaces long continuation");
Check(redirected!.Value.Target is { } redir && redir.Z>0 && redir.X<1, "redirect is from authoritative endpoint");
Check(segments.ApplyTerminal(terminal with {Operation=2,Position=new(1,0)},out var noProgress) && noProgress is null, "no-progress terminal cannot loop forever");
var stopped = new SourceOwnerMotionClient(scope,new(0,0));stopped.Click(new(10,0));stopped.Stop();
Check(stopped.ApplyTerminal(terminal with {Reason=SourceOwnerTerminalReason.ExplicitStopCommandConsumed,Position=new(.5,0)},out var noNext) && noNext is null, "explicit stop clears continuation");
Console.WriteLine($"PASS {checks} pure checks; no native FIFO, persistence, networking or game acceptance claim.");
