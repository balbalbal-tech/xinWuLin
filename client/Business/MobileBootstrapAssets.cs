using Godot;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;
using Jianxia2.Client.World;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Jianxia2.Client.Business;

// Finite resource admission for this explicit static profile. Historical asset
// digests are intentionally not runtime locks: current edited payloads are
// checked by safe paths, size/format limits and actual instantiated dependencies.
internal static partial class MobileBootstrapAssets
{
    internal const string MapPath = "res://assets/maps/10025_quanzhou/map.json";
    internal const string NpcModel = "res://assets/characters/npc_10045.gltf";
    internal const string EastGuideModel = "res://assets/characters/npc_10107.gltf";
    internal const string WestNpcModel = "res://assets/characters/npc_10170.gltf";
    internal const string LearningNpcModel = "res://assets/characters/npc_10088.gltf";
    internal const string CombatHumanoidModel = "res://assets/characters/monster_10019.gltf";
    private const string ConfiguredStaticWoodstakeModel = "res://assets/characters/monster_10013.gltf";
    private const string Retained1184Model = "res://assets/characters/monster_10011.gltf";
    private const string Retained1185Model = NewConfiguredPresentationPolicy.Retained1185ModelPath;
    private const string Retained1184Prop = "res://assets/characters/wea_monster_10011_stick.gltf";
    private const string Retained2009Model = NewConfiguredPresentationPolicy.Retained2009ModelPath;
    private const string Retained2009Prop = NewConfiguredPresentationPolicy.Retained2009RightProp;
    private const string Retained2008Model = NewConfiguredPresentationPolicy.Retained2008ModelPath;
    private const string Retained2008LeftProp = NewConfiguredPresentationPolicy.Retained2008LeftProp;
    private const string Retained2008RightProp = NewConfiguredPresentationPolicy.Retained2008RightProp;
    private const string Retained2006Model = NewConfiguredPresentationPolicy.Retained2006ModelPath;
    private const string Retained2006Prop = NewConfiguredPresentationPolicy.Retained2006RightProp;
    private const string Retained2007Model = NewConfiguredPresentationPolicy.Retained2007ModelPath;
    internal const string SpearModel = "res://assets/characters/wea_npc_10040_spear.gltf";
    private const string CharacterRoot = "assets/characters/";
    private const int MapBudget = 80 * 1024 * 1024;
    private static readonly Regex TexturePath = new("^textures/[0-9a-f]{16}\\.png$", RegexOptions.CultureInvariant);
    internal sealed record OriginalModelTopology(int SkinCount, int SkinnedMeshNodes, int RigidMeshNodes, int AnimationCount);
    internal sealed record ModelClosure(string Path, IReadOnlyList<(string Name, int Bytes, string Hash)> Files, OriginalModelTopology? Topology = null, IReadOnlyList<OriginalNpcPropSocket>? NpcPropSockets = null);

    internal static string VerifyGeometry(string project, CancellationToken stop, MobileMapDefinition? definition = null)
    {
        definition ??= MobileMapDefinition.Default;
        string mapPath = definition.ResourceDirectory + "/map.json";
        string root = Path.GetFullPath(project).TrimEnd(Path.DirectorySeparatorChar);
        byte[] mapBytes = AssetFile.Read(root, mapPath[6..], stop);
        using var mapDocument = JsonDocument.Parse(mapBytes);
        var map = mapDocument.RootElement;
        VerifyGeometryIdentity(map, definition);
        long total = mapBytes.Length;
        byte[] ReadSidecar(string name)
        {
            byte[] bytes = AssetFile.Read(root, definition.ResourceDirectory[6..] + "/" + name, stop);
            total += bytes.Length;
            if (total > MapBudget) throw new InvalidDataException("mobile_map_resource_budget");
            return bytes;
        }
        using var navigation = NewMapBundleIdentityContract.ParseSidecar(ReadSidecar("navigation.json.gz"));
        using var ground = NewMapBundleIdentityContract.ParseSidecar(ReadSidecar("ground.json.gz"));
        using var rendering = NewMapBundleIdentityContract.ParseSidecar(ReadSidecar("rendering.json.gz"));
        NewMapBundleIdentityContract.Validate(map, navigation.RootElement, ground.RootElement, rendering.RootElement,
            definition.SceneIdentity, definition.ResourceMapId);
        int textures = 0;
        foreach (var texture in map.GetProperty("textures").EnumerateObject())
        {
            string path = texture.Value.GetProperty("path").GetString() ?? "";
            if (!path.StartsWith("res://assets/maps/textures/", StringComparison.Ordinal) || !path.EndsWith(".png", StringComparison.Ordinal))
                throw new InvalidDataException("mobile_map_texture_path");
            total += AssetFile.Read(root, path[6..], stop).Length;
            if (++textures > 887 || total > MapBudget) throw new InvalidDataException("mobile_map_resource_budget");
        }
        if (textures == 0 || total > MapBudget) throw new InvalidDataException("mobile_map_resource_closure");
        _ = AssetFile.Read(root, TrainingAssets.Font[6..], stop);
        return mapPath;
    }

    // Converted maps store source paths as object keys and source digests as
    // string values. Validate this shape, never pin a historical digest value.
    internal static void VerifyGeometryIdentity(JsonElement map, MobileMapDefinition definition)
    {
        if (map.ValueKind != JsonValueKind.Object ||
            !map.TryGetProperty("schemaVersion", out var schema) || schema.ValueKind != JsonValueKind.Number ||
            !schema.TryGetInt32(out int version) || version != 1 ||
            !map.TryGetProperty("id", out var id) || id.ValueKind != JsonValueKind.Number ||
            !id.TryGetUInt32(out uint mapId) || mapId != definition.ResourceMapId ||
            !map.TryGetProperty("sources", out var sources) || sources.ValueKind != JsonValueKind.Object ||
            !sources.TryGetProperty(definition.SceneIdentity, out var scene) || scene.ValueKind != JsonValueKind.String)
            throw new InvalidDataException("mobile_map_identity");
        string digest = scene.GetString() ?? "";
        if (digest.Length != 64 || digest.Any(c => !((c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F'))))
            throw new InvalidDataException("mobile_map_identity");
    }

    internal static IReadOnlyList<ModelClosure> VerifyActor(string project, bool hero, CancellationToken stop, bool westNpc = false, bool eastGuide = false, bool learningNpc = false, bool combatHumanoid = false, bool femaleHero = false)
    {
        string root = Path.GetFullPath(project).TrimEnd(Path.DirectorySeparatorChar);
        if ((hero ? 1 : 0) + (westNpc ? 1 : 0) + (eastGuide ? 1 : 0) + (learningNpc ? 1 : 0) + (combatHumanoid ? 1 : 0) > 1) throw new InvalidDataException("mobile_model_contract");
        if (femaleHero && !hero) throw new InvalidDataException("mobile_female_model_requires_hero");
        string[] models = hero ? [femaleHero ? MobileBootstrapPresentation.FemaleHeroModelPath : TrainingAssets.Model] : combatHumanoid ? [CombatHumanoidModel] : learningNpc ? [LearningNpcModel] : eastGuide ? [EastGuideModel] : westNpc ? [WestNpcModel] : [NpcModel, SpearModel];
        return VerifyModels(root, models, stop, femaleHero);
    }
    internal static IReadOnlyList<ModelClosure> VerifyOrdinaryCreature(string project, OrdinaryAssetContract asset, CancellationToken stop, NewTaskNpcVisualCatalog.Binding? visualOverride=null)
    {
        var presentation = OrdinaryNpcPresentations.Require(asset);
        if(visualOverride is not null&&visualOverride.Original!=presentation)throw new InvalidDataException("new_npc_visual_presentation_mismatch");
        string[] models = visualOverride is not null?[visualOverride.ModelPath]:presentation.RightProp is { } prop ? [presentation.ModelPath, prop.ModelPath] : [presentation.ModelPath];
        var closure=VerifyModels(Path.GetFullPath(project).TrimEnd(Path.DirectorySeparatorChar), models, stop, false);
        if(visualOverride is not null)NewTaskNpcVisualCatalog.VerifyFiles(project,visualOverride,closure);
        return closure;
    }
    internal static IReadOnlyList<ModelClosure> VerifyConfiguredStaticWoodstake(string project, CancellationToken stop)
    {
        try { return VerifyModels(Path.GetFullPath(project).TrimEnd(Path.DirectorySeparatorChar), [ConfiguredStaticWoodstakeModel], stop, false); }
        catch (Exception error) when (error is JsonException or KeyNotFoundException or InvalidOperationException)
        { throw new InvalidDataException("configured_static_model_format", error); }
    }

    internal static IReadOnlyList<ModelClosure> VerifyConfiguredRetained1184(string project, CancellationToken stop)
    {
        try { return VerifyModels(Path.GetFullPath(project).TrimEnd(Path.DirectorySeparatorChar), [Retained1184Model, Retained1184Prop], stop, false); }
        catch (Exception error) when (error is JsonException or KeyNotFoundException or InvalidOperationException)
        { throw new InvalidDataException("configured_retained1184_model_format", error); }
    }

    internal static IReadOnlyList<ModelClosure> VerifyConfiguredRetained1185(string project, CancellationToken stop)
    {
        try { return VerifyModels(Path.GetFullPath(project).TrimEnd(Path.DirectorySeparatorChar), [Retained1185Model], stop, false); }
        catch (Exception error) when (error is JsonException or KeyNotFoundException or InvalidOperationException)
        { throw new InvalidDataException("configured_retained1185_model_format", error); }
    }

    internal static IReadOnlyList<ModelClosure> VerifyConfiguredRetained2009(string project, CancellationToken stop)
    {
        try { return VerifyModels(Path.GetFullPath(project).TrimEnd(Path.DirectorySeparatorChar), [Retained2009Model, Retained2009Prop], stop, false); }
        catch (Exception error) when (error is JsonException or KeyNotFoundException or InvalidOperationException)
        { throw new InvalidDataException("configured_retained2009_model_format", error); }
    }

    internal static IReadOnlyList<ModelClosure> VerifyConfiguredRetained2008(string project, CancellationToken stop)
    {
        try { return VerifyModels(Path.GetFullPath(project).TrimEnd(Path.DirectorySeparatorChar), [Retained2008Model, Retained2008LeftProp, Retained2008RightProp], stop, false); }
        catch (Exception error) when (error is JsonException or KeyNotFoundException or InvalidOperationException)
        { throw new InvalidDataException("configured_retained2008_model_format", error); }
    }

    internal static IReadOnlyList<ModelClosure> VerifyConfiguredRetained2006(string project, CancellationToken stop)
    {
        try { return VerifyModels(Path.GetFullPath(project).TrimEnd(Path.DirectorySeparatorChar), [Retained2006Model, Retained2006Prop], stop, false); }
        catch (Exception error) when (error is JsonException or KeyNotFoundException or InvalidOperationException)
        { throw new InvalidDataException("configured_retained2006_model_format", error); }
    }

    internal static IReadOnlyList<ModelClosure> VerifyConfiguredRetained2007(string project, CancellationToken stop)
    {
        try { return VerifyModels(Path.GetFullPath(project).TrimEnd(Path.DirectorySeparatorChar), [Retained2007Model], stop, false); }
        catch (Exception error) when (error is JsonException or KeyNotFoundException or InvalidOperationException)
        { throw new InvalidDataException("configured_retained2007_model_format", error); }
    }

    private static IReadOnlyList<ModelClosure> VerifyModels(string root, string[] models, CancellationToken stop, bool femaleHero, MountManifestContext? manifests = null)
    {
        string manifestPath = CharacterRoot + (femaleHero ? "female-characters-manifest.json" : "manifest.json");
        using var ownedManifest = manifests is null
            ? JsonDocument.Parse(AssetFile.Read(root, manifestPath, stop, 16 * 1024 * 1024)) : null;
        var manifest = manifests is null ? ownedManifest!.RootElement : manifests.Read(root, manifestPath, stop);
        var rows = manifest.GetProperty("models");
        if (rows.ValueKind != JsonValueKind.Array || rows.GetArrayLength() > 4096)
            throw new InvalidDataException("mobile_model_manifest_size");
        foreach (string model in models)
        {
            if (!rows.EnumerateArray().Any(row => row.GetProperty("scene").GetString() == model))
                throw new InvalidDataException("mobile_model_manifest_identity");
            if (model is Retained1184Model or Retained1185Model or Retained1184Prop or Retained2009Model or Retained2009Prop or Retained2008Model or Retained2008LeftProp or Retained2008RightProp or Retained2006Model or Retained2006Prop or Retained2007Model)
            {
                var matchingRetained = rows.EnumerateArray().Where(row => row.GetProperty("scene").GetString() == model).ToArray();
                bool body = model is not (Retained1184Prop or Retained2009Prop or Retained2008LeftProp or Retained2008RightProp or Retained2006Prop);
                if (matchingRetained.Length != 1) throw new InvalidDataException("configured_retained1184_manifest_unique");
                var retained = matchingRetained[0];
                var clips = retained.GetProperty("animations");
                if (retained.GetProperty("id").GetString() != (model == Retained2006Model ? "monster_10189" : model == Retained2006Prop ? "wea_npc_10202_hammer" : model == Retained2007Model ? "monster_10190" : model == Retained2008Model ? "monster_10051" : model == Retained2008LeftProp ? "wea_monster_10051_box" : model == Retained2008RightProp ? "wea_monster_10051_knife" : model == Retained2009Model ? "monster_10122" : model == Retained2009Prop ? "wea_monster_10122_sword" : body ? (model == Retained1184Model ? "monster_10011" : "monster_10021") : "wea_monster_10011_stick") ||
                    retained.GetProperty("kind").GetString() != (body ? "skinned_prefab" : "weapon") ||
                    retained.GetProperty("skin_count").GetInt32() != (body ? 1 : 0) || clips.ValueKind != JsonValueKind.Object)
                    throw new InvalidDataException("configured_retained1184_manifest_identity");
                string[] roles = ["idle", "run", "attack", "hurt", "death"];
                if (!body && clips.EnumerateObject().Any()) throw new InvalidDataException("configured_retained1184_prop_animation");
                if (body)
                    for (int i = 0; i < roles.Length; i++)
                        if (!clips.TryGetProperty(roles[i], out var clip) ||
                            clip.GetProperty("source").GetString() != "Assets/Resources/" + NewConfiguredPresentationPolicy.RetainedRoleSource(model, roles[i]) + ".anim")
                            throw new InvalidDataException("configured_retained1184_role_identity");
                continue; // Metadata duration/tracks and historical byte digests are not runtime locks.
            }
            if (model != ConfiguredStaticWoodstakeModel) continue;
            var matching = rows.EnumerateArray().Where(row => row.GetProperty("scene").GetString() == model).ToArray();
            if (matching.Length != 1 || matching[0].GetProperty("id").GetString() != "monster_10013" ||
                 matching[0].GetProperty("kind").GetString() != "static_prefab" ||
                 matching[0].GetProperty("skin_count").GetInt32() != 0 ||
                 matching[0].GetProperty("animations").ValueKind != JsonValueKind.Object ||
                 matching[0].GetProperty("animations").EnumerateObject().Any())
                throw new InvalidDataException("configured_static_model_manifest_identity");
        }
        return Array.AsReadOnly(models.Select(model => ReadModelClosure(root, model, stop)).ToArray());
    }

    private static ModelClosure ReadModelClosure(string root, string model, CancellationToken stop, Jianxia2.Shared.SourceVisuals.SourceVisualClientDescriptor? verifiedSource = null)
    {
        // Callers cannot supply packet-selected filenames or arbitrary paths.
        if (verifiedSource is not null && verifiedSource.Scene != model) throw new InvalidDataException("source_model_descriptor_path");
        if (verifiedSource is null && !OrdinaryNpcPresentations.IsResourcePath(model) && !NewConfiguredPresentationPolicy.IsConfiguredRabbitModelPath(model) && !NewConfiguredPresentationPolicy.IsConfiguredCatalogBodyPath(model) && !NewConfiguredPresentationPolicy.IsConfiguredNpcIdlePath(model) && !NewConfiguredPresentationPolicy.IsConfiguredNpcPropPath(model) && model is not (TrainingAssets.Model or MobileBootstrapPresentation.FemaleHeroModelPath or NpcModel or WestNpcModel or EastGuideModel or LearningNpcModel or CombatHumanoidModel or SpearModel or ConfiguredStaticWoodstakeModel or Retained1184Model or Retained1185Model or Retained1184Prop or Retained2009Model or Retained2009Prop or Retained2008Model or Retained2008LeftProp or Retained2008RightProp or Retained2006Model or Retained2006Prop or Retained2007Model)) throw new InvalidDataException("mobile_model_path");
        string name = model[SourceModelLoader.AssetRoot.Length..];
        var files = new List<(string Name, int Bytes, string Hash)>();
        byte[] json = AssetFile.Read(root, CharacterRoot + name, stop);
        files.Add((name, json.Length, ""));
        using var gltf = JsonDocument.Parse(json);
        var source = gltf.RootElement;
        if ((NewConfiguredPresentationPolicy.IsConfiguredNpcPropPath(model) || model is ConfiguredStaticWoodstakeModel or Retained1184Prop or Retained2009Prop or Retained2008LeftProp or Retained2008RightProp or Retained2006Prop) &&
            (source.TryGetProperty("skins", out var skins) && (skins.ValueKind != JsonValueKind.Array || skins.GetArrayLength() != 0) ||
             source.TryGetProperty("animations", out var animations) && (animations.ValueKind != JsonValueKind.Array || animations.GetArrayLength() != 0) ||
             !source.TryGetProperty("nodes", out var nodes) || nodes.ValueKind != JsonValueKind.Array ||
             nodes.EnumerateArray().Any(node => node.TryGetProperty("skin", out _))))
            throw new InvalidDataException("configured_static_model_animation_or_skin");
        if (NewConfiguredPresentationPolicy.IsConfiguredNpcIdlePath(model))
        {
            if (!source.TryGetProperty("skins", out var npcSkins) || npcSkins.ValueKind != JsonValueKind.Array || npcSkins.GetArrayLength() != NewConfiguredPresentationPolicy.ConfiguredOriginalSkinCount(model) ||
                !source.TryGetProperty("animations", out var npcAnimations) || npcAnimations.ValueKind != JsonValueKind.Array ||
                npcAnimations.GetArrayLength() != NewConfiguredPresentationPolicy.ConfiguredOriginalAnimationCount(model) ||
                npcAnimations.EnumerateArray().Count(animation => animation.GetProperty("name").GetString() == "idle") != 1)
                throw new InvalidDataException("configured_npc_idle_skin_and_role");
        }
        if (NewConfiguredPresentationPolicy.IsConfiguredCatalogBodyPath(model) || NewConfiguredPresentationPolicy.IsConfiguredRabbitModelPath(model) || model is Retained1184Model or Retained1185Model or Retained2009Model or Retained2008Model or Retained2006Model or Retained2007Model)
        {
            if (!source.TryGetProperty("skins", out var bodySkins) || bodySkins.ValueKind != JsonValueKind.Array || bodySkins.GetArrayLength() != NewConfiguredPresentationPolicy.ConfiguredOriginalSkinCount(model) ||
                !source.TryGetProperty("animations", out var bodyAnimations) || bodyAnimations.ValueKind != JsonValueKind.Array)
                throw new InvalidDataException("configured_retained1184_skin_and_roles");
            foreach (string role in NewConfiguredPresentationPolicy.IsConfiguredCatalogBodyPath(model)
                ? NewConfiguredPresentationPolicy.ConfiguredOriginalRoleNames(model) : new[] { "idle", "run", "attack", "hurt", "death" })
                if (bodyAnimations.EnumerateArray().Count(a => a.GetProperty("name").GetString() == role) != 1)
                    throw new InvalidDataException("configured_retained1184_role_unique");
        }
        if (model == Retained2009Model)
        {
            // The retained source hand is a real non-joint node, not a synthesized bone socket.
            var bodyNodes = source.GetProperty("nodes");
            var hands = bodyNodes.EnumerateArray().Select((node, index) => (node, index))
                .Where(x => x.node.TryGetProperty("name", out var n) && n.GetString() == "$youshou").ToArray();
            if (hands.Length != 1 || source.GetProperty("skins")[0].GetProperty("joints").EnumerateArray().Any(j => j.GetInt32() == hands[0].index))
                throw new InvalidDataException("configured_retained2009_source_socket");
            var parents = bodyNodes.EnumerateArray().Where(n => n.TryGetProperty("children", out var children) &&
                children.EnumerateArray().Any(c => c.GetInt32() == hands[0].index)).ToArray();
            if (parents.Length != 1 || parents[0].GetProperty("name").GetString() != "Bip001")
                throw new InvalidDataException("configured_retained2009_source_socket_parent");
        }
        if (model == Retained2008Model)
        {
            var bodyNodes = source.GetProperty("nodes").EnumerateArray().ToArray();
            var joints = source.GetProperty("skins")[0].GetProperty("joints").EnumerateArray().Select(j => j.GetInt32()).ToHashSet();
            foreach (var (hand, inSkin) in new[] { ("$youshou", true), ("$zuoshou", false) })
            {
                var hands = bodyNodes.Select((node, index) => (node, index))
                    .Where(x => x.node.TryGetProperty("name", out var n) && n.GetString() == hand).ToArray();
                if (hands.Length != 1 || joints.Contains(hands[0].index) != inSkin)
                    throw new InvalidDataException("configured_retained2008_source_socket");
                var parents = bodyNodes.Select((node, index) => (node, index)).Where(x => x.node.TryGetProperty("children", out var children) &&
                    children.EnumerateArray().Any(c => c.GetInt32() == hands[0].index)).ToArray();
                if (parents.Length != 1 || parents[0].node.GetProperty("name").GetString() != "Bip001" || !joints.Contains(parents[0].index))
                    throw new InvalidDataException("configured_retained2008_source_socket_parent");
            }
        }
        if (source.TryGetProperty("extensionsRequired", out var extensions) && extensions.GetArrayLength() > 0)
            throw new InvalidDataException("mobile_model_required_extension");
        var buffers = source.GetProperty("buffers");
        string binName = name[..^5] + ".bin";
        if (buffers.GetArrayLength() != 1 || buffers[0].GetProperty("uri").GetString() != binName)
            throw new InvalidDataException("mobile_model_buffer_identity");
        byte[] buffer = AssetFile.Read(root, CharacterRoot + binName, stop);
        if (buffers[0].GetProperty("byteLength").GetInt64() != buffer.LongLength)
            throw new InvalidDataException("mobile_model_buffer_length");
        files.Add((binName, buffer.Length, ""));
        long total = json.LongLength + buffer.LongLength;
        var seen = new HashSet<string>(StringComparer.Ordinal);
        if (source.TryGetProperty("images", out var images))
        {
            if (images.GetArrayLength() > 32) throw new InvalidDataException("mobile_model_texture_count");
            foreach (var image in images.EnumerateArray())
            {
                if (image.TryGetProperty("bufferView", out _)) throw new InvalidDataException("mobile_model_embedded_image");
                string imagePath = image.GetProperty("uri").GetString() ?? "";
                if (!TexturePath.IsMatch(imagePath)) throw new InvalidDataException("mobile_model_texture_path");
                if (!seen.Add(imagePath)) continue;
                byte[] bytes = AssetFile.Read(root, CharacterRoot + imagePath, stop);
                files.Add((imagePath, bytes.Length, "")); total += bytes.LongLength;
            }
        }
        if (total > SourceModelLoader.MaximumCachedPayloadBytes) throw new InvalidDataException("mobile_model_resource_budget");
        // The legacy loader API takes Bytes/Hash fields but checks only path
        // identity and nonempty actual loaded payloads. No digest is invented.
        var topologyNodes = source.GetProperty("nodes").EnumerateArray().ToArray();
        var topologySkins = source.TryGetProperty("skins", out var sourceSkins) ? sourceSkins.EnumerateArray().ToArray() : Array.Empty<JsonElement>();
        foreach (var node in topologyNodes)
            if (node.TryGetProperty("skin", out var skinIndex) &&
                (skinIndex.GetInt32() < 0 || skinIndex.GetInt32() >= topologySkins.Length || !node.TryGetProperty("mesh", out _)))
                throw new InvalidDataException("original_mesh_skin_reference");
        foreach (var skin in topologySkins)
        {
            var joints = skin.GetProperty("joints");
            if (joints.ValueKind != JsonValueKind.Array || joints.GetArrayLength() == 0 ||
                joints.EnumerateArray().Any(joint => joint.GetInt32() < 0 || joint.GetInt32() >= topologyNodes.Length))
                throw new InvalidDataException("original_skin_joint_reference");
        }
        var topology = new OriginalModelTopology(topologySkins.Length,
            topologyNodes.Count(node => node.TryGetProperty("mesh", out _) && node.TryGetProperty("skin", out _)),
            topologyNodes.Count(node => node.TryGetProperty("mesh", out _) && !node.TryGetProperty("skin", out _)),
            source.TryGetProperty("animations", out var sourceAnimations) ? sourceAnimations.GetArrayLength() : 0);
        return new(model, files.AsReadOnly(), topology);
    }

    internal static void VerifyLoaded(ActorView actor, IReadOnlyList<ModelClosure> closure)
    {
        if (!actor.NativePresentation || actor.SourceMeshCount <= 0 || closure.Count == 0 || actor.ModelPath != closure[0].Path)
            throw new InvalidDataException("mobile_actor_native_mesh_missing");
        foreach (var model in closure)
            if (!Descendants(actor).OfType<Node3D>().Any(node =>
                SourceModelLoader.HasExactLoadedSource(node, model.Path, model.Files) &&
                HasNativeMesh(node)))
                throw new InvalidDataException("mobile_actor_loaded_closure");
    }
    private static bool HasNativeMesh(Node node) =>
        node is MeshInstance3D { Mesh: { } mesh } && mesh.GetSurfaceCount() > 0 ||
        Descendants(node).OfType<MeshInstance3D>().Any(child => child.Mesh is { } native && native.GetSurfaceCount() > 0);

    private static IEnumerable<Node> Descendants(Node node)
    {
        foreach (Node child in node.GetChildren())
        { yield return child; foreach (Node descendant in Descendants(child)) yield return descendant; }
    }
}
