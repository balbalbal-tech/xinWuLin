using System.Collections.Immutable;
using System.Text.Json.Nodes;
using XinWuLin.All31Combat;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
namespace XinWuLin.All31ManualLevel.Persistence;

public sealed partial class FreshCombatQuestStore
{
    private static bool SameGround<T>(T a, T b) => Bytes(a).AsSpan().SequenceEqual(Bytes(b));
    private static string GroundDecisionHash(OrdinaryGroundDecision d) => Codec.Hash(Bytes(d with { DecisionSha256 = "" }));
    private static string GroundPickupHash(OrdinaryGroundPickup p) => Codec.Hash(Bytes(p with { ReceiptSha256 = "" }));
    private static bool GroundEligible(uint map, uint prototype) => map == 3 && prototype == 1184;
    private static IEnumerable<OrdinaryGroundDecision> AvailableGround(OrdinaryGroundPartition p) =>
        p.Decisions.Where(d => d.Kind == "Offer" && !p.Pickups.Any(r => r.DecisionSha256 == d.DecisionSha256));
    private static OrdinaryGroundDecision DecideGround(CombatMutation mutation, ConsumedDeath death)
    {
        if (mutation.Kind != "Damage" || mutation.DeathId != death.DeathId || mutation.KillerCharacterId != mutation.After.CharacterId ||
            mutation.After.MapId != death.MapId || mutation.After.InstanceId != death.CombatInstanceId ||
            mutation.MutationSha256 != death.MutationSha256 || mutation.After.Revision != death.CombatRevision)
            throw Conflict("ground23_actual_death_required");
        var target = mutation.After.Targets.Single(t => t.Identity.EntityId == death.EntityId);
        var hit = mutation.RuntimeHit ?? throw Conflict("ground23_durable_hit_position_required");
        if (target.Hp != 0 || target.Generation != death.Generation || target.Identity.SpawnId != death.SpawnId ||
            target.Identity.BinarySpawnRowSha256 != death.BinarySpawnRowSha256 ||
            target.Identity.CanonicalDecodedSpawnSha256 != death.CanonicalDecodedSpawnSha256)
            throw Conflict("ground23_death_source_binding");
        bool offer = GroundEligible(death.MapId, target.Identity.PrototypeId);
        var d = new OrdinaryGroundDecision(death, mutation.After.MapEpoch, target.Identity.PrototypeId,
            hit.Target.X, hit.Target.Z, offer ? "Offer" : "Excluded", offer ? OrdinaryGroundItemKey : null,
            offer ? 1 : 0, OrdinaryGroundPolicySha256, "");
        return d with { DecisionSha256 = GroundDecisionHash(d) };
    }
    private OrdinaryGroundPartition? GroundAfterCombat(CombatMutation mutation, KillQuestProgress progress)
    {
        if (!IsOrdinaryGroundProfile) return current.Ground;
        var before = current.Ground ?? throw Conflict("ground23_partition_missing");
        if (mutation.DeathId is null) return before;
        if (before.Decisions.Length >= MaximumGroundDecisions) throw Conflict("ground23_decision_budget_before_death");
        var decision = DecideGround(mutation, progress.Deaths[^1]);
        if (before.Decisions.Any(d => d.Death.DeathId == decision.Death.DeathId)) throw Conflict("ground23_death_replay");
        if (decision.Kind == "Offer" && AvailableGround(before).Count() >= MaximumGroundAvailable)
            throw Conflict("ground23_available_budget_before_death");
        return before with { Revision = checked(before.Revision + 1), Decisions = before.Decisions.Add(decision) };
    }
    private TrustedCombatContext RequireGroundOwner(AggregateLease owner, MapJournal journal, CombatQuestSnapshot expected)
    {
        RequireLease(owner); CheckExpected(expected);
        if (!IsOrdinaryGroundProfile || current.PlayerLife?.Hp is not > 0 || journal is null ||
            !IsCurrentMapOwner(owner, journal, current.CharacterId, current.ConnectionGeneration,
                checked((uint)current.Position.MapId), current.Position.MapEpoch)) throw Conflict("ground23_actual_live_map_owner");
        var context = journal.Context(); ValidateContext(context); RequireLease(owner); CheckExpected(expected);
        if (context.Position != current.Position || context.ConnectionGeneration != current.ConnectionGeneration || !context.Alive ||
            !IsCurrentMapOwner(owner, journal, current.CharacterId, current.ConnectionGeneration,
                checked((uint)current.Position.MapId), current.Position.MapEpoch)) throw Conflict("ground23_current_context");
        return context;
    }
    public ImmutableArray<OrdinaryGroundDecision> ReadOrdinaryGround(AggregateLease owner, MapJournal journal, CombatQuestSnapshot expected)
    {
        lock (gate)
        {
            _ = RequireGroundOwner(owner, journal, expected);
            var root = current;
            return AvailableGround(root.Ground!).Where(d => d.Death.MapId == root.Position.MapId &&
                d.MapEpoch == root.Position.MapEpoch && d.Death.CombatInstanceId == root.Combat?.InstanceId).ToImmutableArray();
        }
    }
    // Server-only API: lease/journal are opaque owned objects. Wire may select only an offer identity and root CAS.
    public CombatQuestSnapshot PickupOrdinaryGround(AggregateLease owner, MapJournal journal,
        CombatQuestSnapshot expected, string operationId, string decisionSha256)
    {
        lock (gate)
        {
            var context = RequireGroundOwner(owner, journal, expected); var before = current; var ground = before.Ground!;
            if (!Id(operationId) || !Hash(decisionSha256) || ground.Pickups.Length >= MaximumGroundPickups ||
                ground.Pickups.Any(p => p.OperationId == operationId)) throw Conflict("ground23_pickup_replay_or_budget");
            var offer = AvailableGround(ground).SingleOrDefault(d => d.DecisionSha256 == decisionSha256)
                ?? throw Conflict("ground23_offer_not_available");
            RequirePickupScope(before, offer);
            var segment = new HitSegment(offer.Death.MapId, offer.MapEpoch, before.Position.X, before.Position.Z, offer.X, offer.Z);
            bool admitted = journal.Geometry.Admits(segment);
            var end = RequireGroundOwner(owner, journal, before);
            if (!admitted || end != context || !ReferenceEquals(before, current)) throw Conflict("ground23_geometry_or_owner_changed");
            var inventory = GroundInventoryAfter(before.Inventory);
            var receipt = new OrdinaryGroundPickup(operationId, decisionSha256, before.CharacterId,
                before.ConnectionGeneration, before.Position, before.PlayerLife!.LifeSequence,
                checked(before.StoreRevision + 1), before.AggregateSha256, before.InventorySha256,
                QuestModel.InventorySha256(inventory), "");
            receipt = receipt with { ReceiptSha256 = GroundPickupHash(receipt) };
            var after = ground with { Revision = checked(ground.Revision + 1), Pickups = ground.Pickups.Add(receipt) };
            return Commit(before.Position, inventory, before.Quest, before.Combat, before.KillQuest, ground: after);
        }
    }
    private static void RequirePickupScope(CombatQuestSnapshot root, OrdinaryGroundDecision offer)
    {
        if (offer.Kind != "Offer" || offer.ItemKey != OrdinaryGroundItemKey || offer.Quantity != 1 ||
            root.PlayerLife?.Hp is not > 0 || root.ConnectionGeneration < 1 || root.Combat is null ||
            root.Position.MapId != offer.Death.MapId || root.Position.MapEpoch != offer.MapEpoch ||
            root.Combat.InstanceId != offer.Death.CombatInstanceId || root.Combat.MapEpoch != offer.MapEpoch ||
            Math.Pow(root.Position.X - offer.X, 2) + Math.Pow(root.Position.Z - offer.Z, 2) > 2.25)
            throw Conflict("ground23_pickup_map_epoch_instance_life_range");
    }
    private static ImmutableSortedDictionary<string, int> GroundInventoryAfter(ImmutableSortedDictionary<string, int> before)
    {
        int count = before.GetValueOrDefault(OrdinaryGroundItemKey);
        if (count < 0 || count >= MaximumGroundItemQuantity || !before.ContainsKey(OrdinaryGroundItemKey) && before.Count >= 4096)
            throw Conflict("ground23_inventory_capacity");
        return CheckedInventory(before.SetItem(OrdinaryGroundItemKey, checked(count + 1)));
    }
    private static void ValidateGroundShape(Aggregate a, ImmutableSortedDictionary<uint, CombatMutation> maps)
    {
        if (a.Profile != OrdinaryGroundProfile)
        { if (a.Ground is not null) throw Conflict("ground23_foreign_partition"); return; }
        var p = a.Ground;
        if (a.SchemaVersion != OrdinaryGroundSchema || p is null || p.Namespace != "OrdinaryGround" || p.Version != 1 ||
            p.Decisions.IsDefault || p.Pickups.IsDefault || p.Decisions.Length > MaximumGroundDecisions ||
            p.Pickups.Length > MaximumGroundPickups || p.Revision != p.Decisions.Length + p.Pickups.Length ||
            p.Decisions.Length != a.KillQuest.Deaths.Length) throw Conflict("ground23_partition_shape");
        var deaths = new HashSet<string>(StringComparer.Ordinal); var offers = new Dictionary<string, OrdinaryGroundDecision>(StringComparer.Ordinal);
        long last = 0;
        for (int i = 0; i < p.Decisions.Length; i++)
        {
            var d = p.Decisions[i];
            if (d is null || !SameGround(d.Death, a.KillQuest.Deaths[i]) || !deaths.Add(d.Death.DeathId) ||
                d.Death.RecordedAtStoreRevision <= last || d.Death.RecordedAtStoreRevision > a.StoreRevision ||
                d.MapEpoch < 1 || d.MapEpoch > a.Position.MapEpoch || !double.IsFinite(d.X) || !double.IsFinite(d.Z) ||
                d.PolicySha256 != OrdinaryGroundPolicySha256 || d.DecisionSha256 != GroundDecisionHash(d)) throw Conflict("ground23_decision_binding");
            var map = maps.GetValueOrDefault(d.Death.MapId)?.After;
            var target = map?.Targets.SingleOrDefault(t => t.Identity.EntityId == d.Death.EntityId);
            bool eligible = GroundEligible(d.Death.MapId, d.PrototypeId);
            if (map is null || target is null || d.PrototypeId != target.Identity.PrototypeId || map.InstanceId != d.Death.CombatInstanceId ||
                d.Kind != (eligible ? "Offer" : "Excluded") || d.ItemKey != (eligible ? OrdinaryGroundItemKey : null) ||
                d.Quantity != (eligible ? 1 : 0)) throw Conflict("ground23_whitelist_decision");
            if (eligible && !offers.TryAdd(d.DecisionSha256, d)) throw Conflict("ground23_duplicate_offer");
            last = d.Death.RecordedAtStoreRevision;
        }
        var picked = new HashSet<string>(StringComparer.Ordinal); var operations = new HashSet<string>(StringComparer.Ordinal); last = 0;
        foreach (var r in p.Pickups)
        {
            if (r is null || !Id(r.OperationId) || !operations.Add(r.OperationId) || !picked.Add(r.DecisionSha256) ||
                !offers.TryGetValue(r.DecisionSha256, out var d) || r.CharacterId != a.CharacterId || r.ConnectionGeneration < 1 ||
                r.PlayerLifeSequence < 1 || r.StoreRevision <= last || r.StoreRevision > a.StoreRevision ||
                r.StoreRevision <= d.Death.RecordedAtStoreRevision || r.Position is null || r.Position.MapId != d.Death.MapId ||
                r.Position.MapEpoch != d.MapEpoch || !r.Position.Point.IsFinite || r.Position.Revision < 0 ||
                !Hash(r.BeforeAggregateSha256) || !Hash(r.BeforeInventorySha256) || !Hash(r.AfterInventorySha256) ||
                r.ReceiptSha256 != GroundPickupHash(r)) throw Conflict("ground23_pickup_binding");
            last = r.StoreRevision;
        }
        if (AvailableGround(p).Count() > MaximumGroundAvailable || a.Inventory.GetValueOrDefault(OrdinaryGroundItemKey) != p.Pickups.Length)
            throw Conflict("ground23_available_or_inventory_conservation");
    }
    private static string GroundPickupPreservedHash(Aggregate a)
    {
        var node = JsonNode.Parse(Bytes(a))!.AsObject();
        foreach (string key in new[] { "storeRevision", "inventory", "ground" }) node.Remove(key);
        return Codec.Hash(System.Text.Encoding.UTF8.GetBytes(node.ToJsonString()));
    }
    private static void ValidateGroundTransition(Aggregate? before, Aggregate after,
        ImmutableSortedDictionary<uint, CombatMutation> maps)
    {
        ValidateGroundShape(after, maps);
        if (after.Profile != OrdinaryGroundProfile) return;
        var p = after.Ground!;
        if (before is null)
        {
            if (after.StoreRevision != 0 || !SameGround(p, OrdinaryGroundPartition.Fresh) || after.Inventory.Count != 0 || after.KillQuest.Deaths.Length != 0)
                throw Conflict("ground23_genesis_empty");
            return;
        }
        if (before.Profile != after.Profile || before.SchemaVersion != after.SchemaVersion || before.CharacterId != after.CharacterId ||
            after.StoreRevision != before.StoreRevision + 1 || before.Ground is not { } b) throw Conflict("ground23_history_scope");
        if (SameGround(b, p)) return; // Shape enforces all deaths and exact pickup-owned item conservation.
        if (p.Revision != b.Revision + 1 || !p.Decisions.Take(b.Decisions.Length).SequenceEqual(b.Decisions) ||
            !p.Pickups.Take(b.Pickups.Length).SequenceEqual(b.Pickups)) throw Conflict("ground23_history_prefix");
        if (p.Decisions.Length == b.Decisions.Length + 1 && p.Pickups.Length == b.Pickups.Length)
        {
            var changed = after.MapHashes.Where(m => before.MapHashes.GetValueOrDefault(m.Key) != m.Value).ToArray();
            if (changed.Length != 1 || !before.Inventory.SequenceEqual(after.Inventory) ||
                after.KillQuest.Deaths.Length != before.KillQuest.Deaths.Length + 1 ||
                !after.KillQuest.Deaths.Take(before.KillQuest.Deaths.Length).SequenceEqual(before.KillQuest.Deaths)) throw Conflict("ground23_death_atomic_delta");
            var mutation = maps[changed[0].Key]; var death = after.KillQuest.Deaths[^1];
            if (death.RecordedAtStoreRevision != after.StoreRevision || !SameGround(p.Decisions[^1], DecideGround(mutation, death)))
                throw Conflict("ground23_death_exact_decision");
            return;
        }
        if (p.Decisions.Length != b.Decisions.Length || p.Pickups.Length != b.Pickups.Length + 1 ||
            GroundPickupPreservedHash(before) != GroundPickupPreservedHash(after) || before.PlayerLife?.Hp is not > 0)
            throw Conflict("ground23_pickup_atomic_preservation");
        var receipt = p.Pickups[^1]; var offer = AvailableGround(b).SingleOrDefault(d => d.DecisionSha256 == receipt.DecisionSha256)
            ?? throw Conflict("ground23_pickup_historical_availability");
        if (receipt.CharacterId != before.CharacterId || receipt.ConnectionGeneration != before.ConnectionGeneration ||
            receipt.Position != before.Position || receipt.PlayerLifeSequence != before.PlayerLife.LifeSequence ||
            receipt.StoreRevision != after.StoreRevision || receipt.BeforeAggregateSha256 != Codec.Hash(Bytes(before)) ||
            receipt.BeforeInventorySha256 != QuestModel.InventorySha256(before.Inventory) ||
            receipt.AfterInventorySha256 != QuestModel.InventorySha256(after.Inventory) ||
            before.Position.MapId != offer.Death.MapId || before.Position.MapEpoch != offer.MapEpoch ||
            maps.GetValueOrDefault(offer.Death.MapId)?.After.InstanceId != offer.Death.CombatInstanceId ||
            Math.Pow(before.Position.X - offer.X, 2) + Math.Pow(before.Position.Z - offer.Z, 2) > 2.25 ||
            !GroundInventoryAfter(before.Inventory).SequenceEqual(after.Inventory)) throw Conflict("ground23_pickup_exact_inventory_cas");
    }
    private static void ValidateGroundHistory(string directory, Marker marker)
    {
        if (marker.Profile != OrdinaryGroundProfile) return;
        Aggregate? previous = null; long sequence = 0;
        foreach (var file in Directory.EnumerateFiles(directory).Where(p => CommitPattern.IsMatch(Path.GetFileName(p))).Order(StringComparer.Ordinal))
        {
            var record = Parse<CommitRecord>(ReadFile(directory, Path.GetFileName(file), 4096));
            var bytes = ReadFile(directory, record.AggregateFile, MaximumAggregateBytes);
            if (record.Sequence != sequence++ || Codec.Hash(bytes) != record.AggregateSha256) throw Conflict("ground23_history_hash");
            var next = Parse<Aggregate>(bytes);
            if (next.Profile != marker.Profile || next.CharacterId != marker.CharacterId || next.StoreRevision != record.Sequence)
                throw Conflict("ground23_history_marker");
            var maps = LoadMaps(directory, next.MapHashes, null, null, null);
            ValidateGroundTransition(previous, next, maps); previous = next;
        }
    }
}
