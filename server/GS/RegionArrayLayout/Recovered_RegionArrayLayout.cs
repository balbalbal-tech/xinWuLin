using System.Security.Cryptography;
using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.PathContext;
using Jianxia2.Server.GS.RegionConstruction;

namespace Jianxia2.Server.GS.RegionArrayLayout;

public sealed class Recovered_RegionArrayLayoutException(string message) : InvalidOperationException(message);

/// <summary>NEW observation checkpoints within the source normal layout segment. They are
/// not original return codes, native program counters, or a world-ready state.</summary>
public enum Recovered_RegionLayoutPhase
{
    ConstructNextRegion, PublishConstructedArray, FormatMapPrefix, SetPrefix,
    AssignCoordinates, ResetRegion, StoreOwnIndex, AssignNeighborIndices,
    LayoutBoundaryAt6dac3f, NewUnsupportedPrefixObservation
}

/// <summary>NEW resource limits. Byte budget counts region byte/evidence arrays and reference
/// slots, not CLR object headers. Object counts are bounded independently by MaximumRegions.</summary>
public sealed record Recovered_RegionLayoutBudget(int MaximumRegions = 1024, long MaximumAccountedBytes = 64 * 1024 * 1024);

/// <summary>Owns actual constructed regions and an explicit observed path context. Composes
/// only the normal source layout from6da8f8 through6dac3f, following parsed descriptor admission.
/// No source files, entity callbacks, destructor, native allocation, or world scheduler run.</summary>
public sealed class Recovered_RegionArrayLayout
{
    public const int ManagedMaximumRegions = 4096;
    public const long ManagedMaximumAccountedBytes = 256L * 1024 * 1024;
    private readonly Recovered_RegionConstructionState?[] regions;
    private readonly byte[] mapStem;
    private readonly Recovered_PathContext context;
    private Recovered_ObservedPath? prefixInput;
    private int currentIndex;
    private Recovered_RegionSlotArithmetic currentSlot;

    public int MapId { get; }
    public Recovered_RegionRect Rect { get; }
    public int WidthAt20 { get; }
    public int HeightAt24 { get; }
    public int CountAt28 { get; }
    public long SourceAllocationRequestBytes { get; }
    public long AccountedManagedPayloadBytes { get; }
    public string MapStemSha256 { get; }
    public string RawRectSha256 { get; }
    public int ConstructedCount { get; private set; }
    public int PlacedCount { get; private set; }
    public int PrefixSetCount { get; private set; }
    /// <summary>Source world+18 pointer-store checkpoint only; not live-world registration,
    /// inter-thread publication, or managed external visibility.</summary>
    public bool ArrayPublishedAt6da9d1 { get; private set; }
    public Recovered_RegionLayoutPhase Phase { get; private set; } = Recovered_RegionLayoutPhase.ConstructNextRegion;
    public string? NewUnsupportedReason { get; private set; }
    public int? LastCompletedSourceCheckpoint { get; private set; }
    public bool IsTerminal => Phase is Recovered_RegionLayoutPhase.LayoutBoundaryAt6dac3f
        or Recovered_RegionLayoutPhase.NewUnsupportedPrefixObservation;

    private Recovered_RegionArrayLayout(Recovered_MapDescriptor map, Recovered_ObservedPath root,
        Recovered_ObservedPath prefix, Recovered_RegionLayoutBudget budget)
    {
        ArgumentNullException.ThrowIfNull(map); ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(prefix); ArgumentNullException.ThrowIfNull(budget);
        if (budget.MaximumRegions is < 1 or > ManagedMaximumRegions ||
            budget.MaximumAccountedBytes is < 1 or > ManagedMaximumAccountedBytes)
            throw new Recovered_RegionArrayLayoutException("NEW admission: invalid managed layout budget.");
        Rect = map.Rect; WidthAt20 = Rect.Width; HeightAt24 = Rect.Height; CountAt28 = Rect.Count;
        // Descriptor safe subset makes these equal to source signed32 calculations without overflow.
        if (WidthAt20 <= 0 || HeightAt24 <= 0 || CountAt28 <= 0 || CountAt28 > budget.MaximumRegions)
            throw new Recovered_RegionArrayLayoutException("NEW admission: region count exceeds managed budget.");
        AccountedManagedPayloadBytes = checked((long)CountAt28 *
            (Recovered_RegionConstructionState.SourceExtent * (1 + sizeof(int)) + IntPtr.Size));
        if (AccountedManagedPayloadBytes > budget.MaximumAccountedBytes)
            throw new Recovered_RegionArrayLayoutException("NEW admission: region payload budget exceeded.");
        MapId = map.MapId; mapStem = map.CopyMapStemBytes();
        MapStemSha256 = HexSha(mapStem); RawRectSha256 = HexSha(map.CopyRawRectBytes());
        SourceAllocationRequestBytes = checked((long)CountAt28 * Recovered_RegionConstructionState.SourceExtent + 8);
        context = new(root, prefix); // Explicit observations are copied; no warm globals assumed.
        regions = new Recovered_RegionConstructionState?[CountAt28]; // NEW managed reference allocation only.
    }

    /// <summary>Admits the bounded descriptor domain and owns observations. Does not yet
    /// construct any region. Failed admission has no source-equivalence/rollback claim.</summary>
    public static Recovered_RegionArrayLayout Recovered_BeginNormalLayoutAt6da8f8(
        Recovered_MapDescriptor map, Recovered_ObservedPath explicitlyObservedGameRoot,
        Recovered_ObservedPath explicitlyObservedPrefixStorage, Recovered_RegionLayoutBudget? budget = null)
        => new(map, explicitlyObservedGameRoot, explicitlyObservedPrefixStorage, budget ?? new());

    /// <summary>One whole closed source operation. NEW checkpoints preserve completed prior
    /// operations; they do not model native allocation failures or C++ exception unwinding.
    /// Instances require exclusive caller use. No caller callbacks are accepted.</summary>
    public Recovered_RegionLayoutPhase Recovered_AdvanceNormalLayout()
    {
        switch (Phase)
        {
            case Recovered_RegionLayoutPhase.ConstructNextRegion:
                regions[ConstructedCount] = Recovered_RegionConstructionState.Recovered_ConstructAt6cdbfc();
                ConstructedCount++; LastCompletedSourceCheckpoint = 0x6da949;
                if (ConstructedCount == CountAt28) Phase = Recovered_RegionLayoutPhase.PublishConstructedArray;
                break;
            case Recovered_RegionLayoutPhase.PublishConstructedArray:
                ArrayPublishedAt6da9d1 = true; LastCompletedSourceCheckpoint = 0x6da9d1;
                Phase = Recovered_RegionLayoutPhase.FormatMapPrefix; break;
            case Recovered_RegionLayoutPhase.FormatMapPrefix:
                // Original sprintf13cfabd is literally "\\maps\\%s" using List[mapId] stem.
                // No dirname, .wor trimming, encoding conversion, or host path operation.
                prefixInput = new([.. "\\maps\\"u8, .. mapStem, 0]);
                LastCompletedSourceCheckpoint = 0x6da9f2;
                Phase = Recovered_RegionLayoutPhase.SetPrefix; break;
            case Recovered_RegionLayoutPhase.SetPrefix:
                try { context.Recovered_SetPrefixAtF55fa3(prefixInput!); }
                catch (Recovered_PathContextException ex)
                {
                    // Frozen helper's NEW atomic admission, not source partial-memory fault behavior.
                    // All constructed objects / any previously completed placements stay held.
                    NewUnsupportedReason = ex.Message;
                    Phase = Recovered_RegionLayoutPhase.NewUnsupportedPrefixObservation; break;
                }
                PrefixSetCount++; LastCompletedSourceCheckpoint = 0x6daa19;
                Phase = Recovered_RegionLayoutPhase.AssignCoordinates; break;
            case Recovered_RegionLayoutPhase.AssignCoordinates:
                currentSlot = Recovered_RegionConstructionState.Recovered_CalculateSlotAt6daa1e(
                    WidthAt20, Rect.Left, Rect.Top, currentIndex % WidthAt20, currentIndex / WidthAt20);
                // This complete frozen callee returns1 for every admitted input; source tests EAX.
                int returned = Current.Recovered_AssignCoordinatesAt6cde00(currentSlot.RegionXForEsi, currentSlot.RegionYForEdx);
                if (returned != 1) throw new Recovered_RegionArrayLayoutException("Closed coordinate dependency contract changed.");
                LastCompletedSourceCheckpoint = 0x6daa6f;
                Phase = Recovered_RegionLayoutPhase.ResetRegion; break;
            case Recovered_RegionLayoutPhase.ResetRegion:
                Current.Recovered_ResetAt6cdd74(); LastCompletedSourceCheckpoint = 0x6daa9b;
                Phase = Recovered_RegionLayoutPhase.StoreOwnIndex; break;
            case Recovered_RegionLayoutPhase.StoreOwnIndex:
                Current.Recovered_StoreArrayIndexAt6daabd(currentSlot.IndexBitsForDword00);
                LastCompletedSourceCheckpoint = 0x6daabd;
                Phase = Recovered_RegionLayoutPhase.AssignNeighborIndices; break;
            case Recovered_RegionLayoutPhase.AssignNeighborIndices:
                var result = Current.Recovered_AssignNeighborIndicesAt6daacb(WidthAt20, HeightAt24, Rect.Left, Rect.Top);
                if (result.Status != Recovered_RegionNeighborStatus.AppliedEightStores)
                    throw new Recovered_RegionArrayLayoutException("Closed coordinate writes no longer supplied the neighbor inputs.");
                LastCompletedSourceCheckpoint = 0x6dac01; PlacedCount++; currentIndex++;
                Phase = currentIndex == CountAt28 ? Recovered_RegionLayoutPhase.LayoutBoundaryAt6dac3f : Recovered_RegionLayoutPhase.SetPrefix;
                break;
            case Recovered_RegionLayoutPhase.LayoutBoundaryAt6dac3f:
            case Recovered_RegionLayoutPhase.NewUnsupportedPrefixObservation:
                break; // NEW terminal observation is idempotent, not an original function return.
            default: throw new Recovered_RegionArrayLayoutException("Invalid managed phase.");
        }
        return Phase;
    }

    public Recovered_RegionLayoutPhase Recovered_RunToLayoutBoundary()
    {
        // Finite: Count constructor steps +2 publication/format steps +5 steps per region.
        while (!IsTerminal) Recovered_AdvanceNormalLayout();
        return Phase;
    }

    public Recovered_RegionByteObservation ObserveConstructedRegionByte(int index, int offset)
        => Constructed(index).ReadByteObservation(offset);
    public Recovered_ObservedPath CopyRootObservation() => context.CopyRootObservation();
    public Recovered_ObservedPath CopyPrefixObservation() => context.CopyPrefixObservation();
    public byte[] CopyMapStemBytes() => (byte[])mapStem.Clone();
    public byte[]? CopyFormattedPrefixArgumentBytes() => prefixInput?.CopyCStringBytes();

    /// <summary>Returns the actual held object only at a terminal boundary. A NEW unsupported
    /// boundary may expose constructor-only state, never a ready/placed-region guarantee.</summary>
    public Recovered_RegionConstructionState GetHeldRegionAtTerminalBoundary(int index)
    {
        if (!IsTerminal) throw new Recovered_RegionArrayLayoutException("NEW ownership: held mutation is available only at a terminal boundary.");
        return Constructed(index);
    }
    public Recovered_PathContext GetHeldPathContextAtTerminalBoundary()
    {
        if (!IsTerminal) throw new Recovered_RegionArrayLayoutException("NEW ownership: path mutation requires a terminal boundary.");
        return context;
    }
    private Recovered_RegionConstructionState Current => regions[currentIndex]!;
    private Recovered_RegionConstructionState Constructed(int index)
    {
        if (index < 0 || index >= ConstructedCount) throw new ArgumentOutOfRangeException(nameof(index));
        return regions[index]!;
    }
    private static string HexSha(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
}
