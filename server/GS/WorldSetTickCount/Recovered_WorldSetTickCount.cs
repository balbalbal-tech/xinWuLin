using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
namespace Jianxia2.Server.GS.WorldSetTickCount;

public readonly record struct Recovered_Timeval(long Seconds,long Microseconds);
// Mandatory complete initialized timeval. If the platform cannot supply it,
// throw; an ignored native return code is not permission to fabricate zero bytes.
public interface IExternal_TickGetTimeOfDay { Recovered_Timeval GetTimeOfDay44b548(); }
public static class Recovered_WorldSetTickCount
{
    public const ulong InstanceGot=0x1e8add0,OriginalInstance=0x21114a0;
    public static uint Read4f2fdc(IExternal_PlayerCallbackMemory memory,IExternal_TickGetTimeOfDay time)
    {
        ArgumentNullException.ThrowIfNull(memory);ArgumentNullException.ThrowIfNull(time);
        return Read4f2f26(memory,time,memory.Read64(InstanceGot)); // 4f2f19 getter
    }
    public static uint Read4f2f26(IExternal_PlayerCallbackMemory memory,IExternal_TickGetTimeOfDay time,ulong instance)
    {
        ArgumentNullException.ThrowIfNull(memory);ArgumentNullException.ThrowIfNull(time);
        var now=time.GetTimeOfDay44b548();long seconds=now.Seconds,micros=now.Microseconds;
        if(micros<unchecked((long)memory.Read64(checked(instance+8))))
        {micros=unchecked(micros+1_000_000);seconds=unchecked(seconds-1);}
        micros=unchecked(micros-(long)memory.Read64(checked(instance+8)));
        seconds=unchecked(seconds-(long)memory.Read64(instance));
        return unchecked((uint)seconds*1000u+(uint)(micros/1000)); // signed truncation, low DWORD
    }
}

// Explicit NEW managed ownership of the original 16-byte initialized instance.
// Its lifetime starts at construction, not each map/accepted frame. No Host auto-registration.
public sealed class Recovered_OwnedTickCount : IExternal_PlayerCallbackMemory
{
    private readonly Recovered_Timeval baseline;
    private readonly IExternal_TickGetTimeOfDay time;
    public Recovered_OwnedTickCount(IExternal_TickGetTimeOfDay time)
    {this.time=time??throw new ArgumentNullException(nameof(time));baseline=time.GetTimeOfDay44b548();} // 4ba3a8
    public uint ReadElapsed()=>Recovered_WorldSetTickCount.Read4f2fdc(this,time);
    public ulong Read64(ulong address)=>address switch
    {
        Recovered_WorldSetTickCount.InstanceGot=>Recovered_WorldSetTickCount.OriginalInstance,
        Recovered_WorldSetTickCount.OriginalInstance=>unchecked((ulong)baseline.Seconds),
        Recovered_WorldSetTickCount.OriginalInstance+8=>unchecked((ulong)baseline.Microseconds),
        _=>throw new InvalidOperationException("tick_count_unknown_address")
    };
    public uint Read32(ulong address)=>throw new NotSupportedException("CTickCount uses 64-bit timeval fields.");
    public void Write32(ulong address,uint value)=>throw new NotSupportedException("Owned baseline is initialized only by its constructor.");
}

// NEW platform adapter: wall-clock Unix seconds/microseconds, never GetTimestamp.
// Precision follows the supplied clock; this does not claim syscall error emulation.
public sealed class New_TimeProviderGetTimeOfDay(TimeProvider time) : IExternal_TickGetTimeOfDay
{
    private readonly TimeProvider time=time??throw new ArgumentNullException(nameof(time));
    public Recovered_Timeval GetTimeOfDay44b548()
    {
        var now=time.GetUtcNow();long seconds=now.ToUnixTimeSeconds();
        long micros=(now.UtcTicks-DateTimeOffset.UnixEpoch.UtcTicks-seconds*TimeSpan.TicksPerSecond)/10;
        return new(seconds,micros);
    }
}
