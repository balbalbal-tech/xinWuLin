using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.Client.SkillVisual.Configuration;

internal sealed record LegacyPresentationRegistration(int GsRootId, int SourceClientSkillId,
    string Coverage, string ProfilePath);

// Local registration data only. Legacy wrappers retain their existing decoder and capability gates.
internal static class LegacyPresentationCatalog
{
    internal const string ResourceName = "Jianxia2.Client.LegacyPresentationRegistration.v1.json";
    private static readonly Lazy<IReadOnlyDictionary<int, LegacyPresentationRegistration>> Rows = new(Load);
    internal static LegacyPresentationRegistration Require(int gsRootId, int sourceClientSkillId)
    {
        if (!Rows.Value.TryGetValue(gsRootId, out var row) || row.SourceClientSkillId != sourceClientSkillId)
            throw new InvalidDataException("legacy_presentation_registration_missing_or_identity");
        return row;
    }
    private static IReadOnlyDictionary<int, LegacyPresentationRegistration> Load()
    {
        using var stream = typeof(LegacyPresentationCatalog).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidDataException("legacy_presentation_registration_resource_missing");
        using var doc = JsonDocument.Parse(stream);
        var root = doc.RootElement;
        if (root.GetProperty("SchemaVersion").GetInt32() != 1 ||
            root.GetProperty("Purpose").GetString() != "legacy-presentation-registration-only-no-gameplay-authority")
            throw new InvalidDataException("legacy_presentation_registration_schema");
        var options = new JsonSerializerOptions { UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };
        var result = new Dictionary<int, LegacyPresentationRegistration>();
        foreach (var value in root.GetProperty("Profiles").EnumerateArray())
        {
            var names = value.EnumerateObject().Select(p => p.Name).OrderBy(n => n, StringComparer.Ordinal).ToArray();
            if (!names.SequenceEqual(new[] { "Coverage", "GsRootId", "ProfilePath", "SourceClientSkillId" }, StringComparer.Ordinal))
                throw new InvalidDataException("legacy_presentation_registration_fields");
            var row = value.Deserialize<LegacyPresentationRegistration>(options)
                ?? throw new InvalidDataException("legacy_presentation_registration_null");
            if (row.GsRootId <= 0 || row.SourceClientSkillId <= 0 || string.IsNullOrWhiteSpace(row.Coverage) ||
                string.IsNullOrEmpty(row.ProfilePath) ||
                !row.ProfilePath.StartsWith("SkillVisual/", StringComparison.Ordinal) || !row.ProfilePath.EndsWith(".json", StringComparison.Ordinal) ||
                row.ProfilePath.Contains("..", StringComparison.Ordinal) || row.ProfilePath.Contains('\\') || row.ProfilePath.Contains('\0') ||
                !result.TryAdd(row.GsRootId, row))
                throw new InvalidDataException("legacy_presentation_registration_invalid");
        }
        return result;
    }
}
