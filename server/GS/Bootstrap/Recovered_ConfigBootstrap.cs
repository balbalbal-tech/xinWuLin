using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.Maps;
using Recovered.GS.Configuration;

namespace Jianxia2.Server.GS.Bootstrap;

public enum SuppliedInputKind { LooseIni, Package, MapLooseBytes, NpcLooseBytes, ScriptLooseBytes }

/// <summary>NEW immutable input catalog entry. Virtual paths are lookup keys,
/// never host filesystem paths. Audited bootstrap INIs and separately requested map bytes only.</summary>
public sealed class SuppliedInput
{
    private readonly byte[] _path, _bytes;
    public SuppliedInputKind Kind { get; }
    public string SourceId { get; }
    internal ReadOnlySpan<byte> PathBytes => _path;
    internal byte[] CopyBytes() => (byte[])_bytes.Clone();
    public int ByteCount => _bytes.Length;
    public int InputByteLimit { get; }
    public string Sha256 { get; }
    public string VirtualPathHex => Convert.ToHexString(_path);
    public SuppliedInput(SuppliedInputKind kind, ReadOnlySpan<byte> virtualPath, ReadOnlySpan<byte> bytes, string sourceId)
    {
        if (!Enum.IsDefined(kind)) throw new ArgumentException("Unknown input kind");
        Recovered_KapkArchive.ValidateAbsolutePath(virtualPath);
        if (string.IsNullOrWhiteSpace(sourceId) || sourceId.Length > 256 || sourceId.Contains('\0'))
            throw new ArgumentException("SourceId must be a bounded nonempty label");
        _path = Normalize(virtualPath);
        if (kind == SuppliedInputKind.LooseIni && !IsAllowedIni(_path))
            throw new ArgumentException("Only server_package.ini and settings/gs_version.ini loose bytes are in scope");
        if (kind == SuppliedInputKind.MapLooseBytes && !Recovered_MapInspection.IsAllowedLooseMapPath(_path))
            throw new ArgumentException("Only audited map metadata/region virtual paths are in map inspection scope");
        if (kind == SuppliedInputKind.NpcLooseBytes && !Recovered_NpcInspection.IsAllowedLoosePath(_path))
            throw new ArgumentException("NPC loose bindings permit only the four audited tables and selector config");
        if (kind == SuppliedInputKind.ScriptLooseBytes && !Recovered_ScriptInspection.IsAllowedLoosePath(_path))
            throw new ArgumentException("Script loose bindings permit only script_init, manifest and selector config");
        int max = kind == SuppliedInputKind.Package ? Recovered_KapkArchive.MaxArchiveBytes :
            kind == SuppliedInputKind.NpcLooseBytes ? Recovered_NpcInspection.LooseByteLimit(_path) :
            kind == SuppliedInputKind.ScriptLooseBytes ? Recovered_ScriptInspection.LooseByteLimit(_path) : 8 * 1024 * 1024;
        InputByteLimit = max;
        if (bytes.Length > max) throw new ArgumentException("Supplied input exceeds size limit");
        _bytes = bytes.ToArray(); Kind = kind; SourceId = sourceId;
        Sha256 = Hash(_bytes);
    }
    internal static byte[] Normalize(ReadOnlySpan<byte> path)
    { var copy = path.ToArray(); for (int i = 0; i < copy.Length; i++) if (copy[i] == 92) copy[i] = 47; return copy; }
    internal static byte[] Lower(ReadOnlySpan<byte> path)
    { var copy = path.ToArray(); for (int i = 0; i < copy.Length; i++) if (copy[i] is >= 65 and <= 90) copy[i] += 32; return copy; }
    public static bool IsAllowedIni(ReadOnlySpan<byte> path)
    { var key = Lower(Normalize(path)); return key.AsSpan().SequenceEqual("/server_package.ini"u8) || key.AsSpan().SequenceEqual("/settings/gs_version.ini"u8); }
    internal static string Hash(ReadOnlySpan<byte> bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
}

public sealed record InputObservation(SuppliedInputKind Kind, string SourceId, string VirtualPathHex, int ByteCount, string Sha256);
public sealed record ConfigurationObservation(string QueryPathHex, string Status, string? Sha256 = null,
    int? ByteCount = null, Recovered_FileOrigin? Origin = null, string? Error = null);
public sealed record MountObservation(int ConfigurationKey, string ConfiguredNameHex, string? VirtualPathHex,
    string Status, string? SourceId = null, string? Sha256 = null, int? ByteCount = null,
    int? MountIndex = null, bool UsedAsciiLowercaseRetry = false, string? Error = null);
public sealed record VersionObservation(ConfigurationObservation File, string Section, string Key,
    int? GetterStatus, int? Value, string? RawValueHex);
public sealed record BootstrapReport(
    bool ConfigurationReadSuccess, bool ServerReady, string ReadSuccessDefinition,
    IReadOnlyList<InputObservation> ConfiguredInputs, string InputCoverage,
    ConfigurationObservation PackageConfiguration, string? PackagePathHex,
    IReadOnlyList<MountObservation> Mounts, int? EnumerationStoppedAtKey, string EnumerationStopReason,
    bool AllNamedPackagesMounted, int UniqueMountedArchiveCount, string RepeatedMountStoragePolicy, VersionObservation RequiredGsVersion,
    IReadOnlyList<string> Unsupported, FidelityStatus LifecycleFidelity, MapInspectionReport? MapInspection = null, NpcDefinitionInspectionReport? NpcDefinitionInspection = null, ScriptStartupInspectionReport? ScriptStartupInspection = null, GsPointInspectionReport? PointInspection = null,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] RegionLayoutInspectionReport? RegionLayoutInspection = null,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] OwnedRegionMemberInspectionReport? OwnedRegionMemberInspection = null);

/// <summary>NEW read-only composition of proven byte readers. No System.IO,
/// original Init, sockets, credentials, scripts, TAB auto-detection or worlddb.</summary>
public static class Recovered_ConfigBootstrap
{
    public static BootstrapReport Inspect(IEnumerable<SuppliedInput> suppliedInputs, MapInspectionRequest? mapRequest = null, IEnumerable<SuppliedInput>? mapLooseInputs = null, NpcDefinitionInspectionRequest? npcRequest = null, IEnumerable<SuppliedInput>? npcLooseInputs = null, ScriptStartupInspectionRequest? scriptRequest = null, IEnumerable<SuppliedInput>? scriptLooseInputs = null, GsPointInspectionRequest? pointRequest = null, RegionLayoutInspectionRequest? layoutRequest = null, OwnedRegionMemberInspectionRequest? ownedMemberRequest = null)
    {
        ArgumentNullException.ThrowIfNull(suppliedInputs);
        var inputs = suppliedInputs.Take(35).ToArray(); // NEW bound even for infinite caller enumerables.
        if (inputs.Length > 34 || inputs.Any(i => i is null)) throw new ArgumentException("At most 32 packages and two audited loose INIs");
        if (inputs.Any(i => i.Kind is SuppliedInputKind.MapLooseBytes or SuppliedInputKind.NpcLooseBytes or SuppliedInputKind.ScriptLooseBytes)) throw new ArgumentException("Inspection overrides must use their separate bounded catalogs");
        if (mapRequest is null && mapLooseInputs is not null) throw new ArgumentException("Map overrides require an explicit map request");
        if (pointRequest is not null && mapRequest is null) throw new ArgumentException("GS point inspection requires explicit MapId/ServerCount/effective indices");
        if (layoutRequest is not null && mapRequest is null) throw new ArgumentException("Region layout inspection requires explicit MapId/ServerCount/effective indices");
        if (ownedMemberRequest is not null && layoutRequest is null) throw new ArgumentException("Owned member inspection requires explicit region layout and observations");
        var mapInputs = mapLooseInputs?.Take(33).ToArray() ?? [];
        if (mapInputs.Length > 32 || mapInputs.Any(i => i is null || i.Kind != SuppliedInputKind.MapLooseBytes))
            throw new ArgumentException("At most32 explicit map loose-byte inputs");
        if (npcRequest is not null && mapRequest is null) throw new ArgumentException("NPC definition inspection requires an explicit runtime map request");
        if (npcRequest is null && npcLooseInputs is not null) throw new ArgumentException("NPC overrides require explicit NPC inspection");
        var npcInputs = npcLooseInputs?.Take(6).ToArray() ?? [];
        if (npcInputs.Length > 5 || npcInputs.Any(i => i is null || i.Kind != SuppliedInputKind.NpcLooseBytes))
            throw new ArgumentException("At most5 audited NPC loose bindings");
        if (scriptRequest is null && scriptLooseInputs is not null) throw new ArgumentException("Script overrides require explicit script inspection");
        var scriptInputs = scriptLooseInputs?.Take(4).ToArray() ?? [];
        if (scriptInputs.Length > 3 || scriptInputs.Any(i => i is null || i.Kind != SuppliedInputKind.ScriptLooseBytes))
            throw new ArgumentException("At most3 audited script loose bindings");
        var allInputs = inputs.Concat(mapInputs).Concat(npcInputs).Concat(scriptInputs).ToArray();
        if (inputs.Count(i => i.Kind == SuppliedInputKind.LooseIni) > 2) throw new ArgumentException("At most two audited loose INIs");
        if (inputs.Count(i => i.Kind == SuppliedInputKind.Package) > 32) throw new ArgumentException("At most 32 supplied packages");
        if (allInputs.Sum(i => (long)i.ByteCount) + (layoutRequest?.ObservedInputBytes ?? 0) > (long)Recovered_KapkArchive.MaxTotalOutputBytes)
            throw new ArgumentException("NEW aggregate supplied input cap: 512 MiB");
        var unique = new HashSet<string>(StringComparer.Ordinal);
        foreach (var i in allInputs) if (!unique.Add((i.Kind == SuppliedInputKind.Package ? "Package:" : "Loose:") + i.VirtualPathHex)) throw new ArgumentException("Duplicate normalized virtual input path");
        var inventory = allInputs.Select(i => new InputObservation(i.Kind, i.SourceId, i.VirtualPathHex, i.ByteCount, i.Sha256)).ToArray();
        var loose = allInputs.Where(i => i.Kind != SuppliedInputKind.Package)
            .Select(i => new Recovered_LooseMemoryFile(i.PathBytes, i.CopyBytes(), i.SourceId)).ToArray();
        var archiveCache = new Dictionary<SuppliedInput, Recovered_KapkArchive>();
        var mounts = new List<Recovered_PakMount>(); var observations = new List<MountObservation>();
        string? packagePath = null; int? stoppedAt = null; string stopReason = "package_configuration_unavailable";
        var config = ReadIni(new Recovered_GsFileSource([], loose), "\\server_package.ini"u8, out var ini);
        if (ini is not null)
        {
            var path = ini.Recovered_GetString("Package"u8, "Path"u8, null, 64).Recovered_CopyBytes();
            packagePath = Convert.ToHexString(path);
            stopReason = "completed_32_keys";
            for (int key = 0; key < 32; key++)
            {
                var nameValue = ini.Recovered_GetString("Package"u8, Encoding.ASCII.GetBytes(key.ToString(CultureInfo.InvariantCulture)), null, 64);
                var name = nameValue.Recovered_CopyBytes();
                if (nameValue.Status == 0 || name.Length == 0)
                { stoppedAt = key; stopReason = nameValue.Status == 0 ? "first_missing_key" : "first_empty_value"; break; }
                byte[] virtualPath;
                try { virtualPath = JoinPackagePath(path, name); }
                catch (ArgumentException e)
                { observations.Add(new(key, Convert.ToHexString(name), null, "unsupported_virtual_path", Error: e.Message)); continue; }
                var candidate = FindPackage(inputs, virtualPath, out bool lowered);
                if (candidate is null)
                { observations.Add(new(key, Convert.ToHexString(name), Convert.ToHexString(virtualPath), "not_supplied_in_explicit_catalog")); continue; }
                try
                {
                    if (!archiveCache.TryGetValue(candidate, out var archive))
                    {
                        archive = new Recovered_KapkArchive(candidate.CopyBytes());
                        archiveCache.Add(candidate, archive); // NEW immutable reuse bounds repeated-key storage.
                    }
                    observations.Add(new(key, Convert.ToHexString(name), Convert.ToHexString(virtualPath), "mounted", candidate.SourceId,
                        candidate.Sha256, candidate.ByteCount, mounts.Count, lowered));
                    mounts.Add(new(key, candidate.SourceId, archive));
                }
                catch (Recovered_KapkException e)
                {
                    string status = e.Message.Contains("signature", StringComparison.Ordinal) ? "rejected_original_kapk_signature" : "rejected_by_bounded_pak_reader";
                    observations.Add(new(key, Convert.ToHexString(name), Convert.ToHexString(virtualPath), status,
                        candidate.SourceId, candidate.Sha256, candidate.ByteCount, UsedAsciiLowercaseRetry: lowered, Error: e.Message));
                }
            }
        }
        var fileSource = new Recovered_GsFileSource(mounts, loose);
        var versionFile = ReadIni(fileSource, "\\settings\\gs_version.ini"u8, out var versionIni);
        int? getterStatus = null, version = null; string? rawValue = null;
        if (versionIni is not null)
        {
            try
            {
                rawValue = Convert.ToHexString(versionIni.Recovered_GetString("version"u8, "GameSvrVerion"u8, null, 32).Recovered_CopyBytes());
                var value = versionIni.Recovered_GetInteger("version"u8, "GameSvrVerion"u8, 0);
                getterStatus = value.Status; version = value.Value;
                versionFile = versionFile with { Status = value.Value == 0 ? "required_version_zero" : "loaded_nonzero_version" };
            }
            catch (ArgumentException e) { versionFile = versionFile with { Status = "parse_rejected_no_fallback", Error = e.Message }; }
        }
        Recovered_MapDescriptor? selectedDescriptor = null;
        var mapReport = mapRequest is null ? null : Recovered_MapInspection.Inspect(fileSource, mapRequest, out selectedDescriptor);
        var npcReport = npcRequest is null ? null : Recovered_NpcInspection.Inspect(fileSource, mapReport!, npcRequest);
        var scriptReport = scriptRequest is null ? null : Recovered_ScriptInspection.Inspect(fileSource, scriptRequest);
        Jianxia2.Server.GS.RegionArrayLayout.Recovered_RegionArrayLayout? heldLayout = null;
        var layoutReport = layoutRequest is null ? null : Recovered_LayoutInspection.Inspect(selectedDescriptor, mapReport!, layoutRequest, out heldLayout);
        var pointReport = pointRequest is null ? null : Recovered_GsPointInspection.Inspect(fileSource, selectedDescriptor, mapReport!, pointRequest);
        var ownedReport = ownedMemberRequest is null ? null : Recovered_OwnedMemberInspection.Inspect(fileSource, selectedDescriptor, heldLayout, mapReport!, ownedMemberRequest);
        return new(config.Status == "loaded_ini" && versionFile.Status == "loaded_nonzero_version", false,
            "NEW inspection result: package INI parsed and required GS version read nonzero; not original Init success",
            Array.AsReadOnly(inventory), "Only caller-supplied byte catalog; no directory scan, file discovery or complete deployment claim",
            config, packagePath, observations.AsReadOnly(), stoppedAt, stopReason,
            ini is not null && observations.All(o => o.Status == "mounted"), archiveCache.Count,
            "NEW immutable archive reuse for repeated catalog sources; mounted-key precedence unchanged",
            new(versionFile, "version", "GameSvrVerion", getterStatus, version, rawValue),
            Array.AsReadOnly(new[] {
                "original_relative_version.ini_cwd_resolution_not_implemented; optional Version/Upper not read",
                "package_Path_missing_cwd_fallback_empty_or_trailing_separator_unsupported",
                "servercfg_connections_credentials_not_read", "original_Init_and_external_services_not_implemented",
                "lifecycle_not_started", "original_mutable_pack_cache_not_emulated",
                "KAes_transform_and_Lua_execution_not_implemented; selectors_are_isolated_readonly_inspection_models", "missing_catalog_entry_is_not_proof_of_disk_absence"
            }), new FidelityStatus(), mapReport, npcReport, scriptReport, pointReport, layoutReport, ownedReport);
    }
    private static ConfigurationObservation ReadIni(Recovered_GsFileSource source, ReadOnlySpan<byte> query, out KIniFile? ini)
    {
        ini = null; string hex = Convert.ToHexString(query); Recovered_FileRead? read;
        try { if (!source.TryRead(query, out read)) return new(hex, "not_found_in_supplied_sources"); }
        catch (Recovered_KapkException e) { return new(hex, "selected_source_decode_rejected_no_fallback", Error: e.Message); }
        var result = new ConfigurationObservation(hex, "loaded_ini", SuppliedInput.Hash(read!.Bytes), read.Bytes.Length, read.Origin);
        try { ini = new KIniFile(read.Bytes); return result; }
        catch (ArgumentException e) { return result with { Status = "parse_rejected_no_fallback", Error = e.Message }; }
    }
    private static SuppliedInput? FindPackage(SuppliedInput[] inputs, byte[] path, out bool lowered)
    {
        lowered = false; var normalized = SuppliedInput.Normalize(path);
        var found = inputs.FirstOrDefault(i => i.Kind == SuppliedInputKind.Package && i.PathBytes.SequenceEqual(normalized));
        if (found is not null) return found;
        lowered = true; var lower = SuppliedInput.Lower(normalized);
        return inputs.FirstOrDefault(i => i.Kind == SuppliedInputKind.Package && i.PathBytes.SequenceEqual(lower));
    }
    private static byte[] JoinPackagePath(byte[] path, byte[] name)
    {
        // NEW safe subset: absolute virtual directory and a leaf package name.
        // Reject ambiguity rather than allowing config text to become a host path.
        if (path.Length == 0 || name.Any(c => c is 0 or 47 or 92 or 58) || name.AsSpan().SequenceEqual("."u8) || name.AsSpan().SequenceEqual(".."u8))
            throw new ArgumentException("Package path/name outside explicit absolute-directory plus leaf-name subset");
        int end = path.Length;
        if (path[end - 1] is 47 or 92)
            throw new ArgumentException("Original trailing-separator join and cwd fallback are unsupported; no silent normalization");
        var joined = new byte[end + 1 + name.Length]; path.AsSpan(0, end).CopyTo(joined); joined[end] = 47; name.CopyTo(joined, end + 1);
        try { Recovered_KapkArchive.ValidateAbsolutePath(joined); }
        catch (Recovered_KapkException e) { throw new ArgumentException(e.Message); }
        return joined;
    }
}
