using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// NEW independent, owner-bound stream. No static definition grants authority.
public sealed class CombatTestSkillSyncBuffer
{
    public string Owner { get; private set; } = "";
    public string Session { get; private set; } = "";
    public string Hash { get; private set; } = "";
    public long Revision { get; private set; }
    private byte[] _data = [];
    public IReadOnlyList<CombatTestSkillSnapshot>? Skills { get; private set; }
    public bool Ready { get; private set; }
    public void Clear() { Owner = Session = Hash = ""; Revision = 0; _data = []; Skills = null; Ready = false; }
    public void Suspend() => Ready = false;
    public bool Observe(string owner, CombatTestSkillSyncReply reply, out string error)
    {
        error = "skill_sync_invalid";
        if (string.IsNullOrEmpty(owner) || reply.Version != 1 || !reply.Accepted || !reply.Saved || reply.CharacterId == 0 || reply.Generation <= 0 ||
            !Hex(reply.SkillSession,32) || !Hex(reply.ContentSha256,64) || reply.Revision < 1 || reply.Count < 0 || reply.Count > CombatTestSkillSyncCodec.MaximumCount || reply.Data is null) return Fail();
        if (reply.CatalogSha256 != CombatTestStaticSkillCatalog.Sha256) { error = "skill_catalog_version_mismatch"; return Fail(); }
        bool same = owner == Owner && Session == reply.SkillSession;
        try
        {
            byte[] next;
            switch (reply.Mode)
            {
                case "snapshot":
                    if (reply.BaseRevision != 0 || reply.BaseHash != "" || same && reply.Revision < Revision || reply.Data.Length != checked(reply.Count * CombatTestSkillSyncCodec.RecordSize)) return Fail();
                    next = reply.Data.ToArray(); break;
                case "delta":
                    if (!same || Skills is null || reply.BaseRevision != Revision || reply.BaseHash != Hash || reply.Revision != Revision + 1 || reply.Data.Length == 0 || reply.Data.Length > CombatTestSkillSyncCodec.MaximumCount * CombatTestSkillSyncCodec.RecordSize) return Fail();
                    next = CombatTestSkillSyncCodec.Apply(_data, reply.Data); break;
                case "unchanged":
                    if (!same || Skills is null || reply.Revision != Revision || reply.ContentSha256 != Hash || reply.BaseRevision != Revision || reply.BaseHash != Hash || reply.Count != Skills.Count || reply.Data.Length != 0) return Fail();
                    Ready = true; error = ""; return true;
                default: return Fail();
            }
            if (next.Length != checked(reply.Count * CombatTestSkillSyncCodec.RecordSize) || CombatTestSkillSyncCodec.Hash(next) != reply.ContentSha256 || same && reply.Revision == Revision && reply.ContentSha256 != Hash) return Fail();
            var dynamicSkills = CombatTestSkillSyncCodec.Decode(next, reply.Count);
            var joined = new List<CombatTestSkillSnapshot>(reply.Count);
            foreach (var dynamicSkill in dynamicSkills)
            {
                if (!CombatTestStaticSkillCatalog.Definitions.TryGetValue(dynamicSkill.SkillId, out var definition) || dynamicSkill.Level > definition.MaxLevel) return Fail();
                joined.Add(definition with { Level = dynamicSkill.Level, Executable = dynamicSkill.Executable, ExecutionKind = dynamicSkill.ExecutionKind,
                    UnavailableCode = dynamicSkill.UnavailableCode, VisualCoverage = dynamicSkill.VisualCoverage, SourceClientSkillId = dynamicSkill.SourceClientSkillId, CooldownMs = dynamicSkill.CooldownMs });
            }
            _data = next; Owner = owner; Session = reply.SkillSession; Revision = reply.Revision; Hash = reply.ContentSha256; Skills = joined.AsReadOnly(); Ready = true; error = ""; return true;
        }
        catch (Exception e) when (e is System.IO.InvalidDataException or ArgumentException or OverflowException) { return Fail(); }
    }
    private bool Fail() { Ready = false; return false; }
    private static bool Hex(string? value, int size) => value is not null && value.Length == size && value.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
}
