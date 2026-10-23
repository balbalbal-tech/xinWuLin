using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.Client.Business;

/// <summary>Display data only. This catalog never grants skills or declares gameplay/VFX support.</summary>
public sealed record SourceSkillPresentationData(
    IReadOnlyList<OriginalSkillCareer> Careers,
    IReadOnlyList<OriginalSkillStudy> Studies,
    IReadOnlyList<CombatTestSkillIconIdentity> Icons);

public static class SourceSkillPresentationCatalog
{
    public const string ResourceName = "Jianxia2.Client.SourceSkillPresentation.v1.json";
    private static readonly Lazy<SourceSkillPresentationData> Loaded = new(Load);
    public static SourceSkillPresentationData Current => Loaded.Value;

    private static SourceSkillPresentationData Load()
    {
        using var stream = typeof(SourceSkillPresentationCatalog).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidDataException("source_skill_presentation_resource_missing");
        using var reader = new StreamReader(stream);
        return Parse(reader.ReadToEnd());
    }

    public static SourceSkillPresentationData Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        if (root.GetProperty("schemaVersion").GetInt32() != 1 ||
            root.GetProperty("purpose").GetString() != "display-only-no-gameplay-authority")
            throw new InvalidDataException("source_skill_presentation_schema");
        RequireFields(root.GetProperty("careers"), ["id", "name", "gsSect", "gsRoute", "objectField", "gridField", "info", "iconKey"]);
        RequireFields(root.GetProperty("studies"), ["id", "career", "fence", "clientSkillId", "name", "description", "detail", "iconKey", "passive"]);
        RequireFields(root.GetProperty("icons"), ["gsSkillId", "name", "faction", "route", "clientSkillId", "iconId", "iconKey", "sourceGsSkillId", "clientSkillName"]);
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
        };
        var careers = root.GetProperty("careers").Deserialize<OriginalSkillCareer[]>(options)
            ?? throw new InvalidDataException("source_skill_presentation_careers_missing");
        var studies = root.GetProperty("studies").Deserialize<OriginalSkillStudy[]>(options)
            ?? throw new InvalidDataException("source_skill_presentation_studies_missing");
        var icons = root.GetProperty("icons").Deserialize<CombatTestSkillIconIdentity[]>(options)
            ?? throw new InvalidDataException("source_skill_presentation_icons_missing");
        var careerIds = new HashSet<int>();
        var careerRoutes = new HashSet<(int, int)>();
        foreach (var career in careers)
        {
            if (career is null || career.Id <= 0 || career.GsSect <= 0 || career.GsRoute <= 0 ||
                string.IsNullOrEmpty(career.Name) || string.IsNullOrEmpty(career.ObjectField) ||
                string.IsNullOrEmpty(career.GridField) || career.Info is null || string.IsNullOrEmpty(career.IconKey) ||
                !careerIds.Add(career.Id) || !careerRoutes.Add((career.GsSect, career.GsRoute)))
                throw new InvalidDataException("source_skill_presentation_career_invalid");
        }
        var studyIds = new HashSet<int>();
        foreach (var study in studies)
        {
            if (study is null || study.Id <= 0 || study.ClientSkillId <= 0 || study.Fence <= 0 ||
                !careerIds.Contains(study.Career) || string.IsNullOrEmpty(study.Name) ||
                study.Description is null || study.Detail is null || string.IsNullOrEmpty(study.IconKey) ||
                !studyIds.Add(study.Id))
                throw new InvalidDataException("source_skill_presentation_study_invalid");
        }
        var gsIds = new HashSet<int>();
        foreach (var icon in icons)
        {
            if (icon is null || icon.GsSkillId <= 0 || icon.ClientSkillId <= 0 || icon.SourceGsSkillId <= 0 ||
                icon.IconId <= 0 || icon.Faction <= 0 || icon.Route <= 0 || string.IsNullOrEmpty(icon.Name) ||
                string.IsNullOrEmpty(icon.IconKey) || string.IsNullOrEmpty(icon.ClientSkillName) || !gsIds.Add(icon.GsSkillId))
                throw new InvalidDataException("source_skill_presentation_icon_invalid");
        }
        return new(Array.AsReadOnly(careers), Array.AsReadOnly(studies), Array.AsReadOnly(icons));
    }
    private static void RequireFields(JsonElement rows, string[] fields)
    {
        foreach (var row in rows.EnumerateArray())
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in row.EnumerateObject())
                if (!names.Add(property.Name)) throw new InvalidDataException("source_skill_presentation_duplicate_field");
            if (!names.SetEquals(fields)) throw new InvalidDataException("source_skill_presentation_fields");
        }
    }

}
