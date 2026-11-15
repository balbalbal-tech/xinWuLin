using System.Buffers.Binary;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private readonly OrdinaryCraftingService? _ordinaryCrafting;
    internal OrdinaryCraftingService? OrdinaryCrafting => _ordinaryCrafting;
    private static bool OrdinaryCraftingOpcode(ushort op) => op is OrdinaryCraftingOp.StateRequest or OrdinaryCraftingOp.Start or OrdinaryCraftingOp.Cancel or OrdinaryRestOp.Start or OrdinaryRestOp.Cancel;
    private OrdinaryCraftingCaller? CraftCaller(Peer p) => p.Account is not null && p.Character is uint id && _store.State.AdventurePlayers.TryGetValue(id, out var player)
        ? new(id, player.CharacterGeneration, p.Account, p.Id) : null;
    private bool OtherCraftingSaved => OtherBusinessSaved && (_ordinaryGrowth?.IsSaved ?? true);
    private string? CraftAdmission(OrdinaryCraftingCaller caller, bool mutation)
    {
        var growthCaller = new Jianxia2.BusinessHost.OrdinaryGrowth.OrdinaryGrowthCaller(caller.CharacterId, caller.Generation, caller.Account, caller.OwnerToken);
        string? identity = OrdinaryGrowthAdmission(growthCaller, false);
        if (identity is not null) return "craft_owner_required";
        if (!mutation) return null;
        if (!OtherCraftingSaved) return "craft_save_pending";
        if (_store.PendingWantedMapEntry is not null) return "craft_transition_pending";
        if (_npc.HasOwnedInteraction(new(caller.CharacterId, caller.Generation))) return "craft_interaction_active";
        var actor = _store.State.Gameplay.Actors[caller.CharacterId];
        if (_activeSkills?.HasPending(caller.CharacterId) == true || actor.Travel is not { FightState: 0 }) return "craft_combat_active";
        var move = _adventureMovement?.State(caller.CharacterId, caller.OwnerToken);
        if (move is null) return "craft_movement_session_required";
        if (!move.Saved) return "craft_save_pending";
        if (move.Moving || _adventureMovement?.IsFullyStopped(caller.CharacterId, caller.OwnerToken) != true) return "craft_movement_active";
        return null;
    }
    private void HandleOrdinaryCrafting(Peer peer, Packet packet, string requestId)
    {
        object request = packet.Opcode switch { OrdinaryCraftingOp.Start => Read<OrdinaryCraftingStartRequest>(packet),
            OrdinaryCraftingOp.Cancel => Read<OrdinaryCraftingCancelRequest>(packet),
            OrdinaryRestOp.Start=>Read<OrdinaryRestStartRequest>(packet), OrdinaryRestOp.Cancel=>Read<OrdinaryRestCancelRequest>(packet), _ => Read<EmptyRequest>(packet) };
        var caller = CraftCaller(peer);
        OrdinaryCraftingResult result = _ordinaryCrafting is null ? new(false, AllBusinessSaved, "craft_not_enabled") :
            caller is null ? new(false, AllBusinessSaved, "craft_owner_required") : request switch {
                OrdinaryCraftingStartRequest start => _ordinaryCrafting.Start(caller, start),
                OrdinaryCraftingCancelRequest cancel => _ordinaryCrafting.Cancel(caller, cancel),
                OrdinaryRestStartRequest start=>_ordinaryCrafting.StartRest(caller,new(start.RequestId,start.RequestId,caller.CharacterId,start.Generation,start.ExpectedActorRevision,start.ExpectedPlayerRevision)),
                OrdinaryRestCancelRequest cancel=>_ordinaryCrafting.CancelRest(caller,new(cancel.RequestId,cancel.RestRequestId,caller.CharacterId,cancel.Generation,cancel.ExpectedActorRevision,cancel.ExpectedPlayerRevision)),
                _ => new(_ordinaryCrafting.View(caller) is not null, AllBusinessSaved, "") };
        // A fresh crafting read must also refresh the actor-backed life-skill journal.
        // This is read synchronization only; mutation admission and receipt handling are unchanged.
        if (packet.Opcode == OrdinaryCraftingOp.StateRequest && result.Accepted && result.Saved && AllBusinessSaved &&
            caller is not null && CraftAdmission(caller, false) is null)
            State(peer, "");
        Send(peer, OrdinaryCraftingOp.Reply, new OrdinaryCraftingReply { RequestId = requestId, RequestOpcode = packet.Opcode,
            Accepted = result.Accepted, Saved = result.Saved && AllBusinessSaved, WasReplay = result.WasReplay, Code = result.Code,
            State = caller is null ? null : _ordinaryCrafting?.View(caller) });
        if (request is OrdinaryCraftingCommand && result.Accepted && !result.WasReplay) PublishCraftMutation(peer);
    }
    private bool ReplayOrdinaryCrafting(Peer peer, Packet packet, string requestId, Cached cached)
    {
        if (!OrdinaryCraftingOpcode(packet.Opcode)) return false;
        var caller = CraftCaller(peer);
        if (caller is null || CraftAdmission(caller, false) is not null) { Result(peer, packet.Opcode, requestId, false, "craft_owner_required"); return true; }
        var frame = cached.Frames.FirstOrDefault(f => BinaryPrimitives.ReadUInt16LittleEndian(f.AsSpan(2)) == OrdinaryCraftingOp.Reply);
        if (frame is null) return false;
        var original = WireJson.Decode<OrdinaryCraftingReply>(frame.AsSpan(4));
        if ((packet.Opcode is OrdinaryRestOp.Start or OrdinaryRestOp.Cancel) || packet.Opcode != OrdinaryCraftingOp.StateRequest && original.Accepted) { HandleOrdinaryCrafting(peer, packet, requestId); return true; }
        var current = _ordinaryCrafting?.View(caller);
        if (packet.Opcode == OrdinaryCraftingOp.StateRequest && original.Accepted && AllBusinessSaved && current is not null)
            State(peer, "");
        Send(peer, OrdinaryCraftingOp.Reply, original with { WasReplay = true, Saved = AllBusinessSaved, State = current }); return true;
    }
    private void PublishOrdinaryCraftingChanged(Peer peer)
    {
        var caller = CraftCaller(peer); if (_ordinaryCrafting is null || caller is null || CraftAdmission(caller, false) is not null) return;
        var capture = peer.Capture; peer.Capture = null;
        try { Send(peer, OrdinaryCraftingOp.Changed, new OrdinaryCraftingReply { RequestOpcode = OrdinaryCraftingOp.Changed, Accepted = true,
            Saved = AllBusinessSaved, State = _ordinaryCrafting.View(caller) }); } finally { peer.Capture = capture; }
    }
    private void PublishCraftMutation(Peer peer)
    {
        InvalidateStarterSessions(peer); var capture = peer.Capture; peer.Capture = null;
        try { PublishOrdinaryCraftingChanged(peer); State(peer, ""); PublishStarterStoryChanged(peer); PublishStarterTrainingChanged(peer); PublishOrdinaryGrowthChanged(peer); PublishAdventureWorlds(); }
        finally { peer.Capture = capture; }
    }
    private void TickOrdinaryCrafting()
    {
        if (_ordinaryCrafting is null) return;
        foreach (uint id in AuthenticatedWorldOwners())
        {
            if (!_selected.TryGetValue(id, out var owner) || !_peers.TryGetValue(owner, out var peer)) continue;
            var caller = CraftCaller(peer); if (caller is null) continue;
            var result = _ordinaryCrafting.Tick(caller); if (result.Accepted) PublishCraftMutation(peer);
        }
    }
}
