using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Recovered.GS.Configuration;
[assembly: InternalsVisibleTo("GsFoundation.MomentumGeneral.Tests")]
namespace Jianxia2.Server.GS.MomentumGeneral;

public enum New_MomentumGeneralOutcome
{
    ConstructedRule, InProgress, GeneralStageCompleted, UnobservedFixedPath,
    NewSelectedDecodeRejected, NewSelectedIniRejected, NewGetterDomainRejected,
    NewManagedFailure, NewInjectedTestFailure, Disposed
}
/// <summary>Bounded last-attempt summary; status bits apply only below CompletedQueries.</summary>
public readonly record struct Recovered_MomentumGeneralObservation(
    New_MomentumGeneralOutcome Outcome, int CompletedQueries, int CurrentQueryIndex,
    byte ReturnedStatusBits, Recovered_FileOrigin? Origin, int? OpenedBytes,
    string? OpenedSha256, string? NewFailure)
{
    public bool WholeMomentumLoaderCompleted => false;
    public bool OriginalGlobalPublicationExecuted => false;
}

/// <summary>Borrowed guarded view. Holds only its owner, never a separate backing reference.</summary>
public sealed class Recovered_MomentumGeneralView
{
    private readonly New_OwnedMomentumGeneralRule owner;
    internal Recovered_MomentumGeneralView(New_OwnedMomentumGeneralRule owner) { this.owner=owner; }
    public int ReadDword(int byteOffset)=>owner.Recovered_ReadDword(byteOffset);
    public int[] CopyDwords()=>owner.Recovered_CopyDwords();
}

/// <summary>
/// NEW actual owner for the 56-byte logical KPlayerMomentum::MomentumChangeRule footprint.
/// The original nested type is attested by the vector destructor symbol. CLR layout is unrelated.
/// Only a completed actual a940d0-derived constructor or this object's retained values provide priors.
/// No native global import, arbitrary caller ready token, flag store or whole-loader completion.
/// Single-owner/exclusive use: this class supplies no native or managed concurrent-mutation contract.
/// </summary>
public sealed class New_OwnedMomentumGeneralRule : IDisposable
{
    private int[]? values;
    private bool constructed, disposed, busy;
    private int clearSteps, completed, current=-1;
    private byte statuses;
    private New_MomentumGeneralOutcome outcome;
    private Recovered_FileOrigin? origin;
    private int? openedBytes;
    private string? openedSha, failure;
    private New_OwnedMomentumGeneralRule() { }
    public const int LogicalByteExtent=56;
    public static ReadOnlySpan<byte> OriginalPath => "\\settings\\player\\momentum.ini"u8;
    public static New_OwnedMomentumGeneralRule Recovered_ConstructAtA940d0()=>Construct(null);
    internal static New_OwnedMomentumGeneralRule Construct(MomentumGeneralFaults? faults)
    {
        var rule=new New_OwnedMomentumGeneralRule();
        try
        {
            valuesAllocate(rule,faults);
            Array.Clear(rule.values!,0,6);rule.clearSteps++;faults?.Construction(1,rule);
            Array.Clear(rule.values!,6,6);rule.clearSteps++;faults?.Construction(2,rule);
            Array.Clear(rule.values!,12,2);rule.clearSteps++;faults?.Construction(3,rule);
            rule.constructed=true;rule.outcome=New_MomentumGeneralOutcome.ConstructedRule;
            return rule;
        }
        catch { rule.ClearAndDrop();rule.disposed=true;rule.outcome=New_MomentumGeneralOutcome.Disposed;throw; }
    }
    private static void valuesAllocate(New_OwnedMomentumGeneralRule rule,MomentumGeneralFaults? faults)
    {
        faults?.BeforeAllocation();rule.values=new int[14];faults?.Construction(0,rule);
    }
    internal int[]? BackingForTest=>values;
    internal int ExecutedClearSteps=>clearSteps;
    internal bool ConstructedForTest=>constructed;
    private void RequireLive()
    {
        if(disposed||!constructed||values is null)throw new ObjectDisposedException(nameof(New_OwnedMomentumGeneralRule));
    }
    private void Begin()
    {
        RequireLive();if(busy)throw new InvalidOperationException("NEW exclusive rule mutation required.");
        busy=true;completed=0;current=-1;statuses=0;origin=null;openedBytes=null;openedSha=null;failure=null;
        outcome=New_MomentumGeneralOutcome.InProgress;
    }
    public Recovered_MomentumGeneralView Recovered_BorrowView(){RequireLive();return new(this);}
    public int Recovered_ReadDword(int byteOffset)
    {
        RequireLive();if(byteOffset<0||byteOffset>=LogicalByteExtent||(byteOffset&3)!=0)throw new ArgumentOutOfRangeException(nameof(byteOffset));
        return values![byteOffset/4];
    }
    public int[] Recovered_CopyDwords(){RequireLive();return (int[])values!.Clone();}
    public Recovered_MomentumGeneralObservation Recovered_ObserveLastAttempt()=>
        new(outcome,completed,current,statuses,origin,openedBytes,openedSha,failure);
    public Recovered_MomentumGeneralObservation Recovered_ApplyGeneralAtA8d446(KIniFile ini)=>Apply(ini,null);
    public Recovered_MomentumGeneralObservation Recovered_ApplyGeneralAtA8d446(Recovered_IIniRead ini)=>Apply(ini,null);
    internal Recovered_MomentumGeneralObservation Apply(KIniFile ini,MomentumGeneralFaults? faults)=>Apply((Recovered_IIniRead)ini,faults);
    internal Recovered_MomentumGeneralObservation Apply(Recovered_IIniRead ini,MomentumGeneralFaults? faults)
    {
        ArgumentNullException.ThrowIfNull(ini);Begin();
        try { ExecuteQueries(ini,faults);return Recovered_ObserveLastAttempt(); }
        finally { busy=false; }
    }
    public Recovered_MomentumGeneralObservation New_ReadGeneralFromFileSource(Recovered_GsFileSource source)=>Read(source,null);
    internal Recovered_MomentumGeneralObservation Read(Recovered_GsFileSource source,MomentumGeneralFaults? faults)
    {
        ArgumentNullException.ThrowIfNull(source);Begin();Recovered_FileRead? read=null;
        try
        {
            try
            {
                if(!source.TryRead(OriginalPath,out read))
                {outcome=New_MomentumGeneralOutcome.UnobservedFixedPath;return Recovered_ObserveLastAttempt();}
            }
            catch(Recovered_KapkException error)
            {outcome=New_MomentumGeneralOutcome.NewSelectedDecodeRejected;failure=error.Message;return Recovered_ObserveLastAttempt();}
            faults?.CaptureReadBytes(read!.Bytes);
            origin=read!.Origin;openedBytes=read.Bytes.Length;
            openedSha=Convert.ToHexString(SHA256.HashData(read.Bytes)).ToLowerInvariant();
            KIniFile ini;
            try { ini=new KIniFile(read.Bytes); }
            catch(ArgumentException error)
            {outcome=New_MomentumGeneralOutcome.NewSelectedIniRejected;failure=error.Message;return Recovered_ObserveLastAttempt();}
            ExecuteQueries(ini,faults);return Recovered_ObserveLastAttempt();
        }
        catch(MomentumGeneralInjectedFailure){outcome=New_MomentumGeneralOutcome.NewInjectedTestFailure;throw;}
        catch{outcome=New_MomentumGeneralOutcome.NewManagedFailure;throw;}
        finally
        {
            if(read is not null)Array.Clear(read.Bytes);
            busy=false;
            // The local immutable KIniFile has no disposal API. Its private copies become GC-eligible;
            // no physical clearing of those shared-module internals or native INI Release is claimed.
        }
    }
    private void ExecuteQueries(Recovered_IIniRead ini,MomentumGeneralFaults? faults)
    {
        try
        {
            for(int i=0;i<8;i++)
            {
                current=i;faults?.BeforeQuery(i,this);int status;
                if(i<6)
                    status=ini.Recovered_GetIntegerPair("General"u8,MomentumGeneralFacts.Key(i),ref values![i],ref values![i+6]);
                else
                {
                    var result=ini.Recovered_GetInteger("General"u8,MomentumGeneralFacts.Key(i),0);
                    values![i+6]=result.Value;status=result.Status;
                }
                if(status==1)statuses|=(byte)(1<<i);
                completed++;faults?.AfterQuery(i,this);
            }
            current=-1;outcome=New_MomentumGeneralOutcome.GeneralStageCompleted;
        }
        catch(ArgumentException error)
        {outcome=New_MomentumGeneralOutcome.NewGetterDomainRejected;failure=error.Message;}
        catch(MomentumGeneralInjectedFailure){outcome=New_MomentumGeneralOutcome.NewInjectedTestFailure;throw;}
        catch{outcome=New_MomentumGeneralOutcome.NewManagedFailure;throw;}
    }
    private void ClearAndDrop()
    {
        if(values is not null){Array.Clear(values);values=null;}
        constructed=false;
    }
    public void Dispose()
    {
        if(disposed)return;
        if(busy)throw new InvalidOperationException("NEW exclusive rule disposal required.");
        ClearAndDrop();disposed=true;origin=null;openedBytes=null;openedSha=null;failure=null;
        outcome=New_MomentumGeneralOutcome.Disposed;
    }
}

internal static class MomentumGeneralFacts
{
    internal static ReadOnlySpan<byte> Key(int index)=>index switch
    {
        0=>"ChangeWhenKillPlayerTimes"u8,1=>"ChangeWhenKillNpcTimes"u8,
        2=>"ChangeWhenKillBossTimes"u8,3=>"ChangeWhenKilledByPlayerTimes"u8,
        4=>"ChangeWhenKilledByNpcTimes"u8,5=>"ChangeWhenKilledByBossTimes"u8,
        6=>"IncreaseOnlineCycSec"u8,7=>"DecreaseOfflineCycSec"u8,
        _=>throw new ArgumentOutOfRangeException(nameof(index))
    };
}

// Internal test seam: throws concrete NEW failures; never supplies source success or a host callback.
internal sealed class MomentumGeneralInjectedFailure : Exception { }
internal sealed class MomentumGeneralFaults
{
    internal bool FailAllocation;
    internal int FailConstructionStage=-1, FailBeforeQuery=-1, FailAfterQuery=-1;
    internal int Poison=unchecked((int)0xa5a5a5a5);
    internal int[]? RetainedBacking;
    internal byte[]? RetainedReadBytes;
    internal New_OwnedMomentumGeneralRule? RetainedRule;
    internal readonly List<int[]> ConstructorSnapshots=[];
    internal readonly List<int[]> QuerySnapshots=[];
    internal void BeforeAllocation(){if(FailAllocation)throw new MomentumGeneralInjectedFailure();}
    internal void Construction(int stage,New_OwnedMomentumGeneralRule rule)
    {
        RetainedRule=rule;RetainedBacking=rule.BackingForTest;
        if(stage==0)Array.Fill(RetainedBacking!,Poison);
        ConstructorSnapshots.Add((int[])RetainedBacking!.Clone());
        if(stage==FailConstructionStage)throw new MomentumGeneralInjectedFailure();
    }
    internal void BeforeQuery(int index,New_OwnedMomentumGeneralRule rule)
    {if(index==FailBeforeQuery)throw new MomentumGeneralInjectedFailure();}
    internal void AfterQuery(int index,New_OwnedMomentumGeneralRule rule)
    {QuerySnapshots.Add(rule.Recovered_CopyDwords());if(index==FailAfterQuery)throw new MomentumGeneralInjectedFailure();}
    internal void CaptureReadBytes(byte[] bytes)=>RetainedReadBytes=bytes;
}
