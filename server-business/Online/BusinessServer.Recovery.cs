using Jianxia2.BusinessHost.WantedRecovery;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private readonly WantedRecoveryService? _wantedRecovery;
    internal WantedRecoveryService? WantedRecovery => _wantedRecovery;
    private void HandleRecovery(Peer peer, uint id, Packet packet, string requestId)
    {
        var service = _wantedRecovery ?? throw new InvalidOperationException("wanted_recovery_not_enabled");
        // Strictly decode before source or deadline work. There is no raw destination,
        // cost, HP, task, character selector or callback in the request schema.
        WantedRecoveryReply result;
        if (packet.Opcode == WantedRecoveryOp.StateRequest)
        { Read<WantedRecoveryStateRequest>(packet); result = service.State(id); }
        else
        {
            var request = Read<WantedRecoveryRequest>(packet);
            // Preserve due source cancellation/expiry ordering before the new manual
            // action. If it changes revision, the supplied fence truthfully becomes stale.
            if (AllBusinessSaved && !WantedRecoveryService.IsIsolated(_store.State, id))
                foreach (uint changed in RequireLifecycle().TickDue())
                    if (changed != id) { PublishLifecycleChanged(changed); PublishCombatChanged(changed); }
            result = service.Recover(id, request);
        }
        Send(peer, WantedRecoveryOp.Reply, result with { RequestId = requestId, RequestOpcode = packet.Opcode, Saved = result.Saved && AllBusinessSaved });
    }
    private void PublishRecoveryChanged(uint id)
    {
        if (_wantedRecovery is null || !_selected.TryGetValue(id, out long owner) || !_peers.TryGetValue(owner, out var peer)) return;
        if (!HasLiveIdentity(peer)) { Unselect(peer); peer.Account = null; peer.TokenHash = null; peer.ClearReplies(); return; }
        var reply = _wantedRecovery.State(id);
        var capture = peer.Capture; peer.Capture = null;
        try { Send(peer, WantedRecoveryOp.Changed, reply with { RequestId = "", RequestOpcode = WantedRecoveryOp.Changed, Saved = reply.Saved && AllBusinessSaved }); }
        finally { peer.Capture = capture; }
    }
    private static bool RecoveryReadOnlyOpcode(ushort opcode) => opcode is WantedRecoveryOp.StateRequest or WantedRecoveryOp.Recover or
        PlayerGrowthOp.StateRequest or BusinessOp.StateRequest or BusinessOp.EventsRequest or WantedCombatOp.StateRequest or WantedLifecycleOp.StateRequest or WantedWarrantOp.StateRequest;
}
