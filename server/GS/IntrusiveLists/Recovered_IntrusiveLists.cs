namespace Jianxia2.Server.GS.IntrusiveLists;

/// <summary>KNode's symbol-backed identity. Methods use recovered addresses because their
/// original names are not exported. Managed object identity is never a native address.</summary>
public sealed class Recovered_KNode
{
    private Recovered_KNode? next;
    private Recovered_KNode? previous;
    private Recovered_DualSentinelList? owner;
    private readonly bool sentinel;

    public string SourceVirtualType => "KNode";
    public Recovered_KNode? LinkAt08 => next;
    public Recovered_KNode? LinkAt10 => previous;
    public bool ManagedIsSentinel => sentinel;
    public Recovered_DualSentinelList? ManagedOwner => owner;

    private Recovered_KNode(bool isSentinel = false)
    {
        sentinel = isSentinel;
        // 4b9cc6: KNode vtable address point, next=null, previous=null.
        next = null; previous = null;
    }
    public static Recovered_KNode Recovered_ConstructAt4b9cc6() => new();

    internal static (Recovered_KNode Head, Recovered_KNode Tail) ConstructSentinels(Recovered_DualSentinelList list)
    {
        var head = new Recovered_KNode(true);
        var tail = new Recovered_KNode(true);
        // 4b9cfa calls the base ctor at relative0, then18h, then writes these links.
        head.next = tail;
        tail.previous = head;
        head.owner = list; tail.owner = list; // NEW bookkeeping, not native fields.
        return (head, tail);
    }

    // Source suppresses the sentinel by testing its outward link, not its identity.
    public Recovered_KNode? Recovered_NextAt4f230c() => next?.next is not null ? next : null;
    public Recovered_KNode? Recovered_PreviousAtF5e1b6() => previous?.previous is not null ? previous : null;
    public int Recovered_BothLinksAt4d47dc() => previous is not null && next is not null ? 1 : 0;

    /// <summary>Source normal domain: null candidate or absent predecessor has no effect.
    /// NEW validation rejects unsafe writes before any links change.</summary>
    public void Recovered_InsertBeforeAt4d4770(Recovered_KNode? candidate)
    {
        if (candidate is null || previous is null) return;
        var list = ValidateInsertion(candidate);
        // 4d4790 reads candidate.next and TESTs it, but has NO conditional branch.
        // Do not reinterpret that discarded TEST as a native membership check.
        candidate.previous = previous;
        candidate.next = this;
        previous.next = candidate;
        previous = candidate;
        candidate.owner = list;
        list.MemberAdded();
    }

    public void Recovered_InsertAfterAtF5e1ee(Recovered_KNode? candidate)
    {
        if (candidate is null || next is null) return;
        var list = ValidateInsertion(candidate);
        candidate.previous = this;
        candidate.next = next;
        next.previous = candidate;
        next = candidate;
        candidate.owner = list;
        list.MemberAdded();
    }

    private Recovered_DualSentinelList ValidateInsertion(Recovered_KNode candidate)
    {
        // NEW safety domain: owned, reciprocal list; detached non-sentinel candidate.
        // This prevents self/cross-list insertion and cycles instead of emulating corruption.
        if (candidate.sentinel || candidate.owner is not null || candidate.next is not null || candidate.previous is not null)
            throw new InvalidOperationException("NEW safety: candidate must be a detached non-sentinel node.");
        var list = owner ?? throw new InvalidOperationException("NEW safety: insertion anchor has no owner.");
        ValidateLocalLinks();
        list.EnsureCanAdd();
        return list;
    }

    private void ValidateLocalLinks()
    {
        if (previous is not null && (!ReferenceEquals(previous.next, this) || !ReferenceEquals(previous.owner, owner)) ||
            next is not null && (!ReferenceEquals(next.previous, this) || !ReferenceEquals(next.owner, owner)))
            throw new InvalidOperationException("NEW safety: nonreciprocal or foreign links.");
    }

    /// <summary>Unlinks only. Does not delete a node, dispatch a virtual destructor, or run effects.</summary>
    public void Recovered_UnlinkAt4f2344()
    {
        if (sentinel) throw new InvalidOperationException("NEW safety: sentinels cannot be unlinked.");
        ValidateLocalLinks();
        var list = owner;
        if (list is null && (next is not null || previous is not null))
            throw new InvalidOperationException("NEW safety: linked node has no owner.");
        if (list is not null) list.EnsureCanRemove();
        // Original write order, including idempotent detached-node writes.
        if (previous is not null) previous.next = next;
        if (next is not null) next.previous = previous;
        previous = null;
        next = null;
        owner = null;
        if (list is not null) list.MemberRemoved();
    }
}

/// <summary>The 48-byte native two-KNode container shape, represented by owned managed nodes.
/// Its class name is not proved by a symbol; no KList original name is claimed.
/// Single-threaded or caller-synchronized. There is no native destructor implementation.</summary>
public sealed class Recovered_DualSentinelList
{
    public const int ManagedDefaultMaximumNodes = 65_536;
    public const int ManagedHardMaximumNodes = 1_048_576;
    public Recovered_KNode HeadAt00 { get; }
    public Recovered_KNode TailAt18 { get; }
    public int ManagedCount { get; private set; }
    public int ManagedMaximumNodes { get; }

    private Recovered_DualSentinelList(int managedMaximumNodes)
    {
        if (managedMaximumNodes < 0 || managedMaximumNodes > ManagedHardMaximumNodes)
            throw new ArgumentOutOfRangeException(nameof(managedMaximumNodes));
        ManagedMaximumNodes = managedMaximumNodes;
        (HeadAt00, TailAt18) = Recovered_KNode.ConstructSentinels(this);
    }
    public static Recovered_DualSentinelList Recovered_ConstructAt4b9cfa(int managedMaximumNodes = ManagedDefaultMaximumNodes)
        => new(managedMaximumNodes);
    public Recovered_KNode? Recovered_FirstAt4f23a8() => HeadAt00.Recovered_NextAt4f230c();
    public Recovered_KNode? Recovered_LastAtF5e24e() => TailAt18.Recovered_PreviousAtF5e1b6();
    public void Recovered_AppendAt4d4810(Recovered_KNode? candidate) => TailAt18.Recovered_InsertBeforeAt4d4770(candidate);
    // Convenience derived from the source first query; no separately named native IsEmpty claimed.
    public bool ManagedIsEmpty => Recovered_FirstAt4f23a8() is null;

    internal void EnsureCanAdd()
    {
        if (ManagedCount >= ManagedMaximumNodes) throw new InvalidOperationException("NEW safety: list node budget exceeded.");
    }
    internal void EnsureCanRemove()
    {
        if (ManagedCount <= 0) throw new InvalidOperationException("NEW safety: inconsistent owner count.");
    }
    internal void MemberAdded() => ManagedCount++;
    internal void MemberRemoved() => ManagedCount--;

    /// <summary>NEW bounded membership snapshot. Array storage is owned by the caller; node
    /// identities remain live objects with links readable but not externally assignable.</summary>
    public Recovered_KNode[] ManagedCopyMembers()
    {
        var result = new Recovered_KNode[ManagedCount];
        var node = HeadAt00.LinkAt08;
        Recovered_KNode prior = HeadAt00;
        for (var i = 0; i < result.Length; i++)
        {
            if (node is null || node.ManagedIsSentinel || !ReferenceEquals(node.ManagedOwner, this) || !ReferenceEquals(node.LinkAt10, prior))
                throw new InvalidOperationException("NEW safety: invalid member chain.");
            result[i] = node; prior = node; node = node.LinkAt08;
        }
        if (!ReferenceEquals(node, TailAt18) || !ReferenceEquals(TailAt18.LinkAt10, prior))
            throw new InvalidOperationException("NEW safety: cycle or inconsistent count.");
        return result;
    }
}
