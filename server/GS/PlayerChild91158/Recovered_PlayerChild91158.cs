using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;

[assembly: InternalsVisibleTo("GsFoundation.PlayerChild91158.Tests")]
namespace Jianxia2.Server.GS.Actors;

public enum New_Player91158Stage { Constructing, Live, CleanupIncomplete, Disposed }
public enum Recovered_Player91158ByteKind { Unknown, Scalar, OwnerReference }
public readonly record struct Recovered_Player91158Byte<TOwner>(
    Recovered_Player91158ByteKind Kind, byte? Value, Recovered_OwnerObservation<TOwner> Owner,
    int? OwnerByteIndex) where TOwner : class;
public readonly record struct Recovered_Player91158Fields<TOwner>(
    Recovered_OwnerObservation<TOwner> OwnerAt00, uint? DwordAt08, byte? ByteAt0c) where TOwner : class;
public readonly record struct Recovered_Player91158Write(
    int Site, int Offset, int Width, Recovered_Player91158ByteKind Kind, ulong? Value);
public readonly record struct New_Player91158Lifetime(
    New_Player91158Stage Stage, bool HoldsOwnerReference, int CompletedSourceWrites, int CleanupAttempts);
public readonly record struct New_Player91158Cleanup(
    bool SourceEmptyPathCompleted, int SourceObjectReads, int SourceObjectWrites, int SourceCalls,
    int NewReferencePresenceReads, int NewReferenceAssignments, int NewDroppedOwnerReferences,
    bool NewConstructionRollback);

public sealed class Recovered_Player91158View<TOwner> where TOwner : class
{
    readonly Recovered_PlayerChild91158<TOwner> member;
    internal Recovered_Player91158View(Recovered_PlayerChild91158<TOwner> member) => this.member = member;
    public Recovered_Player91158Byte<TOwner> ObserveRelativeByte(int offset) => member.ObserveRelativeByte(offset);
    public Recovered_Player91158Fields<TOwner> CopyFields() => member.CopyFields();
}

/// <summary>NEW retained member after failed unpublished rollback. The borrowed root is never disposed.</summary>
public sealed class New_Player91158CleanupException<TOwner> : Exception where TOwner : class
{
    public Recovered_PlayerChild91158<TOwner> RetainedOwner { get; }
    internal New_Player91158CleanupException(Recovered_PlayerChild91158<TOwner> member, Exception error)
        : base("NEW Player+91158 rollback failed; same actual member retained", error) => RetainedOwner = member;
    public void New_RetryCleanup() => RetainedOwner.New_ReleaseManagedOwnerReference();
}

/// <summary>
/// Three original stores: actual borrowed Player reference, BYTE zero, DWORD zero.
/// The complete original b8b8d8 cleanup body is empty. Managed reference release and
/// rollback are explicitly NEW; they neither dispose the borrowed root nor model native EH.
/// The native class name/sizeof and relative [13,16) remain Unknown.
/// </summary>
public sealed class Recovered_PlayerChild91158<TOwner> : IDisposable where TOwner : class
{
    static readonly Recovered_Player91158Write[] SourceWrites =
    [
        new(0xb8b8c0, 0, 8, Recovered_Player91158ByteKind.OwnerReference, null),
        new(0xb8b8c7, 12, 1, Recovered_Player91158ByteKind.Scalar, 0),
        new(0xb8b8cf, 8, 4, Recovered_Player91158ByteKind.Scalar, 0)
    ];
    readonly List<Recovered_Player91158Write> writes = new(3);
    Recovered_OwnerObservation<TOwner> ownerAt00;
    uint dwordAt08;
    byte byteAt0c;
    New_Player91158Stage stage = New_Player91158Stage.Constructing;
    bool published, constructionFailed, sourceEmptyPathCompleted;
    int cleanupAttempts, newReferencePresenceReads, newReferenceAssignments, newDroppedOwnerReferences;
    internal Action<Recovered_PlayerChild91158<TOwner>, New_Player91158Point, int>? Fault;

    private Recovered_PlayerChild91158() { }
    public int SourceEntry => 0xb8b8ac;
    public int SourceCleanupEntry => 0xb8b8d8;
    public int SourcePlayerOffset => 0x91158;
    public int RepresentedExtent => 13;
    public int? NativeSize => null;
    public string? ProvedClassName => null;
    public bool SourceConstructionCompleted => published;
    public bool SourceWritesCompleted => writes.Count == 3;

    public static Recovered_PlayerChild91158<TOwner> Recovered_ConstructAtB8b8ac(TOwner player)
    {
        // NEW admission for the proved parent call, whose second argument is its actual root.
        ArgumentNullException.ThrowIfNull(player);
        return Construct(player, null);
    }

    static Recovered_PlayerChild91158<TOwner> Construct(TOwner player,
        Action<Recovered_PlayerChild91158<TOwner>, New_Player91158Point, int>? fault)
    {
        var member = new Recovered_PlayerChild91158<TOwner> { Fault = fault };
        try
        {
            member.At(New_Player91158Point.BeforeSourceWrite, 0);
            member.ownerAt00 = Recovered_OwnerObservation<TOwner>.Known(player);
            member.Wrote(0);
            member.At(New_Player91158Point.BeforeSourceWrite, 1);
            member.byteAt0c = 0;
            member.Wrote(1);
            member.At(New_Player91158Point.BeforeSourceWrite, 2);
            member.dwordAt08 = 0;
            member.Wrote(2);
            member.At(New_Player91158Point.BeforePublication, 0);
            member.published = true;
            member.stage = New_Player91158Stage.Live;
            return member;
        }
        catch (Exception operation)
        {
            member.constructionFailed = true;
            // Using the proved empty cleanup body before constructor return is a NEW
            // rollback policy. No original constructor-EH sequence is inferred.
            try { member.New_ReleaseManagedOwnerReference(); }
            catch (Exception cleanup)
            {
                throw new AggregateException("NEW operation then retained member cleanup failure", operation,
                    new New_Player91158CleanupException<TOwner>(member, cleanup));
            }
            ExceptionDispatchInfo.Capture(operation).Throw();
            throw;
        }
    }

    void Wrote(int index)
    {
        writes.Add(SourceWrites[index]);
        At(New_Player91158Point.AfterSourceWrite, index);
    }
    void At(New_Player91158Point point, int index) => Fault?.Invoke(this, point, index);
    void EnsureLive()
    {
        if (stage != New_Player91158Stage.Live)
            throw new ObjectDisposedException(nameof(Recovered_PlayerChild91158<TOwner>));
    }
    Recovered_Player91158Fields<TOwner> ReadFields() => new(
        writes.Count >= 1 ? ownerAt00 : default,
        writes.Count >= 3 ? dwordAt08 : null,
        writes.Count >= 2 ? byteAt0c : null);
    Recovered_Player91158Byte<TOwner> ReadKnownByte(int offset)
    {
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        if (offset >= 13) return default;
        if (offset < 8)
            return writes.Count >= 1
                ? new(Recovered_Player91158ByteKind.OwnerReference, null, ownerAt00, offset)
                : default;
        if (offset < 12)
            return writes.Count >= 3
                ? new(Recovered_Player91158ByteKind.Scalar, unchecked((byte)(dwordAt08 >> (8 * (offset - 8)))), default, null)
                : default;
        return writes.Count >= 2
            ? new(Recovered_Player91158ByteKind.Scalar, byteAt0c, default, null)
            : default;
    }
    public Recovered_Player91158Fields<TOwner> CopyFields() { EnsureLive(); return ReadFields(); }
    public Recovered_Player91158Byte<TOwner> ObserveRelativeByte(int offset) { EnsureLive(); return ReadKnownByte(offset); }
    public Recovered_Player91158Byte<TOwner>[] CopyByteObservations()
    {
        EnsureLive();
        return Enumerable.Range(0, 13).Select(ReadKnownByte).ToArray();
    }
    public Recovered_Player91158View<TOwner> BorrowView() { EnsureLive(); return new(this); }
    public Recovered_Player91158Write[] CopyConstructionWrites() => writes.ToArray();
    public New_Player91158Lifetime ObserveLifetime() => new(stage, ownerAt00.Value is not null, writes.Count, cleanupAttempts);
    public New_Player91158Cleanup CopyCleanupSummary() => new(sourceEmptyPathCompleted, 0, 0, 0,
        newReferencePresenceReads, newReferenceAssignments, newDroppedOwnerReferences, constructionFailed);

    public void Dispose() => New_ReleaseManagedOwnerReference();
    public void New_ReleaseManagedOwnerReference()
    {
        if (stage == New_Player91158Stage.Disposed) return;
        stage = New_Player91158Stage.CleanupIncomplete;
        cleanupAttempts++;
        sourceEmptyPathCompleted = false;
        newReferencePresenceReads = newReferenceAssignments = newDroppedOwnerReferences = 0;
        At(New_Player91158Point.BeforeSourceCleanup, 0);
        Recovered_EmptyCleanupAtB8b8d8();
        sourceEmptyPathCompleted = true;
        At(New_Player91158Point.AfterSourceCleanup, 0);
        At(New_Player91158Point.BeforeManagedDrop, 0);
        bool heldReference = ownerAt00.Value is not null;
        newReferencePresenceReads = 1;
        ownerAt00 = default;
        newReferenceAssignments = 1;
        newDroppedOwnerReferences = heldReference ? 1 : 0;
        stage = New_Player91158Stage.Disposed;
        Fault = null;
    }

    // Entire source b8b8d8..b8b8e2 has only stack prologue/spill/epilogue/ret.
    // No field access, guard, root.Dispose(), free or placeholder callback belongs here.
    static void Recovered_EmptyCleanupAtB8b8d8() { }

    // Internal test observation only: it does not create, poison or repair production state.
    internal Recovered_Player91158Fields<TOwner> New_TestFields => ReadFields();
    internal Recovered_Player91158Byte<TOwner> New_TestObserveRelativeByte(int offset) => ReadKnownByte(offset);
    internal static Recovered_PlayerChild91158<TOwner> New_TestConstruct(TOwner player,
        Action<Recovered_PlayerChild91158<TOwner>, New_Player91158Point, int> fault)
    {
        ArgumentNullException.ThrowIfNull(player);
        return Construct(player, fault);
    }
}

internal enum New_Player91158Point
{
    BeforeSourceWrite, AfterSourceWrite, BeforePublication,
    BeforeSourceCleanup, AfterSourceCleanup, BeforeManagedDrop
}
