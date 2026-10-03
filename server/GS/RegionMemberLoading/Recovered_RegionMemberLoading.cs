using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.PathContext;
using Jianxia2.Server.GS.RegionConstruction;

namespace Jianxia2.Server.GS.RegionMemberLoading;

public enum Recovered_RegionOpenKnowledge { SuppliedSourceUnobserved, ObservedWholeOpenFailure, ObservedOpenedBytes }

/// <summary>Explicit caller observation, not an automatic filesystem fallback or native stream.
/// Opened bytes assert stable content plus successful in-range reads/seeks only; release is unresolved.</summary>
public sealed class Recovered_RegionOpenObservation
{
    private readonly byte[] data;
    public const int MaximumBytes = 8 * 1024 * 1024;
    public Recovered_RegionOpenKnowledge Knowledge { get; }
    public string ObservationId { get; }
    public Recovered_FileOrigin? Origin { get; }
    public string? ContentSha256 { get; }
    internal ReadOnlySpan<byte> Data => data;
    private Recovered_RegionOpenObservation(Recovered_RegionOpenKnowledge knowledge, string id,
        ReadOnlySpan<byte> bytes, Recovered_FileOrigin? origin)
    {
        if (string.IsNullOrWhiteSpace(id) || id.Length > 256) throw new ArgumentException("Bounded explicit observation ID required.");
        if (bytes.Length > MaximumBytes) throw new ArgumentException("NEW member byte budget exceeded.");
        Knowledge = knowledge; ObservationId = id; data = bytes.ToArray(); Origin = origin;
        ContentSha256 = knowledge == Recovered_RegionOpenKnowledge.ObservedOpenedBytes
            ? Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant() : null;
    }
    public static Recovered_RegionOpenObservation Unobserved(string sourceProfileId)
        => new(Recovered_RegionOpenKnowledge.SuppliedSourceUnobserved, sourceProfileId, [], null);
    public static Recovered_RegionOpenObservation WholeOpenFailed(string explicitObservationId)
        => new(Recovered_RegionOpenKnowledge.ObservedWholeOpenFailure, explicitObservationId, [], null);
    public static Recovered_RegionOpenObservation OpenedBytes(Recovered_FileRead explicitRead)
    {
        ArgumentNullException.ThrowIfNull(explicitRead); ArgumentNullException.ThrowIfNull(explicitRead.Origin);
        ArgumentNullException.ThrowIfNull(explicitRead.Bytes);
        if (!Enum.IsDefined(explicitRead.Origin.Kind)) throw new ArgumentException("Unknown supplied origin kind.");
        return new(Recovered_RegionOpenKnowledge.ObservedOpenedBytes, explicitRead.Origin.SourceId, explicitRead.Bytes, explicitRead.Origin);
    }
    public byte[] CopyBytes() => (byte[])data.Clone();
}

public enum Recovered_RegionMemberPhase
{
    ClassifyObservation, ReadDirectory, LoadBarrier, LoadMapTrap, ExamineNpcSection, ExamineObjectSection,
    FailedOpenLoadBarrier, FailedOpenLoadMapTrap, FailedOpenNullRelease,
    SuppliedSourceUnobserved, SourceReturned1AfterWholeOpenFailure,
    PendingNpcRecordAt6ce51e, PendingObjectRecordAt7b2fe4, PendingFileReleaseAt6ce270, NewUnsupportedInput
}

/// <summary>Actual held-region effects in source order through the first unclosed callback/release.
/// Raw filename output is data only; it is never passed automatically to FileSource or System.IO.</summary>
public sealed class Recovered_RegionMemberLoading
{
    private readonly Recovered_RegionConstructionState region;
    private readonly Recovered_RegionOpenObservation observation;
    private readonly byte[] filename;
    private readonly uint[] offsets = new uint[6], sizes = new uint[6];
    private int headerBytes;
    public int WorldField08Operand { get; }
    public int RegionXOperand { get; }
    public int RegionYOperand { get; }
    public Recovered_RegionMemberPhase Phase { get; private set; } = Recovered_RegionMemberPhase.ClassifyObservation;
    public int? OriginalBarrierLoaderReturn { get; private set; }
    public int? OriginalTrapLoaderReturn { get; private set; }
    public int? OriginalNpcLoaderReturn { get; private set; }
    public int? OriginalObjectLoaderReturn { get; private set; }
    public int? OriginalOuterReturn { get; private set; }
    public int? LastCompletedSourceCheckpoint { get; private set; }
    public int? UnsupportedSourceBoundary { get; private set; }
    public string? NewUnsupportedReason { get; private set; }
    public int? PendingNpcCount { get; private set; }
    public uint? PendingObjectCount { get; private set; }
    public Recovered_FileOrigin? SuppliedOrigin => observation.Origin;
    public string? SuppliedContentSha256 => observation.ContentSha256;
    public bool IsTerminal => Phase >= Recovered_RegionMemberPhase.SuppliedSourceUnobserved;

    public Recovered_RegionMemberLoading(Recovered_RegionConstructionState actualHeldRegion,
        Recovered_PathContext explicitContext, int worldField08Operand, int regionX, int regionY,
        Recovered_RegionOpenObservation explicitOpenObservation)
    {
        ArgumentNullException.ThrowIfNull(actualHeldRegion); ArgumentNullException.ThrowIfNull(explicitContext);
        ArgumentNullException.ThrowIfNull(explicitOpenObservation);
        filename = Recovered_FormatFilenameAt6cdf81(explicitContext, regionX, regionY);
        if (explicitOpenObservation.Origin is { } origin &&
            !string.Equals(origin.RequestedPathHex, Convert.ToHexString(filename), StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("NEW admission: opened-byte observation must identify this exact raw requested path.");
        region = actualHeldRegion; observation = explicitOpenObservation;
        WorldField08Operand = worldField08Operand; RegionXOperand = regionX; RegionYOperand = regionY;
    }

    public static byte[] Recovered_FormatFilenameAt6cdf81(Recovered_PathContext explicitContext, int regionX, int regionY)
    {
        ArgumentNullException.ThrowIfNull(explicitContext);
        // f560be copies the current prefix CString, without normalization or added separator.
        byte[] prefix = explicitContext.CopyPrefixObservation().CopyCStringBytes();
        byte[] directory = [92, .. prefix, .. "v_"u8, .. Print03d(regionY)]; //13ce147
        byte[] path = [.. directory, 92, .. Print03d(regionX), .. "_Region_S.dat"u8]; //13ce15e/151
        // NEW safe subset for each original adjacent80-byte stack buffer; no truncation emulation.
        if (prefix.Length >= 80 || directory.Length >= 80 || path.Length >= 80)
            throw new ArgumentException("NEW admission: original unchecked path formatting exceeds the80-byte observed stack-buffer subset.");
        return path;
    }
    private static byte[] Print03d(int n)
    {
        // printf width includes the minus sign. .NET D3 on negatives would differ.
        string digits = Math.Abs((long)n).ToString(CultureInfo.InvariantCulture);
        return Encoding.ASCII.GetBytes(n < 0 ? "-" + digits.PadLeft(2, '0') : digits.PadLeft(3, '0'));
    }
    public byte[] CopyRequestedPathBytes() => (byte[])filename.Clone();

    public Recovered_RegionMemberPhase Recovered_AdvanceObservedPrefix()
    {
        if (IsTerminal) return Phase;
        try
        {
            switch (Phase)
            {
                case Recovered_RegionMemberPhase.ClassifyObservation:
                    if (observation.Knowledge == Recovered_RegionOpenKnowledge.SuppliedSourceUnobserved)
                        Phase = Recovered_RegionMemberPhase.SuppliedSourceUnobserved;
                    else if (observation.Knowledge == Recovered_RegionOpenKnowledge.ObservedWholeOpenFailure)
                        Phase = Recovered_RegionMemberPhase.FailedOpenLoadBarrier;
                    else if (observation.Data.Length <= 51)
                    {
                        region.Recovered_ClearShortMemberBarrierAt6ce05c(); LastCompletedSourceCheckpoint = 0x6ce05c;
                        Phase = Recovered_RegionMemberPhase.PendingFileReleaseAt6ce270;
                    }
                    else Phase = Recovered_RegionMemberPhase.ReadDirectory;
                    break;
                case Recovered_RegionMemberPhase.ReadDirectory:
                    uint count = U32(observation.Data);
                    if (count is < 6 or > 64) throw Unsupported(0x6ce089, "NEW supported directory count is6..64; native smaller-count interpretation is not synthesized.");
                    headerBytes = checked(4 + (int)count * 8);
                    if (headerBytes > observation.Data.Length) throw Unsupported(0x6ce0e2, "NEW unsupported: directory skip/read extends beyond known opened bytes.");
                    // Source reads only six directory pairs, even when it skips additional pairs.
                    for (int i = 0; i < 6; i++) { offsets[i] = U32(observation.Data[(4 + i * 8)..]); sizes[i] = U32(observation.Data[(8 + i * 8)..]); }
                    LastCompletedSourceCheckpoint = 0x6ce118; Phase = Recovered_RegionMemberPhase.LoadBarrier; break;
                case Recovered_RegionMemberPhase.LoadBarrier:
                    var barrierBytes = AtSection(0, 0x6ce143);
                    OriginalBarrierLoaderReturn = region.Recovered_LoadObservedBarrierAt6ce2e8(true, sizes[0], barrierBytes);
                    LastCompletedSourceCheckpoint = 0x6ce166; Phase = Recovered_RegionMemberPhase.LoadMapTrap; break;
                case Recovered_RegionMemberPhase.LoadMapTrap:
                    var trapBytes = AtSection(1, 0x6ce193);
                    OriginalTrapLoaderReturn = region.Recovered_LoadObservedMapTrapAt6ce362(true, sizes[1], trapBytes);
                    LastCompletedSourceCheckpoint = 0x6ce1b6; Phase = Recovered_RegionMemberPhase.ExamineNpcSection; break;
                case Recovered_RegionMemberPhase.ExamineNpcSection:
                    var npcBytes = AtSection(2, 0x6ce1e3);
                    if (sizes[2] <= 11) OriginalNpcLoaderReturn = 0;
                    else
                    {
                        if (npcBytes.Length < 12) throw Unsupported(0x6ce510, "NEW unsupported: complete NPC header read was not observed.");
                        int npcCount = BinaryPrimitives.ReadInt32LittleEndian(npcBytes);
                        if (npcCount > 0) { PendingNpcCount = npcCount; LastCompletedSourceCheckpoint = 0x6ce65b; Phase = Recovered_RegionMemberPhase.PendingNpcRecordAt6ce51e; break; }
                        OriginalNpcLoaderReturn = 1; // Source signed comparison, including negative counts.
                    }
                    LastCompletedSourceCheckpoint = 0x6ce20d; Phase = Recovered_RegionMemberPhase.ExamineObjectSection; break;
                case Recovered_RegionMemberPhase.ExamineObjectSection:
                    var objectBytes = AtSection(3, 0x6ce23a);
                    if (sizes[3] <= 11) OriginalObjectLoaderReturn = 0;
                    else
                    {
                        if (objectBytes.Length < 12) throw Unsupported(0x7b2fd6, "NEW unsupported: complete object header read was not observed.");
                        uint objectCount = U32(objectBytes);
                        if (objectCount != 0) { PendingObjectCount = objectCount; LastCompletedSourceCheckpoint = 0x7b3325; Phase = Recovered_RegionMemberPhase.PendingObjectRecordAt7b2fe4; break; }
                        OriginalObjectLoaderReturn = 1;
                    }
                    LastCompletedSourceCheckpoint = 0x6ce264; Phase = Recovered_RegionMemberPhase.PendingFileReleaseAt6ce270; break;
                case Recovered_RegionMemberPhase.FailedOpenLoadBarrier:
                    OriginalBarrierLoaderReturn = region.Recovered_LoadObservedBarrierAt6ce2e8(false, 0, []);
                    LastCompletedSourceCheckpoint = 0x6ce28b; Phase = Recovered_RegionMemberPhase.FailedOpenLoadMapTrap; break;
                case Recovered_RegionMemberPhase.FailedOpenLoadMapTrap:
                    OriginalTrapLoaderReturn = region.Recovered_LoadObservedMapTrapAt6ce362(false, 0, []);
                    LastCompletedSourceCheckpoint = 0x6ce2a4; Phase = Recovered_RegionMemberPhase.FailedOpenNullRelease; break;
                case Recovered_RegionMemberPhase.FailedOpenNullRelease:
                    //6d869e initializes null; assignment of observed failed open remains null.
                    //6d86b4->6d8722 takes JE6d8762, no virtual release call in this branch.
                    OriginalOuterReturn = 1; LastCompletedSourceCheckpoint = 0x6ce2ba;
                    Phase = Recovered_RegionMemberPhase.SourceReturned1AfterWholeOpenFailure; break;
                default: throw new InvalidOperationException("Unknown prefix phase.");
            }
        }
        catch (Recovered_RegionObservedReadException ex)
        {
            UnsupportedSourceBoundary = ex.SourceReadAddress; NewUnsupportedReason = ex.Message;
            Phase = Recovered_RegionMemberPhase.NewUnsupportedInput;
        }
        return Phase;
    }
    public Recovered_RegionMemberPhase Recovered_RunToFirstBoundary()
    {
        while (!IsTerminal) Recovered_AdvanceObservedPrefix();
        return Phase;
    }
    private ReadOnlySpan<byte> AtSection(int section, int seekAddress)
    {
        ulong offset = (ulong)(uint)headerBytes + offsets[section];
        // Original low32 addition/seek behavior outside this complete, successful observation
        // domain differs by backend. Refuse before the helper rather than inventing clamped I/O.
        if (offset > (ulong)observation.Data.Length)
            throw Unsupported(seekAddress, "NEW unsupported: section seek is outside supplied successful in-range observations.");
        return observation.Data[(int)offset..];
    }
    private static uint U32(ReadOnlySpan<byte> bytes) => BinaryPrimitives.ReadUInt32LittleEndian(bytes);
    private static Recovered_RegionObservedReadException Unsupported(int address, string message) => new(address, message);
}
