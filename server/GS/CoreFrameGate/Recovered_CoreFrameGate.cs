using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
namespace Jianxia2.Server.GS.CoreFrameGate;

public readonly record struct Recovered_ForcedFrameLog(
    uint Elapsed, uint Frame, uint Baseline, uint Rate, uint Expression,
    uint Cpu, uint CpuDelta, uint ElapsedDelta)
{
    public int Level => 4;
    public ulong Format => 0x13ada08;
    public ulong Label => 0x13af5e0;
}
/// Mandatory synchronous external calls, never invented success/no-op fallbacks.
public interface IExternal_CoreFrameGateCalls
{
    long Clock44add8();
    void LogF6029c(Recovered_ForcedFrameLog arguments);
    uint ElapsedF6299e(ulong capturedTimer);
}
/// NEW split continuation value; does not perform accepted-frame increment or Core outflag write.
public readonly record struct Recovered_CoreGatePrefix(uint CapturedElapsed, int GateReturn);

/// Full348B gate67b2e5. No Host, scheduling loop, client lockstep, or packet output.
/// Raw DWORD arithmetic wraps; storage reads are fresh and callbacks synchronous.
/// Checked opaque address formation and constructor checks are NEW managed limits.
public sealed class Recovered_CoreFrameGate
{
    public const ulong GlobalGot = 0x1e8e4c8, RejectedCpu = 0x26aaaf0, RejectedElapsed = 0x26aaaf4;
    readonly IExternal_PlayerCallbackMemory memory;
    readonly IExternal_CoreFrameGateCalls calls;
    public Recovered_CoreFrameGate(IExternal_PlayerCallbackMemory memory, IExternal_CoreFrameGateCalls calls)
    {
        this.memory = memory ?? throw new ArgumentNullException(nameof(memory));
        this.calls = calls ?? throw new ArgumentNullException(nameof(calls));
    }
    uint ReadGlobal(uint offset) => memory.Read32(checked(memory.Read64(GlobalGot) + offset));
    uint Expression(uint elapsed)
    {
        uint frame = ReadGlobal(0x1c);
        uint baseline = ReadGlobal(0x20);
        uint rate = ReadGlobal(0x12ef08);
        return unchecked((frame - baseline) * 1000u - rate * elapsed);
    }
    public int Evaluate67b2e5(uint capturedElapsed)
    {
        if (unchecked((int)Expression(capturedElapsed)) <= 0) return 1;
        uint cpu = unchecked((uint)calls.Clock44add8());
        uint cpuDelta = unchecked(cpu - memory.Read32(RejectedCpu));
        uint elapsedDelta = unchecked(capturedElapsed - memory.Read32(RejectedElapsed));
        int result = 0;
        if (cpuDelta > 999999u && memory.Read32(RejectedCpu) != 0)
        {
            uint expression = Expression(capturedElapsed);
            uint rate = ReadGlobal(0x12ef08);
            uint baseline = ReadGlobal(0x20);
            uint frame = ReadGlobal(0x1c);
            calls.LogF6029c(new(capturedElapsed, frame, baseline, rate, expression, cpu, cpuDelta, elapsedDelta));
            result = 1;
        }
        memory.Write32(RejectedCpu, cpu);
        memory.Write32(RejectedElapsed, capturedElapsed);
        return result;
    }
    /// Finite core prefix67b456..67b476, then returns a NEW explicit continuation value.
    /// Mandatory elapsed provider owns original gettimeofday/timer semantics, not a monotonic substitute.
    public Recovered_CoreGatePrefix ReadTimerAndEvaluateAt67b456()
    {
        ulong timer = checked(memory.Read64(GlobalGot) + 0x12a9b8);
        uint elapsed = calls.ElapsedF6299e(timer);
        return new(elapsed, Evaluate67b2e5(elapsed));
    }
}
