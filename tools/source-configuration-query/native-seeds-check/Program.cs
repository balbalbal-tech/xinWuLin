using Jianxia2.BusinessHost;
using System.Text.Json;
using System.Text.Json.Serialization;

if (args.Length != 2) throw new ArgumentException("Expected configuration root and output JSON path");
string root = Path.GetFullPath(args[0]);
var catalog = SourceMonsterConfiguration.Load(new(Path.Combine(root, "source-monster-authoring/manifest.json"),
    "148cbf3fdc0df715fa1353407b3542b135065af55ea112dc336c4447a6b8ce1d",
    Path.Combine(root, "source-monster-unlinked/unlinked-components.v1.json.gz"),
    Path.Combine(root, "source-monster-unlinked/unlinked-components.v1.receipt.json"),
    "7246f7f2a5a516aa672bdcaf5bc7aecf88b5fde70f7b466ba35134e7004b0468"));
var duplicate = catalog.Templates.Values.Where(t => t.RawTemplateName.Length > 0)
    .GroupBy(t => t.RawTemplateName).Where(g => g.Count() > 1).OrderBy(g => g.Min(t => t.PhysicalLine)).First()
    .OrderBy(t => t.PhysicalLine).Take(2).ToArray();
var chosen = new[] { 2, 13, 48 }.Select(line => catalog.Templates.Values.Single(t => t.PhysicalLine == line))
    .Concat(duplicate).DistinctBy(t => t.SourceRowId).ToArray();
var cases = chosen.Select(t => new { key = t.SourceRowId, t.PhysicalLine, t.RawTemplateName,
    direct = SourceMonsterTemplateSeeds.ReadTemplate(catalog, t.SourceRowId) }).ToArray();
int checks = 0;
void Check(bool condition, string label) { checks++; if (!condition) throw new Exception(label); }
foreach (var c in cases)
{
    Check(c.direct.SourceRowId == c.key && c.direct.ImportedRowOwnershipChecked, "exact owned row");
    Check(!c.direct.RuntimeEnabled && !c.direct.CurrentActorValuesAvailable && !c.direct.OriginalTemplateLoadingEstablished, "source-only result");
    Check(c.direct.Fields.Count == 5 && c.direct.Fields.All(f => !f.RuntimeEnabled && !f.CurrentActorValueAvailable), "five disabled fields");
}
Check(cases.Single(c => c.PhysicalLine == 2).direct.NpcKind.InitialConsumerOperand is null, "unsupported source text remains unknown");
var intervals = cases.Single(c => c.PhysicalLine == 13).direct;
Check(intervals.AiProcessingInterval.InitialConsumerOperand == 9 && intervals.AttackSpeed.InitialConsumerOperand == 36 &&
    intervals.AiProcessingInterval.ActorDestinationOffset == 0xf14 && intervals.AttackSpeed.ActorDestinationOffset == 0xf18, "distinct interval seeds");
Check(duplicate.Length == 2 && duplicate[0].RawTemplateName == duplicate[1].RawTemplateName && duplicate[0].SourceRowId != duplicate[1].SourceRowId, "duplicate names retain separate exact identities");
string missing = "npcs:" + new string('0', 64) + ":48:" + new string('0', 64);
bool rejected = false;
try { _ = SourceMonsterTemplateSeeds.ReadTemplate(catalog, missing); } catch (InvalidDataException) { rejected = true; }
Check(rejected, "direct API refuses an unowned source key");
var ambiguous = catalog.Maps.Values.SelectMany(m => m.Placements).First(p => p.CandidateTemplateKeys.Count > 1);
Check(ambiguous.SelectedTemplateKey is null, "ambiguous placement has no selected template");
var output = new { status = "PASS", checks, cases,
    duplicateName = duplicate[0].RawTemplateName, duplicateKeys = duplicate.Select(t => t.SourceRowId).ToArray(),
    ambiguousPlacement = new { ambiguous.SourceGsMapId, ambiguous.OriginKey, ambiguous.CandidateTemplateKeys, ambiguous.SelectedTemplateKey },
    sourceRevision = catalog.SourceRevisionSha1, templateCount = catalog.Templates.Count,
    runtimeEnabled = false, currentActorEvaluated = false, aiPolicyEvaluated = false };
File.WriteAllText(args[1], JsonSerializer.Serialize(output, new JsonSerializerOptions
{ PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true, Converters = { new JsonStringEnumConverter() } }));
Console.WriteLine(JsonSerializer.Serialize(new { output.status, checks, selectedCases = cases.Length, ambiguousPlacementCandidates = ambiguous.CandidateTemplateKeys.Count }));
