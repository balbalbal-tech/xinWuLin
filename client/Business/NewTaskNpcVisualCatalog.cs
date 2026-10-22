using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Explicit NEW presentation override. Original Unity identity remains unchanged;
// using a player's mesh does not change the creature role or admit player behavior.
internal sealed class NewTaskNpcVisualCatalog
{
    private const string RelativePath="configuration/new-task-npc-visuals.json";
    internal sealed record FileIdentity(string Path,long Bytes,string Sha256);
    private sealed record Row(bool Enabled,uint RuntimeUid,uint PrototypeId,uint OriginalModelId,string OriginalModelPath,string OverrideCapability,string Notice,FileIdentity[] Files);
    private sealed record Config(int SchemaVersion,string Classification,Row[] Bindings);
    internal sealed record Binding(uint RuntimeUid,OrdinaryNpcPresentation Original,string ModelPath,string Notice,IReadOnlyList<FileIdentity> Files);
    private readonly IReadOnlyDictionary<uint,Binding> bindings;
    private NewTaskNpcVisualCatalog(Dictionary<uint,Binding> rows)=>bindings=rows;
    internal static NewTaskNpcVisualCatalog Load(string project)
    {
        string file=Path.Combine(project,RelativePath);
        if(!File.Exists(file))return new(new());
        if(new FileInfo(file).Length is <1 or >65536)throw new InvalidDataException("new_npc_visual_config_budget");
        var bytes=File.ReadAllBytes(file);using var doc=JsonDocument.Parse(bytes);
        static void Unique(JsonElement e){if(e.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in e.EnumerateObject()){if(!names.Add(p.Name))throw new InvalidDataException("new_npc_visual_duplicate_field");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var x in e.EnumerateArray())Unique(x);}
        Unique(doc.RootElement);
        var c=JsonSerializer.Deserialize<Config>(bytes,new JsonSerializerOptions(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,PropertyNameCaseInsensitive=false})??throw new InvalidDataException("new_npc_visual_config");
        if(c.SchemaVersion!=1||c.Classification!="NEW-existing-resource-noncombat-appearance-only"||c.Bindings is null||c.Bindings.Length>16)throw new InvalidDataException("new_npc_visual_schema");
        var result=new Dictionary<uint,Binding>();var ids=new HashSet<uint>();
        foreach(var r in c.Bindings)
        {
            if(r is null||!ids.Add(r.RuntimeUid)||MobileConfiguredSpawnCatalog.Find(r.RuntimeUid) is not{Role:MobileConfiguredSpawnRole.NonCombatNpc} d||
                d.SourceTemplateKey.Length!=0||d.PrototypeId!=r.PrototypeId||d.ModelId!=r.OriginalModelId||
                OrdinaryNpcPresentations.Find(r.PrototypeId,r.OriginalModelId) is not{} original||original.ShowCombatStats||original.RightProp is not null||original.ModelPath!=r.OriginalModelPath||
                r.OverrideCapability!="NEW-existing-player1011-mesh-only"||r.Notice is not{Length:>0 and <=64}||r.Notice.Any(char.IsControl)||r.Files is null||r.Files.Length is <3 or >34||
                r.Files.Any(f=>f is null||f.Bytes is <1 or >32*1024*1024||!SourceItemGrantContract.Hash(f.Sha256)||!ValidFile(f.Path))||r.Files.Select(f=>f.Path).Distinct().Count()!=r.Files.Length)
                throw new InvalidDataException("new_npc_visual_binding");
            if(r.Enabled)result.Add(r.RuntimeUid,new(r.RuntimeUid,original,"res://assets/characters/player_unity_1011.gltf",r.Notice,Array.AsReadOnly(r.Files)));
        }
        return new(result);
    }
    private static bool ValidFile(string p)=>p is "player_unity_1011.gltf" or "player_unity_1011.bin"||
        p is{Length:29}&&p.StartsWith("textures/",StringComparison.Ordinal)&&p.EndsWith(".png",StringComparison.Ordinal)&&p.AsSpan(9,16).ToString().All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    internal Binding? Resolve(uint uid,OrdinaryAssetContract asset)
    {
        if(!bindings.TryGetValue(uid,out var b))return null;
        if(asset!=b.Original.Asset||asset is OrdinaryAssetContract.Male1011 or OrdinaryAssetContract.Female10212)throw new InvalidDataException("new_npc_visual_role_changed");
        return b;
    }
    internal static void VerifyFiles(string project,Binding binding,IReadOnlyList<MobileBootstrapAssets.ModelClosure> closure)
    {
        if(closure.Count!=1||closure[0].Path!=binding.ModelPath||!closure[0].Files.Select(f=>f.Name).ToHashSet().SetEquals(binding.Files.Select(f=>f.Path)))throw new InvalidDataException("new_npc_visual_closure");
        foreach(var f in binding.Files)
        {
            string path=Path.Combine(project,"assets/characters",f.Path);var file=new FileInfo(path);
            if(file.LinkTarget is not null||file.Length!=f.Bytes||Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant()!=f.Sha256)
                throw new InvalidDataException("new_npc_visual_file_identity");
        }
    }
}
