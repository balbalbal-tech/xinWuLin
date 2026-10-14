using Jianxia2.Server.GS.PlayerCallbackBinding;
using Jianxia2.Server.GS.PlayerLocalQueueConsumer;
using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.PlayerPreCheckerNotifications;
using Jianxia2.Server.GS.PlayerPreCheckerSegments;
using Jianxia2.Server.GS.PlayerTaskSetter;
using Jianxia2.Server.GS.PlayerTaskStateBinding;

namespace Jianxia2.Server.GS.PlayerPreCheckerBusinessLeaves;

/// Mandatory synchronous reached call with exact source ABI positions. The
/// wrapper ignores all normal return values; void does not provide a no-op body.
/// Literal addresses identify pinned source strings, not available Lua scripts.
public interface IExternal_PlayerScriptCall
{
    void Call4b1c86(ulong globalFunctions, ulong player, ulong scriptLiteral,
        ulong functionLiteral, int rawR8d, int rawR9d);
}
/// Runtime string contents and downstream text behavior are unavailable unless
/// explicitly supplied. strlen returns full size_t; only the later ECX truncates.
public interface IExternal_PlayerCounterTextCalls
{
    ulong Strlen44b3d8(ulong stringAddress);
    void Call703d6c(int rawPlayerIndex, ulong rsiString, ulong rdxString, uint rawEcxLength);
}

/// Three complete source wrappers, not recovered scripts/text delivery. Uses the
/// existing Write64 memory interface and no private Player storage. Missing reads,
/// writes and calls throw at the reached operation. Committed prefixes remain;
/// no rollback, retry, success gating, clock sampling or catch-up loop.
/// NEW checked opaque addresses; raw32/full64 arithmetic intentionally wraps.
public sealed class Recovered_PlayerPreCheckerBusinessLeaves
{
    public const ulong GlobalFunctionGot = 0x1e8c9e8;
    public const ulong StringTableGot = 0x1e8d1c0;
    public const ulong StandinScriptLiteral = 0x1363cad;
    public const ulong UpdateTimeLiteral = 0x1363ca2;
    public const ulong MateScriptLiteral = 0x1363c7c;
    public const ulong UpdateLoveLiteral = 0x1363ccb;
    private readonly IExternal_PlayerBindingMemory memory;
    private readonly IExternal_PlayerScriptCall script;
    private readonly IExternal_PlayerCounterTextCalls text;
    public Recovered_PlayerPreCheckerBusinessLeaves(IExternal_PlayerBindingMemory memory,
        IExternal_PlayerScriptCall script, IExternal_PlayerCounterTextCalls text)
    {
        this.memory = memory ?? throw new ArgumentNullException(nameof(memory));
        this.script = script ?? throw new ArgumentNullException(nameof(script));
        this.text = text ?? throw new ArgumentNullException(nameof(text));
    }
    private static ulong At(ulong p, ulong offset) => checked(p + offset);
    public void Timer4e6e18(ulong player, long savedRegionTime)
        => Timer(player, savedRegionTime, 0xa0, 4, StandinScriptLiteral, UpdateTimeLiteral, 5);
    public void Timer4e6ea8(ulong player, long savedRegionTime)
        => Timer(player, savedRegionTime, 0xa8, 59, MateScriptLiteral, UpdateLoveLiteral, 60);
    private void Timer(ulong player, long time, ulong offset, long threshold,
        ulong scriptLiteral, ulong functionLiteral, int rawR8d)
    {
        if (memory.Read64(At(player, offset)) == 0)
        {
            memory.Write64(At(player, offset), unchecked((ulong)time));
            return;
        }
        long elapsed = unchecked(time - (long)memory.Read64(At(player, offset)));
        if (elapsed <= threshold) return;
        ulong functions = memory.Read64(GlobalFunctionGot); // object, NOT +2950
        script.Call4b1c86(functions, player, scriptLiteral, functionLiteral, rawR8d, 0);
        memory.Write64(At(player, offset), unchecked((ulong)time)); // only after normal return
    }
    public void Counter4e6c82(ulong player)
    {
        ulong global = memory.Read64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot);
        int frame = unchecked((int)memory.Read32(At(global, 0x1c)));
        if (frame % 18 != 0) return;
        uint next = unchecked(memory.Read32(At(player, 0x3a0)) - 1);
        memory.Write32(At(player, 0x3a0), next);
        if (memory.Read32(At(player, 0x3a0)) == 0)
        {
            memory.Write32(At(player, 0x2fc), uint.MaxValue);
            return;
        }
        if (memory.Read32(At(player, 0x3a0)) != 600) return;
        ulong measuredString = At(memory.Read64(StringTableGot), 0x14100);
        uint length = unchecked((uint)text.Strlen44b3d8(measuredString));
        ulong rdxString = At(memory.Read64(StringTableGot), 0x14100);
        ulong rsiString = At(memory.Read64(StringTableGot), 0x2b500);
        int index = unchecked((int)memory.Read32(At(player, 0x0c)));
        text.Call703d6c(index, rsiString, rdxString, length);
    }
}

/// NEW thin Write64 binding over the existing finite shared-memory facade. One
/// external object must implement BOTH existing interfaces, with all widths
/// aliasing the same per-byte-known storage. No copy or separate timer dictionary.
/// Task/config DWORD/QWORD reads and DWORD writes keep their original owner path.
/// Write64 is limited to external regions: touching/crossing owned task/config is
/// rejected before delegation, rather than splitting a native QWORD into stores.
public sealed class New_PlayerBusinessMemory : IExternal_PlayerBindingMemory
{
    private readonly IExternal_PlayerBindingMemory externalWrite64;
    public New_PlayerSegmentMemory SegmentMemory { get; }
    public New_PlayerBusinessMemory(Recovered_PlayerTaskStorage task,
        Recovered_PlayerTaskConfiguration configuration, IExternal_PlayerSegmentStorage external)
    {
        ArgumentNullException.ThrowIfNull(external);
        externalWrite64 = external as IExternal_PlayerBindingMemory
            ?? throw new ArgumentException("NEW same external storage object must implement existing Write64 binding.", nameof(external));
        SegmentMemory = new(task, configuration, external);
    }
    public uint Read32(ulong a) => SegmentMemory.Read32(a);
    public ulong Read64(ulong a) => SegmentMemory.Read64(a);
    public void Write32(ulong a, uint value) => SegmentMemory.Write32(a, value);
    public void Write64(ulong a, ulong value)
    {
        ulong end = checked(a + 8);
        var task = SegmentMemory.Task;
        var configuration = SegmentMemory.Configuration;
        if ((a < checked(task.Address + Recovered_PlayerTaskStorage.RepresentedExtent) && task.Address < end) ||
            (a < checked(configuration.Address + Recovered_PlayerTaskConfiguration.RepresentedExtent) && configuration.Address < end))
            throw new InvalidOperationException("NEW Write64 touches owned task/config region.");
        externalWrite64.Write64(a, value);
    }
}

/// NEW composition: all three business leaves and the frozen notification/segment
/// chain share the exact same underlying external storage and task/config owners.
/// Downstream script/strlen/text, date, native sender and lifecycle remain mandatory.
public sealed class New_PlayerPreCheckerBusinessComposition
{
    public New_PlayerBusinessMemory Memory { get; }
    public New_PlayerSegmentMemory SegmentMemory => Memory.SegmentMemory;
    public Recovered_PlayerPreCheckerSegments Segments { get; }
    public New_PlayerPreCheckerBusinessComposition(New_PlayerBusinessMemory memory,
        IExternal_PlayerScriptCall script, IExternal_PlayerCounterTextCalls text,
        IExternal_PlayerSegmentDate date, IExternal_PlayerRemainingLifetime remainingLifetime,
        IExternal_PlayerTaskMissions missions, IExternal_PlayerTaskEvents events,
        IExternal_PlayerTaskDiagnostics diagnostics, IExternal_PlayerTaskNativeSender sender,
        IExternal_PlayerLocalQueueBoundaries queueBoundaries, New_PlayerQueueObjects objects,
        New_PlayerEventPayloads payloads, int newQueueIterationBudget)
    {
        Memory = memory ?? throw new ArgumentNullException(nameof(memory));
        var leaves = new Recovered_PlayerPreCheckerBusinessLeaves(memory, script, text);
        var notifications = new New_PlayerPreCheckerNotificationComposition(memory.SegmentMemory,
            new BoundCalls(leaves), date, remainingLifetime, missions, events, diagnostics,
            sender, queueBoundaries, objects, payloads, newQueueIterationBudget);
        Segments = notifications.Segments;
    }
    private sealed class BoundCalls(Recovered_PlayerPreCheckerBusinessLeaves leaves) : IExternal_PlayerRemainingSegmentCalls
    {
        public void Call4e6e18(ulong player, long savedRegionTime) => leaves.Timer4e6e18(player, savedRegionTime);
        public void Call4e6ea8(ulong player, long savedRegionTime) => leaves.Timer4e6ea8(player, savedRegionTime);
        public void Call4e6c82(ulong player) => leaves.Counter4e6c82(player);
    }
}
