using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    // Sticky for this host lifetime. Only a fresh cold-loaded host can recover.
    // Ordinary dirty/retained definite-pre-replace work keeps its normal retries.
    private bool _unpublishedRecoveryRequired;
    internal long RecoverySuppressedTicks { get; private set; }
    internal bool UnpublishedRecoveryRequired => _unpublishedRecoveryRequired;
    private bool UnpublishedStateSignaled => _ordinaryLethalTraining?.Faulted == true || _ordinaryRetaliation?.Faulted == true || _store.WholeTransitionUnpublished || _store.SecondLessonUnpublished ||
        _store.HasUnpublishedDurableSnapshot?.Invoke() == true || _ordinaryCombatFaulted ||
        _activeSkills?.WholeProposalFaulted == true || _ordinaryGrowth?.Faulted == true ||
        _ordinaryCrafting?.Faulted == true || _starterStory?.Faulted == true || _ordinaryStorage?.Faulted == true;

    // Host boundaries under _gate only, never a source's own inline
    // after-replace/before-publish validation. Normal inline publication may
    // briefly hold an unpublished marker without being a failed operation.
    private bool ObserveUnpublishedRecovery()
    {
        if (_unpublishedRecoveryRequired) return true;
        if (!UnpublishedStateSignaled) return false;
        _unpublishedRecoveryRequired = true;
        foreach (var peer in _peers.Values) { _ordinaryLoafDiscard?.Retire(peer.Id); RetireOrdinaryEarlyGas(peer.Id); _ordinaryRetaliation?.Retire(peer.Id); _ordinaryLethalTraining?.Retire(peer.Id); peer.EnterRecoveryMode(); }
        return true;
    }
    private void ObserveRecoveryTick()
    {
        if (RecoverySuppressedTicks < long.MaxValue) RecoverySuppressedTicks++;
    }
    // No actor lookup, game view, script callback, cancellation, lifecycle stage,
    // save, reward or world broadcast is legal in this connection-only detach.
    private void DetachPeerForRecovery(Peer peer)
    {
        _ordinaryLoafDiscard?.Retire(peer.Id,peer.Character);
        RetireOrdinaryEarlyGas(peer.Id,peer.Character);
        _ordinaryRetaliation?.Retire(peer.Id,peer.Character);
        _ordinaryLethalTraining?.Retire(peer.Id,peer.Character);
        if (peer.Character is uint id && _selected.TryGetValue(id, out long selected) && selected == peer.Id)
            _selected.Remove(id);
        peer.Character = null;
        if (peer.TokenHash is not null) RevokeTicket(peer.TokenHash);
        peer.TokenHash = null; peer.Account = null;
        peer.EnterRecoveryMode();
    }
    private void SendRecoveryResult(Peer peer, ushort requestOpcode, string requestId, bool success = false, bool pong = false)
    {
        if (peer.RecoveryResponseSent) return;
        peer.RecoveryResponseSent = true;
        var result = new ActionResult { RequestId = requestId, RequestOpcode = requestOpcode,
            Success = success, Error = success ? "" : "business_cold_reload_required" };
        peer.Enqueue(FrameCodec.EncodeJson(pong ? Op.Pong : Op.Result, result), recoverySafe: true);
    }
    private bool HandleRecoveryOnly(Peer peer, Packet packet, string requestId)
    {
        if (!ObserveUnpublishedRecovery()) return false;
        peer.EnterRecoveryMode();
        if (packet.Opcode == Op.Ping)
        {
            Read<EmptyRequest>(packet); SendRecoveryResult(peer, packet.Opcode, requestId, true, true);
        }
        else if (packet.Opcode == Op.Logout || packet.Opcode == Op.CharacterLeave)
        {
            Read<EmptyRequest>(packet); DetachPeerForRecovery(peer);
            SendRecoveryResult(peer, packet.Opcode, requestId, true);
        }
        else SendRecoveryResult(peer, packet.Opcode, requestId);
        return true;
    }
}
