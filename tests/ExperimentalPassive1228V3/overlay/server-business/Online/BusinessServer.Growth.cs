using Jianxia2.BusinessHost.PlayerGrowth;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private readonly PlayerGrowthService? _playerGrowth;
    internal PlayerGrowthService? PlayerGrowth => _playerGrowth;

    private void HandleGrowth(Peer peer, uint characterId, Packet packet, string requestId)
    {
        var service = _playerGrowth ?? throw new InvalidOperationException("player_growth_not_enabled");
        PlayerGrowthReply result;
        if (packet.Opcode == PlayerGrowthOp.StateRequest)
        {
            Read<PlayerGrowthStateRequest>(packet);
            result = service.State(characterId);
        }
        else
        {
            // The client supplies revision fences only. EXP, level, potential,
            // derived values and callback names are never accepted from the wire.
            var request = Read<PlayerGrowthRequest>(packet);
            if (AllBusinessSaved && !PlayerGrowthService.IsIsolated(_store.State, characterId))
                foreach (uint changed in RequireLifecycle().TickDue())
                    if (changed != characterId) { PublishLifecycleChanged(changed); PublishCombatChanged(changed); }
            result = service.Upgrade(characterId, request);
        }
        var response = result with { RequestId = requestId, RequestOpcode = packet.Opcode, Saved = result.Saved && AllBusinessSaved };
        if (WireJson.Encode(response).Length > FrameCodec.MaxPayload) throw new InvalidDataException("player_growth_wire_budget");
        Send(peer, PlayerGrowthOp.Reply, response);
        // The correlated result precedes unsolicited derived-state updates, so
        // the request owner can finish its operation before retiring old views.
        if (packet.Opcode == PlayerGrowthOp.Upgrade)
        {
            State(peer, "");
            PublishCombatChanged(characterId);
        }
    }

    private void PublishGrowthChanged(uint characterId)
    {
        if (_playerGrowth is null || !_store.State.PlayerGrowth.ContainsKey(characterId) ||
            !_selected.TryGetValue(characterId, out long owner) || !_peers.TryGetValue(owner, out var peer)) return;
        if (!HasLiveIdentity(peer))
        { Unselect(peer); peer.Account = null; peer.TokenHash = null; peer.ClearReplies(); return; }
        var result = _playerGrowth.State(characterId);
        var response = result with { RequestId = "", RequestOpcode = PlayerGrowthOp.Changed, Saved = result.Saved && AllBusinessSaved };
        if (WireJson.Encode(response).Length > FrameCodec.MaxPayload) throw new InvalidDataException("player_growth_wire_budget");
        var capture = peer.Capture; peer.Capture = null;
        try { Send(peer, PlayerGrowthOp.Changed, response); }
        finally { peer.Capture = capture; }
    }

    private void PublishGrowthResumeChanged(uint characterId)
    {
        if (!_selected.TryGetValue(characterId, out long owner) || !_peers.TryGetValue(owner, out var peer)) return;
        if (!HasLiveIdentity(peer))
        { Unselect(peer); peer.Account = null; peer.TokenHash = null; peer.ClearReplies(); return; }
        var capture = peer.Capture; peer.Capture = null;
        try
        {
            // A resumed upgrade can finish after the client left the growth page.
            // Publish canonical actor and combat state too; CombatChanged carries
            // exactly one subsequent growth push through the usual helper.
            State(peer, "");
            PublishCombatChanged(characterId);
        }
        finally { peer.Capture = capture; }
    }

    private bool RetryLegacySourceCheckpoints()
    {
        // These owners all save the same snapshot. Retry their retained state
        // before the shared admission barrier, without invoking source effects.
        // Movement owns its separate dirty-actor notification in TickAdventure.
        if (!_npc.IsSaved && !_npc.Checkpoint()) return false;
        if (_wanted is not null && !_wanted.RetryCheckpoint()) return false;
        if (_wantedTurnIn is not null && !_wantedTurnIn.RetryCheckpoint()) return false;
        if (_wantedWorld is not null && !_wantedWorld.IsSaved && !_wantedWorld.RetrySave()) return false;
        return _wantedLifecycle?.RetryCheckpoint() ?? true;
    }

    private static bool SnapshotReadOnlyOpcode(ushort opcode) => opcode is CombatTestPassive1228Op.StateRequest or BusinessOp.StateRequest or BusinessOp.EventsRequest or
        WantedOp.StateRequest or WantedTurnInOp.StateRequest or WantedLifecycleOp.StateRequest or WantedCombatOp.StateRequest or
        WantedWarrantOp.StateRequest or WantedRecoveryOp.StateRequest or PlayerGrowthOp.StateRequest or TrainingOp.StateRequest or
        StarterStoryOp.StateRequest or StarterTrainingOp.StateRequest or NoviceHuntingOp.StateRequest or AdventureOp.WorldRequest or AdventureMovementOp.StateRequest or AdventureMovementOp.Stop or PathMovementOp.Stop or ActiveSkillOp.StateRequest or OrdinaryCombatOp.StateRequest;

    private static bool GrowthReadOnlyOpcode(ushort opcode) => opcode is PlayerGrowthOp.StateRequest or PlayerGrowthOp.Upgrade or
        BusinessOp.StateRequest or BusinessOp.EventsRequest or WantedCombatOp.StateRequest or WantedLifecycleOp.StateRequest or
        WantedWarrantOp.StateRequest or WantedRecoveryOp.StateRequest;
}
