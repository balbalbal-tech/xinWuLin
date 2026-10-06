using Jianxia2.BusinessHost.WantedCombat.Experience;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

if (args.Length != 1) throw new ArgumentException("repository-root required");
string repositoryRoot = Path.GetFullPath(args[0]);
string sourceRoot = Path.Combine(repositoryRoot, "server-business", "Online", "WantedCombat", "ExperienceSources");
string sourceFile = Path.Combine(sourceRoot, "settings", "uplevel.txt");
int checks = 0;
void Check(bool condition, string label)
{
    checks++;
    if (!condition) throw new Exception("ordinary_exp_check_failed:" + label);
}
void Throws<T>(Action action, string label, string? message = null) where T : Exception
{
    checks++;
    try { action(); }
    catch (T error)
    {
        if (message is null || error.Message.Contains(message, StringComparison.Ordinal)) return;
        throw new Exception("ordinary_exp_wrong_exception_message:" + label, error);
    }
    throw new Exception("ordinary_exp_missing_exception:" + label);
}

var catalog = OrdinaryExperienceCatalog.Load(sourceRoot);
byte[] original = File.ReadAllBytes(sourceFile);
Check(original.Length == 1383, "original_byte_length");
Check(Convert.ToHexString(SHA256.HashData(original)).Equals(
    "48253d936e687e54cc4c52d7e2f0ece05809a68f249178680cab5e43f8eb8511", StringComparison.OrdinalIgnoreCase), "original_sha256");
byte[] blobBytes = Encoding.ASCII.GetBytes("blob 1383\0").Concat(original).ToArray();
Check(Convert.ToHexString(SHA1.HashData(blobBytes)).Equals(
    "5bfe179827e1549ff43eb6aa71668dfb56fab64d", StringComparison.OrdinalIgnoreCase), "original_git_blob");
Check(catalog.Sha256 == OrdinaryExperienceCatalog.SourceSha256, "exposed_sha256");
Check(catalog.GitBlob == OrdinaryExperienceCatalog.SourceGitBlob, "exposed_git_blob");
Check(catalog.Rows.Count == 100 && catalog.StorageCap == 2_000_000_000L, "100_rows_and_storage_cap");
foreach (var row in catalog.Rows)
{
    Check(row.TargetLevel == row.SourceLine - 1, "physical_index_" + row.TargetLevel);
    Check(row.AdditionalBillions == 0 && row.ExperienceColumn == row.Threshold, "empty_additional_zero_" + row.TargetLevel);
    Check(catalog.Threshold(row.TargetLevel) == row.Threshold, "threshold_index_" + row.TargetLevel);
}
foreach (var (level, threshold, potential) in new (int, long, long)[]
{
    (1, 0, 0), (2, 10, 3), (3, 20, 3), (9, 643, 3), (10, 965, 4),
    (30, 28_237, 6), (31, 32_049, 6), (70, 9_777_590, 10),
    (80, 35_000_000, 11), (81, 196_094_689, 11), (86, 411_865_844, 11),
    (87, 477_764_379, 11), (90, 745_740_509, 12), (98, 1_950_000_000, 12), (99, 1_950_000_000, 12)
})
{
    Check(catalog.Threshold(level) == threshold, "independent_threshold_" + level);
    Check(catalog.Potential(level) == potential, "independent_potential_" + level);
}
Check(catalog.Rows[99].Potential == 0, "row100_retained_as_source_data");
foreach (int level in new[] { int.MinValue, -1, 0, 101, int.MaxValue })
    Throws<ArgumentOutOfRangeException>(() => catalog.Threshold(level), "threshold_range_" + level);
foreach (int level in new[] { int.MinValue, -1, 0, 100, 101, int.MaxValue })
    Throws<ArgumentOutOfRangeException>(() => catalog.Potential(level), "potential_range_" + level);
var list = (IList<OrdinaryExperienceRow>)catalog.Rows;
Check(list.IsReadOnly, "rows_are_readonly");
var modifiedRow = catalog.Rows[0] with { Threshold = 999 };
Throws<NotSupportedException>(() => list[0] = modifiedRow, "cannot_replace_row");
Throws<NotSupportedException>(() => list.Clear(), "cannot_clear_rows");
Check(catalog.Rows[0].Threshold == 0, "record_copy_does_not_mutate_catalog");

int goldenVectors = 0;
string fixturePath = Path.Combine(repositoryRoot, "tests", "WantedExperienceRules", "Fixtures", "native-static-golden-vectors.json");
using (var fixture = JsonDocument.Parse(File.ReadAllBytes(fixturePath)))
{
    Check(fixture.RootElement.GetProperty("evidenceKind").GetString()!.Contains("not executed original-GS", StringComparison.Ordinal),
        "fixture_is_static_expectation");
    foreach (var vector in fixture.RootElement.GetProperty("vectors").EnumerateArray())
    {
        string name = vector.GetProperty("name").GetString()!;
        JsonElement statedInput = vector.GetProperty("initial");
        bool hasGates = vector.TryGetProperty("awardGates", out JsonElement gates);
        int cap = hasGates && gates.TryGetProperty("globalLevelCap", out var capElement) ? capElement.GetInt32() : 0;
        bool predicate5 = hasGates && gates.TryGetProperty("predicate5", out var p5) && p5.GetBoolean();
        bool predicate6 = hasGates && gates.TryGetProperty("predicate6", out var p6) && p6.GetBoolean();
        foreach (var step in vector.GetProperty("steps").EnumerateArray())
        {
            JsonElement expected = step.GetProperty("expected");
            if (step.GetProperty("action").GetString() == "ModifyExp")
            {
                goldenVectors++;
                int level = statedInput.GetProperty("level").GetInt32();
                long before = statedInput.GetProperty("exp").GetInt64();
                var actual = OrdinaryExperienceProjection.Apply(catalog, level, before,
                    step.GetProperty("award").GetDouble(), 0, predicate5, predicate6, cap);
                Check(actual.Before == before && actual.After == expected.GetProperty("exp").GetInt64(), name + ":balance");
                Check(actual.Level == level && actual.Level == expected.GetProperty("level").GetInt32(), name + ":unchanged_level");
                Check(actual.After == expected.GetProperty("returnExp").GetInt64(), name + ":wrapper_return");
                Check(actual.GateBlocked == !expected.GetProperty("actorExpWritten").GetBoolean(), name + ":gate_path");
                Check(actual.AppliedDelta == actual.After - actual.Before, name + ":applied_delta");
            }
            // These are supplied fixture inputs. This harness neither executes nor models LevelUp/ForbitLevelUp.
            statedInput = expected;
        }
    }
}
Check(goldenVectors == 20, "all_static_award_vectors_checked");

OrdinaryExperienceResult Apply(long before, double award, int cap = 0, bool p5 = false, bool p6 = false) =>
    OrdinaryExperienceProjection.Apply(catalog, 86, before, award, 0, p5, p6, cap);
var exact = Apply(477_675_627, 88_752);
Check(exact.After == catalog.Threshold(87) && exact.Level == 86 && !exact.GateBlocked, "wanted_exact_threshold");
Check(exact.RequestedDelta == 88_752 && exact.AppliedDelta == 88_752 && exact.Award == 88_752, "requested_and_applied_wanted_award");
Check(Apply(catalog.Threshold(87), 88_752).After == 477_853_131, "already_ready_accumulates");
var saturated = Apply(1_999_950_000, 88_752);
Check(saturated.After == 2_000_000_000 && saturated.RequestedDelta == 88_752 && saturated.AppliedDelta == 50_000,
    "storage_saturation_preserves_real_applied_delta");
Check(saturated.Code == OrdinaryExperienceProjection.StorageClampedCode && !saturated.GateBlocked, "saturation_is_not_gate_denial");
var capped = Apply(2_000_000_000, 88_752);
Check(capped.After == capped.Before && capped.AppliedDelta == 0 && !capped.GateBlocked &&
    capped.Code == OrdinaryExperienceProjection.StorageClampedCode, "already_capped_is_add_and_clamp_projection");

foreach (double award in new[] { double.Epsilon, 0.1, 0.9999999999999999 })
{
    var fraction = Apply(99, award);
    Check(fraction.After == 99 && fraction.RequestedDelta == 0 && fraction.AppliedDelta == 0 && fraction.Award == award,
        "subunit_fraction_actor_balance");
    Check(!fraction.GateBlocked && fraction.Code == OrdinaryExperienceProjection.FractionTruncatedCode,
        "subunit_fraction_is_not_gate_or_full_native_noop");
}
var truncated = Apply(99, 1.9);
Check(truncated.After == 100 && truncated.RequestedDelta == 1 && truncated.Award == 1.9, "fraction_truncation_not_rounding");
foreach (double award in new[] { 2_000_000_000d, 3_000_000_000d, double.MaxValue })
{
    var bounded = Apply(0, award);
    Check(bounded.After == 2_000_000_000 && bounded.RequestedDelta == 2_000_000_000 && bounded.Award == award,
        "finite_wrapper_clamp");
}

foreach (var (cap, p5, p6, blocked, code) in new[]
{
    (0, false, false, false, OrdinaryExperienceProjection.AppliedCode),
    (87, false, false, false, OrdinaryExperienceProjection.AppliedCode),
    (int.MaxValue, false, false, false, OrdinaryExperienceProjection.AppliedCode),
    (86, false, false, true, OrdinaryExperienceProjection.GlobalCapBlockedCode),
    (85, false, false, true, OrdinaryExperienceProjection.GlobalCapBlockedCode),
    (-1, false, false, true, OrdinaryExperienceProjection.GlobalCapBlockedCode),
    (int.MinValue, false, false, true, OrdinaryExperienceProjection.GlobalCapBlockedCode),
    (0, true, false, true, OrdinaryExperienceProjection.Predicate5BlockedCode),
    (0, false, true, true, OrdinaryExperienceProjection.Predicate6BlockedCode),
    (0, true, true, true, OrdinaryExperienceProjection.Predicate5BlockedCode),
    (86, true, true, true, OrdinaryExperienceProjection.GlobalCapBlockedCode),
    (87, false, true, true, OrdinaryExperienceProjection.Predicate6BlockedCode)
})
{
    var result = Apply(99, 88_752, cap, p5, p6);
    Check(result.GateBlocked == blocked && result.Code == code, "gate_status_and_native_order");
    Check(result.After == (blocked ? 99 : 88_851) && result.Level == 86, "gate_result_preserves_actual_actor");
    Check(result.RequestedDelta == 88_752 && result.AppliedDelta == (blocked ? 0 : 88_752), "gate_preserves_requested_delta");
}
Check(Apply(99, 0.5, 86).Code == OrdinaryExperienceProjection.GlobalCapBlockedCode,
    "gate_precedes_actor_fraction_projection");

for (int level = 1; level <= 99; level++)
{
    long next = catalog.Threshold(level + 1);
    var crossing = OrdinaryExperienceProjection.Apply(catalog, level, next - 1, 2, 0, false, false, 0);
    Check(crossing.Level == level && crossing.After == Math.Min(next + 1, catalog.StorageCap), "all_rows_threshold_crossing_" + level);
    Check(!crossing.GateBlocked, "no_threshold_gate_at_level_" + level);
    var maximum = OrdinaryExperienceProjection.Apply(catalog, level, catalog.StorageCap, double.MaxValue, 0, false, false, 0);
    Check(maximum.Level == level && maximum.After == catalog.StorageCap && maximum.AppliedDelta == 0 && !maximum.GateBlocked,
        "all_levels_storage_cap_without_level100_" + level);
}

foreach (double award in new[] { 0d, -0d, -1d, -double.MaxValue, double.NaN, double.PositiveInfinity, double.NegativeInfinity })
{
    Throws<ArgumentOutOfRangeException>(() => Apply(0, award), "unsupported_award", "outside_positive_projection_domain");
    Throws<ArgumentOutOfRangeException>(() => Apply(0, award, 86, true, true), "unsupported_award_is_not_native_gate_result",
        "outside_positive_projection_domain");
}
foreach (int selector in new[] { int.MinValue, -1, 1, 5, 6, int.MaxValue })
    Throws<NotSupportedException>(() => OrdinaryExperienceProjection.Apply(catalog, 86, 0, 1, selector, false, false, 0),
        "unsupported_selector", "outside_projection_domain");
foreach (int level in new[] { int.MinValue, -1, 0, 100, int.MaxValue })
    Throws<ArgumentOutOfRangeException>(() => OrdinaryExperienceProjection.Apply(catalog, level, 0, 1, 0, false, false, 0),
        "unsupported_actual_level", "outside_projection_domain");
foreach (long balance in new[] { long.MinValue, -1, 2_000_000_001, long.MaxValue })
    Throws<ArgumentOutOfRangeException>(() => Apply(balance, 1), "unsupported_balance", "outside_projection_domain");
Throws<ArgumentNullException>(() => OrdinaryExperienceProjection.Apply(null!, 86, 0, 1, 0, false, false, 0), "missing_catalog");
Throws<ArgumentException>(() => OrdinaryExperienceCatalog.Load(" "), "blank_root");
Throws<ArgumentNullException>(() => OrdinaryExperienceCatalog.Load(null!), "null_root");

string temporary = Path.Combine(Path.GetTempPath(), "wanted-experience-rules-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(Path.Combine(temporary, "settings"));
string temporaryFile = Path.Combine(temporary, "settings", "uplevel.txt");
try
{
    Throws<FileNotFoundException>(() => OrdinaryExperienceCatalog.Load(temporary), "missing_source_file");
    File.WriteAllBytes(temporaryFile, original);
    var detached = OrdinaryExperienceCatalog.Load(temporary);
    byte[] sameLengthMutation = original.ToArray();
    sameLengthMutation[50] ^= 1;
    Encoding gbk = Encoding.GetEncoding(936);
    foreach (var (label, altered) in new[]
    {
        ("same_length_mutation", sameLengthMutation),
        ("short_source", original[..^1]),
        ("empty_source", Array.Empty<byte>()),
        ("one_byte_over_bound", original.Concat(new byte[] { 0 }).ToArray()),
        ("oversized_source", new byte[1024 * 1024]),
        ("utf8_transcode", Encoding.UTF8.GetBytes(gbk.GetString(original))),
        ("crlf_normalization", gbk.GetBytes(gbk.GetString(original).Replace("\n", "\r\n", StringComparison.Ordinal)))
    })
    {
        File.WriteAllBytes(temporaryFile, altered);
        Throws<InvalidDataException>(() => OrdinaryExperienceCatalog.Load(temporary), label, "ordinary_exp_source_identity");
    }
    Check(detached.Threshold(87) == 477_764_379 && detached.Rows.Count == 100, "loaded_catalog_is_detached_from_later_disk_edits");
}
finally { Directory.Delete(temporary, true); }

Console.WriteLine(JsonSerializer.Serialize(new
{
    success = true,
    assertions = checks,
    staticModifyExpVectors = goldenVectors,
    sourceRows = catalog.Rows.Count,
    sourceSha256 = catalog.Sha256,
    scope = "pinned ordinary catalog and bounded managed actor-EXP projection; static expectations, no original GS, native execution, implicit/manual LevelUp, host or persistence"
}, new JsonSerializerOptions { WriteIndented = true }));
