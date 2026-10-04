using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Jianxia2.GS;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.MomentumGeneral;
using Recovered.GS.Configuration;
[assembly: InternalsVisibleTo("GsFoundation.MomentumSpecified.Tests")]
[assembly: InternalsVisibleTo("GsFoundation.IniClearRecycle.Tests")]
[assembly: InternalsVisibleTo("Recovered.GsPlayerMomentum")]
[assembly: InternalsVisibleTo("GsFoundation.PlayerMomentum.Tests")]
namespace Jianxia2.Server.GS.MomentumSpecified;

public sealed record New_MomentumSpecifiedLimits(int MaxRules=256,int MaxUniqueWorldIds=8192,
    int MaxMapWriteAttempts=262144,int MaxRangeLength=8192,int FailBeforeMapNodeRequest=0);
public enum New_MomentumSpecifiedStage
{
    Fresh,ReadFile,ApplyGeneral,CheckSection,ClearTemporary,PairQuery,FallbackFirst,FallbackSecond,
    ScalarQuery,AppendRule,ReadWorldId,ConvertWorldId,LookupWorldIndex,MapBindingReturned,StoreWorldIndex,NextSection,
    LoopEnded,Stopped,Disposed
}
public readonly record struct New_MomentumSpecifiedObservation(New_MomentumSpecifiedStage Stage,
    New_MomentumSpecifiedStage LastBoundaryStage,int SectionIndex,int QueryIndex,int Rules,int Capacity,
    int MappedWorldIds,int MapWriteAttempts,int MapWritesCompleted,int? LastWorldId,string? NewFailure,
    string? InputSha256,Recovered_FileOrigin? Origin)
{
    public bool NativeGlobalPublished=>false;
    public bool WholeNativeLoaderCompleted=>false;
}
public sealed class New_MomentumSpecifiedRuleView
{
    private readonly New_OwnedMomentumSpecified owner;private readonly int index;
    internal New_MomentumSpecifiedRuleView(New_OwnedMomentumSpecified owner,int index){this.owner=owner;this.index=index;}
    public int[] CopyDwords()=>owner.CopyRule(index);
    public int ReadDword(int byteOffset)=>owner.ReadRuleDword(index,byteOffset);
}

/// <summary>NEW private adapter to a previously approved actual managed RB registry.
/// This never labels its different caller-address metadata as recovered 4f3770 evidence.</summary>
internal sealed class MomentumSpecifiedWorldMap : IDisposable
{
    private Recovered_IdentityRegistry? registry;
    internal MomentumSpecifiedWorldMap(New_MomentumSpecifiedLimits limits)
    {
        registry=Recovered_IdentityRegistry.New_ForTemplateQuery8192(new(
            checked(limits.MaxUniqueWorldIds*40),checked(limits.MaxUniqueWorldIds*40),
            limits.MaxUniqueWorldIds,limits.FailBeforeMapNodeRequest));
    }
    internal int Count=>checked((int)registry!.ReadCurrentHeader().Count);
    internal Recovered_IdentityRegistry RegistryForTest=>registry!;
    internal bool TryFind(int worldId,out int index)
    {
        if(worldId<=0)throw new ArgumentOutOfRangeException(nameof(worldId));
        if(registry!.Recovered_LowerBoundAt4d65dc((uint)worldId) is Recovered_IdentityRegistry.Entry e&&e.CurrentPair.Key==(uint)worldId)
        {index=e.CurrentPair.MappedValue;return true;}index=0;return false;
    }
    internal Recovered_IdentityRegistry.Entry GetOrInsertZero(int worldId)
    {
        var result=registry!.Recovered_GetOrInsertAt4d4c58((uint)worldId);
        if(result.Entry is null)throw new MomentumSpecifiedRefusal(result.NewFailure??"NEW map node unavailable");
        return result.Entry;
    }
    internal void Store(Recovered_IdentityRegistry.Entry entry,int index)=>registry!.Recovered_StoreMappedValueAt4caaf3(entry,index);
    public void Dispose(){if(registry is not null){registry.Dispose();registry=null;}}
}

/// <summary>Actual flat owned vector, with source append specialization, not a native ABI vector.</summary>
internal sealed class MomentumSpecifiedVector : IDisposable
{
    private int[]? backing;
    internal int Count{get;private set;}
    internal int Capacity{get;private set;}
    internal int[]? BackingForTest=>backing;
    internal MomentumSpecifiedVector(){backing=null;Count=0;Capacity=0;}
    internal void Append(int[] rule,int maxRules,MomentumSpecifiedFaults? faults)
    {
        if(rule.Length!=14)throw new ArgumentException("NEW exact 56-byte rule required");
        if(Count>=maxRules)throw new MomentumSpecifiedRefusal("NEW rule budget exhausted");
        if(Count<Capacity)
        {
            // a942ec: seven actual QWORD copy effects, then source end advances.
            int offset=Count*14;
            try
            {
                for(int pair=0;pair<7;pair++){backing![offset+pair*2]=rule[pair*2];backing[offset+pair*2+1]=rule[pair*2+1];faults?.VectorPoint(1,pair,backing);}
                Count++;
            }
            catch{Array.Clear(backing!,offset,14);throw;} // NEW uncommitted-slot rollback; Count unchanged.
            return;
        }
        int next=checked(Count+Math.Max(Count,1));
        if(next>256)throw new MomentumSpecifiedRefusal("NEW vector capacity budget");
        faults?.VectorPoint(0,-1,null);
        int[] pending=new int[checked(next*14)];faults?.CapturePending(pending);
        try
        {
            for(int pair=0;pair<7;pair++){pending[Count*14+pair*2]=rule[pair*2];pending[Count*14+pair*2+1]=rule[pair*2+1];faults?.VectorPoint(2,pair,pending);}
            for(int i=0;i<Count;i++)for(int pair=0;pair<7;pair++)
            {pending[i*14+pair*2]=backing![i*14+pair*2];pending[i*14+pair*2+1]=backing[i*14+pair*2+1];faults?.VectorPoint(3,i*7+pair,pending);}
            // The append suffix range is empty in the complete source helper, so no data is copied.
            faults?.VectorPoint(4,-1,pending);
            if(backing is not null){faults?.CaptureOld(backing);Array.Clear(backing);}
            backing=pending;Count++;Capacity=next; // Nonallocating commit after release; no injected failing callback here.
        }
        catch{Array.Clear(pending);throw;}
    }
    internal int Read(int index,int byteOffset)
    {
        if(index<0||index>=Count||byteOffset<0||byteOffset>=56||(byteOffset&3)!=0)throw new ArgumentOutOfRangeException();
        return backing![index*14+byteOffset/4];
    }
    internal int[] Copy(int index)
    {if(index<0||index>=Count)throw new ArgumentOutOfRangeException(nameof(index));return backing!.AsSpan(index*14,14).ToArray();}
    public void Dispose(){if(backing is not null){Array.Clear(backing);backing=null;}Count=Capacity=0;}
}

/// <summary>Public fresh-load APIs keep their terminal-attempt behavior. The internal shared-global
/// profile reruns the whole helper on the same actual rules; no entry skips nonempty WorldID work.</summary>
public sealed class New_OwnedMomentumSpecified : IDisposable
{
    private New_OwnedMomentumGeneralRule? general;
    private MomentumSpecifiedVector? vector;
    private MomentumSpecifiedWorldMap? worlds;
    private int[]? temporary;
    private ushort temporaryKnown;
    private byte[]? worldBytes;
    private bool disposed;
    private New_MomentumSpecifiedLimits? sharedLimits;
    private bool sharedBusy;
    private New_MomentumSpecifiedStage stage,lastBoundary;
    private int section,query=-1,attempts,writes;
    private int? lastWorld;
    private string? failure,inputSha;
    private Recovered_FileOrigin? origin;
    private New_OwnedMomentumSpecified(New_MomentumSpecifiedLimits limits)
    {
        try{general=New_OwnedMomentumGeneralRule.Recovered_ConstructAtA940d0();vector=new();worlds=new(limits);}
        catch{vector?.Dispose();general?.Dispose();throw;}
    }
    // NEW scoped managed global ownership. This is the same real constructor, not imported readiness.
    internal static New_OwnedMomentumSpecified New_ConstructSharedRules(New_MomentumSpecifiedLimits limits)
    {Validate(limits);var owner=new New_OwnedMomentumSpecified(limits);owner.sharedLimits=limits;return owner;}
    internal void New_ApplySharedReader(Recovered_IIniRead ini,MomentumSpecifiedFaults? faults=null)
    {
        ArgumentNullException.ThrowIfNull(ini);Live();
        var limits=sharedLimits??throw new InvalidOperationException("Only the actual shared-profile factory enables this entry");
        if(sharedBusy)throw new InvalidOperationException("NEW exclusive shared rule use required");
        sharedBusy=true;section=-1;query=-1;attempts=writes=0;lastWorld=null;failure=null;origin=null;inputSha=null;
        // -1 is a NEW unobserved local-index diagnostic before source a8d631, not a native store.
        try{faults?.CaptureOwner(this);RunParsedReader(ini,limits,faults);}
        catch(Exception error){failure=error.Message;stage=New_MomentumSpecifiedStage.Stopped;throw;}
        finally
        {
            // NEW real lifetime end for per-call stack substitutes; shared General/vector/map survive.
            if(worldBytes is not null){Array.Clear(worldBytes);worldBytes=null;}
            if(temporary is not null){Array.Clear(temporary);temporary=null;temporaryKnown=0;}
            sharedBusy=false;
        }
    }
    private static void Validate(New_MomentumSpecifiedLimits limits)
    {
        ArgumentNullException.ThrowIfNull(limits);
        if(limits.MaxRules is <0 or >256||limits.MaxUniqueWorldIds is <0 or >8192||limits.MaxRangeLength is <1 or >8192
           ||limits.MaxMapWriteAttempts is <0 or >262144||limits.FailBeforeMapNodeRequest<0||limits.FailBeforeMapNodeRequest>limits.MaxUniqueWorldIds)
            throw new ArgumentOutOfRangeException(nameof(limits));
    }
    public static New_OwnedMomentumSpecified New_Load(Recovered_GsFileSource source,New_MomentumSpecifiedLimits? limits=null)
        =>Load(source,limits??new(),null);
    internal static New_OwnedMomentumSpecified Load(Recovered_GsFileSource source,New_MomentumSpecifiedLimits limits,MomentumSpecifiedFaults? faults)
    {
        ArgumentNullException.ThrowIfNull(source);Validate(limits);var owner=new New_OwnedMomentumSpecified(limits);
        faults?.CaptureOwner(owner);
        try{owner.Run(source,limits,faults);}
        catch(MomentumSpecifiedRefusal error){owner.failure=error.Message;owner.stage=New_MomentumSpecifiedStage.Stopped;}
        catch(MomentumSpecifiedInjectedFailure){owner.failure="NEW injected managed failure";owner.stage=New_MomentumSpecifiedStage.Stopped;}
        catch(OutOfMemoryException){owner.failure="NEW CLR allocation failure; retained actual owned prefix";owner.stage=New_MomentumSpecifiedStage.Stopped;}
        catch{owner.Dispose();throw;}
        return owner;
    }
    /// <summary>
    /// NEW composition of an already parsed, live resource-owned reader with the existing rule loop.
    /// Arguments and lease liveness are checked before ownership transfers. After that point this method
    /// always attempts the real lease Release, including rule-construction and loop failures.
    /// Returned owners hold independent rule/vector/map state; they never retain the reader.
    /// Release failure destroys any unpublished owner and wins over an in-flight loop exception,
    /// as with a CLR finally. The caller retains the lease/pool for terminal resource cleanup.
    /// This does not perform or claim native Open/Length/Read/FileRelease or the attempt flag.
    /// </summary>
    public static New_OwnedMomentumSpecified New_LoadParsedOwnedReaderAndRelease(Recovered_KIniLease lease,New_MomentumSpecifiedLimits? limits=null)
        =>LoadParsedOwnedReaderAndRelease(lease,limits??new(),null);
    internal static New_OwnedMomentumSpecified LoadParsedOwnedReaderAndRelease(Recovered_KIniLease lease,New_MomentumSpecifiedLimits limits,MomentumSpecifiedFaults? faults)
    {
        ArgumentNullException.ThrowIfNull(lease);Validate(limits);_ = lease.Observe();
        New_OwnedMomentumSpecified? owner=null; // Ownership transfers after the checks above.
        try
        {
            try
            {
                owner=new(limits);faults?.CaptureOwner(owner);
                owner.RunParsedReader(lease,limits,faults);
            }
            catch(MomentumSpecifiedRefusal error) when(owner is not null){owner.failure=error.Message;owner.stage=New_MomentumSpecifiedStage.Stopped;}
            catch(MomentumSpecifiedInjectedFailure) when(owner is not null){owner.failure="NEW injected managed failure";owner.stage=New_MomentumSpecifiedStage.Stopped;}
            catch(OutOfMemoryException) when(owner is not null){owner.failure="NEW CLR allocation failure; retained actual owned prefix";owner.stage=New_MomentumSpecifiedStage.Stopped;}
            catch{owner?.Dispose();throw;}
            return owner!;
        }
        finally
        {
            try{lease.Dispose();}
            catch{owner?.Dispose();throw;} // No result escapes a failed real Release.
        }
    }
    private void At(New_MomentumSpecifiedStage point,MomentumSpecifiedFaults? faults)
    {stage=point;lastBoundary=point;faults?.At(point,this);}
    private void Run(Recovered_GsFileSource source,New_MomentumSpecifiedLimits limits,MomentumSpecifiedFaults? faults)
    {
        Recovered_FileRead? input=null;
        try
        {
            At(New_MomentumSpecifiedStage.ReadFile,faults);
            try{if(!source.TryRead(New_OwnedMomentumGeneralRule.OriginalPath,out input))throw new MomentumSpecifiedRefusal("Unobserved fixed momentum path; not native open-null");}
            catch(Recovered_KapkException error){throw new MomentumSpecifiedRefusal("NEW selected decode refused: "+error.Message);}
            faults?.CaptureInput(input!.Bytes);origin=input!.Origin;
            inputSha=Convert.ToHexString(SHA256.HashData(input.Bytes)).ToLowerInvariant();
            KIniFile ini;
            try{ini=new(input.Bytes);}catch(ArgumentException error){throw new MomentumSpecifiedRefusal("NEW selected INI refused: "+error.Message);}
            RunParsedReader(ini,limits,faults);
        }
        finally{if(input is not null)Array.Clear(input.Bytes);}
    }
    private void RunParsedReader(Recovered_IIniRead ini,New_MomentumSpecifiedLimits limits,MomentumSpecifiedFaults? faults)
    {
        At(New_MomentumSpecifiedStage.ApplyGeneral,faults);
        var g=general!.Recovered_ApplyGeneralAtA8d446(ini);
        if(g.Outcome!=New_MomentumGeneralOutcome.GeneralStageCompleted)throw new MomentumSpecifiedRefusal("NEW General stopped: "+g.NewFailure);
        section=0; // a8d631: every actual helper call starts the section loop at zero after General.
        Span<byte> sectionName=stackalloc byte[64];
        while(true)
        {
            int length=MomentumSpecifiedNumbers.SectionName(section,sectionName);
            At(New_MomentumSpecifiedStage.CheckSection,faults);
            if(ini.Recovered_SectionExists(sectionName[..length])==0){stage=lastBoundary=New_MomentumSpecifiedStage.LoopEnded;return;}
            if(section>=limits.MaxRules)throw new MomentumSpecifiedRefusal("NEW Specified rule budget; present next section refused");
            temporary=new int[14];temporaryKnown=0;faults?.CaptureTemporary(temporary);
            for(int clear=0;clear<3;clear++)
            {Array.Clear(temporary,clear*6,clear==2?2:6);temporaryKnown|=(ushort)((clear==2?3:63)<<(clear*6));At(New_MomentumSpecifiedStage.ClearTemporary,faults);}
            for(query=0;query<8;query++)
            {
                if(query<6)
                {
                    At(New_MomentumSpecifiedStage.PairQuery,faults);int status;
                    try{status=ini.Recovered_GetIntegerPair(sectionName[..length],MomentumSpecifiedNumbers.Key(query),ref temporary[query],ref temporary[query+6]);}
                    catch(ArgumentException error){throw new MomentumSpecifiedRefusal("NEW Specified pair refused: "+error.Message);}
                    if(status==0)
                    {
                        temporary[query]=general.Recovered_ReadDword(query*4);At(New_MomentumSpecifiedStage.FallbackFirst,faults);
                        temporary[query+6]=general.Recovered_ReadDword((query+6)*4);At(New_MomentumSpecifiedStage.FallbackSecond,faults);
                    }
                }
                else
                {
                    At(New_MomentumSpecifiedStage.ScalarQuery,faults);
                    try{var scalar=ini.Recovered_GetInteger(sectionName[..length],MomentumSpecifiedNumbers.Key(query),general.Recovered_ReadDword((query+6)*4));temporary[query+6]=scalar.Value;}
                    catch(ArgumentException error){throw new MomentumSpecifiedRefusal("NEW Specified scalar refused: "+error.Message);}
                }
            }
            query=-1;At(New_MomentumSpecifiedStage.AppendRule,faults);vector!.Append(temporary,limits.MaxRules,faults);
            At(New_MomentumSpecifiedStage.ReadWorldId,faults);
            worldBytes=ini.Recovered_GetString(sectionName[..length],"WorldID"u8,[],512).Recovered_CopyBytes();faults?.CaptureWorld(worldBytes);
            ParseWorldIds(limits,faults);
            Array.Clear(worldBytes);worldBytes=null;Array.Clear(temporary);temporary=null;temporaryKnown=0;
            At(New_MomentumSpecifiedStage.NextSection,faults);section++;
        }
    }
    private void ParseWorldIds(New_MomentumSpecifiedLimits limits,MomentumSpecifiedFaults? faults)
    {
        int offset=0;ReadOnlySpan<byte> text=worldBytes;
        while(offset<text.Length)
        {
            while(offset<text.Length&&text[offset]==44)offset++;
            if(offset==text.Length)break;
            int start=offset;while(offset<text.Length&&text[offset]!=44)offset++;
            var token=text[start..offset];int hyphen=token.IndexOf((byte)45);
            At(New_MomentumSpecifiedStage.ConvertWorldId,faults);
            if(hyphen<0)
            {int id=MomentumSpecifiedNumbers.Atoi(token);if(id>0)Map(id,limits,faults);}
            else
            {
                int left=MomentumSpecifiedNumbers.Atoi(token[..Math.Min(hyphen,7)]);
                int right=MomentumSpecifiedNumbers.Atoi(token[(hyphen+1)..]);
                if(left<=0||right<left)continue;
                if(right==int.MaxValue)throw new MomentumSpecifiedRefusal("NEW inclusive range endpoint would enter native increment overflow domain");
                long count=(long)right-left+1;
                if(count>limits.MaxRangeLength)throw new MomentumSpecifiedRefusal("NEW inclusive range length budget");
                for(int id=left;id<=right;id++)Map(id,limits,faults);
            }
        }
    }
    private void Map(int id,New_MomentumSpecifiedLimits limits,MomentumSpecifiedFaults? faults)
    {
        lastWorld=id;
        if(attempts>=limits.MaxMapWriteAttempts)throw new MomentumSpecifiedRefusal("NEW map write-attempt budget");
        attempts++;At(New_MomentumSpecifiedStage.LookupWorldIndex,faults);
        var entry=worlds!.GetOrInsertZero(id);At(New_MomentumSpecifiedStage.MapBindingReturned,faults);
        worlds.Store(entry,vector!.Count-1);writes++;At(New_MomentumSpecifiedStage.StoreWorldIndex,faults);
    }
    private void Live(){if(disposed)throw new ObjectDisposedException(nameof(New_OwnedMomentumSpecified));}
    public New_MomentumSpecifiedObservation Observe()=>new(stage,lastBoundary,section,query,
        vector?.Count??0,vector?.Capacity??0,worlds?.Count??0,attempts,writes,lastWorld,failure,inputSha,origin);
    public Recovered_MomentumGeneralView BorrowGeneralView(){Live();return general!.Recovered_BorrowView();}
    public New_MomentumSpecifiedRuleView BorrowRule(int index){Live();_ = vector!.Read(index,0);return new(this,index);}
    public int[] CopyRule(int index){Live();return vector!.Copy(index);}
    public int ReadRuleDword(int index,int byteOffset){Live();return vector!.Read(index,byteOffset);}
    public bool TryGetWorldRuleIndex(int worldId,out int index){Live();return worlds!.TryFind(worldId,out index);}
    public int[]? CopyPendingRule()
    {Live();if(temporary is null)return null;if(temporaryKnown!=0x3fff)throw new InvalidOperationException("Current rule construction is partial; use knownness observations");return (int[])temporary.Clone();}
    public int? ObservePendingDword(int byteOffset)
    {
        Live();if(byteOffset<0||byteOffset>=56||(byteOffset&3)!=0)throw new ArgumentOutOfRangeException(nameof(byteOffset));
        int index=byteOffset/4;return temporary is null||(temporaryKnown&(1<<index))==0?null:temporary[index];
    }
    internal int[]? VectorBackingForTest=>vector?.BackingForTest;
    internal int[]? TemporaryForTest=>temporary;
    internal Recovered_IdentityRegistry? MapForTest=>worlds?.RegistryForTest;
    public void Dispose()
    {
        if(disposed)return;
        if(worldBytes is not null){Array.Clear(worldBytes);worldBytes=null;}
        if(temporary is not null){Array.Clear(temporary);temporary=null;temporaryKnown=0;}
        vector?.Dispose();vector=null;worlds?.Dispose();worlds=null;general?.Dispose();general=null;
        origin=null;inputSha=null;failure=null;disposed=true;stage=New_MomentumSpecifiedStage.Disposed;
    }
}

internal static class MomentumSpecifiedNumbers
{
    internal static ReadOnlySpan<byte> Key(int index)=>index switch
    {
        0=>"ChangeWhenKillPlayerTimes"u8,1=>"ChangeWhenKillNpcTimes"u8,2=>"ChangeWhenKillBossTimes"u8,
        3=>"ChangeWhenKilledByPlayerTimes"u8,4=>"ChangeWhenKilledByNpcTimes"u8,5=>"ChangeWhenKilledByBossTimes"u8,
        6=>"IncreaseOnlineCycSec"u8,7=>"DecreaseOfflineCycSec"u8,_=>throw new ArgumentOutOfRangeException(nameof(index))
    };
    internal static int SectionName(int index,Span<byte> output)
    {
        if(index<0||index>256||output.Length<64)throw new ArgumentOutOfRangeException(nameof(index));
        "Specified_"u8.CopyTo(output);int digits=index>=100?3:index>=10?2:1;int value=index;
        for(int i=digits-1;i>=0;i--){output[10+i]=(byte)(48+value%10);value/=10;}output[10+digits]=0;
        return 10+digits;
    }
    internal static int Atoi(ReadOnlySpan<byte> input)
    {
        foreach(byte value in input)if(value>=128)throw new MomentumSpecifiedRefusal("NEW WorldID non-ASCII conversion domain");
        int offset=0;while(offset<input.Length&&(input[offset]==32||input[offset] is >=9 and <=13))offset++;
        bool negative=false;if(offset<input.Length&&input[offset] is 43 or 45)negative=input[offset++]==45;
        ulong value2=0,limit=negative?2147483648UL:2147483647UL;
        while(offset<input.Length&&input[offset] is >=48 and <=57)
        {uint digit=(uint)(input[offset++]-48);if(value2>(limit-digit)/10)throw new MomentumSpecifiedRefusal("NEW WorldID signed32 conversion overflow");value2=value2*10+digit;}
        return negative?checked((int)-(long)value2):checked((int)value2);
    }
}
internal sealed class MomentumSpecifiedRefusal : Exception{internal MomentumSpecifiedRefusal(string text):base(text){} }
internal sealed class MomentumSpecifiedInjectedFailure : Exception{}
internal sealed class MomentumSpecifiedFaults
{
    internal New_MomentumSpecifiedStage? StopStage;
    internal int StopOccurrence=1,seen;
    internal bool ThrowUnexpectedAtStop;
    internal int VectorStopPhase=-1,VectorStopOrdinal=-1;
    internal int[]? PendingBacking,OldBacking,InitialTemporary,VectorSnapshot;
    internal byte[]? InputBytes,WorldBytes;
    internal New_OwnedMomentumSpecified? Owner;
    internal bool PoisonTemporary;
    internal void CaptureOwner(New_OwnedMomentumSpecified owner)=>Owner=owner;
    internal void CaptureInput(byte[] bytes)=>InputBytes=bytes;
    internal void CaptureWorld(byte[] bytes)=>WorldBytes=bytes;
    internal void CaptureTemporary(int[] data){InitialTemporary=data;if(PoisonTemporary)Array.Fill(data,unchecked((int)0xa5a5a5a5));}
    internal void CapturePending(int[] data)=>PendingBacking=data;
    internal void CaptureOld(int[] data)=>OldBacking=data;
    internal void At(New_MomentumSpecifiedStage stage,New_OwnedMomentumSpecified owner)
    {if(stage==StopStage&&++seen==StopOccurrence){if(ThrowUnexpectedAtStop)throw new InvalidOperationException("NEW unexpected loop test failure");throw new MomentumSpecifiedInjectedFailure();}}
    internal void VectorPoint(int phase,int ordinal,int[]? data)
    {if(phase==VectorStopPhase&&ordinal==VectorStopOrdinal){VectorSnapshot=data is null?null:(int[])data.Clone();throw new MomentumSpecifiedInjectedFailure();}}
}
