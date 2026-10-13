using System.Buffers.Binary;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.CombatTest;

// NEW per-peer authenticated selection stream. Map/session and test/world revision
// intentionally do not appear in this identity. Only canonical saved bytes enter it.
internal sealed record CombatTestSkillStream(string Account, string TokenHash, long SelectionEpoch,
    uint CharacterId, int Generation, string Session, long Revision, byte[] Data, string Hash)
{
    internal static CombatTestSkillStream Create(string account, string tokenHash, long selectionEpoch,
        uint id, int generation, byte[] data) => new(account, tokenHash, selectionEpoch, id, generation,
            Guid.NewGuid().ToString("N"), 1, data, CombatTestSkillSyncCodec.Hash(data));
    internal CombatTestSkillStream Advance(byte[] data) => Data.AsSpan().SequenceEqual(data) ? this :
        this with { Revision = checked(Revision + 1), Data = data, Hash = CombatTestSkillSyncCodec.Hash(data) };
    internal CombatTestSkillSyncReply Reply(string requestId, CombatTestSkillStream? previous = null,
        bool unchanged = false)
    {
        byte[] data = Data; string mode = "snapshot"; long baseRevision = 0; string baseHash = "";
        if (unchanged) { data = []; mode = "unchanged"; baseRevision = Revision; baseHash = Hash; }
        else if (previous is not null && previous.Session == Session && previous.Revision + 1 == Revision &&
            DeltaCount(previous.Data, Data) <= CombatTestSkillSyncCodec.MaximumCount)
        {
            data = CombatTestSkillSyncCodec.Diff(previous.Data, Data); mode = "delta";
            baseRevision = previous.Revision; baseHash = previous.Hash;
        }
        return new() { RequestId = requestId, RequestOpcode = CombatTestSkillSyncOp.Query,
            Accepted = true, Saved = true, CharacterId = CharacterId, Generation = Generation,
            SkillSession = Session, Revision = Revision, BaseRevision = baseRevision, BaseHash = baseHash,
            CatalogSha256 = CombatTestCatalog.Sha256, ContentSha256 = Hash,
            Count = Data.Length / CombatTestSkillSyncCodec.RecordSize, Mode = mode, Data = data };
    }
    private static int DeltaCount(byte[] before, byte[] after)
    {
        int a = 0, b = 0, count = 0, size = CombatTestSkillSyncCodec.RecordSize;
        while (a < before.Length || b < after.Length)
        {
            int oldId = a < before.Length ? BinaryPrimitives.ReadInt32LittleEndian(before.AsSpan(a)) : int.MaxValue;
            int newId = b < after.Length ? BinaryPrimitives.ReadInt32LittleEndian(after.AsSpan(b)) : int.MaxValue;
            if (a < before.Length && b < after.Length && oldId == newId)
            { if (!before.AsSpan(a,size).SequenceEqual(after.AsSpan(b,size))) count++; a += size; b += size; }
            else if (b >= after.Length || a < before.Length && oldId < newId) { count++; a += size; }
            else { count++; b += size; }
        }
        return count;
    }
}
