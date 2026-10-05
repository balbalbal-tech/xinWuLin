using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;

[assembly: InternalsVisibleTo("GsFoundation.PlayerChild92980.Tests")]
namespace Jianxia2.Server.GS.Actors;

public enum New_Player92980Stage { Constructing, Live, CleanupIncomplete, Disposed }
public readonly record struct Recovered_Player92980Fields(uint? BitsAt00, uint? BitsAt04, uint? BitsAt08)
{
    // A NEW bit projection, not a claim about the original C++ field declaration.
    public int? BitsAt08AsSigned => BitsAt08 is uint value ? unchecked((int)value) : null;
}
public readonly record struct Recovered_Player92980Write(int Site, int Offset, int Width, uint Bits);
public readonly record struct New_Player92980Lifetime(New_Player92980Stage Stage, int CompletedSourceWrites, int CleanupAttempts);
public readonly record struct New_Player92980Cleanup(bool SourceEmptyPathCompleted,
    int SourceCleanupInvocations, int SourceObjectReads, int SourceObjectWrites, int SourceCalls,
    int NewLifetimeReleases, bool NewConstructionRollback);

public sealed class Recovered_Player92980View
{
    readonly Recovered_PlayerChild92980 member;
    internal Recovered_Player92980View(Recovered_PlayerChild92980 member) => this.member = member;
    public Recovered_Player92980Fields CopyFields() => member.CopyFields();
    public byte? ObserveRelativeByte(int offset) => member.ObserveRelativeByte(offset);
}

public sealed class New_Player92980CleanupException : Exception
{
    public Recovered_PlayerChild92980 RetainedOwner { get; }
    internal New_Player92980CleanupException(Recovered_PlayerChild92980 member, Exception error)
        : base("NEW Player+92980 rollback failed; same actual scalar member retained", error) => RetainedOwner = member;
    public void New_RetryCleanup() => RetainedOwner.New_ReleaseManagedLifetime();
}

/// <summary>
/// Three actual ordered DWORD bit stores at c71398: 0, 0, ffffffff. No borrowed root,
/// globals, startup context or source allocations. Original class, field types, sizeof
/// and relative [12,24) remain Unknown. Calls require external serialization.
/// Original c713c2 cleanup is empty; managed lifetime invalidation/rollback is NEW.
/// </summary>
public sealed class Recovered_PlayerChild92980 : IDisposable
{
    static readonly Recovered_Player92980Write[] SourceWrites =
    [
        new(0xc713a4, 0, 4, 0),
        new(0xc713ae, 4, 4, 0),
        new(0xc713b9, 8, 4, uint.MaxValue)
    ];
    readonly List<Recovered_Player92980Write> writes = new(3);
    uint dwordAt00, dwordAt04, dwordAt08;
    New_Player92980Stage stage = New_Player92980Stage.Constructing;
    bool published, constructionFailed, sourceEmptyPathCompleted;
    int cleanupAttempts, sourceCleanupInvocations, newLifetimeReleases;
    internal Action<Recovered_PlayerChild92980, New_Player92980Point, int>? Fault;

    private Recovered_PlayerChild92980() { }
    public int SourceEntry => 0xc71398;
    public int SourceCleanupEntry => 0xc713c2;
    public int SourcePlayerOffset => 0x92980;
    public int RepresentedExtent => 12;
    public int PlacementDistance => 24;
    public int? NativeSize => null;
    public string? ProvedClassName => null;
    public string? ProvedFieldTypes => null;
    public bool SourceConstructionCompleted => published;
    public bool SourceWritesCompleted => writes.Count == 3;
    public static Recovered_PlayerChild92980 Recovered_ConstructAtC71398() => Construct(null);

    static Recovered_PlayerChild92980 Construct(Action<Recovered_PlayerChild92980, New_Player92980Point, int>? fault)
    {
        var member = new Recovered_PlayerChild92980 { Fault = fault };
        try
        {
            member.At(New_Player92980Point.BeforeSourceWrite, 0);
            member.dwordAt00 = 0;
            member.Wrote(0);
            member.At(New_Player92980Point.BeforeSourceWrite, 1);
            member.dwordAt04 = 0;
            member.Wrote(1);
            member.At(New_Player92980Point.BeforeSourceWrite, 2);
            member.dwordAt08 = uint.MaxValue;
            member.Wrote(2);
            member.At(New_Player92980Point.BeforePublication, 0);
            member.published = true;
            member.stage = New_Player92980Stage.Live;
            return member;
        }
        catch (Exception operation)
        {
            member.constructionFailed = true;
            // Reusing the proved empty cleanup before constructor return is a NEW
            // rollback policy. No native constructor EH behavior is inferred.
            try { member.New_ReleaseManagedLifetime(); }
            catch (Exception cleanup)
            {
                throw new AggregateException("NEW operation then retained scalar-member cleanup failure", operation,
                    new New_Player92980CleanupException(member, cleanup));
            }
            ExceptionDispatchInfo.Capture(operation).Throw();
            throw;
        }
    }
    void Wrote(int index) { writes.Add(SourceWrites[index]); At(New_Player92980Point.AfterSourceWrite, index); }
    void At(New_Player92980Point point, int index) => Fault?.Invoke(this, point, index);
    void EnsureLive()
    {
        if (stage != New_Player92980Stage.Live)
            throw new ObjectDisposedException(nameof(Recovered_PlayerChild92980));
    }
    Recovered_Player92980Fields ReadFields() => new(writes.Count >= 1 ? dwordAt00 : null,
        writes.Count >= 2 ? dwordAt04 : null, writes.Count >= 3 ? dwordAt08 : null);
    byte? ReadKnownByte(int offset)
    {
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        if (offset >= 12) return null;
        int index = offset / 4;
        if (writes.Count <= index) return null;
        uint value = index switch { 0 => dwordAt00, 1 => dwordAt04, _ => dwordAt08 };
        return unchecked((byte)(value >> ((offset % 4) * 8)));
    }
    public Recovered_Player92980Fields CopyFields() { EnsureLive(); return ReadFields(); }
    public byte? ObserveRelativeByte(int offset) { EnsureLive(); return ReadKnownByte(offset); }
    public byte?[] CopyByteObservations() { EnsureLive(); return Enumerable.Range(0, 12).Select(ReadKnownByte).ToArray(); }
    public Recovered_Player92980View BorrowView() { EnsureLive(); return new(this); }
    public Recovered_Player92980Write[] CopyConstructionWrites() => writes.ToArray();
    public New_Player92980Lifetime ObserveLifetime() => new(stage, writes.Count, cleanupAttempts);
    public New_Player92980Cleanup CopyCleanupSummary() => new(sourceEmptyPathCompleted, sourceCleanupInvocations,
        0, 0, 0, newLifetimeReleases, constructionFailed);

    public void Dispose() => New_ReleaseManagedLifetime();
    public void New_ReleaseManagedLifetime()
    {
        if (stage == New_Player92980Stage.Disposed) return;
        stage = New_Player92980Stage.CleanupIncomplete;
        cleanupAttempts++;
        sourceEmptyPathCompleted = false;
        At(New_Player92980Point.BeforeSourceCleanup, 0);
        Recovered_EmptyCleanupAtC713c2();
        sourceCleanupInvocations++;
        sourceEmptyPathCompleted = true;
        At(New_Player92980Point.BeforeManagedRelease, 0);
        newLifetimeReleases++;
        stage = New_Player92980Stage.Disposed;
        Fault = null;
    }
    // Full c713c2..c713cc: frame/local receiver spill/leave/ret. No scalar clearing.
    static void Recovered_EmptyCleanupAtC713c2() { }

    internal Recovered_Player92980Fields New_TestFields => ReadFields();
    internal byte? New_TestObserveRelativeByte(int offset) => ReadKnownByte(offset);
    // Test-only raw mutations do not establish source-write knownness or repair state.
    internal void New_TestSetRawFields(uint at00, uint at04, uint at08)
    { dwordAt00 = at00; dwordAt04 = at04; dwordAt08 = at08; }
    internal static Recovered_PlayerChild92980 New_TestConstruct(Action<Recovered_PlayerChild92980, New_Player92980Point, int> fault)
        => Construct(fault);
}
internal enum New_Player92980Point
{
    BeforeSourceWrite, AfterSourceWrite, BeforePublication,
    BeforeSourceCleanup, BeforeManagedRelease
}
