using System.Buffers.Binary;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private CombatTestService? _combatTest;
    internal CombatTestService? CombatTest => _combatTest;
    private string _combatTestMovementSession = "";
    // NEW test-only placement. Original model reused, never claimed original NPC.
    private static readonly Vec3 CombatTestNpcPosition = new(76, 0, 79);
    private static bool CombatTestOpcode(ushort op) => op is CombatTestOp.StateRequest or CombatTestOp.Open or CombatTestOp.Command or CombatTestSkillSyncOp.Query or CombatTestSkillRangeOp.Query;
    private CombatTestCaller? CombatTestCallerFor(Peer peer) => peer.Account is not null && peer.Character is uint id &&
        _store.State.AdventurePlayers.TryGetValue(id, out var p) ? new(id, p.CharacterGeneration, peer.Account, peer.Id) : null;
    private string? CombatTestAuthority(CombatTestCaller caller, bool mutation)
    {
        if (_disposed || _stop.IsCancellationRequested || !_peers.TryGetValue(caller.PeerId, out var peer) || peer.Stop.IsCancellationRequested ||
            peer.TravelTerminal || !HasLiveIdentity(peer) || peer.Account != caller.Account || peer.Character != caller.CharacterId ||
            !_selected.TryGetValue(caller.CharacterId, out var selected) || selected != peer.Id ||
            !_store.State.Characters.TryGetValue(caller.CharacterId, out var owned) || owned.Account != caller.Account ||
            !_store.State.AdventurePlayers.TryGetValue(caller.CharacterId, out var p) || p.CharacterGeneration != caller.Generation ||
            !_store.State.Gameplay.Actors.TryGetValue(caller.CharacterId, out var a) || a.Generation != caller.Generation)
            return "combat_test_owner_required";
        if (!mutation) return null;
        // TravelSourcesSaved intentionally excludes the store's own inline hold.
        if (!TravelSourcesSaved()) return "combat_test_save_pending";
        if (!_combatTestReturning && !TravelAllowsMovement(caller.CharacterId)) return "combat_test_map_loading";
        var movement = _adventureMovement?.State(caller.CharacterId, caller.PeerId);
        if (movement is null || movement.Session != _combatTestMovementSession) return "combat_test_movement_session_stale";
        if (!movement.Saved || movement.Moving || _adventureMovement!.IsFullyStopped(caller.CharacterId, caller.PeerId) != true)
            return "combat_test_movement_active";
        if (_npc.HasOwnedInteraction(new(caller.CharacterId, caller.Generation)) || _activeSkills?.HasPending(caller.CharacterId) == true ||
            _ordinaryCrafting?.HasPending(caller.CharacterId) == true || _store.PendingWantedMapEntry is not null || a.Travel?.PartyId is not null)
            return "combat_test_actor_busy";
        return null;
    }
    private string? CombatTestContact(CombatTestCaller caller)
    {
        if (_adventureNavigation is null || !_store.State.AdventurePlayers.TryGetValue(caller.CharacterId, out var p) || p.Position.Map != 100 ||
            !_adventureNavigation.Contains(p.Position) || !AdventureNavigation.TryQuantize(CombatTestNpcPosition.X, CombatTestNpcPosition.Z, out var npc) ||
            AdventureNavigation.Distance(AdventureNavigation.Project(p.Position), CombatTestNpcPosition) > AdventureNavigation.InteractionRadius ||
            !_adventureNavigation.ContainsSegment(p.Position, npc)) return "combat_test_npc_out_of_range";
        return null;
    }
    private AdventureVisibleNpc CombatTestVisibleNpc(StoredAdventurePlayer p) => new(CombatTestContract.NpcKey, "战斗测试员", "npc_10094",
        CombatTestNpcPosition, 180, p.Position.Map == 100 && _adventureNavigation is not null &&
            AdventureNavigation.TryQuantize(CombatTestNpcPosition.X, CombatTestNpcPosition.Z, out var npc) &&
            AdventureNavigation.Distance(AdventureNavigation.Project(p.Position), CombatTestNpcPosition) <= AdventureNavigation.InteractionRadius &&
            _adventureNavigation.ContainsSegment(p.Position, npc), _combatTest?.Enabled == true);
    private void HandleCombatTest(Peer peer, Packet packet, string requestId)
    {
        if (packet.Opcode == CombatTestSkillRangeOp.Query) { HandleCombatTestSkillRange(peer, packet, requestId); return; }
        if (packet.Opcode == CombatTestSkillSyncOp.Query) { HandleCombatTestSkillSync(peer, packet, requestId); return; }
        var caller = CombatTestCallerFor(peer);
        if (_combatTest is null || !_combatTest.Enabled || caller is null || CombatTestAuthority(caller, false) is not null)
        { Result(peer, packet.Opcode, requestId, false, _combatTest?.Enabled == true ? "combat_test_owner_required" : "combat_test_disabled"); return; }
        int page = 0; CombatTestResult result; CombatTestWorldSyncRequest? worldRequest = null;
        CombatTestState? queriedState = null;
        string previous = _combatTestMovementSession;
        try
        {
            if (packet.Opcode == CombatTestOp.StateRequest)
            {
                var stateRequest = Read<CombatTestStateRequest>(packet);
                page = stateRequest.SkillPage; worldRequest = stateRequest.WorldSync;
                // A read-only directory still uses the full NPC authority gate.
                // Bind only this dispatch to the server-owned movement session;
                // the enclosing finally restores the prior request context.
                if (stateRequest.EquipmentDirectory is not null)
                    _combatTestMovementSession = _adventureMovement?.State(caller.CharacterId, caller.PeerId)?.Session ?? "";
                bool detached = CombatTestSkillsDetached(peer, caller);
                queriedState = page >= 0 ? _combatTest.ViewEquipmentDirectory(caller, page, detached, stateRequest.EquipmentDirectory) : null;
                bool validWorld = worldRequest is null || CombatTestWorldSyncCodec.ValidRequest(worldRequest) && detached;
                bool validPage = queriedState is not null;
                result = new(validWorld && validPage, AllBusinessSaved,
                    !validWorld ? "combat_test_world_sync_request_invalid" : validPage ? "" : "combat_test_page_invalid");
            }
            else if (packet.Opcode == CombatTestOp.Open)
            {
                var open = Read<CombatTestOpenRequest>(packet); _combatTestMovementSession = open.MovementSession;
                result = open.NpcKey == CombatTestContract.NpcKey ? _combatTest.Open(caller) : new(false, AllBusinessSaved, "combat_test_npc_invalid");
            }
            else
            {
                var action = Read<CombatTestActionRequest>(packet); _combatTestMovementSession = action.MovementSession;
                int beforeMap=_store.State.AdventurePlayers[caller.CharacterId].Position.Map;
                long beforeRevision=_store.State.AdventurePlayers[caller.CharacterId].Revision;
                _combatTestReturning=action.Action=="travel-return";
                try { result = _combatTest.Command(caller, action); } finally { _combatTestReturning=false; }
                if(result.Accepted&&!result.WasReplay)CombatTestCommitted(peer,caller.CharacterId,beforeMap,beforeRevision);
                if (ObserveUnpublishedRecovery()) return;
                if (result.Accepted && !result.WasReplay)
                {
                    // New menu after successful independent choice, preserving
                    // the five-button workflow without reusing a stale token.
                    if (_store.State.AdventurePlayers[caller.CharacterId].Position.Map == 100 && CombatTestContact(caller) is null)
                        _combatTest.Open(caller);
                }
            }
            if (ObserveUnpublishedRecovery()) return;
            if (CombatTestAuthority(caller, false) is not null) return;
            // Bind every fresh query/menu/replay, not only a new mutation. The
            // shared writer must capture this exact ticket per outbound frame.
            if (peer.TokenHash is null || !_tickets.TryGetValue(peer.TokenHash, out var ticket) || ticket.Revoked || ticket.Expires <= Now) return;
            peer.AuthorizeQuest283Publication(ticket);
            if (result.Saved && AllBusinessSaved) PublishCombatTestSkillChanges(peer, caller);
            SendCombatTestWorldReply(peer, caller, new CombatTestReply { RequestId = requestId, RequestOpcode = packet.Opcode,
                Accepted = result.Accepted, Saved = result.Saved && AllBusinessSaved, WasReplay = result.WasReplay, Code = result.Code,
                SkillsDetached = CombatTestSkillsDetached(peer, caller),
                State = packet.Opcode == CombatTestOp.StateRequest ? queriedState : _combatTest.View(caller, page, CombatTestSkillsDetached(peer, caller)) }, worldRequest);
            if (packet.Opcode == CombatTestOp.Command && result.Accepted && !result.WasReplay)
            {
                var capture = peer.Capture; peer.Capture = null;
                try { State(peer, ""); PublishAdventureWorlds(); }
                finally { peer.Capture = capture; }
            }
        }
        finally { _combatTestMovementSession = previous; }
    }
    private bool ReplayCombatTest(Peer peer, Packet packet, string requestId, Cached cached)
    {
        if (!CombatTestOpcode(packet.Opcode)) return false;
        // Even cached refusals re-authorize; never enqueue a cached skill frame.
        if (packet.Opcode == CombatTestSkillRangeOp.Query) { HandleCombatTestSkillRange(peer, packet, requestId); return true; }
        if (packet.Opcode == CombatTestSkillSyncOp.Query) { HandleCombatTestSkillSync(peer, packet, requestId); return true; }
        var old=cached.Frames.Where(f=>BinaryPrimitives.ReadUInt16LittleEndian(f.AsSpan(2))==CombatTestOp.Reply)
            .Select(f=>WireJson.Decode<CombatTestReply>(f.AsSpan(4))).SingleOrDefault();
        if(old is null){HandleCombatTest(peer,packet,requestId);return true;}
        var caller=CombatTestCallerFor(peer);
        if(_combatTest is null||caller is null||CombatTestAuthority(caller,false) is not null)
        {Result(peer,packet.Opcode,requestId,false,"combat_test_owner_required");return true;}
        if(old.Accepted&&packet.Opcode is CombatTestOp.Command or CombatTestOp.StateRequest)
        {HandleCombatTest(peer,packet,requestId);return true;}
        var state=_combatTest.View(caller,0,CombatTestSkillsDetached(peer,caller));bool accepted=false;string code=old.Code;
        if(old.Accepted&&packet.Opcode==CombatTestOp.Open)
        {
            var request=Read<CombatTestOpenRequest>(packet);
            accepted=state is not null&&state.MenuToken.Length>0&&state.MenuToken==old.State?.MenuToken&&
                request.NpcKey==CombatTestContract.NpcKey&&request.MovementSession==_adventureMovement?.State(caller.CharacterId,caller.PeerId)?.Session;
            code=accepted?"":"combat_test_menu_stale";
        }
        if(peer.TokenHash is null||!_tickets.TryGetValue(peer.TokenHash,out var ticket)||ticket.Revoked||ticket.Expires<=Now)return true;
        peer.AuthorizeQuest283Publication(ticket);
        SendCombatTestWorldReply(peer,caller,new CombatTestReply{RequestId=requestId,RequestOpcode=packet.Opcode,Accepted=accepted,
            Saved=AllBusinessSaved,WasReplay=true,Code=code,SkillsDetached=CombatTestSkillsDetached(peer,caller),State=state});return true;
    }
}
