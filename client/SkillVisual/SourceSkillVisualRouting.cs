using System.Text.Json;

namespace Jianxia2.Client.SkillVisual;

internal enum SourceSkillVisualBackend { Unregistered, Weituo, Zhanmo }

/// <summary>Routing is not capability. Backend validation remains mandatory after selection.</summary>
internal static class SourceSkillVisualRouting
{
    internal const string ResourceName = "Jianxia2.Client.SourceSkillVisualRoutes.v1.json";
    private static readonly IReadOnlyDictionary<int, SourceSkillVisualBackend> Routes = Load();

    internal static SourceSkillVisualBackend BackendFor(int gsSkillId) =>
        Routes.TryGetValue(gsSkillId, out var backend) ? backend : SourceSkillVisualBackend.Unregistered;

    private static IReadOnlyDictionary<int, SourceSkillVisualBackend> Load()
    {
        using var stream = typeof(SourceSkillVisualRouting).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidDataException("source_skill_visual_routes_missing");
        using var document = JsonDocument.Parse(stream);
        var root = document.RootElement;
        if (root.GetProperty("schemaVersion").GetInt32() != 1 ||
            root.GetProperty("purpose").GetString() != "visual-backend-routing-not-execution-capability")
            throw new InvalidDataException("source_skill_visual_routes_schema");
        var routes = new Dictionary<int, SourceSkillVisualBackend>();
        foreach (var row in root.GetProperty("routes").EnumerateArray())
        {
            var fields = row.EnumerateObject().Select(p => p.Name).ToArray();
            if (fields.Length != 2 || !fields.Contains("gsSkillId") || !fields.Contains("backend"))
                throw new InvalidDataException("source_skill_visual_route_fields");
            int id = row.GetProperty("gsSkillId").GetInt32();
            var backend = row.GetProperty("backend").GetString() switch
            {
                "Weituo" => SourceSkillVisualBackend.Weituo,
                "Zhanmo" => SourceSkillVisualBackend.Zhanmo,
                _ => throw new InvalidDataException("source_skill_visual_backend_unsupported")
            };
            if (id <= 0 || !routes.TryAdd(id, backend))
                throw new InvalidDataException("source_skill_visual_route_identity");
        }
        return new System.Collections.ObjectModel.ReadOnlyDictionary<int, SourceSkillVisualBackend>(routes);
    }
}
