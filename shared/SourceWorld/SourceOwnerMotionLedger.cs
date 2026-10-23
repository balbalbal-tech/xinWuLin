namespace Jianxia2.Shared.SourceWorld;

public enum SourceOwnerMotionAdmission { New, Duplicate, Completed, Stale, WrongScope, Conflict, Busy, Retired }
public sealed record SourceOwnerMotionDecision(SourceOwnerMotionAdmission Admission, SourceOwnerMotionTerminal? Replay = null);

// One instance per server-created selection lease. The Host gate must serialize all calls.
// Check does not enqueue a native command. CommitAccepted is only called after the
// original queue accepts it, synchronously under that same gate (no await gap).
public sealed class SourceOwnerMotionLedger
{
    private readonly SourceOwnerMotionScope _scope;
    private ulong _highWater, _active;
    private string? _startDigest, _stopDigest, _completedStartDigest, _completedStopDigest;
    private SourceOwnerMotionTerminal? _completed;
    private bool _retired;
    public SourceOwnerMotionLedger(SourceOwnerMotionScope scope)
    { if (!scope.IsValid) throw new ArgumentException("owner_motion_scope"); _scope = scope; }

    public SourceOwnerMotionDecision Check(SourceOwnerMotionCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        if (_retired) return new(SourceOwnerMotionAdmission.Retired);
        if (command.Scope != _scope) return new(SourceOwnerMotionAdmission.WrongScope);
        if (_completed is { } done && command.Operation == done.Operation)
        {
            string? known = command.Kind == SourceOwnerMotionKind.Start ? _completedStartDigest : _completedStopDigest;
            if (known is not null && known != command.Digest) return new(SourceOwnerMotionAdmission.Conflict);
            // A first late stop after natural completion only replays the receipt.
            // Remember its digest to reject a differently encoded second late stop.
            if (command.Kind == SourceOwnerMotionKind.Stop && known is null) _completedStopDigest = command.Digest;
            return new(SourceOwnerMotionAdmission.Completed, done);
        }
        if (command.Operation < _highWater || command.Operation == _highWater && command.Operation != _active)
            return new(SourceOwnerMotionAdmission.Stale);
        if (command.Operation == _active)
        {
            string? known = command.Kind == SourceOwnerMotionKind.Start ? _startDigest : _stopDigest;
            return new(known is null ? SourceOwnerMotionAdmission.New : known == command.Digest ?
                SourceOwnerMotionAdmission.Duplicate : SourceOwnerMotionAdmission.Conflict);
        }
        if (_active != 0) return new(SourceOwnerMotionAdmission.Busy);
        if (_highWater == ulong.MaxValue || command.Kind != SourceOwnerMotionKind.Start || command.Operation != _highWater + 1)
            return new(SourceOwnerMotionAdmission.Conflict);
        return new(SourceOwnerMotionAdmission.New);
    }
    public void CommitAccepted(SourceOwnerMotionCommand command)
    {
        if (Check(command).Admission != SourceOwnerMotionAdmission.New) throw new InvalidOperationException("owner_motion_admission_changed");
        if (command.Kind == SourceOwnerMotionKind.Start)
        { _highWater = command.Operation; _active = command.Operation; _startDigest = command.Digest; _stopDigest = null; }
        else _stopDigest = command.Digest;
    }
    // This is NOT a proof-producing API. The caller must first bind the admitted
    // native queue token to this operation, observe that exact token consumed,
    // verify the original runtime is idle with its queue empty, and successfully
    // save the matching snapshot. Never call from a predicted point or stopped
    // event alone. Runtime and durable revisions belong to separate domains.
    public SourceOwnerMotionTerminal CompleteAfterDurableCommit(ulong operation, SourceOwnerTerminalReason reason,
        SourceOwnerPoint position, ulong runtimeRevision, ulong durableRevision)
    {
        if (_retired || _active == 0 || operation != _active ||
            reason == SourceOwnerTerminalReason.ExplicitStopCommandConsumed && _stopDigest is null)
            throw new InvalidOperationException("owner_motion_terminal_owner");
        var terminal = new SourceOwnerMotionTerminal(_scope, operation, reason, position, runtimeRevision, durableRevision);
        if (!terminal.IsValid) throw new InvalidDataException("owner_motion_terminal");
        _completed = terminal; _completedStartDigest = _startDigest; _completedStopDigest = _stopDigest;
        _active = 0; _startDigest = null; _stopDigest = null; return terminal;
    }
    public void Retire()
    { _retired = true; _active = 0; _startDigest = null; _stopDigest = null; _completed = null; _completedStartDigest = null; _completedStopDigest = null; }
}
