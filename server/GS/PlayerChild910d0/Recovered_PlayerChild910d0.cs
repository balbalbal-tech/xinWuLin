using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Text.Json.Serialization;

[assembly: InternalsVisibleTo("GsFoundation.PlayerChild910d0.Tests")]
namespace Jianxia2.Server.GS.Actors;

public enum New_Player910d0Stage { Constructing, Live, CleanupIncomplete, Disposed }
public enum Recovered_Player910d0ByteKind { Unknown, Scalar }
[JsonConverter(typeof(JsonStringEnumConverter<Recovered_Player910d0CleanupKnowledge>))]
public enum Recovered_Player910d0CleanupKnowledge { Unknown }

public readonly record struct Recovered_Player910d0Byte(Recovered_Player910d0ByteKind Kind, byte? Value);
public readonly record struct Recovered_Player910d0Write(int Site, int Offset, int Width, byte Value);
public readonly record struct New_Player910d0Lifetime(
    New_Player910d0Stage Stage, bool HoldsStorage, int CompletedSourceWrites, int CleanupAttempts);
public readonly record struct New_Player910d0Cleanup(
    Recovered_Player910d0CleanupKnowledge SourceCleanupBehavior,
    bool SourceCleanupExecuted,
    int NewGuardReadBytes,
    int NewClearedBytes,
    int NewDroppedReferences,
    bool NewConstructionRollback);

public sealed class Recovered_Player910d0View
{
    readonly Recovered_PlayerChild910d0 owner;
    internal Recovered_Player910d0View(Recovered_PlayerChild910d0 owner) => this.owner = owner;
    public Recovered_Player910d0Byte ObserveRelativeByte(int offset) => owner.ObserveRelativeByte(offset);
    public Recovered_Player910d0Byte[] CopyByteObservations() => owner.CopyByteObservations();
}

/// <summary>A NEW retained managed owner after rollback failed. Native cleanup is unknown.</summary>
public sealed class New_Player910d0CleanupException : Exception
{
    public Recovered_PlayerChild910d0 RetainedOwner { get; }
    internal New_Player910d0CleanupException(Recovered_PlayerChild910d0 owner, Exception error)
        : base("NEW managed rollback failed; actual Player+910d0 owner retained", error) => RetainedOwner = owner;
    public void New_RetryCleanup() => RetainedOwner.New_ReleaseManagedStorage();
}

/// <summary>
/// Five original constructor writes on actual owned managed storage. There is no recovered
/// native destructor. Dispose and rollback are explicitly NEW managed lifetime policy.
/// The original class name, native sizeof and four-byte placement gap remain unknown.
/// </summary>
public sealed class Recovered_PlayerChild910d0 : IDisposable
{
    static readonly Recovered_Player910d0Write[] SourceWrites =
    [
        new(0xbcd20c, 0, 8, 0),
        new(0xbcd217, 12, 4, 0),
        new(0xbcd222, 16, 8, 0),
        new(0xbcd22e, 8, 4, 0),
        new(0xbcd24a, 24, 68, 0)
    ];

    // Five records are reserved before source operations. A record is appended only after
    // its real write completes; CLR allocation zeros do not create source knownness.
    readonly List<Recovered_Player910d0Write> writes = new(5);
    byte[]? storage;
    New_Player910d0Stage stage = New_Player910d0Stage.Constructing;
    bool published, constructionFailed;
    int cleanupAttempts, newGuardReadBytes, newClearedBytes, newDroppedReferences;
    internal Action<Recovered_PlayerChild910d0, New_Player910d0Point, int>? Fault;

    private Recovered_PlayerChild910d0() { }
    public int SourceEntry => 0xbcd1fc;
    public int SourcePlayerOffset => 0x910d0;
    public int RepresentedExtent => 92;
    public int? NativeSize => null;
    public string? ProvedClassName => null;
    public int? SourceCleanupEntry => null;
    public bool SourceConstructionCompleted => published;
    public bool SourceWritesCompleted => writes.Count == 5;

    public static Recovered_PlayerChild910d0 Recovered_ConstructAtBcd1fc() => Construct(null);

    static Recovered_PlayerChild910d0 Construct(Action<Recovered_PlayerChild910d0, New_Player910d0Point, int>? fault)
    {
        var owner = new Recovered_PlayerChild910d0 { Fault = fault };
        try
        {
            owner.At(New_Player910d0Point.BeforeAllocation, 0);
            owner.storage = new byte[92];
            owner.At(New_Player910d0Point.AfterAllocation, 0);

            BinaryPrimitives.WriteUInt64LittleEndian(owner.storage.AsSpan(0, 8), 0);
            owner.Wrote(0);
            BinaryPrimitives.WriteUInt32LittleEndian(owner.storage.AsSpan(12, 4), 0);
            owner.Wrote(1);
            BinaryPrimitives.WriteUInt64LittleEndian(owner.storage.AsSpan(16, 8), 0);
            owner.Wrote(2);
            BinaryPrimitives.WriteUInt32LittleEndian(owner.storage.AsSpan(8, 4), 0);
            owner.Wrote(3);
            // Original bcd24a calls the identified memset(this+24,0,68).
            Array.Clear(owner.storage, 24, 68);
            owner.Wrote(4);

            owner.At(New_Player910d0Point.BeforePublication, 0);
            owner.published = true;
            owner.stage = New_Player910d0Stage.Live;
            return owner;
        }
        catch (Exception operation)
        {
            owner.constructionFailed = true;
            // The constructor did not return. This is NEW owned-storage rollback,
            // not an inference about original native exception handling or destruction.
            try { owner.New_ReleaseManagedStorage(); }
            catch (Exception cleanup)
            {
                throw new AggregateException("NEW construction failure then retained managed rollback failure",
                    operation, new New_Player910d0CleanupException(owner, cleanup));
            }
            ExceptionDispatchInfo.Capture(operation).Throw();
            throw;
        }
    }

    void Wrote(int index)
    {
        writes.Add(SourceWrites[index]);
        At(New_Player910d0Point.AfterSourceWrite, index);
    }

    void At(New_Player910d0Point point, int index) => Fault?.Invoke(this, point, index);
    void EnsureLive()
    {
        if (stage != New_Player910d0Stage.Live) throw new ObjectDisposedException(nameof(Recovered_PlayerChild910d0));
    }

    Recovered_Player910d0Byte ReadKnownByte(int offset)
    {
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        if (offset >= 92 || storage is null) return default;
        foreach (var write in writes)
            if (offset >= write.Offset && offset < write.Offset + write.Width)
                return new(Recovered_Player910d0ByteKind.Scalar, storage[offset]);
        return default;
    }

    public Recovered_Player910d0Byte ObserveRelativeByte(int offset)
    {
        EnsureLive();
        return ReadKnownByte(offset);
    }

    public Recovered_Player910d0Byte[] CopyByteObservations()
    {
        EnsureLive();
        return Enumerable.Range(0, 92).Select(ReadKnownByte).ToArray();
    }

    public Recovered_Player910d0View BorrowView()
    {
        EnsureLive();
        return new(this);
    }

    // Construction history remains readable after NEW disposal; it is not live storage.
    public Recovered_Player910d0Write[] CopyConstructionWrites() => writes.ToArray();
    public New_Player910d0Lifetime ObserveLifetime() => new(stage, storage is not null, writes.Count, cleanupAttempts);
    public New_Player910d0Cleanup CopyCleanupSummary() => new(
        Recovered_Player910d0CleanupKnowledge.Unknown, false,
        newGuardReadBytes, newClearedBytes, newDroppedReferences, constructionFailed);

    public void Dispose() => New_ReleaseManagedStorage();

    public void New_ReleaseManagedStorage()
    {
        if (stage == New_Player910d0Stage.Disposed) return;
        stage = New_Player910d0Stage.CleanupIncomplete;
        cleanupAttempts++;
        newGuardReadBytes = newClearedBytes = newDroppedReferences = 0;
        if (storage is { } actual)
        {
            // This extra guard is NEW policy. Original cleanup behavior remains Unknown.
            // A partial constructor admits only the source-known ranges, never untouched
            // CLR bytes. Dirty known storage is retained; no automatic repair is supplied.
            foreach (var write in writes)
                for (int i = write.Offset; i < write.Offset + write.Width; i++)
                {
                    byte value = actual[i];
                    newGuardReadBytes++;
                    if (value != 0)
                        throw new InvalidOperationException("NEW fresh-known-byte release guard refused; actual owner retained");
                }
            At(New_Player910d0Point.BeforeManagedDrop, 0);
            Array.Clear(actual);
            newClearedBytes = actual.Length;
            storage = null;
            newDroppedReferences = 1;
        }
        stage = New_Player910d0Stage.Disposed;
        Fault = null;
    }

    // Internal test seams only. Production never poisons storage or repairs rejected state.
    internal byte[]? New_TestBacking => storage;
    internal Recovered_Player910d0Byte New_TestObserveRelativeByte(int offset) => ReadKnownByte(offset);
    internal static Recovered_PlayerChild910d0 New_TestConstruct(
        Action<Recovered_PlayerChild910d0, New_Player910d0Point, int> fault) => Construct(fault);
}

internal enum New_Player910d0Point
{
    BeforeAllocation, AfterAllocation, AfterSourceWrite, BeforePublication, BeforeManagedDrop
}
