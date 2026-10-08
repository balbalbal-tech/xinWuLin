using System.Security.Cryptography;
namespace Jianxia2.Client.Business;

// Original Unity display: entry3719 -> model4099 -> monster_10025. NEW GS scalar-to-display binding.
// The NEW host's HP, target identities, placement and death presentation are independent.
internal static class NoviceHuntingAssets
{
    internal const string Model = "res://assets/characters/monster_10025.gltf";
    internal const string FemaleModel = "res://assets/characters/player_unity_10212_training.gltf";
    internal static readonly (string Name,int Bytes,string Hash)[] Files = [
        ("monster_10025.gltf",195959,"36a4fb4549ffee5ca39a829c7b0b1de9e350b861a91230113dbe9ee714eb9f13"),
        ("monster_10025.bin",297392,"d11412d293de69666a503e9b932bc18f448ca0512252c25573b7c3901c5efd04"),
        ("textures/9e62509d28bf11aa.png",16624,"9e62509d28bf11aa3139b82a0aee405b12a26f3cdcea9a4ffb6cd8bca5ac821b"),
    ];
    internal static void VerifyLoaded(Godot.Node root,bool female)
    {
        var files=Files;
        string path=Model;
        bool Found(Godot.Node n)=>n is Godot.Node3D model && Jianxia2.Client.World.SourceModelLoader.HasExactLoadedSource(model,path,files) || n.GetChildren().Any(Found);
        if(!Found(root))throw new InvalidDataException("starter_training_loaded_resource_closure");
    }
    internal static void Verify(string project,CancellationToken stop)
    {
        string root=Path.GetFullPath(project).TrimEnd(Path.DirectorySeparatorChar);
        foreach(var f in Files)
        {
            stop.ThrowIfCancellationRequested();string path=Path.Combine(root,"assets/characters",f.Name);
            for(string? at=path;at is not null && at.Length>=root.Length;at=Path.GetDirectoryName(at))
                if((File.GetAttributes(at)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("starter_training_asset_symlink");
            using var input=File.OpenRead(path);
            if(input.Length!=f.Bytes || Convert.ToHexString(SHA256.HashData(input)).ToLowerInvariant()!=f.Hash)throw new InvalidDataException("starter_training_asset_hash");
        }
    }
}
