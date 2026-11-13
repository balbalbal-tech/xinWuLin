using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Source-backed local projection (SpellCooldownInfo.Load/GetRemainder), adapted
// to the NEW host snapshot protocol. This only gates input/displays time. It
// never changes server state, spends gas, generates events, or queues a cast.
internal sealed class ActiveSkillCooldown(Func<long> monotonicMilliseconds)
{
    private uint _character;
    private int _generation;
    private long _revision, _serverTime, _deadline, _sampleAt, _remaining, _latestAt;
    internal bool HasSnapshot { get; private set; }
    internal long RemainingMs
    {
        get
        {
            if (!HasSnapshot) return 0;
            long now = Now();
            // A clock regression must never finish or lengthen an existing CD.
            long elapsed = now >= _sampleAt ? now - _sampleAt : 0;
            return elapsed >= _remaining ? 0 : _remaining - elapsed;
        }
    }
    private long Now() => _latestAt = Math.Max(_latestAt, monotonicMilliseconds());
    internal bool Ready => HasSnapshot && RemainingMs == 0;
    internal void Clear()
    {
        HasSnapshot = false;
        _character = 0; _generation = 0;
        _revision = _serverTime = _deadline = _sampleAt = _remaining = _latestAt = 0;
    }
    internal bool Observe(ActiveSkillState state)
    {
        if (state.CharacterId == 0 || state.Generation <= 0 || state.Revision < 0 ||
            state.ServerTimeMs < 0 || state.CooldownUntilMs < 0) return false;
        if (HasSnapshot)
        {
            // Changing owners requires the controller's explicit retirement.
            if (state.CharacterId != _character || state.Generation != _generation ||
                state.Revision < _revision || state.ServerTimeMs < _serverTime ||
                state.CooldownUntilMs < _deadline) return false;
            // Identical/replayed samples cannot restart or shorten a countdown.
            if (state.ServerTimeMs == _serverTime && state.CooldownUntilMs == _deadline)
            { _revision = state.Revision; return true; }
        }
        long reported = state.CooldownUntilMs > state.ServerTimeMs
            ? state.CooldownUntilMs - state.ServerTimeMs : 0;
        _remaining = Math.Max(RemainingMs, reported);
        _sampleAt = Now();
        _character = state.CharacterId; _generation = state.Generation;
        _revision = state.Revision; _serverTime = state.ServerTimeMs;
        _deadline = state.CooldownUntilMs; HasSnapshot = true;
        return true;
    }
}
