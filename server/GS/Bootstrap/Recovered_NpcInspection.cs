using System.Collections.ObjectModel;
using System.Security.Cryptography;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.Npcs;
using Recovered.GS.Configuration;
using Recovered.GS.ConfigurationSelector;

namespace Jianxia2.Server.GS.Bootstrap;

public sealed class NpcDefinitionInspectionRequest
{
    public const string PinnedOriginalSelectorSha256 = "56c8078171fb3578f5d9aeae90b8382eaf51428d16a9a6414fa007ee27a495e5";
    public string ExpectedSelectorSha256 { get; }
    public string ExpectedHashBasis => ExpectedSelectorSha256 == PinnedOriginalSelectorSha256 ? "pinned_original_selector_expected_hash" : "caller_supplied_expected_hash_not_original_authority";
    public NpcDefinitionInspectionRequest(string expectedSelectorSha256 = PinnedOriginalSelectorSha256)
    {
        if (expectedSelectorSha256 is null || expectedSelectorSha256.Length != 64 || !expectedSelectorSha256.All(Uri.IsHexDigit))
            throw new ArgumentException("Supply a64-hex expected selector hash from trusted evidence or an explicitly chosen caller config");
        ExpectedSelectorSha256 = expectedSelectorSha256.ToLowerInvariant();
    }
}
public sealed record NpcSelectorSummary(ConfigurationObservation File, string ExpectedSha256, string ExpectedHashBasis,
    string ObservationStatus, int? SwitchStatus = null, int? SwitchValue = null, int? DeclaredCount = null, int? KeptPathCount = null,
    Recovered_SelectorState? FinalState = null);
public sealed record NpcTableObservation(string Role, ConfigurationObservation File, Recovered_LoadDecision? Decision, string Status);
public sealed record NpcTemplateCandidate(int SourceRow, string RawNameHex, string NpcResTypeHex, string WeaponResourceHex,
    string Column48ScriptHex, string InitScriptHex, int? ResourceRow, IReadOnlyList<string> ResourceCellsHex);
public sealed record NpcCandidateGroup(string TemplateNameHash, IReadOnlyList<NpcTemplateCandidate> Candidates);
public sealed record NpcRecordResolution(int MapRecordIndex, int RegionX, int RegionY, string SourceRegionSha256, int FileOffset,
    string RawDisplayHex, string RawTemplateHex, string EffectiveDisplayHex, string EffectiveTemplateHex,
    int? ReplacementSourceRow, bool NamesChanged, string TemplateNameHash, string ResolutionStatus);
public sealed record NpcDefinitionInspectionReport(bool Requested, bool NpcInspectionSucceeded, bool Complete, string Status,
    string SelectorStateModel, NpcSelectorSummary? Selector, IReadOnlyList<NpcTableObservation> Tables, string SourceProfile,
    int FixedRecordCount, int ProcessedRecordCount, int ReplacementMatches, int NamesChanged,
    int UniqueTemplateHashes, int UniqueResourceKeys, int? LoadedTemplateRows, int? AllTableAmbiguousHashGroups,
    IReadOnlyList<NpcCandidateGroup> CandidateGroups, IReadOnlyList<NpcRecordResolution> Records,
    string? RuntimeMapRawRecordDigest, bool NpcCreated, bool ScriptsValidatedOrExecuted, IReadOnlyList<string> Unsupported);

/// <summary>Bounded read-only composition. Only Bootstrap calls this with freshly
/// queried map records and the same immutable FileSource. No report JSON input.</summary>
internal static class Recovered_NpcInspection
{
    private static readonly byte[] SelectorPath = "\\settings\\xx_config.ini"u8.ToArray();
    private static readonly (string Role, byte[] Path)[] TablePaths = [
        ("templates", "\\settings\\npcs.txt"u8.ToArray()),
        ("replacement_old", "\\settings\\npc\\npc_replace_name_old.txt"u8.ToArray()),
        ("replacement_new", "\\settings\\npc\\npc_replace_name_new.txt"u8.ToArray()),
        ("ordinary_resources", Convert.FromHexString("5c73657474696e67735c6e70637265735cc6d5cda86e7063d7cad4b42e747874"))];
    internal const int MaxTableBytes = 2 * 1024 * 1024, MaxSelectorBytes = 64 * 1024;
    private const int MaxRows = 10000, MaxCandidatesPerHash = 64, MaxTotalCandidates = 1024, MaxCellBytes = 4096, MaxOutputRawBytes = 512 * 1024;
    internal static bool IsAllowedLoosePath(ReadOnlySpan<byte> path)
    {
        var p = SuppliedInput.Lower(SuppliedInput.Normalize(path));
        return p.AsSpan().SequenceEqual(SuppliedInput.Normalize(SelectorPath)) || TablePaths.Any(t => p.AsSpan().SequenceEqual(SuppliedInput.Normalize(t.Path)));
    }
    internal static int LooseByteLimit(ReadOnlySpan<byte> path) => SuppliedInput.Lower(SuppliedInput.Normalize(path)).AsSpan().SequenceEqual(SuppliedInput.Normalize(SelectorPath)) ? MaxSelectorBytes : MaxTableBytes;
    internal static NpcDefinitionInspectionReport Inspect(Recovered_GsFileSource source, MapInspectionReport map, NpcDefinitionInspectionRequest request)
    {
        var tables = new List<NpcTableObservation>(); var groups = new List<NpcCandidateGroup>(); var records = new List<NpcRecordResolution>();
        NpcSelectorSummary? selectorSummary = null; string profile = "not_observed"; int matched = 0, changed = 0; int? loaded = null, ambiguous = null;
        int outputBytes = 0, totalCandidates = 0;
        string Hex(byte[] bytes)
        {
            if (bytes.Length > MaxCellBytes || bytes.Length > MaxOutputRawBytes - outputBytes) throw new ArgumentException("NEW NPC output cell/aggregate budget exceeded");
            outputBytes += bytes.Length; return Convert.ToHexString(bytes);
        }
        NpcDefinitionInspectionReport Report(bool success, bool complete, string status) => new(true, success, complete, status,
            "NEW isolated fresh ProvenColdStart inspection; not a claim about a live GS warm state", selectorSummary, tables.AsReadOnly(), profile,
            map.FixedNpcRecords.Count, records.Count, matched, changed, groups.Count, groups.SelectMany(g => g.Candidates).Select(c => c.NpcResTypeHex).Distinct(StringComparer.Ordinal).Count(), loaded, ambiguous,
            groups.AsReadOnly(), records.AsReadOnly(), map.RawFixedRecordDigest, false, false,
            Array.AsReadOnly(new[] {
                "runtime_map_raw_records_only; not all dynamic/random NPCs", "no NPC creation, numeric stat synthesis, Lua, model loading or Unity binding",
                "all four observed plain nonempty tables required for complete inspection; optional original replacement-open failure policy not generalized",
                "missing selector is Unsupported, never invented KnownOpenFailure/plain fallback", "hash candidates retained; original duplicate winner unresolved",
                "NEW budgets:2MiB/table,64KiB selector,128 selector paths,10000rows,64candidates/hash,1024 candidates,4096bytes/cell,512KiB output raw bytes",
                "PAK byte limits are post one bounded FileSource decode (max32MiB/member); row limits are post bounded KTab parse (max1million dense cells); not total heap/work caps"
            }));
        if (!map.Complete || !map.MapInspectionSucceeded || map.AssignmentMatched != true)
            return Report(false, false, "runtime_map_unavailable_incomplete_or_not_selected");
        try
        {
            var selectorFile = Read(source, SelectorPath, out var selectorBytes);
            selectorSummary = new(selectorFile, request.ExpectedSelectorSha256, request.ExpectedHashBasis, "Unknown");
            if (selectorBytes is null) return Report(false, false, "Unsupported_selector_observation_unavailable");
            if (selectorBytes.Length > MaxSelectorBytes) return Report(false, false, "NEW_selector_byte_budget_rejected");
            Recovered_SelectorObservation observation;
            try { observation = Recovered_SelectorObservation.Recovered_FromOpenedBytes(selectorBytes, request.ExpectedSelectorSha256); }
            catch (ArgumentException e) { return Report(false, false, "Unsupported_selector_projection_or_hash: " + e.Message); }
            selectorSummary = selectorSummary with { ObservationStatus = "OpenedVerifiedBytes_allowed_fields_only", SwitchStatus = observation.Recovered_SwitchStatus,
                SwitchValue = observation.Recovered_SwitchValue, DeclaredCount = observation.Recovered_DeclaredCount, KeptPathCount = observation.Recovered_KeptPathCount };
            if (observation.Recovered_DeclaredCount > 128 || observation.Recovered_KeptPathCount > 128) return Report(false, false, "NEW_selector_path_budget_rejected");
            var selector = new Recovered_TableSelector(Recovered_InitialState.ProvenColdStart);
            var bytes = new Dictionary<string, byte[]>(StringComparer.Ordinal); bool allPlain = true;
            foreach (var (role, path) in TablePaths)
            {
                var file = Read(source, path, out var raw); Recovered_LoadDecision? decision = null; string status;
                if (raw is null)
                {
                    // Known absence is scoped only to this catalog. It is NOT a selector-config failure observation.
                    status = file.Status;
                    if (file.Status == "not_found_in_supplied_sources") decision = selector.Recovered_EvaluateLoad(path, [observation], tableOpened: false);
                    allPlain = false;
                }
                else if (raw.Length > MaxTableBytes) { status = "NEW_table_byte_budget_rejected"; allPlain = false; }
                else
                {
                    decision = selector.Recovered_EvaluateLoad(path, [observation], byteCount: raw.Length);
                    status = decision.Value.Route.ToString();
                    if (decision.Value.Route != Recovered_LoadRoute.PlainParserSelected || raw.Length == 0) allPlain = false;
                    else bytes.Add(role, raw);
                }
                tables.Add(new(role, file, decision, status));
            }
            selectorSummary = selectorSummary with { FinalState = selector.Recovered_GetState() };
            profile = tables.All(t => t.File.Origin?.Kind == Recovered_FileOriginKind.Package) ? "all_four_selected_from_mounted_packages" :
                tables.All(t => t.File.Origin?.Kind == Recovered_FileOriginKind.LooseMemory) ? "all_four_selected_from_explicit_loose" : "mixed_or_incomplete_selected_sources";
            if (!allPlain) return Report(false, false, "table_missing_rejected_empty_or_UnsupportedTransform; no definition parsing performed");
            foreach (var raw in bytes.Values)
            {
                var table = new KTabFile(raw, Recovered_TableInputForm.ConfirmedPlainBytes);
                if (table.Recovered_RowCount > MaxRows) return Report(false, false, "NEW_table_row_budget_rejected");
            }
            var definitions = new Recovered_NpcDefinitions(bytes["templates"], bytes["ordinary_resources"], Recovered_TableInputForm.ConfirmedPlainBytes);
            var replacement = new Recovered_NpcNameReplacement(bytes["replacement_old"], bytes["replacement_new"], Recovered_TableInputForm.ConfirmedPlainBytes);
            loaded = definitions.Templates.Count; ambiguous = definitions.AmbiguousHashCount;
            var knownGroups = new Dictionary<uint, NpcCandidateGroup>();
            var resourceCache = new Dictionary<string, Recovered_NpcResourceRow?>(StringComparer.Ordinal); bool allResolved = true;
            for (int index = 0; index < map.FixedNpcRecords.Count; index++)
            {
                var rawRecord = map.FixedNpcRecords[index]; byte[] rawDisplay = Convert.FromHexString(rawRecord.DisplayNameHex), rawTemplate = Convert.FromHexString(rawRecord.TemplateKeyHex);
                var names = replacement.Resolve(rawDisplay, rawTemplate); byte[] display = names.CopyDisplayName(), template = names.CopyTemplateName();
                uint hash = Recovered_NpcDefinitions.TemplateNameHash(template); string hashText = hash.ToString("x8");
                if (!knownGroups.TryGetValue(hash, out var group))
                {
                    var candidates = definitions.FindTemplateCandidates(template);
                    if (candidates.Count > MaxCandidatesPerHash || candidates.Count > MaxTotalCandidates - totalCandidates)
                        return Report(false, false, "NEW_candidate_budget_rejected; no collision winner chosen");
                    totalCandidates += candidates.Count; var result = new List<NpcTemplateCandidate>();
                    foreach (var c in candidates)
                    {
                        var resourceKey = c.CopyNpcResTypeCell(); string resourceHex = Hex(resourceKey);
                        if (!resourceCache.TryGetValue(resourceHex, out var resource)) { resource = definitions.FindResourceReference(resourceKey); resourceCache.Add(resourceHex, resource); }
                        var cells = resource is null ? [] : Enumerable.Range(1, 10).Select(i => Hex(resource.CopyCell(i))).ToArray();
                        result.Add(new(c.SourceRow, Hex(c.CopyName()), resourceHex, Hex(c.CopyWeaponResourceCell()), Hex(c.CopyColumn48ScriptCell()), Hex(c.CopyInitScriptCell()), resource?.SourceRow, Array.AsReadOnly(cells)));
                    }
                    group = new(hashText, result.AsReadOnly()); knownGroups.Add(hash, group); groups.Add(group);
                }
                string status = group.Candidates.Count == 0 ? "template_not_found_in_selected_table" : group.Candidates.Count > 1 ? "ambiguous_template_hash_candidates_retained" :
                    group.Candidates[0].ResourceRow is null ? "resource_not_found_in_selected_table" : "unique_template_and_resource_reference";
                allResolved &= status == "unique_template_and_resource_reference";
                bool nameChanged = !rawDisplay.AsSpan().SequenceEqual(display) || !rawTemplate.AsSpan().SequenceEqual(template);
                records.Add(new(index, rawRecord.RegionX, rawRecord.RegionY, rawRecord.SourceSha256, rawRecord.FileOffset,
                    Hex(rawDisplay), Hex(rawTemplate), Hex(display), Hex(template), names.ReplacementSourceRow, nameChanged, hashText, status));
                if (names.ReplacementSourceRow is not null) matched++; if (nameChanged) changed++;
            }
            return Report(allResolved, true, allResolved ? "npc_definition_references_complete_no_entities_created" : "complete_lookup_with_unresolved_or_ambiguous_references");
        }
        catch (Exception e) when (e is ArgumentException or FormatException or NotSupportedException)
        { return Report(false, false, "definition_inspection_rejected_no_fallback: " + e.Message); }
    }
    private static ConfigurationObservation Read(Recovered_GsFileSource source, ReadOnlySpan<byte> path, out byte[]? bytes)
    {
        bytes = null; string hex = Convert.ToHexString(path);
        try { if (!source.TryRead(path, out var value)) return new(hex, "not_found_in_supplied_sources"); bytes = value!.Bytes;
            return new(hex, "selected_bytes_read", SuppliedInput.Hash(bytes), bytes.Length, value.Origin); }
        catch (Recovered_KapkException e) { return new(hex, "selected_source_decode_rejected_no_fallback", Error: e.Message); }
    }
}
