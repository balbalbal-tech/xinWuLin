namespace Jianxia2.Client.Business;

internal readonly record struct NewWarningKey(long Sequence, uint Attacker, long AttackerGeneration,
    string Target, long TargetGeneration, string WorldEpoch, uint MapId);

/// <summary>One authority stream per exact receive owner. Monotonic tombstones keep
/// End-before-Start and replaced sequences retired without an unbounded ledger.</summary>
internal sealed class NewWarningSequenceGate
{
    private object? _owner;
    private long _high;
    private NewWarningKey? _bound;
    internal NewWarningKey? Active { get; private set; }
    internal long Deadline { get; private set; }
    internal void SetOwner(object? owner)
    {
        if (ReferenceEquals(owner, _owner)) return;
        _owner = owner; _high = 0; _bound = null; Active = null; Deadline = 0;
    }
    internal bool Start(object owner, NewWarningKey key, long deadline)
    {
        if (!ReferenceEquals(owner, _owner) || key.Sequence <= 0 || key.Sequence < _high) return false;
        if (key.Sequence == _high)
            return _bound == key && Active == key; // A duplicate never renews Deadline.
        _high = key.Sequence; _bound = key; Active = key; Deadline = deadline;
        return true;
    }
    internal bool End(object owner, NewWarningKey key)
    {
        if (!ReferenceEquals(owner, _owner) || key.Sequence <= 0 || key.Sequence < _high) return false;
        if (key.Sequence == _high && _bound != key) return false;
        _high = key.Sequence; _bound = key; Active = null; Deadline = 0;
        return true;
    }
    internal void Retire()
    { Active = null; Deadline = 0; } // Preserve tombstone until the receive owner changes.
}
