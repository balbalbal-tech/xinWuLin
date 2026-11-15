using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.BusinessHost.OrdinaryProgression;
using Jianxia2.BusinessHost.StarterStory;
namespace Jianxia2.BusinessHost.Quest283Transactions;

internal sealed class StoredQuest283
{
    [JsonRequired] public int Version { get; set; } = 1;
    [JsonRequired] public string PolicyId { get; set; } = Quest283Policy.Id;
    [JsonRequired] public string SourcePrizeSha256 { get; set; } = Quest283Admission.SourcePrizeSha256;
    [JsonRequired] public int MainTaskSlB { get; set; } = 1;
    [JsonRequired] public StoredQuest283Receipt Acceptance { get; set; } = new();
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public StoredQuest283Receipt? Completion { get; set; }
}
internal sealed class StoredQuest283Receipt
{
    [JsonRequired] public Quest283ReceiptData Data { get; set; } = null!;
    [JsonRequired] public string Sha256 { get; set; } = "";
}
internal sealed record Quest283ReceiptData(
    [property: JsonRequired] string Action,
    [property: JsonRequired] Quest283Request Request,
    [property: JsonRequired] long UnixMs,
    [property: JsonRequired] long ActorRevision,
    [property: JsonRequired] long PlayerRevision,
    [property: JsonRequired] long ExperienceBefore,
    [property: JsonRequired] long ExperienceAfter,
    [property: JsonRequired] int Level,
    [property: JsonRequired] long Potential,
    [property: JsonRequired] int GrowthCount,
    [property: JsonRequired] string GrowthSha256,
    [property: JsonRequired] string Completion282Sha256,
    [property: JsonRequired] string ParentReceiptSha256);

internal static class Quest283Policy
{
    internal const string Id = "new-quest283-sequential-ordinary-whole-transaction-v1";
    internal const int Task = 283;
    internal const long CompletionMask = 8;
    internal static string ReceiptHash(Quest283ReceiptData data) => AdventureInitialPolicy.Digest(JsonSerializer.Serialize(data, BusinessStore.Json));
    internal static StoredQuest283Receipt Receipt(Quest283ReceiptData data) => new() { Data = data, Sha256 = ReceiptHash(data) };
    internal static string Completion282Hash(StoredAdventurePlayer p) =>
        AdventureInitialPolicy.Digest(JsonSerializer.Serialize(p.NoviceHunting!.Completions[282], BusinessStore.Json));
    internal static void Validate(OnlineState state)
    {
        foreach (var (id, p) in state.AdventurePlayers)
        {
            if (p.Quest283 is not { } q) continue;
            var a = state.Gameplay.Actors[id];
            if (q.Version != 1 || q.PolicyId != Id || q.SourcePrizeSha256 != Quest283Admission.SourcePrizeSha256 ||
                q.MainTaskSlB != 1 || q.Acceptance?.Data is not { } accepted ||
                !AdventureInitialPolicy.ProfileValid(p) || p.Gender != "male" || p.Route != 0 || p.MaxHp != AdventureInitialPolicy.InitialHp ||
                a.Level is < 1 or > OrdinaryGrowthPolicy.MaximumLevel || a.Level != (p.OrdinaryGrowth?.Receipts.Count ?? 0) + 1 ||
                a.Potential != (p.OrdinaryGrowth?.Receipts.Sum(r => r.PotentialGain) ?? 0) ||
                state.Characters[id].ProvenanceKind != AdventureInitialPolicy.ProvenanceKind ||
                p.NoviceHunting?.Completions.ContainsKey(282) != true || p.Tasks[3359] != 21 ||
                !Quest283SkillCompatibility.OwnerSupported(state,id))
                throw new InvalidDataException("quest283_schema");
            CheckReceipt(q.Acceptance, "accept", "", p, a.Revision);
            if (accepted.Request.ExpectedPlayerRevision < p.NoviceHunting.Completions[282].Revision)
                throw new InvalidDataException("quest283_accept_before282");
            var completed = q.Completion?.Data;
            if (q.Completion is not null && completed is null) throw new InvalidDataException("quest283_completion_receipt_missing");
            int active = Enumerable.Range(2968, 10).Count(slot => p.Tasks[slot] == Task);
            if (completed is null)
            {
                if (active != 1 || (p.Tasks[3017] & CompletionMask) != 0 || p.Sect != 0 || p.OrdinaryProgression is not null)
                    throw new InvalidDataException("quest283_acceptance_partial");
            }
            else
            {
                CheckReceipt(q.Completion!, "finish", q.Acceptance.Sha256, p, a.Revision);
                if (active != 0 || (p.Tasks[3017] & CompletionMask) == 0 || p.Sect != 1 ||
                    completed.Request.RequestId == accepted.Request.RequestId || completed.UnixMs < accepted.UnixMs ||
                    completed.Request.ExpectedActorRevision < accepted.ActorRevision ||
                    completed.Request.ExpectedPlayerRevision < accepted.PlayerRevision || completed.GrowthCount < accepted.GrowthCount ||
                    p.OrdinaryProgression is not { Version: OrdinaryProgressionPolicy.Quest283Version } m ||
                    m.RequestId != completed.Request.RequestId || m.Generation != completed.Request.Generation ||
                    m.ExpectedActorRevision != completed.Request.ExpectedActorRevision || m.ExpectedPlayerRevision != completed.Request.ExpectedPlayerRevision ||
                    m.AcceptedUnixMs != completed.UnixMs || m.HistoricalReceiptCount != completed.GrowthCount ||
                    m.HistoricalReceiptsSha256 != completed.GrowthSha256 || m.EarnedPotentialAtAdoption != completed.Potential)
                    throw new InvalidDataException("quest283_completion_partial");
            }
            var history = p.OrdinaryGrowth?.Receipts ?? [];
            foreach (var r in history.Skip(accepted.GrowthCount))
                if (r.ExpectedActorRevision < accepted.ActorRevision || r.ExpectedPlayerRevision < accepted.PlayerRevision || r.AcceptedUnixMs < accepted.UnixMs)
                    throw new InvalidDataException("quest283_future_growth_fence");
            ValidateExperienceTail(p, accepted, completed);
            Quest283SkillCompatibility.ValidateLessonOrder(state,p);
        }
    }
    private static void CheckReceipt(StoredQuest283Receipt receipt, string action, string parent,
        StoredAdventurePlayer p, long actorRevision)
    {
        if (receipt?.Data is not { } r || r.Action != action || !AdventureInitialPolicy.HashValid(receipt.Sha256) ||
            ReceiptHash(r) != receipt.Sha256 || r.Request is not { } request ||
            !OrdinaryGrowthPolicy.RequestValid(request.RequestId) || request.Generation != p.CharacterGeneration ||
            request.HostIntentSha256 is not null && !AdventureInitialPolicy.HashValid(request.HostIntentSha256) ||
            request.ExpectedActorRevision < 1 || request.ExpectedActorRevision == long.MaxValue ||
            request.ExpectedPlayerRevision < 1 || request.ExpectedPlayerRevision >= AdventureInitialPolicy.MaximumRevision ||
            r.ActorRevision != request.ExpectedActorRevision + 1 || r.ActorRevision > actorRevision ||
            r.PlayerRevision != request.ExpectedPlayerRevision + 1 || r.PlayerRevision > p.Revision ||
            r.UnixMs < p.CreatedUtc.ToUnixTimeMilliseconds() || r.UnixMs > DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() ||
            r.ExperienceBefore is < 0 or > StarterStoryPolicy.ExperienceCap ||
            r.ExperienceAfter != (action == "accept" ? r.ExperienceBefore : StarterStoryPolicy.AwardExperience(r.ExperienceBefore, 500)) ||
            r.Level is < 1 or > 12 || r.GrowthCount != r.Level - 1 || r.ParentReceiptSha256 != parent ||
            r.Completion282Sha256 != Completion282Hash(p))
            throw new InvalidDataException("quest283_receipt_schema");
        long loafInstance = p.NoviceHunting!.Completions[282].Consumed.Single().InstanceId;
        if (r.UnixMs < p.OrdinaryCrafting!.Receipts.Single(c => c.Status == "completed" && c.ItemInstanceId == loafInstance).TerminalUnixMs)
            throw new InvalidDataException("quest283_before_required_craft");
        var history = p.OrdinaryGrowth?.Receipts ?? [];
        if (r.GrowthCount > history.Count || r.Potential != history.Take(r.GrowthCount).Sum(g => g.PotentialGain) ||
            r.GrowthSha256 != OrdinaryProgressionPolicy.HistoryDigest(history.Take(r.GrowthCount)))
            throw new InvalidDataException("quest283_growth_history");
        foreach (var g in history.Take(r.GrowthCount))
            if (!g.Timer.Completed || g.Timer.CompletedActorRevision > request.ExpectedActorRevision ||
                g.Timer.CompletedPlayerRevision > request.ExpectedPlayerRevision || g.Timer.CompletedUnixMs > r.UnixMs)
                throw new InvalidDataException("quest283_growth_history_fence");
        foreach (var g in history.Skip(r.GrowthCount))
            if (g.ExpectedActorRevision < r.ActorRevision || g.ExpectedPlayerRevision < r.PlayerRevision || g.AcceptedUnixMs < r.UnixMs)
                throw new InvalidDataException("quest283_growth_after_receipt_fence");
    }
    // NEW bounded post282 EXP domain. Real later rabbit deaths and manual growth
    // are retained; another EXP source needs its own real event adapter here.
    // Unkeyed consistency only, not whole-file rewrite protection or GS signing.
    private static void ValidateExperienceTail(StoredAdventurePlayer p, Quest283ReceiptData accept, Quest283ReceiptData? finish)
    {
        List<(long Revision, long? Before, long? After, long Cost)> events = [];
        foreach(var h in OrdinaryPractice.OrdinaryPracticePolicy.Deaths(p).Where(h=>h.ExpectedPlayerRevision>=accept.PlayerRevision))events.Add((checked(h.ExpectedPlayerRevision+1),h.ExperienceBefore,h.ExperienceAfter,0));
        if(p.Ordinary35Upgrade is{} upgrade&&upgrade.ExpectedPlayerRevision>=accept.PlayerRevision)
            events.Add((checked(upgrade.ExpectedPlayerRevision+1),upgrade.ExperienceBefore,upgrade.ExperienceAfter,0));
        if(p.Ordinary36Upgrade is{} upgrade36&&upgrade36.ExpectedPlayerRevision>=accept.PlayerRevision)
            events.Add((checked(upgrade36.ExpectedPlayerRevision+1),upgrade36.ExperienceBefore,upgrade36.ExperienceAfter,0));
        foreach (var g in (p.OrdinaryGrowth?.Receipts ?? []).Skip(accept.GrowthCount))
            events.Add((checked(g.ExpectedPlayerRevision + 1), null, null, g.Cost));
        foreach (var rabbit in p.NoviceHunting!.Rabbits.Where(r => r.DeathRevision > accept.PlayerRevision))
            events.Add((rabbit.DeathRevision, rabbit.ExperienceBefore, rabbit.ExperienceAfter, 0));
        if (finish is not null) events.Add((finish.PlayerRevision, finish.ExperienceBefore, finish.ExperienceAfter, 0));
        // Exact separately validated293 completion; acceptance creates no XP event.
        if (p.Quest293?.Completion?.Data is { } successor)
            events.Add((successor.PlayerRevision, successor.ExperienceBefore, successor.ExperienceAfter, 0));
        if(p.Quest294?.Completion?.Data is { } successor294)
            events.Add((successor294.PlayerRevision,successor294.ExperienceBefore,successor294.ExperienceAfter,0));
        if(p.Quest295?.Completion?.Data is { } successor295)
            events.Add((successor295.PlayerRevision,successor295.ExperienceBefore,successor295.ExperienceAfter,0));
        if (events.Any(e => e.Revision <= accept.PlayerRevision || e.Revision > p.Revision) || events.Select(e => e.Revision).Distinct().Count() != events.Count)
            throw new InvalidDataException("quest283_experience_event_order");
        long expected = accept.ExperienceAfter;
        var observed=p.Quest293?.Acceptance.Data;
        var checkpoint=new Quest293Transactions.Quest293BalanceCheckpoint(observed is null?null:
            (observed.PlayerRevision,observed.ExperienceBefore,observed.ExperienceAfter),accept.PlayerRevision,p.Revision);
        var observed294=p.Quest294?.Acceptance.Data;
        var checkpoint294=new Quest294Transactions.Quest294BalanceCheckpoint(observed294 is null?null:(observed294.PlayerRevision,observed294.ExperienceBefore,observed294.ExperienceAfter),accept.PlayerRevision,p.Revision);
        var observed295=p.Quest295?.Acceptance.Data;
        var checkpoint295=new Quest295Transactions.Quest295BalanceCheckpoint(observed295 is null?null:(observed295.PlayerRevision,observed295.ExperienceBefore,observed295.ExperienceAfter),accept.PlayerRevision,p.Revision);
        foreach (var e in events.OrderBy(e => e.Revision))
        {
            checkpoint.Before(e.Revision,expected);
            checkpoint294.Before(e.Revision,expected);
            checkpoint295.Before(e.Revision,expected);
            if (e.Before is { } before && before != expected) throw new InvalidDataException("quest283_experience_chain");
            expected = e.After ?? checked(expected - e.Cost);
            if (expected < 0) throw new InvalidDataException("quest283_experience_insufficient");
        }
        checkpoint.Complete(expected);
        checkpoint294.Complete(expected);
        checkpoint295.Complete(expected);
        if (p.Experience != expected) throw new InvalidDataException("quest283_experience_tail");
    }
}
