namespace Jianxia2.MobileWorldProtocol;

// NEW read-only GS authority contract. Never encodes GS Level/Maximum into
// original mobile 603 Experience/Grade. The server advertises version 1 in
// authentication; a client without that advertisement continues using 603.
public static class MobileGsLifeSkillJournalContract
{
    public const int Version = 1;
    public const ushort Request = 2985, Reply = 2986;
    public const int Unavailable = 1;
    public static bool Known(MobileGsLifeSkillRecord row) => row is
        { SkillId: 3, Level: >= 1 and <= 99, Maximum: 79 or 99 } && row.Level <= row.Maximum;
}
public sealed record MobileGsLifeSkillRecord(int SkillId, int Level, int Maximum);
public sealed record MobileGsLifeSkillRequest(uint CharacterId, ulong Sequence);
public sealed record MobileGsLifeSkillReply(uint CharacterId, int Generation, long ActorRevision,
    ulong Sequence, int Error, IReadOnlyList<MobileGsLifeSkillRecord> Records);

public static partial class MobileWorldCodec
{
    public static Packet EncodeGsLifeSkillJournalRequest(MobileGsLifeSkillRequest value) =>
        Encode(MobileGsLifeSkillJournalContract.Request, w =>
        {
            if (value.CharacterId == 0 || value.Sequence == 0) throw new ProtocolException("gs_life_request_identity");
            w.I32(1); w.U32(value.CharacterId); w.U64(value.Sequence);
        }, null);
    public static MobileGsLifeSkillRequest DecodeGsLifeSkillJournalRequest(Packet packet) =>
        Decode(packet, MobileGsLifeSkillJournalContract.Request, r =>
        {
            if (r.I32() != 1) throw new ProtocolException("gs_life_request_version");
            var value = new MobileGsLifeSkillRequest(r.U32(), r.U64());
            if (value.CharacterId == 0 || value.Sequence == 0) throw new ProtocolException("gs_life_request_identity");
            return value;
        }, null);
    private static void ValidateGsLifeSkillJournalReply(MobileGsLifeSkillReply value)
    {
        if (value.CharacterId == 0 || value.Sequence == 0 || value.Records is null ||
            value.Error is not (0 or MobileGsLifeSkillJournalContract.Unavailable) ||
            value.Error == 0 && (value.Generation < 1 || value.ActorRevision < 1 ||
                value.Records.Count > 1 || value.Records.Any(r => r is null || !MobileGsLifeSkillJournalContract.Known(r))) ||
            value.Error != 0 && (value.Generation != 0 || value.ActorRevision != 0 || value.Records.Count != 0))
            throw new ProtocolException("gs_life_reply_domain");
    }
    public static Packet EncodeGsLifeSkillJournalReply(MobileGsLifeSkillReply value) =>
        Encode(MobileGsLifeSkillJournalContract.Reply, w =>
        {
            ValidateGsLifeSkillJournalReply(value);
            w.I32(1); w.U32(value.CharacterId); w.I32(value.Generation); w.I64(value.ActorRevision);
            w.U64(value.Sequence); w.I32(value.Error); w.U32((uint)value.Records.Count);
            foreach (var row in value.Records) { w.I32(row.SkillId); w.I32(row.Level); w.I32(row.Maximum); }
        }, null);
    public static MobileGsLifeSkillReply DecodeGsLifeSkillJournalReply(Packet packet) =>
        Decode(packet, MobileGsLifeSkillJournalContract.Reply, r =>
        {
            if (r.I32() != 1) throw new ProtocolException("gs_life_reply_version");
            uint character = r.U32(); int generation = r.I32(); long revision = r.I64();
            ulong sequence = r.U64(); int error = r.I32(); uint count = r.U32();
            if (count > 1) throw new ProtocolException("gs_life_reply_count");
            var rows = new MobileGsLifeSkillRecord[count];
            for (int i = 0; i < rows.Length; i++) rows[i] = new(r.I32(), r.I32(), r.I32());
            var value = new MobileGsLifeSkillReply(character, generation, revision, sequence, error, Array.AsReadOnly(rows));
            ValidateGsLifeSkillJournalReply(value); return value;
        }, null);
}
