namespace Jianxia2.Server.GS.MovementProbe;

// NEW managed contracts, not original ABI or recovered C++ symbol names.
public readonly record struct ProbeInput(int RegionIndex, int GridX, int GridY,
    int FixedX, int FixedY, int DeltaFixedX, int DeltaFixedY);

public readonly record struct Observed<T>(bool IsKnown, T Value)
{
    public static Observed<T> Known(T value) => new(true, value);
    public static Observed<T> Unknown => new(false, default!);
}

// Values name source directions, not map/world axes inferred from a renderer.
public enum NeighborAxis { NegativeX, PositiveX, NegativeY, PositiveY }

/// <summary>
/// NEW stable, serial, read-only snapshot contract. No world mutation, reentry, or live
/// asynchronous reads. Unknown is explicit. A provider unable to maintain its snapshot
/// must throw MovementTerrainUnavailableException; other programming errors propagate.
/// </summary>
public interface IReadOnlyMovementTerrain
{
    int RegionCount { get; }
    // Region offsets: -X +0x130, +X +0x140, -Y +0x138, +Y +0x128.
    Observed<int> ReadNeighbor(int regionIndex, NeighborAxis axis);
    // Region+0x170+4*(gridX*32+gridY): X-major, 512 uint cells.
    Observed<uint> ReadStaticCell(int regionIndex, int gridX, int gridY);
    // Region+0x1570+(gridY*16+gridX): Y-major, 512 byte cells.
    Observed<byte> ReadOverlay1570(int regionIndex, int gridX, int gridY);
    // Region+0x1170+(gridY*16+gridX): Y-major, 512 byte cells.
    Observed<byte> ReadOverlay1170(int regionIndex, int gridX, int gridY);
}

/// <summary>NEW explicit provider failure, never a fabricated source return.</summary>
public sealed class MovementTerrainUnavailableException(string message) : Exception(message);
public enum ProbeStatus { SourceReturn, InvalidInput, Unsupported }

/// <summary>Diagnostic normalized query coordinates only; never a committed NPC position.</summary>
public readonly record struct ProbeTarget(int RegionIndex, int GridX, int GridY, int FixedX, int FixedY);

/// <summary>
/// Only SourceReturn has SourceCode. SourceSite is the deciding source instruction address,
/// or zero for NEW pre-source validation. Target is null until normalization succeeds.
/// </summary>
public readonly record struct ProbeResult(ProbeStatus Status, int? SourceCode,
    int SourceSite, string Reason, ProbeTarget? Target);
