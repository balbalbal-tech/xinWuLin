using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using Jianxia2.GS;

[assembly: InternalsVisibleTo("GsFoundation.PlayerChild91168.Tests")]
namespace Jianxia2.Server.GS.Actors;

public enum New_Player91168Stage { Constructing, Live, CleanupIncomplete, Disposed }
public enum Recovered_Player91168ByteKind { Unknown, Scalar, OwnerReference }
public enum Recovered_Player91168ActionKind { OwnerWrite, ByteWrite, GlobalRead, NonzeroBranch, PathHash, GlobalWrite }
public readonly record struct Recovered_Player91168Byte<TOwner>(
    Recovered_Player91168ByteKind Kind, byte? Value, Recovered_OwnerObservation<TOwner> Owner, int? OwnerByteIndex) where TOwner : class;
public readonly record struct Recovered_Player91168Fields<TOwner>(
    Recovered_OwnerObservation<TOwner> OwnerAt00, byte? ByteAt08) where TOwner : class;
public readonly record struct Recovered_Player91168Action(
    int Site, Recovered_Player91168ActionKind Kind, uint? Value, bool? BranchTaken);
public readonly record struct New_Player91168Lifetime(
    New_Player91168Stage Stage, bool HoldsOwnerReference, bool HoldsGlobalsReference,
    int CompletedInstanceWrites, int CompletedSourceSteps, int CleanupAttempts);
public readonly record struct New_Player91168Cleanup(
    bool SourceEmptyPathCompleted, int SourceObjectReads, int SourceObjectWrites,
    int SourceGlobalReads, int SourceGlobalWrites, int SourceHelperCalls,
    int NewReferencePresenceReads, int NewOwnerReferenceDrops, int NewGlobalsReferenceDrops,
    bool NewConstructionRollback);

public sealed class Recovered_Player91168View<TOwner> where TOwner : class
{
    readonly Recovered_PlayerChild91168<TOwner> member;
    internal Recovered_Player91168View(Recovered_PlayerChild91168<TOwner> member) => this.member = member;
    public Recovered_Player91168Byte<TOwner> ObserveRelativeByte(int offset) => member.ObserveRelativeByte(offset);
    public Recovered_Player91168Fields<TOwner> CopyFields() => member.CopyFields();
    public New_KMeridianScriptIdSnapshot CopySharedGlobal() => member.CopySharedGlobal();
}

public sealed class New_Player91168CleanupException<TOwner> : Exception where TOwner : class
{
    public Recovered_PlayerChild91168<TOwner> RetainedOwner { get; }
    internal New_Player91168CleanupException(Recovered_PlayerChild91168<TOwner> member, Exception error)
        : base("NEW Player+91168 rollback failed; same actual member retained", error) => RetainedOwner = member;
    public void New_RetryCleanup() => RetainedOwner.New_ReleaseManagedReferences();
}

/// <summary>
/// Actual borrowed Player reference, BYTE0 and conditional current shared DWORD update.
/// The native class/sizeof and [9,6168) are Unknown. Normal source cleanup is the complete
/// b978c6→b979c2 empty closure. Managed reference drops and unpublished rollback are NEW.
/// </summary>
public sealed class Recovered_PlayerChild91168<TOwner> : IDisposable where TOwner : class
{
    static ReadOnlySpan<byte> SourcePath => "\\script\\meridian\\meridian_exp_exchg_zhenqi.lua"u8;
    readonly List<Recovered_Player91168Action> trace = new(6);
    Recovered_OwnerObservation<TOwner> ownerAt00;
    New_KMeridianScriptIdGlobals? globals;
    byte byteAt08;
    bool ownerWritten, byteWritten, published, constructionFailed, sourceEmptyPathCompleted;
    New_Player91168Stage stage = New_Player91168Stage.Constructing;
    int cleanupAttempts, sourceHelperCalls, newReferencePresenceReads, newOwnerReferenceDrops, newGlobalsReferenceDrops;
    internal Action<Recovered_PlayerChild91168<TOwner>, New_Player91168Point, int>? Fault;

    private Recovered_PlayerChild91168(New_KMeridianScriptIdGlobals globals) => this.globals = globals;
    public int SourceEntry => 0xb9789c;
    public int SourceInitializeEntry => 0xb97988;
    public int SourceCleanupEntry => 0xb978c6;
    public int SourceCleanupHelper => 0xb979c2;
    public int SourcePlayerOffset => 0x91168;
    public int RepresentedExtent => 9;
    public int PlacementDistance => 6168;
    public int? NativeSize => null;
    public string? ProvedClassName => null;
    public bool SourceConstructionCompleted => published;
    public bool InstanceWritesCompleted => ownerWritten && byteWritten;
    public static byte[] CopySourcePathBytes() => SourcePath.ToArray();

    public static Recovered_PlayerChild91168<TOwner> Recovered_ConstructAtB9789c(
        TOwner player, New_KMeridianScriptIdGlobals globals)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(globals);
        return Construct(player, globals, null);
    }
    static Recovered_PlayerChild91168<TOwner> Construct(TOwner player, New_KMeridianScriptIdGlobals globals,
        Action<Recovered_PlayerChild91168<TOwner>, New_Player91168Point, int>? fault)
    {
        var member = new Recovered_PlayerChild91168<TOwner>(globals) { Fault = fault };
        try
        {
            member.At(New_Player91168Point.BeforeSourceStep, 0);
            member.ownerAt00 = Recovered_OwnerObservation<TOwner>.Known(player);
            member.ownerWritten = true;
            member.Did(0, new(0xb978b4, Recovered_Player91168ActionKind.OwnerWrite, null, null));
            member.At(New_Player91168Point.BeforeSourceStep, 1);
            member.byteAt08 = 0;
            member.byteWritten = true;
            member.Did(1, new(0xb97998, Recovered_Player91168ActionKind.ByteWrite, 0, null));
            member.At(New_Player91168Point.BeforeSourceStep, 2);
            uint current = globals.ReadAtB979a3();
            member.Did(2, new(0xb979a3, Recovered_Player91168ActionKind.GlobalRead, current, null));
            member.At(New_Player91168Point.BeforeSourceStep, 3);
            bool nonzero = current != 0;
            member.Did(3, new(0xb979a7, Recovered_Player91168ActionKind.NonzeroBranch, null, nonzero));
            if (!nonzero)
            {
                member.At(New_Player91168Point.BeforeSourceStep, 4);
                uint hash = Recovered_KapkArchive.FilenameHash(SourcePath);
                member.Did(4, new(0xb979b0, Recovered_Player91168ActionKind.PathHash, hash, null));
                member.At(New_Player91168Point.BeforeSourceStep, 5);
                globals.StoreAtB979be(hash);
                member.Did(5, new(0xb979be, Recovered_Player91168ActionKind.GlobalWrite, hash, null));
            }
            member.At(New_Player91168Point.BeforePublication, 0);
            member.published = true;
            member.stage = New_Player91168Stage.Live;
            return member;
        }
        catch (Exception operation)
        {
            member.constructionFailed = true;
            // NEW rollback policy, not original native EH. The original empty cleanup
            // cannot undo earlier shared writes; the actual global cell is never reset.
            try { member.New_ReleaseManagedReferences(); }
            catch (Exception cleanup)
            {
                throw new AggregateException("NEW operation then retained member cleanup failure", operation,
                    new New_Player91168CleanupException<TOwner>(member, cleanup));
            }
            ExceptionDispatchInfo.Capture(operation).Throw();
            throw;
        }
    }
    void Did(int index, Recovered_Player91168Action action)
    { trace.Add(action); At(New_Player91168Point.AfterSourceStep, index); }
    void At(New_Player91168Point point, int index) => Fault?.Invoke(this, point, index);
    void EnsureLive()
    {
        if (stage != New_Player91168Stage.Live)
            throw new ObjectDisposedException(nameof(Recovered_PlayerChild91168<TOwner>));
    }
    Recovered_Player91168Fields<TOwner> ReadFields() => new(ownerWritten ? ownerAt00 : default, byteWritten ? byteAt08 : null);
    Recovered_Player91168Byte<TOwner> ReadKnownByte(int offset)
    {
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        if (offset >= 9) return default;
        if (offset < 8)
            return ownerWritten ? new(Recovered_Player91168ByteKind.OwnerReference, null, ownerAt00, offset) : default;
        return byteWritten ? new(Recovered_Player91168ByteKind.Scalar, byteAt08, default, null) : default;
    }
    public Recovered_Player91168Fields<TOwner> CopyFields() { EnsureLive(); return ReadFields(); }
    public Recovered_Player91168Byte<TOwner> ObserveRelativeByte(int offset) { EnsureLive(); return ReadKnownByte(offset); }
    public Recovered_Player91168Byte<TOwner>[] CopyByteObservations()
    { EnsureLive(); return Enumerable.Range(0, 9).Select(ReadKnownByte).ToArray(); }
    public New_KMeridianScriptIdSnapshot CopySharedGlobal() { EnsureLive(); return globals!.CopyCurrent(); }
    public Recovered_Player91168View<TOwner> BorrowView() { EnsureLive(); return new(this); }
    public Recovered_Player91168Action[] CopyConstructionTrace() => trace.ToArray();
    public New_Player91168Lifetime ObserveLifetime() => new(stage, ownerAt00.Value is not null, globals is not null,
        (ownerWritten ? 1 : 0) + (byteWritten ? 1 : 0), trace.Count, cleanupAttempts);
    public New_Player91168Cleanup CopyCleanupSummary() => new(sourceEmptyPathCompleted, 0, 0, 0, 0,
        sourceHelperCalls, newReferencePresenceReads, newOwnerReferenceDrops, newGlobalsReferenceDrops, constructionFailed);

    public void Dispose() => New_ReleaseManagedReferences();
    public void New_ReleaseManagedReferences()
    {
        if (stage == New_Player91168Stage.Disposed) return;
        stage = New_Player91168Stage.CleanupIncomplete;
        cleanupAttempts++;
        sourceEmptyPathCompleted = false;
        At(New_Player91168Point.BeforeSourceCleanup, 0);
        Recovered_CleanupAtB978c6();
        At(New_Player91168Point.AfterSourceCleanup, 0);
        At(New_Player91168Point.BeforeManagedOwnerDrop, 0);
        newReferencePresenceReads++;
        if (ownerAt00.Value is not null) { ownerAt00 = default; newOwnerReferenceDrops++; }
        At(New_Player91168Point.AfterManagedOwnerDrop, 0);
        At(New_Player91168Point.BeforeManagedGlobalsDrop, 0);
        newReferencePresenceReads++;
        if (globals is not null) { globals = null; newGlobalsReferenceDrops++; }
        stage = New_Player91168Stage.Disposed;
        Fault = null;
    }
    void Recovered_CleanupAtB978c6()
    {
        sourceHelperCalls++;
        Recovered_EmptyCleanupAtB979c2();
        sourceEmptyPathCompleted = true;
    }
    // Entire b979c2..b979cc: prologue/local receiver spill/leave/ret. No field accesses.
    static void Recovered_EmptyCleanupAtB979c2() { }

    internal Recovered_Player91168Fields<TOwner> New_TestFields => ReadFields();
    internal New_KMeridianScriptIdGlobals? New_TestGlobals => globals;
    internal void New_TestSetRawByteAt08(byte value) => byteAt08 = value;
    internal Recovered_Player91168Byte<TOwner> New_TestObserveRelativeByte(int offset) => ReadKnownByte(offset);
    internal static Recovered_PlayerChild91168<TOwner> New_TestConstruct(TOwner player, New_KMeridianScriptIdGlobals globals,
        Action<Recovered_PlayerChild91168<TOwner>, New_Player91168Point, int> fault)
    {
        ArgumentNullException.ThrowIfNull(player); ArgumentNullException.ThrowIfNull(globals);
        return Construct(player, globals, fault);
    }
}
internal enum New_Player91168Point
{
    BeforeSourceStep, AfterSourceStep, BeforePublication,
    BeforeSourceCleanup, AfterSourceCleanup, BeforeManagedOwnerDrop, AfterManagedOwnerDrop, BeforeManagedGlobalsDrop
}
