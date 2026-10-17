using System.Diagnostics;
using Jianxia2.Server.GS.SourceFrameClock;
namespace Jianxia2.Server.GS.SourceLoop;

public interface IExternal_SourceLoopClock
{
    Recovered_Timeval ReadWallTime();
    uint ReadCpuClockLow32();
}

/// <summary>NEW platform observation bridge, not a libc ABI emulator. Linux .NET
/// reads procfs CPU jiffies; Windows uses GetProcessTimes. Resolution can differ
/// from original clock(), even though the resulting microsecond unit matches.</summary>
public sealed class New_DotNetSourceClock : IExternal_SourceLoopClock, IDisposable
{
    private readonly TimeProvider time;
    private readonly Func<TimeSpan> cpu;
    private readonly Process? ownedProcess;
    private bool disposed;
    public New_DotNetSourceClock(TimeProvider? time=null)
    {
        this.time=time??TimeProvider.System;
        ownedProcess=Process.GetCurrentProcess();
        cpu=()=>ownedProcess.TotalProcessorTime;
    }
    public New_DotNetSourceClock(TimeProvider time,Func<TimeSpan> readProcessCpu)
    {
        ArgumentNullException.ThrowIfNull(time);ArgumentNullException.ThrowIfNull(readProcessCpu);
        this.time=time;cpu=readProcessCpu;
    }
    public Recovered_Timeval ReadWallTime()
    {
        ObjectDisposedException.ThrowIf(disposed,this);
        var sample=time.GetUtcNow(); // One UTC sample; no Stopwatch or timestamp clock.
        return new(sample.ToUnixTimeSeconds(),sample.UtcDateTime.Ticks%TimeSpan.TicksPerSecond/TimeSpan.TicksPerMicrosecond);
    }
    public uint ReadCpuClockLow32()
    {
        ObjectDisposedException.ThrowIf(disposed,this);
        long ticks=cpu().Ticks;
        if(ticks<0)throw new InvalidOperationException("NEW CPU observation cannot be negative");
        return unchecked((uint)(ticks/TimeSpan.TicksPerMicrosecond));
    }
    public void Dispose(){if(disposed)return;disposed=true;ownedProcess?.Dispose();}
}
