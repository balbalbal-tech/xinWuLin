// Historical source digests below are legacy compatibility/provenance IDs, not verified hashes of current file bytes.
using System.Text.Json;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Exact original L1 records, not a companion-effect registry. The four selector
// records remain source evidence; existing stage selection is not changed.
internal sealed record SourceDaxumiL1Parameters(SourceMagicVectorParameters Damage,SourceMagicVectorParameters Amplifier)
{
    internal static SourceDaxumiL1Parameters Compile(IReadOnlyList<(string Category,int Index,string Value)> records)
    {
        ArgumentNullException.ThrowIfNull(records);
        if(records.Count!=6)throw new InvalidDataException("daxumi_l1_record_count");
        string[] names=["skill_sub_skill1_probability","skill_sub_skill1_factor","skill_sub_skill2_probability","skill_sub_skill2_factor"];
        for(int i=0;i<4;i++)
            if(records[i]!=("SKILL_LEVEL_BASE_ATTRIB",i+1,names[i]+",0"))
                throw new InvalidDataException("daxumi_l1_selector_evidence");
        if(records[4].Category!="SKILL_MAGIC_DAMAGE_ATTRIB"||records[4].Index!=1||
            records[5].Category!="SKILL_MAGIC_DAMAGE_ATTRIB"||records[5].Index!=2)
            throw new InvalidDataException("daxumi_l1_damage_identity");
        return new(SourceMagicVectorParameters.Parse(records[4].Value,"damage_life"),
            SourceMagicVectorParameters.Parse(records[5].Value,"damage_attack_enemy_def_add"));
    }
}
internal sealed class SourceDaxumiL1Snapshot
{
    internal const string ResourceName="ConfiguredRootLevels.Daxumi41L1";
    internal const string Sha256="eeef70e31afe7c9d42023556adfd276881f6abccb8669793b49120aac83c836b";
    internal sealed record SourceIdentity(int SkillId,int SourceLine,string RowSha256,string LevelScript,int MaxLevel);
    internal SourceIdentity Identity {get;}
    internal SourceDaxumiL1Parameters Parameters {get;}
    private SourceDaxumiL1Snapshot(SourceIdentity identity,SourceDaxumiL1Parameters parameters){Identity=identity;Parameters=parameters;}
    internal static SourceDaxumiL1Snapshot LoadEmbedded()
    {
        using var stream=typeof(SourceDaxumiL1Snapshot).Assembly.GetManifestResourceStream(ResourceName)
            ??throw new InvalidDataException("daxumi_l1_resource_missing");
        using var bytes=new MemoryStream();var buffer=new byte[4096];int count;
        while((count=stream.Read(buffer,0,buffer.Length))!=0)
        {if(bytes.Length+count>8192)throw new InvalidDataException("daxumi_l1_size");bytes.Write(buffer,0,count);}
        return Parse(bytes.ToArray());
    }
    internal static SourceDaxumiL1Snapshot Parse(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if(bytes.Length is <1 or >8192)throw new InvalidDataException("daxumi_l1_size");
        byte[] snapshot=bytes.ToArray();
        using var document=JsonDocument.Parse(SourceAssetBytes.Json(snapshot),new JsonDocumentOptions{MaxDepth=12});var root=document.RootElement;SourceAssetBytes.RejectDuplicateJsonProperties(root);
        if(root.GetProperty("schemaVersion").GetInt32()!=1||root.GetProperty("authority").GetString()!="existing-daxumi41-l1-row-parameters-only-no-runtime-admission"||
            root.GetProperty("originalGsCommit").GetString()!="5988037fa7f800370581c30c23d3b12a37655a9c")throw new InvalidDataException("daxumi_l1_header");
        var row=root.GetProperty("row");
        if(row.GetProperty("sourceSkillId").GetInt32()!=41||row.GetProperty("level").GetInt32()!=1||row.GetProperty("maxLevel").GetInt32()!=7)
            throw new InvalidDataException("daxumi_l1_source_domain");
        var identity=new SourceIdentity(41,row.GetProperty("sourceLine").GetInt32(),row.GetProperty("rawRowSha256").GetString()!,row.GetProperty("rawLevelScript").GetString()!,7);
        var records=row.GetProperty("records").EnumerateArray().Select(x=>(Category:x.GetProperty("category").GetString()!,Index:x.GetProperty("index").GetInt32(),Value:x.GetProperty("value").GetString()!)).ToArray();
        return new(identity,SourceDaxumiL1Parameters.Compile(records));
    }
}
