using System.Buffers.Binary;
using System.Collections.ObjectModel;

namespace Jianxia2.Server.GS.Maps;

public sealed class Recovered_RegionGridException(string message) : FormatException(message);
public enum Recovered_GridWrite { Clear, Replace, Retain }
public enum Recovered_GridLoadOrigin { ObservedOpenFailure, PresentShortFile, PresentSections }
public enum Recovered_TrapSectionStatus { NoStream, TooShort, SizeMismatch, Decoded }

/// <summary>Original section-1 record. Header words +4/+8 and record byte +3 remain unnamed.</summary>
public readonly record struct Recovered_MapTrapRun(byte StartX, byte Y, byte LengthX, byte RawByte3, uint ScriptId)
{
    // 0x6ce412..0x6ce431. A zero-length run at X=16 passes but writes nothing.
    public bool PassesOriginalBounds => Y <= 31 && StartX + LengthX - 1 <= 15;
}

/// <summary>Owned copies of the two 512-dword fields, supplied explicitly by the caller.</summary>
public sealed class Recovered_RegionGridSnapshot
{
    public const int Width = 16, Height = 32, CellCount = Width * Height;
    private readonly uint[] _barrier, _trap;
    public Recovered_RegionGridSnapshot(ReadOnlySpan<uint> barrierAt170, ReadOnlySpan<uint> trapAt970)
    {
        Require(barrierAt170.Length == CellCount && trapAt970.Length == CellCount, "explicit 512-cell state required for each field");
        _barrier = barrierAt170.ToArray(); _trap = trapAt970.ToArray();
    }
    public uint[] CopyBarrierAt170() => (uint[])_barrier.Clone();
    public uint[] CopyTrapAt970() => (uint[])_trap.Clone();
    public uint ReadBarrierRaw(int x, int y) => _barrier[Index(x, y)];
    /// <summary>0x6cf6ca returns zero outside the cell bounds; raw ID bits are preserved.</summary>
    public uint ReadMapTrap(int x, int y) => InBounds(x, y) ? _trap[x * Height + y] : 0;
    /// <summary>0x6cf854 with r9=0, as called by 0x6da05e / Lua TestBarrier. No dynamic overlays.</summary>
    public int QueryStaticBarrier(int x, int y, int withinCellX, int withinCellY)
        => Recovered_RegionGrid.EvaluateStaticBarrier(ReadBarrierRaw(x, y), withinCellX, withinCellY);
    internal static bool InBounds(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height;
    private static int Index(int x, int y)
    {
        Require(InBounds(x, y), "unsafe cell index: original barrier reader has no bounds check");
        return x * Height + y;
    }
    private static void Require(bool condition, string message)
    { if (!condition) throw new Recovered_RegionGridException(message); }
}

/// <summary>A load projection, not a live KRegion. Retain never silently initializes state.</summary>
public sealed class Recovered_RegionGridLoadDecision
{
    private readonly uint[]? _barrier, _trap;
    public Recovered_GridLoadOrigin Origin { get; }
    public Recovered_GridWrite BarrierAt170 { get; }
    public Recovered_GridWrite TrapAt970 { get; }
    public int? OriginalBarrierLoaderReturn { get; }
    public int? OriginalTrapLoaderReturn { get; }
    public Recovered_TrapSectionStatus? TrapSectionStatus { get; }
    public uint? TrapHeaderRaw4 { get; }
    public uint? TrapHeaderRaw8 { get; }
    public ReadOnlyCollection<Recovered_MapTrapRun> Runs { get; }

    internal Recovered_RegionGridLoadDecision(Recovered_GridLoadOrigin origin,
        Recovered_GridWrite barrierWrite, Recovered_GridWrite trapWrite, uint[]? barrier, uint[]? trap,
        int? barrierReturn, int? trapReturn, Recovered_TrapSectionStatus? trapStatus,
        uint? raw4 = null, uint? raw8 = null, Recovered_MapTrapRun[]? runs = null)
    {
        Origin = origin; BarrierAt170 = barrierWrite; TrapAt970 = trapWrite;
        _barrier = barrier; _trap = trap; OriginalBarrierLoaderReturn = barrierReturn;
        OriginalTrapLoaderReturn = trapReturn; TrapSectionStatus = trapStatus;
        TrapHeaderRaw4 = raw4; TrapHeaderRaw8 = raw8;
        Runs = Array.AsReadOnly(runs ?? []);
    }
    public Recovered_RegionGridSnapshot Apply(Recovered_RegionGridSnapshot explicitlySuppliedPriorState)
    {
        ArgumentNullException.ThrowIfNull(explicitlySuppliedPriorState);
        return new(Select(BarrierAt170, _barrier, explicitlySuppliedPriorState.CopyBarrierAt170()),
                   Select(TrapAt970, _trap, explicitlySuppliedPriorState.CopyTrapAt970()));
    }
    private static uint[] Select(Recovered_GridWrite operation, uint[]? value, uint[] prior) => operation switch
    {
        Recovered_GridWrite.Retain => prior,
        Recovered_GridWrite.Clear => new uint[Recovered_RegionGridSnapshot.CellCount],
        Recovered_GridWrite.Replace => value!,
        _ => throw new Recovered_RegionGridException("unknown write operation")
    };
}

public enum Recovered_GsGridLocationStatus { InRange, OutsideMap, UnsupportedSigned16RegionDelta, UnsafeOriginalCellIndex }
public readonly record struct Recovered_GsGridLocation(Recovered_GsGridLocationStatus Status,
    Recovered_RegionCoordinate Region, int? RegionArrayIndex, int CellX, int CellY, int WithinCellX, int WithinCellY)
{
    // Source 0x6da05e returns 255 only for its outside/index-failure branches.
    // An unsupported/unsafe managed input is never fabricated as a source return code.
    public int? StaticBarrierReturnBeforeRegionRead => Status == Recovered_GsGridLocationStatus.OutsideMap ? 255 : null;
}

public static class Recovered_RegionGrid
{
    public const int MaxTrapRuns = 65_536; // NEW bounded parser limit, not an original GS constant.
    /// <summary>Caller observed the whole original open operation fail, not merely a PAK-member miss.</summary>
    public static Recovered_RegionGridLoadDecision ObserveOpenFailure() => new(
        Recovered_GridLoadOrigin.ObservedOpenFailure, Recovered_GridWrite.Clear, Recovered_GridWrite.Clear,
        null, null, 0, 0, Recovered_TrapSectionStatus.NoStream);

    public static Recovered_RegionGridLoadDecision DescribePresent(Recovered_RegionDescriptor region)
    {
        ArgumentNullException.ThrowIfNull(region);
        if (region.LegacyShortFile)
            return new(Recovered_GridLoadOrigin.PresentShortFile, Recovered_GridWrite.Clear,
                Recovered_GridWrite.Retain, null, null, null, null, null);
        // Reuse existing bounded directory/NPC validation. No file is opened here.
        byte[] section0 = region.CopySectionBytes(0), section1 = region.CopySectionBytes(1);
        uint[]? barrier = section0.Length == 2048 ? Decode512(section0) : null;
        uint[] trap = new uint[Recovered_RegionGridSnapshot.CellCount];
        var runs = new List<Recovered_MapTrapRun>();
        var status = Recovered_TrapSectionStatus.TooShort;
        uint? h4 = null, h8 = null;
        if (section1.Length >= 12)
        {
            uint count = U32(section1, 0); h4 = U32(section1, 4); h8 = U32(section1, 8);
            status = Recovered_TrapSectionStatus.SizeMismatch;
            if (12UL + (ulong)count * 8 == (ulong)section1.Length)
            {
                if (count > MaxTrapRuns) throw new Recovered_RegionGridException("trap run budget exceeded");
                status = Recovered_TrapSectionStatus.Decoded;
                for (int i = 0; i < (int)count; i++)
                {
                    int at = 12 + i * 8;
                    var run = new Recovered_MapTrapRun(section1[at], section1[at + 1], section1[at + 2], section1[at + 3], U32(section1, at + 4));
                    runs.Add(run);
                    if (!run.PassesOriginalBounds) continue; // Original skips this record, not the entire section.
                    for (int dx = 0; dx < run.LengthX; dx++) trap[(run.StartX + dx) * 32 + run.Y] = run.ScriptId;
                }
            }
        }
        return new(Recovered_GridLoadOrigin.PresentSections,
            barrier is null ? Recovered_GridWrite.Clear : Recovered_GridWrite.Replace,
            status == Recovered_TrapSectionStatus.Decoded ? Recovered_GridWrite.Replace : Recovered_GridWrite.Clear,
            barrier, trap, barrier is null ? 0 : 1, status == Recovered_TrapSectionStatus.Decoded ? 1 : 0,
            status, h4, h8, runs.ToArray());
    }

    /// <summary>Exact low-nibble result for the static mode of 0x6cf854. Labels such as walkable are not inferred.</summary>
    public static int EvaluateStaticBarrier(uint raw, int withinCellX, int withinCellY)
    {
        int code = (int)(raw & 15), shape = (int)((raw >> 4) & 15);
        if (code == 0) return 0;
        int sum = unchecked(withinCellX + withinCellY); // x86 LEA operates modulo 2^32.
        return shape switch
        {
            2 when sum > 32 => 0,
            3 when withinCellX < withinCellY => 0,
            4 when withinCellX > withinCellY => 0,
            5 when sum <= 31 => 0,
            _ => code
        };
    }

    /// <summary>Safe source-coordinate subset of 0x6da05e; no Unity coordinates and no region lookup/creation.</summary>
    public static Recovered_GsGridLocation LocateGsPoint(Recovered_RegionRect rect, int gsX, int gsY)
    {
        if (rect.Left < 0 || rect.Top < 0 || rect.Right > 65535 || rect.Bottom > 65535 ||
            rect.Right < rect.Left || rect.Bottom < rect.Top || (long)rect.Width * rect.Height > Recovered_MapInputs.MaxRegions)
            throw new Recovered_RegionGridException("invalid bounded source map rectangle");
        int rx = gsX / 512, ry = gsY / 1024; // Signed truncation, not floor.
        var region = new Recovered_RegionCoordinate(rx, ry);
        if (rx < rect.Left || rx > rect.Right || ry < rect.Top || ry > rect.Bottom)
            return new(Recovered_GsGridLocationStatus.OutsideMap, region, null, 0, 0, 0, 0);
        int dx = rx - rect.Left, dy = ry - rect.Top;
        // 0x6dd720 narrows these differences to signed16. Do not reproduce a negative native array index.
        if (dx > short.MaxValue || dy > short.MaxValue)
            return new(Recovered_GsGridLocationStatus.UnsupportedSigned16RegionDelta, region, null, 0, 0, 0, 0);
        int localX = gsX - rx * 512, localY = gsY - ry * 1024;
        int cx = localX / 32, cy = localY / 32, ix = localX - cx * 32, iy = localY - cy * 32;
        int index = checked(dy * rect.Width + dx);
        return new(Recovered_RegionGridSnapshot.InBounds(cx, cy) ? Recovered_GsGridLocationStatus.InRange :
            Recovered_GsGridLocationStatus.UnsafeOriginalCellIndex, region, index, cx, cy, ix, iy);
    }
    private static uint[] Decode512(ReadOnlySpan<byte> bytes)
    {
        var values = new uint[512]; for (int i = 0; i < values.Length; i++) values[i] = U32(bytes, i * 4); return values;
    }
    private static uint U32(ReadOnlySpan<byte> bytes, int at) => BinaryPrimitives.ReadUInt32LittleEndian(bytes[at..]);
}
