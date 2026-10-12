using Godot;
using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.Client.QA;

// Read-only admission; no controller or connection exists until this succeeds.
internal sealed class ZhanmoWireContract
{
    internal const string Schema="gs24-wire-prepared-v1";
    internal const string BaseRevision="edc416ee7a5519ebce82333b6b2312d67179cf01";
    internal static readonly string[] Actions=["level-60","learn-all-skills","grant-equipment","equip","travel-out","cast-skill","travel-return"];
    internal static readonly string[] RequiredFiles=[
        "SkillVisual/Zhanmo/Source/zhanmo-m1.json","SkillVisual/Zhanmo/Source/zhanmo-w1.json",
        "assets/audio/zmdf.ogg","assets/skill_visual/zhanmo/dg_03_0.png"];
    internal string ManifestSha256 {get;private init;}="";
    internal string ProducerSha256 {get;private init;}="";
    internal long TargetEntityId {get;private init;}
    internal string[] OrderedActions=>Actions.ToArray();
    private string _path="",_project="";
    private Dictionary<string,string> _sources=[];
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static byte[] ReadBounded(string path,int max)
    {using var f=File.OpenRead(path);if(f.Length>max)throw new InvalidDataException("zhanmo_input_too_large");using var m=new MemoryStream();var b=new byte[65536];int n;while((n=f.Read(b,0,Math.Min(b.Length,max+1-(int)m.Length)))>0){m.Write(b,0,n);if(m.Length>max)throw new InvalidDataException("zhanmo_input_grew");}return m.ToArray();}
    private static void Keys(JsonElement e,params string[] expected)
    {var names=e.EnumerateObject().Select(p=>p.Name).ToArray();if(names.Length!=expected.Length||!names.Order().SequenceEqual(expected.Order()))throw new InvalidDataException("zhanmo_contract_exact_keys");}
    private static bool Digest(string? s)=>s is{Length:64}&&s.All(c=>char.IsAsciiDigit(c)||c is >= 'a' and <= 'f');
    internal static ZhanmoWireContract Load(string path,string expectedSha,string project,string producerSha)
    {
        if(!Path.IsPathFullyQualified(path)||!Digest(expectedSha)||!Digest(producerSha))throw new InvalidDataException("zhanmo_absolute_manifest_and_sha_required");
        byte[] bytes=ReadBounded(path,65536);if(Hash(bytes)!=expectedSha)throw new InvalidDataException("zhanmo_prepared_sha_mismatch");
        using var d=JsonDocument.Parse(bytes);var r=d.RootElement;
        Keys(r,"schema","baseRevision","producerSha256","skillId","level","slotIndex","weaponDetail","weaponParticular","weaponMask","sourceClientSkillId","sourceRangeMeters","map","deployment","targetEntityId","targetModel","orderedActions","sourceFiles","limits","claims");
        if(r.GetProperty("schema").GetString()!=Schema||r.GetProperty("baseRevision").GetString()!=BaseRevision||r.GetProperty("producerSha256").GetString()!=producerSha||
            r.GetProperty("skillId").GetInt32()!=24||r.GetProperty("level").GetInt32()!=1||r.GetProperty("slotIndex").GetInt32()!=7||
            r.GetProperty("weaponDetail").GetInt32()!=3||r.GetProperty("weaponParticular").GetInt32()!=2219||r.GetProperty("weaponMask").GetInt32()!=8||
            r.GetProperty("sourceClientSkillId").GetInt32()!=11036||r.GetProperty("sourceRangeMeters").GetDouble()!=1.44||r.GetProperty("map").GetInt32()!=105||
            r.GetProperty("deployment").GetString()!="new-combat-test-gs105-humanoid-field-v4"||r.GetProperty("targetModel").GetString()!="monster_10019"||
            !r.GetProperty("orderedActions").EnumerateArray().Select(x=>x.GetString()).SequenceEqual(Actions))throw new InvalidDataException("zhanmo_contract_identity");
        long target=r.GetProperty("targetEntityId").GetInt64();if(target!=105004&&target is not(>=105006 and<=105040))throw new InvalidDataException("zhanmo_predeclared_humanoid_target");
        var l=r.GetProperty("limits");Keys(l,"casts","groundMoves","frames","secondsAfterDown");
        if(l.GetProperty("casts").GetInt32()!=1||l.GetProperty("groundMoves").GetInt32()!=1||l.GetProperty("frames").GetInt32()!=2048||l.GetProperty("secondsAfterDown").GetInt32()!=8)throw new InvalidDataException("zhanmo_contract_limits");
        var c=r.GetProperty("claims");Keys(c,"pixelsReviewed","audibilityTested","syntheticSaved","manualClock","originalDamageFormula");
        if(c.EnumerateObject().Any(p=>p.Value.ValueKind!=JsonValueKind.False))throw new InvalidDataException("zhanmo_contract_claims");
        var f=r.GetProperty("sourceFiles");Keys(f,RequiredFiles);var sources=new Dictionary<string,string>();
        foreach(var p in f.EnumerateObject()){string hash=p.Value.GetString()??"";if(!Digest(hash))throw new InvalidDataException("zhanmo_source_digest");sources.Add(p.Name,hash);}
        var result=new ZhanmoWireContract{_path=path,_project=project,_sources=sources,ManifestSha256=expectedSha,ProducerSha256=producerSha,TargetEntityId=target};result.VerifyFrozen();return result;
    }
    internal void VerifyFrozen()
    {
        if(Hash(ReadBounded(_path,65536))!=ManifestSha256)throw new InvalidDataException("zhanmo_prepared_input_changed");
        foreach(var (path,hash) in _sources)if(Hash(ReadBounded(Path.Combine(_project,path),4*1024*1024))!=hash)throw new InvalidDataException("zhanmo_source_file_changed");
    }
    internal object Evidence()=>new{schema=Schema,ManifestSha256,ProducerSha256,TargetEntityId,orderedActions=Actions,sourceFiles=_sources,baseRevision=BaseRevision};
}
