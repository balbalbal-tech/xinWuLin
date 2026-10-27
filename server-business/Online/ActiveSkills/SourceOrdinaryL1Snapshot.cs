// Historical source digests below are legacy compatibility/provenance IDs, not verified hashes of current file bytes.
using System.Text.Json;
namespace Jianxia2.BusinessHost.ActiveSkills;

// One exact original producer, four distinct master identities. This snapshot
// carries L1 records only; other shared-script aliases are not bindings.
internal sealed class SourceOrdinaryL1Snapshot
{
    internal const string ResourceName="ConfiguredRootLevels.Ordinary1_2_3_6L1";
    internal const string Sha256="53608f28c447b44df617e36a50f021edbb69833edc7902c02ceee7d3f777a239";
    internal sealed record SourceIdentity(int SkillId,int SourceLine,string RowSha256,string LevelScript,int MaxLevel);
    internal IReadOnlyList<SourceIdentity> Identities {get;}
    internal SourceMagicVectorParameters Damage {get;}
    private SourceOrdinaryL1Snapshot(SourceIdentity[] identities,SourceMagicVectorParameters damage)
    {Identities=Array.AsReadOnly(identities);Damage=damage;}
    internal static SourceMagicVectorParameters Compile(IReadOnlyList<(string Category,int Index,string Value)> records)
    {
        ArgumentNullException.ThrowIfNull(records);
        if(records.Count!=2)throw new InvalidDataException("ordinary_l1_record_count");
        // Signed interval remains evidence only. No timer/dispatch is activated.
        if(records[0]!=("SKILL_LEVEL_MISSLE_ATTRIB",1,"missle_damage_interval,-1")||
            records[1].Category!="SKILL_MAGIC_DAMAGE_ATTRIB"||records[1].Index!=1)
            throw new InvalidDataException("ordinary_l1_record_identity");
        return SourceMagicVectorParameters.Parse(records[1].Value,"damage_life");
    }
    internal static SourceOrdinaryL1Snapshot LoadEmbedded()
    {
        using var stream=typeof(SourceOrdinaryL1Snapshot).Assembly.GetManifestResourceStream(ResourceName)
            ??throw new InvalidDataException("ordinary_l1_resource_missing");
        using var bytes=new MemoryStream();var buffer=new byte[4096];int count;
        while((count=stream.Read(buffer,0,buffer.Length))!=0)
        {if(bytes.Length+count>8192)throw new InvalidDataException("ordinary_l1_size");bytes.Write(buffer,0,count);}
        return Parse(bytes.ToArray());
    }
    internal static SourceOrdinaryL1Snapshot Parse(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if(bytes.Length is <1 or >8192)throw new InvalidDataException("ordinary_l1_size");
        byte[] snapshot=bytes.ToArray();
        using var document=JsonDocument.Parse(SourceAssetBytes.Json(snapshot),new JsonDocumentOptions{MaxDepth=12});var root=document.RootElement;SourceAssetBytes.RejectDuplicateJsonProperties(root);
        if(root.GetProperty("schemaVersion").GetInt32()!=1||
            root.GetProperty("authority").GetString()!="existing-ordinary-1-2-3-6-l1-row-parameters-only-no-runtime-admission"||
            root.GetProperty("originalGsCommit").GetString()!="5988037fa7f800370581c30c23d3b12a37655a9c"||
            root.GetProperty("level").GetInt32()!=1)throw new InvalidDataException("ordinary_l1_header");
        var identities=root.GetProperty("rows").EnumerateArray().Select(r=>new SourceIdentity(r.GetProperty("sourceSkillId").GetInt32(),
            r.GetProperty("sourceLine").GetInt32(),r.GetProperty("rawRowSha256").GetString()!,r.GetProperty("rawLevelScript").GetString()!,
            r.GetProperty("maxLevel").GetInt32())).ToArray();
        if(!identities.Select(r=>r.SkillId).SequenceEqual(new[]{1,2,3,6})||identities.Any(r=>r.MaxLevel!=1))
            throw new InvalidDataException("ordinary_l1_source_domain");
        var records=root.GetProperty("records").EnumerateArray().Select(x=>(Category:x.GetProperty("category").GetString()!,
            Index:x.GetProperty("index").GetInt32(),Value:x.GetProperty("value").GetString()!)).ToArray();
        return new(identities,Compile(records));
    }
}
