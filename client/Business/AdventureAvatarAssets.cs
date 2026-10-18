
using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;

// Original cosmetic source metadata; Bytes/Hash are offline provenance, not runtime admission.
// The current source loader uses actual named files. Unity size/sect never become GS Body or route.
internal static class AdventureAvatarAssets
{
    internal const string FemaleModel = "res://assets/characters/player_unity_10212.gltf";
    private static readonly (string Name, int Bytes, string Hash)[] FemaleFiles =
    [
        ("player_unity_10212.gltf",281449,"83fa3bb3c969e033df05ff13ed4a285827eed3b79392b828f4e6c5ebfa7162cd"),
        ("player_unity_10212.bin",576344,"692e1997e9b80ccc1d1412b0ce3f64d599829a68c5cb9ce2b32ddef013f6f8a4"),
        ("textures/e7ce1807b611a0b2.png",16782,"e7ce1807b611a0b2fe6db91adb889b7a8fa473568d62901404f0adcde95ffd5a"),
        ("textures/022b3cbe4b5220c1.png",10200,"022b3cbe4b5220c17684f5c1ced2380c0d6c91ab154f7f3ecb167cf294a8f5ff"),
        ("textures/b9627b39f3407c46.png",29760,"b9627b39f3407c4629f1d4d76197517fc92a875ce6e980a8b3f8f2bcd1464a6e"),
        ("textures/d0222b8ca8b37a1d.png",25270,"d0222b8ca8b37a1dd1e28daeb6a102e47b5df34ba18848b88f2d6386b4b1c4a7")
    ];
    internal static bool Supports(uint appearance,string gender) => (appearance,gender) is (1011,"male") or (10212,"female");
    internal static string Model(uint appearance, string gender) => (appearance, gender) switch
    { (1011,"male") => TrainingAssets.Model, (10212,"female") => FemaleModel, _ => throw new InvalidDataException("adventure_cosmetic_identity") };
    internal static bool IsExactLoadedAvatar(Node3D model, uint appearance, string gender) =>
        (appearance,gender) == (1011u,"male") ? TrainingAssets.IsExactLoadedAvatar(model) :
        (appearance,gender) == (10212u,"female") && SourceModelLoader.HasExactLoadedSource(model,FemaleModel,FemaleFiles);
    internal static void VerifyLoaded(Node root, uint appearance, string gender)
    {
        if (!Descendants(root).OfType<Node3D>().Any(model => IsExactLoadedAvatar(model,appearance,gender)))
            throw new InvalidDataException("adventure_loaded_avatar_identity");
    }
    private static IEnumerable<Node> Descendants(Node node)
    { foreach (var child in node.GetChildren()) { yield return child; foreach (var descendant in Descendants(child)) yield return descendant; } }
    internal static void Verify(string project, uint appearance, string gender, CancellationToken stop)
    {
        _ = Model(appearance,gender);
        if (appearance == 1011) { TrainingAssets.Verify(project,stop); return; }
        string root=Path.GetFullPath(project).TrimEnd(Path.DirectorySeparatorChar);
        using (var manifest = System.Text.Json.JsonDocument.Parse(AssetFile.Read(root, "assets/characters/female-characters-manifest.json", stop, 64 * 1024)))
        {
            var models = manifest.RootElement.GetProperty("models");
            if (models.ValueKind != System.Text.Json.JsonValueKind.Array || models.GetArrayLength() != 1 ||
                models[0].GetProperty("scene").GetString() != FemaleModel)
                throw new InvalidDataException("adventure_female_manifest_identity");
        }
        foreach(var f in FemaleFiles)
        {
            stop.ThrowIfCancellationRequested();string path=Path.Combine(root,"assets","characters",f.Name);
            _ = AssetFile.Read(root, Path.GetRelativePath(root, path).Replace(Path.DirectorySeparatorChar, '/'), stop);
        }
    }
}
