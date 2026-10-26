using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // The authenticated skill stream already binds account, ticket, selection,
    // character and generation. Its stable session is a reference to that binding,
    // not a second authenticated session or a server-side copy of client arrays.
    private sealed record CombatTestWorldScope(string MovementSession, string MapEpoch,
        int Map, int GsMap, int ClientMap, int? CombatGsMap, int? CombatClientMap, string? CombatPolicy, string? CombatEpoch,
        string? Rules, string? Source, string? Deployment, double? ApproachReach);

    private CombatTestWorldScope? CombatTestWorldScopeFor(Peer peer, CombatTestCaller caller, CombatTestState state)
    {
        var movement = _adventureMovement?.State(caller.CharacterId, caller.PeerId);
        if (movement is null || !_travelSelections.TryGetValue(peer.Id, out var selection) ||
            selection.Generation != caller.Generation || selection.Session != movement.Session ||
            !_store.State.AdventurePlayers.TryGetValue(caller.CharacterId, out var player) ||
            selection.Epoch != CombatTestTravelEpoch(player) || state.Map != movement.GsMap) return null;
        var combat = state.Combat;
        return new(movement.Session, selection.Epoch, state.Map, movement.GsMap, movement.ClientMap, combat?.GsMap, combat?.ClientMap,
            combat?.PolicyId, combat?.Epoch, combat?.RulesSha256, combat?.SourceCatalogSha256, combat?.DeploymentId,state.CombatApproachReach);
    }

    // Pure encoder preparation shared with the focused Host fixture. It always
    // measures the actual full envelope first; omission cannot conceal overflow.
    internal static CombatTestReply PrepareCombatTestWorldReply(CombatTestReply full,
        CombatTestWorldSyncRequest? request, bool scopeMatches)
    {
        if(!CombatTestApproachReachContract.Valid(full.State?.CombatApproachReach))
            throw new InvalidDataException("combat_test_approach_reach_domain");
        full=full with{Version=CombatTestApproachReachContract.ReplyVersion(full.State)};
        var metadata = full.WorldSync;
        if (metadata is not null && (!CombatTestWorldSyncCodec.ValidMetadata(metadata) ||
            WireJson.Encode(full).Length - WireJson.Encode(full with { WorldSync = null }).Length > CombatTestWorldSyncCodec.MaximumMetadataBytes))
            throw new InvalidDataException("combat_test_world_sync_metadata_capacity");
        if (WireJson.Encode(full).Length > CombatTestWorldSyncCodec.MaximumPayloadBytes)
            throw new InvalidDataException("combat_test_world_sync_payload_capacity");
        if (full.RequestOpcode != CombatTestOp.StateRequest || !full.Accepted || !full.Saved ||
            !full.SkillsDetached || full.State is not {} state || metadata is null || request is null ||
            !CombatTestWorldSyncCodec.ValidRequest(request) || !scopeMatches ||
            request.KnownCombatEpoch != (state.Combat?.Epoch ?? "")) return full;
        bool inventory = request.InventoryHash == metadata.Inventory.Hash;
        bool monsters = request.MonsterHash == metadata.Monsters.Hash;
        var result = full with {
            WorldSync = metadata with {
                Inventory = metadata.Inventory with { Mode = inventory ? "unchanged" : "snapshot" },
                Monsters = metadata.Monsters with { Mode = monsters ? "unchanged" : "snapshot" }
            },
            State = state with {
                Items = inventory ? [] : state.Items,
                Combat = monsters && state.Combat is {} combat ? combat with { Monsters = [] } : state.Combat
            }
        };
        if (WireJson.Encode(result).Length - WireJson.Encode(result with { WorldSync = null }).Length > CombatTestWorldSyncCodec.MaximumMetadataBytes)
            throw new InvalidDataException("combat_test_world_sync_metadata_capacity");
        if (WireJson.Encode(result).Length > CombatTestWorldSyncCodec.MaximumPayloadBytes)
            throw new InvalidDataException("combat_test_world_sync_payload_capacity");
        return result;
    }

    private void SendCombatTestWorldReply(Peer peer, CombatTestCaller caller, CombatTestReply full,
        CombatTestWorldSyncRequest? request = null)
    {
        bool detached = CombatTestSkillsDetached(peer, caller);
        if (!detached || peer.WorldSyncSkillSession != peer.SkillSync?.Session)
        { peer.WorldSyncSkillSession = null; peer.WorldSyncScope = null; }
        bool opted = peer.WorldSyncSkillSession is not null;
        bool negotiate = full.RequestOpcode == CombatTestOp.StateRequest && request is not null &&
            CombatTestWorldSyncCodec.ValidRequest(request) && detached;
        CombatTestWorldScope? scope = full.State is {} state ? CombatTestWorldScopeFor(peer, caller, state) : null;
        if (scope != peer.WorldSyncScope) peer.WorldSyncScope = null;
        bool eligible = (opted || negotiate && full.Accepted) &&
            (request is null || CombatTestWorldSyncCodec.ValidRequest(request)) && full.Saved && detached && scope is not null &&
            _combatTest?.IsSaved == true && AllBusinessSaved;
        if (eligible) full = full with { WorldSync = CombatTestWorldSyncCodec.Snapshot(full.State!) };
        CombatTestReply reply;
        try { reply = PrepareCombatTestWorldReply(full, request, opted && scope is not null && scope == peer.WorldSyncScope); }
        catch (InvalidDataException)
        {
            // Do not send a compact frame for an unrepresentable full state.
            peer.WorldSyncSkillSession = null; peer.WorldSyncScope = null; throw;
        }
        if (ObserveUnpublishedRecovery() || CombatTestAuthority(caller, false) is not null ||
            peer.TokenHash is null || !_tickets.TryGetValue(peer.TokenHash, out var ticket) ||
            ticket.Account != caller.Account || ticket.Revoked || ticket.Expires <= Now) return;
        peer.AuthorizeQuest283Publication(ticket);
        Send(peer, CombatTestOp.Reply, reply);
        if (eligible) { peer.WorldSyncSkillSession = peer.SkillSync!.Session; peer.WorldSyncScope = scope; }
    }
}
