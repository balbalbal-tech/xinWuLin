using Jianxia2.Server.GS.PlayerLocalQueueConsumer;
using Jianxia2.Server.GS.PlayerPreCheckerBusinessLeaves;
using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.PlayerPreCheckerSegments;
using Jianxia2.Server.GS.PlayerTaskSetter;

namespace Jianxia2.Server.GS.PlayerScriptBridge;

/// Mandatory synchronous native frontiers, with captured pointer/raw register
/// arguments. No empty script, dictionary cache, logging no-op or Lua-status map.
public interface IExternal_PlayerScriptBridgeCalls
{
    ulong LookupF68302(ulong manager, uint firstHash);
    ulong LoadF68186(ulong manager, ulong originalPath);
    int ValidateVirtual20(ulong capturedTarget, ulong scriptObject);
    int Dispatch4b1dae(ulong globalFunctions, ulong player, uint secondHash,
        ulong originalFunction, int rawR8d, int rawR9d);
    void InvalidArgumentsF6029c(int level, ulong format, ulong pathArgument, ulong functionArgument);
    void DispatchZeroF6029c(int level, ulong format, uint secondHash, ulong originalPath, ulong originalFunction);
}

/// NEW caller-selected per-hash body-iteration limit. The source has no length
/// cap. The condition byte is observed before the budget check; a nonzero byte
/// at an exhausted budget throws before its second/body read. No prefix rollback.
public sealed class New_PlayerScriptHashBudgetExceededException(ulong budget)
    : InvalidOperationException($"NEW script hash body-iteration budget {budget} exhausted.");

/// Complete source-shaped bridge, lookup wrapper and live byte hash. Opaque
/// address overflow is a NEW checked-address failure. All source DWORD arithmetic
/// wraps, including the signed32 index used to form the next byte address.
public sealed class Recovered_PlayerScriptBridge
{
    public const ulong LuaScriptGot = 0x1e8d2a0;
    public const ulong LastScriptIdGot = 0x1e8de60;
    public const ulong NullLiteral = 0x135de3f;
    public const ulong InvalidArgumentsFormat = 0x135dfb0;
    public const ulong DispatchZeroFormat = 0x135dff8;
    private readonly New_PlayerSegmentMemory memory;
    private readonly IExternal_PlayerScriptBridgeCalls calls;
    private readonly ulong newHashBodyIterationBudget;
    public Recovered_PlayerScriptBridge(New_PlayerSegmentMemory memory,
        IExternal_PlayerScriptBridgeCalls calls, ulong newHashBodyIterationBudget)
    {
        this.memory = memory ?? throw new ArgumentNullException(nameof(memory));
        this.calls = calls ?? throw new ArgumentNullException(nameof(calls));
        this.newHashBodyIterationBudget = newHashBodyIterationBudget;
    }
    public int Execute4b1c86(ulong globalFunctions, ulong player, ulong path,
        ulong function, int rawR8d, int rawR9d)
    {
        if (player == 0 || path == 0 || memory.Read8(path) == 0 ||
            function == 0 || memory.Read8(function) == 0)
        {
            calls.InvalidArgumentsF6029c(3, InvalidArgumentsFormat,
                path == 0 ? NullLiteral : path, function == 0 ? NullLiteral : function);
            return 0;
        }
        ulong luaObject = memory.Read64(LuaScriptGot);
        _ = Lookup6f648c(luaObject, path); // normal zero does NOT gate dispatch
        uint secondHash = HashF5680b(path); // distinct pass after lookup effects
        int result = calls.Dispatch4b1dae(globalFunctions, player, secondHash, function, rawR8d, rawR9d);
        if (result == 0)
            calls.DispatchZeroF6029c(3, DispatchZeroFormat, secondHash, path, function);
        return result;
    }
    public ulong Lookup6f648c(ulong luaObject, ulong path)
    {
        if (path == 0 || memory.Read8(path) == 0) return 0;
        uint firstHash = HashF5680b(path);
        ulong manager = memory.Read64(luaObject);
        ulong scriptObject = calls.LookupF68302(manager, firstHash);
        if (scriptObject == 0)
        {
            ulong freshManager = memory.Read64(luaObject);
            scriptObject = calls.LoadF68186(freshManager, path);
            if (scriptObject == 0) return 0;
            ulong vtable = memory.Read64(scriptObject);
            ulong target = memory.Read64(checked(vtable + 0x20));
            if (calls.ValidateVirtual20(target, scriptObject) == 0) return 0;
        }
        ulong lastIdAddress = memory.Read64(LastScriptIdGot);
        memory.Write32(lastIdAddress, firstHash);
        return scriptObject;
    }
    public uint HashF5680b(ulong path)
    {
        uint index = 0, hash = 0;
        ulong bodies = 0;
        while (true)
        {
            int signedIndex = unchecked((int)index);
            ulong address = signedIndex >= 0
                ? checked(path + (ulong)signedIndex)
                : checked(path - (ulong)(-(long)signedIndex));
            if (memory.Read8(address) == 0) return hash ^ 0x12345678u;
            if (bodies == newHashBodyIterationBudget)
                throw new New_PlayerScriptHashBudgetExceededException(newHashBodyIterationBudget);
            bodies++;
            byte value = memory.Read8(address); // independent second observation
            if (value >= (byte)'A' && value <= (byte)'Z') value = unchecked((byte)(value + 32));
            if (value == (byte)'/') value = (byte)'\\';
            uint signedByte = unchecked((uint)(sbyte)value);
            uint sum = unchecked(hash + (index + 1u) * signedByte);
            if (sum >= 0x8000000bu) sum = unchecked(sum - 0x8000000bu);
            hash = unchecked(0u - 17u * sum);
            index = unchecked(index + 1u);
        }
    }
}

/// NEW adapter deliberately discards every normal bridge int, including zero.
/// Timer stamp stores remain controlled by the frozen timer's normal-return flow.
public sealed class New_PlayerScriptCallAdapter(Recovered_PlayerScriptBridge bridge) : IExternal_PlayerScriptCall
{
    private readonly Recovered_PlayerScriptBridge bridge = bridge ?? throw new ArgumentNullException(nameof(bridge));
    public void Call4b1c86(ulong globalFunctions, ulong player, ulong path,
        ulong function, int rawR8d, int rawR9d)
        => _ = bridge.Execute4b1c86(globalFunctions, player, path, function, rawR8d, rawR9d);
}

/// NEW thin binding reuses the genuine business/notification/segment chain and
/// exact same SegmentMemory. Remaining executor, text, date, mission, native
/// sender and lifecycle providers stay mandatory. No script resource executes.
public sealed class New_PlayerScriptBridgeComposition
{
    public New_PlayerBusinessMemory Memory { get; }
    public New_PlayerSegmentMemory SegmentMemory => Memory.SegmentMemory;
    public Recovered_PlayerScriptBridge Bridge { get; }
    public Recovered_PlayerPreCheckerSegments Segments { get; }
    public New_PlayerScriptBridgeComposition(New_PlayerBusinessMemory memory,
        IExternal_PlayerScriptBridgeCalls calls, ulong newHashBodyIterationBudget,
        IExternal_PlayerCounterTextCalls text, IExternal_PlayerSegmentDate date,
        IExternal_PlayerRemainingLifetime remainingLifetime, IExternal_PlayerTaskMissions missions,
        IExternal_PlayerTaskEvents events, IExternal_PlayerTaskDiagnostics diagnostics,
        IExternal_PlayerTaskNativeSender sender, IExternal_PlayerLocalQueueBoundaries queueBoundaries,
        New_PlayerQueueObjects objects, New_PlayerEventPayloads payloads, int newQueueIterationBudget)
    {
        Memory = memory ?? throw new ArgumentNullException(nameof(memory));
        Bridge = new(memory.SegmentMemory, calls, newHashBodyIterationBudget);
        var business = new New_PlayerPreCheckerBusinessComposition(memory, new New_PlayerScriptCallAdapter(Bridge),
            text, date, remainingLifetime, missions, events, diagnostics, sender,
            queueBoundaries, objects, payloads, newQueueIterationBudget);
        Segments = business.Segments;
    }
}
