using System.Buffers.Binary;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.PlayerGrowth;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessHost.WantedRecovery;
using Jianxia2.Shared;
using StoryReply = Jianxia2.Shared.StarterStoryReply;
using StoryEffect = Jianxia2.Shared.StarterStoryEffect;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private readonly StarterStoryService? _starterStory;
    private readonly bool _starterStoryEnabled;
    private readonly Dictionary<long, StarterMenuSession> _starterMenus = [];
    private readonly Dictionary<long, StarterInventorySession> _starterInventories = [];
    private const int StarterMenuLifetimeSeconds = 60;
    private sealed record StarterInventorySession(string Token, uint CharacterId, int Generation, long Revision,
        AdventurePosition Position, long Started, long ExpiresUnixMs);
    private sealed record StarterMenuSession(string Token, uint CharacterId, int Generation, long Revision,
        AdventurePosition Position, AdventureNavigationNpc Npc, long Started, long ExpiresUnixMs);

    private static bool StarterStoryOpcode(ushort opcode) => opcode is >= StarterStoryOp.StateRequest and <= StarterStoryOp.Close;
    private string? StarterStoryAdmission(StarterStoryCaller caller)
    {
        if (!_starterStoryEnabled || _starterStory is null) return "starter_not_enabled";
        if (_disposed || _stop.IsCancellationRequested || !_peers.TryGetValue(caller.OwnerToken, out var peer) ||
            peer.Stop.IsCancellationRequested || !HasLiveIdentity(peer) ||
            peer.Account != caller.Account || peer.Character != caller.CharacterId ||
            !_selected.TryGetValue(caller.CharacterId, out long owner) || owner != peer.Id ||
            !_store.State.Characters.TryGetValue(caller.CharacterId, out var owned) || owned.Account != caller.Account ||
            !_store.State.AdventurePlayers.TryGetValue(caller.CharacterId, out var player) ||
            player.CharacterGeneration != caller.Generation ||
            !_store.State.Gameplay.Actors.TryGetValue(caller.CharacterId, out var actor) || actor.Generation != caller.Generation)
            return "starter_owner_required";
        if (!AllBusinessSaved) return "starter_existing_save_pending";
        if (_store.PendingWantedMapEntry is not null || WantedRecoveryService.IsIsolated(_store.State, caller.CharacterId) ||
            PlayerGrowthService.IsIsolated(_store.State, caller.CharacterId)) return "starter_transition_pending";
        if (_npc.HasOwnedInteraction(new(caller.CharacterId, caller.Generation))) return "starter_other_interaction_active";
        var movement = _adventureMovement?.State(caller.CharacterId, caller.OwnerToken);
        if (movement is null) return "starter_movement_session_required";
        if (!movement.Saved) return "starter_existing_save_pending";
        if (movement.Moving) return "starter_movement_active";
        return null;
    }
    private StarterStoryCaller? StarterCaller(Peer peer)
    {
        if (peer.Account is null || peer.Character is not uint id || !_store.State.AdventurePlayers.TryGetValue(id, out var player)) return null;
        return new(id, player.CharacterGeneration, peer.Account, peer.Id);
    }
    private void HandleStarterStory(Peer peer, Packet packet, string requestId)
    {
        // Decode the exact allowed intent before doing any work. No request carries
        // actor, HP, reward, item definition, position, task variables, EXP or cash.
        object request = packet.Opcode switch
        {
            StarterStoryOp.StateRequest => Read<EmptyRequest>(packet),
            StarterStoryOp.Open => Read<StarterStoryOpenRequest>(packet),
            StarterStoryOp.Accept or StarterStoryOp.Finish => Read<StarterStoryTaskRequest>(packet),
            StarterStoryOp.Equip or StarterStoryOp.Unequip => Read<StarterStoryEquipmentRequest>(packet),
            StarterStoryOp.Close => Read<StarterStoryCloseRequest>(packet),
            _ => throw new InvalidOperationException("starter_opcode")
        };
        var caller = StarterCaller(peer);
        string? code = caller is null ? "adventure_character_required" : StarterStoryAdmission(caller);
        if (code is not null) { InvalidateStarterSessions(peer); SendStarterReply(peer, packet.Opcode, requestId, false, code, caller); return; }
        if (request is StarterStoryCloseRequest close)
        {
            bool matches = _starterMenus.TryGetValue(peer.Id, out var held) && close.Session == held.Token;
            if (matches) _starterMenus.Remove(peer.Id);
            SendStarterReply(peer, packet.Opcode, requestId, matches, matches ? "" : "starter_session_stale", caller); return;
        }
        if (request is EmptyRequest)
        {
            var view = _starterStory!.View(caller!);
            SendStarterReply(peer, packet.Opcode, requestId, view is not null, view is null ? "starter_actor_unavailable" : "", caller); return;
        }
        if (request is StarterStoryOpenRequest open)
        {
            // A new open invalidates the previous conversation even if it fails.
            _starterMenus.Remove(peer.Id);
            var view = _starterStory!.View(caller!);
            var npc = _starterStory!.NpcBindings.SingleOrDefault(n => n.Key == open.NpcKey && _starterStory.OffersNpc(n.Key));
            code = view is null ? "starter_actor_unavailable" : open.ExpectedRevision != view.Revision ? "starter_revision_stale" :
                npc is null ? "starter_npc_unsupported" : !_starterStory!.CanContact(_store.State.AdventurePlayers[caller!.CharacterId].Position, npc.Key)
                ? "starter_npc_contact_required" : null;
            if (code is null) CreateStarterMenu(peer, caller!, npc!);
            SendStarterReply(peer, packet.Opcode, requestId, code is null, code ?? "", caller); return;
        }
        var command = (StarterStoryCommand)request;
        StarterMenuSession? session = null;
        code = request is StarterStoryEquipmentRequest
            ? StarterInventoryCode(peer, caller!, command.Session, command.ExpectedRevision)
            : StarterMenuCode(peer, caller!, command.Session, command.ExpectedRevision, out session);
        if (code is not null) { SendStarterReply(peer, packet.Opcode, requestId, false, code, caller); return; }
        // Inventory actions need no NPC. If a valid menu is already open, refresh
        // that same current contact after equipment changes the objective.
        if (request is StarterStoryEquipmentRequest && _starterMenus.TryGetValue(peer.Id, out var menu))
            _ = StarterMenuCode(peer, caller!, menu.Token, menu.Revision, out session);
        var result = request switch
        {
            StarterStoryTaskRequest task when packet.Opcode == StarterStoryOp.Accept => _starterStory!.Accept(caller!, session!.Npc.Key, task.TaskId, task.ExpectedRevision),
            StarterStoryTaskRequest task => _starterStory!.Finish(caller!, session!.Npc.Key, task.TaskId, task.ExpectedRevision),
            StarterStoryEquipmentRequest item when packet.Opcode == StarterStoryOp.Equip => _starterStory!.Equip(caller!, item.InstanceId, item.ItemGeneration, item.EquipmentSlot, item.ExpectedRevision),
            StarterStoryEquipmentRequest item => _starterStory!.Unequip(caller!, item.InstanceId, item.ItemGeneration, item.EquipmentSlot, item.ExpectedRevision),
            _ => throw new InvalidOperationException("starter_command")
        };
        if (result.Accepted)
        {
            _starterInventories.Remove(peer.Id);
            _starterMenus.Remove(peer.Id);
            if (session is not null) CreateStarterMenu(peer, caller!, session.Npc);
        }
        // The accepted result is enqueued before every changed/business/world snapshot.
        SendStarterReply(peer, packet.Opcode, requestId, result.Accepted, result.Code, caller,
            result.Saved, result.Effects.Select(e => new StoryEffect(e.Kind, e.SourceId, e.Before, e.After, e.Detail)).ToArray());
        if (result.Accepted)
        {
            var capture = peer.Capture; peer.Capture = null;
            try { PublishStarterStoryChanged(peer); State(peer, ""); PublishAdventureWorlds(); }
            finally { peer.Capture = capture; }
        }
    }
    private void CreateStarterMenu(Peer peer, StarterStoryCaller caller, AdventureNavigationNpc npc)
    {
        var player = _store.State.AdventurePlayers[caller.CharacterId];
        _starterMenus[peer.Id] = new(Convert.ToHexString(RandomNumberGenerator.GetBytes(32)), caller.CharacterId,
            caller.Generation, player.Revision, player.Position, npc, _time.GetTimestamp(), checked(Now + StarterMenuLifetimeSeconds * 1000));
    }
    private string? StarterMenuCode(Peer peer, StarterStoryCaller caller, string token, long revision, out StarterMenuSession? session)
    {
        session = null;
        if (!_starterMenus.TryGetValue(peer.Id, out var held) || token != held.Token) return "starter_session_stale";
        double elapsed = _time.GetElapsedTime(held.Started, _time.GetTimestamp()).TotalSeconds;
        if (!double.IsFinite(elapsed) || elapsed < 0 || elapsed >= StarterMenuLifetimeSeconds)
        { _starterMenus.Remove(peer.Id); return "starter_session_expired"; }
        if (held.CharacterId != caller.CharacterId || held.Generation != caller.Generation ||
            !_store.State.AdventurePlayers.TryGetValue(caller.CharacterId, out var player) || player.CharacterGeneration != held.Generation ||
            player.Revision != held.Revision || player.Position != held.Position ||
            _starterStory!.NpcBindings.SingleOrDefault(n => n.Key == held.Npc.Key) != held.Npc)
        { _starterMenus.Remove(peer.Id); return "starter_session_stale"; }
        if (revision != held.Revision) return "starter_revision_stale";
        if (!_starterStory!.CanContact(player.Position, held.Npc.Key))
        { _starterMenus.Remove(peer.Id); return "starter_npc_contact_required"; }
        session = held; return null;
    }
    private StarterStoryMenu? CurrentStarterMenu(Peer peer, StarterStoryCaller caller)
    {
        if (!_starterMenus.TryGetValue(peer.Id, out var held) || StarterMenuCode(peer, caller, held.Token, held.Revision, out _) is not null) return null;
        var view = _starterStory?.View(caller, held.Npc.Key);
        return view is null ? null : new(held.Token, held.CharacterId, held.Generation, held.Revision, held.Npc.Key,
            held.Npc.Name, held.Npc.UnitySpawnId, held.Npc.UnityEntryId, held.ExpiresUnixMs, view.Tasks.Select(ProjectStarterTask).ToArray());
    }
    private void SendStarterReply(Peer peer, ushort opcode, string requestId, bool accepted, string code,
        StarterStoryCaller? caller, bool saved = true, IReadOnlyList<StoryEffect>? effects = null)
    {
        var view = caller is null ? null : _starterStory?.View(caller);
        Send(peer, StarterStoryOp.Reply, new StoryReply { RequestId = requestId, RequestOpcode = opcode,
            Enabled = _starterStoryEnabled, SwitchPolicy = _starterStoryEnabled ? _starterStory?.CityTourEnabled == true ? "new-explicit-starter261-272-enable-v1" : "new-explicit-starter261-263-enable-v1" : "original-switch-unknown",
            Accepted = accepted, Code = code, Saved = saved && AllBusinessSaved, State = view is null ? null : ProjectStarterState(view),
            Menu = caller is null ? null : CurrentStarterMenu(peer, caller),
            InventoryContext = caller is null || view is null ? null : CurrentStarterInventory(peer, caller), Effects = effects ?? [] });
    }
    private void PublishStarterStoryChanged(Peer peer)
    {
        var caller = StarterCaller(peer);
        if (caller is null || !HasLiveIdentity(peer)) return;
        var view = _starterStory?.View(caller);
        var capture = peer.Capture; peer.Capture = null;
        try { Send(peer, StarterStoryOp.Changed, new StoryReply { RequestOpcode = StarterStoryOp.Changed,
            Enabled = _starterStoryEnabled, SwitchPolicy = _starterStoryEnabled ? _starterStory?.CityTourEnabled == true ? "new-explicit-starter261-272-enable-v1" : "new-explicit-starter261-263-enable-v1" : "original-switch-unknown",
            Accepted = view is not null, Saved = AllBusinessSaved, State = view is null ? null : ProjectStarterState(view),
            Menu = CurrentStarterMenu(peer, caller),
            InventoryContext = view is null ? null : CurrentStarterInventory(peer, caller) }); }
        finally { peer.Capture = capture; }
    }
    // Reuse the existing request-id/payload cache without running the service or
    // grants again. Return current state/menu instead of resurrecting cached tokens
    // or sending an old inventory after a newer successful action.
    private bool ReplayStarterStory(Peer peer, Cached cached)
    {
        if (!StarterStoryOpcode(cached.Op)) return false;
        var caller = StarterCaller(peer);
        foreach (byte[] frame in cached.Frames)
        {
            if (BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2)) != StarterStoryOp.Reply) { peer.Enqueue(frame); continue; }
            var reply = WireJson.Decode<StoryReply>(frame.AsSpan(4));
            var view = caller is null ? null : _starterStory?.View(caller);
            Send(peer, StarterStoryOp.Reply, reply with { WasReplay = true, Saved = AllBusinessSaved,
                State = view is null ? null : ProjectStarterState(view), Menu = caller is null ? null : CurrentStarterMenu(peer, caller),
                InventoryContext = caller is null || view is null ? null : CurrentStarterInventory(peer, caller), Effects = [] });
        }
        return true;
    }
    private void InvalidateStarterSessions(Peer peer)
    {
        _starterMenus.Remove(peer.Id); _starterInventories.Remove(peer.Id);
    }
    private void ExpireStarterSessions()
    {
        foreach (long owner in _starterMenus.Keys.Concat(_starterInventories.Keys).Distinct().ToArray())
        {
            if (!_peers.TryGetValue(owner, out var peer))
            { _starterMenus.Remove(owner); _starterInventories.Remove(owner); continue; }
            var caller = StarterCaller(peer);
            if (caller is null || StarterStoryAdmission(caller) is not null)
            { InvalidateStarterSessions(peer); PublishStarterStoryChanged(peer); continue; }
            bool changed = false;
            if (_starterMenus.TryGetValue(owner, out var menu) &&
                StarterMenuCode(peer, caller, menu.Token, menu.Revision, out _) is not null) changed = true;
            if (_starterInventories.TryGetValue(owner, out var inventory) &&
                StarterInventoryCode(peer, caller, inventory.Token, inventory.Revision) is not null) changed = true;
            if (changed) PublishStarterStoryChanged(peer);
        }
    }
    private string? StarterInventoryCode(Peer peer, StarterStoryCaller caller, string token, long revision)
    {
        if (!_starterInventories.TryGetValue(peer.Id, out var held) || token != held.Token) return "starter_inventory_session_stale";
        double elapsed = _time.GetElapsedTime(held.Started, _time.GetTimestamp()).TotalSeconds;
        if (!double.IsFinite(elapsed) || elapsed < 0 || elapsed >= StarterMenuLifetimeSeconds)
        { _starterInventories.Remove(peer.Id); return "starter_inventory_session_expired"; }
        if (held.CharacterId != caller.CharacterId || held.Generation != caller.Generation ||
            !_store.State.AdventurePlayers.TryGetValue(caller.CharacterId, out var player) ||
            player.CharacterGeneration != held.Generation || player.Revision != held.Revision || player.Position != held.Position)
        { _starterInventories.Remove(peer.Id); return "starter_inventory_session_stale"; }
        return revision == held.Revision ? null : "starter_revision_stale";
    }
    private StarterStoryInventoryContext CurrentStarterInventory(Peer peer, StarterStoryCaller caller)
    {
        if (!_starterInventories.TryGetValue(peer.Id, out var held) ||
            StarterInventoryCode(peer, caller, held.Token, held.Revision) is not null)
        {
            var player = _store.State.AdventurePlayers[caller.CharacterId];
            held = new(Convert.ToHexString(RandomNumberGenerator.GetBytes(32)), caller.CharacterId, caller.Generation,
                player.Revision, player.Position, _time.GetTimestamp(), checked(Now + StarterMenuLifetimeSeconds * 1000));
            _starterInventories[peer.Id] = held;
        }
        return new(held.Token, held.CharacterId, held.Generation, held.Revision, held.ExpiresUnixMs);
    }
    private static StarterStoryTaskState ProjectStarterTask(StarterStoryTaskView task) => new(task.TaskId, task.Name,
        task.FromNpcKey, task.ToNpcKey, task.Accepted, task.Completed, task.ObjectiveMet, task.CanAccept, task.CanFinish,
        task.AcceptCode, task.FinishCode, task.AcceptDialogue, task.FinishDialogue);
    private static StarterStoryState ProjectStarterState(StarterStoryView view) => new(view.CharacterId, view.Generation,
        view.Revision, view.Level, view.Experience, view.Cash, view.FreeCells, view.CurrentWeight, view.MaximumWeight,
        view.Task3359, view.Task3378, view.Tasks.Select(ProjectStarterTask).ToArray(), view.Items.Select(item =>
            new StarterStoryItemState(item.InstanceId, item.Generation, item.Genre, item.Detail, item.Particular, item.Name,
                item.Quantity, item.BagCell, item.EquipmentSlot, item.Weight, item.RequiredLevel, item.SourceCatalogSha256)).ToArray(),
        view.MainTaskNew1B, view.SourceCatalogSha256, view.PolicyId, view.MainTaskNew6B, view.InventoryVersion);
}
