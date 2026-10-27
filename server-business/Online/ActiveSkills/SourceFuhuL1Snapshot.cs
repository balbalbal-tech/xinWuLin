// Historical source digests below are legacy compatibility/provenance IDs, not verified hashes of current file bytes.
using System.Globalization;
using System.Text.Json;
namespace Jianxia2.BusinessHost.ActiveSkills;

// The exact nine-record original Fuhu shape. Only row-construction parameters
// are projected. Cost, burst-speed and missile behavior are NOT activated here.
internal sealed record SourceFuhuL1Parameters(int SubProbability,int SubFactor,int BurstRaw,int MissileCount,SourceMagicVectorParameters Damage)
{
    internal static SourceFuhuL1Parameters Compile(IReadOnlyList<(string Category,int Index,string Value)> records)
    {
        ArgumentNullException.ThrowIfNull(records);
        if(records.Count!=9)throw new InvalidDataException("fuhu_l1_record_count");
        string[] categories=["SKILL_LEVEL_BASE_ATTRIB","SKILL_LEVEL_BASE_ATTRIB","SKILL_LEVEL_BASE_ATTRIB","SKILL_LEVEL_BASE_ATTRIB",
            "SKILL_LEVEL_COST_ATTRIB","SKILL_LEVEL_MISSLE_ATTRIB","SKILL_LEVEL_MISSLE_ATTRIB","SKILL_LEVEL_MISSLE_ATTRIB","SKILL_MAGIC_DAMAGE_ATTRIB"];
        int[] indices=[1,2,3,4,1,1,2,3,1];
        string[] names=["skill_sub_skill1_probability","skill_sub_skill1_factor","skill_burst_time","skill_burst_speed_percent",
            "cost_mana_point","skill_missle_num","missle_vanish_after_collide","missle_damage_interval"];
        var values=new int[8];
        for(int i=0;i<records.Count;i++)
        {
            var record=records[i];
            if(record.Category!=categories[i]||record.Index!=indices[i])throw new InvalidDataException("fuhu_l1_record_identity");
            if(i==8)break;
            var parts=record.Value?.Split(',');
            if(parts is not{Length:2}||parts[0]!=names[i]||
                !int.TryParse(parts[1],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out values[i])||
                values[i].ToString(CultureInfo.InvariantCulture)!=parts[1])throw new InvalidDataException("fuhu_l1_scalar_value");
        }
        // Preserve the signed -1 interval as source evidence, not a timer rule.
        if(values.Take(7).Any(v=>v<0)||values[5]<1)throw new InvalidDataException("fuhu_l1_scalar_domain");
        return new(values[0],values[1],values[2],values[5],SourceMagicVectorParameters.Parse(records[8].Value,"damage_life"));
    }
}
// Independent original-source seal: NEW cost variants must not select row data.
internal sealed class SourceFuhuL1Snapshot
{
    internal const string ResourceName="ConfiguredRootLevels.Fuhu46L1";
    internal const string Sha256="6f60474d3b57ceaa5625ecd227653d544b6394998de0030ec3f6c524929879cf";
    internal sealed record SourceIdentity(int SkillId,int SourceLine,string RowSha256,string LevelScript,int MaxLevel);
    internal SourceIdentity Identity {get;}
    internal SourceFuhuL1Parameters Parameters {get;}
    private SourceFuhuL1Snapshot(SourceIdentity identity,SourceFuhuL1Parameters parameters){Identity=identity;Parameters=parameters;}
    internal static SourceFuhuL1Snapshot LoadEmbedded()
    {
        using var stream=typeof(SourceFuhuL1Snapshot).Assembly.GetManifestResourceStream(ResourceName)
            ??throw new InvalidDataException("fuhu_l1_resource_missing");
        using var bytes=new MemoryStream();var buffer=new byte[4096];int count;
        while((count=stream.Read(buffer,0,buffer.Length))!=0)
        {if(bytes.Length+count>8192)throw new InvalidDataException("fuhu_l1_size");bytes.Write(buffer,0,count);}
        return Parse(bytes.ToArray());
    }
    internal static SourceFuhuL1Snapshot Parse(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if(bytes.Length is <1 or >8192)throw new InvalidDataException("fuhu_l1_size");
        byte[] snapshot=bytes.ToArray();
        using var document=JsonDocument.Parse(SourceAssetBytes.Json(snapshot),new JsonDocumentOptions{MaxDepth=12});var root=document.RootElement;SourceAssetBytes.RejectDuplicateJsonProperties(root);
        if(root.GetProperty("schemaVersion").GetInt32()!=1||root.GetProperty("authority").GetString()!="existing-fuhu-l1-row-parameters-only-no-runtime-admission"||
            root.GetProperty("originalGsCommit").GetString()!="5988037fa7f800370581c30c23d3b12a37655a9c")throw new InvalidDataException("fuhu_l1_header");
        var row=root.GetProperty("row");
        if(row.GetProperty("sourceSkillId").GetInt32()!=46||row.GetProperty("level").GetInt32()!=1||row.GetProperty("maxLevel").GetInt32()!=7)
            throw new InvalidDataException("fuhu_l1_source_domain");
        var identity=new SourceIdentity(46,row.GetProperty("sourceLine").GetInt32(),row.GetProperty("rawRowSha256").GetString()!,row.GetProperty("levelScript").GetString()!,7);
        var records=row.GetProperty("records").EnumerateArray().Select(x=>(Category:x.GetProperty("category").GetString()!,Index:x.GetProperty("index").GetInt32(),Value:x.GetProperty("value").GetString()!)).ToArray();
        return new(identity,SourceFuhuL1Parameters.Compile(records));
    }
}
