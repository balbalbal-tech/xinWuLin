using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public enum MobileLifeCostPointLoadState { Unknown, Loading, Loaded, Error }
public sealed record MobileLifeCostPointSnapshot(MobileLifeCostPointLoadState State,
    MobileLifeSkillCostPointInfo? Info, ulong? PendingSequence, string? Error,
    uint CharacterId, long ConnectionGeneration, long AuthenticationGeneration, long ScopeEpoch, bool CanQuery, bool LocalQueryLimitReached, bool ServerCapabilityConfirmed);

public sealed partial class MobileBootstrapClient
{
    private MobileLifeCostPointLoadState _lifeCostPointState;
    private MobileLifeSkillCostPointInfo? _lifeCostPointInfo;
    private string? _lifeCostPointError;
    private ulong? _lifeCostPointPending;
    // NEW local guard: at most 64 explicit reads per connection, with all issued sequence tombstones retained.
    private const int LifeCostPointReadLimit = 64;
    private readonly HashSet<ulong> _lifeCostPointSequences = [];
    private uint _lifeCostPointCharacter;
    private long _lifeCostPointConnection = -1, _lifeCostPointAuthentication = -1, _lifeCostPointScope = -1, _lifeCostPointRequestedAt;
    private CancellationTokenSource _lifeCostPointSendScope = new();
    private Task? _lifeCostPointWrite;
    // Fail closed: the current server rejects mask2. No production caller confirms this capability.
    private bool _lifeCostPointServerConfirmed;
    private long _lifeCostPointCapabilityConnection = -1;
    public bool LifeCostPointServerCapabilityConfirmed => _lifeCostPointServerConfirmed &&
        _lifeCostPointCapabilityConnection == ConnectionGeneration;
    // Explicit paired-deployment confirmation only; never a probe or an automatic enable.
    // Revoking confirmation retires the pending owner but keeps issued sequence tombstones.
    public void SetLifeCostPointServerCapabilityConfirmed(bool confirmed)
    {
        CancelLifeCostPointQuery();
        _lifeCostPointServerConfirmed = confirmed;
        _lifeCostPointCapabilityConnection = confirmed ? ConnectionGeneration : -1;
    }
    private bool LifeCostPointOwnerCurrent => LifeCostPointServerCapabilityConfirmed && CanQueryLifeSkills && _lifeCostPointCharacter != 0 &&
        _lifeCostPointCharacter == _selectingCharacter && _lifeCostPointConnection == ConnectionGeneration &&
        _lifeCostPointAuthentication == AuthenticationGeneration && _lifeCostPointScope == ScopeEpoch;
    public MobileLifeCostPointSnapshot LifeCostPoints
    {
        get
        {
            TickLifeCostPoints();
            return new(_lifeCostPointState, _lifeCostPointInfo, _lifeCostPointPending, _lifeCostPointError,
                _lifeCostPointCharacter, _lifeCostPointConnection, _lifeCostPointAuthentication, _lifeCostPointScope,
                LifeCostPointServerCapabilityConfirmed && CanQueryLifeSkills && _rpcSequence != ulong.MaxValue && _lifeCostPointSequences.Count < LifeCostPointReadLimit,
                _lifeCostPointSequences.Count >= LifeCostPointReadLimit, LifeCostPointServerCapabilityConfirmed);
        }
    }
    // Explicit read only. This request never runs as a side effect of opening the page.
    public bool TryRequestLifeCostPoints(out ulong sequence)
    {
        sequence = 0; TickLifeCostPoints();
        if (_lifeCostPointPending.HasValue || !LifeCostPointServerCapabilityConfirmed || !CanQueryLifeSkills || _rpcSequence == ulong.MaxValue ||
            _lifeCostPointSequences.Count >= LifeCostPointReadLimit) return false;
        _lifeCostPointCharacter = _selectingCharacter; _lifeCostPointConnection = ConnectionGeneration;
        _lifeCostPointAuthentication = AuthenticationGeneration; _lifeCostPointScope = ScopeEpoch;
        sequence = ++_rpcSequence; _lifeCostPointPending = sequence; _lifeCostPointSequences.Add(sequence);
        _lifeCostPointRequestedAt = _milliseconds(); _lifeCostPointState = MobileLifeCostPointLoadState.Loading;
        _lifeCostPointInfo = null; _lifeCostPointError = null;
        var packet = MobileWorldCodec.EncodeLifeSkillCostPointRequest(new(sequence));
        try
        {
            _lifeCostPointWrite = Connection.SendPacketAsync(new(packet.Opcode, packet.Payload), _lifeCostPointSendScope.Token);
            // Observe errors even if a subsequent close retires this task before the next Pump.
            _ = _lifeCostPointWrite.ContinueWith(static task => { _ = task.Exception; }, CancellationToken.None,
                TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
        }
        catch (Exception) { FailLifeCostPointQuery("send_failed"); }
        return true;
    }
    private bool TryHandleLifeCostPointRpc(RpcResponse reply)
    {
        if (!_lifeCostPointSequences.Contains(reply.Sequence)) return false;
        // The sequence belongs to this query domain, not just to a matching response shape.
        var info = reply.Error == 0 ? MobileWorldCodec.DecodeLifeSkillCostPointInfoBody(reply.Body) : null;
        if (!reply.EndOfResponse) throw new InvalidDataException("mobile_cost_point_multi_response_unavailable");
        if (reply.Error != 0 && reply.Body.Length != 0) throw new InvalidDataException("mobile_cost_point_error_body_unavailable");
        if (_lifeCostPointPending != reply.Sequence) return true;
        if (!LifeCostPointOwnerCurrent) { CancelLifeCostPointQuery(); return true; }
        _lifeCostPointPending = null;
        _lifeCostPointState = reply.Error == 0 ? MobileLifeCostPointLoadState.Loaded : MobileLifeCostPointLoadState.Error;
        _lifeCostPointInfo = info; _lifeCostPointError = reply.Error == 0 ? null : "rpc_" + reply.Error;
        return true;
    }
    private void TickLifeCostPoints()
    {
        if (_lifeCostPointCharacter != 0 && !LifeCostPointOwnerCurrent) { CancelLifeCostPointQuery(); return; }
        if (_lifeCostPointWrite is { IsCompleted: true } write)
        {
            bool failed = write.IsCanceled || write.IsFaulted;
            if (write.IsFaulted) _ = write.Exception;
            _lifeCostPointWrite = null;
            if (failed && _lifeCostPointPending.HasValue) FailLifeCostPointQuery("send_failed");
        }
        // NEW local timeout; it does not describe the original server timing rule.
        if (_lifeCostPointPending.HasValue && _milliseconds() - _lifeCostPointRequestedAt >= 5000)
            FailLifeCostPointQuery("timeout");
    }
    private void FailLifeCostPointQuery(string error)
    {
        _lifeCostPointSendScope.Cancel(); _lifeCostPointSendScope.Dispose(); _lifeCostPointSendScope = new();
        _lifeCostPointPending = null; _lifeCostPointInfo = null; _lifeCostPointState = MobileLifeCostPointLoadState.Error;
        _lifeCostPointError = error; _lifeCostPointWrite = null;
    }
    public void CancelLifeCostPointQuery()
    {
        _lifeCostPointSendScope.Cancel(); _lifeCostPointSendScope.Dispose(); _lifeCostPointSendScope = new();
        _lifeCostPointPending = null; _lifeCostPointInfo = null; _lifeCostPointError = null; _lifeCostPointWrite = null;
        _lifeCostPointState = MobileLifeCostPointLoadState.Unknown; _lifeCostPointCharacter = 0;
        _lifeCostPointConnection = _lifeCostPointAuthentication = _lifeCostPointScope = -1;
        // Retain every issued sequence tombstone until this connection is replaced.
    }
    private void ResetLifeCostPointConnection()
    {
        SetLifeCostPointServerCapabilityConfirmed(false);
        _lifeCostPointSequences.Clear();
    }
}
