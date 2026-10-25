using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.SourceEvidence;

// Direct immutable APIs in a real Host assembly; no Host entry, gameplay, native code or Lua execution.
if (args.Length != 1) throw new ArgumentException("Expected direct snapshot output path");
int checks = 0;
void Check(bool value, string reason) { checks++; if (!value) throw new InvalidDataException(reason); }
var source = SourceItemConfiguration.Current;
var evidence = SourceNativeItemGenre2ScriptInitialWriteConfiguration.Current;
var native = SourceNativeItemTemplateKeyConfiguration.Current;
Check(ReferenceEquals(native, evidence.Declarations), "same_exact_native_owner");
Check(evidence.Rows.Count == 11275 && evidence.CanonicalRows == 11239 && evidence.NativeOnlyRows == 36 && native.UnsupportedRows == 127, "pinned_cohort_identity_split");
Check(evidence.RawTextDuplicateGroups.Count == 353 && evidence.TemplatePayloadDuplicateGroups.Count == 353 && evidence.InitialHashDuplicateGroups.Count == 353, "pinned_corpus_repeated_groups");
Check(evidence.TruncationCollisionGroups.Count == 0 && evidence.ByteFoldAliasGroups.Count == 0 && evidence.HashCollisionGroups.Count == 0, "pinned_corpus_only_distinct_collisions");
Check(evidence.Rows.GroupBy(r => r.Declaration.ParsedInt32Tuple).All(g => g.Count() == 1), "current_genre2_has_no_repeated_parsed_key_not_global_winner_claim");
var selected = new List<(string Label, SourceDropItemTuple Key)>();
void Add(string label, SourceNativeItemGenre2ScriptInitialWriteRow row) => selected.Add((label, row.Declaration.ParsedInt32Tuple!.Value));
Add("nonempty-ascii", evidence.Rows.First(r => r.Field.HashCalled && r.Field.AuthoredScriptFieldText.All(c => c < 128)));
Add("nonempty-gb18030", evidence.Rows.First(r => r.Field.HashCalled && r.Field.AuthoredScriptFieldText.Any(c => c > 127)));
Add("maximum-source-bytes", evidence.Rows.MaxBy(r => r.Field.RawByteCount)!);
Add("native-only", evidence.Rows.First(r => !r.Declaration.CanonicalSourceKey.HasValue));
var repeated = evidence.RawTextDuplicateGroups.First(g => g.Identity.Length > 0);
Add("repeated-authored-text-first", repeated.Rows[0]); Add("repeated-authored-text-second", repeated.Rows[1]);
foreach (var d in SourceNativeItemUsableInitialWriteConfiguration.Current.ExcludedGenre2Declarations)
    selected.Add(("usable-genre2-" + d.PhysicalLine, d.ParsedInt32Tuple!.Value));
selected.Add(("excluded-genre1", new(1,0,32)));
selected.Add(("excluded-genre0", new(0,0,1)));
var canonicalOnly = source.Document.GetProperty("tables").EnumerateArray().SelectMany(t => t.GetProperty("rows").EnumerateArray())
    .Select(r => r.GetProperty("sourceKey")).Where(k => k.ValueKind != JsonValueKind.Null)
    .Select(k => new SourceDropItemTuple(k.GetProperty("genre").GetInt32(), k.GetProperty("detail").GetInt32(), k.GetProperty("particular").GetInt32()))
    .First(k => native.FindParsedDeclarations(k).Count == 0);
selected.Add(("canonical-only-outside-common-loader", canonicalOnly));
selected.Add(("not-found-int32-max", new(int.MaxValue,int.MaxValue,int.MaxValue)));
selected.Add(("no-narrowing-genre258", new(258,0,417)));
var cases = selected.Select(c =>
{
    var key = c.Key;
    SourceNativeItemStoredKey? stored = key.Genre <= 255 && key.Detail <= 255 && key.Particular <= 65535
        ? new((byte)key.Genre,(byte)key.Detail,(ushort)key.Particular) : null;
    var parsed = native.FindParsedDeclarations(key);
    var storedRows = stored.HasValue ? native.FindStoredDeclarations(stored.Value) : Array.Empty<SourceNativeItemTemplateKeyRow>();
    var writes = evidence.FindParsedDeclarations(key);
    var storedWrites = stored.HasValue ? evidence.FindStoredDeclarations(stored.Value) : Array.Empty<SourceNativeItemGenre2ScriptInitialWriteRow>();
    var excluded = new HashSet<SourceNativeItemTemplateKeyRow>(evidence.ExcludedDeclarations, ReferenceEqualityComparer.Instance);
    Check(writes.All(r => ReferenceEquals(r,evidence.ForDeclaration(r.Declaration))), "forward_exact_owned_instances");
    Check(writes.All(r => r.Declaration.ParsedInt32Tuple!.Value.Genre == 2 && !r.RuntimeEnabled && r.ScriptFileExistence == SourceNativeItemUnprovenOutcome.Unknown), "genre2_only_no_script_claim");
    Check(parsed.All(r => r.Status == SourceNativeItemDeclarationStatus.DeclaredKey) && storedRows.All(r => r.Status == SourceNativeItemDeclarationStatus.DeclaredKey), "unsupported_prelude_not_synthesized");
    return new { label=c.Label, key, exactParsedInitialWrites=writes, exactRepresentableStoredKey=stored,
        exactStoredInitialWrites=storedWrites, exactParsedDeclarations=parsed, exactStoredDeclarations=storedRows,
        excludedOutsideGenre2ParsedDeclarations=parsed.Where(excluded.Contains).ToArray(),
        excludedOutsideGenre2StoredDeclarations=storedRows.Where(excluded.Contains).ToArray(),
        canonicalCandidates=source.FindAll(new(key.Genre,key.Detail,key.Particular)) };
}).ToArray();
Check(cases.Single(c => c.label == "native-only").exactParsedInitialWrites.Any(r => r.Declaration.CanonicalSourceKey is null), "native_only_preserved");
Check(cases.Where(c => c.label.StartsWith("usable-genre2-",StringComparison.Ordinal)).All(c => c.exactParsedInitialWrites.Count == 1 && !c.exactParsedInitialWrites[0].Field.HashCalled), "usable_three_empty_direct_zero");
Check(cases.Single(c => c.label == "canonical-only-outside-common-loader").canonicalCandidates.Count > 0, "canonical_only_not_fabricated_native_projection");
Check(cases.Where(c => c.label.StartsWith("excluded-",StringComparison.Ordinal)).All(c => c.exactParsedInitialWrites.Count == 0 && c.excludedOutsideGenre2ParsedDeclarations.Length > 0), "explicit_outside_genre2_exclusions");
var selection=ConfiguredConsumableCatalog.Registry;
var full=GsFullItemCatalog.LoadCanonical(ConfiguredCombatTestItemCatalog.Embedded("ConfiguredEquipment.SourceTables"),ConfiguredCombatTestItemCatalog.CanonicalSourceManifestSha256,source.Document,SourceItemConfiguration.TrustedRawSha256);
var actual=ConfiguredConsumableCatalog.VerifySources(selection,full);
string outputHash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new{selection,actual})))).ToLowerInvariant();
Check(actual.Count==5 && actual.SequenceEqual(selection.Definitions) && selection.Identity=="f263205a6d0b368456dd3d0ec655e84a866bfd2b9cd088e51893d2e38f738837" && outputHash=="9e8cbefc315e1cbdd49e4f4af8af09c01961be692f2683e6a9645dbd930fc8a7", "five_actual_consumers_byte_parity");
var output = new { status="PASS",checks,cases,
    corpusOnly=new { rows=evidence.Rows.Count,evidence.CanonicalRows,evidence.NativeOnlyRows,unsupportedRows=native.UnsupportedRows,
        rawRepeatedGroups=evidence.RawTextDuplicateGroups.Count,templateRepeatedGroups=evidence.TemplatePayloadDuplicateGroups.Count,hashRepeatedGroups=evidence.InitialHashDuplicateGroups.Count,
        truncationCollisions=evidence.TruncationCollisionGroups.Count,foldAliases=evidence.ByteFoldAliasGroups.Count,hashCollisions=evidence.HashCollisionGroups.Count },
    consumers=new { count=actual.Count,selectionIdentity=selection.Identity,outputSha256=outputHash },
    hostSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(typeof(SourceNativeItemTemplateKeyConfiguration).Assembly.Location))).ToLowerInvariant(),
    hostEntryExecuted=false,originalExecuted=false,luaExecuted=false,gameplayExecuted=false,runtimeAdmissionChanged=false };
File.WriteAllText(args[0],JsonSerializer.Serialize(output,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase,Converters={new JsonStringEnumConverter()},MaxDepth=64}));
Console.WriteLine(JsonSerializer.Serialize(new {output.status,checks,cases=cases.Length,output.hostSha256}));
