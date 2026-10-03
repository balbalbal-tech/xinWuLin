using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.PlayerChild50f8.Tests")]
namespace Jianxia2.Server.GS.Actors;

public enum Recovered_Player50f8ByteKind { Unknown, Scalar, SelfReference }
public readonly record struct Recovered_Player50f8Byte(Recovered_Player50f8ByteKind Kind, byte? RawValue, int? ReferenceOffset);
public readonly record struct Recovered_Player50f8Call(int SourceSite,int TargetEntry,int ThisOffset);
public readonly record struct Recovered_Player50f8Write(int SourceSite,int Offset,int Width,Recovered_Player50f8ByteKind Kind,long Value);

/// <summary>Bounded source constructor 4f3438 and fresh-only cleanup 4f3456.
/// Only the +18 header is constructed. Source prefix, padding, owner and sizeof
/// are not fabricated. NEW managed lifetime is serial and separate from native EH.</summary>
public sealed class Recovered_PlayerChild50f8 : IDisposable
{
    public const int SourceEntry=0x4f3438, SourcePlayerOffset=0x50f8, RepresentedExtent=0x48;
    public const int SourceTreeEntry=0x4f40ba, ReusedRepresentationEntry=0x4f3ebe;
    private Recovered_FreshTreeHeader? tree;
    private bool disposed;
    private bool freshCleanupPerformed;
    private bool partialFailureCleanup;
    private Recovered_PlayerChild50f8() { }
    public bool IsDisposed => disposed;
    public Recovered_FreshTreeHeader TreeAt18 { get { EnsureLive();return tree!; } }
    private void EnsureLive() { if(disposed)throw new ObjectDisposedException(nameof(Recovered_PlayerChild50f8)); }
    public static Recovered_PlayerChild50f8 Recovered_ConstructAt4f3438() => Construct(null);
    private static Recovered_PlayerChild50f8 Construct(New_Player50f8TestFaults? faults)
    {
        var state=new Recovered_PlayerChild50f8();
        try
        {
            faults?.Checkpoint(New_Player50f8FailurePoint.BeforeTree);
            // Independently proved identical nine-write effects. This managed representation
            // reuse does NOT claim the original source called entry 4f3ebe.
            state.tree=Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe();
            faults?.Checkpoint(New_Player50f8FailurePoint.AfterTreeBeforePublication);
            return state;
        }
        catch
        {
            state.Cleanup(true);
            if(faults is not null)faults.CompletedTreeWasCleaned=state.freshCleanupPerformed;
            throw;
        }
    }
    public Recovered_Player50f8Byte ObserveRelativeByte(int offset)
    {
        EnsureLive();if(offset<0)throw new ArgumentOutOfRangeException(nameof(offset));
        var t=tree!;int o=offset-0x18;
        if(o>=8 && o<12)return Scalar(t.DwordAt08,o-8);
        if(o>=16 && o<24 && t.RootAt10 is null)return Scalar(0,0);
        if(o>=24 && o<32 && ReferenceEquals(t.LeftAt18,t.HeaderAt08))return new(Recovered_Player50f8ByteKind.SelfReference,null,0x20);
        if(o>=32 && o<40 && ReferenceEquals(t.RightAt20,t.HeaderAt08))return new(Recovered_Player50f8ByteKind.SelfReference,null,0x20);
        if(o>=40 && o<48)return Scalar(unchecked((long)t.CountAt28),o-40);
        return default;
    }
    private static Recovered_Player50f8Byte Scalar(long value,int b) => new(Recovered_Player50f8ByteKind.Scalar,unchecked((byte)((ulong)value>>(b*8))),null);
    public Recovered_Player50f8Byte ObservePlayerRelativeByte(int offset)
    {
        EnsureLive();if(offset<0)throw new ArgumentOutOfRangeException(nameof(offset));
        return offset>=SourcePlayerOffset?ObserveRelativeByte(offset-SourcePlayerOffset):default;
    }
    public Recovered_Player50f8Byte[] CopyByteObservations()
    { EnsureLive();var result=new Recovered_Player50f8Byte[RepresentedExtent];for(int i=0;i<result.Length;i++)result[i]=ObserveRelativeByte(i);return result; }
    public Recovered_Player50f8Call[] CopyConstructionCalls() => [new(0x4f344f,0x4f40ba,0x18),new(0x4f40cd,0x4f6558,0x18),new(0x4f656b,0x4f9c5e,0x18),new(0x4f9c74,0x4fce2a,0x18),new(0x4fce3d,0x4fe8ca,0x18),new(0x4f9cbb,0x4fce44,0x18)];
    public Recovered_Player50f8Write[] CopyConstructionWrites() => [
        new(0x4f9c7d,0x20,4,Recovered_Player50f8ByteKind.Scalar,0),new(0x4f9c88,0x28,8,Recovered_Player50f8ByteKind.Scalar,0),new(0x4f9c94,0x30,8,Recovered_Player50f8ByteKind.Scalar,0),new(0x4f9ca0,0x38,8,Recovered_Player50f8ByteKind.Scalar,0),new(0x4f9cac,0x40,8,Recovered_Player50f8ByteKind.Scalar,0),
        new(0x4fce50,0x20,4,Recovered_Player50f8ByteKind.Scalar,0),new(0x4fce5b,0x28,8,Recovered_Player50f8ByteKind.Scalar,0),new(0x4fce6f,0x30,8,Recovered_Player50f8ByteKind.SelfReference,0x20),new(0x4fce7f,0x38,8,Recovered_Player50f8ByteKind.SelfReference,0x20)];
    /// <summary>Only normal fresh disposal returns a source call history. NEW
    /// partial-failure cleanup does not pretend a native EH route was recovered.</summary>
    public Recovered_Player50f8Call[] CopyFreshCleanupCalls() => freshCleanupPerformed && !partialFailureCleanup ? [new(0x4f346d,0x4f341e,0x18),new(0x4f3431,0x4f40ee,0x18),new(0x4f4104,0x4f65f6,0x18),new(0x4f4116,0x4f658c,0x18),new(0x4f4143,0x4f40d4,0x18),new(0x4f40e7,0x4f6572,0x18),new(0x4f6585,0x4f9cea,0x18)] : [];
    public void Dispose() { if(!disposed)Cleanup(false); }
    private void Cleanup(bool partial)
    {
        if(disposed)return;
        if(tree is not null)
        {
            if(tree.RootAt10 is not null || tree.CountAt28!=0 || !ReferenceEquals(tree.LeftAt18,tree.HeaderAt08) || !ReferenceEquals(tree.RightAt20,tree.HeaderAt08))throw new InvalidOperationException("Nonfresh 4f3456 cleanup is unimplemented.");
            // Independently closed fresh branch reads null root, skips nonempty erase,
            // then reaches a call-free allocator-destruction leaf with no object effects.
            freshCleanupPerformed=true;
        }
        partialFailureCleanup=partial;tree=null;disposed=true;
    }
    internal static Recovered_PlayerChild50f8 New_TestConstruct(New_Player50f8TestFaults faults) => Construct(faults);
}
internal enum New_Player50f8FailurePoint { BeforeTree, AfterTreeBeforePublication }
internal sealed class New_Player50f8InjectedFailureException : Exception { }
internal sealed class New_Player50f8TestFaults
{
    internal New_Player50f8FailurePoint Point { get; init; }
    internal bool CompletedTreeWasCleaned { get; set; }
    internal void Checkpoint(New_Player50f8FailurePoint point) { if(Point==point)throw new New_Player50f8InjectedFailureException(); }
}
