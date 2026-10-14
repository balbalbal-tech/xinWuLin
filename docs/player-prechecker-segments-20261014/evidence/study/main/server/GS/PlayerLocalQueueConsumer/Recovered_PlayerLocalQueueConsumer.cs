using Jianxia2.Server.GS.IntrusiveLists;
using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;

namespace Jianxia2.Server.GS.PlayerLocalQueueConsumer;

/// <summary>Mandatory synchronous reached boundaries. Missing implementations throw;
/// zero from pool lookups means a real source null, never an unavailable provider.
/// PrepareRemovePlayer4cbb50 remains a whole-function boundary: its unresolved
/// 4ccfcc/4e3538 behavior is not a complete disconnect or database flush.</summary>
public interface IExternal_PlayerLocalQueueBoundaries : IExternal_PlayerCallbackBoundaries
{
    // NEW memory-to-object access boundary. Every call must return exactly the list
    // mapped at this address in New_PlayerQueueObjects; replacement is rejected.
    // A failure here is a binding failure, not a claim that valid managed First throws.
    Recovered_DualSentinelList ResolveLocalQueue5f70(ulong listAddress);
    int PrepareRemovePlayer4cbb50(ulong sourceThis, int playerIndex);
    void SetNpcFlag5a9398(ulong savedNpc, uint mask, int enabled);
    void SetPlayerFlag4dcea8(ulong originalPlayer, uint mask, int enabled);
    void ApplyPlayer4e3538(ulong originalPlayer, int value);
    void LogDataEventTimeoutF6029c(int level, ulong format, ulong exchangingText,
        ulong quittingText, int diagnosticTag);
}

/// <summary>NEW stable injective node-to-source-address association. It supplements,
/// never replaces, the existing queue object mapping. The association is immutable,
/// but the DWORD payload at address+24 is read live at every source read site.</summary>
public sealed class New_PlayerEventPayloads
{
    private readonly Dictionary<Recovered_KNode, ulong> addresses = new(ReferenceEqualityComparer.Instance);
    private readonly New_PlayerQueueObjects objects;

    public New_PlayerEventPayloads(New_PlayerQueueObjects objects,
        IEnumerable<KeyValuePair<ulong, Recovered_KNode>> nodes)
    {
        this.objects = objects ?? throw new ArgumentNullException(nameof(objects));
        ArgumentNullException.ThrowIfNull(nodes);
        foreach (var pair in nodes)
        {
            if (pair.Key == 0 || pair.Value is null || pair.Value.ManagedIsSentinel ||
                pair.Key > ulong.MaxValue - 0x24 || !ReferenceEquals(objects.Node(pair.Key), pair.Value) ||
                !addresses.TryAdd(pair.Value, pair.Key))
                throw new ArgumentException("NEW payload mapping requires stable unique mapped non-sentinel identities.");
        }
    }

    internal void RequireSameObjects(New_PlayerQueueObjects expected)
    {
        if (!ReferenceEquals(objects, expected))
            throw new ArgumentException("NEW payload and queue mappings must share one identity domain.");
    }

    public ulong Address(Recovered_KNode node) => addresses.TryGetValue(node, out var address)
        ? address : throw new InvalidOperationException("NEW unavailable event payload mapping.");
}

/// <summary>NEW finite rejection. Native unknown stable tags repeat indefinitely.
/// The captured node is not consumed, and no completion timestamp is written.</summary>
public sealed class New_UnsupportedPlayerEventException : NotSupportedException
{
    public int EventTag { get; }
    public ulong NodeAddress { get; }
    public New_UnsupportedPlayerEventException(int tag, ulong nodeAddress)
        : base($"NEW unsupported local Player event tag {tag}; native stable unknown-tag loop has no finite exit.")
    { EventTag = tag; NodeAddress = nodeAddress; }
}

/// <summary>NEW caller-selected safety budget, not a native cadence or queue limit.
/// Completed iterations remain committed; the next captured node is not consumed.</summary>
public sealed class New_PlayerEventIterationBudgetException : InvalidOperationException
{
    public int IterationBudget { get; }
    public int CompletedIterations { get; }
    public New_PlayerEventIterationBudgetException(int budget, int completed)
        : base($"NEW local Player event iteration budget {budget} reached after {completed} completed iterations.")
    { IterationBudget = budget; CompletedIterations = completed; }
}

/// <summary>Isolated 4e72c0 and thin 4cd056/4cd0e0 wrappers. Caller-serialized;
/// synchronous callbacks may mutate list membership or source storage, but must not
/// reenter this consumer or replace identity mappings. No rollback on exceptions.
/// Checked opaque address arithmetic and binding checks are NEW managed limits.
/// No Host/HP85, database completion, real quit, or mobile packet mapping.</summary>
public sealed class Recovered_PlayerLocalQueueConsumer
{
    public const ulong GlobalVariableGot = Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot;
    private readonly IExternal_PlayerCallbackMemory memory;
    private readonly IExternal_PlayerLocalQueueBoundaries boundaries;
    private readonly New_PlayerQueueObjects objects;
    private readonly New_PlayerEventPayloads payloads;
    private readonly Recovered_PlayerPreCheckerCallbacks saveCallbacks;

    public Recovered_PlayerLocalQueueConsumer(IExternal_PlayerCallbackMemory memory,
        IExternal_PlayerLocalQueueBoundaries boundaries, New_PlayerQueueObjects objects,
        New_PlayerEventPayloads payloads)
    {
        this.memory = memory ?? throw new ArgumentNullException(nameof(memory));
        this.boundaries = boundaries ?? throw new ArgumentNullException(nameof(boundaries));
        this.objects = objects ?? throw new ArgumentNullException(nameof(objects));
        this.payloads = payloads ?? throw new ArgumentNullException(nameof(payloads));
        payloads.RequireSameObjects(objects);
        saveCallbacks = new Recovered_PlayerPreCheckerCallbacks(memory, boundaries, objects);
    }

    private ulong Global() => memory.Read64(GlobalVariableGot);
    private uint RawGlobal24() => memory.Read32(checked(Global() + 0x24));
    private bool Flag4d49b8(ulong player, uint mask) =>
        (memory.Read32(checked(player + 0x8720c)) & mask) != 0;
    private int PlayerIndex(ulong player) => unchecked((int)memory.Read32(checked(player + 0x0c)));
    private int Tag(Recovered_KNode node) => unchecked((int)memory.Read32(checked(payloads.Address(node) + 0x24)));
    private Recovered_KNode? First(ulong player)
    {
        ulong address = checked(player + 0x5f70);
        var list = boundaries.ResolveLocalQueue5f70(address);
        if (!ReferenceEquals(list, objects.List(address)))
            throw new InvalidOperationException("NEW local queue binding changed persistent list identity.");
        return list.Recovered_FirstAt4f23a8();
    }

    // These source wrappers save but never use the original this argument. They
    // independently resolve the PLAYER pool, not an NPC or the dequeued node.
    public int AttemptQueue4cd056(ulong unusedThis, int playerIndex) =>
        AttemptDistinctQueue(playerIndex, 0x130ac0);
    public int AttemptQueue4cd0e0(ulong unusedThis, int playerIndex) =>
        AttemptDistinctQueue(playerIndex, 0x130af0);

    private int AttemptDistinctQueue(int playerIndex, ulong queueOffset)
    {
        ulong pool = memory.Read64(checked(Global() + 0x12a9e0));
        ulong resolvedPlayer = boundaries.ResolvePlayer4d4f3c(pool, playerIndex);
        if (resolvedPlayer == 0) return 0;
        var resolvedNode = objects.Node(checked(resolvedPlayer + 0x5fa0));
        if (resolvedNode.Recovered_BothLinksAt4d47dc() != 0) return 0;
        objects.List(checked(Global() + queueOffset)).Recovered_AppendAt4d4810(resolvedNode);
        return 1;
    }

    public void Run4e72c0(ulong player, int newIterationBudget)
    {
        // NEW input validation only; no implicit source timeout or default limit.
        if (newIterationBudget < 0) throw new ArgumentOutOfRangeException(nameof(newIterationBudget));
        Recovered_KNode? node = First(player); // 4e72dc BEFORE flags, even when empty.
        if (Flag4d49b8(player, 0x10) || Flag4d49b8(player, 0x40))
        {
            uint now = RawGlobal24();
            uint prior = memory.Read32(checked(player + 0x5fc8));
            if (unchecked((int)(now - prior)) <= 29) return; // signed low32, entry only.
            if (node is not null)
            {
                int diagnosticTag = Tag(node);
                bool quitting = Flag4d49b8(player, 0x40); // source evaluation order.
                bool exchanging = Flag4d49b8(player, 0x10);
                boundaries.LogDataEventTimeoutF6029c(4, 0x1363d28,
                    exchanging ? 0x1363d1cUL : 0x1363d20UL,
                    quitting ? 0x1363d1cUL : 0x1363d20UL, diagnosticTag);
            }
        }

        int completed = 0;
        while (node is not null)
        {
            if (completed == newIterationBudget)
                throw new New_PlayerEventIterationBudgetException(newIterationBudget, completed);
            int tag = Tag(node); // Fresh dispatch read even after diagnostic callbacks.
            switch (tag)
            {
                case 0:
                    node.Recovered_UnlinkAt4f2344(); // 4e7525
                    int removeIndex = PlayerIndex(player);
                    _ = boundaries.PrepareRemovePlayer4cbb50(checked(Global() + 0x28), removeIndex);
                    break; // normal return ignored, not a completed real quit.
                case 2:
                    node.Recovered_UnlinkAt4f2344(); // 4e73ff
                    int saveIndex = PlayerIndex(player);
                    _ = saveCallbacks.AttemptSaveQueue4cd16a(checked(Global() + 0x28), saveIndex);
                    break; // normal return ignored, not persistence completion.
                case 1:
                case 3:
                    node.Recovered_UnlinkAt4f2344(); // 4e7453 / 4e7579
                    int npcIndex = unchecked((int)memory.Read32(checked(player + 0x178)));
                    ulong npcPool = memory.Read64(checked(Global() + 0x12a9e8));
                    ulong savedNpc = boundaries.ResolveNpc4bb42e(npcPool, npcIndex);
                    if (savedNpc != 0)
                    {
                        int queueIndex = PlayerIndex(player);
                        ulong sourceThis = checked(Global() + 0x28);
                        int queued = tag == 1
                            ? AttemptQueue4cd056(sourceThis, queueIndex)
                            : AttemptQueue4cd0e0(sourceThis, queueIndex);
                        if (queued != 0)
                        {
                            boundaries.SetNpcFlag5a9398(savedNpc, 0x200, 1);
                            boundaries.SetPlayerFlag4dcea8(player, 0x10, 1);
                            boundaries.ApplyPlayer4e3538(player, 1);
                        }
                    }
                    break;
                default:
                    // Native repeats the same captured node, without First/stamp.
                    throw new New_UnsupportedPlayerEventException(tag, payloads.Address(node));
            }

            // All four known branches: callbacks -> fresh First -> fresh global24
            // -> last-counter write -> saved node test. Never cache Next or time.
            node = First(player);
            uint fresh = RawGlobal24();
            memory.Write32(checked(player + 0x5fc8), fresh);
            completed++;
        }
    }
}
