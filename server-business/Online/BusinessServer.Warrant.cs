using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private readonly WantedWarrantService? _wantedWarrant;
    internal WantedWarrantService? WantedWarrant => _wantedWarrant;
    private void HandleWarrant(Peer peer, uint id, Packet packet, string requestId)
    {
        var service = _wantedWarrant ?? throw new InvalidOperationException("wanted_warrant_profile_not_enabled");
        // Decode before admitting source or even refreshing deadlines. Strict read
        // rejects map, time, VIP and raw callback fields, duplicate keys upstream.
        Versioned request = packet.Opcode switch
        {
            WantedWarrantOp.StateRequest => Read<WantedWarrantStateRequest>(packet),
            WantedWarrantOp.Use => Read<WantedWarrantUseRequest>(packet),
            WantedWarrantOp.Choose => Read<WantedWarrantChooseRequest>(packet),
            WantedWarrantOp.Close => Read<WantedWarrantCloseRequest>(packet),
            _ => throw new InvalidOperationException("wanted_warrant_opcode")
        };
        if (service.IsSaved && ((_wantedRecovery is null && _playerGrowth is null) || AllBusinessSaved)) DrainBeforeWarrant();
        if (packet.Opcode == WantedWarrantOp.StateRequest) service.Detach(id);
        WantedWarrantReply result = request switch
        {
            WantedWarrantUseRequest use => service.Use(id, use),
            WantedWarrantChooseRequest choose => service.Choose(id, choose),
            WantedWarrantCloseRequest close => service.Close(id, close),
            _ => service.State(id)
        };
        // This executes only after the item Lua stack is gone. Even a partial
        // NewWorld prefix is an actual arrival; dirty prefixes wait for checkpoint.
        HashSet<uint> arrived = [];
        if (service.IsSaved && ((_wantedRecovery is null && _playerGrowth is null) || AllBusinessSaved))
        {
            arrived = ReplayWantedMapEntries();
            result = service.Refresh(result);
        }
        if (packet.Opcode == WantedWarrantOp.Close) peer.ClearReplies();
        Send(peer, WantedWarrantOp.Reply, result with { RequestId = requestId, RequestOpcode = packet.Opcode, Saved = result.Saved && AllBusinessSaved });
        State(peer, "");
        // Publish this operation's arrival only after its owned response. A push
        // must not retire the caller's pending epoch before its result is seen.
        foreach (uint changed in arrived) { PublishLifecycleChanged(changed); PublishCombatChanged(changed); }
    }
    private void DrainBeforeWarrant()
    {
        var changed = RequireLifecycle().DispatchPendingDeaths().ToHashSet();
        changed.UnionWith(ReplayWantedMapEntries());
        changed.UnionWith(RequireLifecycle().TickDue());
        foreach (uint id in changed) { PublishLifecycleChanged(id); PublishCombatChanged(id); }
        PublishStaleWarrantSessions();
    }
    private void PublishStaleWarrantSessions()
    {
        if (_wantedWarrant is null) return;
        foreach (uint id in _wantedWarrant.RetireStaleSessions()) PublishWarrantChanged(id);
    }
    private void PublishWarrantChanged(uint id)
    {
        if (_wantedWarrant is null || !_selected.TryGetValue(id, out long owner) || !_peers.TryGetValue(owner, out var peer)) return;
        if (peer.Account is null || !_tickets.TryGetValue(peer.TokenHash ?? "", out var ticket) || ticket.Account != peer.Account || ticket.Expires <= Now)
        { Unselect(peer); peer.Account = null; peer.TokenHash = null; peer.ClearReplies(); return; }
        var result = _wantedWarrant.State(id);
        // A lifecycle/timer notification never joins an unrelated replay cache.
        var capture = peer.Capture; peer.Capture = null;
        try { Send(peer, WantedWarrantOp.Changed, result with { RequestId = "", RequestOpcode = WantedWarrantOp.Changed, Saved = result.Saved && AllBusinessSaved, Dialogue = null }); }
        finally { peer.Capture = capture; }
    }
}
