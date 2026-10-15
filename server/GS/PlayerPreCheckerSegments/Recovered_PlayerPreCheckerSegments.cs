using Jianxia2.Server.GS.InplaceAttributeCallers;
using Jianxia2.Server.GS.PlayerCheckerTail;
using Jianxia2.Server.GS.PlayerLifetime;
using Jianxia2.Server.GS.PlayerLocalQueueConsumer;
using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.PlayerPreCheckerLeaves;
using Jianxia2.Server.GS.PlayerRuntimeStateLeaf;
using Jianxia2.Server.GS.PlayerTaskSetter;
using Jianxia2.Server.GS.PlayerTaskStateBinding;

namespace Jianxia2.Server.GS.PlayerPreCheckerSegments;

/// Mandatory shared external storage: exact-width, per-byte known, synchronous.
/// Reads do not invent zero, mutate checker state, retain a borrow or reenter.
/// All views must address the same bytes; synchronous business callbacks may write.
public interface IExternal_PlayerSegmentStorage : IRecovered_CheckerRawMemory
{
    void Write8(ulong address, byte value);
    void Write32(ulong address, uint value);
}

/// NEW borrowed facade: task/config owners are the exact finite live objects.
/// Other Player/global/NPC bytes come from one mandatory external storage object.
/// No copy, competing dictionary, observed-only cohort conversion or disposal.
public sealed class New_PlayerSegmentMemory : IRecovered_CheckerRawMemory,
    IRecovered_PlayerCheckerRawMemory, IExternal_PlayerCallbackMemory
{
    private readonly IExternal_PlayerSegmentStorage external;
    private readonly New_PlayerTaskSharedMemory shared;
    public Recovered_PlayerTaskStorage Task { get; }
    public Recovered_PlayerTaskConfiguration Configuration { get; }
    public New_PlayerSegmentMemory(Recovered_PlayerTaskStorage task,
        Recovered_PlayerTaskConfiguration configuration, IExternal_PlayerSegmentStorage external)
    {
        Task = task ?? throw new ArgumentNullException(nameof(task));
        Configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        this.external = external ?? throw new ArgumentNullException(nameof(external));
        if (external is New_PlayerSystemDate date)
        {
            date.RequireDisjoint(task.Address, Recovered_PlayerTaskStorage.RepresentedExtent);
            date.RequireDisjoint(configuration.Address, Recovered_PlayerTaskConfiguration.RepresentedExtent);
        }
        shared = new(task, configuration, new CallbackView(external));
    }
    private sealed class CallbackView(IExternal_PlayerSegmentStorage source) : IExternal_PlayerCallbackMemory
    {
        public uint Read32(ulong a) => source.Read32(a);
        public ulong Read64(ulong a) => source.Read64(a);
        public void Write32(ulong a, uint v) => source.Write32(a, v);
    }
    // Existing owned adapter exposes DWORD/QWORD, not arbitrary-width mutation.
    // Reject touching/crossing owned regions rather than falling through to a
    // second storage view. This finite width restriction is NEW, not native.
    private void RequireExternal(ulong address, int width)
    {
        ulong end = checked(address + (ulong)width);
        if ((address < checked(Task.Address + Recovered_PlayerTaskStorage.RepresentedExtent) && Task.Address < end) ||
            (address < checked(Configuration.Address + Recovered_PlayerTaskConfiguration.RepresentedExtent) && Configuration.Address < end))
            throw new InvalidOperationException("NEW unsupported byte/word access touches owned task/config storage.");
    }
    public byte Read8(ulong a) { RequireExternal(a, 1); return external.Read8(a); }
    public ushort Read16(ulong a) { RequireExternal(a, 2); return external.Read16(a); }
    public uint Read32(ulong a) => shared.Read32(a);
    public ulong Read64(ulong a) => shared.Read64(a);
    public void Write8(ulong a, byte v) { RequireExternal(a, 1); external.Write8(a, v); }
    public void Write32(ulong a, uint v) => shared.Write32(a, v);
}

/// Ten reached direct call sites remain mandatory synchronous external behavior.
/// Normal results of these five business functions are unused by the caller;
/// void does not mean no-op. Missing/failing implementations throw at the call.
public interface IExternal_PlayerSegmentCalls
{
    void Call64f77a(ulong sourceThis, int link, int subtype, int value);
    void Call64926e(ulong sourceThis, ulong player);
    void Call4e6e18(ulong player, long savedRegionTime);
    void Call4e6ea8(ulong player, long savedRegionTime);
    void Call4e6c82(ulong player);
}
/// Native date conversion remains three distinct calls. The format identity is
/// passed through without guessing its text. Buffer borrows are synchronous only.
public interface IExternal_PlayerSegmentDate
{
    ulong Localtime44b868(long savedRegionTime);
    int Snprintf44b588(Span<byte> buffer, int capacity, ulong format, int year, int month, int day);
    int Atoi44b298(ReadOnlySpan<byte> buffer);
}
/// Other Lifetime boundaries remain explicit. They cannot implement or bypass the
/// three recovered segments or the recovered ordinary save callback.
public interface IExternal_PlayerRemainingLifetime
{
    New_PlayerBoundaryResult SpecialExit(New_PlayerVisitContext context);
    New_PlayerBoundaryResult OfflineExit(New_PlayerVisitContext context);
    New_PlayerBoundaryResult OfflineLivePrelude(ulong player);
    uint ReadTargetFrameRate();
}

/// Three exact finite source intervals, with unchanged recovered dependencies.
/// Saved P/T/NPC come from the existing Lifetime context; fresh fields remain live.
/// No segment-local source exit exists. Exceptions preserve their committed prefix
/// and propagate; only a normal endpoint can produce ReachedEnd in the adapter.
/// Caller serializes visits and callbacks. Checked addresses/ownership checks and
/// explicit finite queue budget are NEW managed limits, not source behavior.
public sealed class Recovered_PlayerPreCheckerSegments : INew_PlayerBoundaries
{
    public const ulong GlobalFunctionGot = 0x1e8c9e8;
    public const ulong DateFormatAddress = 0x136351d;
    private readonly New_PlayerSegmentMemory memory;
    private readonly IExternal_PlayerSegmentCalls calls;
    private readonly IExternal_PlayerSegmentDate date;
    private readonly IExternal_PlayerRemainingLifetime remaining;
    private readonly Recovered_PlayerTaskSetter tasks;
    private readonly Recovered_PlayerPreCheckerLeaves leaves;
    private readonly Recovered_PlayerRuntimeStateLeaf runtime;
    private readonly Recovered_PlayerLocalQueueConsumer queue;
    private readonly Recovered_PlayerPreCheckerCallbacks saves;
    private readonly int queueBudget;
    public Recovered_PlayerPreCheckerSegments(New_PlayerSegmentMemory memory,
        IExternal_PlayerSegmentCalls calls, IExternal_PlayerSegmentDate date,
        IExternal_PlayerRemainingLifetime remaining,
        IExternal_PlayerTaskMissions missions, IExternal_PlayerTaskEvents events,
        IExternal_PlayerTaskDiagnostics diagnostics, IExternal_PlayerTaskNativeSender sender,
        IExternal_PlayerLocalQueueBoundaries queueBoundaries, New_PlayerQueueObjects objects,
        New_PlayerEventPayloads payloads, int newQueueIterationBudget)
    {
        this.memory = memory ?? throw new ArgumentNullException(nameof(memory));
        this.calls = calls ?? throw new ArgumentNullException(nameof(calls));
        this.date = date ?? throw new ArgumentNullException(nameof(date));
        this.remaining = remaining ?? throw new ArgumentNullException(nameof(remaining));
        if (newQueueIterationBudget < 0) throw new ArgumentOutOfRangeException(nameof(newQueueIterationBudget));
        queueBudget = newQueueIterationBudget;
        tasks = new(memory, memory.Configuration, missions, events, diagnostics, sender);
        leaves = new(memory, memory.Configuration, missions, events, diagnostics, sender);
        runtime = new(memory);
        queue = new(memory, queueBoundaries, objects, payloads);
        saves = new(memory, queueBoundaries, objects);
    }
    private static ulong At(ulong p, ulong offset) => checked(p + offset);
    private int Signed32(ulong a) => unchecked((int)memory.Read32(a));
    private ulong Global() => memory.Read64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot);
    private int Frame() => Signed32(At(Global(), 0x1c));
    private ulong Functions() => At(memory.Read64(GlobalFunctionGot), 0x2950);
    private bool Flag(ulong p, uint mask) => (memory.Read32(At(p, 0x8720c)) & mask) != 0;
    private ulong Task(ulong p) => At(p, 0x68f8);
    private ulong Player(New_PlayerVisitContext context, bool needsNpc)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (Task(context.Player) != memory.Task.Address)
            throw new InvalidOperationException("NEW context Player does not own this exact task storage.");
        if (needsNpc && !context.HasSavedNpcAt4dc274)
            throw new InvalidOperationException("NEW later segment requires the saved visit NPC.");
        return context.Player;
    }
    public void RunPrefix(New_PlayerVisitContext context)
    {
        ulong p = Player(context, false);
        long adjusted = unchecked(context.RegionTimeSeconds - 0xb6d0L);
        if (adjusted % 86400L != 0)
            memory.Write8(At(p, 0xbc), 1);
        else if (memory.Read8(At(p, 0xbc)) != 0 && Signed32(At(p, 0x2fc)) >= 0)
        {
            int link = Signed32(At(p, 0x2fc)); // second read BEFORE GF GOT
            ulong sourceThis = Functions();
            calls.Call64f77a(sourceThis, link, 0x22, 0);
            memory.Write8(At(p, 0xbc), 0);
            uint next = unchecked(memory.Read32(At(Global(), 0x172ce0)) + 1);
            memory.Write32(At(Global(), 0x172ce0), next); // distinct fresh destination
        }
        if (!Flag(p, 0x8000))
        {
            int value = tasks.GetSaveVal7e61e2(Task(p), 0x339);
            if (value != 0 && Frame() % 18 == 0)
            {
                value = unchecked(value - 1);
                _ = tasks.SetSaveVal7e6212(Task(p), 0x339, value, 1, 0);
            }
            if (value == 0) _ = tasks.SetSaveVal7e6212(Task(p), 0x33a, 0, 1, 0);
        }
    }
    public void RunWorkA(New_PlayerVisitContext context)
    {
        ulong p = Player(context, true);
        if (Frame() % 1080 == 0)
        {
            int raw = Signed32(At(Global(), 0x24)); // raw -> link -> GF
            int link = Signed32(At(p, 0x2fc));
            ulong sourceThis = Functions();
            calls.Call64f77a(sourceThis, link, 0x46, raw);
        }
        queue.Run4e72c0(p, queueBudget);
        ulong chat = leaves.GetChatController4ba3c7();
        leaves.IncrementConfiguredTask9e6a6a(chat, p);
        if (memory.Read8(At(p, 0x144)) != 0)
        {
            if (memory.Read32(At(p, 0xb0)) != 0) calls.Call4e6e18(p, context.RegionTimeSeconds);
            calls.Call4e6ea8(p, context.RegionTimeSeconds); // do not retest byte
        }
    }
    private int Upper4cddf6(ulong sourceThis, int level)
    {
        int basis = Signed32(At(sourceThis, 0x126f3c));
        int scale = Signed32(At(sourceThis, 0x126f40));
        return unchecked(basis + scale * level);
    }
    public void RunWorkB(New_PlayerVisitContext context)
    {
        ulong p = Player(context, true);
        ulong savedNpc = context.SavedNpcAt4dc274;
        if (memory.Read32(At(p, 0x6830)) == 1 && unchecked((short)memory.Read16(At(savedNpc, 0xd6))) > 54)
            calls.Call4e6c82(p);
        leaves.StoreElapsedRawCounter4e22ae(p);
        if (Frame() % 10800 == 0)
        {
            int oldLevel = unchecked((short)memory.Read16(At(savedNpc, 0xd6)));
            ulong sourceThis = At(Global(), 0x28);
            int upper = Upper4cddf6(sourceThis, oldLevel);
            int scalar = runtime.Scalar4e4864(p);
            int factor = unchecked((Signed32(At(p, 0x92a98)) + 1) * 100);
            int product = unchecked(scalar * factor);
            int increment = product / 100;
            int prior = Signed32(At(p, 0x92a90));
            memory.Write32(At(p, 0x92a90), unchecked((uint)(prior + increment)));
            int fresh = Signed32(At(p, 0x92a90));
            if (fresh > upper) memory.Write32(At(p, 0x92a90), unchecked((uint)upper));
        }
        if (!Flag(p, 0x8000))
        {
            int oldDate = tasks.GetSaveVal7e61e2(Task(p), 0xa26);
            ulong tm = date.Localtime44b868(context.RegionTimeSeconds);
            Span<byte> buffer = stackalloc byte[9];
            buffer.Clear(); // AFTER localtime, BEFORE tm fields
            int day = Signed32(At(tm, 0xc));
            int month = unchecked(Signed32(At(tm, 0x10)) + 1);
            int year = unchecked(Signed32(At(tm, 0x14)) + 1900);
            _ = date.Snprintf44b588(buffer, 9, DateFormatAddress, year, month, day);
            int currentDate = date.Atoi44b298(buffer);
            if (currentDate > oldDate)
            {
                _ = tasks.SetSaveVal7e6212(Task(p), 0xa26, currentDate, 1, 0);
                _ = tasks.SetSaveVal7e6212(Task(p), 0xa25, 0, 1, 0);
                calls.Call64926e(Functions(), p);
            }
        }
        if (Frame() % 90 == 0 && !Flag(p, 0x8000))
        {
            int value = unchecked(tasks.GetSaveVal7e61e2(Task(p), 0xa25) + 5);
            _ = tasks.SetSaveVal7e6212(Task(p), 0xa25, value, 1, 0);
            memory.Write32(At(p, 0x683c), unchecked((uint)value));
            calls.Call64926e(Functions(), p);
        }
    }
    public New_PlayerBoundaryResult Execute(New_PlayerSegment segment, New_PlayerVisitContext context)
    {
        switch (segment)
        {
            case New_PlayerSegment.Prefix4dc0c2To4dc257: RunPrefix(context); break;
            case New_PlayerSegment.Work4dc288To4dc353: RunWorkA(context); break;
            case New_PlayerSegment.Work4dc368To4dc640: RunWorkB(context); break;
            case New_PlayerSegment.Call51ec10At4dc79b:
                saves.Run51ec10(At(Player(context, true), 0x47120)); break;
            case New_PlayerSegment.SpecialExit4dc69fTo4dcea0: return remaining.SpecialExit(context);
            case New_PlayerSegment.OfflineExit4dc710To4dcea0: return remaining.OfflineExit(context);
            default: throw new ArgumentOutOfRangeException(nameof(segment));
        }
        return New_PlayerBoundaryResult.ReachedEnd;
    }
    public New_PlayerBoundaryResult ExecuteOfflineLivePrelude(ulong p) => remaining.OfflineLivePrelude(p);
    public ulong? ResolveNpc4bb42eFromGlobalPool(int index)
    {
        ulong pool = memory.Read64(At(Global(), 0x12a9e8));
        return runtime.PoolPointer4bb42e(pool, index);
    }
    public uint ReadGlobalFrame() => memory.Read32(At(Global(), 0x1c));
    public uint ReadTargetFrameRate() => remaining.ReadTargetFrameRate();
}
