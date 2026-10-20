namespace Jianxia2.Client.Business;

// Local input preferences only. Admission, target identity, resources, and accepted
// casts remain owned by the existing root-skill networking state machines.
internal sealed class MobileRootSkillHotbar
{
    internal const int SlotCount = 6;
    private readonly int[] _bindings = new int[SlotCount];
    internal int EditingSlot { get; private set; }
    internal int this[int slot] => slot >= 0 && slot < SlotCount ? _bindings[slot] : 0;
    internal int[] Snapshot() => (int[])_bindings.Clone();
    internal bool Contains(int id) => id > 0 && _bindings.Contains(id);
    internal bool SelectSlot(int slot)
    {
        if (slot < 0 || slot >= SlotCount) return false;
        EditingSlot = slot; return true;
    }
    internal bool Bind(int id, bool catalogKnown, IEnumerable<int> admittedIds)
    {
        if (!catalogKnown || id <= 0 || !admittedIds.Contains(id)) return false;
        _bindings[EditingSlot] = id; return true;
    }
    // NEW local UX: a disk preference is never an admission. Restore only after
    // the current role's confirmed catalog arrives, discarding retired IDs.
    internal bool Restore(IReadOnlyList<int>? bindings, bool catalogKnown, IEnumerable<int> admittedIds)
    {
        if (!catalogKnown || bindings is null || bindings.Count != SlotCount || bindings.Any(id => id < 0))
            return false;
        var admitted = admittedIds.Where(id => id > 0).ToHashSet();
        for (int i = 0; i < SlotCount; i++) _bindings[i] = admitted.Contains(bindings[i]) ? bindings[i] : 0;
        EditingSlot = 0;
        return true;
    }
    internal void Reconcile(bool catalogKnown, IEnumerable<int> admittedIds)
    {
        if (!catalogKnown) return;
        var admitted = admittedIds.ToHashSet();
        for (int i = 0; i < SlotCount; i++) if (!admitted.Contains(_bindings[i])) _bindings[i] = 0;
    }
    internal void Reset() { Array.Clear(_bindings); EditingSlot = 0; }
}
