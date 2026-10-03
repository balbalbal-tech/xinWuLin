using System.Security.Cryptography;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.Maps;

namespace Jianxia2.Server.GS.WorldMap;

public enum Recovered_MapQueryStatus
{
    Resolved, OutsideMap, CoordinateUnsupported, RegionNotObserved,
    SourceReadRejected, RegionFormatRejected, PriorStateRequired, PriorStateMismatch
}
public enum Recovered_MapFieldStatus { Known, NotApplicable, NotObserved, Rejected, Unsupported, MissingPrior, PriorMismatch }
public readonly record struct Recovered_MapField<T>(Recovered_MapFieldStatus Status, T? Value) where T : struct
{
    public bool IsKnown => Status == Recovered_MapFieldStatus.Known;
}
public enum Recovered_MapUnrestoredOperation { Unsupported }
public enum Recovered_MapMovementExecution { NotPerformed }

/// <summary>Caller explicitly identifies the prior region. State is copied; it is never cached or mutated.</summary>
public sealed class Recovered_MapRegionPrior
{
    internal Recovered_RegionGridSnapshot Snapshot { get; }
    public int MapId { get; }
    public Recovered_RegionCoordinate Region { get; }
    public Recovered_MapRegionPrior(int mapId, Recovered_RegionCoordinate region, Recovered_RegionGridSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        MapId = mapId; Region = region;
        Snapshot = new(snapshot.CopyBarrierAt170(), snapshot.CopyTrapAt970());
    }
}

public sealed record Recovered_MapGridLoadSummary(
    Recovered_GridLoadOrigin Origin, Recovered_GridWrite BarrierWrite, Recovered_GridWrite TrapWrite,
    int? BarrierLoaderReturn, int? TrapLoaderReturn, Recovered_TrapSectionStatus? TrapSectionStatus);

/// <summary>Source metadata and independently known fields; neither success nor code 0 admits movement.</summary>
public sealed record Recovered_MapPointQuery(
    int MapId, int GsX, int GsY, Recovered_MapQueryStatus Status, Recovered_GsGridLocation Location,
    Recovered_MapField<int> StaticBarrier, Recovered_MapField<uint> MapTrapScriptId,
    string? RequestedPathHex, uint? RequestedMemberId, Recovered_FileOrigin? Origin,
    int? ContentBytes, string? ContentSha256, Recovered_MapGridLoadSummary? Load,
    bool UsedExplicitPrior, bool UsedIrrelevantManagedPlaceholder, bool CacheHit, string? Rejection)
{
    public Recovered_MapUnrestoredOperation DynamicBarrier => Recovered_MapUnrestoredOperation.Unsupported;
    public Recovered_MapUnrestoredOperation PathPlanning => Recovered_MapUnrestoredOperation.Unsupported;
    public Recovered_MapMovementExecution Movement => Recovered_MapMovementExecution.NotPerformed;
    public bool ScriptExecuted => false;
}

public readonly record struct Recovered_WorldMapCacheStatistics(int Entries, long OwnedGridBytes, long SourceReadAttempts, long Hits);

/// <summary>
/// NEW read-only composition of the recovered source selector, map descriptor and static grid contract.
/// An instance binds exactly one immutable descriptor/source pair. It never opens host paths, creates
/// KSubWorld/KRegion objects, executes scripts, or emulates the original global warm package cache.
/// </summary>
public sealed class Recovered_WorldMapQuery
{
    public const int MaximumCacheEntries = 4096;
    public const long MaximumOwnedGridBytes = 16 * 1024 * 1024;
    private const int SnapshotBytes = 512 * 4 * 2;
    // Safe solely because every field is replaced/cleared before use; not an original constructor state.
    private static readonly Recovered_RegionGridSnapshot IrrelevantPlaceholder = new(new uint[512], new uint[512]);
    private readonly Recovered_MapDescriptor _map;
    private readonly Recovered_GsFileSource _source;
    private readonly int _maxCacheEntries, _maxRegionBytes;
    private readonly long _maxOwnedGridBytes;
    private readonly object _gate = new();
    private readonly Dictionary<Recovered_RegionCoordinate, Entry> _cache = [];
    private long _gridBytes, _reads, _hits;

    private sealed record Entry(Recovered_MapQueryStatus Status, string PathHex, uint MemberId,
        Recovered_FileOrigin? Origin, int? ContentBytes, string? Sha256,
        Recovered_MapGridLoadSummary? Load, Recovered_RegionGridSnapshot? Snapshot,
        Recovered_RegionGridLoadDecision? RetainDecision, string? Rejection)
    {
        public int OwnedGridBytes => Snapshot is null ? 0 : SnapshotBytes;
    }

    public Recovered_WorldMapQuery(Recovered_MapDescriptor map, Recovered_GsFileSource source,
        int maxCacheEntries = 512, long maxOwnedGridBytes = 2 * 1024 * 1024,
        int maxRegionBytes = Recovered_MapInputs.MaxRegionBytes)
    {
        ArgumentNullException.ThrowIfNull(map); ArgumentNullException.ThrowIfNull(source);
        if (maxCacheEntries is < 0 or > MaximumCacheEntries || maxOwnedGridBytes is < 0 or > MaximumOwnedGridBytes ||
            maxRegionBytes is < 52 or > Recovered_MapInputs.MaxRegionBytes)
            throw new ArgumentOutOfRangeException(nameof(maxCacheEntries), "NEW bounded cache/member limits invalid");
        _map = map; _source = source; _maxCacheEntries = maxCacheEntries;
        _maxOwnedGridBytes = maxOwnedGridBytes; _maxRegionBytes = maxRegionBytes;
    }
    public int MapId => _map.MapId;
    public Recovered_WorldMapCacheStatistics CacheStatistics
    { get { lock (_gate) return new(_cache.Count, _gridBytes, _reads, _hits); } }

    public Recovered_MapPointQuery QueryGsPoint(int gsX, int gsY, Recovered_MapRegionPrior? explicitPrior = null)
    {
        var location = Recovered_RegionGrid.LocateGsPoint(_map.Rect, gsX, gsY);
        if (location.Status == Recovered_GsGridLocationStatus.OutsideMap)
            return Result(Recovered_MapQueryStatus.OutsideMap, Known(255), Unknown<uint>(Recovered_MapFieldStatus.NotApplicable));
        if (location.Status != Recovered_GsGridLocationStatus.InRange)
            return Result(Recovered_MapQueryStatus.CoordinateUnsupported, Unknown<int>(Recovered_MapFieldStatus.Unsupported), Unknown<uint>(Recovered_MapFieldStatus.Unsupported));

        Entry entry; bool hit;
        lock (_gate)
        {
            hit = _cache.TryGetValue(location.Region, out var cached);
            if (hit) { _hits++; entry = cached!; }
            else
            {
                _reads++; entry = ReadRegion(location.Region);
                // Cache saturation changes performance only. An uncached query still returns its real result.
                if (_cache.Count < _maxCacheEntries && entry.OwnedGridBytes <= _maxOwnedGridBytes - _gridBytes)
                { _cache.Add(location.Region, entry); _gridBytes += entry.OwnedGridBytes; }
            }
        }
        if (entry.Status != Recovered_MapQueryStatus.Resolved)
        {
            var field = entry.Status == Recovered_MapQueryStatus.RegionNotObserved ? Recovered_MapFieldStatus.NotObserved : Recovered_MapFieldStatus.Rejected;
            return Result(entry.Status, Unknown<int>(field), Unknown<uint>(field), entry, hit);
        }
        if (entry.RetainDecision is not null)
        {
            // The short-file branch clears Barrier unconditionally but retains the old MapTrap field.
            // Preserve partial knowledge rather than materializing an invented zero MapTrap array.
            if (explicitPrior is null)
                return Result(Recovered_MapQueryStatus.PriorStateRequired, Known(0), Unknown<uint>(Recovered_MapFieldStatus.MissingPrior), entry, hit);
            if (explicitPrior.MapId != _map.MapId || explicitPrior.Region != location.Region)
                return Result(Recovered_MapQueryStatus.PriorStateMismatch, Known(0), Unknown<uint>(Recovered_MapFieldStatus.PriorMismatch), entry, hit);
            var applied = entry.RetainDecision.Apply(explicitPrior.Snapshot);
            return Result(Recovered_MapQueryStatus.Resolved, Known(applied.QueryStaticBarrier(location.CellX, location.CellY, location.WithinCellX, location.WithinCellY)),
                Known(applied.ReadMapTrap(location.CellX, location.CellY)), entry, hit, usedPrior: true);
        }
        var snapshot = entry.Snapshot!;
        return Result(Recovered_MapQueryStatus.Resolved, Known(snapshot.QueryStaticBarrier(location.CellX, location.CellY, location.WithinCellX, location.WithinCellY)),
            Known(snapshot.ReadMapTrap(location.CellX, location.CellY)), entry, hit, placeholder: true);

        Recovered_MapPointQuery Result(Recovered_MapQueryStatus status, Recovered_MapField<int> barrier,
            Recovered_MapField<uint> trap, Entry? e = null, bool cacheHit = false, bool usedPrior = false, bool placeholder = false)
            => new(_map.MapId, gsX, gsY, status, location, barrier, trap, e?.PathHex, e?.MemberId, e?.Origin,
                e?.ContentBytes, e?.Sha256, e?.Load, usedPrior, placeholder, cacheHit, e?.Rejection);
    }

    private Entry ReadRegion(Recovered_RegionCoordinate region)
    {
        byte[] path = _map.GetRegionPath(region); string hex = Convert.ToHexString(path);
        uint id = Recovered_KapkArchive.FilenameHash(path); Recovered_FileRead? read;
        try
        {
            if (!_source.TryRead(path, out read))
                return new(Recovered_MapQueryStatus.RegionNotObserved, hex, id, null, null, null, null, null, null, null);
        }
        catch (Recovered_KapkException exception)
        {
            // FileSource does not return origin/bytes when extracting the selected member fails.
            // Do not invent its identity, a digest, or a later-package fallback.
            return new(Recovered_MapQueryStatus.SourceReadRejected, hex, id, null, null, null, null, null, null, exception.Message);
        }
        byte[] bytes = read!.Bytes;
        string sha = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        try
        {
            if (bytes.Length > _maxRegionBytes)
                throw new Recovered_RegionGridException("supplied region exceeds NEW member-byte budget");
            var descriptor = Recovered_MapInputs.ParseRegion(bytes);
            var plan = Recovered_RegionGrid.DescribePresent(descriptor);
            var summary = new Recovered_MapGridLoadSummary(plan.Origin, plan.BarrierAt170, plan.TrapAt970,
                plan.OriginalBarrierLoaderReturn, plan.OriginalTrapLoaderReturn, plan.TrapSectionStatus);
            bool retain = plan.BarrierAt170 == Recovered_GridWrite.Retain || plan.TrapAt970 == Recovered_GridWrite.Retain;
            return new(Recovered_MapQueryStatus.Resolved, hex, id, read.Origin, bytes.Length, sha, summary,
                retain ? null : plan.Apply(IrrelevantPlaceholder), retain ? plan : null, null);
        }
        catch (Exception exception) when (exception is Recovered_MapInputException or Recovered_RegionGridException)
        {
            return new(Recovered_MapQueryStatus.RegionFormatRejected, hex, id, read.Origin, bytes.Length, sha,
                null, null, null, exception.Message);
        }
    }
    private static Recovered_MapField<T> Known<T>(T value) where T : struct => new(Recovered_MapFieldStatus.Known, value);
    private static Recovered_MapField<T> Unknown<T>(Recovered_MapFieldStatus status) where T : struct => new(status, null);
}
