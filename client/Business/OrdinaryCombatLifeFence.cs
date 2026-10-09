namespace Jianxia2.Client.Business;

// NEW client ordering fence, not a resurrection or damage rule. Only validated
// current-owner packets may enter it. A stale alive skill projection cannot undo
// an observed death; a strictly newer authoritative world can establish revival.
internal sealed class OrdinaryCombatLifeFence
{
    internal readonly record struct Owner(uint Character, int Generation, string MovementSession);
    private Owner? _owner;
    private long _deathRevision = -1, _aliveWorldRevision = -1;
    private bool _blocked;

    internal bool Blocks(Owner owner) => _owner == owner && _blocked;
    internal bool AllowsSnapshot(Owner owner, long revision) =>
        _owner != owner || !_blocked && revision > _deathRevision;

    internal void ObserveWorld(Owner owner, long revision, int hp)
    {
        Enter(owner);
        if (hp <= 0) { ObserveDeath(owner, revision); return; }
        _aliveWorldRevision = Math.Max(_aliveWorldRevision, revision);
        if (revision > _deathRevision) _blocked = false;
    }

    internal void ObserveDeath(Owner owner, long revision)
    {
        Enter(owner);
        if (revision < _aliveWorldRevision) return;
        _deathRevision = Math.Max(_deathRevision, revision);
        _blocked = true;
    }

    private void Enter(Owner owner)
    {
        if (_owner == owner) return;
        Reset(); _owner = owner;
    }

    internal void Reset()
    { _owner = null; _deathRevision = _aliveWorldRevision = -1; _blocked = false; }
}
