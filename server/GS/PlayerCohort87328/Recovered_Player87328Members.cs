using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
[assembly: InternalsVisibleTo("GsFoundation.PlayerCohort87328.Tests")]
namespace Jianxia2.Server.GS.Actors;

public enum New_Player87328Stage { Live, CleanupIncomplete, Disposed }
public enum Recovered_Player87328ByteKind { Unknown, Scalar, SymbolicVtable, SelfReference, SymbolicFunction }
public readonly record struct Recovered_Player87328Byte(Recovered_Player87328ByteKind Kind, byte? Value, int? Address, int? ReferenceOffset, string? Symbol);
public sealed record Recovered_Player87328FunctionIdentity(string SourceSymbol, int SourceAddress) { public bool NativeCallable => false; }
public readonly record struct Recovered_Player87328Call(int Site, int Entry);
public readonly record struct Recovered_Player87328Write(int Site, int Offset, int Width, Recovered_Player87328ByteKind Kind, long Value);
public readonly record struct New_Player87328Cleanup(int SourceReads, int SourceWrites, int NewClearedBytes, int NewDroppedReferences, bool NewPartialFailureCleanup);
public readonly record struct New_Player87328Lifetime(New_Player87328Stage Stage, bool HoldsState, int CleanupAttempts);

/// <summary>Guarded view retains its real member and, when grouped, the real cohort owner.</summary>
public sealed class Recovered_Player87328View
{
    readonly Recovered_Player87328Member member;
    readonly New_OwnedPlayer87328Members? cohort;
    internal Recovered_Player87328View(Recovered_Player87328Member member, New_OwnedPlayer87328Members? cohort = null)
    { this.member = member; this.cohort = cohort; }
    public Recovered_Player87328Byte ObserveRelativeByte(int offset) { cohort?.EnsureLive(); return member.ObserveRelativeByte(offset); }
}
public sealed class New_Player87328MemberCleanupException : Exception
{
    readonly Recovered_Player87328Member owner;
    internal New_Player87328MemberCleanupException(Recovered_Player87328Member owner, Exception error) : base("NEW retained member cleanup", error) { this.owner = owner; }
    public void New_RetryCleanup() => owner.Dispose();
}

/// <summary>Three fixed original constructors only. KAntiPlugin is represented solely by its
/// proved vptr and cleanup writes. Creator addresses are non-callable identities; no unknown
/// check, CreateIns implementation, nonfresh disposal, native sizeof or Player readiness exists.</summary>
public sealed class Recovered_Player87328Member : IDisposable
{
    readonly int profile;
    New_Player87328Stage stage;
    bool constructed, constructionFailed;
    int attempts, cleanupReads, cleanupWrites;
    int? vptr;
    object? pointer08, pointer20;
    bool pointer08Known, pointer20Known;
    byte[]? bytes;
    bool bytesKnown;
    Recovered_FreshCircularHeader? header;
    uint tail58;
    bool tailKnown;
    Recovered_Player87328FunctionIdentity?[]? functions;
    object?[]? instances;
    bool instancesKnown;
    int functionsKnown;
    New_Player87328Cleanup cleanup;
    internal Action<Recovered_Player87328Member, New_Player87328Point, int>? Fault;
    private Recovered_Player87328Member(int profile) { this.profile = profile; }
    public int SourceEntry => Player87328Facts.Entries[profile];
    public int SourcePlayerOffset => Player87328Facts.Offsets[profile];
    public int RepresentedExtent => Player87328Facts.Extents[profile];
    public int? NativeSize => null;
    public string? ProvedClassName => profile == 0 ? "KAntiPlugin" : null;
    public New_Player87328Lifetime ObserveLifetime() => new(stage, HasState, attempts);
    bool HasState => vptr.HasValue || bytes is not null || header is not null || functions is not null || instances is not null;
    public New_Player87328Cleanup CopyCleanupSummary() => cleanup;
    public static Recovered_Player87328Member Recovered_ConstructAt4f2a98() => Construct(0, null);
    public static Recovered_Player87328Member Recovered_ConstructAtA2491c() => Construct(1, null);
    public static Recovered_Player87328Member Recovered_ConstructAtA3cfa4() => Construct(2, null);
    static Recovered_Player87328Member Construct(int profile, Action<Recovered_Player87328Member, New_Player87328Point, int>? fault)
    {
        var s = new Recovered_Player87328Member(profile) { Fault = fault };
        try
        {
            s.At(New_Player87328Point.Construction, 0);
            if (profile == 0)
            {
                s.vptr = 0x1c20d70; s.At(New_Player87328Point.Construction, 1);
                // +08 is deliberately unknown until the original non-deleting cleanup writes it.
            }
            else if (profile == 1)
            {
                s.bytes = new byte[72]; s.At(New_Player87328Point.Construction, 10);
                s.header = Recovered_FreshCircularHeader.Recovered_ConstructAtA2c1ca(); s.At(New_Player87328Point.Construction, 1);
                Array.Clear(s.bytes); s.bytesKnown = true; s.At(New_Player87328Point.Construction, 2);
                s.tail58 = 0; s.tailKnown = true; s.At(New_Player87328Point.Construction, 3);
            }
            else
            {
                s.instances = new object?[4]; s.At(New_Player87328Point.Construction, 10);
                s.functions = new Recovered_Player87328FunctionIdentity?[4]; s.At(New_Player87328Point.Construction, 11);
                s.pointer20 = null; s.pointer20Known = true; s.At(New_Player87328Point.Construction, 1);
                Array.Clear(s.instances); s.instancesKnown = true; s.At(New_Player87328Point.Construction, 2);
                for (int i = 0; i < 4; i++)
                { s.functions[i] = Player87328Facts.Functions[i]; s.functionsKnown |= 1 << i; s.At(New_Player87328Point.Construction, 3 + i); }
            }
            s.At(New_Player87328Point.BeforePublication, 0); s.constructed = true; return s;
        }
        catch (Exception operation)
        {
            s.constructionFailed = true;
            try { s.Cleanup(); }
            catch (Exception error) { throw new AggregateException("NEW operation then retained member cleanup", operation, new New_Player87328MemberCleanupException(s, error)); }
            ExceptionDispatchInfo.Capture(operation).Throw(); throw;
        }
    }
    void At(New_Player87328Point point, int index) => Fault?.Invoke(this, point, index);
    internal void EnsureLive() { if (stage != New_Player87328Stage.Live) throw new ObjectDisposedException(nameof(Recovered_Player87328Member)); }
    public Recovered_Player87328View BorrowView() { EnsureLive(); return new(this); }
    public Recovered_Player87328Byte ObserveRelativeByte(int offset)
    {
        EnsureLive(); if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset)); if (offset >= RepresentedExtent) return default;
        if (profile == 0)
        {
            if (offset < 8 && vptr is { } address) return new(Recovered_Player87328ByteKind.SymbolicVtable, null, address, null, "_ZTV11KAntiPlugin+16");
            return offset >= 8 && pointer08Known && pointer08 is null ? Scalar(0) : default;
        }
        if (profile == 1)
        {
            if (offset < 72) return bytesKnown ? Scalar(bytes![offset]) : default;
            if (offset < 88 && header is { } h)
            {
                var link = offset < 80 ? h.LinkAt00 : h.LinkAt08;
                return ReferenceEquals(link, h.Sentinel) ? new(Recovered_Player87328ByteKind.SelfReference, null, null, 72, null) : default;
            }
            return offset >= 88 && tailKnown ? Scalar(unchecked((byte)(tail58 >> (8 * (offset - 88))))) : default;
        }
        if (offset < 32)
        {
            int i = offset / 8;
            return (functionsKnown & (1 << i)) != 0 && functions![i] is { } f
                ? new(Recovered_Player87328ByteKind.SymbolicFunction, null, f.SourceAddress, null, f.SourceSymbol) : default;
        }
        if (offset < 40) return pointer20Known && pointer20 is null ? Scalar(0) : default;
        return instancesKnown && instances![ (offset - 40) / 8 ] is null ? Scalar(0) : default;
    }
    static Recovered_Player87328Byte Scalar(byte value) => new(Recovered_Player87328ByteKind.Scalar, value, null, null, null);
    public Recovered_Player87328Byte[] CopyByteObservations() { EnsureLive(); return Enumerable.Range(0, RepresentedExtent).Select(ObserveRelativeByte).ToArray(); }
    public Recovered_Player87328FunctionIdentity GetFunctionIdentity(int index)
    { EnsureLive(); if (profile != 2 || index < 0 || index >= 4) throw new ArgumentOutOfRangeException(nameof(index)); return functions![index] ?? throw new InvalidOperationException("Original identity store has not executed"); }
    public Recovered_Player87328Write[] CopyConstructionWrites() => constructed ? (Recovered_Player87328Write[])Player87328Facts.Writes[profile].Clone() : [];
    public Recovered_Player87328Call[] CopyConstructionCalls() => constructed ? (Recovered_Player87328Call[])Player87328Facts.Calls[profile].Clone() : [];
    public Recovered_Player87328Write[] CopyLatestSourceCleanupWrites() => profile == 0 ? Player87328Facts.AntiCleanupWrites[..cleanupWrites] : [];
    public Recovered_Player87328Call[] CopyFreshCleanupCalls() => stage == New_Player87328Stage.Disposed && !constructionFailed && profile == 1 ? (Recovered_Player87328Call[])Player87328Facts.CircularCleanupCalls.Clone() : [];
    public void Dispose() => Cleanup();
    void Cleanup()
    {
        if (stage == New_Player87328Stage.Disposed) return;
        stage = New_Player87328Stage.CleanupIncomplete; attempts++; cleanupReads = 0; cleanupWrites = 0;
        if (profile == 0 && (constructed || vptr.HasValue))
        {
            vptr = 0x1c20d70; cleanupWrites = 1; At(New_Player87328Point.CleanupWrite, 0);
            pointer08 = null; pointer08Known = true; cleanupWrites = 2; At(New_Player87328Point.CleanupWrite, 1);
            // Original literal-zero branch skips delete[]. No check method is implemented or invoked.
        }
        else if (profile == 1 && header is { } h)
        {
            var next = h.LinkAt00; cleanupReads++; At(New_Player87328Point.CleanupRead, 0);
            // The second-link comparison is a NEW fresh-shape guard, not an extra claimed source read.
            if (!ReferenceEquals(next, h.Sentinel) || !ReferenceEquals(h.LinkAt08, h.Sentinel)) throw new InvalidOperationException("Nonfresh circular cleanup unclosed; actual owner retained");
        }
        else if (profile == 2 && instancesKnown)
        {
            for (int i = 0; i < 4; i++)
            {
                var instance = instances![i]; cleanupReads++; At(New_Player87328Point.CleanupRead, i);
                if (instance is not null) throw new InvalidOperationException("Nonfresh virtual cleanup unclosed; actual owner retained");
                // Source null branch skips both virtual call and its subsequent null store.
            }
        }
        At(New_Player87328Point.BeforeDrop, 0);
        int cleared = 0, dropped = 0;
        if (bytes is not null) { Array.Clear(bytes); cleared = bytes.Length; bytes = null; dropped++; }
        if (header is not null) { header = null; dropped++; }
        if (functions is not null) { Array.Clear(functions); functions = null; dropped++; }
        if (instances is not null) { Array.Clear(instances); instances = null; dropped++; }
        vptr = null; // NEW symbolic metadata discard; this is not a dropped owned reference.
        pointer08 = null; pointer20 = null; bytesKnown = false; tailKnown = false; functionsKnown = 0; instancesKnown = false;
        cleanup = new(cleanupReads, cleanupWrites, cleared, dropped, constructionFailed);
        stage = New_Player87328Stage.Disposed; Fault = null;
    }
    internal static Recovered_Player87328Member New_TestConstruct(int profile, Action<Recovered_Player87328Member, New_Player87328Point, int> fault)
    { if (profile < 0 || profile > 2) throw new ArgumentOutOfRangeException(nameof(profile)); return Construct(profile, fault); }
}
internal enum New_Player87328Point { Construction, BeforePublication, CleanupRead, CleanupWrite, BeforeDrop }
