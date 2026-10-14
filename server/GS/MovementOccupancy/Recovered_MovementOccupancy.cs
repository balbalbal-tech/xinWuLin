using System.Collections.ObjectModel;

namespace Jianxia2.Server.GS.MovementOccupancy;

public enum Recovered_OccupancyStatus
{
    SourceReturned,
    NewUnsupportedMode3,
    NewUnsupportedMissingState,
    NewUnsupportedUnknownByte
}
public enum Recovered_OccupancyAccessKind { Read, Write }

/// <summary>NEW logical-cell trace, not a machine-instruction trace. Repeated native reads
/// are folded under exclusive ownership. Read has Before=After, including null for unknown.</summary>
public readonly record struct Recovered_OccupancyAccess(
    Recovered_OccupancyAccessKind Kind, int RegionByteOffset, byte? Before, byte? After);

public sealed class Recovered_OccupancyResult
{
    public Recovered_OccupancyStatus Status { get; }
    public int? SourceReturn { get; }
    public int? UnknownRegionByteOffset { get; }
    public ReadOnlyCollection<Recovered_OccupancyAccess> Accesses { get; }
    internal Recovered_OccupancyResult(Recovered_OccupancyStatus status, int? sourceReturn,
        int? unknownOffset, List<Recovered_OccupancyAccess> accesses)
    {
        Status = status; SourceReturn = sourceReturn; UnknownRegionByteOffset = unknownOffset;
        Accesses = Array.AsReadOnly(accesses.ToArray());
    }
}

/// <summary>NEW isolated, caller-owned observed model; NOT a second live KRegion.
/// Copies exactly three explicit nullable-byte planes. Null remains unknown, never zero.
/// The caller supplies evidence provenance; it is a claim, not automatic source verification.
/// No constructor-zero factory or live adapter is provided. Mutations/snapshots serialize.
/// After an unsupported unknown read, earlier writes remain: do not blindly retry the call.</summary>
public sealed class New_OwnedOccupancyState
{
    public const int CellCount = 512;
    private readonly byte?[][] planes;
    internal object Sync { get; } = new();
    public string Provenance { get; }
    public New_OwnedOccupancyState(ReadOnlySpan<byte?> observed1170,
        ReadOnlySpan<byte?> observed1370, ReadOnlySpan<byte?> observed1570, string provenance)
    {
        if (observed1170.Length != CellCount || observed1370.Length != CellCount || observed1570.Length != CellCount)
            throw new ArgumentException("Each explicitly observed plane must contain exactly 512 nullable bytes.");
        ArgumentException.ThrowIfNullOrWhiteSpace(provenance);
        planes = [observed1170.ToArray(), observed1370.ToArray(), observed1570.ToArray()];
        Provenance = provenance;
    }
    public byte?[] CopyPlane(int sourceOffset)
    {
        lock (Sync) return (byte?[])planes[PlaneIndex(sourceOffset)].Clone();
    }
    internal byte? Read(int sourceOffset, int index) => planes[PlaneIndex(sourceOffset)][index];
    internal void Write(int sourceOffset, int index, byte value) => planes[PlaneIndex(sourceOffset)][index] = value;
    private static int PlaneIndex(int sourceOffset) => sourceOffset switch
    {
        0x1170 => 0, 0x1370 => 1, 0x1570 => 2,
        _ => throw new ArgumentOutOfRangeException(nameof(sourceOffset), "Only the three byte-count planes are modeled.")
    };
}

/// <summary>Finite source leaf semantics only: Add6cfab6 / Remove6d048c modes0/1/2.
/// Raw mode is NOT mobile TID, source NPC kind, Ready, entry or a movement completion.</summary>
public static class Recovered_MovementOccupancy
{
    public const string SourceElfSha256 = "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf";
    private static readonly (int X, int Y)[] FootprintOrder =
        [(0, 1), (0, -1), (0, 0), (1, 1), (1, -1), (1, 0), (-1, 1), (-1, -1), (-1, 0)];

    /// <summary>The fifth source argument is unused in modes0/1/2.</summary>
    public static Recovered_OccupancyResult AddAt6cfab6(New_OwnedOccupancyState? state,
        int x, int y, int mode, int value) => Mutate(state, x, y, mode, true);
    public static Recovered_OccupancyResult RemoveAt6d048c(New_OwnedOccupancyState? state,
        int x, int y, int mode) => Mutate(state, x, y, mode, false);

    private static Recovered_OccupancyResult Mutate(New_OwnedOccupancyState? state,
        int x, int y, int mode, bool add)
    {
        var trace = new List<Recovered_OccupancyAccess>(20);
        // Entry coordinates are checked before selecting any mode or touching region state.
        if (x < 0 || x > 15 || y < 0 || y > 31) return Returned(0, trace);
        if (mode < 0 || mode > 3) return Returned(0, trace);
        // Source mode3 is valid DWORD owner-overwrite behavior, outside this finite module.
        if (mode == 3) return Unsupported(Recovered_OccupancyStatus.NewUnsupportedMode3, null, trace);
        if (state is null) return Unsupported(Recovered_OccupancyStatus.NewUnsupportedMissingState, null, trace);
        lock (state.Sync)
        {
            int plane = mode == 1 ? 0x1370 : 0x1170;
            int index = y * 16 + x;
            byte? center = Read(state, plane, index, trace);
            if (center is null) return Unsupported(Recovered_OccupancyStatus.NewUnsupportedUnknownByte, plane + index, trace);
            if (Terminal(center.Value, add)) return Returned(0, trace);
            Write(state, plane, index, center.Value, add, trace);
            if (mode != 2) return Returned(1, trace);
            // The source writes center first. Each footprint byte is independently clipped
            // and saturated. Unknown data stops this NEW host projection WITHOUT rollback.
            foreach (var (dx, dy) in FootprintOrder)
            {
                int fx = x + dx, fy = y + dy;
                if (fx < 0 || fx > 15 || fy < 0 || fy > 31) continue;
                int footprintIndex = fy * 16 + fx;
                byte? prior = Read(state, 0x1570, footprintIndex, trace);
                if (prior is null)
                    return Unsupported(Recovered_OccupancyStatus.NewUnsupportedUnknownByte, 0x1570 + footprintIndex, trace);
                if (!Terminal(prior.Value, add)) Write(state, 0x1570, footprintIndex, prior.Value, add, trace);
            }
            return Returned(1, trace);
        }
    }
    private static bool Terminal(byte value, bool add) => value == (add ? byte.MaxValue : byte.MinValue);
    private static byte? Read(New_OwnedOccupancyState state, int plane, int index, List<Recovered_OccupancyAccess> trace)
    {
        byte? value = state.Read(plane, index);
        trace.Add(new(Recovered_OccupancyAccessKind.Read, plane + index, value, value));
        return value;
    }
    private static void Write(New_OwnedOccupancyState state, int plane, int index, byte before,
        bool add, List<Recovered_OccupancyAccess> trace)
    {
        byte after = checked((byte)(before + (add ? 1 : -1)));
        state.Write(plane, index, after);
        trace.Add(new(Recovered_OccupancyAccessKind.Write, plane + index, before, after));
    }
    private static Recovered_OccupancyResult Returned(int value, List<Recovered_OccupancyAccess> trace)
        => new(Recovered_OccupancyStatus.SourceReturned, value, null, trace);
    private static Recovered_OccupancyResult Unsupported(Recovered_OccupancyStatus status, int? offset,
        List<Recovered_OccupancyAccess> trace) => new(status, null, offset, trace);
}
