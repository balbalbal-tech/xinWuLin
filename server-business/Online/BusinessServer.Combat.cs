using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private readonly WantedWorldService? _wantedWorld;
    internal WantedWorldService? WantedWorld => _wantedWorld;
    private WantedWorldService RequireWorld() => _wantedWorld ?? throw new InvalidOperationException("wanted_combat_not_enabled");

    private WantedCombatReply CombatState(uint actorId, ushort opcode, bool accepted = true, string code = "")
    {
        var world = RequireWorld();
        if (!world.IsSaved) world.RetrySave();
        // This retries only an existing shared snapshot. It does not rerun a
        // source callback, replenish HP, allocate a target, or advance a clock.
        _ = RequireLifecycle().State(actorId);
        var snapshot = _store.State.WantedLifecycles.ContainsKey(actorId) ? world.Snapshot(actorId) : null;
        if (snapshot?.Player is null)
        { accepted = false; if (code.Length == 0) code = "wanted_combat_player_state_unknown"; }
        if (!AllBusinessSaved)
        { accepted = false; if (code.Length == 0) code = "wanted_combat_save_failed"; }
        string notice = "";
        if (_store.State.WantedLifecycles.TryGetValue(actorId, out var profile) && profile.RecoveryBlocked &&
            profile.WorldOperation?.Kind is "death" or "companion-death")
        {
            // The committed strike remains visible. A failed ordered source suffix
            // must never be described as a completed reward by an otherwise good hit.
            if (code.Length == 0) code = profile.ResultCode.Length != 0
                ? profile.ResultCode : "wanted_combat_source_recovery_required";
            notice = "已提交的攻击与源脚本前序效果保留；死亡脚本尚未完整完成，需要恢复处理。";
        }
        return new()
        {
            CharacterId = actorId, Generation = _store.State.Gameplay.Actors[actorId].Generation,
            RequestOpcode = opcode, Accepted = accepted, Saved = AllBusinessSaved, Code = code, Notice = notice,
            Snapshot = snapshot, Events = world.Events(actorId)
        };
    }

    private void CombatReply(Peer peer, ushort opcode, string requestId, WantedCombatReply reply)
    {
        var response = reply with { RequestId = requestId, RequestOpcode = opcode, Saved = reply.Saved && AllBusinessSaved };
        if (WireJson.Encode(response).Length > FrameCodec.MaxPayload) throw new InvalidDataException("wanted_combat_wire_budget");
        Send(peer, WantedCombatOp.Reply, response);
    }

    private void HandleCombat(Peer peer, uint actorId, Packet packet, string requestId)
    {
        var world = RequireWorld();
        // Source expiry wins over a new attack made after its actual deadline.
        // Earlier persisted death receipts have already been dispatched by Handle.
        foreach (uint changed in (_wantedRecovery is null && _playerGrowth is null) || AllBusinessSaved ? RequireLifecycle().TickDue() : Array.Empty<uint>())
            if (changed != actorId) { PublishLifecycleChanged(changed); PublishCombatChanged(changed); }
        switch (packet.Opcode)
        {
            case WantedCombatOp.StateRequest:
                Read<WantedCombatStateRequest>(packet);
                CombatReply(peer, packet.Opcode, requestId, CombatState(actorId, packet.Opcode));
                break;
            case WantedCombatOp.OpenTarget:
                CombatReply(peer, packet.Opcode, requestId, RequireLifecycle().OpenTarget(actorId, Read<WantedCombatTargetRequest>(packet)));
                break;
            case WantedCombatOp.ChooseTarget:
                CombatReply(peer, packet.Opcode, requestId, RequireLifecycle().ChooseTarget(actorId, Read<WantedCombatChooseRequest>(packet)));
                State(peer, "");
                break;
            case WantedCombatOp.CloseTarget:
                var closed = RequireLifecycle().CloseTarget(actorId, Read<WantedCombatTargetRequest>(packet));
                peer.ClearReplies(); CombatReply(peer, packet.Opcode, requestId, closed);
                break;
            case WantedCombatOp.Attack:
                var attack = world.Attack(actorId, Read<WantedCombatTargetRequest>(packet));
                foreach (uint changed in RequireLifecycle().DispatchPendingDeaths())
                    if (changed != actorId) { PublishLifecycleChanged(changed); PublishCombatChanged(changed); }
                CombatReply(peer, packet.Opcode, requestId, CombatState(actorId, packet.Opcode, attack.Accepted, attack.Code));
                State(peer, "");
                break;
        }
    }

    private bool HasLiveIdentity(Peer peer) => peer.Account is not null &&
        _tickets.TryGetValue(peer.TokenHash ?? "", out var ticket) && ticket.Account == peer.Account && ticket.Expires > Now;

    private IReadOnlySet<uint> AuthenticatedWorldOwners() => _selected
        .Where(pair => _peers.TryGetValue(pair.Value, out var peer) && peer.Character == pair.Key && !peer.TravelTerminal && HasLiveIdentity(peer))
        .Select(pair => pair.Key).ToHashSet();

    private void PublishCombatChanged(uint actorId)
    {
        if (_wantedWorld is null || !_selected.TryGetValue(actorId, out long owner) || !_peers.TryGetValue(owner, out var peer)) return;
        if (!HasLiveIdentity(peer))
        { Unselect(peer); peer.Account = null; peer.TokenHash = null; peer.ClearReplies(); return; }
        var response = CombatState(actorId, WantedCombatOp.Changed) with { RequestId = "", RequestOpcode = WantedCombatOp.Changed };
        if (WireJson.Encode(response).Length > FrameCodec.MaxPayload) throw new InvalidDataException("wanted_combat_wire_budget");
        // A timer push is not part of an unrelated request's replay cache.
        var capture = peer.Capture; peer.Capture = null;
        try { Send(peer, WantedCombatOp.Changed, response); }
        finally { peer.Capture = capture; }
        PublishRecoveryChanged(actorId);
        PublishGrowthChanged(actorId);
    }
}
