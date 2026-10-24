using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared.SourceSkills;

// Configuration integrity assertions only; never instantiate gameplay services.
internal static class ParameterIntegrity
{
    internal static void Verify(SkillConfigurationCoverage coverage)
    {
        var index = coverage.Parameters;
        int fields = 0, scripts = 0, costs = 0, emptyScripts = 0;
        foreach (var row in index.Rows)
        {
            var source = coverage.Require(row.SourceSkillId);
            foreach (var f in source.GetProperty("fields").EnumerateArray())
            {
                var field = row.Field(f.GetProperty("columnIndex").GetInt32());
                Check(field.Raw == f.GetProperty("raw").GetString(), "raw_field"); fields++;
                if (field.Name.Length > 0) Check(row.Field(field.Name) == field, "named_field");
            }
            Check(row.DefaultAttributes.Count == 4 && row.DefaultAttributes.All(a => a.Attribute.ColumnIndex == 46 + a.Slot * 2 && a.Value.ColumnIndex == 47 + a.Slot * 2), "attribute_slots");
            foreach (var script in row.Scripts)
            {
                if (script.RawPath.Length == 0) { emptyScripts++; continue; }
                Check(index.ReferencesToScript(script.RawPath).Contains(script), "script_reverse_reference"); scripts++;
            }
            foreach (var cost in row.ConfiguredCosts)
            {
                var level = row.AtLevel(cost.Level);
                Check(level.Cost == cost && level.CostStatus == SkillParameterCapability.ExistingBoundedCostRecord, "cost_exact_level"); costs++;
            }
            Check(row.AtLevel(0).LevelStatus == SkillParameterCapability.InvalidLevel && row.AtLevel(0).Cost is null, "zero_level");
            if (row.MaximumLevel is int maximum)
            {
                if (maximum < int.MaxValue) Check(row.AtLevel(maximum + 1).LevelStatus == SkillParameterCapability.InvalidLevel && row.AtLevel(maximum + 1).Cost is null, "above_maximum");
                if (row.ConfiguredCosts.All(c => c.Level != maximum)) Check(row.AtLevel(maximum).CostStatus == SkillParameterCapability.Unsupported && row.AtLevel(maximum).Cost is null, "missing_cost_not_free");
            }
            var query = row.AtLevel(1);
            Check(!query.GrantsRuntimeAdmission && query.ScriptEvaluation == SkillParameterCapability.Unsupported && query.TargetExecution == SkillParameterCapability.Unsupported && query.EffectExecution == SkillParameterCapability.Unsupported, "no_execution_admission");
        }
        foreach (var path in index.NonEmptyScriptPaths)
            foreach (var reference in index.ReferencesToScript(path))
                Check(index.Require(reference.SourceSkillId).Field(reference.ColumnIndex).Raw == path, "script_forward_binding");
        Check(index.ReferencesToScript("").Count == 0 && index.ReferencesToScript("not-a-source-path").Count == 0, "no_script_fallback");
        Check(fields == 2895 * 61 && costs == 26 && costs == index.ConfiguredCostRecordCount, "coverage");
        Reject(coverage, d => d["skills"]![0]!["maxLevel"] = 999, "skill_parameter_maximum_binding");
        Reject(coverage, d => d["skills"]![0]!["costs"]!["levelScript"] = "invented.lua", "skill_parameter_script_binding");
        Reject(coverage, d => d["coverage"]!["configuredCostRecords"] = 27, "skill_parameter_cost_count");
        Reject(coverage, d => d["columns"]![11] = "UnknownTarget", "skill_parameter_columns");
        Reject(coverage, d => d["skills"]!.AsArray().First(r => r!["costs"]!["configuredLevels"]!.AsArray().Count > 0)!["costs"]!["configuredLevels"]![0]!["tableLine"] = 1, "skill_parameter_cost_provenance");
        Reject(coverage, d => d["skills"]!.AsArray().First(r => r!["costs"]!["configuredLevels"]!.AsArray().Count > 0)!["costs"]!["configuredLevels"]![0]!["cost"]!["amount"] = -1, "skill_parameter_cost_value");
        Console.WriteLine(JsonSerializer.Serialize(new { status = "PARAMETER_INDEX_SCHEMA_INTEGRITY_PASS", rows = index.Rows.Count, rawFields = fields,
            scriptReferences = scripts, emptyScriptCells = emptyScripts, distinctNonEmptyScriptPaths = index.NonEmptyScriptPaths.Count,
            boundedCostRecords = costs, negativeSchemaCases = 6, luaExecuted = false, runtimeAdmissionChanged = false, gameplayTestsRun = false }));
    }
    private static void Check(bool value, string reason) { if (!value) throw new InvalidDataException("parameter_integrity_" + reason); }
    private static void Reject(SkillConfigurationCoverage coverage, Action<JsonNode> mutate, string expected)
    {
        var node = JsonNode.Parse(coverage.Document.GetRawText())!; mutate(node);
        byte[] data = JsonSerializer.SerializeToUtf8Bytes(node);
        // Deliberately re-pin mutated input to verify structural validation, independently of digest rejection.
        try { SkillConfigurationCoverage.Load(new MemoryStream(data), SHA256.HashData(data)); }
        catch (InvalidDataException e) when (e.Message == expected) { return; }
        throw new InvalidDataException("parameter_integrity_expected_rejection_" + expected);
    }
}
