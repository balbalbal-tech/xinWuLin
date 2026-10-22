namespace Jianxia2.BusinessHost;

internal readonly record struct DynamicInventoryOwner(uint CharacterId, int Generation);
internal sealed record DynamicInventoryGrantStamp(long InstanceId, long AcceptedMs, long PlayerRevisionAfter,
    string OperationId, string ReceiptIdentity);

// Construction is server-only. The calling producer validates its complete domain-specific ledger first;
// this core checks the cross-domain union and never recursively calls a producer or reads current item count.
internal sealed record ValidatedDynamicInventoryProducer(DynamicInventoryOwner Owner, string Producer,
    IReadOnlyList<DynamicInventoryGrantStamp> AllHistoricalGrants);
internal sealed class SharedDynamicInventoryReservation
{
    internal SharedDynamicInventoryReservation(DynamicInventoryOwner owner, long playerRevision, long before, long after, long[] ids)
    { Owner = owner; PlayerRevision = playerRevision; NextBefore = before; NextAfter = after; InstanceIds = Array.AsReadOnly((long[])ids.Clone()); }
    internal DynamicInventoryOwner Owner { get; }
    internal long PlayerRevision { get; }
    internal long NextBefore { get; }
    internal long NextAfter { get; }
    internal IReadOnlyList<long> InstanceIds { get; }
}

internal static class SharedDynamicInventoryAllocator
{
    // NEW shared replacement policy, not recovered native GS allocator behavior. All lower IDs stay reserved.
    // v1 admits one grant per transaction and strictly increasing revisions across every producer.
    // A matching client operation string never proves a shared atomic transaction; batch grants stay unsupported.
    internal const long DynamicStart = 10;
    internal const long ExhaustedNext = int.MaxValue;
    internal const string PolicyId = "NEW-shared-historical-instance-union-start10-v1";

    internal static long Validate(DynamicInventoryOwner owner, IReadOnlyList<ValidatedDynamicInventoryProducer> producers, long actualNext)
    {
        long expected = ExpectedNext(owner, producers);
        if (actualNext != expected) throw new InvalidDataException("dynamic_inventory_actual_next_mismatch");
        return expected;
    }
    internal static SharedDynamicInventoryReservation Reserve(DynamicInventoryOwner owner,
        IReadOnlyList<ValidatedDynamicInventoryProducer> producers, long actualNext, long playerRevision, int count)
    {
        long next = Validate(owner, producers, actualNext);
        if (playerRevision < 1 || count != 1 || producers.SelectMany(p => p.AllHistoricalGrants).Any(g => g.PlayerRevisionAfter > playerRevision))
            throw new InvalidOperationException("dynamic_inventory_reservation_revision_or_count");
        RequireCapacity(next, count);
        return new(owner, playerRevision, next, next + count, Enumerable.Range(0, count).Select(i => next + i).ToArray());
    }
    internal static void RequireCapacity(long next, int count)
    {
        if (count != 1 || next is < DynamicStart or > ExhaustedNext) throw new InvalidOperationException("dynamic_inventory_reservation_capacity_domain");
        if (next > ExhaustedNext - count) throw new InvalidOperationException("dynamic_inventory_exhausted");
    }
    // Existing root producers legally retain upper/lower hex operation IDs. Do not rewrite their spelling.
    // Producer-specific authorization still validates this field; receipt/source identities remain canonical lowercase.
    private static bool OperationHash(string? value) => value is { Length: 64 } && value.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f' or >= 'A' and <= 'F');
    private static bool Hash(string? value) => value is { Length: 64 } && value.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
    internal static long ExpectedNext(DynamicInventoryOwner owner, IReadOnlyList<ValidatedDynamicInventoryProducer> producers)
    {
        if (owner.CharacterId == 0 || owner.Generation < 1 || producers is null)
            throw new InvalidDataException("dynamic_inventory_owner");
        var names = new HashSet<string>(StringComparer.Ordinal);
        var grants = new List<(string Producer, DynamicInventoryGrantStamp Grant)>();
        foreach (var p in producers)
        {
            if (p is null || p.Owner != owner || p.Producer is not { Length: >= 1 and <= 128 } || p.Producer.Any(char.IsControl) ||
                !names.Add(p.Producer) || p.AllHistoricalGrants is null) throw new InvalidDataException("dynamic_inventory_producer_owner_or_duplicate");
            var identities = new HashSet<string>(StringComparer.Ordinal);
            foreach (var g in p.AllHistoricalGrants)
            {
                if (g is null || g.InstanceId is < DynamicStart or >= ExhaustedNext || g.AcceptedMs < 0 || g.PlayerRevisionAfter < 1 ||
                    !OperationHash(g.OperationId) || !Hash(g.ReceiptIdentity) || !identities.Add(g.ReceiptIdentity))
                    throw new InvalidDataException("dynamic_inventory_grant_shape_or_duplicate");
                grants.Add((p.Producer, g));
            }
        }
        long expected = DynamicStart, previousTime = -1, previousRevision = -1;
        
        foreach (var (_, g) in grants.OrderBy(g => g.Grant.InstanceId))
        {
            if (g.InstanceId != expected || g.AcceptedMs < previousTime || g.PlayerRevisionAfter <= previousRevision)
                throw new InvalidDataException("dynamic_inventory_union_gap_duplicate_or_order");
            expected++; previousTime = g.AcceptedMs; previousRevision = g.PlayerRevisionAfter;
        }
        return expected;
    }
}
