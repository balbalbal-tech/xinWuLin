using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost.OrdinaryCombat;

// NEW free preparatory lesson only. No Learned entry and no cast capability.
internal sealed record ThirdLessonIntent(uint Character, int Generation, long ActorRevision,
    long PlayerRevision, string MovementSession, long PositionRevision, string MenuToken, string LearningToken);
internal sealed record StoredOrdinaryThirdLesson
{
    [JsonRequired] public int Version { get; init; } = 1;
    [JsonRequired] public string Policy { get; init; } = OrdinaryThirdLessonPolicy.Id;
    [JsonRequired] public string RequestId { get; init; } = "";
    [JsonRequired] public string RequestHash { get; init; } = "";
    [JsonRequired] public ThirdLessonIntent Intent { get; init; } = null!;
    [JsonRequired] public string CreationIdentity { get; init; } = "";
    [JsonRequired] public string SecondLessonHash { get; init; } = "";
    [JsonRequired] public string TrainingCompletionHash { get; init; } = "";
    [JsonRequired] public long LearnedUnixMs { get; init; }
    [JsonRequired] public long CombatRevision { get; init; }
    [JsonRequired] public int CompletedCastCount { get; init; }
    [JsonRequired] public AdventurePosition Position { get; init; }
    [JsonRequired] public int Hp { get; init; }
    [JsonRequired] public int Gas { get; init; }
}
internal static class OrdinaryThirdLessonPolicy
{
    internal const string Id = "NEW-ordinary39-preparatory-lesson-sidecar-v1";
    internal const int MaximumReceiptBytes = 8192;
    internal static string Hash<T>(T value) => SecondCombatLessonPolicy.Hash(value);
    private static bool Hex(string? s, int length) => s is not null && s.Length == length && s.All(char.IsAsciiHexDigit);
    internal static bool IntentValid(ThirdLessonIntent? i) => i is not null && i.Character != 0 && i.Generation > 0 &&
        i.ActorRevision > 0 && i.PlayerRevision > 0 && i.PositionRevision == i.PlayerRevision &&
        Hex(i.MovementSession,32) && Hex(i.MenuToken,64) && Hex(i.LearningToken,64);
    internal static void Validate(OnlineState state)
    {
        var lessons=state.OrdinaryThirdLessons;
        if(lessons is null)return; // Missing old field remains missing, never backfilled.
        if(lessons.Count == 0 || lessons.Count > state.AdventurePlayers.Count)throw new InvalidDataException("third_lesson_count");
        foreach(var (id,r) in lessons)
        {
            if(r is null || r.Version!=1 || r.Policy!=Id || !IntentValid(r.Intent) || r.Intent.Character!=id ||
                !OrdinaryGrowth.OrdinaryGrowthPolicy.RequestValid(r.RequestId) || !Hex(r.RequestHash,64) || r.RequestHash!=Hash(r.Intent) ||
                !state.AdventurePlayers.TryGetValue(id,out var p) || !state.Gameplay.Actors.TryGetValue(id,out var actor) ||
                !state.ActiveSkills.TryGetValue(id,out var owner) || owner.SecondLesson is not{} second ||
                !SecondCombatLessonPolicy.OwnershipValid(owner) || owner.OrdinaryTraining is null || owner.Whole is null ||
                r.Intent.Generation!=p.CharacterGeneration || r.Intent.Generation!=actor.Generation || r.Intent.Generation!=owner.Generation ||
                r.CreationIdentity!=p.PolicySha256 || r.SecondLessonHash!=Hash(second.Receipt) ||
                p.StarterTraining is not{TriggerCompleted:true,KillCount:3,Completion:not null} || r.TrainingCompletionHash!=Hash(p.StarterTraining.Completion) ||
                r.RequestId==owner.OrdinaryTraining.RequestId || r.RequestId==second.Receipt.RequestId ||
                r.Intent.ActorRevision<=second.Receipt.ExpectedActorRevision || r.Intent.PlayerRevision<=second.Receipt.ExpectedPlayerRevision ||
                r.Intent.ActorRevision>actor.Revision || r.Intent.PlayerRevision>p.Revision ||
                r.CombatRevision<second.PrefixOwner.Revision+1 || r.CombatRevision>owner.Revision ||
                r.CompletedCastCount<second.PrefixOwner.Whole!.Casts.Count || r.CompletedCastCount>owner.Whole.Casts.Count ||
                owner.Whole.Casts.Take(r.CompletedCastCount).Any(c=>c.Status!="completed" || c.CompletedMs>r.LearnedUnixMs) ||
                r.LearnedUnixMs<second.Receipt.LearnedUnixMs || r.LearnedUnixMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() ||
                r.Hp<=0 || r.Gas is <0 or >10 || !AdventureInitialPolicy.PositionDomain(r.Position) ||
                AdventureNavigation.Distance(AdventureNavigation.Project(r.Position),CityTour.CityTourContacts.Npcs.Single(n=>n.Key=="martial-teacher").Position)>AdventureNavigation.InteractionRadius ||
                System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(r,BusinessStore.Json).Length>MaximumReceiptBytes)
                throw new InvalidDataException("third_lesson_receipt");
        }
    }
    internal static void RequireRetained(OnlineState before,OnlineState after)
    {
        if(before.OrdinaryThirdLessons is not{} old)return;
        foreach(var (id,r) in old)
            if(after.OrdinaryThirdLessons is not{} next || !next.TryGetValue(id,out var kept) || Hash(r)!=Hash(kept))
                throw new InvalidDataException("third_lesson_receipt_removed_or_changed");
    }
}
