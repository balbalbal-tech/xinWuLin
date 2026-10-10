using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.Json;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.Client.Business;
using Jianxia2.Shared;

// New recovery-boundary tests. The old 67-check program is preserved separately.
// These compile the real two production models and the published Shared project.
// The explicit wire-to-view projection below is a test fixture, not the lost UI bridge.
int checks = 0;
void Check(bool condition, string label)
{
    if (!condition) throw new InvalidOperationException(label);
    checks++;
    Console.WriteLine("PASS " + label);
}
CombatTestSkillView Skill(int id, int level = 1) => new(id, "技能" + id, 1, 1,
    level, 10, true, "", "GS mask1", MaximumExecutableLevel: level);
CombatTestSkillBookSnapshot State(IReadOnlyList<CombatTestSkillView>? skills = null) =>
    new(1, 1, 1, "session-a", true, 1, skills ?? new[] { Skill(1) });
string Digest(IEnumerable<CombatTestSkillView> skills) => Convert.ToHexString(SHA256.HashData(
    Encoding.UTF8.GetBytes(string.Join("\n", skills.OrderBy(s => s.SkillId).Select(s =>
        s.SkillId.ToString(CultureInfo.InvariantCulture) + ":" + s.Level.ToString(CultureInfo.InvariantCulture)))))).ToLowerInvariant();
const string Catalog = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
CombatTestSkillPage Page(IReadOnlyList<CombatTestSkillView> skills, int page = 0) =>
    new(1, 1, "session-a", Catalog, Digest(skills), page,
        Math.Max(1, (skills.Count + CombatTestSkillPageBuffer.WirePageSize - 1) / CombatTestSkillPageBuffer.WirePageSize),
        skills.Count, skills.Skip(page * CombatTestSkillPageBuffer.WirePageSize).Take(CombatTestSkillPageBuffer.WirePageSize).ToArray());

Check(CombatTestSkillPageBuffer.WirePageSize == CombatTestContract.PageSize, "real_shared_contract_page_size_matches_model");
Check(CombatTestSkillBook.SlotCount == 9 && CombatTestSkillBook.PageSize == 24, "original_nine_slots_and_twenty_four_rows");
var book = new CombatTestSkillBook();
foreach (var item in new (string Label, CombatTestSkillBookSnapshot State)[]
{
    ("zero_owner", State() with { CharacterId = 0 }),
    ("zero_generation", State() with { Generation = 0 }),
    ("negative_revision", State() with { Revision = -1 }),
    ("blank_session", State() with { MovementSession = " " }),
    ("null_collection", State() with { Skills = null! }),
    ("too_many_rows", State(Enumerable.Range(1, 4097).Select(i => Skill(i)).ToArray())),
    ("zero_skill", State(new[] { Skill(0) })),
    ("blank_name", State(new[] { Skill(1) with { Name = " " } })),
    ("zero_level", State(new[] { Skill(1) with { Level = 0 } })),
    ("max_below_learned", State(new[] { Skill(1, 2) with { MaximumLevel = 1 } })),
    ("learned_above_255", State(new[] { Skill(1) with { Level = 256, MaximumLevel = 256 } })),
    ("zero_executable_level", State(new[] { Skill(1) with { MaximumExecutableLevel = 0 } })),
    ("executable_above_learned", State(new[] { Skill(1) with { MaximumExecutableLevel = 2 } })),
    ("duplicate_ids", State(new[] { Skill(1), Skill(1) }))
})
    Check(!book.Observe(item.State) && !book.Ready, "invalid_snapshot_" + item.Label);

var callerRows = new[] { Skill(1) };
Check(book.Observe(State(callerRows)), "valid_snapshot_after_rejections");
callerRows[0] = Skill(2);
Check(book.Skill(1) is not null && book.Skill(2) is null && book.Snapshot!.Skills[0].SkillId == 1,
    "snapshot_copies_caller_collection");
Check(!book.Observe(State(new[] { Skill(1) with { Supported = false } })) && book.Skill(1)!.Supported,
    "same_revision_cannot_rewrite_executability");
Check(book.Select(1) && !book.Bind(-1) && !book.Bind(9) && book.Bind(0), "binding_slot_bounds");
Check(!book.Select(1, -1) && !book.Select(1, 2), "selection_level_bounds");
Check(book.Observe(State() with { Saved = false }) && !book.Ready && !book.Bind(0) && !book.Gate(1, 1, 0).CanCast,
    "unsaved_snapshot_cannot_arm_binding_or_cast");
Check(book.Observe(State()), "saved_snapshot_recovers_explicit_authority");
Check(book.UpdateGates(1, 1, new[] { new CombatTestSkillGate(1, true, "ready") }, 100), "initial_valid_gate");
Check(book.TryCast(0, 100, out _), "initial_explicit_intent");
foreach (var item in new (string Label, long Revision, long Sequence, long Time, IReadOnlyList<CombatTestSkillGate> Gates)[]
{
    ("wrong_revision", 2, 2, 101, new[] { new CombatTestSkillGate(1, true, "ready") }),
    ("same_sequence", 1, 1, 101, new[] { new CombatTestSkillGate(1, true, "ready") }),
    ("backwards_clock", 1, 2, 99, new[] { new CombatTestSkillGate(1, true, "ready") }),
    ("unknown_skill", 1, 2, 101, new[] { new CombatTestSkillGate(2, true, "ready") }),
    ("duplicate_skill", 1, 2, 101, new[] { new CombatTestSkillGate(1, true, "ready"), new CombatTestSkillGate(1, true, "ready") }),
    ("negative_remaining", 1, 2, 101, new[] { new CombatTestSkillGate(1, false, "cooldown", -1, 0) }),
    ("duration_too_small", 1, 2, 101, new[] { new CombatTestSkillGate(1, false, "cooldown", 2, 1) }),
    ("remaining_over_day", 1, 2, 101, new[] { new CombatTestSkillGate(1, false, "cooldown", 86400001, 86400001) }),
    ("blank_denial", 1, 2, 101, new[] { new CombatTestSkillGate(1, false, " ") }),
    ("null_gates", 1, 2, 101, null!)
})
    Check(!book.UpdateGates(item.Revision, item.Sequence, item.Gates, item.Time, true) && book.Pending,
        "invalid_gate_does_not_resolve_pending_" + item.Label);
Check(book.Observe(State()) && book.Pending && !book.Gate(1, 1, 101).CanCast,
    "same_snapshot_does_not_rearm_pending");
Check(book.UpdateGates(1, 2, new[] { new CombatTestSkillGate(1, false, "武器不符", 100, 100) }, 101, true)
    && !book.Pending && !book.Gate(1, 1, 1000).CanCast, "explicit_denial_stays_denied_after_cooldown");
Check(book.Gate(1, 1, 0).RemainingMs == 100, "backwards_display_clock_cannot_skip_cooldown");
Check(book.UpdateGates(1, 3, new[] { new CombatTestSkillGate(1, true, "ready") }, 1001) && book.TryCast(0, 1001, out _) && book.Pending,
    "generation_retirement_has_real_pending_positive_control");
Check(book.Observe(State() with { Generation = 2 }) && book.Bindings.All(x => x is null) && !book.Pending,
    "new_generation_retires_bindings_and_pending");
book.Select(1); book.Bind(0);
Check(book.UpdateGates(1, 1, new[] { new CombatTestSkillGate(1, true, "ready") }, 0) && book.TryCast(0, 0, out _) && book.Pending,
    "session_retirement_has_real_pending_positive_control");
Check(book.Observe(State() with { Generation = 2, MovementSession = "session-b" }) && book.Bindings.All(x => x is null) && !book.Pending,
    "new_session_retires_bindings");
Check(book.Observe(State(new[] { Skill(1) with { ExecutionKind = "unknown" } }) with { Revision = 2 })
    && book.UpdateGates(2, 1, new[] { new CombatTestSkillGate(1, true, "ready") }, 0)
    && !book.Gate(1, 1, 0).CanCast, "unknown_execution_kind_is_not_executable_with_otherwise_ready_gate");
Check(book.Observe(State() with { Revision = 3 })
    && book.UpdateGates(3, 2, new[] { new CombatTestSkillGate(1, true, "ready") }, 1) && book.Gate(1, 1, 1).CanCast,
    "confirmed_execution_kind_with_ready_gate_is_positive_control");
book.SetFilter(1234, false);
Check(book.PageCount == 1 && book.PageSkills.Count == 0, "empty_filter_has_single_empty_page");

var empty = new CombatTestSkillPageBuffer();
Check(empty.Observe(Page(Array.Empty<CombatTestSkillView>())) && empty.Complete is { Count: 0 }
    && empty.NextMissingPage == -1, "empty_learned_collection_requires_and_accepts_real_digest");
var buffer = new CombatTestSkillPageBuffer();
var onePage = Page(new[] { Skill(1) });
foreach (var item in new (string Label, CombatTestSkillPage Page)[]
{
    ("zero_owner", onePage with { CharacterId = 0 }),
    ("zero_generation", onePage with { Generation = 0 }),
    ("empty_session", onePage with { MovementSession = "" }),
    ("bad_catalog_hash", onePage with { CatalogHash = new string('g', 64) }),
    ("short_learned_hash", onePage with { LearnedHash = "aa" }),
    ("negative_page", onePage with { Page = -1 }),
    ("page_out_of_range", onePage with { Page = 1 }),
    ("zero_page_count", onePage with { PageCount = 0 }),
    ("too_many_pages", onePage with { PageCount = 87 }),
    ("total_over_limit", onePage with { Total = 4097 }),
    ("null_skills", onePage with { Skills = null! }),
    ("wrong_page_length", onePage with { Skills = Array.Empty<CombatTestSkillView>() }),
    ("invalid_id", onePage with { Skills = new[] { Skill(0) } }),
    ("invalid_level", onePage with { Skills = new[] { Skill(1) with { Level = 0 } } })
})
    Check(!buffer.Observe(item.Page) && buffer.ReceivedPages == 0 && buffer.Complete is null,
        "invalid_page_" + item.Label);
Check(!buffer.Observe(onePage with { LearnedHash = Catalog }) && buffer.Complete is null && buffer.ReceivedPages == 0,
    "complete_digest_mismatch_discards_partial_authority");
var maximum = Enumerable.Range(1, 4096).Select(i => Skill(i)).ToArray();
Check(Page(maximum).PageCount == 86 && Page(maximum, 85).Skills.Count == 16, "maximum_collection_page_shape");
for (int page = 85; page >= 0; page--)
    Check(buffer.Observe(Page(maximum, page)), "maximum_collection_reverse_page_" + page);
Check(buffer.Complete?.Count == 4096 && buffer.NextMissingPage == -1, "maximum_collection_complete");
Check(buffer.Observe(Page(maximum, 0) with { CharacterId = 2 }) && buffer.ReceivedPages == 1 && buffer.Complete is null,
    "owner_change_cannot_mix_page_sets");
Check(buffer.Observe(Page(maximum, 1) with { CharacterId = 2, Generation = 2 }) && buffer.ReceivedPages == 1,
    "generation_change_cannot_mix_page_sets");
Check(buffer.Observe(Page(maximum, 2) with { CharacterId = 2, Generation = 2, MovementSession = "session-b" })
    && buffer.ReceivedPages == 1, "session_change_cannot_mix_page_sets");
Check(buffer.Observe(Page(maximum, 3) with { CharacterId = 2, Generation = 2, MovementSession = "session-b", CatalogHash = new string('b', 64) })
    && buffer.ReceivedPages == 1, "catalog_change_cannot_mix_page_sets");

// Actual published wire DTOs are round-tripped before explicit fixture projection.
var wireRows = Enumerable.Range(1, 97).Select(i => new CombatTestSkillSnapshot
{
    SkillId = i, Name = "原协议技能" + i, Faction = 1, Route = 1, Level = 1, MaxLevel = 10,
    Executable = i == 1, ExecutionKind = i == 1 ? "test-proxy-single-impact" : "unsupported",
    UnavailableCode = i == 1 ? "" : "combat_test_executor_unimplemented", WeaponRequirement = 1
}).ToArray();
CombatTestSkillView Project(CombatTestSkillSnapshot s) => new(s.SkillId, s.Name, s.Faction, s.Route,
    s.Level, s.MaxLevel, s.Executable, s.UnavailableCode, "GS mask" + s.WeaponRequirement,
    s.SourceClientSkillId ?? 0, false, s.Level, s.WeaponRequirement, s.ExecutionKind, s.VisualCoverage);
var projected = wireRows.Select(Project).ToArray();
var wireBuffer = new CombatTestSkillPageBuffer();
for (int page = 0; page < 3; page++)
{
    var wire = new CombatTestState
    {
        Enabled = true, CharacterId = 9, Generation = 2, Revision = 7 + page, SkillPage = page,
        SkillPageCount = 3, LearnedSkillCount = 97, SkillCatalogSha256 = Catalog,
        LearnedSkillsSha256 = Digest(projected), Skills = wireRows.Skip(page * CombatTestContract.PageSize).Take(CombatTestContract.PageSize).ToArray()
    };
    var decoded = WireJson.Decode<CombatTestState>(WireJson.Encode(wire));
    Check(decoded.PolicyId == CombatTestContract.Policy && decoded.SkillPage == page, "published_wire_roundtrip_" + page);
    Check(wireBuffer.Observe(new(decoded.CharacterId, decoded.Generation, "validated-current-session", decoded.SkillCatalogSha256,
        decoded.LearnedSkillsSha256, decoded.SkillPage, decoded.SkillPageCount, decoded.LearnedSkillCount,
        decoded.Skills.Select(Project).ToArray())), "published_wire_page_projected_" + page);
}
Check(wireBuffer.Complete is { Count: 97 } && wireBuffer.ReceivedPages == 3,
    "wire_pages_allow_unrelated_revision_changes_without_mixing_identity");
var wireBook = new CombatTestSkillBook();
Check(wireBook.Observe(new(9, 2, 9, "validated-current-session", true, 1, wireBuffer.Complete!)), "wire_complete_set_to_book");
wireBook.SetFilter(0, true);
Check(wireBook.Filtered.Count == 1 && wireBook.Filtered[0].SkillId == 1,
    "actual_wire_executable_flags_are_not_invented_by_filter");
Check(wireBook.Select(2) && wireBook.Bind(0) && !wireBook.TryCast(0, 0, out _), "wire_learn_only_cannot_cast");
if (args.Length != 2 || args[0] != "--repository-root") throw new InvalidOperationException("repository_root_argument_required");
ProductionSourceIdentity.Verify(Path.GetFullPath(args[1]), Check);
Console.WriteLine("COMBAT_TEST_SKILL_BOUNDARIES_PASS " + checks);

internal static class ProductionSourceIdentity
{
    internal static void Verify(string repositoryRoot, Action<bool, string> check)
    {
        string[] relativeSources = ["client/Business/CombatTestSkillBook.cs", "client/Business/CombatTestSkillPageBuffer.cs"];
        string[] binaries = ["tests/CombatTestSkillUi/bin/Debug/net8.0/CombatTestSkillUi.dll",
            "tests/CombatTestSkillUiBoundaries/bin/Debug/net8.0/CombatTestSkillUiBoundaries.dll"];
        var evidence = new List<object>();
        foreach (string relativeBinary in binaries)
        {
            string binary = Path.Combine(repositoryRoot, relativeBinary);
            string pdbPath = Path.ChangeExtension(binary, ".pdb");
            using var peStream = File.OpenRead(binary);
            using var pe = new PEReader(peStream);
            var metadata = pe.GetMetadataReader();
            Guid mvid = metadata.GetGuid(metadata.GetModuleDefinition().Mvid);
            using var pdbStream = File.OpenRead(pdbPath);
            using var provider = MetadataReaderProvider.FromPortablePdbStream(pdbStream);
            var pdb = provider.GetMetadataReader();
            byte[] id = (pdb.DebugMetadataHeader ?? throw new InvalidOperationException("missing_portable_pdb_header")).Id.ToArray();
            var entry = pe.ReadDebugDirectory().Single(e => e.Type == DebugDirectoryEntryType.CodeView);
            var codeView = pe.ReadCodeViewDebugDirectoryData(entry);
            check(id.Length == 20 && codeView.Age == 1 && codeView.Guid == new Guid(id[..16]) && entry.Stamp == BitConverter.ToUInt32(id, 16),
                "portable_pdb_matches_binary_" + Path.GetFileNameWithoutExtension(binary));
            foreach (string relativeSource in relativeSources)
            {
                string fullSource = Path.GetFullPath(Path.Combine(repositoryRoot, relativeSource));
                var found = pdb.Documents.Select(handle => pdb.GetDocument(handle))
                    .Where(document => Path.GetFullPath(pdb.GetString(document.Name)) == fullSource).ToArray();
                check(found.Length == 1, "actual_pdb_links_direct_production_source_" + Path.GetFileNameWithoutExtension(binary) + "_" + Path.GetFileName(relativeSource));
                var document = found[0];
                check(pdb.GetGuid(document.HashAlgorithm) == new Guid("8829d00f-11b8-4213-878b-770e8597ac16")
                    && pdb.GetBlobBytes(document.Hash).SequenceEqual(SHA256.HashData(File.ReadAllBytes(fullSource))),
                    "actual_pdb_production_sha256_" + Path.GetFileNameWithoutExtension(binary) + "_" + Path.GetFileName(relativeSource));
            }
            if (relativeBinary.Contains("Boundaries", StringComparison.Ordinal))
                check(mvid == typeof(ProductionSourceIdentity).Assembly.ManifestModule.ModuleVersionId,
                    "loaded_boundary_module_matches_actual_disk_pe");
            evidence.Add(new { binary = relativeBinary, mvid = mvid.ToString("D"),
                binarySha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(binary))).ToLowerInvariant(),
                pdbSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(pdbPath))).ToLowerInvariant() });
        }
        Console.WriteLine("PRODUCER_IDENTITY " + JsonSerializer.Serialize(evidence));
    }
}
