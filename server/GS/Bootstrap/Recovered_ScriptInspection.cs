using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Recovered.GS.ConfigurationSelector;
using Recovered.GS.ScriptStartup;

namespace Jianxia2.Server.GS.Bootstrap;

public sealed class ScriptStartupInspectionRequest
{
    public const string PinnedOriginalSelectorSha256 = NpcDefinitionInspectionRequest.PinnedOriginalSelectorSha256;
    public string ExpectedSelectorSha256 { get; }
    public string ExpectedHashBasis => ExpectedSelectorSha256 == PinnedOriginalSelectorSha256 ? "pinned_original_selector_expected_hash" : "caller_supplied_expected_hash_not_original_authority";
    public ScriptStartupInspectionRequest(string expectedSelectorSha256 = PinnedOriginalSelectorSha256)
    {
        if (expectedSelectorSha256 is null || expectedSelectorSha256.Length != 64 || !expectedSelectorSha256.All(Uri.IsHexDigit))
            throw new ArgumentException("Supply a64-hex expected script selector hash");
        ExpectedSelectorSha256 = expectedSelectorSha256.ToLowerInvariant();
    }
}
public sealed record ScriptSelectorSummary(ConfigurationObservation File, string ExpectedSha256, string ExpectedHashBasis,
    string ObservationStatus, int? SwitchStatus, int? SwitchValue, int? DeclaredCount, int? KeptPathCount);
public sealed record ScriptManifestRow(int SourceRow, int CellStatus, string NameHex, bool IsRegistrationCandidate);
public sealed record ScriptInitRow(int SourceRow, int EnableStatus, int Enable, int ScriptStatus, int FunctionStatus,
    string ScriptHex, string FunctionHex, bool IsCallCandidate, bool DisabledFieldsAreInspectionPreview);
public sealed record ScriptTableInspection(string Role, ConfigurationObservation File, string Status, bool Complete,
    Recovered_LoadDecision? SelectorDecision, Recovered_SelectorState StateBefore, Recovered_SelectorState StateAfter,
    int? SourceRowCount, int? SourceColumnCount, int? DataRowCount, int? CandidateCount,
    IReadOnlyList<ScriptManifestRow> ManifestRows, IReadOnlyList<ScriptInitRow> InitRows, string? Error = null);
public sealed record ScriptStartupInspectionReport(bool Requested, bool ScriptInspectionSucceeded, bool Complete, string Status,
    string SelectorStateModel, ScriptSelectorSummary Selector, IReadOnlyList<ScriptTableInspection> Stages,
    string SourceProfile, bool ScriptsRegistered, bool LuaExecuted, bool CallbacksInvoked, IReadOnlyList<string> Unsupported);

/// <summary>NEW read-only composition; source paths are byte lookup keys only.
/// Manifest and init share this inspection's fresh selector, never an NPC/live-world selector.</summary>
internal static class Recovered_ScriptInspection
{
    private static readonly byte[] SelectorPath = "\\settings\\xx_config.ini"u8.ToArray();
    internal const int MaxSelectorBytes = 65536, MaxTableBytes = Recovered_TableObservation.MaxInputBytes;
    private const int MaxOutputRawBytes = 128 * 1024;
    internal static bool IsAllowedLoosePath(ReadOnlySpan<byte> path)
    {
        var p = SuppliedInput.Lower(SuppliedInput.Normalize(path));
        return p.AsSpan().SequenceEqual("/settings/xx_config.ini"u8) || p.AsSpan().SequenceEqual("/settings/script_init.txt"u8) || p.AsSpan().SequenceEqual("/data/settings_s.pak.txt"u8);
    }
    internal static int LooseByteLimit(ReadOnlySpan<byte> path) => SuppliedInput.Lower(SuppliedInput.Normalize(path)).AsSpan().SequenceEqual("/settings/xx_config.ini"u8) ? MaxSelectorBytes : MaxTableBytes;
    internal static ScriptStartupInspectionReport Inspect(Recovered_GsFileSource source, ScriptStartupInspectionRequest request)
    {
        var selector = new Recovered_TableSelector(Recovered_InitialState.ProvenColdStart);
        var selectorFile = Read(source, SelectorPath, out var selectorBytes);
        Recovered_SelectorObservation? observation = null; string observationStatus = "Unknown_not_supplied_in_catalog";
        if (selectorBytes is not null)
        {
            try
            {
                if (selectorBytes.Length > MaxSelectorBytes) throw new ArgumentException("NEW selector64KiB byte budget rejected");
                observation = Recovered_SelectorObservation.Recovered_FromOpenedBytes(selectorBytes, request.ExpectedSelectorSha256);
                if (observation.Recovered_DeclaredCount > 128 || observation.Recovered_KeptPathCount > 128)
                    throw new ArgumentException("NEW selector128-path budget rejected");
                observationStatus = "OpenedVerifiedBytes_allowed_fields_only";
            }
            catch (ArgumentException e) { observation = null; observationStatus = "Rejected_projection_hash_or_budget: " + e.Message; }
        }
        else if (selectorFile.Status != "not_found_in_supplied_sources") observationStatus = "Rejected_selected_source_decode";
        var summary = new ScriptSelectorSummary(selectorFile, request.ExpectedSelectorSha256, request.ExpectedHashBasis, observationStatus,
            observation?.Recovered_SwitchStatus, observation?.Recovered_SwitchValue, observation?.Recovered_DeclaredCount, observation?.Recovered_KeptPathCount);
        int outputBytes = 0;
        // Original consumer order; even an absent optional manifest has its own explicit result.
        var manifest = Stage("optional_manifest", Recovered_ScriptStartupCatalog.Recovered_CopyManifestPath(), true);
        var init = Stage("script_init", Recovered_ScriptStartupCatalog.Recovered_CopyScriptInitPath(), false);
        bool complete = manifest.Complete && init.Complete;
        bool success = complete && init.Status is "ParsedPlain" or "EmptyTable";
        var stages = Array.AsReadOnly(new[] { manifest, init });
        string profile = init.File.Origin?.Kind == Recovered_FileOriginKind.Package ? "script_init_selected_from_mounted_package" :
            init.File.Origin?.Kind == Recovered_FileOriginKind.LooseMemory ? "script_init_selected_from_explicit_loose" : "script_init_unavailable";
        return new(true, success, complete, success ? "table_catalog_inspected_no_scripts_executed" : "inspection_incomplete_or_script_init_unavailable",
            "NEW isolated ProvenColdStart selector shared only by manifest then script_init; separate from NPC and live GS state", summary, stages, profile, false, false, false,
            Array.AsReadOnly(new[] {
                "candidate gates only; no registry, source-script validation, Lua, callback, world or player startup",
                "NotSupplied is limited to supplied FileSource catalog; no original file-open failure invented",
                "disabled script/function fields are inspection previews; original getters were gated by nonzero Enable",
                "hardcoded datacenter and conditional old_sys/autoexec startup branches not executed or simulated",
                "NEW limits:3loose bindings,64KiB selector,128selector paths,1MiB/table,10000data rows,128KiB projected raw field bytes",
                "PAK size cap applies after one existing bounded decode (max32MiB/member); reader row/cell limits and output cap are not total heap bounds",
                "table hashes computed from selected bytes prove content identity, not original-version authenticity; origin retained"
            }));

        ScriptTableInspection Stage(string role, byte[] path, bool isManifest)
        {
            var before = selector.Recovered_GetState();
            var file = Read(source, path, out var bytes);
            ScriptTableInspection Failure(string status, string? error = null, Recovered_LoadDecision? decision = null) => new(role, file, status, false, decision, before, selector.Recovered_GetState(), null, null, null, null, [], [], error);
            if (bytes is null && file.Status != "not_found_in_supplied_sources") return Failure("SelectedSourceDecodeRejected");
            Recovered_TableObservation table;
            if (bytes is null) table = Recovered_TableObservation.Recovered_NotSupplied(role);
            else
            {
                if (bytes.Length > MaxTableBytes) return Failure("NEW_table_byte_budget_rejected");
                if (observation is null && observationStatus.StartsWith("Rejected", StringComparison.Ordinal))
                    return Failure("Unsupported_rejected_selector_observation", observationStatus);
                table = Recovered_TableObservation.Recovered_FromVerifiedBytes(bytes, role, file.Sha256!);
            }
            var observations = new[] { observation ?? Recovered_SelectorObservation.Recovered_Unknown() };
            try
            {
                if (isManifest)
                {
                    var result = Recovered_ScriptStartupCatalog.Recovered_ReadManifest(table, selector, observations);
                    var rawRows = result.Recovered_CopyRows();
                    int added = rawRows.Sum(r => r.Recovered_CopyNameBytes().Length);
                    if (added > MaxOutputRawBytes - outputBytes) return Failure("NEW_output_raw_byte_budget_rejected", decision: result.SelectorDecision);
                    var rows = rawRows.Select(r => new ScriptManifestRow(r.Row, r.CellStatus, Convert.ToHexString(r.Recovered_CopyNameBytes()), r.IsRegistrationCandidate)).ToArray();
                    outputBytes += added;
                    return new(role, file, result.Status.ToString(), IsComplete(result.Status), result.SelectorDecision, before, result.SelectorStateAfter,
                        result.SourceRowCount, result.SourceColumnCount, result.RowCount, result.CandidateCount, Array.AsReadOnly(rows), []);
                }
                else
                {
                    var result = Recovered_ScriptStartupCatalog.Recovered_ReadScriptInit(table, selector, observations);
                    var rawRows = result.Recovered_CopyRows();
                    int added = rawRows.Sum(r => r.Recovered_CopyScriptBytes().Length + r.Recovered_CopyFunctionBytes().Length);
                    if (added > MaxOutputRawBytes - outputBytes) return Failure("NEW_output_raw_byte_budget_rejected", decision: result.SelectorDecision);
                    var rows = rawRows.Select(r => new ScriptInitRow(r.Row, r.EnableStatus, r.Enable, r.ScriptStatus, r.FunctionStatus,
                        Convert.ToHexString(r.Recovered_CopyScriptBytes()), Convert.ToHexString(r.Recovered_CopyFunctionBytes()), r.IsCallCandidate, !r.IsCallCandidate)).ToArray();
                    outputBytes += added;
                    return new(role, file, result.Status.ToString(), IsComplete(result.Status), result.SelectorDecision, before, result.SelectorStateAfter,
                        result.SourceRowCount, result.SourceColumnCount, result.RowCount, result.CandidateCount, [], Array.AsReadOnly(rows));
                }
            }
            catch (Exception e) when (e is ArgumentException or FormatException or NotSupportedException)
            { return Failure("Parser_or_budget_rejected_no_fallback", e.Message); }
        }
    }
    private static bool IsComplete(Recovered_CatalogStatus status) => status is Recovered_CatalogStatus.ParsedPlain or Recovered_CatalogStatus.EmptyTable or Recovered_CatalogStatus.NotSupplied;
    private static ConfigurationObservation Read(Recovered_GsFileSource source, byte[] path, out byte[]? bytes)
    {
        bytes = null;
        try
        {
            if (!source.TryRead(path, out var value)) return new(Convert.ToHexString(path), "not_found_in_supplied_sources");
            bytes = value!.Bytes;
            return new(Convert.ToHexString(path), "selected_bytes_read", SuppliedInput.Hash(bytes), bytes.Length, value.Origin);
        }
        catch (Recovered_KapkException e) { return new(Convert.ToHexString(path), "selected_source_decode_rejected_no_fallback", Error: e.Message); }
    }
}
