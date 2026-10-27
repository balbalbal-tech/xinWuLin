// Historical source digests below are legacy compatibility/provenance IDs, not verified hashes of current file bytes.
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed record TumoSourceRecord(string Category, int Index, string Value);
internal sealed record TumoSourceConfiguration(int SkillId, int Level,
    IReadOnlyList<TumoSourceRecord> Records, int? ManaPointCost);

// Legacy source-only APIs. Group membership and byte identities are data;
// no group grants damage, state, inventory, world, RNG or cast admission.
internal static class TumoSourceConfig
{
    internal const int RootSkill=2359, FirstSubSkill=2363, StateSubSkill=2362;
    internal const int MobilePresentationSkill=1038;
    private static readonly Lazy<Manifest> Sources=new(LoadManifest);
    internal static TumoSourceConfiguration Read(int skillId,int level,ReadOnlySpan<byte> originalFunctions,ReadOnlySpan<byte> originalScript)
        =>ReadGroup("tumo",skillId,level,originalFunctions,originalScript);
    internal static TumoSourceConfiguration ReadWubu(int skillId,int level,ReadOnlySpan<byte> originalFunctions,ReadOnlySpan<byte> originalScript)
        =>ReadGroup("wubu",skillId,level,originalFunctions,originalScript);
    internal static TumoSourceConfiguration ReadZhanmo(int skillId,int level,ReadOnlySpan<byte> originalFunctions,ReadOnlySpan<byte> originalScript)
        =>ReadGroup("zhanmo",skillId,level,originalFunctions,originalScript);
    internal static TumoSourceConfiguration ReadRanmu(int skillId,int level,ReadOnlySpan<byte> originalFunctions,ReadOnlySpan<byte> originalScript)
        =>ReadGroup("ranmu",skillId,level,originalFunctions,originalScript);
    internal static TumoSourceConfiguration ReadFengmo(int skillId,int level,ReadOnlySpan<byte> originalFunctions,ReadOnlySpan<byte> originalScript)
        =>ReadGroup("fengmo",skillId,level,originalFunctions,originalScript);
    internal static TumoSourceConfiguration ReadWuchang(int skillId,int level,ReadOnlySpan<byte> originalFunctions,ReadOnlySpan<byte> originalScript)
        =>ReadGroup("wuchang",skillId,level,originalFunctions,originalScript);
    internal static TumoSourceConfiguration ReadDamo(int skillId,int level,ReadOnlySpan<byte> originalFunctions,ReadOnlySpan<byte> originalScript)
        =>ReadGroup("damo",skillId,level,originalFunctions,originalScript);
    internal static TumoSourceConfiguration ReadDacheng(int skillId,int level,ReadOnlySpan<byte> originalFunctions,ReadOnlySpan<byte> originalScript)
        =>ReadGroup("dacheng",skillId,level,originalFunctions,originalScript);

    private static TumoSourceConfiguration ReadGroup(string group,int skillId,int level,ReadOnlySpan<byte> functions,ReadOnlySpan<byte> script)
    {
        var source=PrepareGroup(group,skillId,level,functions,script);
        var records=OriginalManaBatch.ReadLevel(source.Helper,source.Script,level,source.MaximumLevel,source.CategoryQueryBudgets)
            .Select(row=>new TumoSourceRecord(row.Category,row.Index,row.Value)).ToList();
        int? cost=OriginalManaBatch.ReadManaPointCost(records.Where(r=>r.Category=="SKILL_LEVEL_COST_ATTRIB").Select(r=>r.Value),0,int.MaxValue,"tumo_configuration_cost_shape");
        // Preserve the original null/zero/int32 cost domain. This is not a price
        // token and does not relax the existing execution owner's resource gates.
        return new(skillId,level,records.AsReadOnly(),cost);
    }
    // Static original-only path. The legacy VM APIs above are unchanged.
    internal static TumoSourceConfiguration ReadOriginalLiteral(string group,int skillId,int level,
        ReadOnlySpan<byte> functions,ReadOnlySpan<byte> script)
    {
        var source=PrepareGroup(group,skillId,level,functions,script);
        var records=SourceSkillLiteralReader.ReadLevel(source.Helper,source.Script,level,source.MaximumLevel)
            .Select(row=>new TumoSourceRecord(row.Category,row.Index,row.Value)).ToList();
        string[] categories=["SKILL_LEVEL_BASE_ATTRIB","SKILL_LEVEL_COST_ATTRIB","SKILL_LEVEL_MISSLE_ATTRIB",
            "SKILL_MAGIC_DAMAGE_ATTRIB","SKILL_MAGIC_STATE_ATTRIB","SKILL_MAGIC_IMME_ATTRIB"];
        // The original query budget includes the terminating -1 sentinel. The
        // literal reader emits dense ordinal records, so N records need N+1 queries.
        for(int category=0;category<categories.Length;category++)
            if(records.Count(row=>row.Category==categories[category])>=source.CategoryQueryBudgets[category])
                throw new InvalidDataException("mana_source_unterminated");
        int? cost=OriginalManaBatch.ReadManaPointCost(records.Where(r=>r.Category=="SKILL_LEVEL_COST_ATTRIB").Select(r=>r.Value),0,int.MaxValue,"tumo_configuration_cost_shape");
        return new(skillId,level,records.AsReadOnly(),cost);
    }
    // Static provenance preparation only; never enters OriginalManaBatch.Reader.
    // Keep manifest/group/level/catalog checks shared; source byte hashes are provenance only.
    internal static (byte[] Helper,byte[] Script,int MaximumLevel,int[] CategoryQueryBudgets) PrepareDachengOriginal(
        int skillId,int level,ReadOnlySpan<byte> functions,ReadOnlySpan<byte> script)
        =>PrepareGroup("dacheng",skillId,level,functions,script);
    private static (byte[] Helper,byte[] Script,int MaximumLevel,int[] CategoryQueryBudgets) PrepareGroup(
        string group,int skillId,int level,ReadOnlySpan<byte> functions,ReadOnlySpan<byte> script)
    {
        var manifest=Sources.Value;
        var source=manifest.Scripts.SingleOrDefault(s=>s.Group==group&&s.SourceSkillId==skillId)
            ??throw new NotSupportedException(group+"_configuration_skill_domain");
        if(level!=source.Level)throw new NotSupportedException(group+"_configuration_level_domain");
        var definition=SourceSkillConfiguration.Current.Require(skillId);
        if(source.SourcePath!=definition.LevelScript||!definition.MaxLevel.HasValue||level>definition.MaxLevel.Value)
            throw new InvalidDataException("tumo_configuration_catalog_domain");
        byte[] helper=RequireOriginal(functions,65536),bytes=RequireOriginal(script,262144);
        return (helper,bytes,definition.MaxLevel.Value,source.CategoryQueryBudgets.ToArray());
    }
    private static byte[] RequireOriginal(ReadOnlySpan<byte> bytes,int maximum)
    {
        SourceAssetBytes.Require(bytes, maximum, "tumo_configuration_source_identity");
        return SourceAssetBytes.WithoutBom(bytes).ToArray();
    }
    private static Manifest LoadManifest()
    {
        string path=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources","tumo","source-manifest.json");
        using var stream=File.OpenRead(path);
        if(stream.Length is <1 or >1048576)throw new InvalidDataException("tumo_configuration_manifest_budget");
        var options=new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=8};
        using var reader=new StreamReader(stream, new System.Text.UTF8Encoding(false,true), detectEncodingFromByteOrderMarks:true);
        var manifest=JsonSerializer.Deserialize<Manifest>(reader.ReadToEnd(),options)
            ??throw new InvalidDataException("tumo_configuration_manifest_null");
        if(manifest.SchemaVersion!=1||manifest.Authority!="legacy-source-reading-not-execution-admission"||
            !ValidIdentity(manifest.Helper,65536)||manifest.Scripts is not {Length:>0 and <=10000})
            throw new InvalidDataException("tumo_configuration_manifest_schema");
        var keys=new HashSet<(string,int)>();
        foreach(var source in manifest.Scripts)
            if(source is null||string.IsNullOrWhiteSpace(source.Group)||source.SourceSkillId<=0||
                !keys.Add((source.Group,source.SourceSkillId))||string.IsNullOrWhiteSpace(source.SourcePath)||
                source.Level is <1 or >1000||!ValidIdentity(source,262144)||source.CategoryQueryBudgets is not {Length:6}||
                source.CategoryQueryBudgets.Any(n=>n is <1 or >64)||source.CategoryQueryBudgets.Sum()>384)
                throw new InvalidDataException("tumo_configuration_manifest_entry");
        return manifest;
    }
    private static bool ValidIdentity(SourceIdentity? identity,int maximum)=>identity is not null&&
        identity.Bytes>0&&identity.Bytes<=maximum&&identity.Sha256 is {Length:64}&&identity.Sha256.All(char.IsAsciiHexDigit);
    private class SourceIdentity
    {
        public SourceIdentity() {}
        public int Bytes {get;set;}
        public string Sha256 {get;set;}="";
    }
    private sealed class ScriptIdentity:SourceIdentity
    {
        public ScriptIdentity() {}
        public string Group {get;set;}="";
        public int SourceSkillId {get;set;}
        public string SourcePath {get;set;}="";
        public int Level {get;set;}
        public int[] CategoryQueryBudgets {get;set;}=[];
    }
    private sealed class Manifest
    {
        public Manifest() {}
        public int SchemaVersion {get;set;}
        public string Authority {get;set;}="";
        public SourceIdentity Helper {get;set;}=new();
        public ScriptIdentity[] Scripts {get;set;}=[];
    }
}
