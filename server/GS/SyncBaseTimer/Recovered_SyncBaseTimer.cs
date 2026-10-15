using System.Buffers.Binary;
namespace Jianxia2.Server.GS.SyncBaseTimer;

/// <summary>Native map/iterator identities and downstream notification work are mandatory.</summary>
public interface IExternal_SyncBaseBindings
{
    ulong ReadCurrentMapAt08();
    ulong FindC3b5ae(ulong map, int key);
    ulong EndC3b5d4(ulong map);
    ulong ReadValueAtIteratorPlus08(ulong iterator);
    void NotifyPresentC3abd2(int key, ulong value);
    // The source c3ad04 uses a synchronous eight-byte stack record, not a new packet type.
    void NotifyRemovalC3ad04(int key, ReadOnlySpan<byte> record);
}

/// <summary>
/// Finite ISyncSvr timing/dirty state from f4ae40, c3b2fc, c3a856 and c3a520.
/// Not a complete ISyncBase/ISyncSvr object, listener graph or serializer.
/// Serialized stable dirty membership is required during callbacks (NEW checked boundary).
/// </summary>
public sealed class Recovered_SyncBaseTimer
{
    private readonly SortedSet<int> dirtyAt48 = new();
    private readonly IExternal_SyncBaseBindings bindings;
    private bool executing;
    public uint LastTickAt78 { get; private set; } // ctor f4ae40 writes zero
    public uint IntervalAt7c => 1000; // supported ctor state; unknown interval mutations are not inferred
    public int DirtyCount => dirtyAt48.Count;
    public bool IsDirty(int key) => dirtyAt48.Contains(key);

    public Recovered_SyncBaseTimer(IExternal_SyncBaseBindings bindings)
        => this.bindings = bindings ?? throw new ArgumentNullException(nameof(bindings));

    public void MarkDirtyC3b2fc(int key)
    {
        RequireIdle();
        dirtyAt48.Add(key);
    }

    public void UpdateC3a856(uint now)
    {
        RequireIdle();
        executing = true;
        try
        {
            if (unchecked(now - LastTickAt78) < IntervalAt7c) return;
            LastTickAt78 = now;
            FlushCoreC3a520();
        }
        finally { executing = false; } // only the NEW domain guard; never undo lastTick/notifications.
    }

    public void FlushC3a520()
    {
        RequireIdle();
        executing = true;
        try { FlushCoreC3a520(); }
        finally { executing = false; }
    }

    private void FlushCoreC3a520()
    {
        Span<byte> deletion = stackalloc byte[8];
        foreach (var key in dirtyAt48)
        {
            var found = bindings.FindC3b5ae(bindings.ReadCurrentMapAt08(), key);
            var end = bindings.EndC3b5d4(bindings.ReadCurrentMapAt08());
            if (found != end)
            {
                var value = bindings.ReadValueAtIteratorPlus08(found);
                bindings.NotifyPresentC3abd2(key, value);
            }
            else
            {
                BinaryPrimitives.WriteInt32LittleEndian(deletion, key);
                BinaryPrimitives.WriteInt32LittleEndian(deletion[4..], 8);
                bindings.NotifyRemovalC3ad04(key, deletion);
            }
        }
        dirtyAt48.Clear(); // only after all synchronous notifications return normally.
    }

    private void RequireIdle()
    {
        if (executing) throw new InvalidOperationException("sync_base_dirty_mutation_or_reentry_outside_stable_domain");
    }
}
