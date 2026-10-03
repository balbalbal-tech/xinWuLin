using System.Buffers.Binary;
using System.Security.Cryptography;
using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.PathContext;
using Jianxia2.Server.GS.RegionArrayLayout;
using Jianxia2.Server.GS.RegionConstruction;

namespace Jianxia2.Server.GS.Bootstrap;

/// <summary>Caller-supplied byte observations, never recovered warm globals or host paths.
/// Owns the entire bounded storage including its NUL and explicitly observed trailing bytes.</summary>
public sealed class RegionLayoutInspectionRequest
{
    private readonly Recovered_ObservedPath root, prefix;
    public Recovered_RegionLayoutBudget Budget { get; }
    public int ObservedInputBytes { get; }
    public RegionLayoutInspectionRequest(ReadOnlySpan<byte> explicitlyObservedRoot,
        ReadOnlySpan<byte> explicitlyObservedPrefix, Recovered_RegionLayoutBudget? budget = null)
    {
        root = new(explicitlyObservedRoot); prefix = new(explicitlyObservedPrefix);
        Budget = budget ?? new(); ValidateBudget(Budget);
        ObservedInputBytes = explicitlyObservedRoot.Length + explicitlyObservedPrefix.Length;
    }
    public static void ValidateBudget(Recovered_RegionLayoutBudget budget)
    {
        ArgumentNullException.ThrowIfNull(budget);
        if (budget.MaximumRegions is < 1 or > Recovered_RegionArrayLayout.ManagedMaximumRegions ||
            budget.MaximumAccountedBytes is < 1 or > Recovered_RegionArrayLayout.ManagedMaximumAccountedBytes)
            throw new ArgumentException("NEW layout budget outside1..4096 regions/1..268435456 accounted bytes");
    }
    internal Recovered_ObservedPath Root() => new(root.CopyStorage());
    internal Recovered_ObservedPath Prefix() => new(prefix.CopyStorage());
}
public sealed record LayoutObservationFingerprint(string Provenance, int ByteCount, string Sha256);
public sealed record LayoutHeldStateSummary(int HeldRegions, int HeldLists, int EmptyHeldLists,
    int DistinctHeldLists, int DistinctSentinels, long KnownBytes, long UnknownBytes, long TypedNodeSlotBytes,
    int NeighborIndexStores, int KnownZeroMapTrapCells, int UnknownBarrierCells,
    string CanonicalFormat, string Sha256);
public sealed record RegionLayoutInspectionReport(bool Requested, bool LayoutInspectionSucceeded, bool Complete,
    string Status, int MapId, bool? AssignmentMatched, bool DescriptorAvailable,
    bool UpstreamMapInspectionSucceeded, bool UpstreamMapInspectionComplete, string UpstreamMapStatus,
    IReadOnlyList<MapResourceObservation> MetadataSources, LayoutObservationFingerprint RootObservation,
    LayoutObservationFingerprint PrefixObservation, Recovered_RegionLayoutBudget Budget,
    Recovered_RegionLayoutPhase? Phase, string? LastCompletedSourceCheckpoint, string? UnsupportedReason,
    int CandidateCount, int ConstructedCount, int PlacedCount, int PrefixSetCount, bool ArrayPublishedAt6da9d1,
    long? SourceAllocationRequestBytes, long? AccountedManagedPayloadBytes,
    string? MapStemSha256, string? RawRectSha256, LayoutObservationFingerprint? HeldRootObservation,
    LayoutObservationFingerprint? HeldPrefixObservation, LayoutHeldStateSummary? HeldState,
    bool MemberLoadingPerformed, bool MembersRegistered, bool NpcCreated, bool NpcRegistered, bool ScriptRegistered, bool ScriptExecuted,
    bool HeartbeatRegistered, bool WorldRegistered, bool ServerReady, IReadOnlyList<string> Boundaries);

/// <summary>Only the same byte-source MapInspection can supply the accepted descriptor.
/// No report JSON, file lookup, original runtime, callbacks or mutable held objects escape.</summary>
internal static class Recovered_LayoutInspection
{
    internal static RegionLayoutInspectionReport Inspect(Recovered_MapDescriptor? descriptor,
        MapInspectionReport map, RegionLayoutInspectionRequest request)
        => Inspect(descriptor, map, request, out _);
    internal static RegionLayoutInspectionReport Inspect(Recovered_MapDescriptor? descriptor,
        MapInspectionReport map, RegionLayoutInspectionRequest request, out Recovered_RegionArrayLayout? heldLayout)
    {
        heldLayout = null;
        var root = request.Root(); var prefix = request.Prefix(); Recovered_RegionArrayLayout? layout = null;
        RegionLayoutInspectionReport Report(bool success, bool complete, string status, string? unsupported = null) =>
            new(true, success, complete, status, map.MapId, map.AssignmentMatched, descriptor is not null,
                map.MapInspectionSucceeded, map.Complete, map.Status, map.Resources,
                Fingerprint(root, "explicit_caller_root_storage; not_recovered_global"),
                Fingerprint(prefix, "explicit_caller_prefix_storage; not_recovered_global"), request.Budget,
                layout?.Phase, layout?.LastCompletedSourceCheckpoint is int pc ? $"0x{pc:x}" : null,
                unsupported ?? layout?.NewUnsupportedReason, descriptor?.Rect.Count ?? 0,
                layout?.ConstructedCount ?? 0, layout?.PlacedCount ?? 0, layout?.PrefixSetCount ?? 0,
                layout?.ArrayPublishedAt6da9d1 ?? false, layout?.SourceAllocationRequestBytes,
                layout?.AccountedManagedPayloadBytes, layout?.MapStemSha256, layout?.RawRectSha256,
                layout is null ? null : Fingerprint(layout.CopyRootObservation(), "held_copy_of_explicit_caller_root"),
                layout is null ? null : Fingerprint(layout.CopyPrefixObservation(), "held_prefix_after_reported_operations"),
                layout is null ? null : Summarize(layout), false, false, false, false, false, false, false, false, false,
                Array.AsReadOnly(new[] {
                    "actual owned normal layout only:6da8f8..6dac3f; not a running/loaded map or original whole-function return",
                    "descriptor from this inspection's actual map_list/worldset/wor bytes; assignment and2048-candidate descriptor gate retained",
                    "prior full-map member scan remains separately reported; successful layout never masks its failure",
                    "explicit caller root/prefix storage only; hashes include trailing observed bytes, never serialized raw",
                    "NEW region/payload budgets are backing-array accounting, not total CLR heap or native allocation",
                    "held summary hashes actual bytes with knowledge/evidence and typed-list topology; unknown bytes are not zero observations",
                    "constructor proves MapTrap zero; Barrier remains unknown regardless of supplied member presence",
                    "NEW prefix rejection retains actual earlier construction/publication state; no fabricated rollback/completion",
                    "member/NPC/script/heartbeat/world registration not performed; no original GS/native/Lua execution, filesystem or CWD mutation"
                }));
        if (map.AssignmentMatched == false) return Report(false, true, "not_assigned_to_explicit_indices; layout_not_started");
        if (descriptor is null) return Report(false, false, "source_descriptor_unavailable; layout_not_started");
        try { layout = Recovered_RegionArrayLayout.Recovered_BeginNormalLayoutAt6da8f8(descriptor, root, prefix, request.Budget); }
        catch (Recovered_RegionArrayLayoutException ex) { return Report(false, false, "layout_budget_admission_rejected; layout_not_started", ex.Message); }
        var phase = layout.Recovered_RunToLayoutBoundary();
        heldLayout = layout; // Same actual objects, retained only by this bounded Bootstrap invocation.
        bool complete = phase == Recovered_RegionLayoutPhase.LayoutBoundaryAt6dac3f;
        return Report(complete, complete, complete ? "normal_layout_boundary_reached; member_loading_not_performed" : "unsupported_prefix_observation; constructed_partial_state_held");
    }
    private static LayoutObservationFingerprint Fingerprint(Recovered_ObservedPath path, string provenance)
    {
        var storage = path.CopyStorage();
        return new(provenance, storage.Length, Convert.ToHexString(SHA256.HashData(storage)).ToLowerInvariant());
    }
    internal static LayoutHeldStateSummary Summarize(Recovered_RegionArrayLayout layout)
    {
        // v1: ASCII domain, LE32 held-count; row-major regions,8072 records each of
        // (LE32 evidence, presence byte, value-or0 byte), then six ordered list records:
        // LE32 count, empty byte, head.prev-null/head.next-tail/tail.prev-head/tail.next-null bytes.
        // Typed reference identity uses row-major encounter IDs, not addresses/runtime hash codes.
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        hash.AppendData("GS-LAYOUT-HELD-v1\0"u8);
        byte[] count = new byte[4]; BinaryPrimitives.WriteInt32LittleEndian(count, layout.ConstructedCount); hash.AppendData(count);
        byte[] regionBytes = new byte[Recovered_RegionConstructionState.SourceExtent * 6];
        byte[] listBytes = new byte[21];
        var lists = new Dictionary<object, int>(ReferenceEqualityComparer.Instance);
        var nodes = new Dictionary<object, int>(ReferenceEqualityComparer.Instance);
        int heldLists = 0, emptyLists = 0, neighborStores = 0, zeroTrap = 0, unknownBarrier = 0;
        long known = 0, unknown = 0, typed = 0;
        static int Identity(Dictionary<object, int> ids, object value)
        { if (!ids.TryGetValue(value, out int id)) { id = ids.Count; ids.Add(value, id); } return id; }
        static bool HasEvidence(Recovered_RegionConstructionState region, int offset, Recovered_RegionByteEvidence evidence)
        { for (int b = 0; b < 4; b++) if (region.ReadByteObservation(offset + b).Evidence != evidence) return false; return true; }
        for (int i = 0; i < layout.ConstructedCount; i++)
        {
            var region = layout.GetHeldRegionAtTerminalBoundary(i);
            for (int offset = 0; offset < Recovered_RegionConstructionState.SourceExtent; offset++)
            {
                var observation = region.ReadByteObservation(offset); int at = offset * 6;
                BinaryPrimitives.WriteInt32LittleEndian(regionBytes.AsSpan(at), (int)observation.Evidence);
                regionBytes[at + 4] = observation.Value.HasValue ? (byte)1 : (byte)0;
                regionBytes[at + 5] = observation.Value ?? 0;
                if (observation.Value.HasValue) known++;
                else if (observation.Evidence == Recovered_RegionByteEvidence.TypedNodeSlot) typed++;
                else unknown++;
            }
            hash.AppendData(regionBytes);
            for (int slot = 0; slot < 8; slot++)
                if (HasEvidence(region, 0x128 + slot * 4, Recovered_RegionByteEvidence.NeighborIndexAssignmentWrite)) neighborStores++;
            for (int cell = 0; cell < 512; cell++)
            {
                if (region.TryReadUInt32(0x970 + cell * 4, out uint value) && value == 0) zeroTrap++;
                if (HasEvidence(region, 0x170 + cell * 4, Recovered_RegionByteEvidence.Unknown)) unknownBarrier++;
            }
            foreach (var list in new[] { region.ListAt08, region.ListAt38, region.ListAt68, region.ListAt98, region.ListAtC8, region.ListAtF8 })
            {
                heldLists++; if (list.ManagedIsEmpty) emptyLists++;
                BinaryPrimitives.WriteInt32LittleEndian(listBytes, list.ManagedCount);
                listBytes[4] = list.ManagedIsEmpty ? (byte)1 : (byte)0;
                listBytes[5] = list.HeadAt00.LinkAt10 is null ? (byte)1 : (byte)0;
                listBytes[6] = ReferenceEquals(list.HeadAt00.LinkAt08, list.TailAt18) ? (byte)1 : (byte)0;
                listBytes[7] = ReferenceEquals(list.TailAt18.LinkAt10, list.HeadAt00) ? (byte)1 : (byte)0;
                listBytes[8] = list.TailAt18.LinkAt08 is null ? (byte)1 : (byte)0;
                BinaryPrimitives.WriteInt32LittleEndian(listBytes.AsSpan(9), Identity(lists, list));
                BinaryPrimitives.WriteInt32LittleEndian(listBytes.AsSpan(13), Identity(nodes, list.HeadAt00));
                BinaryPrimitives.WriteInt32LittleEndian(listBytes.AsSpan(17), Identity(nodes, list.TailAt18));
                hash.AppendData(listBytes);
            }
        }
        return new(layout.ConstructedCount, heldLists, emptyLists, lists.Count, nodes.Count, known, unknown, typed,
            neighborStores, zeroTrap, unknownBarrier, "GS-LAYOUT-HELD-v1", Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant());
    }
}
