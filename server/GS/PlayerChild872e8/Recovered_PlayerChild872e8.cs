using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
[assembly: InternalsVisibleTo("GsFoundation.PlayerChild872e8.Tests")]
namespace Jianxia2.Server.GS.Actors;

public enum New_Player872e8Stage { Live, CleanupIncomplete, Disposed }
public enum Recovered_Player872e8ByteKind { Unknown, Scalar, SelfReference }
public readonly record struct Recovered_Player872e8Byte(Recovered_Player872e8ByteKind Kind, byte? Value, int? ReferenceOffset);
public readonly record struct Recovered_Player872e8Write(int Site, int Offset, int Width, Recovered_Player872e8ByteKind Kind, long Value);
public readonly record struct Recovered_Player872e8Call(int Site, int Target);
public readonly record struct New_Player872e8Lifetime(New_Player872e8Stage Stage, bool HoldsHeader, int ManagedRootReadAttempts, int NewReferenceDrops);
public readonly record struct New_Player872e8Cleanup(bool FreshSourcePathCompleted, int SourceReads, int SourceWrites, bool NewReferenceDropped, bool NewPartialFailureCleanup);

/// <summary>Every observation is guarded by the same owner; no independently readable header escapes.</summary>
public sealed class Recovered_Player872e8View
{
    readonly Recovered_PlayerChild872e8 owner;
    internal Recovered_Player872e8View(Recovered_PlayerChild872e8 owner) { this.owner = owner; }
    public Recovered_Player872e8Byte ObserveRelativeByte(int offset) => owner.ObserveRelativeByte(offset);
}

/// <summary>NEW managed retention for failed construction cleanup, with explicit retry only.
/// No repair, native EH equivalence, or constructed Player is provided.</summary>
public sealed class New_Player872e8CleanupException : Exception
{
    readonly Recovered_PlayerChild872e8 owner;
    internal New_Player872e8CleanupException(Recovered_PlayerChild872e8 owner, Exception error)
        : base("NEW construction cleanup retained the same nonfresh header", error) { this.owner = owner; }
    public void New_RetryCleanup() => owner.Dispose();
}

/// <summary>Source 4f42e0 normal closure and 4f3660 fresh-only cleanup at Player+872e8.
/// The approved 4f3ebe managed representation is reused after independent nine-write proof;
/// the original 4f42e0 does not call 4f3ebe. No map operations or native sizeof are claimed.</summary>
public sealed class Recovered_PlayerChild872e8 : IDisposable
{
    public const int SourceEntry = 0x4f42e0, SourcePlayerOffset = 0x872e8, RepresentedExtent = 48;
    public const int ReusedRepresentationEntry = 0x4f3ebe, SourceCleanupEntry = 0x4f3660;
    Recovered_FreshTreeHeader? tree;
    New_Player872e8Stage stage;
    bool constructed, constructionFailed;
    int rootReadAttempts, referenceDrops;
    New_Player872e8Cleanup cleanup;
    private Recovered_PlayerChild872e8() { }
    public int? NativeSize => null;
    public New_Player872e8Lifetime ObserveLifetime() => new(stage, tree is not null, rootReadAttempts, referenceDrops);
    public New_Player872e8Cleanup CopyCleanupSummary() => cleanup;
    public static Recovered_PlayerChild872e8 Recovered_ConstructAt4f42e0() => Construct(null);
    static Recovered_PlayerChild872e8 Construct(Action<Recovered_PlayerChild872e8, New_Player872e8TestPoint>? fault)
    {
        var owner = new Recovered_PlayerChild872e8();
        try
        {
            fault?.Invoke(owner, New_Player872e8TestPoint.BeforeHeader);
            // Code reuse of identical proved effects, not a claim of a native call to 4f3ebe.
            owner.tree = Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe();
            fault?.Invoke(owner, New_Player872e8TestPoint.AfterHeaderBeforePublication);
            owner.constructed = true;
            return owner;
        }
        catch (Exception operation)
        {
            owner.constructionFailed = true;
            try { owner.Cleanup(true); }
            catch (Exception error)
            {
                throw new AggregateException("NEW operation then retained cleanup failure", operation,
                    new New_Player872e8CleanupException(owner, error));
            }
            ExceptionDispatchInfo.Capture(operation).Throw();
            throw;
        }
    }
    void Live()
    {
        if (stage != New_Player872e8Stage.Live)
            throw new ObjectDisposedException(nameof(Recovered_PlayerChild872e8));
    }
    public Recovered_Player872e8View BorrowView() { Live(); return new(this); }
    public Recovered_Player872e8Byte ObserveRelativeByte(int offset)
    {
        Live();
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        if (offset >= RepresentedExtent) return default;
        var header = tree ?? throw new InvalidOperationException("Header factory has not returned");
        if (offset >= 8 && offset < 12) return Scalar(unchecked((uint)header.DwordAt08), offset - 8);
        if (offset >= 16 && offset < 24) return header.RootAt10 is null ? Scalar(0, 0) : default;
        if (offset >= 24 && offset < 40)
        {
            var link = offset < 32 ? header.LeftAt18 : header.RightAt20;
            return ReferenceEquals(link, header.HeaderAt08)
                ? new(Recovered_Player872e8ByteKind.SelfReference, null, 8) : default;
        }
        return offset >= 40 ? Scalar(header.CountAt28, offset - 40) : default;
    }
    static Recovered_Player872e8Byte Scalar(ulong value, int index)
        => new(Recovered_Player872e8ByteKind.Scalar, unchecked((byte)(value >> (8 * index))), null);
    public Recovered_Player872e8Byte ObservePlayerRelativeByte(int offset)
    {
        Live();
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        return offset >= SourcePlayerOffset ? ObserveRelativeByte(offset - SourcePlayerOffset) : default;
    }
    public Recovered_Player872e8Byte[] CopyByteObservations()
    {
        Live();
        return Enumerable.Range(0, RepresentedExtent).Select(ObserveRelativeByte).ToArray();
    }
    public Recovered_Player872e8Write[] CopyConstructionWrites()
        => constructed ? (Recovered_Player872e8Write[])Player872e8Facts.Writes.Clone() : [];
    public Recovered_Player872e8Call[] CopyConstructionCalls()
        => constructed ? (Recovered_Player872e8Call[])Player872e8Facts.NormalCalls.Clone() : [];
    public Recovered_Player872e8Call[] CopyFreshCleanupCalls()
        => cleanup.FreshSourcePathCompleted && !cleanup.NewPartialFailureCleanup
            ? (Recovered_Player872e8Call[])Player872e8Facts.FreshCleanupCalls.Clone() : [];
    public void Dispose() => Cleanup(false);
    void Cleanup(bool partialFailure)
    {
        partialFailure |= constructionFailed;
        if (stage == New_Player872e8Stage.Disposed) return;
        // Failure closes observations and retains the exact header for explicit retry.
        stage = New_Player872e8Stage.CleanupIncomplete;
        if (tree is { } header)
        {
            var root = header.RootAt10; // Real read of the same held header, as at 4f692c.
            rootReadAttempts++;
            // Additional fresh-shape checks are NEW guards, not extra claimed source reads.
            if (root is not null || header.DwordAt08 != 0 || header.CountAt28 != 0 ||
                !ReferenceEquals(header.LeftAt18, header.HeaderAt08) ||
                !ReferenceEquals(header.RightAt20, header.HeaderAt08))
                throw new InvalidOperationException("Nonfresh 4f3660 cleanup is unimplemented; same header retained");
            // The proved null branch skips all nonempty node disposal. It performs no object writes.
            tree = null; // NEW managed reference drop, not a source store/free or physical scrubbing.
            referenceDrops++;
            cleanup = new(true, 1, 0, true, partialFailure);
        }
        else cleanup = new(false, 0, 0, false, partialFailure);
        stage = New_Player872e8Stage.Disposed;
    }
    internal Recovered_FreshTreeHeader? HeldHeaderForTest => tree;
    internal static Recovered_PlayerChild872e8 New_TestConstruct(Action<Recovered_PlayerChild872e8, New_Player872e8TestPoint> fault)
        => Construct(fault);
}
internal enum New_Player872e8TestPoint { BeforeHeader, AfterHeaderBeforePublication }
