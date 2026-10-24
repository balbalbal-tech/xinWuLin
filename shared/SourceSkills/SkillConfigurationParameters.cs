using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.Json;

namespace Jianxia2.Shared.SourceSkills;

// Configuration facts only. None of these statuses are cast/learn/render permissions.
public enum SkillParameterCapability { RawSourceOnly, ExistingBoundedCostRecord, Unsupported, InvalidLevel, UnknownMaximumLevel }
public sealed record SkillRawParameter(int ColumnIndex, string Name, string Raw, string Group);
public sealed record SkillScriptReference(int SourceSkillId, int ColumnIndex, string Field, string RawPath);
public sealed record SkillDefaultAttribute(int Slot, SkillRawParameter Attribute, SkillRawParameter Value);
public sealed record SkillConfiguredCost(int Level, string SourceKind, string SourceField, string ConsumerKind,
    int Amount, string Mechanism, JsonElement Provenance);
public sealed record SkillLevelConfiguration(int SourceSkillId, int RequestedLevel,
    SkillParameterCapability LevelStatus, SkillParameterCapability CostStatus, SkillConfiguredCost? Cost)
{
    public SkillParameterCapability ScriptEvaluation => SkillParameterCapability.Unsupported;
    public SkillParameterCapability TargetExecution => SkillParameterCapability.Unsupported;
    public SkillParameterCapability EffectExecution => SkillParameterCapability.Unsupported;
    public bool GrantsRuntimeAdmission => false;
}

public sealed class SkillParameterRow
{
    public int SourceSkillId { get; }
    public int? MaximumLevel { get; }
    public int SourceLine { get; }
    public string RawRowSha256 { get; }
    public IReadOnlyList<SkillRawParameter> Fields { get; }
    public IReadOnlyList<SkillDefaultAttribute> DefaultAttributes { get; }
    public IReadOnlyList<SkillScriptReference> Scripts { get; }
    public IReadOnlyList<SkillConfiguredCost> ConfiguredCosts { get; }
    internal SkillParameterRow(int id, int? maximum, int sourceLine, string hash, SkillRawParameter[] fields,
        SkillConfiguredCost[] costs)
    {
        SourceSkillId = id; MaximumLevel = maximum; SourceLine = sourceLine; RawRowSha256 = hash;
        Fields = Array.AsReadOnly(fields); ConfiguredCosts = Array.AsReadOnly(costs);
        DefaultAttributes = Array.AsReadOnly(Enumerable.Range(0, 4)
            .Select(i => new SkillDefaultAttribute(i + 1, fields[48 + i * 2], fields[49 + i * 2])).ToArray());
        // Preserve empty paths and spelling. This never opens or resolves a filesystem path.
        Scripts = Array.AsReadOnly(new[] {46, 47}.Select(i => new SkillScriptReference(id, i, fields[i].Name, fields[i].Raw)).ToArray());
    }
    public SkillRawParameter Field(int index) => index >= 0 && index < Fields.Count
        ? Fields[index] : throw new ArgumentOutOfRangeException(nameof(index));
    public SkillRawParameter Field(string exactName)
    {
        if (string.IsNullOrEmpty(exactName)) throw new ArgumentException("unnamed_fields_require_column_index", nameof(exactName));
        return Fields.SingleOrDefault(f => f.Name == exactName) ?? throw new KeyNotFoundException("skill_parameter_field_unknown");
    }
    public IReadOnlyList<SkillRawParameter> Group(string exactGroup) =>
        Array.AsReadOnly(Fields.Where(f => f.Group == exactGroup).ToArray());
    public SkillLevelConfiguration AtLevel(int level)
    {
        var status = level < 1 || (MaximumLevel.HasValue && level > MaximumLevel.Value)
            ? SkillParameterCapability.InvalidLevel : MaximumLevel.HasValue
                ? SkillParameterCapability.RawSourceOnly : SkillParameterCapability.UnknownMaximumLevel;
        // No clamping, interpolation, nearest-level fallback, or missing=free behavior.
        var cost = status == SkillParameterCapability.RawSourceOnly ? ConfiguredCosts.SingleOrDefault(c => c.Level == level) : null;
        return new(SourceSkillId, level, status, cost is null ? SkillParameterCapability.Unsupported : SkillParameterCapability.ExistingBoundedCostRecord, cost);
    }
}

public sealed class SkillConfigurationParameters
{
    private readonly IReadOnlyDictionary<int, SkillParameterRow> rows;
    private readonly IReadOnlyDictionary<string, IReadOnlyList<SkillScriptReference>> scripts;
    public IReadOnlyCollection<SkillParameterRow> Rows { get; }
    public IReadOnlyList<string> NonEmptyScriptPaths { get; }
    public int ConfiguredCostRecordCount { get; }
    private SkillConfigurationParameters(Dictionary<int, SkillParameterRow> result)
    {
        rows = new ReadOnlyDictionary<int, SkillParameterRow>(result);
        Rows = Array.AsReadOnly(result.Values.OrderBy(r => r.SourceSkillId).ToArray());
        scripts = new ReadOnlyDictionary<string, IReadOnlyList<SkillScriptReference>>(Rows.SelectMany(r => r.Scripts)
            .Where(s => s.RawPath.Length != 0).GroupBy(s => s.RawPath, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<SkillScriptReference>)Array.AsReadOnly(g.OrderBy(s => s.SourceSkillId).ThenBy(s => s.ColumnIndex).ToArray()), StringComparer.Ordinal));
        NonEmptyScriptPaths = Array.AsReadOnly(scripts.Keys.OrderBy(s => s, StringComparer.Ordinal).ToArray());
        ConfiguredCostRecordCount = Rows.Sum(r => r.ConfiguredCosts.Count);
    }
    public SkillParameterRow Require(int sourceSkillId) => rows.TryGetValue(sourceSkillId, out var row)
        ? row : throw new KeyNotFoundException("skill_parameter_source_unknown");
    public IReadOnlyList<SkillScriptReference> ReferencesToScript(string exactRawPath) =>
        scripts.TryGetValue(exactRawPath, out var references) ? references : Array.Empty<SkillScriptReference>();
    internal static SkillConfigurationParameters Build(JsonElement document)
    {
        var columns = document.GetProperty("columns").EnumerateArray().Select(c => c.GetString()!).ToArray();
        // Exact pinned GS schema, including its Missle spelling and two unnamed fields.
        string[] expected = "ID|Name|MaxLevel|Faction|Route|Series|ExtraSeries|Type|Style1|Style2|DamageType|TargetType|WeaponLimit|HorseLimit|MoveType|CastInCity|CastInLeftKey|UseAR|Retrusive|FormerSkillID|FollowingSkillID|FollowingSkillBurstMode|FollowingSkillTargetType|NextSkillID|NextSkillWaitTime|MissleID|MissleWaitTime|SubSkill1ID|SubSkill2ID|PoisonFlag|PoisonSeries|MisslesForm|MissleReferenceFrame|MissleGenerateOrder|MissleRelativePosType|MissleGenerateData|MissleClientOnly|MissleStopWhenMove|ValidObject|UseRange|EffectRadius|BurstTime|BurstSpeed|AnkyloseTime|AnkyloseSpeed|MissleNum|LvlSetScript|LevelUpScript|DefaultAttrib1|DefaultValue1|DefaultAttrib2|DefaultValue2|DefaultAttrib3|DefaultValue3|DefaultAttrib4|DefaultValue4|PersistTimeEnhanceCoefficient|PersistTimeUpperLimitSec|SpecialStateLimit||".Split('|');
        if (!columns.SequenceEqual(expected)) throw new InvalidDataException("skill_parameter_columns");
        var groups = Enumerable.Repeat("unnamed", 61).ToArray(); var assigned = new HashSet<int>();
        foreach (var group in document.GetProperty("fieldGroups").EnumerateObject())
            foreach (var item in group.Value.EnumerateArray())
            {
                int index = item.GetInt32();
                if (index < 0 || index >= 59 || !assigned.Add(index)) throw new InvalidDataException("skill_parameter_group_binding");
                groups[index] = group.Name;
            }
        if (assigned.Count != 59) throw new InvalidDataException("skill_parameter_group_coverage");
        var result = new Dictionary<int, SkillParameterRow>();
        foreach (var r in document.GetProperty("skills").EnumerateArray())
        {
            int id = r.GetProperty("sourceSkillId").GetInt32(), line = r.GetProperty("sourceLine").GetInt32();
            string hash = r.GetProperty("rawRowSha256").GetString()!;
            var fields = r.GetProperty("fields").EnumerateArray().OrderBy(f => f.GetProperty("columnIndex").GetInt32())
                .Select(f => { int i = f.GetProperty("columnIndex").GetInt32(); return new SkillRawParameter(i, columns[i], f.GetProperty("raw").GetString()!, groups[i]); }).ToArray();
            if (fields[0].Raw != id.ToString(CultureInfo.InvariantCulture) || fields[1].Raw != r.GetProperty("name").GetString()) throw new InvalidDataException("skill_parameter_identity");
            int? maximum = fields[2].Raw.Length == 0 ? null : int.TryParse(fields[2].Raw, NumberStyles.None, CultureInfo.InvariantCulture, out int n) && n > 0 ? n : throw new InvalidDataException("skill_parameter_maximum");
            int? declared = r.GetProperty("maxLevel").ValueKind == JsonValueKind.Null ? null : r.GetProperty("maxLevel").GetInt32();
            if (maximum != declared) throw new InvalidDataException("skill_parameter_maximum_binding");
            var costConfig = r.GetProperty("costs");
            if (costConfig.GetProperty("levelScript").GetString() != fields[46].Raw || costConfig.GetProperty("levelUpScript").GetString() != fields[47].Raw || costConfig.GetProperty("missingLevels").GetString() != "unsupported-not-zero-not-inferred") throw new InvalidDataException("skill_parameter_script_binding");
            var costs = new List<SkillConfiguredCost>(); var levels = new HashSet<int>();
            foreach (var c in costConfig.GetProperty("configuredLevels").EnumerateArray())
            {
                int level = c.GetProperty("level").GetInt32(); var source = c.GetProperty("source"); var cost = c.GetProperty("cost");
                if (c.GetProperty("sourceSkillId").GetInt32() != id || c.GetProperty("tableLine").GetInt32() != line || c.GetProperty("tableLineSha256").GetString() != hash || !maximum.HasValue || level < 1 || level > maximum.Value || !levels.Add(level) ||
                    !Hex(source.GetProperty("gitBlob").GetString(),40) || !Hex(source.GetProperty("sha256").GetString(),64) || source.GetProperty("bytes").GetInt32() <= 0 || string.IsNullOrWhiteSpace(source.GetProperty("upstreamPath").GetString())) throw new InvalidDataException("skill_parameter_cost_provenance");
                string kind = cost.GetProperty("sourceKind").GetString()!, field = cost.GetProperty("sourceField").GetString()!, consumer = cost.GetProperty("consumerKind").GetString()!, mechanism = c.GetProperty("mechanism").GetString()!;
                int amount = cost.GetProperty("amount").GetInt32();
                if (amount < 0 || string.IsNullOrWhiteSpace(kind) || string.IsNullOrWhiteSpace(field) || string.IsNullOrWhiteSpace(consumer) || string.IsNullOrWhiteSpace(mechanism)) throw new InvalidDataException("skill_parameter_cost_value");
                costs.Add(new(level, kind, field, consumer, amount, mechanism, c.Clone()));
            }
            if (costConfig.GetProperty("status").GetString() != (costs.Count == 0 ? "unsupported-no-configured-cost-record" : "existing-bounded-configured-levels-only")) throw new InvalidDataException("skill_parameter_cost_status");
            result.Add(id, new(id, maximum, line, hash, fields, costs.OrderBy(c => c.Level).ToArray()));
        }
        var catalog = new SkillConfigurationParameters(result);
        if (catalog.ConfiguredCostRecordCount != document.GetProperty("coverage").GetProperty("configuredCostRecords").GetInt32()) throw new InvalidDataException("skill_parameter_cost_count");
        return catalog;
    }
    private static bool Hex(string? value, int size) => value?.Length == size && value.All(char.IsAsciiHexDigit);
}
