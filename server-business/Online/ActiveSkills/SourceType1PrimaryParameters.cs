using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Parameter proof only. This registry neither admits casts nor dispatches effects.
// Callers must first pass the existing complete source/owner/finite-handler gates.
internal sealed class SourceType1PrimaryParameters
{
    internal const string ResourceName="SourceType1Primary.Parameters";
    private const int MaximumBytes=65536;
    private const string Single="type1-xz-primary-v1",DefenseProof="type1-xz-existing-defense-proof-v1";
    private const string Companion="damage_attack_enemy_def_add,0,0,0,0,0,0,0,0,0,2,0,0,0,100,100";
    private static readonly int[] ExistingSources=[35,36,38,39,41,46];
    private static readonly Lazy<SourceType1PrimaryParameters> Loaded=new(Load);
    internal static SourceType1PrimaryParameters Current=>Loaded.Value;
    private readonly MobileSkillRuntimeConfiguration configuration;
    private readonly IReadOnlyDictionary<(int Source,int Level),Entry> entries;
    private sealed record DamageRecord(int Index,string Value);
    internal sealed record DefenseCompanionParameters(int Z,int PA,int PB,int PC,int PD,int PX);
    private sealed record CompiledParameters(SourceDamageLifeParameters Primary,DefenseCompanionParameters? DefenseCompanion);
    private sealed class Entry
    {
        internal readonly int Source,Level;
        internal readonly MobileSkillRuntimeRow Runtime;
        internal readonly IReadOnlyList<DamageRecord> Expected;
        internal readonly Lazy<CompiledParameters> Parameters;
        internal Entry(int source,int level,MobileSkillRuntimeRow runtime,DamageRecord[] expected,
            MobileSkillRuntimeConfiguration configuration)
        {
            Source=source;Level=level;Runtime=runtime;
            Expected=Array.AsReadOnly(expected.ToArray());
            Parameters=new(()=>Read(this,configuration));
        }
    }
    private SourceType1PrimaryParameters(MobileSkillRuntimeConfiguration configuration,Dictionary<(int,int),Entry> entries)
    {this.configuration=configuration;this.entries=new ReadOnlyDictionary<(int,int),Entry>(entries);}
    internal SourceDamageLifeParameters Require(int source,int level)
    {
        if(!ReferenceEquals(configuration,MobileSkillRuntimeConfiguration.Current))
            throw new InvalidDataException("type1_parameters_configuration_replaced");
        if(!entries.TryGetValue((source,level),out var entry))
            throw new NotSupportedException("type1_parameters_not_configured");
        return entry.Parameters.Value.Primary;
    }
    // Only the existing source41 companion. Reuse the same pinned, lazy read as primary.
    internal DefenseCompanionParameters RequireDefenseCompanion(int source,int level)
    {
        _=Require(source,level);
        return entries[(source,level)].Parameters.Value.DefenseCompanion
            ??throw new NotSupportedException("type1_parameters_no_defense_companion");
    }
    internal static DefenseCompanionParameters CompileDefenseCompanion(TumoSourceRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        // Preserve the closed exact-vector witness; this does not admit other effects.
        if(record.Category!="SKILL_MAGIC_DAMAGE_ATTRIB"||record.Index!=2||record.Value!=Companion)
            throw new InvalidDataException("type1_parameters_unknown_companion");
        var fields=record.Value.Split(',');
        int At(int index)=>int.Parse(fields[index],System.Globalization.CultureInfo.InvariantCulture);
        return new(At(10),At(11),At(12),At(13),At(14),At(15));
    }
    private static SourceType1PrimaryParameters Load()
    {
        using var stream=typeof(SourceType1PrimaryParameters).Assembly.GetManifestResourceStream(ResourceName)
            ??throw new InvalidDataException("type1_parameters_resource_missing");
        using var bytes=new MemoryStream();
        var buffer=new byte[4096];int count;
        while((count=stream.Read(buffer,0,buffer.Length))!=0)
        {if(bytes.Length+count>MaximumBytes)throw new InvalidDataException("type1_parameters_size");bytes.Write(buffer,0,count);}
        return Parse(new UTF8Encoding(false,true).GetString(bytes.ToArray()),MobileSkillRuntimeConfiguration.Current);
    }
    internal static SourceType1PrimaryParameters Parse(string json,MobileSkillRuntimeConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(json);ArgumentNullException.ThrowIfNull(configuration);
        if(Encoding.UTF8.GetByteCount(json) is <1 or >MaximumBytes)throw new InvalidDataException("type1_parameters_size");
        using var doc=JsonDocument.Parse(json,new JsonDocumentOptions{MaxDepth=16});var root=doc.RootElement;
        Fields(root,"schemaVersion","purpose","originalGsCommit","table","helper","entries");
        if(root.GetProperty("schemaVersion").GetInt32()!=1||
            Text(root,"purpose")!="parameters-only-existing-type1-primary-no-execution-authority"||
            Text(root,"originalGsCommit")!=MobileSkillRuntimeConfiguration.OriginalGsCommit||
            !SameSourcePaths(Pin(root.GetProperty("table")),configuration.Table)||!SameSourcePaths(Pin(root.GetProperty("helper")),configuration.Helper))
            throw new InvalidDataException("type1_parameters_header_identity");
        var rows=root.GetProperty("entries");
        if(rows.ValueKind!=JsonValueKind.Array||rows.GetArrayLength()!=ExistingSources.Length)
            throw new InvalidDataException("type1_parameters_entry_count");
        var entries=new Dictionary<(int,int),Entry>();
        foreach(var row in rows.EnumerateArray())
        {
            Fields(row,"sourceSkillId","level","displaySkillId","profileKind","tableLine","tableLineSha256","source","damageRecords");
            int source=row.GetProperty("sourceSkillId").GetInt32(),level=row.GetProperty("level").GetInt32();
            if(level!=1||!ExistingSources.Contains(source)||entries.ContainsKey((source,level)))
                throw new InvalidDataException("type1_parameters_entry_domain");
            string kind=Text(row,"profileKind");
            if(kind!=(source==41?DefenseProof:Single))throw new InvalidDataException("type1_parameters_profile_kind");
            var runtime=configuration.Rows.SingleOrDefault(r=>r.SourceSkillId==source&&r.Level==level)
                ??throw new InvalidDataException("type1_parameters_runtime_entry_missing");
            _=Text(row,"tableLineSha256"); // Preserve the audit field schema, not an execution seal.
            if(row.GetProperty("displaySkillId").GetInt32()!=runtime.DisplaySkillId||
                row.GetProperty("tableLine").GetInt32()!=runtime.TableLine||
                !SameSourcePaths(Pin(row.GetProperty("source")),runtime.Source))
                throw new InvalidDataException("type1_parameters_source_identity");
            var records=row.GetProperty("damageRecords");int expectedCount=kind==DefenseProof?2:1;
            if(records.ValueKind!=JsonValueKind.Array||records.GetArrayLength()!=expectedCount)
                throw new InvalidDataException("type1_parameters_damage_count");
            var expected=new List<DamageRecord>();
            foreach(var record in records.EnumerateArray())
            {
                Fields(record,"index","value");int index=record.GetProperty("index").GetInt32();string value=Text(record,"value");
                if(index!=expected.Count+1||value.Length is <1 or >319)
                    throw new InvalidDataException("type1_parameters_damage_index");
                if(index==1)_=ParseLife(value);
                else if(value!=Companion)throw new InvalidDataException("type1_parameters_unknown_companion");
                expected.Add(new(index,value));
            }
            entries.Add((source,level),new(source,level,runtime,expected.ToArray(),configuration));
        }
        if(!ExistingSources.All(id=>entries.ContainsKey((id,1))))throw new InvalidDataException("type1_parameters_entry_set");
        return new(configuration,entries);
    }
    private static CompiledParameters Read(Entry entry,MobileSkillRuntimeConfiguration configuration)
    {
        // Current configuration is immutable. This cannot silently use a replacement source pin.
        if(!ReferenceEquals(configuration,MobileSkillRuntimeConfiguration.Current)||
            configuration.Rows.SingleOrDefault(r=>r.SourceSkillId==entry.Source&&r.Level==entry.Level)!=entry.Runtime)
            throw new InvalidDataException("type1_parameters_runtime_identity");
        var records=RuntimeSkillCostSource.ReadConfiguredLevel(entry.Source,entry.Level);
        var damage=records.Where(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB").ToArray();
        if(damage.Length!=entry.Expected.Count)throw new InvalidDataException("type1_parameters_actual_damage_count");
        for(int i=0;i<damage.Length;i++)
            if(damage[i].Index!=entry.Expected[i].Index||damage[i].Value!=entry.Expected[i].Value)
                throw new InvalidDataException("type1_parameters_actual_damage_identity");
        // Index1 remains the primary; index2 feeds only the pre-existing Daxumi branch.
        var companion=damage.Length==2?CompileDefenseCompanion(new(damage[1].Category,damage[1].Index,damage[1].Value)):null;
        return new(ParseLife(damage[0].Value),companion);
    }
    private static SourceDamageLifeParameters ParseLife(string value)
    {
        var p=SourceDamageLifeParameters.Parse(new("SKILL_MAGIC_DAMAGE_ATTRIB",1,value));var f=p.Coefficients;
        if(p.Maximum!=0||f.A!=0||f.B!=0||f.C!=0||f.D!=0||f.E!=0||f.F!=0||f.Y!=0||f.X<0||f.Z<0)
            throw new NotSupportedException("type1_parameters_not_xz_primary");
        return p;
    }
    private static void Fields(JsonElement value,params string[] required)
    {
        if(value.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("type1_parameters_object");
        var names=new HashSet<string>(StringComparer.Ordinal);
        foreach(var property in value.EnumerateObject())if(!names.Add(property.Name))throw new InvalidDataException("type1_parameters_duplicate_field");
        if(!names.SetEquals(required))throw new InvalidDataException("type1_parameters_fields");
    }
    private static string Text(JsonElement value,string name)=>value.GetProperty(name).GetString()
        ??throw new InvalidDataException("type1_parameters_null_text");
    // Audit digests/blob IDs/declared bytes do not identify the runtime source path.
    private static bool SameSourcePaths(MobileSkillSourcePin? left,MobileSkillSourcePin? right)=>
        left is not null&&right is not null&&
        !string.IsNullOrEmpty(left.LocalPath)&&!string.IsNullOrEmpty(left.UpstreamPath)&&
        string.Equals(left.LocalPath,right.LocalPath,StringComparison.Ordinal)&&
        string.Equals(left.UpstreamPath,right.UpstreamPath,StringComparison.Ordinal);
    private static MobileSkillSourcePin Pin(JsonElement value)
    {
        Fields(value,"localPath","upstreamPath","gitBlob","sha256","bytes");
        return new(Text(value,"localPath"),Text(value,"upstreamPath"),Text(value,"gitBlob"),Text(value,"sha256"),value.GetProperty("bytes").GetInt32());
    }
}
