namespace Jianxia2.Server.GS.Lifecycle;

/// <summary>NEW per-slot positive generation handle. Original command1001
/// proves current-identity comparison, not this generation algorithm.</summary>
public readonly record struct EntityHandle(int Index, int Generation);
/// <summary>NEW update adapter; entity method names were not recovered.</summary>
public interface IRecoveredFrameEntity { void Recovered_Update(FrameContext context); }
public abstract class KCoreObject : IRecoveredFrameEntity { public abstract void Recovered_Update(FrameContext context); }
public abstract class KCharacter : KCoreObject { }
public sealed class KNpc(Action<FrameContext> update) : KCharacter
{
    // Analytical aliases for proved offsets, not recovered C++ field names.
    public int UnknownFlagWordAt138 { get; set; }
    public int ExpiryFrameAt1840 { get; set; } = -1;
    public int UnknownCategoryCountdownAt1340 { get; set; }
    public override void Recovered_Update(FrameContext context) => update(context);
    public bool IsExpired(long frame) => ExpiryFrameAt1840 != -1 && ExpiryFrameAt1840 < frame;
}
/// <summary>RTTI: KPlayer -> KCoreObject, NOT KNpc. +0x178 associates an NPC
/// index. The generation carried here is a NEW stale-association safeguard.</summary>
public sealed class KPlayer(Action<FrameContext> update) : KCoreObject
{
    public EntityHandle? AssociatedNpc { get; private set; }
    public void AssociateNpc(EntityHandle handle)
    {
        if (handle.Index <= 0) throw new ArgumentOutOfRangeException(nameof(handle), "Source association requires positive NPC index");
        AssociatedNpc = handle;
    }
    public KNpc? ResolveNpc(EntityPool<KNpc> pool) => AssociatedNpc is { } handle ? pool.Find(handle) : null;
    public override void Recovered_Update(FrameContext context) => update(context);
}
/// <summary>NEW callback wrapper for object/missle/unknown stage fixtures.
/// Deliberately does not invent an original class name or inheritance tree.</summary>
public sealed class CallbackEntity(Action<FrameContext> update) : IRecoveredFrameEntity
{ public void Recovered_Update(FrameContext context) => update(context); }

/// <summary>NEW managed storage, not the original pool ABI. Bounds checks
/// mirror index-table lookup; positive generations fail closed at exhaustion.</summary>
public sealed class EntityPool<T>(int capacity) where T : class, IRecoveredFrameEntity
{
    private readonly Dictionary<int, (int Generation, T Entity)> _entries = [];
    private readonly Dictionary<int, int> _lastGeneration = [];
    public int Capacity { get; } = capacity > 0 ? capacity : throw new ArgumentOutOfRangeException(nameof(capacity));
    public EntityHandle Insert(int index, T entity)
    {
        if (index < 0 || index >= Capacity) throw new ArgumentOutOfRangeException(nameof(index));
        ArgumentNullException.ThrowIfNull(entity);
        if (_entries.ContainsKey(index)) throw new InvalidOperationException("Occupied entity slot");
        int generation = checked(_lastGeneration.GetValueOrDefault(index) + 1);
        _lastGeneration[index] = generation; _entries[index] = (generation, entity); return new(index, generation);
    }
    public T? Find(EntityHandle handle) => handle.Index >= 0 && handle.Index < Capacity && handle.Generation > 0 &&
        _entries.TryGetValue(handle.Index, out var entry) && entry.Generation == handle.Generation ? entry.Entity : null;
    public bool Remove(EntityHandle expected)
    { if (Find(expected) == null) return false; return _entries.Remove(expected.Index); }
}
public sealed class EntityPools(int capacity)
{
    public EntityPool<KNpc> Npcs { get; } = new(capacity);
    public EntityPool<CallbackEntity> Objects { get; } = new(capacity);
    public EntityPool<CallbackEntity> Missles { get; } = new(capacity);
    public EntityPool<KPlayer> Players { get; } = new(capacity);
    public EntityPool<CallbackEntity> UnknownCategory { get; } = new(capacity);
}
