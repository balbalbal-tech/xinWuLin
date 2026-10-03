using System.Buffers.Binary;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.Maps;
using Recovered.GS.Configuration;

namespace Jianxia2.Server.GS.Bootstrap;

/// <summary>NEW explicit caller request. Supports Map100 only in this integration.
/// Server indices are already-effective observations, not servercfg/default recovery.</summary>
public sealed class MapInspectionRequest
{
    public int MapId { get; }
    public int ServerCount { get; }
    public ReadOnlyCollection<int> EffectiveServerIndices { get; }
    public MapInspectionRequest(int mapId, int serverCount, IEnumerable<int> effectiveServerIndices)
    {
        if (mapId != 100) throw new ArgumentException("This inspection slice supports explicitly requested MapId100 only");
        _ = Recovered_MapInputs.WorldsetPath(serverCount);
        ArgumentNullException.ThrowIfNull(effectiveServerIndices);
        var selected = effectiveServerIndices.Take(17).ToArray();
        if (selected.Length is < 1 or > 16 || selected[0] <= 0)
            throw new ArgumentException("Supply1..16 already-effective server indices with positive first entry; no default is invented");
        MapId = mapId; ServerCount = serverCount; EffectiveServerIndices = Array.AsReadOnly(selected);
    }
}
public sealed record MapResourceObservation(string Role, ConfigurationObservation File);
public sealed record RegionInspectionObservation(int X, int Y, string QueryPathHex, string FileIdHex, string Status,
    int? ByteCount = null, string? Sha256 = null, Recovered_FileOrigin? Origin = null, bool? LegacyShortFile = null,
    int? FixedRecordCount = null, IReadOnlyList<Recovered_RegionSection>? Sections = null, string? Error = null);
public sealed record FixedNpcInspectionRecord(int RegionX, int RegionY, string SourcePathHex, string SourceSha256,
    int RecordIndex, int FileOffset, string Raw80Hex, string TemplateKeyHex, string DisplayNameHex,
    int GsPositionX, int GsPositionY, ushort RawUInt16At72, ushort RawUInt16At74, ushort RawUInt16At76,
    ushort ScriptPayloadLength, string ScriptPayloadHex, string ScriptPathHex, bool ScriptValidatedOrExecuted = false);
public sealed record MapInspectionReport(bool Requested, bool MapInspectionSucceeded, bool Complete, string Status,
    int MapId, int ExplicitServerCount, IReadOnlyList<int> ExplicitEffectiveServerIndices,
    bool ServerConfigurationRead, bool? AssignmentMatched, IReadOnlyList<int> WorldAssignments, IReadOnlyList<int> MatchingServerIndices,
    string? MapStemHex, Recovered_RegionRect? Rect, IReadOnlyList<MapResourceObservation> Resources,
    int CandidateCount, int QueriedCandidateCount, int ReadableRegionMembers, int AbsentRegionMembers, int RejectedRegionMembers,
    long ReadableRegionBytes, int FixedRecordRegions, IReadOnlyList<RegionInspectionObservation> Regions,
    IReadOnlyList<FixedNpcInspectionRecord> FixedNpcRecords, string? CandidateDigest, string? RawFixedRecordDigest,
    bool WorldCreated, bool NpcCreated, IReadOnlyList<string> Unsupported);

/// <summary>Read-only descriptors over the existing in-memory FileSource.
/// No query path is ever a host filename. No cached report JSON is consumed.</summary>
public static class Recovered_MapInspection
{
    public const int MaxInspectionRegions = 2048; // NEW narrower integration budget.
    public const long MaxTotalRegionBytes = 64 * 1024 * 1024;
    public const int MaxTotalFixedRecords = 4096;
    internal static bool IsAllowedLooseMapPath(ReadOnlySpan<byte> path)
    {
        var lower = SuppliedInput.Lower(SuppliedInput.Normalize(path));
        if (!lower.AsSpan().StartsWith("/maps/"u8)) return false;
        if (lower.AsSpan().SequenceEqual("/maps/map_list.ini"u8)) return true;
        for (int i = 1; i <= 16; i++) if (lower.AsSpan().SequenceEqual(SuppliedInput.Normalize(Recovered_MapInputs.WorldsetPath(i)))) return true;
        return lower.AsSpan().EndsWith(".wor"u8) || lower.AsSpan().EndsWith("_region_s.dat"u8);
    }
    public static MapInspectionReport Inspect(Recovered_GsFileSource source, MapInspectionRequest request)
    => Inspect(source, request, out _);

    internal static MapInspectionReport Inspect(Recovered_GsFileSource source, MapInspectionRequest request, out Recovered_MapDescriptor? selectedDescriptor)
    {
        selectedDescriptor = null;
        ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(request);
        var resources = new List<MapResourceObservation>(); var regions = new List<RegionInspectionObservation>(); var records = new List<FixedNpcInspectionRecord>();
        int[] assignments = [], matches = []; byte[]? stem = null; Recovered_RegionRect? rectangle = null;
        bool? matched = null; int total = 0, readable = 0, absent = 0, rejected = 0, recordRegions = 0; long readableBytes = 0, totalReadBytes = 0;
        string? candidateDigest = null, recordDigest = null;
        MapInspectionReport Report(bool success, bool complete, string status) => new(true, success, complete, status,
            request.MapId, request.ServerCount, request.EffectiveServerIndices, false, matched,
            Array.AsReadOnly(assignments), Array.AsReadOnly(matches), stem is null ? null : Convert.ToHexString(stem), rectangle,
            resources.AsReadOnly(), total, regions.Count, readable, absent, rejected, readableBytes, recordRegions,
            regions.AsReadOnly(), records.AsReadOnly(), candidateDigest, recordDigest, false, false,
            Array.AsReadOnly(new[] {
                "Map100_only; no map/world/NPC instantiation or Unity binding", "fixed_records_only_not_all_dynamic_or_random_NPCs",
                "template_ids_resources_and_script_semantics_unresolved", "script_payload_is_pre_validation_raw_bytes_not_executed",
                "servercfg_not_read; ServerCount_and_effective_indices_are_explicit_caller_inputs",
                "NEW inspection budgets:2048 regions,64MiB region bytes,4096 fixed records", "source_paths_are_virtual_memory_queries_only",
                "NEW first selected-source decode failure stops inspection; byte budget is post-bounded-decode, not a pre-decode work cap"
            }));
        byte[]? ReadRequired(string role, byte[] path)
        {
            var file = Read(source, path, out var bytes); resources.Add(new(role, file)); return bytes;
        }
        try
        {
            var listBytes = ReadRequired("map_list", "\\maps\\map_list.ini"u8.ToArray());
            if (listBytes is null) return Report(false, false, "required_map_list_unavailable");
            var list = new KIniFile(listBytes);
            var worldsetBytes = ReadRequired("worldset_by_ServerCount", Recovered_MapInputs.WorldsetPath(request.ServerCount));
            if (worldsetBytes is null) return Report(false, false, "required_worldset_unavailable");
            var worldset = new KIniFile(worldsetBytes);
            byte[] key = Encoding.ASCII.GetBytes(request.MapId.ToString(CultureInfo.InvariantCulture));
            var assignment = worldset.Recovered_GetString("WorldList"u8, [.. "World_"u8, .. key], capacity: 256);
            assignments = assignment.Status == 1 ? Recovered_MapInputs.ParseDefinedDecimalList(assignment.Recovered_CopyBytes(), request.ServerCount) : [];
            matches = assignments.Where(request.EffectiveServerIndices.Contains).ToArray(); matched = matches.Length > 0;
            if (!matched.Value) return Report(true, true, "not_assigned_to_explicit_server_indices; regions_not_queried");
            var value = list.Recovered_GetString("List"u8, key, capacity: 80); stem = value.Recovered_CopyBytes();
            if (value.Status != 1 || stem.Length == 0 || stem.Length >= 79 || stem.Contains((byte)':'))
                return Report(false, false, "unsupported_or_missing_map_stem");
            byte[] worPath = [.. "\\maps\\"u8, .. stem, .. ".wor"u8];
            Recovered_KapkArchive.ValidateAbsolutePath(worPath); // Reject traversal/ambiguous virtual path before source lookup.
            var worBytes = ReadRequired("wor", worPath);
            if (worBytes is null) return Report(false, false, "required_wor_unavailable");
            var descriptor = Recovered_MapInputs.DescribeMap(request.MapId, listBytes, worldsetBytes, worBytes,
                request.ServerCount, request.EffectiveServerIndices.ToArray());
            rectangle = descriptor.Rect; total = rectangle.Value.Count;
            if (total > MaxInspectionRegions) return Report(false, false, "NEW_region_candidate_budget_rejected");
            selectedDescriptor = descriptor; // Same actual metadata bytes and accepted explicit assignment; never reconstructed from a report.
            using var candidatesHash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            using var recordsHash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            var tuple = new byte[13];
            foreach (var coordinate in descriptor.EnumerateRegions())
            {
                byte[] path = descriptor.GetRegionPath(coordinate); uint id = Recovered_KapkArchive.FilenameHash(path);
                string pathHex = Convert.ToHexString(path), idHex = id.ToString("x8", CultureInfo.InvariantCulture);
                BinaryPrimitives.WriteInt32LittleEndian(tuple, coordinate.X); BinaryPrimitives.WriteInt32LittleEndian(tuple.AsSpan(4), coordinate.Y);
                BinaryPrimitives.WriteUInt32LittleEndian(tuple.AsSpan(8), id);
                var file = Read(source, path, out var bytes);
                if (file.Status == "not_found_in_supplied_sources")
                { absent++; tuple[12] = 0; candidatesHash.AppendData(tuple); regions.Add(new(coordinate.X, coordinate.Y, pathHex, idHex, "AbsentRegionMember")); continue; }
                if (bytes is null)
                { rejected++; regions.Add(new(coordinate.X, coordinate.Y, pathHex, idHex, "SelectedSourceDecodeRejected", Error: file.Error)); return Report(false, false, "selected_source_decode_rejected; inspection_stopped"); }
                tuple[12] = 1; candidatesHash.AppendData(tuple); candidatesHash.AppendData(SHA256.HashData(bytes));
                if (bytes.LongLength > MaxTotalRegionBytes - totalReadBytes)
                { rejected++; regions.Add(new(coordinate.X, coordinate.Y, pathHex, idHex, "NEW_total_region_byte_budget_rejected", bytes.Length, file.Sha256, file.Origin)); return Report(false, false, "NEW_total_region_byte_budget_rejected"); }
                totalReadBytes += bytes.Length;
                try
                {
                    var region = Recovered_MapInputs.ParseRegion(bytes);
                    if (region.FixedNpcRecords.Count > MaxTotalFixedRecords - records.Count)
                    { rejected++; regions.Add(new(coordinate.X, coordinate.Y, pathHex, idHex, "NEW_total_record_budget_rejected", bytes.Length, file.Sha256, file.Origin)); return Report(false, false, "NEW_total_record_budget_rejected"); }
                    readable++; readableBytes += bytes.Length;
                    regions.Add(new(coordinate.X, coordinate.Y, pathHex, idHex, "ReadableRegionMember", bytes.Length, file.Sha256, file.Origin,
                        region.LegacyShortFile, region.FixedNpcRecords.Count, region.Sections));
                    if (region.FixedNpcRecords.Count > 0) recordRegions++;
                    foreach (var npc in region.FixedNpcRecords)
                    {
                        byte[] raw = npc.CopyRaw80(), script = npc.CopyScriptPayload(); recordsHash.AppendData(raw); recordsHash.AppendData(script);
                        records.Add(new(coordinate.X, coordinate.Y, pathHex, file.Sha256!, npc.Index, npc.FileOffset, Convert.ToHexString(raw),
                            Convert.ToHexString(npc.CopyTemplateKeyBytes()), Convert.ToHexString(npc.CopyDisplayNameBytes()), npc.GsPositionX, npc.GsPositionY,
                            npc.RawUInt16At72, npc.RawUInt16At74, npc.RawUInt16At76, npc.ScriptPayloadLength, Convert.ToHexString(script), Convert.ToHexString(npc.CopyScriptPathBytes())));
                    }
                }
                catch (Recovered_MapInputException e)
                { rejected++; regions.Add(new(coordinate.X, coordinate.Y, pathHex, idHex, "RejectedPresentRegionMember", bytes.Length, file.Sha256, file.Origin, Error: e.Message)); }
            }
            candidateDigest = Convert.ToHexString(candidatesHash.GetHashAndReset()).ToLowerInvariant();
            if (rejected == 0) recordDigest = Convert.ToHexString(recordsHash.GetHashAndReset()).ToLowerInvariant();
            return Report(rejected == 0, true, rejected == 0 ? "map_source_inspection_complete" : "present_member_rejections; fixed_record_results_partial");
        }
        catch (Exception e) when (e is ArgumentException or Recovered_MapInputException or Recovered_KapkException)
        { return Report(false, false, "map_metadata_rejected_no_fallback: " + e.Message); }
    }
    private static ConfigurationObservation Read(Recovered_GsFileSource source, ReadOnlySpan<byte> path, out byte[]? bytes)
    {
        bytes = null; string hex = Convert.ToHexString(path);
        try
        {
            if (!source.TryRead(path, out var value)) return new(hex, "not_found_in_supplied_sources");
            bytes = value!.Bytes; return new(hex, "selected_bytes_read", SuppliedInput.Hash(bytes), bytes.Length, value.Origin);
        }
        catch (Recovered_KapkException e) { return new(hex, "selected_source_decode_rejected_no_fallback", Error: e.Message); }
    }
}
