using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
namespace Jianxia2.Server.GS.WorldSetTime24;

// NEW persistent storage owner for the recovered write-only prefix. The caller
// owns serialization and the reached scheduling point; this is not a complete
// WorldSet/localtime/task/event service. There is no fabricated initial sample.
public sealed class New_CachedWorldSetTime24 : IExternal_PlayerCallbackMemory, IExternal_WorldSetTimeNull
{
    private const ulong Global = 0x100000000;
    private readonly Func<uint> readFrame;
    private readonly Func<long> readTimeNull;
    private uint? raw24;
    private bool sampling;
    public long? LastFullTimeSample { get; private set; }
    public New_CachedWorldSetTime24(Func<uint> readCurrentFrame, Func<long> sampleTimeNull)
    { readFrame=readCurrentFrame??throw new ArgumentNullException(nameof(readCurrentFrame));readTimeNull=sampleTimeNull??throw new ArgumentNullException(nameof(sampleTimeNull)); }
    public uint ReadCurrentRaw24()=>raw24??throw new InvalidOperationException("worldset_time24_not_yet_sampled");
    public long? SampleAtWorldSetPoint()
    {
        if(sampling)throw new InvalidOperationException("worldset_time24_reentrant_sample");
        sampling=true;
        try
        {
            long? full=Recovered_WorldSetTime24.SampleAt6e8251(this,this);
            if(full.HasValue)LastFullTimeSample=full.Value;
            return full;
        }
        finally{sampling=false;}
    }
    private void RequireSampling(){if(!sampling)throw new InvalidOperationException("worldset_time24_outside_sample");}
    uint IExternal_PlayerCallbackMemory.Read32(ulong address)
    {RequireSampling();if(address==Global+0x1c)return readFrame();throw new InvalidOperationException("worldset_time24_read32_scope");}
    ulong IExternal_PlayerCallbackMemory.Read64(ulong address)
    {RequireSampling();if(address==Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot)return Global;throw new InvalidOperationException("worldset_time24_read64_scope");}
    void IExternal_PlayerCallbackMemory.Write32(ulong address,uint value)
    {RequireSampling();if(address!=Global+0x24)throw new InvalidOperationException("worldset_time24_write_scope");raw24=value;}
    long IExternal_WorldSetTimeNull.CallTimeNull44b9d8(){RequireSampling();return readTimeNull();}
}
