using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using Recovered.GS.Configuration;
using Jianxia2.Server.GS.IniFileLoad;
using Jianxia2.Server.GS.VfsPackOpen;
using Jianxia2.Server.GS.MomentumGeneral;
using Jianxia2.Server.GS.MomentumSpecified;
[assembly: InternalsVisibleTo("GsFoundation.PlayerMomentum.Tests")]
namespace Jianxia2.Server.GS.PlayerMomentum;

public enum New_PlayerMomentumStage
{
    Fresh,BeforeLocalAllocation,LocalAllocated,ReadAttempt,HolderNull,BeforeOpen,HolderAssigned,
    DiagnosticPrefix,DiagnosticWritten,BeforeRules,AfterRules,BeforeIniRelease,HolderReleased,
    BeforeFlagStore,FlagStored,PointerStored,Dword8Stored,DwordCStored,Dword10Stored,Dword14Stored,Dword18Stored,TailCleared,MemberReturned,Disposed
}
public readonly record struct New_PlayerMomentumObservation(byte AttemptByte,New_PlayerMomentumStage LastBoundary,
    int LoaderCalls,int NormalLoaderReturns,int FlagStores,bool? LastFileLoadReturnedNull,
    int DiagnosticCalls,ulong DiagnosticKnownMask,ulong FailedMemberKnownMask,bool Disposed);
public readonly record struct Recovered_MomentumByteObservation(bool Represented,bool Known,byte? Value);

/// <summary>Guarded view of a real NEW owned diagnostic destination, not native stdout.</summary>
public sealed class New_MomentumDiagnosticView
{
    readonly New_PlayerMomentumGlobals owner;
    internal New_MomentumDiagnosticView(New_PlayerMomentumGlobals owner){this.owner=owner;}
    public Recovered_MomentumByteObservation ObserveByte(int offset)=>owner.ObserveDiagnosticByte(offset);
    public byte[] CopyCompletedBytes()=>owner.CopyDiagnosticBytes();
}

/// <summary>Owns only the proved52B constructor-write footprint. No sizeof/whole Player claim.
/// The later bytes are unrepresented/unknown. Shared rule storage belongs to the supplied globals.</summary>
public sealed class Recovered_KPlayerMomentum : IDisposable
{
    New_PlayerMomentumGlobals? globals;
    byte[]? backing;
    ulong known;
    internal Recovered_KPlayerMomentum(New_PlayerMomentumGlobals globals){this.globals=globals;backing=new byte[52];known=0;}
    internal byte[]? BackingForTest=>backing;
    internal ulong KnownForTest=>known;
    internal New_PlayerMomentumGlobals? GlobalsForTest=>globals;
    void Live(){if(backing is null)throw new ObjectDisposedException(nameof(Recovered_KPlayerMomentum));}
    internal void StoreNull(){BinaryPrimitives.WriteUInt64LittleEndian(backing!,0);known|=255;}
    internal void StoreDword(int offset,int value){BinaryPrimitives.WriteInt32LittleEndian(backing!.AsSpan(offset,4),value);known|=15UL<<offset;}
    internal void ClearTail(){Array.Clear(backing!,28,24);known|=((1UL<<24)-1)<<28;}
    public Recovered_MomentumByteObservation ObserveLogicalByte(int offset)
    {Live();if(offset<0)throw new ArgumentOutOfRangeException(nameof(offset));if(offset>=52)return new(false,false,null);bool k=(known&(1UL<<offset))!=0;return new(true,k,k?backing![offset]:null);}
    public byte[] CopyConstructedBytes(){Live();if(known!=(1UL<<52)-1)throw new InvalidOperationException("Constructor footprint is not fully written");return(byte[])backing!.Clone();}
    public Recovered_MomentumGeneralView BorrowGeneralView(){Live();return globals!.BorrowGeneralView();}
    public New_MomentumSpecifiedRuleView BorrowRule(int index){Live();return globals!.BorrowRule(index);}
    public bool TryGetWorldRuleIndex(int worldId,out int index){Live();return globals!.TryGetWorldRuleIndex(worldId,out index);}
    public void Dispose(){if(backing is null)return;Array.Clear(backing);backing=null;known=0;globals=null;}
}

/// <summary>Actual scoped managed ownership of the three symbol-proved shared rule objects and
/// source attempt byte. Fresh construction executes their producers; callers cannot import a ready flag.
/// Uses original gate/business order with explicit NEW managed resource and diagnostic destinations.
/// Borrows its VFS/INI pool, and requires exclusive use. It does not construct a whole Player.</summary>
public sealed class New_PlayerMomentumGlobals : IDisposable
{
    readonly Recovered_KIniRecycle pool;
    readonly New_IniFileLoader loader;
    New_OwnedMomentumSpecified? rules;
    byte[]? diagnostic;
    byte attempt;
    ulong diagnosticKnown,failedMemberKnown;
    bool busy,disposed;
    int loaderCalls,normalLoaderReturns,flagStores,diagnosticCalls;
    bool? lastFileLoadReturnedNull;
    New_PlayerMomentumStage boundary;
    internal Action<New_PlayerMomentumStage,New_PlayerMomentumGlobals,Recovered_KPlayerMomentum?>? Fault;
    internal MomentumSpecifiedFaults? RuleFaults;
    internal Recovered_KPlayerMomentum? LastMemberForTest;
    internal New_OwnedMomentumSpecified RulesForTest=>rules!;
    internal byte[]? DiagnosticForTest=>diagnostic;
    internal byte AttemptForTest{get=>attempt;set=>attempt=value;}
    private New_PlayerMomentumGlobals(New_ClosedGsVfs files,Recovered_KIniRecycle pool,New_MomentumSpecifiedLimits limits)
    {
        this.pool=pool;loader=new(files,pool);
        // Real fresh producer for the source BSS byte, then actual General/vector/map construction.
        attempt=0;
        try{rules=New_OwnedMomentumSpecified.New_ConstructSharedRules(limits);diagnostic=new byte[50];}
        catch{rules?.Dispose();throw;}
    }
    public static New_PlayerMomentumGlobals New_ConstructFresh(New_ClosedGsVfs files,Recovered_KIniRecycle pool,New_MomentumSpecifiedLimits? limits=null)
    {ArgumentNullException.ThrowIfNull(files);ArgumentNullException.ThrowIfNull(pool);return new(files,pool,limits??new());}
    void Live(){if(disposed)throw new ObjectDisposedException(nameof(New_PlayerMomentumGlobals));}
    void At(New_PlayerMomentumStage stage,Recovered_KPlayerMomentum? member=null)
    {boundary=stage;Fault?.Invoke(stage,this,member);}
    public New_PlayerMomentumObservation Observe()=>new(attempt,boundary,loaderCalls,normalLoaderReturns,flagStores,lastFileLoadReturnedNull,diagnosticCalls,diagnosticKnown,failedMemberKnown,disposed);
    public New_MomentumSpecifiedObservation ObserveRules(){Live();return rules!.Observe();}
    public Recovered_MomentumGeneralView BorrowGeneralView(){Live();return rules!.BorrowGeneralView();}
    public New_MomentumSpecifiedRuleView BorrowRule(int index){Live();return rules!.BorrowRule(index);}
    public bool TryGetWorldRuleIndex(int worldId,out int index){Live();return rules!.TryGetWorldRuleIndex(worldId,out index);}
    public New_MomentumDiagnosticView BorrowDiagnosticView(){Live();return new(this);}
    internal Recovered_MomentumByteObservation ObserveDiagnosticByte(int offset)
    {Live();if(offset<0||offset>=50)throw new ArgumentOutOfRangeException(nameof(offset));bool k=(diagnosticKnown&(1UL<<offset))!=0;return new(true,k,k?diagnostic![offset]:null);}
    internal byte[] CopyDiagnosticBytes(){Live();if(diagnosticKnown!=(1UL<<50)-1)throw new InvalidOperationException("No complete owned diagnostic write");return(byte[])diagnostic!.Clone();}

    public Recovered_KPlayerMomentum Recovered_ConstructAtA8d350()
    {
        Live();if(busy)throw new InvalidOperationException("NEW exclusive momentum construction required");busy=true;
        Recovered_KPlayerMomentum? member=null;LastMemberForTest=null;failedMemberKnown=0;
        try
        {
            At(New_PlayerMomentumStage.BeforeLocalAllocation);member=new(this);LastMemberForTest=member;At(New_PlayerMomentumStage.LocalAllocated,member);
            At(New_PlayerMomentumStage.ReadAttempt,member);
            if(attempt!=1)
            {
                LoadAtA8d3d4();normalLoaderReturns++;
                At(New_PlayerMomentumStage.BeforeFlagStore,member);attempt=1;flagStores++;At(New_PlayerMomentumStage.FlagStored,member);
            }
            member.StoreNull();At(New_PlayerMomentumStage.PointerStored,member);
            member.StoreDword(8,0);At(New_PlayerMomentumStage.Dword8Stored,member);
            member.StoreDword(12,10);At(New_PlayerMomentumStage.DwordCStored,member);
            member.StoreDword(16,0);At(New_PlayerMomentumStage.Dword10Stored,member);
            member.StoreDword(20,0);At(New_PlayerMomentumStage.Dword14Stored,member);
            member.StoreDword(24,0);At(New_PlayerMomentumStage.Dword18Stored,member);
            member.ClearTail();At(New_PlayerMomentumStage.TailCleared,member);
            At(New_PlayerMomentumStage.MemberReturned,member);return member;
        }
        catch{failedMemberKnown=member?.KnownForTest??0;member?.Dispose();throw;}
        finally{busy=false;}
    }
    void WriteMissingDiagnostic()
    {
        diagnosticCalls++;
        // a8d43c printf's exact formatted bytes, written to a real NEW owned destination.
        // There is no newline. No libc/stdout/errno/return-value equivalence is claimed.
        "Failed to load file: "u8.CopyTo(diagnostic);diagnosticKnown|=(1UL<<21)-1;At(New_PlayerMomentumStage.DiagnosticPrefix);
        New_OwnedMomentumGeneralRule.OriginalPath.CopyTo(diagnostic.AsSpan(21));diagnosticKnown=(1UL<<50)-1;At(New_PlayerMomentumStage.DiagnosticWritten);
    }
    void LoadAtA8d3d4()
    {
        loaderCalls++;lastFileLoadReturnedNull=null;
        Recovered_KIniLease? ini=null;Exception? operationError=null,releaseError=null;
        try
        {
            At(New_PlayerMomentumStage.HolderNull);At(New_PlayerMomentumStage.BeforeOpen);
            ini=loader.Recovered_OpenAtF56b28(New_OwnedMomentumGeneralRule.OriginalPath);
            lastFileLoadReturnedNull=ini is null;At(New_PlayerMomentumStage.HolderAssigned);
            if(ini is null)WriteMissingDiagnostic();
            else{At(New_PlayerMomentumStage.BeforeRules);rules!.New_ApplySharedReader(ini,RuleFaults);At(New_PlayerMomentumStage.AfterRules);}
        }
        catch(Exception e){operationError=e;}
        if(ini is not null)
        {
            // A NEW fault before Release still leaves an owned holder that must really release.
            try{At(New_PlayerMomentumStage.BeforeIniRelease);}
            catch(Exception e){operationError=operationError is null?e:new AggregateException("NEW operation then pre-release boundary failures",operationError,e);}
            try{ini.Dispose();ini=null;At(New_PlayerMomentumStage.HolderReleased);}
            catch(Exception e)
            {
                releaseError=e;
                if(ini is not null)
                {try{ini.New_DrainUnpublishedLease(pool);}catch(Exception drain){releaseError=new AggregateException("NEW INI release then targeted drain failures",e,drain);}}
            }
        }
        // NEW managed exception policy. Shared source writes survive; neither error becomes a normal return.
        if(operationError is not null&&releaseError is not null)throw new AggregateException("NEW momentum operation then INI release failures",operationError,releaseError);
        if(operationError is not null)ExceptionDispatchInfo.Capture(operationError).Throw();
        if(releaseError is not null)ExceptionDispatchInfo.Capture(releaseError).Throw();
    }
    public void Dispose()
    {
        if(disposed)return;if(busy)throw new InvalidOperationException("NEW exclusive shared disposal required");
        rules?.Dispose();rules=null;
        if(diagnostic is not null){Array.Clear(diagnostic);diagnostic=null;}diagnosticKnown=0;
        LastMemberForTest=null;Fault=null;RuleFaults=null;disposed=true;boundary=New_PlayerMomentumStage.Disposed;
    }
}
