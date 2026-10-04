using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using Recovered.GS.Configuration;
using Jianxia2.Server.GS.VfsPackOpen;
[assembly: InternalsVisibleTo("GsFoundation.IniFileLoad.Tests")]
namespace Jianxia2.Server.GS.IniFileLoad;

public enum New_IniFileLoadStage { None,Open,AcquireIni,Clear,Length,Allocate,Read,ValidatePlain,Parse,IniRelease,FileRelease,Returned }
public enum New_IniReadCountObservation { NotCalled,Unobserved,Returned }
public readonly record struct New_IniFileLoadObservation(New_IniFileLoadStage LastBoundary,long? IniIdentity,long? IniGeneration,
    uint? Length,int? ReadCount,New_IniReadCountObservation CountObservation,bool ParseEntered,bool ParseCompleted,bool? LoadResult,bool WrapperReturned);
public sealed class New_IniFileLoadRefusal : Exception
{
    public string Boundary {get;}
    internal New_IniFileLoadRefusal(string boundary,string message):base(message){Boundary=boundary;}
}

/// <summary>Original normal mode/third-argument-zero file-load order over actual owned resources.
/// This object borrows its VFS and INI pool. It neither owns them nor implements the Player attempt gate.
/// Calls and the borrowed resources require exclusive use. Exception draining/aggregation is explicitly NEW.</summary>
public sealed class New_IniFileLoader
{
    readonly New_ClosedGsVfs files;
    readonly Recovered_KIniRecycle pool;
    New_IniFileLoadObservation observation;
    internal Action<New_IniFileLoadStage,Recovered_KIniLease?,Recovered_NormalFileLease?,IniResourceSlice?>? Fault;
    public New_IniFileLoader(New_ClosedGsVfs files,Recovered_KIniRecycle pool)
    {ArgumentNullException.ThrowIfNull(files);ArgumentNullException.ThrowIfNull(pool);this.files=files;this.pool=pool;}
    public New_IniFileLoadObservation Observe()=>observation;
    void At(New_IniFileLoadStage stage,Recovered_KIniLease? ini=null,Recovered_NormalFileLease? file=null,IniResourceSlice? raw=null)
    {observation=observation with{LastBoundary=stage};Fault?.Invoke(stage,ini,file,raw);}

    /// <summary>f56b28 normal third=0 path. Null means actual closed-namespace Missing or a normal
    /// count mismatch. Empty files return an actual parsed empty lease. NEW failures throw.</summary>
    public Recovered_KIniLease? Recovered_OpenAtF56b28(ReadOnlySpan<byte> path)
    {
        observation=default;
        Recovered_NormalFileLease? file=null;Recovered_KIniLease? ini=null;
        bool iniReleaseAttempted=false,fileReleaseAttempted=false;
        try
        {
            At(New_IniFileLoadStage.Open);file=files.Recovered_OpenAtF55a87(path);
            if(file is not null)
            {
                At(New_IniFileLoadStage.AcquireIni,null,file);ini=pool.Recovered_AcquireAtF59378();
                if(!LoadInto(ini,file))
                {
                    At(New_IniFileLoadStage.IniRelease,ini,file);iniReleaseAttempted=true;
                    ini.Dispose();ini=null; // f56ba4 follows only a normal Release return.
                }
                At(New_IniFileLoadStage.FileRelease,ini,file);fileReleaseAttempted=true;
                file.Dispose();file=null; // f56bc3 follows only a normal Release return.
            }
            At(New_IniFileLoadStage.Returned,ini);observation=observation with{WrapperReturned=true};return ini;
        }
        catch(Exception primary)
        {
            // No original exception/unwind equivalence is asserted. Keep operation, INI cleanup,
            // and file cleanup errors in that order, and never publish a lease after failed cleanup.
            Exception? iniError=null,fileError=null;
            if(ini is not null)
            {
                if(!iniReleaseAttempted)
                {try{ini.Dispose();}catch(Exception e){iniError=e;}}
                if(iniReleaseAttempted||iniError is not null)
                {try{ini.New_DrainUnpublishedLease(pool);}catch(Exception e){iniError=Combine(iniError,e);}}
            }
            if(file is not null)
            {
                if(!fileReleaseAttempted)
                {try{file.Dispose();}catch(Exception e){fileError=e;}}
                if(fileReleaseAttempted||fileError is not null)
                {try{files.New_DrainUnpublishedLease(file);}catch(Exception e){fileError=Combine(fileError,e);}}
            }
            if(iniError is null&&fileError is null)ExceptionDispatchInfo.Capture(primary).Throw();
            if(iniError is null)throw new AggregateException("NEW operation then file cleanup failures",primary,fileError!);
            if(fileError is null)throw new AggregateException("NEW operation then INI cleanup failures",primary,iniError);
            throw new AggregateException("NEW operation then INI then file cleanup failures",primary,iniError,fileError);
        }
    }
    static Exception Combine(Exception? earlier,Exception later)=>earlier is null?later:new AggregateException("NEW normal cleanup then emergency drain failures",earlier,later);

    /// <summary>f56db8 over the supplied live instances. Does not transfer ownership or release them.
    /// Their actual owners may differ from this wrapper's bound pool/VFS; both live leases are validated.
    /// A short read retains its physical prefix and the pre-existing parser cursor; no parse occurs.</summary>
    public bool Recovered_LoadIntoAtF56db8(Recovered_KIniLease ini,Recovered_NormalFileLease file)
    {observation=default;ArgumentNullException.ThrowIfNull(ini);ArgumentNullException.ThrowIfNull(file);return LoadInto(ini,file);}
    bool LoadInto(Recovered_KIniLease ini,Recovered_NormalFileLease file)
    {
        var state=ini.New_StateForFileLoad();file.Observe();
        observation=observation with{IniIdentity=state.Identity,IniGeneration=state.Generation};
        At(New_IniFileLoadStage.Clear,ini,file);state.Clear();
        At(New_IniFileLoadStage.Length,ini,file);uint length=file.Recovered_GetLength();observation=observation with{Length=length};
        // NEW bound excludes native DWORD overflow/large-allocation behavior, after Clear and Length.
        if(length>8*1024*1024)throw new New_IniFileLoadRefusal("f56e04 NEW length domain","NEW 8MiB bound; original DWORD length+4 overflow/allocation behavior is not modeled");
        At(New_IniFileLoadStage.Allocate,ini,file);var raw=state.Arena.Allocate(checked((int)length+4));
        At(New_IniFileLoadStage.Read,ini,file,raw);
        observation=observation with{CountObservation=New_IniReadCountObservation.Unobserved};
        int count=file.Recovered_Read(raw.Span[..(int)length],(int)length);
        observation=observation with{ReadCount=count,CountObservation=New_IniReadCountObservation.Returned};
        // On a throwing Read, physical writes survive, but no count receipt exists. Unknown bits
        // do not assert untouched bytes. A normal returned count proves precisely this prefix.
        raw.Block.Mark(32+raw.Offset,count);
        if(count!=(int)length){observation=observation with{LoadResult=false};return false;}
        At(New_IniFileLoadStage.ValidatePlain,ini,file,raw);
        Recovered_ByteContract.ValidateRaw(raw.Span[..(int)length]);
        At(New_IniFileLoadStage.Parse,ini,file,raw);observation=observation with{ParseEntered=true};
        state.ParseFilledSlice(raw,(int)length);
        observation=observation with{ParseCompleted=true,LoadResult=true};return true;
    }
}
