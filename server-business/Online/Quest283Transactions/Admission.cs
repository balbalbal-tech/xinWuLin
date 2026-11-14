using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.BusinessHost.OrdinaryProgression;
using Jianxia2.BusinessHost.StarterStory;

namespace Jianxia2.BusinessHost.Quest283Transactions;

internal sealed record Quest283Request(string RequestId, int Generation, long ExpectedActorRevision, long ExpectedPlayerRevision)
{
    // Optional registration binding. Null is omitted to preserve the exact old
    // internal request serialization and every existing receipt/prefix digest.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyOrder(100)] public string? HostIntentSha256 { get; init; }
}
internal sealed record Quest283PrerequisiteResult(bool Ready, string Code, PreparedQuest283Prerequisites? Prepared = null);

// An immutable, short-lived input to the future SAME whole-store transaction.
// This is neither a source receipt nor a permission/token to execute a reward.
// It deliberately carries no mutable player, inventory or receipt references.
internal sealed class PreparedQuest283Prerequisites
{
    internal uint CharacterId { get; }
    internal Quest283Request Request { get; }
    internal string BeforeSha256 { get; }
    internal string Completion282Sha256 { get; }
    internal string GrowthHistorySha256 { get; }
    internal int GrowthReceiptCount { get; }
    internal long Potential { get; }
    internal long PreparedUnixMs { get; }
    internal long NextActorRevision { get; }
    internal long NextPlayerRevision { get; }
    internal bool ProductionAdmission => false;

    internal PreparedQuest283Prerequisites(uint id, Quest283Request request, string before, string completion,
        string history, int count, long potential, long now)
    {
        CharacterId = id; Request = request; BeforeSha256 = before; Completion282Sha256 = completion;
        GrowthHistorySha256 = history; GrowthReceiptCount = count; Potential = potential; PreparedUnixMs = now;
        NextActorRevision = checked(request.ExpectedActorRevision + 1);
        NextPlayerRevision = checked(request.ExpectedPlayerRevision + 1);
    }

    // The transaction owner must call this under its host gate immediately before
    // staging, and bind BeforeSha256 to WritePreparedWholeTransition. It must also
    // recheck authenticated selected ownership, saved/movement/interaction gates,
    // and authoritative NPC contact. A successful read-only preparation provides
    // NONE of that live authority and must never be exposed as a wire command.
    internal void RequireUnchanged(BusinessStore store)
    {
        Quest283Admission.RequireStoreAvailable(store);
        if (Quest283Admission.Fingerprint(store.State) != BeforeSha256)
            throw new InvalidOperationException("quest283_preimage_stale");
    }
}

// Read-only infrastructure. The separate optional Host registration owns every
// live permission check; preparation itself grants no NPC or write authority.
// Unlike Detached283Transition, every accepted input is actual OnlineState and
// passes the complete BusinessStore validators, including real282 consumption.
internal static class Quest283Admission
{
    internal const string PolicyId = "new-quest283-ordinary-completed282-prerequisites-v1";
    internal const string SourceCommit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    internal const string SourcePrizeSha256 = OrdinaryProgressionPolicy.SourceSha256;

    // Literal condition347 OR condition302 only. The rest of original283's
    // predicate and runtime contact are NOT represented by this one boolean.
    internal static bool SourceLevelOrCompleted282(int level, int rebirthCount, bool completed282) =>
        checked((long)rebirthCount * 100 + level) >= 10 || completed282;
    internal static string Fingerprint(OnlineState state) =>
        AdventureInitialPolicy.Digest(JsonSerializer.Serialize(state, BusinessStore.Json));

    internal static void RequireStoreAvailable(BusinessStore store)
    {
        if (store.WholeTransitionUnpublished || store.SecondLessonUnpublished)
            throw new InvalidOperationException("quest283_cold_reload_required");
        if (store.HasPreparedWholeHold || store.PendingWantedMapEntry is not null)
            throw new InvalidOperationException("quest283_store_transition_pending");
    }

    // No supplied level, potential, EXP, completion bit or synthetic conversion.
    // Non-authoritative views must never be used to create this preparation.
    internal static Quest283PrerequisiteResult PrepareAccept(BusinessStore store, uint characterId,
        Quest283Request request, long now)
    {
        try
        {
            RequireStoreAvailable(store);
            if (request is null || !OrdinaryGrowthPolicy.RequestValid(request.RequestId) || request.Generation < 1 ||
                request.ExpectedActorRevision < 1 || request.ExpectedPlayerRevision < 1 ||
                request.HostIntentSha256 is not null && !AdventureInitialPolicy.HashValid(request.HostIntentSha256))
                return Reject("quest283_request_invalid");
            var state = store.State;
            BusinessStore.Validate(state);
            if (!state.Characters.TryGetValue(characterId, out var owner) ||
                owner.ProvenanceKind != AdventureInitialPolicy.ProvenanceKind ||
                !state.AdventurePlayers.TryGetValue(characterId, out var p) ||
                !state.Gameplay.Actors.TryGetValue(characterId, out var a))
                return Reject("quest283_ordinary_origin_required");
            if (p.CharacterGeneration != request.Generation || a.Generation != request.Generation)
                return Reject("quest283_generation_stale");
            if (p.Revision != request.ExpectedPlayerRevision || a.Revision != request.ExpectedActorRevision)
                return Reject("quest283_revision_stale");
            if (p.Revision >= AdventureInitialPolicy.MaximumRevision || a.Revision == long.MaxValue)
                return Reject("quest283_revision_exhausted");
            if (!AdventureInitialPolicy.ProfileValid(p) || p.Gender != "male" || p.Sect != 0 || p.Route != 0 ||
                p.OrdinaryProgression is not null || p.MaxHp != AdventureInitialPolicy.InitialHp ||
                !OrdinaryProgressionPolicy.GrowthProfileValid(p) || !Quest283SkillCompatibility.OwnerSupported(state,characterId))
                return Reject("quest283_profile_unsupported");
            if (p.Hp <= 0 || p.Position.Map != 100 || a.Map != 100 || a.Travel is not { FightState: 0 } || a.Level is < 1 or > 12)
                return Reject("quest283_actor_unavailable");
            if (!Quest283SkillCompatibility.PersistedIdle(state,characterId)) return Reject("quest283_skill_pending");
            if (now < Quest283SkillCompatibility.LatestCompatibleTime(state,characterId)) return Reject("quest283_clock_unsupported");
            if (p.OrdinaryGrowth is null && (a.Level != 1 || a.Potential != 0))
                return Reject("quest283_growth_history_required");
            var receipts = p.OrdinaryGrowth?.Receipts;
            if (receipts?.Any(r => !r.Timer.Completed) == true)
                return Reject("quest283_growth_timer_pending");
            if ((OrdinaryCraftingPolicy.Pending(p) is not null || Jianxia2.BusinessHost.OrdinaryCrafting.OrdinaryCraftingRestHistory.Pending(p) is not null))
                return Reject("quest283_craft_pending");
            if (now < p.CreatedUtc.ToUnixTimeMilliseconds() || now > DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() ||
                receipts?.Any(r => r.Timer.CompletedUnixMs > now) == true ||
                (p.OrdinaryCrafting?.Receipts.Any(r => r.TerminalUnixMs > now) == true || Jianxia2.BusinessHost.OrdinaryCrafting.OrdinaryCraftingRestHistory.Times(p).Any(t=>t>now)))
                return Reject("quest283_clock_unsupported");
            // NEW supported subdomain: real sequential ordinary male261–282.
            // Level10 alone satisfies the source disjunction, but is insufficient
            // here. Never fabricate missing tasks or growth history to bridge it.
            if (p.NoviceHunting?.Completions.TryGetValue(282, out var completion) != true ||
                (p.Tasks.GetValueOrDefault(3017) & 4L) == 0 || p.Tasks[3359] != 20)
                return Reject("quest283_completed282_required");
            if (Enumerable.Range(2968, 10).Any(slot => p.Tasks[slot] != 0))
                return Reject("quest283_active_task_conflict");
            if (p.Inventory.FreeCells < StarterStoryPolicy.RequiredFreeCells ||
                p.Inventory.MaximumWeight - p.Inventory.CurrentWeight < StarterStoryPolicy.RequiredWeight)
                return Reject("quest283_inventory_reserve");
            if (!SourceLevelOrCompleted282(a.Level, 0, true))
                return Reject("quest283_source_disjunction_failed");
            // Empty actual history is hashed as [] and stays null in OnlineState.
            // No version2 profile call, automatic level change or manufactured
            // receipt is used to make the future faction stage appear eligible.
            var history = receipts ?? [];
            return new(true, "", new(characterId, request, Fingerprint(state),
                AdventureInitialPolicy.Digest(JsonSerializer.Serialize(completion, BusinessStore.Json)),
                OrdinaryProgressionPolicy.HistoryDigest(history), history.Count, a.Potential!.Value, now));
        }
        catch (InvalidOperationException e) when (e.Message is "quest283_cold_reload_required" or "quest283_store_transition_pending")
        { return Reject(e.Message); }
        catch (Exception e) when (e is InvalidDataException or JsonException or OverflowException)
        { return Reject("quest283_state_invalid"); }
    }
    private static Quest283PrerequisiteResult Reject(string code) => new(false, code);
}
