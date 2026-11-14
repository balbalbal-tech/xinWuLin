using System.Collections.Immutable;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.BusinessHost.Quest283Transactions;
using Jianxia2.BusinessHost.StarterStory;

namespace Jianxia2.BusinessHost.Quest293Planning;

internal sealed record Quest293PlanRequest(string PlanId, int Generation, long ExpectedActorRevision, long ExpectedPlayerRevision);
internal sealed record Quest293PlanResult(bool Prepared, string Code, PreparedQuest293Flow? Plan = null);
internal sealed record Quest293TaskWrite(int Variable, bool ExistedBefore, long Before, long After, string Source);
internal sealed record Quest293StagePreview(string Phase, string RequiredNpc,
    long ExpectedActorRevision, long ExpectedPlayerRevision, long NextActorRevision, long NextPlayerRevision,
    ImmutableArray<Quest293TaskWrite> TaskWrites, long ExperienceBefore, long RequestedExperience,
    long ExperienceAfter, ImmutableSortedDictionary<int, long> ProposedTasks);

// A two-phase READ-ONLY plan derived from a fully validated current store. It is
// neither an accepted293 receipt nor a staged OnlineState. The completion preview
// assumes no intervening state changes. Runtime admission and commits stay closed.
internal sealed class PreparedQuest293Flow
{
    internal const string PolicyId = "new-quest293-readonly-source-flow-plan-v1";
    internal uint CharacterId { get; }
    internal Quest293PlanRequest Request { get; }
    internal string BeforeSha256 { get; }
    internal string Completed283ReceiptSha256 { get; }
    internal string SourceDigest { get; }
    internal int ObservedFreeCells { get; }
    internal long ObservedRemainingWeight { get; }
    internal int ReturnRevisionReserve { get; }
    internal Quest293StagePreview Acceptance { get; }
    internal Quest293StagePreview Completion { get; }
    internal string PlanSha256 { get; }
    internal bool ProductionAdmission => false;
    internal static readonly ImmutableArray<string> MissingRuntimeDependencies =
    [
        "Quest293 accepted/completed receipt schema and full BusinessStore validators",
        "Quest283 EXP-tail compatibility for source reward246 and all intervening real events",
        "Authenticated selected owner and authoritative Xuanci/Xuanming contact at each phase",
        "Actual293 durable whole-transition replacement, in-place publication and cold replay",
        "Runtime inventory reserve, timer, interaction, capacity and identity fences at each phase",
        "Source-bound Xuanming GS spawn/contact and client target/dialog integration"
    ];

    private PreparedQuest293Flow(uint id, Quest293PlanRequest request, string before, string receipt,
        string source, int cells, long weight, int returnReserve, Quest293StagePreview accept, Quest293StagePreview finish)
    {
        CharacterId = id; Request = request; BeforeSha256 = before; Completed283ReceiptSha256 = receipt;
        SourceDigest = source; ObservedFreeCells = cells; ObservedRemainingWeight = weight;
        ReturnRevisionReserve = returnReserve;
        Acceptance = accept; Completion = finish;
        PlanSha256 = Quest293SourceCatalog.Hash(JsonSerializer.SerializeToUtf8Bytes(new
        { PolicyId, CharacterId, Request, BeforeSha256, Completed283ReceiptSha256, SourceDigest,
            ObservedFreeCells, ObservedRemainingWeight, ReturnRevisionReserve, Acceptance, Completion }));
    }

    internal static void RequireProductionAdmission() => throw new InvalidOperationException("quest293_production_admission_closed");

    // Only this entry point creates plans. No completed283 boolean, supplied
    // balance, inventory facts, receipt digest or fake accepted293 state is taken.
    internal static Quest293PlanResult Prepare(BusinessStore store, Quest293SourceCatalog source,
        uint characterId, Quest293PlanRequest request)
    {
        if (request is null || !OrdinaryGrowthPolicy.RequestValid(request.PlanId) || request.Generation <= 0 ||
            request.ExpectedActorRevision < 1 || request.ExpectedPlayerRevision < 1)
            return Deny("quest293_request_invalid");
        try
        {
            RequireAvailable(store);
            BusinessStore.Validate(store.State);
            var state = store.State;
            if (!state.Characters.TryGetValue(characterId, out var c) ||
                c.ProvenanceKind != AdventureInitialPolicy.ProvenanceKind ||
                !state.AdventurePlayers.TryGetValue(characterId, out var p) ||
                !state.Gameplay.Actors.TryGetValue(characterId, out var a))
                return Deny("quest293_ordinary_origin_required");
            if (request.Generation != p.CharacterGeneration || request.Generation != a.Generation)
                return Deny("quest293_generation_stale");
            if (request.ExpectedActorRevision != a.Revision || request.ExpectedPlayerRevision != p.Revision)
                return Deny("quest293_revision_stale");
            // NEW budget: two separate future transactions each own one
            // revision, while an existing Away journey must retain its actual
            // FactionTravel return reserve. Do not hard-code that contract.
            int returnReserve = FactionTravelPolicy.ReservedRevisions(p);
            if (!RevisionBudgetAvailable(a.Revision, p.Revision, returnReserve))
                return Deny("quest293_revision_exhausted");
            if (p.Quest283?.Completion is not { } completed ||
                !Quest293SourceCatalog.SourceCompletionPredicate(p.Tasks.GetValueOrDefault(3017)))
                return Deny("quest293_completed283_receipt_required");
            // NEW supported origin is completed ordinary sequential283. Source
            // condition305 itself imposes neither a current level nor a route.
            if (p.Sect != 1 || p.Route != 0) return Deny("quest293_profile_unsupported");
            if ((p.Tasks.GetValueOrDefault(3017) & Quest293SourceCatalog.CompletionMask) != 0)
                return Deny("quest293_already_completed");
            if (Enumerable.Range(2968, 10).Any(slot => p.Tasks[slot] != 0))
                return Deny("quest293_active_task_conflict");
            if (Enumerable.Range(2978, 30).Any(slot => p.Tasks[slot] != 0))
                return Deny("quest293_auxiliary_state_unsupported");
            if (p.Tasks.GetValueOrDefault(3360) != 0)
                return Deny("quest293_counter_origin_unsupported");
            if (p.OrdinaryGrowth?.Receipts.Any(g => !g.Timer.Completed) == true ||
                (OrdinaryCraftingPolicy.Pending(p) is not null || Jianxia2.BusinessHost.OrdinaryCrafting.OrdinaryCraftingRestHistory.Pending(p) is not null) || !Quest283SkillCompatibility.PersistedIdle(state, characterId))
                return Deny("quest293_pending_activity");
            int cells = p.Inventory.FreeCells;
            long weight = checked((long)p.Inventory.MaximumWeight - p.Inventory.CurrentWeight);
            if (!Quest293SourceCatalog.SourceReserveSatisfied(cells, weight))
                return Deny("quest293_inventory_reserve");
            string before = Quest283Admission.Fingerprint(state);
            var acceptedTasks = p.Tasks.ToImmutableSortedDictionary().ToBuilder();
            var acceptWrites = ImmutableArray.CreateBuilder<Quest293TaskWrite>();
            int activeSlot = Enumerable.Range(2968, 10).First(slot => p.Tasks[slot] == 0);
            Write(acceptedTasks, acceptWrites, 3017, p.Tasks[3017] & ~Quest293SourceCatalog.CompletionMask, "gtask_data.lua:169-174");
            Write(acceptedTasks, acceptWrites, activeSlot, Quest293SourceCatalog.TaskId, "gtask_data.lua:169-174");
            Write(acceptedTasks, acceptWrites, 3360, 1, "gtask_prize.txt:188;gtask_head.lua:1713-1722");
            var acceptance = new Quest293StagePreview("accept-preview", Quest293SourceCatalog.FromNpc,
                a.Revision, p.Revision, checked(a.Revision + 1), checked(p.Revision + 1),
                acceptWrites.ToImmutable(), p.Experience, 0, p.Experience, acceptedTasks.ToImmutable());

            var finishedTasks = acceptance.ProposedTasks.ToBuilder();
            var finishWrites = ImmutableArray.CreateBuilder<Quest293TaskWrite>();
            for (int offset = 0; offset <= 30; offset += 10)
                Write(finishedTasks, finishWrites, activeSlot + offset, 0, "gtask_data.lua:187-206");
            Write(finishedTasks, finishWrites, 3017, finishedTasks[3017] | Quest293SourceCatalog.CompletionMask, "gtask_data.lua:187-206");
            var completion = new Quest293StagePreview("finish-preview", Quest293SourceCatalog.ToNpc,
                acceptance.NextActorRevision, acceptance.NextPlayerRevision, checked(a.Revision + 2), checked(p.Revision + 2),
                finishWrites.ToImmutable(), p.Experience, Quest293SourceCatalog.RequestedExperience,
                // NEW reconstruction balance cap, NOT claimed as native GS cap.
                StarterStoryPolicy.AwardExperience(p.Experience, Quest293SourceCatalog.RequestedExperience), finishedTasks.ToImmutable());
            var plan = new PreparedQuest293Flow(characterId, request, before, completed.Sha256,
                source.SourceDigest, cells, weight, returnReserve, acceptance, completion);
            RequireAvailable(store);
            if (before != Quest283Admission.Fingerprint(store.State)) return Deny("quest293_preimage_stale");
            return new(true, "", plan);
        }
        catch (Exception e) when (e is InvalidDataException or JsonException or OverflowException or KeyNotFoundException)
        { return Deny("quest293_state_invalid"); }
        catch (InvalidOperationException e) when (e.Message is "quest293_cold_reload_required" or "quest293_transition_pending")
        { return Deny(e.Message); }
    }

    // Same-value cold recovery may revalidate this preview; no live object
    // identity or session authority is conferred. Actual commit remains closed.
    internal string Revalidate(BusinessStore store, Quest293SourceCatalog source)
    {
        var current = Prepare(store, source, CharacterId, Request);
        if (!current.Prepared) return current.Code;
        return current.Plan!.PlanSha256 == PlanSha256 ? "" : "quest293_preimage_stale";
    }

    // Arithmetic helper only, not a player-admission API. Tests call this with
    // explicit extreme values without manufacturing any earned quest history.
    internal static bool RevisionBudgetAvailable(long actorRevision, long playerRevision, int returnReserve)
    {
        if (actorRevision < 1 || playerRevision < 1 || returnReserve < 0) return false;
        long required = 2L + returnReserve;
        return actorRevision <= long.MaxValue - required &&
            playerRevision <= AdventureInitialPolicy.MaximumRevision - required;
    }

    private static void RequireAvailable(BusinessStore store)
    {
        // Do not invoke arbitrary host callbacks in this read-only planner. A
        // configured aggregate callback means the host must provide a future
        // guarded admission adapter; null is the explicit isolated test domain.
        if (store.WholeTransitionUnpublished || store.SecondLessonUnpublished)
            throw new InvalidOperationException("quest293_cold_reload_required");
        if (store.HasUnpublishedDurableSnapshot is not null || store.HasPreparedWholeHold || store.PendingWantedMapEntry is not null)
            throw new InvalidOperationException("quest293_transition_pending");
    }
    private static void Write(ImmutableSortedDictionary<int, long>.Builder tasks,
        ImmutableArray<Quest293TaskWrite>.Builder changes, int variable, long value, string source)
    {
        bool exists = tasks.TryGetValue(variable, out long old);
        changes.Add(new(variable, exists, old, value, source)); tasks[variable] = value;
    }
    private static Quest293PlanResult Deny(string code) => new(false, code);
}
