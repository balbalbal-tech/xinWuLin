using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.BusinessHost.OrdinaryStorage;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;

// Source-only Host adapter. A budget result proves neither original command
// replay nor historical source provenance. The cold bridge must still perform
// the original subsystem/receipt/RNG/inventory/HP validation before publication.
internal sealed class Capacity1228HostLegacyReservations : ICapacity1228LegacyReservations
{
    private readonly bool _privateCandidate;

    // A persisted reader never acquires the private 8 MiB measurement allowance
    // merely because an input is oversized. Candidate use must be explicit.
    internal Capacity1228HostLegacyReservations(bool privateCandidate = false) =>
        _privateCandidate = privateCandidate;

    public CapacityLegacyObligations ReadOtherObligations(ReadOnlyMemory<byte> exactSnapshot)
    {
        Need(exactSnapshot.Length > 0 && exactSnapshot.Length <=
            (_privateCandidate ? 8 * 1024 * 1024 : Capacity1228ByteBudget.WholeLimit), "snapshot_bytes");
        // Own the bytes before decoding. No live mutable state, caller-supplied
        // reserve scalar, selected-owner filter or spending-owner exemption is
        // accepted by this provider. DecodeExact must not invoke this provider.
        byte[] actual = exactSnapshot.ToArray();
        string sha = CapacityMeasuredTicket.Digest(actual);
        OnlineState state = Capacity1228HostSnapshotCodec.DecodeExact(actual, _privateCandidate);
        Need(state.Version == 3 && state.Mode == CapacityMeasuredTicket.RuntimeMode &&
            state.Capacity1228World is not null && state.Passive1228World is null,
            "snapshot_generation");
        RequireMethodDomains(state);

        // These are the original functions, evaluated on the same decoded
        // snapshot, with no operation allowed to spend another owner's reserve.
        long lifecycle = Nonnegative(OnlineSnapshotCapacity.LifecycleReserveBytes(state,
            WantedLifecycleService.SnapshotGrowthReserveBytes));
        long wantedWorld = Nonnegative(WantedWorldService.SnapshotReserveBytes(state));
        long warrant = Nonnegative(OnlineSnapshotCapacity.WarrantReserveBytes(state));
        long recoverySource = Nonnegative(OnlineSnapshotCapacity.RecoverySourceReserveBytes(state,
            WantedLifecycleService.SnapshotGrowthReserveBytes));
        long recovery = Nonnegative(OnlineSnapshotCapacity.RecoveryReserveBytes(state));
        // RecoveryReserveBytes already includes RecoverySourceReserveBytes.
        // Inspect that component explicitly, but never charge it a second time.
        Need(recovery >= recoverySource, "recovery_source_component");
        long growth = Nonnegative(OnlineSnapshotCapacity.GrowthReserveBytes(state));
        long active = Nonnegative(OnlineSnapshotCapacity.ActiveSkillReserveBytes(state));
        long ordinaryGrowth = Nonnegative(OrdinaryGrowthService.ReserveBytes(state));
        long crafting = Nonnegative(OrdinaryCraftingService.ReserveBytes(state));
        long storage = Nonnegative(OrdinaryStoragePolicy.ReserveBytes(state));
        long travel = Nonnegative(FactionTravelPolicy.ReserveBytes(state));
        long other = checked(lifecycle + wantedWorld + warrant + recovery + growth + active +
            ordinaryGrowth + crafting + storage + travel);

        // The pure interface has one aggregate existing-obligations slot. Owner
        // zero means snapshot-wide, not a real player or an exemption. Retaining
        // a zero item when the ORIGINAL functions yield zero is intentional.
        Need(other <= Capacity1228ByteBudget.WholeLimit, "legacy_obligations_exceed_whole_cap");
        List<CapacityLegacyReserve> items = [new(0, "other-existing", other)];
        foreach (uint id in state.CombatTestWorld!.Players.Keys.OrderBy(id => id))
        {
            if (!CombatTestService.HasReturnReservation(state, id)) continue;
            // All actual field owners count: passive-selected, unselected and
            // already-closed owners alike. Only an actual original return to
            // map100 removes this independent physical storage obligation.
            items.Add(new(id, "combat-return", CombatTestService.ReturnSnapshotReserveBytes));
        }
        long fieldOwners = items.Count - 1L;
        long originalReturn = Nonnegative(CombatTestService.ReturnReserveBytes(state));
        long originalActorReturn = Nonnegative(CombatTestService.ReturnActorReserveBytes(state));
        Need(CombatTestService.ReturnSnapshotReserveBytes == 16 * 1024 &&
            CombatTestService.ReturnActorGrowthBytes == 512 &&
            originalReturn == checked(fieldOwners * CombatTestService.ReturnSnapshotReserveBytes) &&
            originalActorReturn == checked(fieldOwners * CombatTestService.ReturnActorGrowthBytes),
            "original_return_set");

        // Actor capacity is a separate original 2 MiB domain, not additional
        // whole-snapshot bytes. This original helper retains every subsystem's
        // actor obligation as well as the 512-byte reserve for each field owner.
        Need(OnlineSnapshotCapacity.CanAdmitActor(state, 0), "actor_reserved_capacity");
        Need(checked((long)JsonSerializer.SerializeToUtf8Bytes(state.CombatTestWorld,
            BusinessStore.Json).Length + originalReturn) <= 2 * 1024 * 1024,
            "combat_section_reserved_capacity");

        // Deliberately do not use CanAdmit, ProtectedBytes, CanCommitStaged or
        // RequireImportRoom: their 8 MiB whole limit cannot authorize a v3 write.
        // The exact raw whole length is measured by CapacityMeasuredTicket.
        Need(CapacityMeasuredTicket.Digest(actual) == sha, "decoded_buffer_mutated");
        return new(sha, items.AsReadOnly());
    }

    // These are METHOD-DOMAIN guards, not replacement gameplay validators.
    // Missing/null containers, unrecognized reserve-controlling states, negative
    // counters and unmatched pending identities must fail before an original
    // predicate can accidentally turn corrupt data into a zero obligation.
    private static void RequireMethodDomains(OnlineState state)
    {
        Need(state.Gameplay is not null && state.Gameplay.Actors is not null,
            "gameplay_domain");
        NpcLearningService.Validate(state.Gameplay, true);
        RequireMap(state.Characters, 1000, "characters");
        RequireMap(state.AdventurePlayers, 1000, "adventure");
        RequireMap(state.WantedLifecycles, 1000, "lifecycle");
        RequireMap(state.WantedWarrants, 1000, "warrant");
        RequireMap(state.WantedRecoveries, 1000, "recovery");
        RequireMap(state.PlayerGrowth, 1000, "growth");
        RequireMap(state.ActiveSkills, 1000, "active");
        Need(state.Gameplay.Actors.Count == state.Characters.Count &&
            state.Characters.Count == state.AdventurePlayers.Count, "owner_membership");

        foreach (var (id, p) in state.AdventurePlayers)
        {
            var actor = RequireOwner(state, id, p.CharacterGeneration);
            Need(p.CharacterId == id && p.Revision is >= 1 and <= AdventureInitialPolicy.MaximumRevision &&
                actor.Map == p.Position.Map && p.Inventory is not null && p.Inventory.Items is not null &&
                p.Inventory.Equipment is not null && p.Inventory.BagSlots is not null,
                "adventure_reserve_domain");
            if (p.OrdinaryGrowth is { } ordinary)
                Need(ordinary.Receipts is { Count: >= 1 and <= 11 } && ordinary.Receipts.All(r => r is not null &&
                    r.Timer is not null) && ordinary.Receipts.Count(r => !r.Timer.Completed) ==
                        (ordinary.Receipts[^1].Timer.Completed ? 0 : 1), "ordinary_growth_reserve_domain");
            if (p.OrdinaryCrafting is { } crafting)
                Need(crafting.Receipts is not null && crafting.Receipts.Count <= OrdinaryCraftingPolicy.MaximumReceipts &&
                    crafting.Receipts.All(r => r is not null && r.Status is "pending" or "completed" or "cancelled") &&
                    crafting.Receipts.Count(r => r.Status == "pending") ==
                        (crafting.Receipts.LastOrDefault()?.Status == "pending" ? 1 : 0),
                    "craft_reserve_domain");
            if (p.Inventory.StorageSlots is { } slots)
                Need(p.OrdinaryStorage is not null && slots.Count == OrdinaryStoragePolicy.Capacity &&
                    slots.All(instance => instance >= 0 && (instance == 0 || p.Inventory.Items.ContainsKey(instance))) &&
                    p.OrdinaryStorage.Receipts is not null &&
                    p.OrdinaryStorage.Receipts.Count + slots.Count(instance => instance != 0) <= OrdinaryStoragePolicy.MaximumReceipts,
                    "storage_reserve_domain");
            else Need(p.OrdinaryStorage is null, "storage_slots_required");
            if (p.FactionTravel is { } faction)
            {
                Need(faction.Receipts is { Count: >= 1 and <= FactionTravelPolicy.MaximumReceipts } &&
                    faction.Receipts.All(r => r?.Data?.Request is not null &&
                        r.Data.Request.Action is FactionTravelContract.Depart or FactionTravelContract.Return),
                    "travel_reserve_domain");
                Need(!FactionTravelPolicy.Away(p) || faction.Receipts.Count < FactionTravelPolicy.MaximumReceipts,
                    "travel_return_receipt_room");
            }
            int reservedRevisions = checked(OrdinaryStoragePolicy.ReservedRevisions(p) + FactionTravelPolicy.ReservedRevisions(p));
            Need(p.Revision <= AdventureInitialPolicy.MaximumRevision - reservedRevisions &&
                actor.Revision <= long.MaxValue - reservedRevisions, "ordinary_terminal_revision_room");
            if (p.NoviceHunting?.Combat is { } rabbits)
            {
                Need(rabbits.Targets is not null, "rabbit_target_domain");
                foreach (var target in rabbits.Targets.Values)
                    Need(target is not null && target.Fetters is not null &&
                        target.Fetters.All(f => f is not null) && target.FetterCount == target.Fetters.Count &&
                        target.FetterCount is >= 0 and <= 96, "rabbit_fetter_domain");
            }
        }

        foreach (var (id, p) in state.WantedLifecycles)
        {
            _ = RequireOwner(state, id, p.CharacterGeneration);
            Need(p.CharacterId == id && p.Tasks is not null && p.Tasks.TryGetValue(1100, out long task) &&
                task is >= 0 and <= 2 && p.ProfileGeneration >= 1 &&
                (p.Timer500 is null || p.Timer500.State is "registered" or "running" or "cancelled" or "fired") &&
                (p.Region600 is null || p.Region600.State is "registered" or "cancelled" or "fired"),
                "lifecycle_reserve_domain");
        }
        if (state.WantedCombat is { } wanted)
        {
            Need(wanted.Entities is not null && wanted.Entities.Count <= WantedWorldService.MaximumEntities,
                "wanted_world_domain");
            foreach (var (id, entity) in wanted.Entities)
            {
                Need(entity is not null && entity.EntityId == id && id > 0 &&
                    entity.Kind is "main" or "companion" &&
                    entity.Status is "talk" or "fighting" or "dead" or "expired" &&
                    entity.EncounterId is not null &&
                    (entity.Death is null || entity.Death.State is "pending" or "dispatching" or "completed" or "failed"),
                    "wanted_entity_reserve_domain");
                _ = RequireOwner(state, entity.OwnerCharacterId, entity.OwnerCharacterGeneration);
            }
        }
        foreach (var (id, p) in state.WantedWarrants)
        {
            _ = RequireOwner(state, id, p.CharacterGeneration);
            Need(p.CharacterId == id && (p.Receipt is null || p.Receipt.Phase is "Reserved" or "NewWorldPending" or
                "NewWorldApplied" or "FightPending" or "FightApplied" or "Finished" or "Interrupted"),
                "warrant_reserve_domain");
        }
        foreach (var (id, p) in state.WantedRecoveries)
        {
            _ = RequireOwner(state, id, p.CharacterGeneration);
            Need(p.CharacterId == id && (p.Receipt is null || p.Receipt.CancelOperationId is not null &&
                p.Receipt.Phase is "Reserved" or "Cancelling" or "Cancelled" or "Cleaned" or "Returned" or "Completed" or "Blocked"),
                "recovery_reserve_domain");
        }
        foreach (var (id, p) in state.PlayerGrowth)
        {
            _ = RequireOwner(state, id, p.CharacterGeneration);
            Need(p.CharacterId == id && (p.Receipt is null || p.Receipt.Phase is "Reserved" or "ArithmeticApplied" or
                "CallbackDispatching" or "Completed" or "Blocked") &&
                (p.Timer is null || p.Timer.Phase is "Created" or "Waiting" or "Dispatching" or "Completed" or "Blocked"),
                "growth_reserve_domain");
        }
        RequireActiveDomains(state);
        RequireCombatDomains(state);
    }

    private static void RequireActiveDomains(OnlineState state)
    {
        foreach (var (id, owner) in state.ActiveSkills)
        {
            _ = RequireOwner(state, id, owner.Generation);
            Need(owner.CharacterId == id && owner.PendingCastId is not null && owner.Target is not null &&
                owner.Target.Fetters is not null && owner.Target.Fetters.All(f => f is not null) &&
                owner.Target.FetterCount == owner.Target.Fetters.Count &&
                owner.Target.FetterCount >= 0 && owner.Target.FetterCount <= (owner.Whole is null ? 2 : 96),
                "active_target_reserve_domain");
            if (owner.Whole is { } whole)
            {
                Need(whole.Casts is not null && whole.Casts.Count <= 32 && whole.Casts.All(c => c is not null &&
                    c.CastId is { Length: > 0 } && c.Status is "pending" or "completed" && c.Slots is not null &&
                    c.Slots.All(slot => slot is not null && slot.Status is "pending" or "cancelled" or "resolved" or "rejected")),
                    "whole_cast_reserve_domain");
                Need(whole.Casts.Select(c => c.CastId).Distinct(StringComparer.Ordinal).Count() == whole.Casts.Count &&
                    whole.Casts.Count(c => c.Status == "pending") == (owner.PendingCastId.Length == 0 ? 0 : 1) &&
                    (owner.PendingCastId.Length == 0 || whole.Casts.Any(c => c.CastId == owner.PendingCastId && c.Status == "pending")),
                    "whole_pending_reserve_domain");
                Need(whole.Casts.All(c => c.Status == "pending" || c.Slots.All(slot => slot.Status != "pending")),
                    "whole_terminal_slots_domain");
            }
            else
            {
                Need(owner.Casts is not null && owner.Casts.Count <= 32 && owner.Casts.All(c => c is not null &&
                    c.CastId is { Length: > 0 } && c.Status is "pending" or "resolved" or "miss" or "interrupted"),
                    "active_cast_reserve_domain");
                Need(owner.Casts.Select(c => c.CastId).Distinct(StringComparer.Ordinal).Count() == owner.Casts.Count &&
                    owner.Casts.Count(c => c.Status == "pending") == (owner.PendingCastId.Length == 0 ? 0 : 1) &&
                    (owner.PendingCastId.Length == 0 || owner.Casts.Any(c => c.CastId == owner.PendingCastId && c.Status == "pending")),
                    "active_pending_reserve_domain");
            }
        }
    }

    private static void RequireCombatDomains(OnlineState state)
    {
        Need(state.CombatTestWorld is not null && state.CombatTestWorld.CreatedUnixMs >= 0,
            "combat_world_required");
        var world = state.CombatTestWorld;
        RequireMap(world.Players, CombatTestService.MaximumPlayers, "combat_players");
        Need(state.AdventurePlayers.All(p => p.Value.Position.Map != 105 || world.Players.ContainsKey(p.Key)),
            "field_owner_membership");
        foreach (var (id, test) in world.Players)
        {
            var actor = RequireOwner(state, id, test.Generation);
            Need(state.AdventurePlayers.TryGetValue(id, out var player) && player is not null &&
                test.CharacterId == id && test.Generation == player.CharacterGeneration &&
                player.Position.Map is 100 or 105 && actor.Revision is >= 1 and <= AdventureInitialPolicy.MaximumRevision &&
                test.Receipts is { Count: >= 1 and <= CombatTestService.MaximumReceipts } &&
                test.Revision == test.Receipts.Count && player.CreatedUtc.ToUnixTimeMilliseconds() >= world.CreatedUnixMs,
                "combat_owner_revision_domain");
            HashSet<string> operations = new(StringComparer.Ordinal);
            long previousActor = 0, previousPlayer = 0, previousTest = 0, stamp = world.CreatedUnixMs;
            foreach (var receipt in test.Receipts)
            {
                Need(receipt is not null && Capacity1228Continuation.Hex(receipt.OperationId, 32) &&
                    operations.Add(receipt.OperationId) && AdventureInitialPolicy.HashValid(receipt.IntentSha256) &&
                    CombatTestService.KnownAction(receipt.Action) && receipt.AcceptedUnixMs >= stamp &&
                    receipt.AcceptedUnixMs >= player.CreatedUtc.ToUnixTimeMilliseconds() &&
                    receipt.AcceptedUnixMs <= DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() &&
                    receipt.ActorRevision > previousActor && receipt.ActorRevision <= actor.Revision &&
                    receipt.PlayerRevision > previousPlayer && receipt.PlayerRevision <= player.Revision &&
                    receipt.TestRevision == checked(previousTest + 1), "combat_receipt_domain");
                previousActor = receipt.ActorRevision; previousPlayer = receipt.PlayerRevision;
                previousTest = receipt.TestRevision; stamp = receipt.AcceptedUnixMs;
            }
            if (test.Combat is { } combat)
            {
                Need(combat.Resolutions is not null && combat.Resolutions.Count <= CombatTestService.MaximumReceipts &&
                    combat.Resolutions.All(r => r?.Intent is not null &&
                        Capacity1228Continuation.Hex(r.Intent.OperationId, 32)) &&
                    combat.Resolutions.Select(r => r.Intent.OperationId).Distinct(StringComparer.Ordinal).Count() == combat.Resolutions.Count,
                    "combat_resolution_domain");
            }
            if (CombatTestService.HasReturnReservation(state, id))
            {
                // The original mutation guard reserves actual actor/player/test
                // revision room and an original receipt. The original combat
                // executor additionally needs one resolution slot for return.
                Need(player.Position.Map == 105 && test.Combat is not null &&
                    CombatTestService.MutationCapacityCode(state, id, "travel-return").Length == 0 &&
                    test.Combat.Resolutions.Count < CombatTestService.MaximumReceipts,
                    "original_return_revision_receipt_room");
            }
        }
    }

    private static LearningActor RequireOwner(OnlineState state, uint id, int generation)
    {
        if (id == 0 || generation < 1 || !state.Characters.TryGetValue(id, out var character) ||
            character is null || character.Id != id || !state.Gameplay.Actors.TryGetValue(id, out var actor) ||
            actor is null || actor.Id != id || actor.Generation != generation)
            throw new InvalidDataException("capacity_host_legacy_owner_domain");
        return actor;
    }

    private static void RequireMap<T>(Dictionary<uint, T>? values, int maximum, string code) where T : class =>
        Need(values is not null && values.Count <= maximum && values.All(p => p.Key > 0 && p.Value is not null), code);

    private static long Nonnegative(long bytes)
    {
        Need(bytes >= 0, "negative_original_reserve");
        return bytes;
    }

    private static void Need([DoesNotReturnIf(false)] bool condition, string code)
    {
        if (!condition) throw new InvalidDataException("capacity_host_legacy_" + code);
    }
}
