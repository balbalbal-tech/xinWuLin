using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;

[assembly: InternalsVisibleTo("GsFoundation.PlayerChild91130.Tests")]
namespace Jianxia2.Server.GS.Actors;

public enum New_Player91130Stage { Constructing, Live, CleanupIncomplete, Disposed }
public enum Recovered_Player91130ByteKind { Unknown, Scalar }
public enum Recovered_Player91130ReadKind { Null, Other }
public enum New_Player91130Refusal { None, UnrecoveredNonNullRelease, NewFreshDomain }
public readonly record struct Recovered_Player91130Byte(Recovered_Player91130ByteKind Kind, byte? Value);
public readonly record struct Recovered_Player91130Write(int Site, int Offset, int Width, ulong Value);
public readonly record struct Recovered_Player91130Read(int Site, int Offset, int Width, Recovered_Player91130ReadKind Kind, ulong? Value);
public readonly record struct Recovered_Player91130Branch(int Site, bool Taken);
public readonly record struct New_Player91130Lifetime(New_Player91130Stage Stage, bool HoldsHeader, int CompletedSourceWrites, int CleanupAttempts);
public readonly record struct New_Player91130Cleanup(
    int SourceReadCount, Recovered_Player91130Branch? SourceNullBranch, long? SourceCapacityCount,
    bool SourceFreshPathCompleted, New_Player91130Refusal Refusal,
    int? UnrecoveredCallSite, int? UnrecoveredCallTarget,
    int NewGuardReadCount, int NewDroppedReferences, bool NewConstructionRollback);

public sealed class Recovered_Player91130View
{
    readonly Recovered_PlayerChild91130 owner;
    internal Recovered_Player91130View(Recovered_PlayerChild91130 owner) => this.owner = owner;
    public Recovered_Player91130Byte ObserveRelativeByte(int offset) => owner.ObserveRelativeByte(offset);
    public Recovered_Player91130Byte[] CopyByteObservations() => owner.CopyByteObservations();
}

public sealed class New_Player91130CleanupException : Exception
{
    public Recovered_PlayerChild91130 RetainedOwner { get; }
    internal New_Player91130CleanupException(Recovered_PlayerChild91130 owner, Exception error)
        : base("NEW Player+91130 rollback failed; actual owner and header retained", error) => RetainedOwner = owner;
    public void New_RetryCleanup() => RetainedOwner.New_ReleaseManagedHeader();
}

/// <summary>
/// Holds the actual three-null-word header returned by the fixed 4f6aee factory.
/// Recovered cleanup is restricted to proved fresh reads and the null branch.
/// Managed rollback/reference release and additional domain guards are NEW policy.
/// Native class/element names, sizeof, nonfresh cleanup and native EH remain unproved.
/// </summary>
public sealed class Recovered_PlayerChild91130 : IDisposable
{
    static readonly Recovered_Player91130Write[] SourceWrites =
    [
        new(0x4fa220, 0, 8, 0), new(0x4fa22b, 8, 8, 0), new(0x4fa237, 16, 8, 0)
    ];
    static readonly (int Site, int Offset)[] SourceReadSites =
    [
        (0x4f44e0, 8), (0x4f44e8, 0), (0x4f6b1b, 16), (0x4f6b26, 0), (0x4f6b3d, 0)
    ];

    readonly List<Recovered_Player91130Write> writes = new(3);
    readonly List<Recovered_Player91130Read> reads = new(5);
    Recovered_FreshVectorHeader? header;
    New_Player91130Stage stage = New_Player91130Stage.Constructing;
    bool published, constructionFailed, sourceFreshPathCompleted;
    int cleanupAttempts, newGuardReadCount, newDroppedReferences;
    long? sourceCapacityCount;
    Recovered_Player91130Branch? sourceNullBranch;
    New_Player91130Refusal refusal;
    int? unrecoveredCallSite, unrecoveredCallTarget;
    internal Action<Recovered_PlayerChild91130, New_Player91130Point, int>? Fault;

    private Recovered_PlayerChild91130() { }
    public int SourceEntry => 0x4f44a4;
    public int SourceHeaderConstructorEntry => 0x4f6aee;
    public int SourceCleanupEntry => 0x4f44be;
    public int SourcePlayerOffset => 0x91130;
    public int RepresentedExtent => 24;
    public int? NativeSize => null;
    public string? ProvedClassName => null;
    public string? ProvedElementType => null;
    public bool SourceConstructionCompleted => published;
    public bool SourceWritesCompleted => writes.Count == 3;

    public static Recovered_PlayerChild91130 Recovered_ConstructAt4f44a4() => Construct(null);

    static Recovered_PlayerChild91130 Construct(Action<Recovered_PlayerChild91130, New_Player91130Point, int>? fault)
    {
        var owner = new Recovered_PlayerChild91130 { Fault = fault };
        try
        {
            owner.At(New_Player91130Point.BeforeHeaderConstruction, 0);
            owner.header = Recovered_FreshVectorHeader.Recovered_ConstructAt4f6aee();
            // The same returned object is now held. Its unchanged constructor performs
            // the three null assignments. No test callback pretends to construct it.
            owner.writes.AddRange(SourceWrites);
            owner.At(New_Player91130Point.AfterHeaderConstruction, 0);
            owner.At(New_Player91130Point.BeforePublication, 0);
            owner.published = true;
            owner.stage = New_Player91130Stage.Live;
            return owner;
        }
        catch (Exception operation)
        {
            owner.constructionFailed = true;
            // Reusing the admitted fresh operations after an unpublished managed
            // construction is NEW rollback policy, not original native EH recovery.
            try { owner.New_ReleaseManagedHeader(); }
            catch (Exception cleanup)
            {
                throw new AggregateException("NEW construction failure then retained managed rollback failure",
                    operation, new New_Player91130CleanupException(owner, cleanup));
            }
            ExceptionDispatchInfo.Capture(operation).Throw();
            throw;
        }
    }

    void At(New_Player91130Point point, int index) => Fault?.Invoke(this, point, index);
    void EnsureLive()
    {
        if (stage != New_Player91130Stage.Live) throw new ObjectDisposedException(nameof(Recovered_PlayerChild91130));
    }

    Recovered_Player91130Byte ReadByte(int offset)
    {
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        if (offset >= 24 || header is not { } actual || writes.Count != 3) return default;
        object? value = offset < 8 ? actual.PointerAt00 : offset < 16 ? actual.PointerAt08 : actual.PointerAt10;
        return value is null ? new(Recovered_Player91130ByteKind.Scalar, 0) : default;
    }

    public Recovered_Player91130Byte ObserveRelativeByte(int offset) { EnsureLive(); return ReadByte(offset); }
    public Recovered_Player91130Byte[] CopyByteObservations() { EnsureLive(); return Enumerable.Range(0, 24).Select(ReadByte).ToArray(); }
    public Recovered_Player91130View BorrowView() { EnsureLive(); return new(this); }
    public Recovered_Player91130Write[] CopyConstructionWrites() => writes.ToArray();
    public Recovered_Player91130Read[] CopyLatestSourceCleanupReads() => reads.ToArray();
    public New_Player91130Lifetime ObserveLifetime() => new(stage, header is not null, writes.Count, cleanupAttempts);
    public New_Player91130Cleanup CopyCleanupSummary() => new(reads.Count, sourceNullBranch, sourceCapacityCount,
        sourceFreshPathCompleted, refusal, unrecoveredCallSite, unrecoveredCallTarget,
        newGuardReadCount, newDroppedReferences, constructionFailed);

    object? RecordRead(int index, object? actualValue)
    {
        var source = SourceReadSites[index];
        reads.Add(new(source.Site, source.Offset, 8,
            actualValue is null ? Recovered_Player91130ReadKind.Null : Recovered_Player91130ReadKind.Other,
            actualValue is null ? 0UL : null));
        At(New_Player91130Point.SourceCleanupRead, index);
        return actualValue;
    }

    public void Dispose() => New_ReleaseManagedHeader();

    public void New_ReleaseManagedHeader()
    {
        if (stage == New_Player91130Stage.Disposed) return;
        stage = New_Player91130Stage.CleanupIncomplete;
        cleanupAttempts++;
        reads.Clear(); sourceNullBranch = null; sourceCapacityCount = null;
        sourceFreshPathCompleted = false; refusal = New_Player91130Refusal.None;
        unrecoveredCallSite = unrecoveredCallTarget = null;
        newGuardReadCount = newDroppedReferences = 0;

        if (header is { } actual)
        {
            object? rangeEnd = RecordRead(0, actual.PointerAt08);
            object? rangeBegin = RecordRead(1, actual.PointerAt00);
            // 4f6b94 -> 4fa241 -> 4fd264 is proved to have no object effects.
            // There is no substituted callback or fabricated element destructor.
            object? capacity = RecordRead(2, actual.PointerAt10);
            object? differenceBegin = RecordRead(3, actual.PointerAt00);
            // Only the fresh zero-minus-zero arithmetic is represented. Opaque managed
            // references are never fabricated into native addresses or a zero count.
            sourceCapacityCount = capacity is null && differenceBegin is null ? 0 : null;
            object? releaseBegin = RecordRead(4, actual.PointerAt00);
            bool nullBranchTaken = releaseBegin is null;
            sourceNullBranch = new(0x4f6e63, nullBranchTaken);
            At(New_Player91130Point.SourceNullBranch, 0);
            if (!nullBranchTaken)
            {
                refusal = New_Player91130Refusal.UnrecoveredNonNullRelease;
                unrecoveredCallSite = 0x4f6e77; unrecoveredCallTarget = 0x4fa3ec;
                throw new InvalidOperationException("Non-null source release would enter unclosed 4f6e77 -> 4fa3ec; actual header retained");
            }

            // Preserve the actually taken original null branch. Dirty end/capacity (or
            // a test change between reads) is refused by a distinct NEW domain guard;
            // it is not falsely labeled an original non-null release edge.
            object? current00 = actual.PointerAt00; newGuardReadCount++;
            object? current08 = actual.PointerAt08; newGuardReadCount++;
            object? current10 = actual.PointerAt10; newGuardReadCount++;
            if (rangeEnd is not null || rangeBegin is not null || capacity is not null || differenceBegin is not null ||
                current00 is not null || current08 is not null || current10 is not null)
            {
                refusal = New_Player91130Refusal.NewFreshDomain;
                throw new InvalidOperationException("NEW fresh-domain guard refused after the known null branch; actual header retained");
            }

            // The remaining source base/helper closure is proved empty. The five reads
            // and actual null branch are complete for the admitted fresh state.
            sourceFreshPathCompleted = true;
            At(New_Player91130Point.BeforeManagedDrop, 0);
            header = null;
            newDroppedReferences = 1; // NEW reference release, not an original native free.
        }
        stage = New_Player91130Stage.Disposed;
        Fault = null;
    }

    internal Recovered_FreshVectorHeader? New_TestHeader => header;
    internal Recovered_Player91130Byte New_TestObserveRelativeByte(int offset) => ReadByte(offset);
    internal static Recovered_PlayerChild91130 New_TestConstruct(
        Action<Recovered_PlayerChild91130, New_Player91130Point, int> fault) => Construct(fault);
}

internal enum New_Player91130Point
{
    BeforeHeaderConstruction, AfterHeaderConstruction, BeforePublication,
    SourceCleanupRead, SourceNullBranch, BeforeManagedDrop
}
