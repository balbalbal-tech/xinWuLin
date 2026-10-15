namespace Jianxia2.Server.GS.WorldSetSyncManager;

/// <summary>Each binding is an actual registered object, not an optional no-op service.</summary>
public interface IExternal_SyncObject
{
    void InvokeVirtual20(uint tick);
    void InvokeDeletingDestructor08();
}

public interface IExternal_SyncManagerDiagnostics
{
    long Clock44add8();
    void LogSlowF6029c(uint cpuTicks, ulong registeredCount);
}

/// <summary>
/// c3af73/c3a95a/c3a98e/c3aa1c/c3aa84. One explicit manager lifetime.
/// Bounded domain: serialized access, membership stable during callbacks;
/// NEW entry guards reject unsupported reentry before changing the map.
/// </summary>
public sealed class Recovered_SyncSysManager
{
    private readonly SortedDictionary<int, IExternal_SyncObject> syncs = new();
    private bool busy;
    private bool tickInitialized;
    private uint lastTick;
    public uint? LastTick => tickInitialized ? lastTick : null;
    public int Count => syncs.Count;

    public bool RegisterC3a95a(int key, IExternal_SyncObject instance)
    {
        RequireIdle();
        ArgumentNullException.ThrowIfNull(instance); // null original entries are outside this safe domain.
        syncs[key] = instance; // replacement does not delete the previous object.
        return true;
    }

    public IExternal_SyncObject? FindC3aa1c(int key) => syncs.GetValueOrDefault(key);

    public void RemoveC3a98e(int key)
    {
        RequireIdle();
        if (!syncs.TryGetValue(key, out var instance)) return;
        busy = true;
        try
        {
            instance.InvokeDeletingDestructor08();
            syncs.Remove(key); // destructor failure leaves the entry present, as in the source.
        }
        finally { busy = false; }
    }

    public void UpdateC3aa84(uint tick, IExternal_SyncManagerDiagnostics diagnostics)
    {
        RequireIdle();
        ArgumentNullException.ThrowIfNull(diagnostics);
        busy = true;
        try
        {
            var before = unchecked((uint)diagnostics.Clock44add8());
            if (!tickInitialized)
            {
                lastTick = tick;
                tickInitialized = true;
            }
            if (unchecked(tick - lastTick) > 1000u)
            {
                lastTick = tick; // original commit before first callback; never roll back.
                foreach (var pair in syncs) pair.Value.InvokeVirtual20(tick);
            }
            var after = unchecked((uint)diagnostics.Clock44add8());
            var elapsed = unchecked(after - before);
            if (elapsed > 1_000_000u)
                diagnostics.LogSlowF6029c(elapsed, (ulong)syncs.Count);
        }
        finally { busy = false; } // only NEW guard state; no source state rollback or cleanup callback.
    }

    private void RequireIdle()
    {
        if (busy) throw new InvalidOperationException("sync_manager_mutation_or_reentry_outside_stable_domain");
    }
}
