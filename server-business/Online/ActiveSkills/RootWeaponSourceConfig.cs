// Historical source digests below are legacy compatibility/provenance IDs, not verified hashes of current file bytes.
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Reads configured source bytes and level curves. This is not cast admission.
internal static class RootWeaponSourceConfig
{
    // Compatibility constants for existing source fixtures; manifest fields are historical provenance metadata.
    internal const string FunctionsHash="1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818";
    internal const string StickHash="60cc4786f6b997cce5efda6b117102cde738b43f499105f0d3e0f9e046cfa7ae";
    internal const string SpearHash="fcaa63b18838132c6bc3f366ad2e344725455de4a0cf0fd0d413a7306f679aac";
    private static readonly string[] Categories=["SKILL_LEVEL_BASE_ATTRIB","SKILL_LEVEL_COST_ATTRIB","SKILL_LEVEL_MISSLE_ATTRIB","SKILL_MAGIC_DAMAGE_ATTRIB","SKILL_MAGIC_STATE_ATTRIB","SKILL_MAGIC_IMME_ATTRIB"];
    private static readonly Lazy<Manifest> Sources = new(LoadManifest);

    internal static TumoSourceConfiguration Read(int sourceId,int level,ReadOnlySpan<byte> functions,ReadOnlySpan<byte> script)
    {
        var source=PrepareOriginal(sourceId,level,functions,script);
        var records=OriginalManaBatch.ReadLevel(source.Helper,source.Script,level,source.MaximumLevel)
            .Select(row=>new TumoSourceRecord(row.Category,row.Index,row.Value)).ToList();
        int? cost=OriginalManaBatch.ReadManaPointCost(records.Where(r=>r.Category==Categories[1]).Select(r=>r.Value),0,1000000,"root_weapon_source_cost_shape");
        // Missing cost remains unknown, never silently free. Existing combat owners
        // still validate their supported level, exact rules and resource contract.
        return new(sourceId,level,records.AsReadOnly(),cost);
    }
    // Nonexecuting source reader for the existing116/722 private L1 consumers.
    // The legacy Read API above retains its VM behavior and is not used here.
    // Provenance preparation is shared; literal syntax adds a fail-closed fence.
    internal static TumoSourceConfiguration ReadOriginalLiteral(int sourceId,int level,
        ReadOnlySpan<byte> functions,ReadOnlySpan<byte> script)
    {
        var source=PrepareOriginal(sourceId,level,functions,script);
        var records=SourceSkillLiteralReader.ReadLevel(source.Helper,source.Script,level,source.MaximumLevel)
            .Select(row=>new TumoSourceRecord(row.Category,row.Index,row.Value)).ToList();
        int? cost=OriginalManaBatch.ReadManaPointCost(records.Where(r=>r.Category==Categories[1]).Select(r=>r.Value),0,1000000,"root_weapon_source_cost_shape");
        return new(sourceId,level,records.AsReadOnly(),cost);
    }
    private static (byte[] Helper,byte[] Script,int MaximumLevel) PrepareOriginal(
        int sourceId,int level,ReadOnlySpan<byte> functions,ReadOnlySpan<byte> script)
    {
        var definition=SourceSkillConfiguration.Current.Require(sourceId);
        if(!definition.MaxLevel.HasValue||level<1||level>definition.MaxLevel.Value)
            throw new NotSupportedException("root_weapon_source_level_domain");
        var manifest=Sources.Value;
        var source=manifest.Scripts.SingleOrDefault(s=>s.SourceSkillId==sourceId)
            ??throw new NotSupportedException("root_weapon_source_not_deployed");
        if(source.SourcePath!=definition.LevelScript)
            throw new InvalidDataException("root_weapon_source_catalog_path");
        byte[] helper=RequireOriginal(functions,65536),bytes=RequireOriginal(script,262144);
        return (helper,bytes,definition.MaxLevel.Value);
    }
    private static byte[] RequireOriginal(ReadOnlySpan<byte> bytes,int maximum)
    {
        SourceAssetBytes.Require(bytes, maximum, "root_weapon_configuration_source_identity");
        return SourceAssetBytes.WithoutBom(bytes).ToArray();
    }
    private static Manifest LoadManifest()
    {
        string path=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources","root-weapons","source-manifest.json");
        using var stream=File.OpenRead(path);
        if(stream.Length is <1 or >1048576)throw new InvalidDataException("root_weapon_source_manifest_budget");
        var options=new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=8};
        using var reader=new StreamReader(stream, new System.Text.UTF8Encoding(false,true), detectEncodingFromByteOrderMarks:true);
        var manifest=JsonSerializer.Deserialize<Manifest>(reader.ReadToEnd(),options)
            ??throw new InvalidDataException("root_weapon_source_manifest_null");
        if(manifest.SchemaVersion!=1||manifest.Authority!="source-bytes-only-not-execution-admission"||
            !ValidIdentity(manifest.Helper,65536)||manifest.Scripts is not {Length:>0 and <=10000})
            throw new InvalidDataException("root_weapon_source_manifest_schema");
        var ids=new HashSet<int>();
        foreach(var source in manifest.Scripts)
            if(source is null||source.SourceSkillId<=0||!ids.Add(source.SourceSkillId)||
                string.IsNullOrWhiteSpace(source.SourcePath)||!ValidIdentity(source,262144))
                throw new InvalidDataException("root_weapon_source_manifest_entry");
        return manifest;
    }
    private static bool ValidIdentity(SourceIdentity? source,int maximum)=>source is not null&&
        source.Bytes>0&&source.Bytes<=maximum&&source.Sha256 is {Length:64}&&source.Sha256.All(char.IsAsciiHexDigit);
    private class SourceIdentity
    {
        public SourceIdentity() {}
        public int Bytes {get;set;}
        public string Sha256 {get;set;}="";
    }
    private sealed class ScriptIdentity:SourceIdentity
    {
        public ScriptIdentity() {}
        public int SourceSkillId {get;set;}
        public string SourcePath {get;set;}="";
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
