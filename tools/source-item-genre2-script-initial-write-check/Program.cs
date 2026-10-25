using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.BusinessHost.CombatTestItems;

// Pure configuration checks. Never enters Host, Lua, original binary, RNG or gameplay state.
var canonical = SourceItemConfiguration.Current;
if (args is ["--baseline"])
{
    Console.WriteLine(JsonSerializer.Serialize(StableOutputSnapshot.Read(canonical), new JsonSerializerOptions { WriteIndented = true }));
    return;
}
if (args.Length != 2) throw new InvalidDataException("arguments_pins_and_baseline");
using var pins = JsonDocument.Parse(File.ReadAllBytes(args[0]));
int checks = 0;
void Check(bool pass, string code) { checks++; if (!pass) throw new InvalidDataException(code); }
void Reject(Action action, string reason)
{
    bool rejected = false;
    try { action(); } catch (InvalidDataException e) when (e.Message == reason) { rejected = true; }
    Check(rejected, "expected_rejection_" + reason);
}
string N<T>(T value) where T : IFormattable => value.ToString(null, CultureInfo.InvariantCulture);
string B(bool value) => value ? "true" : "false";
var before = StableOutputSnapshot.Read(canonical);
var baseline = JsonSerializer.Deserialize<StableOutputSnapshot.Snapshot>(File.ReadAllBytes(args[1]))!;
Check(before == baseline, "unchanged_actual_host_preprojection_baseline");
var config = SourceNativeItemGenre2ScriptInitialWriteConfiguration.Current;
Check(ReferenceEquals(config.Declarations, SourceNativeItemTemplateKeyConfiguration.Current), "exact_owner");
Check(config.Rows.Count == 11275 && config.CanonicalRows == 11239 && config.NativeOnlyRows == 36 && config.ExcludedDeclarations.Count == 19068, "cohort_counts");
Check(config.ExcludedDeclarations.Count(r => r.Status == SourceNativeItemDeclarationStatus.UnsupportedKeyFields) == 127, "unsupported_prelude_unchanged");
Check(config.Rows.Select(r => r.Declaration).SequenceEqual(config.Declarations.Rows.Where(r => r.Status == SourceNativeItemDeclarationStatus.DeclaredKey && r.ParsedInt32Tuple?.Genre == 2)), "initializer_and_physical_order");
using var digest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
foreach (var row in config.Rows)
{
    var d = row.Declaration; var f = row.Field; var key = d.ParsedInt32Tuple!.Value;
    Check(ReferenceEquals(config.ForDeclaration(d), row), "owned_reference_identity");
    Check(key.Genre == 2 && d.InitializerStoredKey!.Value.Genre == 2, "genre2_only");
    Check(f.AuthoredScriptFieldText == d.RawConfiguration.GetProperty("cells")[23].GetString(), "authored_text_unchanged");
    Check(f.PhysicalColumn == 24 && f.SourceEncoding == "gb18030" && f.TemplateOffset == 0x58 && f.ItemOffset == 0x574 && f.InitialStoredWidthBits == 32 && f.ProducerCallAddress == 0x78bc82, "native_offsets_width");
    Check(f.GetterCapacityBytes == 80 && f.MaximumPayloadBytes == 79 && !f.WasTruncated && f.RawByteCount <= 76 && f.RawBytesHex == f.TemplatePayloadBytesHex && f.TemplateCStringBytesHex == f.TemplatePayloadBytesHex + "00" && f.FirstNullByteOffset == f.RawByteCount, "exact_native_payload_terminator");
    bool empty = f.RawByteCount == 0;
    Check(f.HashCalled != empty && f.EmptyDefaultFallback == empty && f.GetterResult == (empty ? -1 : 1), "getter_empty_default_status_not_load_claim");
    Check(f.RawCopyBytesBeforeForcedNull == f.RawByteCount && f.ForcedNullByteOffset == (empty ? 79 : f.RawByteCount), "raw_copy_and_forced_null");
    Check(empty ? f.InitialStoredBits == 0 && f.HashCallAddress is null && f.HashRoutineAddress is null && f.StoreAddress == 0x77b22d
        : f.HashCallAddress == 0x77b212 && f.HashRoutineAddress == 0xf5680b && f.StoreAddress == 0x77b21e, "direct_zero_distinct_from_hash_call");
    Check(!row.RuntimeEnabled && !config.RuntimeEnabled && row.LaterFinalState == SourceNativeItemUnprovenOutcome.Unknown && row.ScriptFileExistence == SourceNativeItemUnprovenOutcome.Unknown && row.ScriptRegistrationOrExecution == SourceNativeItemUnprovenOutcome.Unknown && d.NativeDuplicateOutcome == SourceNativeItemUnprovenOutcome.Unknown, "unknowns_no_execution_or_admission");
    string text = string.Join('\t', d.Source.SourcePath, N(d.PhysicalLine), d.RawRowSha256,
        string.Join(',', N(key.Genre), N(key.Detail), N(key.Particular)), B(d.CanonicalSourceKey.HasValue),
        f.AuthoredScriptFieldText, f.RawBytesHex, N(f.RawByteCount), N(f.GetterResult), B(f.EmptyDefaultFallback),
        N(f.RawCopyBytesBeforeForcedNull), N(f.ForcedNullByteOffset), B(f.WasTruncated), f.TemplatePayloadBytesHex,
        f.TemplateCStringBytesHex, f.HashInputBytesHex, f.Branch.ToString(), N(f.InitialStoredBits));
    digest.AppendData(Encoding.UTF8.GetBytes(text + "\n"));
}
string projection = Convert.ToHexString(digest.GetHashAndReset()).ToLowerInvariant();
Check(projection == pins.RootElement.GetProperty("projectionSha256").GetString(), "independent_all_11275_byte_projections");
Check(config.Rows.Count(r => r.Field.HashCalled) == 8320 && config.Rows.Count(r => !r.Field.HashCalled) == 2955, "conditional_branch_counts");
foreach (var group in config.Rows.GroupBy(r => r.Declaration.ParsedInt32Tuple!.Value))
    Check(config.FindParsedDeclarations(group.Key).SequenceEqual(group), "all_parsed_duplicate_order");
foreach (var group in config.Rows.GroupBy(r => r.Declaration.InitializerStoredKey!.Value))
    Check(config.FindStoredDeclarations(group.Key).SequenceEqual(group), "all_stored_duplicate_order");
foreach (var table in config.Declarations.Tables)
{
    var p = pins.RootElement.GetProperty("tables").EnumerateArray().Single(t => t.GetProperty("sourcePath").GetString() == table.Source.SourcePath);
    Check(table.Source.SourceSha256 == p.GetProperty("sha256").GetString() && table.Source.GitBlobSha1 == p.GetProperty("gitBlob").GetString() && table.Source.LineEnding == p.GetProperty("lineEnding").GetString(), "all_29_exact_source_identities");
    Check(config.Rows.Count(r => ReferenceEquals(r.Declaration.Source, table.Source)) == p.GetProperty("genre2Rows").GetInt32(), "per_table_coverage");
}
foreach (var excluded in config.ExcludedDeclarations.Where(r => r.Status != SourceNativeItemDeclarationStatus.DeclaredKey).Concat(config.ExcludedDeclarations.Where(r => r.Status == SourceNativeItemDeclarationStatus.DeclaredKey).Take(3)))
    Reject(() => config.ForDeclaration(excluded), "native_item_genre2_script_initial_write_declaration_not_owned_in_genre2_domain");
Reject(() => config.ForDeclaration(config.Rows[0].Declaration with { }), "native_item_genre2_script_initial_write_declaration_not_owned_in_genre2_domain");
var foreign = SourceNativeItemTemplateKeyConfiguration.Load(canonical);
Reject(() => config.ForDeclaration(foreign.Rows.First(r => r.ParsedInt32Tuple?.Genre == 2)), "native_item_genre2_script_initial_write_declaration_not_owned_in_genre2_domain");
Check(config.FindParsedDeclarations(new(1,0,32)).Count == 0 && config.FindParsedDeclarations(new(0,0,1)).Count == 0 && config.FindParsedDeclarations(new(2,0,int.MaxValue)).Count == 0, "no_cross_domain_fallback");
foreach (var d in SourceNativeItemUsableInitialWriteConfiguration.Current.ExcludedGenre2Declarations)
    Check(config.FindParsedDeclarations(d.ParsedInt32Tuple!.Value).Any(r => ReferenceEquals(r.Declaration, d)), "three_usable_genre2_rows_owned_not_lost");

Check(config.RawTextDuplicateGroups.Count == 353 && config.TemplatePayloadDuplicateGroups.Count == 353 && config.InitialHashDuplicateGroups.Count == 353, "duplicate_group_counts");
Check(config.TruncationCollisionGroups.Count == 0 && config.ByteFoldAliasGroups.Count == 0 && config.HashCollisionGroups.Count == 0, "current_pinned_corpus_has_no_distinct_value_collisions");
foreach (var group in config.RawTextDuplicateGroups)
    Check(group.Rows.SequenceEqual(config.Rows.Where(r => r.Field.AuthoredScriptFieldText == group.Identity)), "raw_groups_preserve_every_row_and_order");
foreach (var group in config.TemplatePayloadDuplicateGroups)
    Check(group.Rows.SequenceEqual(config.Rows.Where(r => r.Field.TemplatePayloadBytesHex == group.Identity)), "template_groups_preserve_every_row_and_order");
foreach (var group in config.InitialHashDuplicateGroups)
    Check(group.Rows.SequenceEqual(config.Rows.Where(r => r.Field.InitialStoredBits.ToString("x8", CultureInfo.InvariantCulture) == group.Identity)), "hash_groups_preserve_every_row_and_order");
foreach (var vector in pins.RootElement.GetProperty("fixtures").EnumerateArray())
{
    var f = SourceNativeItemGenre2ScriptInitialWriteConfiguration.ReadField(vector.GetProperty("authoredText").GetString());
    using var actual = JsonDocument.Parse(JsonSerializer.Serialize(f, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    foreach (var property in vector.EnumerateObject())
    {
        if (property.Name == "authoredText") continue;
        if (property.Name == "branch") Check(f.Branch.ToString() == property.Value.GetString(), "golden_fixture_branch");
        else Check(actual.RootElement.GetProperty(property.Name).ToString() == property.Value.ToString(), "golden_byte_fixture_" + property.Name);
    }
}
Check(SourceNativeItemGenre2ScriptInitialWriteConfiguration.HashFoldedBytes([]) == 0x12345678 && SourceNativeItemGenre2ScriptInitialWriteConfiguration.ReadField("").InitialStoredBits == 0, "helper_empty_xor_not_constructor_empty_zero");
Check(SourceNativeItemGenre2ScriptInitialWriteConfiguration.HashFoldedBytes([0x61,0,0x7a]) == SourceNativeItemGenre2ScriptInitialWriteConfiguration.HashFoldedBytes([0x61]), "hash_stops_at_native_null");
foreach (string? text in new string?[] { null, "x\0y", "x\ty", "x\ny", "x\ry" })
    Reject(() => SourceNativeItemGenre2ScriptInitialWriteConfiguration.ReadField(text), "native_item_genre2_script_initial_write_cell_structure");
Reject(() => SourceNativeItemGenre2ScriptInitialWriteConfiguration.ReadField("\ud800"), "native_item_genre2_script_initial_write_encoding");
var split = SourceNativeItemGenre2ScriptInitialWriteConfiguration.ReadField(new string('A',78) + "中");
Check(split.RawByteCount == 80 && split.RawCopyBytesBeforeForcedNull == 80 && split.ForcedNullByteOffset == 79 && split.WasTruncated && split.TemplatePayloadBytesHex.EndsWith("d6",StringComparison.Ordinal) && split.TemplateCStringBytesHex.EndsWith("d600",StringComparison.Ordinal), "multibyte_split_preserved_as_bytes_not_replacement_text");
SourceNativeItemGenre2ScriptInitialWriteRow Fixture(string text) => new(config.Rows[0].Declaration, SourceNativeItemGenre2ScriptInitialWriteConfiguration.ReadField(text));
var truncated = new[] { Fixture(new string('A',79)+"X"), Fixture(new string('A',79)+"Y") };
var truncGroups = SourceNativeItemGenre2ScriptInitialWriteConfiguration.Groups(truncated, r => r.Field.TemplatePayloadBytesHex);
Check(SourceNativeItemGenre2ScriptInitialWriteConfiguration.Collisions(truncGroups, r => r.Field.RawBytesHex).Single().Rows.SequenceEqual(truncated), "truncation_collision_not_deduplicated");
var aliases = new[] { Fixture("A"), Fixture("a"), Fixture("/"), Fixture("\\") };
Check(SourceNativeItemGenre2ScriptInitialWriteConfiguration.Collisions(SourceNativeItemGenre2ScriptInitialWriteConfiguration.Groups(aliases, r => r.Field.HashInputBytesHex), r => r.Field.TemplatePayloadBytesHex).Count == 2, "byte_fold_aliases_not_raw_identity");
var collision = new[] { Fixture("aa"), Fixture("cr") };
Check(collision[0].Field.HashInputBytesHex != collision[1].Field.HashInputBytesHex && SourceNativeItemGenre2ScriptInitialWriteConfiguration.Collisions(SourceNativeItemGenre2ScriptInitialWriteConfiguration.Groups(collision, r => N(r.Field.InitialStoredBits)), r => r.Field.HashInputBytesHex).Single().Rows.SequenceEqual(collision), "genuine_hash_collision_no_winner");

var usable = config.Declarations.Tables.Single(t => t.Source.SourcePath == "settings/item/usable.txt").Source;
Reject(() => CanonicalItemSourceBytes.ReadTable(canonical, usable.SourcePath, usable.SourceSha256, usable.SourceBytes, CanonicalItemSourceLineEnding.LineFeed), "canonical_item_source_source_identity");
var pearl = config.Declarations.Tables.Single(t => t.Source.SourcePath == "settings/item/left_pearl.txt").Source;
Reject(() => CanonicalItemSourceBytes.ReadTable(canonical, pearl.SourcePath, pearl.SourceSha256, pearl.SourceBytes), "canonical_item_source_length");

// Exercise only the existing pure derivation validators, not item use/equip/grant or effect execution.
void DeriveReject(Type type, object entry, IReadOnlyList<string> cells, string expected)
{
    var method = type.GetMethod("Derive", BindingFlags.Static | BindingFlags.NonPublic)!;
    var changed = cells.ToArray(); changed[23] = "\\script\\not-enabled.lua";
    bool rejected = false;
    try { method.Invoke(null, [entry, changed]); }
    catch (TargetInvocationException e) when (e.InnerException is InvalidDataException bad && bad.Message == expected) { rejected = true; }
    Check(rejected, "existing_script_rejection_" + expected);
}
foreach (var entry in ConfiguredConsumableCatalog.Registry.Entries)
    DeriveReject(typeof(ConfiguredConsumableCatalog), entry, entry.SourceCells, "configured_consumable_conditions_or_tick_unsupported");
foreach (var entry in ConfiguredCombatTestItemCatalog.Registry.Entries)
    DeriveReject(typeof(ConfiguredCombatTestItemCatalog), entry, entry.SourceCells, "configured_equipment_unsupported_field");
var after = StableOutputSnapshot.Read(canonical);
Check(after == before && after == baseline && after.ConsumableSelections == 5 && after.StaticProfiles == 2 && after.NewNoStateProfiles == 3 && after.UsableRows == 477, "all_old_outputs_and_five_actual_consumers_unchanged");
Console.WriteLine(JsonSerializer.Serialize(new { status = "PASS", checks, rows = config.Rows.Count, config.CanonicalRows, config.NativeOnlyRows,
    hostDllSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(typeof(SourceNativeItemTemplateKeyConfiguration).Assembly.Location))).ToLowerInvariant(),
    additiveComponentAssembly = typeof(SourceNativeItemGenre2ScriptInitialWriteConfiguration).Assembly != typeof(SourceNativeItemTemplateKeyConfiguration).Assembly,
    nonemptyHashCalls = 8320, emptyDirectZeroWrites = 2955, projectionSha256 = projection,
    rawTextDuplicateGroups = config.RawTextDuplicateGroups.Count, templateDuplicateGroups = config.TemplatePayloadDuplicateGroups.Count,
    hashDuplicateGroups = config.InitialHashDuplicateGroups.Count, truncationCollisionGroups = config.TruncationCollisionGroups.Count,
    byteFoldAliasGroups = config.ByteFoldAliasGroups.Count, hashCollisionGroups = config.HashCollisionGroups.Count,
    stable = after, originalExecuted = false, luaExecuted = false, hostEntryExecuted = false, gameplayExecuted = false,
    runtimeAdmissionChanged = false, scriptFileExistence = "Unknown", scriptRegistrationOrExecution = "Unknown", laterFinalState = "Unknown" },
    new JsonSerializerOptions { WriteIndented = true }));
