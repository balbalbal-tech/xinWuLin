using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Files are checked independently of navigation admission. No substitute terrain/texture is generated.
public static class NewConfiguredWorldAssets
{
    public static string? RequiredPresentation(string projectRoot)
    {
        foreach(string path in new[]{"assets/fonts/simhei.ttf","assets/characters/manifest.json","assets/characters/player_unity_1011.gltf","assets/characters/player_unity_1011.bin","assets/characters/monster_10019.gltf","assets/characters/monster_10019.bin"})
            if(!File.Exists(Path.Combine(projectRoot,path)))return "missing_presentation:"+path;
        foreach(string name in new[]{"player_unity_1011.gltf","monster_10019.gltf"})
        {
            string file=Path.Combine(projectRoot,"assets","characters",name);
            try
            {
                using var input=File.OpenRead(file);if(input.Length is <1 or >8*1024*1024)return "model_budget:"+name;
                using var doc=JsonDocument.Parse(input);
                foreach(var image in doc.RootElement.GetProperty("images").EnumerateArray())
                {
                    string path=image.GetProperty("uri").GetString()??"";
                    if(!path.StartsWith("textures/",StringComparison.Ordinal)||path.Contains("..")||path.Contains(':')||path.Contains('\\'))return "model_texture_path:"+name;
                    if(!File.Exists(Path.Combine(projectRoot,"assets","characters",path)))return "missing_model_texture:"+name;
                }
            }
            catch(Exception e)when(e is IOException or JsonException or InvalidOperationException or KeyNotFoundException){return "invalid_model:"+name;}
        }
        return null; // Actual original model closure/import verification is independently enforced by the client.
    }

    public static string? Missing(NewConfiguredMap row,string projectRoot)
    {
        string root=Path.GetFullPath(projectRoot),map=Path.Combine(root,"assets","maps",row.ResourceName);
        foreach(string f in new[]{"map.json","navigation.json.gz","ground.json.gz","rendering.json.gz"})
            if(!File.Exists(Path.Combine(map,f)))return "missing_"+f;
        try
        {
            using var doc=JsonDocument.Parse(NewConfiguredWorldAssetBudget.Read(Path.Combine(map,"map.json"),row.ResourceDirectory+"/map.json"),new JsonDocumentOptions{MaxDepth=64});
            if(doc.RootElement.GetProperty("name").GetString()!=row.ResourceName)return "map_identity";
            byte[] Sidecar(string name)=>NewConfiguredWorldAssetBudget.Read(Path.Combine(map,name),row.ResourceDirectory+"/"+name);
            using var navigation=NewMapBundleIdentityContract.ParseSidecar(Sidecar("navigation.json.gz"));
            using var ground=NewMapBundleIdentityContract.ParseSidecar(Sidecar("ground.json.gz"));
            using var rendering=NewMapBundleIdentityContract.ParseSidecar(Sidecar("rendering.json.gz"));
            NewMapBundleIdentityContract.Validate(doc.RootElement,navigation.RootElement,ground.RootElement,rendering.RootElement,row.SceneIdentity);
            foreach(var texture in doc.RootElement.GetProperty("textures").EnumerateObject())
            {
                string path=texture.Value.GetProperty("path").GetString()??"";
                if(!path.StartsWith("res://assets/maps/textures/",StringComparison.Ordinal)||path.Contains("..")||path.Contains('\\'))return "texture_path";
                string relative=path[6..];if(relative.Contains(':'))return "texture_path";
                string file=Path.Combine(root,relative.Replace('/',Path.DirectorySeparatorChar));
                if(!File.Exists(file)||new FileInfo(file).Length==0)return "missing_texture:"+texture.Name;
                var png=NewConfiguredWorldAssetBudget.Read(file,path);
                string actual=Convert.ToHexString(SHA256.HashData(png)).ToLowerInvariant();
                if(actual!=texture.Value.GetProperty("sha256").GetString())return "texture_digest:"+texture.Name;
            }
            return null;
        }
        catch(Exception e)when(e is IOException or JsonException or InvalidOperationException or KeyNotFoundException or InvalidDataException){return "invalid_assets:"+e.GetType().Name;}
    }
}
