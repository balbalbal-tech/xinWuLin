namespace Jianxia2.Server.GS.Lifecycle;

/// <summary>Source node payload at +18/+1c/+20/+24. This managed record is not
/// ABI/wire-compatible. For command1001, Arg2 uses NEW generation tokens.</summary>
public readonly record struct KWorldMsgNode(uint Command, int Arg1, int Arg2, int Arg3)
{
    public static KWorldMsgNode NewGenerationCheckedNpcRemoval(EntityHandle expected) => new(1001, expected.Index, expected.Generation, 0);
}
public interface IWorldMessageQueue
{
    void Enqueue(KWorldMsgNode message);
    bool TryDequeue(out KWorldMsgNode message);
}
/// <summary>Single-owner FIFO adapter; arbitrary concurrent mutation is not supported.</summary>
public sealed class WorldMessageQueue : IWorldMessageQueue
{
    private readonly Queue<KWorldMsgNode> _queue = new();
    public int Count => _queue.Count;
    public void Enqueue(KWorldMsgNode message) => _queue.Enqueue(message);
    public bool TryDequeue(out KWorldMsgNode message) => _queue.TryDequeue(out message);
}
public enum WorldCommandResult { NpcRemoved, MissingOrStaleNpcRejected, UnknownOrUnimplementedCommand }
public enum RegionStage
{
    NpcPrimaryAt08, UnknownCategoryNpcAt38, ObjectAt68, MissleAt98, PlayerAtC8, UnknownCategoryAtF8
}

/// <summary>Analytical name for the region update at 0x6ce6a4, not a claim
/// that this complete class or these property names were recovered.</summary>
public sealed class RegionLoop(int index, EntityPools pools, Action<int, RegionStage>? stageObserver = null)
{
    public int Index { get; } = index;
    public int ActivationValueAt1F80 { get; set; }
    public List<EntityHandle> PrimaryNpcs { get; } = [];
    public List<EntityHandle> UnknownCategoryNpcAt38 { get; } = [];
    public List<EntityHandle> Objects { get; } = [];
    public List<EntityHandle> Missles { get; } = [];
    public List<EntityHandle> Players { get; } = [];
    public List<EntityHandle> UnknownCategoryAtF8 { get; } = [];
    // Source expiry has cleanup calls not recovered here. This observable
    // boundary must not be mistaken for full NPC resource/business teardown.
    public Action<EntityHandle>? UnrestoredNpcExpiryCleanup { get; set; }
    // Source queues filtered missile removals here. Template filters/AOI are
    // not supplied, so no delete is invented; a host can explicitly bind it.
    public Action<FrameContext>? UnrestoredActivationExpiryMissleBoundary { get; set; }
    public bool Update(FrameContext context, IFrameClock clock)
    {
        if (ActivationValueAt1F80 == 0) return false; // Negative is active too.
        stageObserver?.Invoke(Index, RegionStage.NpcPrimaryAt08);
        foreach (var handle in PrimaryNpcs.ToArray())
        {
            if (!PrimaryNpcs.Contains(handle) || pools.Npcs.Find(handle) is not { } npc) continue;
            if ((npc.UnknownFlagWordAt138 & 0x200) == 0 && Expire(npc, handle, context.Frame)) continue;
            npc.Recovered_Update(context);
        }
        stageObserver?.Invoke(Index, RegionStage.UnknownCategoryNpcAt38);
        int performed = 0;
        foreach (var handle in UnknownCategoryNpcAt38.ToArray())
        {
            if (!UnknownCategoryNpcAt38.Contains(handle) || pools.Npcs.Find(handle) is not { } npc) continue;
            if (Expire(npc, handle, context.Frame)) continue;
            if (performed < 100 && npc.UnknownCategoryCountdownAt1340 <= 0)
            {
                npc.Recovered_Update(context); npc.UnknownCategoryCountdownAt1340 = 18; performed++;
            }
            // Source int32 decrement is unconditional for the non-expired path.
            npc.UnknownCategoryCountdownAt1340 = unchecked(npc.UnknownCategoryCountdownAt1340 - 1);
        }
        stageObserver?.Invoke(Index, RegionStage.ObjectAt68); Visit(Objects, pools.Objects, context);
        stageObserver?.Invoke(Index, RegionStage.MissleAt98); Visit(Missles, pools.Missles, context);
        stageObserver?.Invoke(Index, RegionStage.PlayerAtC8);
        // 0x6ced9e samples time(NULL) once at the Region's player stage.
        Visit(Players, pools.Players, context with { PlayerWallClockSeconds = clock.WallClockSeconds });
        stageObserver?.Invoke(Index, RegionStage.UnknownCategoryAtF8); Visit(UnknownCategoryAtF8, pools.UnknownCategory, context);
        if (ActivationValueAt1F80 is >= 1 and <= 18)
        {
            ActivationValueAt1F80--;
            if (ActivationValueAt1F80 == 0) UnrestoredActivationExpiryMissleBoundary?.Invoke(context);
        }
        return true;
    }
    private bool Expire(KNpc npc, EntityHandle handle, long frame)
    {
        if (!npc.IsExpired(frame)) return false;
        UnrestoredNpcExpiryCleanup?.Invoke(handle);
        pools.Npcs.Remove(handle); // Removal only; other original cleanup remains the named gap above.
        return true;
    }
    private static void Visit<T>(List<EntityHandle> handles, EntityPool<T> pool, FrameContext context) where T : class, IRecoveredFrameEntity
    {
        // NEW safe iteration policy: new additions wait until next phase/tick;
        // removal/migration of a not-yet-visited member is rechecked.
        foreach (var handle in handles.ToArray()) if (handles.Contains(handle)) pool.Find(handle)?.Recovered_Update(context);
    }
}

/// <summary>Analytical managed world boundary for 0x6dced2 / 0x6d9762.
/// No world loading, expiry retirement, coordinates or AOI rules are invented.</summary>
public sealed class WorldLoop(int index, EntityPools pools, IWorldMessageQueue queue)
{
    public int Index { get; } = index;
    public int UnknownGateField0C { get; set; }
    public int UnknownGateField10 { get; set; }
    public IWorldMessageQueue Queue { get; } = queue;
    public List<RegionLoop> Regions { get; } = [];
    public List<EntityHandle> SupplementalNpcs { get; } = [];
    public Action<int, KWorldMsgNode, WorldCommandResult>? MessageObserved { get; set; }
    public Action<KWorldMsgNode>? UnknownCommandBoundary { get; set; }
    public Action<int, FrameContext>? BeforeRegionBoundaryAt6D8F02 { get; set; }
    public Action<int, FrameContext>? UnrestoredWorldTail { get; set; }
    public void MsgLoop(FrameContext context)
    {
        // Drain this queue only, including messages added to it by its handler.
        while (Queue.TryDequeue(out var message))
        {
            WorldCommandResult result;
            if (message.Command == 1001)
                result = pools.Npcs.Remove(new(message.Arg1, message.Arg2)) ? WorldCommandResult.NpcRemoved : WorldCommandResult.MissingOrStaleNpcRejected;
            else { result = WorldCommandResult.UnknownOrUnimplementedCommand; UnknownCommandBoundary?.Invoke(message); }
            MessageObserved?.Invoke(Index, message, result);
        }
    }
    public int Update(FrameContext context, IFrameClock clock)
    {
        if (UnknownGateField0C == -1 || UnknownGateField10 == -1) return 0;
        BeforeRegionBoundaryAt6D8F02?.Invoke(Index, context);
        int active = 0;
        foreach (var region in Regions.ToArray()) if (region.Update(context, clock)) active++;
        foreach (var handle in SupplementalNpcs.ToArray())
            if (SupplementalNpcs.Contains(handle)) pools.Npcs.Find(handle)?.Recovered_Update(context);
        UnrestoredWorldTail?.Invoke(Index, context); return active;
    }
}

/// <summary>Source named container. Fixed managed world registration is NEW;
/// source strides and unmanaged pool layout are not copied.</summary>
public sealed class KSubWorldSet(IEnumerable<WorldLoop> worlds) : ICoreWorldSet
{
    private readonly WorldLoop[] _worlds = worlds.ToArray();
    public int ActiveRegionCount { get; private set; }
    public void MsgLoop(FrameContext context)
    { foreach (var world in _worlds) world.MsgLoop(context); }
    public void MainLoop(FrameContext context, IFrameClock clock)
    {
        ActiveRegionCount = 0;
        foreach (var world in _worlds) ActiveRegionCount = checked(ActiveRegionCount + world.Update(context, clock));
    }
}
