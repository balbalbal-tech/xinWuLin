using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared.SourceVisuals;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Jianxia2.Client.Business;

// This explicit NEW source-display bridge requires the byte-exact evidence
// closure. It does not change the editable-asset policy of legacy actors.
internal static partial class MobileBootstrapAssets
{
    internal static IReadOnlyList<ModelClosure> VerifySourceCreature(string project,
        SourceVisualClientDescriptor descriptor, CancellationToken stop)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        stop.ThrowIfCancellationRequested();
        VerifySourceDescriptor(descriptor);
        string root = Path.GetFullPath(project).TrimEnd(Path.DirectorySeparatorChar);
        try
        {
            VerifySourceManifest(root, descriptor, stop);
            var structural = ReadModelClosure(root, descriptor.Scene, stop, verifiedSource: descriptor);
            var expected = SourceFilePins(descriptor);
            if (structural.Files.Count != expected.Count ||
                !structural.Files.Select(file => file.Name).ToHashSet(StringComparer.Ordinal).SetEquals(expected.Keys))
                throw SourceAssetError("dependency_closure");

            var verified = new List<(string Name, int Bytes, string Hash)>();
            foreach (var file in structural.Files)
            {
                stop.ThrowIfCancellationRequested();
                byte[] bytes = AssetFile.Read(root, CharacterRoot + file.Name, stop);
                string blob = SourceGitBlob(bytes);
                if (bytes.Length != file.Bytes || blob != expected[file.Name])
                    throw SourceAssetError("file_identity:" + file.Name);
                if (file.Name == descriptor.ResourceName + ".bin" && bytes.Length != descriptor.BufferByteLength)
                    throw SourceAssetError("buffer_length");
                if (file.Name == descriptor.ResourceName + ".gltf") VerifySourceGltf(bytes, descriptor);
                verified.Add((file.Name, bytes.Length, blob));
            }
            return Array.AsReadOnly(new[] { new ModelClosure(descriptor.Scene, verified.AsReadOnly()) });
        }
        catch (Exception error) when (error is JsonException or KeyNotFoundException or
            InvalidOperationException or FormatException or OverflowException)
        {
            throw new InvalidDataException("source_actor_asset_structure", error);
        }
    }

    internal static void VerifyLoadedSource(ActorView actor, IReadOnlyList<ModelClosure> closure,
        SourceVisualClientDescriptor descriptor)
    {
        ArgumentNullException.ThrowIfNull(actor);
        ArgumentNullException.ThrowIfNull(closure);
        ArgumentNullException.ThrowIfNull(descriptor);
        VerifySourceDescriptor(descriptor);
        var expected = SourceFilePins(descriptor);
        if (closure.Count != 1 || closure[0].Path != descriptor.Scene ||
            closure[0].Files.Count != expected.Count ||
            !closure[0].Files.Select(file => file.Name).ToHashSet(StringComparer.Ordinal).SetEquals(expected.Keys) ||
            closure[0].Files.Any(file => file.Bytes <= 0 || file.Hash != expected[file.Name]) ||
            closure[0].Files.Single(file => file.Name == descriptor.ResourceName + ".bin").Bytes != descriptor.BufferByteLength)
            throw SourceAssetError("loaded_descriptor_closure");
        VerifyLoaded(actor, closure);
        if (actor.SourceModelScale != (float)descriptor.ModelScale || actor.CurrentClip != "idle")
            throw SourceAssetError("loaded_scale_or_idle");

        // Keep the mesh, consumed bytes and clips on the same proven model.
        // This checks cache-hit evidence too, not only current disk contents.
        if (!Descendants(actor).OfType<Node3D>().Any(model =>
            SourceModelLoader.HasVerifiedLoadedSource(model, descriptor.Scene, closure[0].Files) &&
            HasNativeMesh(model) && Descendants(model).OfType<AnimationPlayer>().Any(player =>
                player.CurrentAnimation == "idle" &&
                descriptor.Animations.All(name => player.HasAnimation(name) &&
                    player.GetAnimation(name) is { } animation && animation.Length > 0 && animation.GetTrackCount() > 0) &&
                player.GetAnimation("idle").LoopMode == Animation.LoopModeEnum.Linear)))
            throw SourceAssetError("loaded_bytes_mesh_animation_closure");
    }

    private static void VerifySourceDescriptor(SourceVisualClientDescriptor descriptor)
    {
        // The type can only be constructed by SourceVisualCatalog after its
        // pinned evidence and configurable prototype/model binding are checked.
        // No species table, name heuristic, fallback model or gameplay data here.
        var expectedAnimations = descriptor.PresentationKind switch
        {
            SourceVisualPresentationKind.MonsterFiveAnimations => new[] { "idle", "run", "attack", "hurt", "death" },
            SourceVisualPresentationKind.FixedIdleOnly => new[] { "idle" },
            _ => throw SourceAssetError("presentation_kind")
        };
        string expectedPrefix = descriptor.PresentationKind == SourceVisualPresentationKind.FixedIdleOnly ? "npc_" : "monster_";
        if (descriptor.MobileMapId == 0 || descriptor.PrototypeId == 0 || descriptor.ModelId == 0 ||
            !double.IsFinite(descriptor.ModelScale) || descriptor.ModelScale <= 0 || descriptor.ModelScale > 100 ||
            descriptor.BufferByteLength <= 0 ||
            !descriptor.ResourceName.StartsWith(expectedPrefix, StringComparison.Ordinal) ||
            !descriptor.ResourceName.All(c => char.IsAsciiLetterOrDigit(c) || c == '_') ||
            descriptor.Scene != SourceModelLoader.AssetRoot + descriptor.ResourceName + ".gltf" ||
            descriptor.BufferPath != SourceModelLoader.AssetRoot + descriptor.ResourceName + ".bin" ||
            !descriptor.TexturePath.StartsWith(SourceModelLoader.AssetRoot, StringComparison.Ordinal) ||
            !TexturePath.IsMatch(descriptor.TexturePath[SourceModelLoader.AssetRoot.Length..]) ||
            descriptor.Animations.Count != expectedAnimations.Length ||
            !descriptor.Animations.ToHashSet(StringComparer.Ordinal).SetEquals(expectedAnimations))
            throw SourceAssetError("descriptor");
    }

    private static Dictionary<string, string> SourceFilePins(SourceVisualClientDescriptor descriptor) =>
        new(StringComparer.Ordinal)
        {
            [descriptor.ResourceName + ".gltf"] = descriptor.SceneGitBlob,
            [descriptor.ResourceName + ".bin"] = descriptor.BufferGitBlob,
            [descriptor.TexturePath[SourceModelLoader.AssetRoot.Length..]] = descriptor.TextureGitBlob
        };

    private static void VerifySourceManifest(string root, SourceVisualClientDescriptor descriptor, CancellationToken stop)
    {
        using var manifest = JsonDocument.Parse(AssetFile.Read(root, CharacterRoot + "manifest.json", stop, 16 * 1024 * 1024));
        var rows = manifest.RootElement.GetProperty("models");
        if (rows.ValueKind != JsonValueKind.Array || rows.GetArrayLength() > 4096)
            throw SourceAssetError("manifest_size");
        var matches = rows.EnumerateArray().Where(row =>
            row.GetProperty("scene").GetString() == descriptor.Scene ||
            row.GetProperty("id").GetString() == descriptor.ResourceName).ToArray();
        if (matches.Length != 1) throw SourceAssetError("manifest_identity");
        var model = matches[0];
        if (model.GetProperty("scene").GetString() != descriptor.Scene ||
            model.GetProperty("id").GetString() != descriptor.ResourceName ||
            model.GetProperty("kind").GetString() != "skinned_prefab" ||
            model.GetProperty("buffer_bytes").GetInt32() != descriptor.BufferByteLength ||
            model.GetProperty("vertices").GetInt32() <= 0 || model.GetProperty("triangles").GetInt32() <= 0 ||
            model.GetProperty("skin_count").GetInt32() <= 0)
            throw SourceAssetError("manifest_model");
        var sources = model.GetProperty("source_files").EnumerateArray().Select(value => value.GetString()).ToArray();
        if (sources.Length != descriptor.OriginalResources.Count ||
            !sources.ToHashSet(StringComparer.Ordinal).SetEquals(descriptor.OriginalResources.Select(resource => resource.Path)))
            throw SourceAssetError("manifest_source_closure");
        var animations = model.GetProperty("animations");
        if (animations.ValueKind != JsonValueKind.Object ||
            !animations.EnumerateObject().Select(animation => animation.Name).ToHashSet(StringComparer.Ordinal).SetEquals(descriptor.Animations))
            throw SourceAssetError("manifest_animation_closure");
        foreach (string name in descriptor.Animations)
        {
            var animation = animations.GetProperty(name);
            var original = descriptor.OriginalResources.Single(resource => resource.Role == "animation:" + name);
            double duration = animation.GetProperty("duration").GetDouble();
            if (animation.GetProperty("source").GetString() != original.Path ||
                !double.IsFinite(duration) || duration <= 0 || animation.GetProperty("tracks").GetInt32() <= 0 ||
                name == "idle" && !animation.GetProperty("loop").GetBoolean())
                throw SourceAssetError("manifest_animation:" + name);
        }
    }

    private static void VerifySourceGltf(byte[] bytes, SourceVisualClientDescriptor descriptor)
    {
        using var document = JsonDocument.Parse(bytes);
        var gltf = document.RootElement;
        var buffers = gltf.GetProperty("buffers");
        if (buffers.GetArrayLength() != 1 ||
            buffers[0].GetProperty("uri").GetString() != descriptor.ResourceName + ".bin" ||
            buffers[0].GetProperty("byteLength").GetInt32() != descriptor.BufferByteLength)
            throw SourceAssetError("gltf_buffer");
        var images = gltf.GetProperty("images");
        if (images.GetArrayLength() != 1 || images[0].TryGetProperty("bufferView", out _) ||
            SourceModelLoader.AssetRoot + images[0].GetProperty("uri").GetString() != descriptor.TexturePath)
            throw SourceAssetError("gltf_texture");
        var animations = gltf.GetProperty("animations");
        if (animations.GetArrayLength() != descriptor.Animations.Count ||
            !animations.EnumerateArray().Select(animation => animation.GetProperty("name").GetString())
                .ToHashSet(StringComparer.Ordinal).SetEquals(descriptor.Animations))
            throw SourceAssetError("gltf_animation_closure");
        foreach (var animation in animations.EnumerateArray())
            if (animation.GetProperty("channels").GetArrayLength() <= 0 || animation.GetProperty("samplers").GetArrayLength() <= 0)
                throw SourceAssetError("gltf_animation_tracks");
        if (gltf.GetProperty("meshes").GetArrayLength() <= 0 || gltf.GetProperty("skins").GetArrayLength() <= 0)
            throw SourceAssetError("gltf_mesh");
    }

    private static string SourceGitBlob(byte[] bytes)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
        hash.AppendData(Encoding.ASCII.GetBytes("blob " + bytes.Length.ToString(CultureInfo.InvariantCulture) + "\0"));
        hash.AppendData(bytes);
        return Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
    }

    private static InvalidDataException SourceAssetError(string reason) => new("source_actor_asset_" + reason);
}
