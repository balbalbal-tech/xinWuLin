using System.Security.Cryptography;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;

// Exact six-file closure from the accepted, pinned avatar evidence. Local reads
// only; no fallback art, source NPC identity or account appearance is inferred.
internal static class TrainingAssets
{
    internal const string Model = "res://assets/characters/player_unity_1011.gltf";
    internal const string Font = "res://assets/fonts/simhei.ttf";
    private static readonly (string Name, int Bytes, string Hash)[] Files =
    [
        ("player_unity_1011.gltf",575965,"8e22fb5322064dcd153128e492cbd81b55304075647c0d60ddaf9ab07a2e8702"),
        ("player_unity_1011.bin",1075244,"b1d15e9ad3106077486833917cf59a3dba5819ddcfd9050fe2ac65e5f2680067"),
        ("textures/af1faf2ca7b9174e.png",8323,"af1faf2ca7b9174e12fd3896a54183c7ed37289f5f623836c561d8c053088dce"),
        ("textures/4f4ab5e83064641f.png",10499,"4f4ab5e83064641f9331fbc3f3cdd4cb09c289c167ad70cf478f9432cd0d211d"),
        ("textures/4b84bbe1fba37b93.png",34050,"4b84bbe1fba37b93ca8c5fe6ad1d3e21e3068fc6f93cbce751403efed45ed93e"),
        ("textures/3ed8a31e4e6956c4.png",23511,"3ed8a31e4e6956c44690e59a690a60ca938e06ddf952d86504f75daec44f5e95")
    ];
    // Checks the actual imported instance closure, including cache hits. Disk files cannot replace that proof.
    internal static bool IsExactLoadedAvatar(Godot.Node3D model)=>SourceModelLoader.HasExactLoadedSource(model,Model,Files);
    internal static void Verify(string project, CancellationToken stop)
    {
        string root = Path.GetFullPath(project).TrimEnd(Path.DirectorySeparatorChar);
        foreach (var file in Files)
        {
            stop.ThrowIfCancellationRequested();
            string path = Path.Combine(root, "assets", "characters", file.Name);
            for (string? at = path; at is not null && at.Length >= root.Length; at = Path.GetDirectoryName(at))
                if ((File.GetAttributes(at) & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException("training_symlink_refused");
            using var input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            if (input.Length != file.Bytes) throw new InvalidDataException("training_asset_length_mismatch");
            string hash = Convert.ToHexString(SHA256.HashData(input)).ToLowerInvariant();
            if (hash != file.Hash) throw new InvalidDataException("training_asset_hash_mismatch");
        }
    }
}
