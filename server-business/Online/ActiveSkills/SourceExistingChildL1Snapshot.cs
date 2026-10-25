using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Only the five previously supported L1 child rows. Original maxima are metadata,
// never admission to the other source levels. No Lua or external file is loaded.
internal sealed class SourceExistingChildL1Snapshot
{
    internal const string ResourceName="ConfiguredChildLevels.ExistingL1";
    internal const string Sha256="5742647fdd201ea53174659f6dae92139f8954d03cbaafa231863992088b72e4";
    internal sealed record SourceIdentity(int SkillId,int SourceLine,string RowSha256,string LevelScript,int MaxLevel);
    internal IReadOnlyList<SourceIdentity> Sources {get;}
    private readonly IReadOnlyDictionary<int,SourceChildStageParameters> values;
    private SourceExistingChildL1Snapshot(SourceIdentity[] sources,Dictionary<int,SourceChildStageParameters> values)
    {Sources=Array.AsReadOnly(sources);this.values=new ReadOnlyDictionary<int,SourceChildStageParameters>(values);}
    internal SourceChildStageParameters Require(int source,int level)=>level==1&&values.TryGetValue(source,out var value)?value:
        throw new NotSupportedException("existing_child_l1_domain");
    internal static SourceExistingChildL1Snapshot LoadEmbedded()
    {
        using var stream=typeof(SourceExistingChildL1Snapshot).Assembly.GetManifestResourceStream(ResourceName)
            ??throw new InvalidDataException("existing_child_l1_resource_missing");
        using var bytes=new MemoryStream();var buffer=new byte[4096];int count;
        while((count=stream.Read(buffer,0,buffer.Length))!=0)
        {if(bytes.Length+count>16384)throw new InvalidDataException("existing_child_l1_size");bytes.Write(buffer,0,count);}
        return Parse(bytes.ToArray());
    }
    internal static SourceExistingChildL1Snapshot Parse(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if(bytes.Length is <1 or >16384)throw new InvalidDataException("existing_child_l1_size");
        byte[] snapshot=bytes.ToArray();
        if(Convert.ToHexString(SHA256.HashData(snapshot)).ToLowerInvariant()!=Sha256)
            throw new InvalidDataException("existing_child_l1_source_seal");
        using var document=JsonDocument.Parse(snapshot,new JsonDocumentOptions{MaxDepth=12});var root=document.RootElement;
        if(root.GetProperty("schemaVersion").GetInt32()!=1||root.GetProperty("authority").GetString()!="existing-child-l1-parameters-only-no-runtime-admission"||
            root.GetProperty("originalGsCommit").GetString()!="5988037fa7f800370581c30c23d3b12a37655a9c")
            throw new InvalidDataException("existing_child_l1_header");
        var rows=root.GetProperty("rows");if(rows.GetArrayLength()!=5)throw new InvalidDataException("existing_child_l1_source_count");
        var identities=new List<SourceIdentity>();var values=new Dictionary<int,SourceChildStageParameters>();
        foreach(var row in rows.EnumerateArray())
        {
            int source=row.GetProperty("sourceSkillId").GetInt32();int max=row.GetProperty("maxLevel").GetInt32();
            if(source is not(179 or 180 or 182 or 184 or 185)||max!=(source is 179 or 180?7:9))
                throw new InvalidDataException("existing_child_l1_source_identity");
            identities.Add(new(source,row.GetProperty("sourceLine").GetInt32(),row.GetProperty("rawRowSha256").GetString()!,row.GetProperty("levelScript").GetString()!,max));
            var entries=row.GetProperty("levels");
            if(entries.GetArrayLength()!=1||entries[0].GetProperty("level").GetInt32()!=1)throw new InvalidDataException("existing_child_l1_level");
            var records=entries[0].GetProperty("records").EnumerateArray().Select(x=>(Category:x.GetProperty("category").GetString()!,Index:x.GetProperty("index").GetInt32(),Value:x.GetProperty("value").GetString()!)).ToArray();
            if(!values.TryAdd(source,SourceChildStageParameters.Compile(source,records)))throw new InvalidDataException("existing_child_l1_duplicate_source");
        }
        return new(identities.ToArray(),values);
    }
}
