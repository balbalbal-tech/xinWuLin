using System.Text.Json;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;
internal static partial class MobileBootstrapAssets
{
    internal static IReadOnlyList<ModelClosure> VerifyConfiguredCatalogBody(string project, NewConfiguredEntityPresentation row, CancellationToken stop, MountManifestContext? manifests = null)
        => VerifyConfiguredCatalogModel(project, row, NewConfiguredPresentationPolicy.IsConfiguredCatalogBody(row) ? NewConfiguredPresentationPolicy.ConfiguredCatalogBinding(row)!.Contract : "missing-original-contract", stop, manifests);
    internal static IReadOnlyList<ModelClosure> VerifyConfiguredNpcIdle(string project, NewConfiguredEntityPresentation row, CancellationToken stop, MountManifestContext? manifests = null)
        => VerifyConfiguredCatalogModel(project, row, "npc-body-idle", stop, manifests);
    private static IReadOnlyList<ModelClosure> VerifyConfiguredCatalogModel(string project, NewConfiguredEntityPresentation row, string contract, CancellationToken stop, MountManifestContext? manifests = null)
    {
        var binding = NewConfiguredPresentationPolicy.ConfiguredCatalogBinding(row);
        if (binding is null || binding.Contract != contract) throw new InvalidDataException("configured_catalog_body_scope");
        string model = binding.ModelPath, root = Path.GetFullPath(project).TrimEnd(Path.DirectorySeparatorChar);
        using var ownedManifest = manifests is null
            ? JsonDocument.Parse(AssetFile.Read(root, CharacterRoot + "manifest.json", stop, 16 * 1024 * 1024)) : null;
        var manifest = manifests is null ? ownedManifest!.RootElement : manifests.Read(root, CharacterRoot + "manifest.json", stop);
        var rows = manifest.GetProperty("models").EnumerateArray().Where(x => x.GetProperty("scene").GetString() == model).ToArray();
        if (rows.Length != 1 || rows[0].GetProperty("id").GetString() != binding.ResourceName ||
            rows[0].GetProperty("kind").GetString() != "skinned_prefab" || rows[0].GetProperty("skin_count").GetInt32() != binding.SourceSkinCount)
            throw new InvalidDataException("configured_catalog_body_manifest_identity");
        var clips = rows[0].GetProperty("animations");
        foreach (var role in binding.Roles)
            if (!clips.TryGetProperty(role.Key, out var clip) || clip.GetProperty("source").GetString() != "Assets/Resources/" + role.Value + ".anim")
                throw new InvalidDataException("configured_catalog_body_manifest_role_source");
        var propPaths = new List<(string Hand, string Path)>();
        if (contract is "npc-body-idle" or "body-source-props")
        {
            if (binding.LeftPropPath is { } left) propPaths.Add(("$zuoshou", left));
            if (binding.RightPropPath is { } right) propPaths.Add(("$youshou", right));
        }
        var closure = VerifyModels(root, new[] { model }.Concat(propPaths.Select(p => p.Path)).ToArray(), stop, false, manifests).ToArray();
        using var scene = JsonDocument.Parse(AssetFile.Read(root, model[6..], stop, 8 * 1024 * 1024));
        var animations = scene.RootElement.GetProperty("animations").EnumerateArray().ToArray();
        foreach (var role in binding.Roles)
        {
            var matches = animations.Where(a => a.GetProperty("name").GetString() == role.Key).ToArray();
            if (matches.Length != 1 || matches[0].GetProperty("extras").GetProperty("source").GetString() != "Assets/Resources/" + role.Value + ".anim")
                throw new InvalidDataException("configured_catalog_body_scene_role_source");
        }
        if (contract == "npc-body-idle")
        {
            var nodes = scene.RootElement.GetProperty("nodes").EnumerateArray().ToArray();
            int skinned = nodes.Count(n => n.TryGetProperty("mesh", out _) && n.TryGetProperty("skin", out _));
            int rigid = nodes.Count(n => n.TryGetProperty("mesh", out _) && !n.TryGetProperty("skin", out _));
            if (skinned < 1 || binding.SkinnedMeshCount >= 0 && (skinned != binding.SkinnedMeshCount || rigid != binding.RigidMeshCount))
                throw new InvalidDataException("configured_npc_idle_original_topology");
        }
        if (contract is "npc-body-idle" or "body-source-props")
            closure[0] = closure[0] with { NpcPropSockets = ReadNpcPropSockets(scene.RootElement, propPaths) };
        return closure;
    }
}
