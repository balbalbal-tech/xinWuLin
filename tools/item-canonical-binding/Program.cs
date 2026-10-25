using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.SourceItems;

// Configuration parsing and identity checks only; no grant/equip/use handler is invoked.
if (args.Length != 2) throw new ArgumentException("Usage: ItemCanonicalBinding <repository-root> <verified-source-directory>");
string root = Path.GetFullPath(args[0]), sourceRoot = Path.GetFullPath(args[1]);
string policyPath = Path.Combine(root, "server-business/Online/SourceItems/Resources/source-item-capabilities.json");
byte[] policy = File.ReadAllBytes(policyPath);
string policyHash = SourceItemCatalog.Digest(policy);
using var parsed = JsonDocument.Parse(policy);
var sources = parsed.RootElement.GetProperty("sources").EnumerateArray().ToDictionary(
    table => table.GetProperty("sourcePath").GetString()!,
    table => File.ReadAllBytes(Path.Combine(sourceRoot, table.GetProperty("sourcePath").GetString()!)));
var configuration = SourceItemConfiguration.Current;
var legacy = SourceItemCatalog.Load(policy, policyHash, sources);
var canonical = SourceItemCatalog.LoadFromConfiguration(policy, policyHash, configuration);
string legacySnapshot = Snapshot(legacy), canonicalSnapshot = Snapshot(canonical);
Check(legacySnapshot == canonicalSnapshot, "complete_catalog_parity");
Check(canonical.FullConfiguration == configuration, "canonical_binding");
Check(canonical.Grants.Count == 2 && canonical.Grants.Values.Count(d => d.CanEquip) == 1 &&
    canonical.Grants.Values.All(d => !d.CanUse && !d.HasExecutableCombatStats), "unchanged_capabilities");
int duplicateGroups = canonical.Rows.Where(row => row.Key.HasValue).GroupBy(row => row.Key).Count(group => group.Count() > 1);
Check(duplicateGroups == legacy.Rows.Where(row => row.Key.HasValue).GroupBy(row => row.Key).Count(group => group.Count() > 1), "duplicate_preservation");
Check(canonical.Rows.Where(row => row.Origin.SourcePath == "settings/item/other.txt").All(row => row.Origin.PhysicalLine != 7849) &&
    canonical.Rows.Any(row => row.Origin.SourcePath == "settings/item/other.txt" && row.Origin.PhysicalLine == 7850), "empty_physical_line_preserved");
int rejected = 0;
void Reject(Action action, string code)
{
    try { action(); }
    catch (InvalidDataException e) when (e.Message == code) { rejected++; return; }
    throw new InvalidDataException("expected_rejection:" + code);
}
byte[] MutatePolicy(Action<JsonObject> action)
{
    var value = JsonNode.Parse(policy)!.AsObject(); action(value);
    return Encoding.UTF8.GetBytes(value.ToJsonString());
}
void RejectPolicy(Action<JsonObject> action, string code)
{
    byte[] value = MutatePolicy(action);
    Reject(() => SourceItemCatalog.LoadFromConfiguration(value, SourceItemCatalog.Digest(value), configuration), code);
}
Reject(() => SourceItemCatalog.LoadFromConfiguration(policy, new string('0', 64), configuration), "source_item_policy_hash");
RejectPolicy(p => p["commit"] = new string('0', 40), "source_item_configuration_authority");
RejectPolicy(p => p["sources"]![0]!["bytes"] = 1, "source_item_configuration_table_identity");
RejectPolicy(p => p["sources"]![0]!["sha256"] = new string('0', 64), "source_item_configuration_table_identity");
RejectPolicy(p => p["sources"]![0]!["gitBlob"] = new string('0', 40), "source_item_configuration_table_identity");
RejectPolicy(p => p["sources"]![0]!["headerSha256"] = new string('0', 64), "source_item_header_identity");
RejectPolicy(p => p["grants"]![0]!["rowSha256"] = new string('0', 64), "source_item_grant_row_identity_or_ambiguity");
RejectPolicy(p => p["grants"]![0]!["quantity"] = 2, "source_item_capability_unsupported");
RejectPolicy(p => p["grants"]![0]!["capabilities"]!.AsArray().Add("use"), "source_item_capability_unsupported");
RejectPolicy(p => p["grants"]![0]!["equipment"]!["nativeSlot"] = 1, "source_equipment_qualification_or_mechanism_unsupported");
RejectPolicy(p => p["sources"]![0]!["sourcePath"] = "settings/item/item_use_add.ini", "source_item_configuration_table_identity");
// Synthetic trusted schema fixtures exercise ambiguity and field boundaries; shipping still
// authenticates the unchanged embedded manifest/chunks/expanded-document SHA-256 pins.
SourceItemConfiguration MutateConfiguration(Action<JsonObject> action)
{
    var value = JsonNode.Parse(configuration.Document.GetRawText())!.AsObject(); action(value);
    byte[] bytes = Encoding.UTF8.GetBytes(value.ToJsonString());
    return SourceItemConfiguration.Load(new MemoryStream(bytes), System.Security.Cryptography.SHA256.HashData(bytes));
}
JsonObject Weapon(JsonObject value) => value["tables"]!.AsArray().Select(t => t!.AsObject())
    .Single(t => t["sourcePath"]!.GetValue<string>() == "settings/item/weapon.txt");
var duplicateConfiguration = MutateConfiguration(value => {
    var table = Weapon(value);
    var row = table["rows"]!.AsArray().Select(r => r!.AsObject()).First(r =>
        r["sourceKey"] is JsonObject key && key["particular"]!.GetValue<int>() != 10015);
    row["cells"]![1] = "0"; row["cells"]![2] = "0"; row["cells"]![3] = "10015";
    row["sourceKey"] = JsonNode.Parse("{\"genre\":0,\"detail\":0,\"particular\":10015}");
});
Check(duplicateConfiguration.FindAll(new(0, 0, 10015)).Count >= 2, "fixture_keeps_duplicate_descriptors");
Reject(() => SourceItemCatalog.LoadFromConfiguration(policy, policyHash, duplicateConfiguration),
    "source_item_grant_row_identity_or_ambiguity");
var boundaryConfiguration = MutateConfiguration(value => Weapon(value)["rows"]![1]!["cells"]![20] = "synthetic\ncell");
Reject(() => SourceItemCatalog.LoadFromConfiguration(policy, policyHash, boundaryConfiguration),
    "source_item_configuration_cell_boundary");
// There are no original source files in this directory. Canonical loading must neither require
// them nor silently fall back to them; only the unchanged trusted capability policy is read.
string temporary = Path.Combine(Path.GetTempPath(), "item-canonical-schema-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(temporary);
try
{
    File.WriteAllBytes(Path.Combine(temporary, "source-item-capabilities.json"), policy);
    Check(Snapshot(SourceItemCatalog.LoadDirectory(temporary, policyHash, configuration)) == canonicalSnapshot,
        "canonical_directory_without_duplicate_original_files");
}
finally { Directory.Delete(temporary, recursive: true); }
Console.WriteLine(JsonSerializer.Serialize(new {
    status = "CANONICAL_ITEM_POLICY_SCHEMA_PARITY_PASS", rowCount = canonical.Rows.Count,
    grantDefinitions = canonical.Grants.Count, equipmentLocationDefinitions = canonical.Grants.Values.Count(d => d.CanEquip),
    duplicateGroups, completeCatalogSha256 = canonicalSnapshot, negativeSchemaCases = rejected,
    originalSourceBytes = sources.Values.Sum(b => b.Length), productionReadsDuplicateSourceFiles = false,
    runtimeAdmissionChanged = false, issuancePlanChanged = false, functionalRegressionExecuted = false
}));

static void Check(bool condition, string code) { if (!condition) throw new InvalidDataException(code); }
static string Snapshot(SourceItemCatalog catalog) => SourceItemCatalog.Digest(JsonSerializer.Serialize(new {
    catalog.Identity,
    rows = catalog.Rows.Select(row => new { row.Origin, row.Headers, row.Cells, row.Key, row.Diagnostic }),
    grants = catalog.Grants.Values.OrderBy(d => d.Key.Genre).ThenBy(d => d.Key.Detail).ThenBy(d => d.Key.Particular)
        .Select(d => new { d.Key, sourceIdentity = d.Row.Origin.Identity, d.PolicyIdentity, d.Identity,
            d.Name, d.Weight, d.RequiredLevelMetadata, d.SmallArtMetadata, d.LargeArtMetadata, d.Description,
            d.Quantity, d.NativeArgumentTail, d.SourceArgumentCount, d.CanGrant, d.CanShowInBag, d.Equipment,
            d.CapabilityText, d.CanEquip, d.CanUse, d.HasExecutableCombatStats })
}));
