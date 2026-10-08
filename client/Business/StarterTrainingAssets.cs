using System.Security.Cryptography;
namespace Jianxia2.Client.Business;

// Original Unity display only: type1258 -> model4052 -> monster_10013.
// The NEW host's HP, target identities, placement and death presentation are independent.
internal static class StarterTrainingAssets
{
    internal const string Model = "res://assets/characters/monster_10013.gltf";
    internal const string FemaleModel = "res://assets/characters/player_unity_10212_training.gltf";
    internal static readonly (string Name,int Bytes,string Hash)[] Files =
    [
        ("monster_10013.gltf",2225,"7ca0c4eee3915b6e4d86d27bb7ea135f65b00a9f8c29ea5191b7a7794698acc5"),
        ("monster_10013.bin",5448,"8c5fac97342e3017f8292c6749aa8b5ce549f3aee20a29619d460ab32dacf132"),
        ("textures/edd0e39c4fafb3aa.png",20915,"edd0e39c4fafb3aa40ef0c209bec2bb385030a433f05d74812372a96d92cbbf4"),
        ("player_unity_10212_training.gltf",167491,"4eb849b543762ff63106177d795a448c61a1fab680b82551310ea8c5842fe338"),
        ("player_unity_10212_training.bin",358880,"a8991bfa6157be88ffd1d14800d4aaa83d9cc9a667f331650a3a52cfab41a5aa")
    ];
    private static readonly (string Name,int Bytes,string Hash)[] FemaleFiles =
    [
        ("player_unity_10212_training.bin",358880,"a8991bfa6157be88ffd1d14800d4aaa83d9cc9a667f331650a3a52cfab41a5aa"),
        ("player_unity_10212_training.gltf",167491,"4eb849b543762ff63106177d795a448c61a1fab680b82551310ea8c5842fe338"),
        ("textures/022b3cbe4b5220c1.png",10200,"022b3cbe4b5220c17684f5c1ced2380c0d6c91ab154f7f3ecb167cf294a8f5ff"),
        ("textures/b9627b39f3407c46.png",29760,"b9627b39f3407c4629f1d4d76197517fc92a875ce6e980a8b3f8f2bcd1464a6e"),
        ("textures/d0222b8ca8b37a1d.png",25270,"d0222b8ca8b37a1dd1e28daeb6a102e47b5df34ba18848b88f2d6386b4b1c4a7"),
        ("textures/e7ce1807b611a0b2.png",16782,"e7ce1807b611a0b2fe6db91adb889b7a8fa473568d62901404f0adcde95ffd5a"),
    ];
    internal static void VerifyLoaded(Godot.Node root,bool female)
    {
        var files=female?FemaleFiles:Files.Take(3).ToArray();
        string path=female?FemaleModel:Model;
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
