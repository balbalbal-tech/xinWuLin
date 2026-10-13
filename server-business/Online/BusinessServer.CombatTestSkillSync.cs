using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private bool CombatTestSkillsDetached(Peer peer, CombatTestCaller caller)
    {
        var stream = peer.SkillSync;
        if (stream is null) return false;
        if (stream.Account == caller.Account && stream.TokenHash == peer.TokenHash &&
            stream.SelectionEpoch == peer.WholeSelectionEpoch && stream.CharacterId == caller.CharacterId && stream.Generation == caller.Generation)
            return true;
        peer.SkillSync = null; return false;
    }
    private bool AuthorizeCombatTestSkillPublication(Peer peer, CombatTestCaller caller)
    {
        if (_combatTest?.Enabled != true || !_combatTest.IsSaved || !AllBusinessSaved ||
            ObserveUnpublishedRecovery() || CombatTestAuthority(caller, false) is not null ||
            peer.TokenHash is null || !_tickets.TryGetValue(peer.TokenHash, out var ticket) ||
            ticket.Account != caller.Account || ticket.Revoked || ticket.Expires <= Now) return false;
        peer.AuthorizeQuest283Publication(ticket); return true;
    }
    private static bool ValidCombatTestSkillRequest(CombatTestSkillSyncRequest q) => q.Version == 1 &&
        CombatTestSkillSyncCodec.IsHash(q.CatalogSha256) &&
        (q.KnownSession == "" && q.KnownRevision == 0 && q.KnownHash == "" ||
         CombatTestSkillSyncCodec.IsSession(q.KnownSession) && q.KnownRevision >= 1 && CombatTestSkillSyncCodec.IsHash(q.KnownHash));
    private void SendCombatTestSkillFailure(Peer peer, string requestId, string code) =>
        Send(peer, CombatTestSkillSyncOp.Reply, new CombatTestSkillSyncReply {
            RequestId = requestId.Length is >= 1 and <= 64 && requestId.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-' or '.') ? requestId : "",
            RequestOpcode = CombatTestSkillSyncOp.Query,
            Accepted = false, Saved = AllBusinessSaved,
            Code = code.Length is >= 1 and <= 96 && code.All(c => char.IsAsciiLetterOrDigit(c) || c == '_') ? code : "combat_test_skill_request_invalid" });
    private static void CheckCombatTestSkillEnvelope(CombatTestSkillSyncReply reply)
    {
        // Check the actual JSON overhead independently of bounded Base64 contents.
        if (WireJson.Encode(reply with { Data = [] }).Length > 2048 ||
            reply.Data.Length > CombatTestSkillSyncCodec.MaximumCount * CombatTestSkillSyncCodec.RecordSize)
            throw new InvalidDataException("combat_test_skill_envelope_capacity");
    }
    private void HandleCombatTestSkillSync(Peer peer, Packet packet, string requestId)
    {
        var request = Read<CombatTestSkillSyncRequest>(packet);
        if (!ValidCombatTestSkillRequest(request)) { SendCombatTestSkillFailure(peer, requestId, "combat_test_skill_request_invalid"); return; }
        if (request.CatalogSha256 != CombatTestCatalog.Sha256) { SendCombatTestSkillFailure(peer, requestId, "combat_test_skill_catalog_mismatch"); return; }
        var caller = CombatTestCallerFor(peer);
        if (_combatTest?.Enabled != true || caller is null || CombatTestAuthority(caller, false) is not null)
        { SendCombatTestSkillFailure(peer, requestId, _combatTest?.Enabled == true ? "combat_test_owner_required" : "combat_test_disabled"); return; }
        if (!AuthorizeCombatTestSkillPublication(peer, caller)) { SendCombatTestSkillFailure(peer, requestId, "combat_test_save_pending"); return; }
        CombatTestSkillStream? before = CombatTestSkillsDetached(peer, caller) ? peer.SkillSync : null;
        if (before is null && _peers.Values.Count(p => p.SkillSync is not null) >= CombatTestService.MaximumPlayers)
        { SendCombatTestSkillFailure(peer, requestId, "combat_test_skill_capacity"); return; }
        var skills = _combatTest.ViewSkills(caller);
        if (skills is null) { SendCombatTestSkillFailure(peer, requestId, "combat_test_save_pending"); return; }
        byte[] data = CombatTestSkillSyncCodec.Encode(skills);
        var current = before?.Advance(data) ?? CombatTestSkillStream.Create(caller.Account, peer.TokenHash!, peer.WholeSelectionEpoch,
            caller.CharacterId, caller.Generation, data);
        bool matchesCurrent = request.KnownSession == current.Session && request.KnownRevision == current.Revision && request.KnownHash == current.Hash;
        bool matchesBefore = before is not null && request.KnownSession == before.Session && request.KnownRevision == before.Revision && request.KnownHash == before.Hash;
        var reply = current.Reply(requestId, matchesBefore ? before : null, matchesCurrent);
        CheckCombatTestSkillEnvelope(reply);
        // Recheck after projection; no staged save, stale ticket or owner may negotiate.
        if (!AuthorizeCombatTestSkillPublication(peer, caller)) return;
        Send(peer, CombatTestSkillSyncOp.Reply, reply);
        peer.SkillSync = current;
    }
    private void PublishCombatTestSkillChanges(Peer peer, CombatTestCaller caller)
    {
        if (!CombatTestSkillsDetached(peer, caller) || !AuthorizeCombatTestSkillPublication(peer, caller)) return;
        var before = peer.SkillSync!;
        var skills = _combatTest!.ViewSkills(caller); if (skills is null) return;
        var current = before.Advance(CombatTestSkillSyncCodec.Encode(skills));
        if (ReferenceEquals(before, current)) return;
        var reply = current.Reply("", before); CheckCombatTestSkillEnvelope(reply);
        if (!AuthorizeCombatTestSkillPublication(peer, caller)) return;
        // Push frames must never enter an unrelated command's replay capture.
        var capture = peer.Capture; peer.Capture = null;
        try { Send(peer, CombatTestSkillSyncOp.Changed, reply); peer.SkillSync = current; }
        finally { peer.Capture = capture; }
    }
}
