using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
using Jianxia2.Client.Business;

string mode = args.SingleOrDefault() ?? "original";
if (mode is not ("original" or "eight-variants" or "upper-boundary")) throw new ArgumentException("mode");
var manifestPath = Path.Combine(AppContext.BaseDirectory, "config/runtime-skill-costs.json");
var original = JsonNode.Parse(File.ReadAllText(manifestPath))!.AsObject();
int checks = 0;
void Check(bool condition, string label) { if (!condition) throw new Exception(label); checks++; }
int[] changedIds = [2374, 110, 107, 2336, 2337, 2367, 116, 722];
var selected = original.DeepClone().AsObject();
if (mode != "original")
{
    selected["sourceProfile"] = "NEW-test-variant";
    foreach (var node in selected["rows"]!.AsArray())
    {
        var row = node!.AsObject(); var cost = row["cost"]!;
        int id = row["sourceSkillId"]!.GetValue<int>();
        if (mode == "eight-variants" && changedIds.Contains(id)) cost["amount"] = cost["amount"]!.GetValue<int>() + 1;
        if (mode == "upper-boundary") cost["amount"] = cost["consumerKind"]!.GetValue<string>() switch { "mp" => 1000000, "gas" => 10, "aggregated_qi" => 3, _ => throw new Exception("kind") };
    }
}
// Parse-only presentation fixtures do not attest altered source bytes or authorize host casts.
var fixture = Path.Combine(AppContext.BaseDirectory, "presentation-" + mode + ".json");
File.WriteAllText(fixture, selected.ToJsonString());
MobileSkillRuntimeConfiguration.InitializeFromFile(fixture);
using var stream = typeof(MobileSkillRuntimeConfiguration).Assembly.GetManifestResourceStream("MobileSkillRuntime.ExecutionTemplates")!;
using var templates = JsonDocument.Parse(stream);
var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
var definitions = templates.RootElement.GetProperty("rows").EnumerateArray().Select(row =>
    MobileSkillCostDomains.Upgrade(row.GetProperty("standard").Deserialize<MobileBladeActionDefinition>(options)!)).ToArray();
MobileTumoDemoView View(MobileBladeActionDefinition definition) => new(true, definitions, definition.DisplaySkillId, "", 1000000,
    true, true, true, true, "target", false, false, "", RootCombat: true);
foreach (var row in MobileSkillRuntimeConfiguration.Current.Rows)
{
    var definition = definitions.Single(d => d.SourceSkillId == row.SourceSkillId);
    var view = View(definition);
    string label = row.Cost.ConsumerKind switch { "mp" => "内力", "gas" => "Gas", "aggregated_qi" => "聚气", _ => throw new Exception("kind") };
    string expected = "消耗" + label + row.Cost.Amount;
    Check(view.CostText == expected, $"cost owner {row.SourceSkillId}");
    Check(view.SupportText.StartsWith(expected + "；", StringComparison.Ordinal), $"support uses admitted cost {row.SourceSkillId}");
    Check(!view.SupportText.Contains("MP"), $"no stale MP literal {row.SourceSkillId}");
    Check(!view.Ready, "presentation does not grant submit readiness");
    var unknown = view with { SourceKnown = false };
    Check(!unknown.SupportText.Contains(expected) && !unknown.Ready, "unknown catalog has no remembered cost");
    var missing = view with { SelectedDisplaySkillId = -1 };
    Check(!missing.SupportText.Contains(expected) && !missing.Ready, "missing selection has no remembered cost");
    var unsupported = definition with { DefinitionId = "unregistered-cost", ManaCost = 0 };
    var invalid = view with { Definitions = new[] { unsupported } };
    Check(invalid.CostText == "技能消耗待服务器确认" && !invalid.Ready && !invalid.SupportText.Contains(expected), "unsupported definition cannot advertise known cost");
    var pending = view with { Pending = true, PendingDefinitionId = definition.DefinitionId };
    Check(pending.SupportText == view.SupportText && !pending.Ready, "pending preserves data without enabling cast");
}
// Invalid amount fixtures must fail the real configuration parser, not a test-only gate.
foreach (var row in original["rows"]!.AsArray())
foreach (int amount in new[] { 0, -1, row!["cost"]!["consumerKind"]!.GetValue<string>() switch { "mp" => 1000001, "gas" => 11, _ => 4 } })
{
    var invalid = original.DeepClone().AsObject(); invalid["sourceProfile"] = "NEW-test-variant";
    invalid["rows"]!.AsArray().Single(r => r!["sourceSkillId"]!.GetValue<int>() == row!["sourceSkillId"]!.GetValue<int>())!["cost"]!["amount"] = amount;
    bool rejected = false;
    try { MobileSkillRuntimeConfiguration.Parse(System.Text.Encoding.UTF8.GetBytes(invalid.ToJsonString())); }
    catch (InvalidDataException) { rejected = true; }
    Check(rejected, "zero/negative/overmaximum configuration rejected");
}
var legacy = templates.RootElement.GetProperty("rows")[0].GetProperty("standard").Deserialize<MobileBladeActionDefinition>(options)!;
var demo = View(legacy) with { RootCombat = false, Definitions = new[] { legacy } };
Check(!demo.SupportText.StartsWith("消耗", StringComparison.Ordinal), "non-root support scope unchanged");
Console.WriteLine($"PASS MobileSkillCostPresentation mode={mode}; {checks} checks; 26 real admitted L1 definitions; no host/source execution");

namespace Jianxia2.Client.Networking.MobileBootstrap
{
    // Value-only transport projection. Shared admission and production view are real.
    public readonly record struct MobileBladeCooldownSnapshot(bool Known, bool ClockValid, long RemainingMs, int DurationMs);
}
