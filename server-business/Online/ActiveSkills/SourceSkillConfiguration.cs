using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Master-table lookup only. A row is never an ownership or cast permission.
// Unknown level scripts and special effects remain the responsibility of their executors.
internal sealed class SourceSkillConfiguration
{
    internal const string ResourceName = "SourceSkills.MasterTable";
    private static readonly Lazy<SourceSkillConfiguration> current = new(LoadEmbedded);
    internal static SourceSkillConfiguration Current => current.Value;
    private readonly IReadOnlyDictionary<int, SourceSkillDefinition> byId;
    internal Jianxia2.Shared.SourceSkills.SkillConfigurationCoverage? Coverage { get; private set; }
    internal IReadOnlyList<string> Columns { get; }
    internal IReadOnlyCollection<SourceSkillDefinition> Skills { get; }
    private SourceSkillConfiguration(string[] columns, Dictionary<int, SourceSkillDefinition> rows)
    {
        Columns = Array.AsReadOnly(columns);
        byId = new ReadOnlyDictionary<int, SourceSkillDefinition>(rows);
        Skills = Array.AsReadOnly(rows.Values.ToArray());
    }
    internal SourceSkillDefinition? Find(int sourceSkillId) => byId.GetValueOrDefault(sourceSkillId);
    internal SourceSkillDefinition Require(int sourceSkillId) => Find(sourceSkillId) ?? throw new InvalidDataException("source_skill_id_unknown");
    internal static SourceSkillConfiguration LoadEmbedded()
    {
        using var stream = typeof(SourceSkillConfiguration).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidDataException("source_skill_catalog_missing");
        var configuration = Load(stream);
        using var compressed = typeof(SourceSkillConfiguration).Assembly.GetManifestResourceStream("SourceSkills.ConfigurationCoverage")
            ?? throw new InvalidDataException("source_skill_configuration_coverage_missing");
        if (!compressed.CanSeek || compressed.Length < 18 || compressed.Length > 2 * 1024 * 1024)
            throw new InvalidDataException("source_skill_configuration_compressed_budget");
        using var expanded = new System.IO.Compression.GZipStream(compressed, System.IO.Compression.CompressionMode.Decompress);
        var coverage = Jianxia2.Shared.SourceSkills.SkillConfigurationCoverage.Load(expanded,
            Convert.FromHexString("112ae1da85dcfb422087ec03a82bc98cada612e167945f5c2db268f56a34c132"));
        if (coverage.Document.GetProperty("skills").GetArrayLength() != configuration.Skills.Count)
            throw new InvalidDataException("source_skill_configuration_coverage_count");
        foreach (var row in configuration.Skills)
        {
            var configured = coverage.Require(row.SourceSkillId);
            if (configured.GetProperty("sourceLine").GetInt32() != row.SourceLine || configured.GetProperty("rawRowSha256").GetString() != row.RawRowSha256 ||
                !configured.GetProperty("fields").EnumerateArray().OrderBy(x => x.GetProperty("columnIndex").GetInt32()).Select(x => x.GetProperty("raw").GetString()).SequenceEqual(row.Cells))
                throw new InvalidDataException("source_skill_configuration_coverage_identity");
        }
        configuration.Coverage = coverage;
        return configuration;
    }
    internal static SourceSkillConfiguration Load(Stream stream)
    {
        using var memory = new MemoryStream();
        byte[] buffer = new byte[8192];
        int read;
        while ((read = stream.Read(buffer, 0, buffer.Length)) != 0)
        {
            if (memory.Length + read > 8 * 1024 * 1024) throw new InvalidDataException("source_skill_catalog_budget");
            memory.Write(buffer, 0, read);
        }
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        { UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, MaxDepth = 8 };
        var data = JsonSerializer.Deserialize<CatalogDocument>(memory.ToArray(), options)
            ?? throw new InvalidDataException("source_skill_catalog_null");
        if (data.SchemaVersion != 1 || data.Authority != "gs-master-table-configuration-not-execution-admission" ||
            data.Source is null || string.IsNullOrWhiteSpace(data.Source.Repository) ||
            string.IsNullOrWhiteSpace(data.Source.Path) || !Hex(data.Source.Commit, 40) ||
            !Hex(data.Source.GitBlob, 40) || !Hex(data.Source.Sha256, 64) || data.Source.Encoding != "gb18030" ||
            data.Columns is not { Length: 61 } || data.Columns.Any(c => c is null) ||
            data.Columns[0] != "ID" || data.Columns[1] != "Name" || data.Columns[2] != "MaxLevel" ||
            data.Skills is not { Length: > 0 and <= 100000 })
            throw new InvalidDataException("source_skill_catalog_schema");
        var rows = new Dictionary<int, SourceSkillDefinition>();
        var sourceLines = new HashSet<int>();
        foreach (var row in data.Skills)
        {
            if (row is null || row.SourceSkillId <= 0 || row.SourceLine < 2 || !sourceLines.Add(row.SourceLine) ||
                row.Cells is not { Length: 61 } || row.Cells.Any(c => c is null || c.Contains('\t') || c.Contains('\r') || c.Contains('\n')) ||
                row.RawRowSha256 is not { Length: 64 } || row.RawRowSha256.Any(c => !char.IsAsciiHexDigit(c)) ||
                !int.TryParse(row.Cells[0], NumberStyles.None, CultureInfo.InvariantCulture, out int id) || id != row.SourceSkillId ||
                row.Name != row.Cells[1] || row.MaxLevel != ParseLevel(row.Cells[2]))
                throw new InvalidDataException("source_skill_catalog_row");
            var definition = new SourceSkillDefinition(row.SourceSkillId, row.Name, row.MaxLevel,
                row.SourceLine, row.RawRowSha256, Array.AsReadOnly(row.Cells.ToArray()));
            if (!rows.TryAdd(row.SourceSkillId, definition)) throw new InvalidDataException("source_skill_catalog_duplicate_id");
        }
        return new(data.Columns.ToArray(), rows);
    }
    private static int? ParseLevel(string text)
    {
        if (text.Length == 0) return null;
        if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int level) || level <= 0)
            throw new InvalidDataException("source_skill_catalog_max_level");
        return level;
    }
    private static bool Hex(string? value, int length) => value?.Length == length && value.All(char.IsAsciiHexDigit);
    private sealed record SourceDocument(string Repository, string Commit, string Path, string GitBlob, string Sha256, string Encoding);
    private sealed record RowDocument(int SourceSkillId, string Name, int? MaxLevel, int SourceLine, string RawRowSha256, string[] Cells);
    private sealed record CatalogDocument(int SchemaVersion, string Authority, SourceDocument Source, string[] Columns, RowDocument[] Skills);
}

internal sealed record SourceSkillDefinition(int SourceSkillId, string Name, int? MaxLevel, int SourceLine,
    string RawRowSha256, IReadOnlyList<string> Cells)
{
    internal string LevelScript => Cells[46];
    internal string LevelUpScript => Cells[47];
    internal string TargetType => Cells[11];
    internal string WeaponLimit => Cells[12];
    internal string NextSkillId => Cells[23];
    internal string MissileId => Cells[25];
    internal string SubSkill1Id => Cells[27];
    internal string SubSkill2Id => Cells[28];
}
