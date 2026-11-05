using Jianxia2.BusinessScripts;
using Jianxia2.MobileWorldProtocol;
using LegacyPacket = Jianxia2.Shared.Packet;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // This reuses the existing complete saved learning actor and player lease.
    // No native Lua invocation, new learning, actor writes or persistence schema.
    private bool MobileGsLifeSkillJournalEnabled => MobileMetricEnabled && !SingleMapPlayerEnabled && !SourceWorldEnabled;
    private bool HandleMobileGsLifeSkillJournal(Peer peer, LegacyPacket packet)
    {
        ulong sequence = 0; uint character = 0;
        try
        {
            if (!Monitor.IsEntered(_gate)) throw new InvalidOperationException("gs_life_gate_required");
            var request = MobileWorldCodec.DecodeGsLifeSkillJournalRequest(new(packet.Opcode, packet.Payload));
            sequence = request.Sequence; character = request.CharacterId;
            if (sequence <= peer.MobileNpcRpcSequence) throw new ProtocolException("gs_life_rpc_replay");
            peer.MobileNpcRpcSequence = sequence;
            if (!MobileGsLifeSkillJournalEnabled || peer.MobileWorld is not { Ready: true, PlayerConnection: {} lease })
            { peer.Close(MobileCloseReason.ScopeExpired); return true; }
            if (lease.Character != character || !ReferenceEquals(ValidateMobilePlayerSender(lease), peer))
                throw new InvalidOperationException("gs_life_foreign_player");
            if (!AllBusinessSaved) throw new InvalidOperationException("gs_life_authority_unpublished");
            var token = new ActorToken(lease.Character, checked((int)lease.CharacterGeneration));
            var before = _npc.ActorSnapshot(token);
            var rows = ReadGsLifeSkillJournalRows(before, lease);
            var after = _npc.ActorSnapshot(token);
            var afterRows = ReadGsLifeSkillJournalRows(after, lease);
            if (after.Revision != before.Revision || !rows.SequenceEqual(afterRows) ||
                !ReferenceEquals(ValidateMobilePlayerSender(lease), peer) || !AllBusinessSaved)
                throw new InvalidOperationException("gs_life_authority_changed");
            SendMobile(peer, MobileWorldCodec.EncodeGsLifeSkillJournalReply(new(character, before.Generation,
                before.Revision, sequence, 0, rows)));
        }
        catch (ProtocolException) { peer.Close(MobileCloseReason.ProtocolInvalid); }
        catch (Exception error) when (error is InvalidOperationException or NotSupportedException or OverflowException)
        {
            if (!_unpublishedRecoveryRequired && !peer.IsClosing && sequence != 0 && character != 0)
                SendMobile(peer, MobileWorldCodec.EncodeGsLifeSkillJournalReply(new(character, 0, 0,
                    sequence, MobileGsLifeSkillJournalContract.Unavailable, Array.Empty<MobileGsLifeSkillRecord>())));
        }
        return true;
    }
    private static MobileGsLifeSkillRecord[] ReadGsLifeSkillJournalRows(LearningActor actor, MobilePlayerSenderLease lease)
    {
        if (actor.Id != lease.Character || actor.Generation != lease.CharacterGeneration || actor.Revision < 1 || actor.Skills is null)
            throw new InvalidOperationException("gs_life_authority_identity");
        // Only the source-backed Li Fengshou producer is known in this Mobile
        // domain. Unknown records reject the whole view, never become an empty
        // learned list or a fabricated family/recipe/proficiency record.
        if (actor.Skills.Count > 1) throw new NotSupportedException("gs_life_skill_domain");
        var rows = actor.Skills.Select(entry => entry.Value is {} s && entry.Key == s.Id
            ? new MobileGsLifeSkillRecord(s.Id, s.Level, s.Maximum)
            : throw new InvalidOperationException("gs_life_skill_identity")).ToArray();
        if (rows.Any(row => !MobileGsLifeSkillJournalContract.Known(row))) throw new NotSupportedException("gs_life_skill_domain");
        return rows;
    }
}
