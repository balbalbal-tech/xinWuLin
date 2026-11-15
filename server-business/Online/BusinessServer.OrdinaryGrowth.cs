using System.Buffers.Binary;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private readonly OrdinaryGrowthService? _ordinaryGrowth;
    private sealed class OrdinaryGrowthWirePeer { internal int Version = 1; }
    private readonly System.Runtime.CompilerServices.ConditionalWeakTable<Peer, OrdinaryGrowthWirePeer> _ordinaryGrowthWire = new();
    private int OrdinaryGrowthPeerVersion(Peer peer) => !peer.MobileBootstrap && peer.Character is uint id && !_store.State.MobileMetricRecords.ContainsKey(id) && _ordinaryGrowthWire.TryGetValue(peer, out var value) ? value.Version : 1;
    internal OrdinaryGrowthService? OrdinaryGrowth => _ordinaryGrowth;
    private readonly Dictionary<uint, string> _ordinaryGrowthTimerNotices = [];
    private bool _ordinaryGrowthRetryRecoveryNotice;
    private static bool OrdinaryGrowthOpcode(ushort opcode) => opcode is OrdinaryGrowthOp.StateRequest or OrdinaryGrowthOp.Upgrade;
    private OrdinaryGrowthCaller? OrdinaryCaller(Peer peer) => peer.Account is not null && peer.Character is uint id &&
        _store.State.AdventurePlayers.TryGetValue(id, out var player) ? new(id, player.CharacterGeneration, peer.Account, peer.Id) : null;
    private string? OrdinaryGrowthAdmission(OrdinaryGrowthCaller caller, bool mutation)
    {
        if (_disposed || _stop.IsCancellationRequested || !_peers.TryGetValue(caller.OwnerToken, out var peer) ||
            peer.Stop.IsCancellationRequested || !HasLiveIdentity(peer) || peer.Account != caller.Account || peer.Character != caller.CharacterId ||
            !_selected.TryGetValue(caller.CharacterId, out long owner) || owner != peer.Id ||
            !_store.State.Characters.TryGetValue(caller.CharacterId, out var owned) || owned.Account != caller.Account ||
            !_store.State.AdventurePlayers.TryGetValue(caller.CharacterId, out var player) || player.CharacterGeneration != caller.Generation ||
            !_store.State.Gameplay.Actors.TryGetValue(caller.CharacterId, out var actor) || actor.Generation != caller.Generation)
            return "ordinary_growth_owner_required";
        if(peer.MobileBootstrap)return MobileManualGrowthAdmission(peer,caller,mutation);
        if (!mutation) return null;
        if (_ordinaryCrafting?.HasPending(caller.CharacterId) == true || _ordinaryCrafting?.Faulted == true) return "craft_pending";
        // Exclude only this service's own failed timer-save latch so the serial
        // scheduler can retry it; every other source must be durable first.
        if (!OtherBusinessSaved) return "ordinary_growth_save_pending";
        if (_store.PendingWantedMapEntry is not null) return "ordinary_growth_transition_pending";
        if (_npc.HasOwnedInteraction(new(caller.CharacterId, caller.Generation))) return "ordinary_growth_interaction_active";
        if (_activeSkills?.HasPending(caller.CharacterId) == true || actor.Travel is not { FightState: 0 }) return "ordinary_growth_combat_active";
        var movement = _adventureMovement?.State(caller.CharacterId, caller.OwnerToken);
        if (movement is null) return "ordinary_growth_movement_session_required";
        if (!movement.Saved) return "ordinary_growth_save_pending";
        if (movement.Moving || _adventureMovement?.IsFullyStopped(caller.CharacterId, caller.OwnerToken) != true) return "ordinary_growth_movement_active";
        return null;
    }
    private void HandleOrdinaryGrowth(Peer peer, Packet packet, string requestId)
    {
        Versioned request = packet.Opcode == OrdinaryGrowthOp.StateRequest ? Read<EmptyRequest>(packet) : Read<OrdinaryGrowthRequest>(packet);
        int version = request.Version;
        if (version is not (1 or 2) || peer.MobileBootstrap && version != 1) throw new InvalidDataException("unsupported_version");
        int maximumLevel = OrdinaryGrowthWire.MaximumLevel(version);
        var caller = OrdinaryCaller(peer);
        bool extendedOwner = caller is not null && !_store.State.MobileMetricRecords.ContainsKey(caller.CharacterId);
        if (version == 2 && extendedOwner) _ordinaryGrowthWire.GetValue(peer, _ => new()).Version = 2;
        OrdinaryGrowthResult result;
        if (_ordinaryGrowth is null) result = new(false, AllBusinessSaved, "ordinary_growth_not_enabled");
        else if (caller is null) result = new(false, AllBusinessSaved, "ordinary_growth_owner_required");
        else if (version == 2 && !extendedOwner) result = new(false, AllBusinessSaved, "ordinary_growth_profile_unsupported");
        else if (request is OrdinaryGrowthRequest upgrade) result = _ordinaryGrowth.Upgrade(caller, upgrade);
        else result = new(_ordinaryGrowth.View(caller, maximumLevel) is not null, AllBusinessSaved, "");
        Send(peer, OrdinaryGrowthOp.Reply, new OrdinaryGrowthReply { Version = version, RequestId = requestId, RequestOpcode = packet.Opcode,
            Accepted = result.Accepted, Saved = result.Saved && AllBusinessSaved, WasReplay = result.WasReplay, Code = result.Code,
            State = caller is null ? null : _ordinaryGrowth?.View(caller, maximumLevel) });
        if (packet.Opcode == OrdinaryGrowthOp.Upgrade && result.Accepted && !result.WasReplay)
        {
            InvalidateStarterSessions(peer);
            _npc.Detach(new(caller!.CharacterId, caller.Generation));
            var capture = peer.Capture; peer.Capture = null;
            try { PublishOrdinaryGrowthChanged(peer); State(peer, ""); PublishStarterStoryChanged(peer); PublishStarterTrainingChanged(peer); PublishNoviceHuntingChanged(peer); PublishAdventureWorlds(); }
            finally { peer.Capture = capture; }
        }
    }
    private bool ReplayOrdinaryGrowth(Peer peer, Packet packet, string requestId, Cached cached)
    {
        if (!OrdinaryGrowthOpcode(packet.Opcode)) return false;
        var caller = OrdinaryCaller(peer);
        if (caller is null || OrdinaryGrowthAdmission(caller, false) is not null)
        { Result(peer, packet.Opcode, requestId, false, "ordinary_growth_owner_required"); return true; }
        var frame = cached.Frames.FirstOrDefault(f => BinaryPrimitives.ReadUInt16LittleEndian(f.AsSpan(2)) == OrdinaryGrowthOp.Reply);
        if (frame is null) return false;
        var original = WireJson.Decode<OrdinaryGrowthReply>(frame.AsSpan(4));
        if (packet.Opcode == OrdinaryGrowthOp.Upgrade && original.Accepted)
        { HandleOrdinaryGrowth(peer, packet, requestId); return true; }
        Send(peer, OrdinaryGrowthOp.Reply, original with { WasReplay = true, Saved = AllBusinessSaved, State = _ordinaryGrowth?.View(caller, OrdinaryGrowthWire.MaximumLevel(original.Version)) });
        return true;
    }
    private void PublishOrdinaryGrowthChanged(Peer peer)
    {
        var caller = OrdinaryCaller(peer);
        if (_ordinaryGrowth is null || caller is null || OrdinaryGrowthAdmission(caller, false) is not null) return;
        var capture = peer.Capture; peer.Capture = null;
        int version = OrdinaryGrowthPeerVersion(peer);
        try { Send(peer, OrdinaryGrowthOp.Changed, new OrdinaryGrowthReply { Version = version, RequestOpcode = OrdinaryGrowthOp.Changed,
            Accepted = true, Saved = AllBusinessSaved, State = _ordinaryGrowth.View(caller, OrdinaryGrowthWire.MaximumLevel(version)) }); }
        finally { peer.Capture = capture; }
    }
    private void TickOrdinaryGrowth()
    {
        if (_ordinaryGrowth is null) return;
        foreach (uint id in AuthenticatedWorldOwners())
        {
            if (!_selected.TryGetValue(id, out long owner) || !_peers.TryGetValue(owner, out var peer)) continue;
            var caller = OrdinaryCaller(peer); if (caller is null) continue;
            var result = _ordinaryGrowth.Tick(caller);
            if (result.Accepted)
            {
                _ordinaryGrowthTimerNotices.Remove(id); InvalidateStarterSessions(peer);
                PublishOrdinaryGrowthChanged(peer); State(peer, ""); PublishStarterStoryChanged(peer); PublishStarterTrainingChanged(peer); PublishNoviceHuntingChanged(peer); PublishAdventureWorlds();
            }
            else if (result.Code is "ordinary_growth_save_failed" or "ordinary_growth_admission_failed" or "ordinary_growth_book_unsupported")
            {
                if (_ordinaryGrowthTimerNotices.GetValueOrDefault(id) != result.Code)
                { _ordinaryGrowthTimerNotices[id] = result.Code; PublishOrdinaryGrowthChanged(peer); }
            }
        }
    }
    private void PruneOrdinaryGrowthRetries()
    {
        if (_ordinaryGrowth is null) return;
        // Compute actual ownership under the server gate. A retiring old peer
        // cannot clear a still-live replacement peer's retry barrier.
        var owners = _selected.Where(pair => _peers.TryGetValue(pair.Value, out var peer) &&
            !peer.Stop.IsCancellationRequested && peer.Character == pair.Key && HasLiveIdentity(peer))
            .Select(pair => pair.Key).ToHashSet();
        var retired = _ordinaryGrowth.ReleaseUnownedRetries(owners);
        if (retired.Count != 0) _ordinaryGrowthRetryRecoveryNotice = true;
        foreach (uint id in retired) _ordinaryGrowthTimerNotices.Remove(id);
    }
    private void PublishOrdinaryGrowthRetryRecovery()
    {
        if (!_ordinaryGrowthRetryRecoveryNotice || !AllBusinessSaved) return;
        _ordinaryGrowthRetryRecoveryNotice = false;
        // A static menu may have observed Saved=false only because another
        // owner's discarded timer proposal held the shared barrier. Republish
        // current equal-revision views; never execute a skill or timer to refresh UI.
        foreach (uint id in AuthenticatedWorldOwners())
        {
            if (!_selected.TryGetValue(id, out long owner) || !_peers.TryGetValue(owner, out var peer) || peer.Stop.IsCancellationRequested) continue;
            var capture = peer.Capture; peer.Capture = null;
            try
            {
                State(peer, ""); PublishOrdinaryGrowthChanged(peer); PublishStarterStoryChanged(peer); PublishStarterTrainingChanged(peer); PublishNoviceHuntingChanged(peer);
                if (_activeSkills is not null && _store.State.ActiveSkills.ContainsKey(id))
                    Send(peer, ActiveSkillOp.Changed, ActiveSkillView(peer,id));
                if (_combatSkills is not null && _store.State.CombatSkills.ContainsKey(id))
                    Send(peer, CombatSkillOp.Changed, _combatSkills.Snapshot(id) with { Saved = true });
            }
            finally { peer.Capture = capture; }
        }
        PublishAdventureWorlds();
    }
}
