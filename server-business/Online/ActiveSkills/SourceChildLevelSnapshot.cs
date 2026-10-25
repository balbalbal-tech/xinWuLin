using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed record SourceChildStageParameters(int SubProbability,int SubFactor,int PersistRaw,SourceRootMagicParameters Magic)
{
    internal static SourceChildStageParameters Compile(int source,IReadOnlyList<(string Category,int Index,string Value)> records)
    {
        if(source is not(177 or 178 or 179 or 180 or 182 or 184 or 185))throw new NotSupportedException("child_parameters_source_domain");
        ArgumentNullException.ThrowIfNull(records);
        if(records.Count>384||records.Any(r=>r.Category is "SKILL_LEVEL_COST_ATTRIB" or "SKILL_LEVEL_MISSLE_ATTRIB"))
            throw new InvalidDataException("child_parameters_record_shape");
        bool hasSubFields=source is 177 or 179 or 182 or 184;
        string[] names=hasSubFields?["skill_sub_skill1_probability","skill_sub_skill1_factor","skill_effect_persist_time"]:["skill_effect_persist_time"];
        var scalar=records.Where(r=>r.Category=="SKILL_LEVEL_BASE_ATTRIB").ToArray();
        if(scalar.Length!=names.Length)throw new InvalidDataException("child_parameters_scalar_shape");
        var values=new int[scalar.Length];
        for(int i=0;i<values.Length;i++)
        {
            var parts=scalar[i].Value?.Split(',');
            if(scalar[i].Index!=i+1||parts is not {Length:2}||parts[0]!=names[i]||
                !int.TryParse(parts[1],NumberStyles.None,CultureInfo.InvariantCulture,out values[i])||
                values[i].ToString(CultureInfo.InvariantCulture)!=parts[1])
                throw new InvalidDataException("child_parameters_scalar_value");
        }
        return new(hasSubFields?values[0]:0,hasSubFields?values[1]:0,values[^1],SourceRootMagicParameters.Compile(records));
    }
}
// Exact source-derived snapshot, not runtime skill/cost registration or Lua evaluation.
internal sealed class SourceChildLevelSnapshot
{
    internal const string ResourceName="ConfiguredChildLevels.Luohan177178";
    internal const string Sha256="ed95bd51e6ebe1a29f9aa2d4176d52b367dac334624122bd3b9874b984030a33";
    internal sealed record SourceIdentity(int SkillId,int SourceLine,string RowSha256,string LevelScript);
    internal IReadOnlyList<SourceIdentity> Sources {get;}
    private readonly IReadOnlyDictionary<(int Source,int Level),SourceChildStageParameters> levels;
    private SourceChildLevelSnapshot(SourceIdentity[] sources,Dictionary<(int,int),SourceChildStageParameters> levels)
    {Sources=Array.AsReadOnly(sources);this.levels=new ReadOnlyDictionary<(int,int),SourceChildStageParameters>(levels);}
    internal SourceChildStageParameters Require(int source,int level)=>levels.TryGetValue((source,level),out var value)?value:
        throw new NotSupportedException("child_parameters_existing_level_domain");
    internal static SourceChildLevelSnapshot LoadEmbedded()
    {
        using var stream=typeof(SourceChildLevelSnapshot).Assembly.GetManifestResourceStream(ResourceName)
            ??throw new InvalidDataException("child_parameters_resource_missing");
        using var bytes=new MemoryStream();var buffer=new byte[4096];int count;
        while((count=stream.Read(buffer,0,buffer.Length))!=0)
        {if(bytes.Length+count>32768)throw new InvalidDataException("child_parameters_size");bytes.Write(buffer,0,count);}
        return Parse(bytes.ToArray());
    }
    internal static SourceChildLevelSnapshot Parse(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if(bytes.Length is <1 or >32768)throw new InvalidDataException("child_parameters_size");
        byte[] snapshot=bytes.ToArray();
        if(Convert.ToHexString(SHA256.HashData(snapshot)).ToLowerInvariant()!=Sha256)
            throw new InvalidDataException("child_parameters_source_seal");
        using var document=JsonDocument.Parse(snapshot,new JsonDocumentOptions{MaxDepth=12});var root=document.RootElement;
        if(root.GetProperty("schemaVersion").GetInt32()!=1||root.GetProperty("authority").GetString()!="existing-child-parameters-only-no-runtime-admission"||
            root.GetProperty("originalGsCommit").GetString()!="5988037fa7f800370581c30c23d3b12a37655a9c")
            throw new InvalidDataException("child_parameters_header");
        var rows=root.GetProperty("rows");if(rows.GetArrayLength()!=2)throw new InvalidDataException("child_parameters_source_count");
        var identities=new List<SourceIdentity>();var levels=new Dictionary<(int,int),SourceChildStageParameters>();
        foreach(var row in rows.EnumerateArray())
        {
            int source=row.GetProperty("sourceSkillId").GetInt32();
            if(source is not(177 or 178)||identities.Any(x=>x.SkillId==source)||row.GetProperty("maxLevel").GetInt32()!=7)
                throw new InvalidDataException("child_parameters_source_identity");
            identities.Add(new(source,row.GetProperty("sourceLine").GetInt32(),row.GetProperty("rawRowSha256").GetString()!,row.GetProperty("levelScript").GetString()!));
            var entries=row.GetProperty("levels");if(entries.GetArrayLength()!=7)throw new InvalidDataException("child_parameters_level_count");
            foreach(var entry in entries.EnumerateArray())
            {
                int level=entry.GetProperty("level").GetInt32();
                if(level is <1 or >7)throw new InvalidDataException("child_parameters_level_domain");
                var records=entry.GetProperty("records").EnumerateArray().Select(x=>(Category:x.GetProperty("category").GetString()!,Index:x.GetProperty("index").GetInt32(),Value:x.GetProperty("value").GetString()!)).ToArray();
                if(!levels.TryAdd((source,level),SourceChildStageParameters.Compile(source,records)))throw new InvalidDataException("child_parameters_duplicate_level");
            }
        }
        return new(identities.ToArray(),levels);
    }
}
