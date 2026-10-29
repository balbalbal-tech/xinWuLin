using Jianxia2.Client.World;
using System.Text.Json;
using Jianxia2.Client.Business.ConfiguredWorld;
namespace Jianxia2.Client.Business;
internal static partial class MobileBootstrapAssets
{
    internal static IReadOnlyList<ModelClosure> VerifyConfiguredRabbit(string project, uint prototype, CancellationToken stop)
    {
        string model = NewConfiguredPresentationPolicy.RabbitModelPath(prototype);
        string root = Path.GetFullPath(project).TrimEnd(Path.DirectorySeparatorChar);
        using var manifest = JsonDocument.Parse(AssetFile.Read(root, CharacterRoot + "manifest.json", stop, 16 * 1024 * 1024));
        var rows = manifest.RootElement.GetProperty("models").EnumerateArray().Where(x => x.GetProperty("scene").GetString() == model).ToArray();
        string id = prototype == 1180 ? "monster_10025" : "monster_10026";
        if (rows.Length != 1 || rows[0].GetProperty("id").GetString() != id ||
            rows[0].GetProperty("kind").GetString() != "skinned_prefab" || rows[0].GetProperty("skin_count").GetInt32() != 1)
            throw new InvalidDataException("rabbit_manifest_identity");
        var clips = rows[0].GetProperty("animations");
        foreach (string role in new[] { "idle", "run", "attack", "hurt", "death" })
            if (!clips.TryGetProperty(role, out var clip) || clip.GetProperty("source").GetString() !=
                "Assets/Resources/" + NewConfiguredPresentationPolicy.RetainedRoleSource(model, role) + ".anim")
                throw new InvalidDataException("rabbit_manifest_role_source");
        var closure = VerifyModels(root, [model], stop, false);
        using var scene = JsonDocument.Parse(AssetFile.Read(root, model[6..], stop, 4 * 1024 * 1024));
        var animations = scene.RootElement.GetProperty("animations").EnumerateArray().ToArray();
        foreach (string role in new[] { "idle", "run", "attack", "hurt", "death" })
        {
            var matches = animations.Where(a => a.GetProperty("name").GetString() == role).ToArray();
            if (matches.Length != 1 || matches[0].GetProperty("extras").GetProperty("source").GetString() !=
                "Assets/Resources/" + NewConfiguredPresentationPolicy.RetainedRoleSource(model, role) + ".anim")
                throw new InvalidDataException("rabbit_scene_role_source");
        }
        return closure;
    }
}
