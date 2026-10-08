using System.Collections.Immutable;
using System.Text.Json;

namespace Jianxia2.DetachedShaolinQuest;

public readonly record struct ItemIdentity(int Genre, int Detail, int Particular);
public sealed record ShaolinFacts(int Level, int RebirthCount, int Sex, int Route, int FreeCells,
    long RemainingWeight, ImmutableDictionary<ItemIdentity, int> ItemCounts);
public enum QuestAction { Accept, Finish }
public sealed record QuestRequest(string RequestId, long CharacterId, int Generation, long ExpectedRevision,
    int TaskId, QuestAction Action, string NpcName);
public sealed record RuleReceipt(QuestRequest Request, string InputSha256, string PlanSha256);
public sealed record DetachedRuleState(long CharacterId, int Generation, long Revision,
    ImmutableSortedDictionary<int, long> Tasks, ImmutableArray<RuleReceipt> Receipts)
{
    // Test/research fixture only. No conversion from OnlineState or stored save.
    public static DetachedRuleState CreateFixture(long characterId = 1, int generation = 1, long revision = 1) =>
        new(characterId, generation, revision, Enumerable.Range(2968, 40).Concat(new[] { 3017, 3359, 3360 })
            .ToImmutableSortedDictionary(id => id, _ => 0L), ImmutableArray<RuleReceipt>.Empty);
}
public enum RuleOperationKind { TaskVariableSet, ConsumeItem, SourcePrize }
public sealed record RuleOperation(RuleOperationKind Kind, int SourceId, int SourceLine,
    string Name, ImmutableArray<string> Arguments);
public sealed record ShaolinPlan(QuestRequest Request, string InputSha256, string PlanSha256,
    DetachedRuleState ProposedRules, ImmutableArray<RuleOperation> Operations);
public sealed record PlanResult(bool Accepted, bool IsReplay, string Code, ShaolinPlan? Plan);

// A detached rule projection, deliberately separate from production save/profile
// schemas. SourcePrize operations are obligations, NEVER issued rewards. Committing
// ProposedRules alone would be incorrect; there is no production commit entrypoint.
public sealed class ShaolinRulePlanner(ShaolinSourceCatalog catalog)
{
    private static readonly ImmutableHashSet<int> TaskKeys = Enumerable.Range(2968, 40).Concat(new[] { 3017, 3359, 3360 }).ToImmutableHashSet();
    public const string PolicyId = "detached-shaolin-source-rules-v1";
    public static void RequireProductionAdmission() => throw new InvalidOperationException("shaolin_production_admission_closed");

    public PlanResult Plan(DetachedRuleState state, ShaolinFacts facts, QuestRequest request)
    {
        Validate(state, facts);
        if (!ValidRequest(request)) return Deny("request_invalid");
        if (request.CharacterId != state.CharacterId || request.Generation != state.Generation) return Deny("owner_generation_mismatch");
        // NEW deterministic retry contract for this detached projection. An exact
        // replay returns no plan/effects: it cannot issue the obligations twice.
        var receipt = state.Receipts.SingleOrDefault(r => r.Request.RequestId == request.RequestId);
        if (receipt is not null) return receipt.Request == request ? new(true, true, "", null) : Deny("request_id_conflict");
        if (request.ExpectedRevision != state.Revision) return Deny("revision_stale");
        if (state.Receipts.Length == 24) return Deny("receipt_capacity");
        if (state.Revision == long.MaxValue) return Deny("revision_exhausted");
        if (!catalog.Quests.TryGetValue(request.TaskId, out var quest)) return Deny("task_unsupported");
        if (request.NpcName != (request.Action == QuestAction.Accept ? quest.FromNpc : quest.ToNpc)) return Deny("source_npc_mismatch");
        if (facts.FreeCells < quest.RequiredCells || facts.RemainingWeight < quest.RequiredWeight) return Deny("source_room_weight");
        int activeSlot = Enumerable.Range(2968, 10).FirstOrDefault(id => state.Tasks[id] == request.TaskId);
        var operations = ImmutableArray.CreateBuilder<RuleOperation>(); var next = state.Tasks.ToBuilder();
        if (request.Action == QuestAction.Accept)
        {
            if (activeSlot != 0) return Deny("already_active");
            if (request.TaskId != 283 && state.Tasks[3360] == int.MaxValue) return Deny("task_counter_exhausted");
            if (Completed(state, request.TaskId)) return Deny("already_complete");
            if (!SourceAccepts(state, facts, request.TaskId)) return Deny("source_accept_condition");
            int freeSlot = Enumerable.Range(2968, 10).FirstOrDefault(id => state.Tasks[id] == 0);
            if (freeSlot == 0) return Deny("task_slots_full");
            // NEW fail-closed managed-projection rule: don't inherit stale trigger
            // or auxiliary values in an apparently empty source slot.
            if (new[] { 10, 20, 30 }.Any(offset => state.Tasks[freeSlot + offset] != 0)) return Deny("slot_auxiliary_dirty");
            Set(3017, state.Tasks[3017] & ~CompletionMask(request.TaskId));
            Set(freeSlot, request.TaskId);
            foreach (var prize in quest.AcceptPrizes) AddPrize(prize);
        }
        else
        {
            if (activeSlot == 0) return Deny("not_active");
            if (Completed(state, request.TaskId)) return Deny("active_completion_conflict");
            if (new[] { 10, 20, 30 }.Any(offset => state.Tasks[activeSlot + offset] != 0)) return Deny("unsupported_trigger_state");
            // NEW finite provenance guard, distinct from source Ex_Condition:
            // acceptance of any competing route quest changes 3360 from 8 to 9.
            // We explicitly never require 8 again when finishing an accepted task.
            if (request.TaskId is >= 301 and <= 303 && state.Tasks[3360] != 9) return Deny("accepted_route_counter_invalid");
            if (quest.Finish.Length != 0)
            {
                var condition = catalog.Conditions[ShaolinSourceCatalog.Parse(quest.Finish)];
                if (condition["Type"] != "Item") return Deny("finish_condition_unsupported");
                var item = new ItemIdentity(N(condition, 1), N(condition, 2), N(condition, 3)); int count = N(condition, 4);
                if (facts.ItemCounts.GetValueOrDefault(item) < count) return Deny("finish_items_missing");
                operations.Add(new(RuleOperationKind.ConsumeItem, ShaolinSourceCatalog.Parse(quest.Finish), condition.Line,
                    condition["Value_5"], ImmutableArray.Create(condition["Value_1"], condition["Value_2"], condition["Value_3"], condition["Value_4"])));
            }
            foreach (int offset in new[] { 0, 10, 20, 30 }) Set(activeSlot + offset, 0);
            Set(3017, state.Tasks[3017] | CompletionMask(request.TaskId));
            foreach (var prize in quest.FinishPrizes) AddPrize(prize);
        }
        string input = Fingerprint(state, facts);
        var ops = operations.ToImmutable();
        string planHash = ShaolinSourceCatalog.Hash(JsonSerializer.SerializeToUtf8Bytes(new { PolicyId, ShaolinSourceCatalog.ManifestSha256, request, input, operations = ops }));
        var projected = state with { Revision = checked(state.Revision + 1), Tasks = next.ToImmutable(),
            Receipts = state.Receipts.Add(new(request, input, planHash)) };
        return new(true, false, "", new(request, input, planHash, projected, ops));

        void Set(int variable, long value)
        {
            operations.Add(new(RuleOperationKind.TaskVariableSet, variable, 0, "managed-rule-projection",
                ImmutableArray.Create(next[variable].ToString(System.Globalization.CultureInfo.InvariantCulture), value.ToString(System.Globalization.CultureInfo.InvariantCulture))));
            next[variable] = value;
        }
        void AddPrize(SourcePrize prize)
        {
            operations.Add(new(RuleOperationKind.SourcePrize, prize.Id, prize.Line, prize.Kind, prize.Arguments));
            if (prize.Kind != "Tv") return;
            int variable = ShaolinSourceCatalog.Parse(prize.Arguments[0]);
            long value = ShaolinSourceCatalog.Parse(prize.Arguments[1]);
            if (variable is not (3359 or 3360)) throw new InvalidDataException("task_variable_unsupported");
            next[variable] = prize.Arguments[2].Length == 0 ? checked(next[variable] + value) : value;
        }
    }

    // Checks a prepared plan against the current authoritative projection before a
    // future host stages all its obligations. This is not durable publication.
    public bool IsFresh(ShaolinPlan plan, DetachedRuleState state, ShaolinFacts facts)
    {
        if (plan.Request.CharacterId != state.CharacterId || plan.Request.Generation != state.Generation ||
            plan.Request.ExpectedRevision != state.Revision || plan.InputSha256 != Fingerprint(state, facts)) return false;
        var recomputed = Plan(state, facts, plan.Request).Plan;
        return recomputed is not null && plan.PlanSha256 == recomputed.PlanSha256 &&
            JsonSerializer.Serialize(plan.Operations) == JsonSerializer.Serialize(recomputed.Operations) &&
            Fingerprint(plan.ProposedRules, facts) == Fingerprint(recomputed.ProposedRules, facts);
    }

    public bool SourceAccepts(DetachedRuleState state, ShaolinFacts facts, int taskId)
    {
        // This exposes the literal source predicate, not ordinary-player admission.
        // Thus completed282 may admit level9, and route99 is outside valid membership.
        return taskId switch
        {
            283 => (checked((long)facts.RebirthCount * 100 + facts.Level) >= 10 || Completed(state, 282)) &&
                !ShaolinSourceCatalog.ValidRoutes.Contains(facts.Route) && facts.Sex == 1 && state.Tasks[3359] <= 20,
            293 => Completed(state, 283),
            >= 294 and <= 300 => Completed(state, taskId - 1), // condition1 = ExTask, not literal true
            >= 301 and <= 303 => Completed(state, 300) && state.Tasks[3360] == 8,
            _ => false
        };
    }

    public static int CompletionBit(int taskId)
    {
        if (taskId is < 280 or > 310) throw new ArgumentOutOfRangeException(nameof(taskId));
        return (taskId - 1) % 31 + 1;
    }
    public static long CompletionMask(int taskId) => 1L << (CompletionBit(taskId) - 1);
    public static bool Completed(DetachedRuleState state, int taskId) => (state.Tasks[3017] & CompletionMask(taskId)) != 0;
    private static int N(SourceRow row, int index) => ShaolinSourceCatalog.Parse(row["Value_" + index]);
    private static PlanResult Deny(string code) => new(false, false, code, null);
    private static bool ValidRequest(QuestRequest r) => r is not null && r.CharacterId > 0 && r.Generation > 0 && r.ExpectedRevision > 0 &&
        Enum.IsDefined(r.Action) && r.RequestId is { Length: >= 1 and <= 64 } && r.RequestId.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_') &&
        r.NpcName is { Length: >= 1 and <= 64 };

    private static void Validate(DetachedRuleState s, ShaolinFacts f)
    {
        if (s is null || f is null || s.CharacterId <= 0 || s.Generation <= 0 || s.Revision <= 0 || s.Tasks is null ||
            !s.Tasks.Keys.ToHashSet().SetEquals(TaskKeys) || s.Tasks.Any(p => p.Value is < 0 or > int.MaxValue) || s.Tasks[3017] is < 0 or > int.MaxValue || s.Tasks[3359] is < 0 or > int.MaxValue ||
            s.Tasks[3360] is < 0 or > int.MaxValue || s.Receipts.IsDefault || s.Receipts.Length > 24 ||
            f.Level is < 1 or > 100 || f.RebirthCount is < 0 or > 7 || f.Sex is < 1 or > 2 || f.Route is < 0 or > 100 ||
            f.FreeCells is < 0 or > 64 || f.RemainingWeight < 0 || f.ItemCounts is null || f.ItemCounts.Count > 64 ||
            f.ItemCounts.Any(p => p.Key.Genre < 0 || p.Key.Detail < 0 || p.Key.Particular < 0 || p.Value is < 0 or > 1000000))
            throw new InvalidDataException("detached_rule_schema");
        var active = Enumerable.Range(2968, 10).Select(id => s.Tasks[id]).Where(id => id != 0).ToArray();
        if (active.Any(id => id is < 1 or > 1000000) || active.Distinct().Count() != active.Length ||
            active.Count(id => id is >= 301 and <= 303) > 1 ||
            s.Receipts.Any(r => r is null || !ValidRequest(r.Request) || r.Request.CharacterId != s.CharacterId || r.Request.Generation != s.Generation ||
                r.Request.ExpectedRevision >= s.Revision || !Digest(r.InputSha256) || !Digest(r.PlanSha256)) ||
            s.Receipts.Select(r => r.Request.RequestId).Distinct().Count() != s.Receipts.Length ||
            s.Receipts.Where((r, index) => r.Request.ExpectedRevision != s.Revision - s.Receipts.Length + index).Any())
            throw new InvalidDataException("detached_rule_history");
    }
    private static bool Digest(string value) => value is { Length: 64 } && value.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
    public static string Fingerprint(DetachedRuleState s, ShaolinFacts f)
    {
        Validate(s, f);
        // All unordered collections canonicalized; includes inventory projection,
        // generation, revision, both counters, all40 slots and unrelated3017 bits.
        return ShaolinSourceCatalog.Hash(JsonSerializer.SerializeToUtf8Bytes(new {
            PolicyId, ShaolinSourceCatalog.ManifestSha256, s.CharacterId, s.Generation, s.Revision,
            tasks = s.Tasks.OrderBy(p => p.Key).Select(p => new { p.Key, p.Value }), receipts = s.Receipts,
            f.Level, f.RebirthCount, f.Sex, f.Route, f.FreeCells, f.RemainingWeight,
            items = f.ItemCounts.OrderBy(p => p.Key.Genre).ThenBy(p => p.Key.Detail).ThenBy(p => p.Key.Particular)
                .Select(p => new { p.Key, p.Value })
        }));
    }
}
