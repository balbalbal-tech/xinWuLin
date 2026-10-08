using Godot;
using Jianxia2.Client.World;
using System.Security.Cryptography;

namespace Jianxia2.Client.SkillVisual;

/// <summary>Exact converted original monster10001 body, two claws, source skeleton,
/// idle/run/attack/hurt/death and real $hit/0. The QA spawn/HP are NEW host choices.</summary>
public static class ActiveSkillMonsterAssets
{
    public const string Model = "res://assets/characters/monster_10001.gltf";
    private static readonly (string Name, int Bytes, string Hash)[] Files =
    [
        ("monster_10001.gltf",250223,"a799441ed061f973b86a2d0f72f9cce736b118b49051ea40cb793e66c572cf9b"),
        ("monster_10001.bin",406716,"aab3139890675e133d9fa625d5950c4492fa6d6523462e4401b84e2d431ea64e"),
        ("textures/071819809122d16a.png",19910,"071819809122d16adbe6aa48a1b02b55ef7e72150247f109357d4242c931723a"),
        ("textures/83b5327cebe5817c.png",55526,"83b5327cebe5817cd96448e6908dbc015a4fd55f40b5c3ff18553704c850db36")
    ];
    public static void Verify()
    {
        string root = ProjectSettings.GlobalizePath("res://assets/characters");
        foreach (var file in Files)
        {
            using var input = File.OpenRead(Path.Combine(root,file.Name));
            if (input.Length != file.Bytes || Convert.ToHexString(SHA256.HashData(input)).ToLowerInvariant() != file.Hash)
                throw new InvalidDataException("active_skill_original_monster_source_hash_" + file.Name);
        }
    }
    public static void VerifyLoaded(ActorView actor)
    {
        bool Found(Node node) => node is Node3D model && SourceModelLoader.HasExactLoadedSource(model,Model,Files) || node.GetChildren().Any(Found);
        if (actor.ModelPath != Model || !Found(actor) || actor.SourceMeshCount != 3 || actor.ResolveSourceSocket("$hit/0") is null)
            throw new InvalidDataException("active_skill_original_monster_loaded_closure");
        foreach (string clip in new[] { "idle", "run", "attack", "hurt", "death" }) actor.TrainingClipLength(clip);
    }
}
