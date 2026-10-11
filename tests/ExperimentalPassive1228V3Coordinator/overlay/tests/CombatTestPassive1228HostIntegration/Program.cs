using System.Security.Cryptography;
using System.Text.Json;

// Private QA executable, not a production CLI. Each case group is a separate
// process with a fresh private report directory. No "all" or default group.
if (args.Length != 6 || args[5] is not ("historical" or "multiowner" or "near-capacity"))
{
    Console.Error.WriteLine("USAGE: COMPOSED_SOURCE_ROOT MAPS_PAK FRESH_PRIVATE_REPORT_DIRECTORY HISTORICAL_R6_SAVE NEAR_CAPACITY_R5_SAVE GROUP[historical|multiowner|near-capacity]");
    return 2;
}
string root = Path.GetFullPath(args[0]), maps = Path.GetFullPath(args[1]);
string report = Path.GetFullPath(args[2]), historical = Path.GetFullPath(args[3]);
string nearCapacity = Path.GetFullPath(args[4]), group = args[5];
if (Directory.Exists(report) || File.Exists(report))
{
    Console.Error.WriteLine("FAIL fresh_private_report_directory_required"); return 2;
}
Directory.CreateDirectory(report);
int checks = 0;
string current = "coordinator_initialization";
List<string> labels = [];
void Step(string label) => current = label;
void Check(bool okay, string label)
{
    current = label;
    if (!okay) throw new InvalidOperationException(label);
    if (labels.Contains(label, StringComparer.Ordinal)) throw new InvalidOperationException("duplicate_test_label");
    labels.Add(label); checks++; Console.WriteLine("PASS " + label);
}
void WriteResult(bool success) => File.WriteAllText(Path.Combine(report, "RESULT.json"),
    JsonSerializer.Serialize(new
    {
        schemaVersion = 2, group, suiteComplete = false, success, checks, labels, lastCheckLabel = current,
        scope = "coordinator-original-inprocess-source-and-exact-historical-copy",
        historicalSha256 = group == "historical" ? CoordinatorCases.HistoricalSha256 : null,
        historicalBytes = group == "historical" ? (int?)CoordinatorCases.HistoricalBytes : null,
        nearCapacityInputSha256 = group == "near-capacity" ? CoordinatorCases.NearCapacitySha256 : null,
        nearCapacityInputBytes = group == "near-capacity" ? (int?)CoordinatorCases.NearCapacityBytes : null,
        nearCapacityInputOriginalRunWasPass = group == "near-capacity" ? (bool?)false : null,
        actualTcp = false, actualAuthentication = false, clientIntegrated = false,
        historicalInputReplayedAsFreshGameplay = false,
        multiownerSource = group == "multiowner" ? "original-creation-setup-and-selection-within-this-fresh-report-then-cold-reopen" : null,
        fabricatedDamage = false
    }, new JsonSerializerOptions { WriteIndented = true }));
try
{
    switch (group)
    {
        case "historical":
        {
            Step("historical_input_identity");
            var original = File.ReadAllBytes(historical);
            Check(original.Length == CoordinatorCases.HistoricalBytes &&
                Convert.ToHexString(SHA256.HashData(original)).ToLowerInvariant() == CoordinatorCases.HistoricalSha256,
                "historical_exact_input_identity");
            try { CoordinatorCases.RunHistorical(root, maps, report, historical, Check, Step); }
            finally
            {
                if (!File.ReadAllBytes(historical).AsSpan().SequenceEqual(original))
                    throw new InvalidOperationException("historical_source_was_modified");
            }
            Check(File.ReadAllBytes(historical).AsSpan().SequenceEqual(original), "historical_source_remains_byte_identical");
            break;
        }
        case "multiowner":
        {
            CoordinatorCases.RunMultiowner(root, maps, report, Check, Step);
            break;
        }
        case "near-capacity":
        {
            Step("near_capacity_input_identity");
            var original = File.ReadAllBytes(nearCapacity);
            Check(original.Length == CoordinatorCases.NearCapacityBytes &&
                Convert.ToHexString(SHA256.HashData(original)).ToLowerInvariant() == CoordinatorCases.NearCapacitySha256,
                "near_capacity_exact_R5_timeout_input_identity");
            try { CoordinatorCases.RunNearCapacity(root, maps, report, nearCapacity, Check, Step); }
            finally
            {
                if (!File.ReadAllBytes(nearCapacity).AsSpan().SequenceEqual(original))
                    throw new InvalidOperationException("near_capacity_source_was_modified");
            }
            Check(File.ReadAllBytes(nearCapacity).AsSpan().SequenceEqual(original), "near_capacity_R5_source_remains_byte_identical");
            break;
        }
    }
    WriteResult(true); Console.WriteLine("PASS coordinator_case"); return 0;
}
catch (Exception error)
{
    // Raw exception messages/stack traces may include private paths and details.
    // Keep them out of stdout, stderr and the sanitized public result payload.
    File.WriteAllText(Path.Combine(report, "PRIVATE_FAILURE.txt"), error.ToString());
    WriteResult(false); Console.Error.WriteLine("FAIL " + current); return 1;
}
