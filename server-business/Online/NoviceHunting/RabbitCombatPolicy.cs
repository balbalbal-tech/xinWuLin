using System.Security.Cryptography;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessScripts;

namespace Jianxia2.BusinessHost.NoviceHunting;

// Dormant proposal adapter. These types are NOT fields in the persisted player,
// a new NPC repository, a host endpoint, or permission to migrate a v1 save.
internal enum RabbitTargetKind { Practice = 1, OwnedNoviceRabbit = 2, TownNpc = 3, Player = 4 }
internal sealed record RabbitTargetReference(int Version, string Scope, RabbitTargetKind Kind,
    long ActorId, int ActorGeneration, uint CharacterId, int CharacterGeneration,
    long Admission279Revision, int LocalId, int TargetGeneration, int GsMap, int ClientMap);
internal sealed record RabbitPromotion(int Version, string Policy, string LegacyPrefixSha256,
    string LessonSha256, uint CharacterId, int Generation, long ActorId, long Admission279Revision,
    long PlayerRevision, long ActorRevision, long ActiveRevision, int BasicBudget,
    long FirstCastSequence, uint ProbabilitySeed, uint ByteSeed);
internal sealed record RabbitRevisionFence(long PlayerBefore, long PlayerAfter, long ActorBefore,
    long ActorAfter, long ActiveBefore, long ActiveAfter);
internal sealed record RabbitCastAuthorization(RabbitTargetReference Target, string CastId, long Sequence,
    long AcceptedMs, long AdmissionPlayerRevision, long AdmissionActorRevision, long AdmissionActiveRevision);
internal sealed record RabbitSourceReceipt(RabbitCastAuthorization Cast, int Slot, long DueMs,
    LuohanSourceRow Row, LuohanSubTrace? Selection, LuohanImpactTrace Impact)
{ public string ImpactId => $"{Cast.CastId}:{Slot}"; }
internal sealed record RabbitDeathProposal(long Revision, long ExperienceBefore, long ExperienceAfter,
    bool TailCardPresent);
internal sealed record RabbitDamageReceipt(int Version, string Policy, string Kind, string TransitionId,
    RabbitTargetReference Target, RabbitRevisionFence Revisions, long UnixMs, int HpBefore, int HpAfter,
    int Damage, long NextBasicBefore, long NextBasicAfter, long ExperienceBefore, long ExperienceAfter,
    RabbitSourceReceipt? Source, RabbitDeathProposal? Death)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public HeadgearFocus.HeadgearCombatSnapshot? HeadgearFocus {get;init;}
}

// Frozen bytes come from the existing canonical owner after the unchanged v1
// validator accepts it. Callers cannot mutate this prefix through returned data.
internal sealed class RabbitV1Prefix
{
    private readonly byte[] playerBytes, actorBytes, ownerBytes;
    internal RabbitPromotion Promotion { get; }
    private RabbitV1Prefix(StoredAdventurePlayer player, LearningActor actor, StoredActiveSkillOwner owner)
    {
        playerBytes = JsonSerializer.SerializeToUtf8Bytes(player, BusinessStore.Json);
        actorBytes = JsonSerializer.SerializeToUtf8Bytes(actor, BusinessStore.Json);
        ownerBytes = JsonSerializer.SerializeToUtf8Bytes(owner, BusinessStore.Json);
        Promotion = RabbitCombatPolicy.DescribePromotion(player, actor, owner);
    }
    internal static RabbitV1Prefix Capture(StoredAdventurePlayer player, LearningActor actor, StoredActiveSkillOwner owner)
        => new(player, actor, owner);
    internal StoredAdventurePlayer CopyPlayer() => JsonSerializer.Deserialize<StoredAdventurePlayer>(playerBytes, BusinessStore.Json)!;
    internal LearningActor CopyActor() => JsonSerializer.Deserialize<LearningActor>(actorBytes, BusinessStore.Json)!;
    internal StoredActiveSkillOwner CopyOwner() => JsonSerializer.Deserialize<StoredActiveSkillOwner>(ownerBytes, BusinessStore.Json)!;
}

// Host-issued, process-local prepare fence. It is never a persisted permission
// or a client field. Future atomic hosts must issue it from their validated,
// detached canonical graph after durable admission, under their own session gate.
internal sealed class RabbitStageContext
{
    internal object Issuer { get; }
    internal string Fingerprint { get; }
    internal RabbitStageContext(object issuer, string fingerprint) { Issuer = issuer; Fingerprint = fingerprint; }
}

internal static class RabbitCombatPolicy
{
    internal const string Scope = "new-owned-gs35-novice-rabbit-v1";
    internal const string Policy = "new-novice279-canonical-damage-v2";
    internal const string Basic = "basic-capped-v2", Skill = "gs35-impact", JiayeSkill = "gs36-impact";
    internal const int MaximumCasts = 32, MaximumBasicHits = 50, MaximumSkillImpacts = MaximumCasts * 2;
    internal const int MaximumReceipts = MaximumBasicHits + MaximumSkillImpacts;
    internal const int MaxHp = 50, GsMap = 100, ClientMap = 10025;
    // Model10025 is presentation provenance ONLY, never an original GS NPC ID.
    internal const string PresentationModel = "monster_10025", Placement = "raw-source-v1";
    internal static LuohanQaProfile Profile { get; } = OrdinaryCombatTrainingPolicy.Profile with { Policy = Scope, TargetMaxHp = MaxHp };

    private static readonly object StageIssuer = new();
    private static void Require([DoesNotReturnIf(false)] bool ok, string code) { if (!ok) throw new InvalidDataException("rabbit_v2_" + code); }
    private static string Hash<T>(T value) => Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value, BusinessStore.Json))).ToLowerInvariant();
    private static bool Complete(StoredAdventurePlayer p, int id) => (p.Tasks.GetValueOrDefault(StarterStoryPolicy.CompletionVariable(id)) & StarterStoryPolicy.CompletionMask(id)) != 0;
    private static void ValidateV1(StoredAdventurePlayer p) => NovicePolicy.Validate(p, id => Complete(p, id), id => Enumerable.Range(2968, 10).FirstOrDefault(slot => p.Tasks.GetValueOrDefault(slot) == id));
    private static void ValidateOwners(StoredAdventurePlayer p, LearningActor actor, StoredActiveSkillOwner owner)
    {
        Require(p is not null && actor is not null && owner is not null, "owners_required");
        Require(p!.CharacterId > 0 && actor!.Id == p.CharacterId && actor.Generation == p.CharacterGeneration &&
            owner!.CharacterId == p.CharacterId && owner.Generation == p.CharacterGeneration && p.CharacterGeneration > 0 &&
            p.Position.Map == GsMap && actor.Map == GsMap && actor.X == p.Position.ScriptX && actor.Y == p.Position.ScriptY &&
            p.Hp > 0 && p.Experience is >= 0 and <= StarterStoryPolicy.ExperienceCap && p.Gender == "male" && p.AppearanceId == AdventureInitialPolicy.AppearanceId, "owner_identity_map");
        Require(p.Revision >= 1 && actor.Revision >= 1 && owner.Revision >= 1 &&
            p.Revision < AdventureInitialPolicy.MaximumRevision && actor.Revision < AdventureInitialPolicy.MaximumRevision && owner.Revision < AdventureInitialPolicy.MaximumRevision, "revision_capacity");
        Require(owner.OrdinaryTraining is { } lesson && lesson.CharacterId == p.CharacterId && lesson.Generation == p.CharacterGeneration &&
            lesson.PolicyId == OrdinaryCombatTrainingPolicy.Id && lesson.CombatNamespace == OrdinaryCombatTrainingPolicy.Namespace &&
            lesson.CreationSha256 == p.PolicySha256 && AdventureInitialPolicy.HashValid(lesson.RequestSha256) &&
            lesson.ExpectedPlayerRevision < p.Revision && lesson.ExpectedActorRevision < actor.Revision &&
            owner.Policy == OrdinaryCombatTrainingPolicy.Id && owner.Whole is { } whole && OrdinaryCombatTrainingPolicy.IsProfileValid(whole.Profile) &&
            whole.Casts is not null && whole.Casts.Count <= MaximumCasts && whole.Casts.All(c => c is not null && c.Slots is not null) &&
            whole.Casts.Select(c => c.CastId).Distinct().Count() == whole.Casts.Count &&
            SecondCombatLessonPolicy.OwnershipValid(owner) &&
            OrdinaryCombatTrainingPolicy.IsResourceShapeValid(p.CombatResources), "lesson_owner");
        Require(p.NoviceHunting is { } n && n.CharacterId == p.CharacterId && n.Generation == p.CharacterGeneration &&
            n.Version == 1 && n.PolicyId == NovicePolicy.Id && n.SourceCatalogSha256 == NoviceCatalog.Sha256 &&
            n.Acceptances is not null && n.Hits is not null && n.Completions is not null && n.Acceptances.TryGetValue(279, out long admission) && admission > 0 && admission <= p.Revision &&
            n.Rabbits is { Count: NovicePolicy.RabbitCount } && n.Rabbits.All(r => r is not null) &&
            n.Rabbits.Select(r => r.Id).Order().SequenceEqual(Enumerable.Range(1, NovicePolicy.RabbitCount)) && n.Rabbits.Count(r => r.DropsTail) == 5,
            "canonical_owner");
    }
    internal static RabbitTargetReference AuthorizeTarget(StoredAdventurePlayer p, LearningActor actor, StoredActiveSkillOwner owner, int localId)
    {
        ValidateOwners(p, actor, owner);
        Require(localId is >= 1 and <= NovicePolicy.RabbitCount, "target_id");
        // Canonical position/life are deliberately read from NoviceHunting now.
        Require(AdventureNavigation.Distance(AdventureNavigation.Project(p.Position), AdventureNavigation.Project(NoviceContacts.RabbitPosition(localId))) <= 1.5, "target_range");
        Require(p.NoviceHunting!.Rabbits.Single(r => r.Id == localId).Hp is > 0 and <= MaxHp, "target_dead");
        return new(1, Scope, RabbitTargetKind.OwnedNoviceRabbit, actor.Id, actor.Generation, p.CharacterId,
            p.CharacterGeneration, p.NoviceHunting.Acceptances[279], localId, 1, GsMap, ClientMap);
    }
    internal static RabbitV1Prefix PreparePromotion(OnlineState state, uint characterId)
    {
        BusinessStore.Validate(state);
        Require(state.AdventurePlayers.TryGetValue(characterId, out var p) && state.Gameplay.Actors.TryGetValue(characterId, out _) &&
            state.ActiveSkills.TryGetValue(characterId, out _), "promotion_owner_missing");
        return PreparePromotionFromValidatedOwners(p, state.Gameplay.Actors[characterId], state.ActiveSkills[characterId]);
    }
    // Focused component seam: caller must already have run full BusinessStore
    // validation. Production entry above supplies that complete provenance check.
    internal static RabbitV1Prefix PreparePromotionFromValidatedOwners(StoredAdventurePlayer p, LearningActor actor, StoredActiveSkillOwner owner)
    {
        ValidateOwners(p, actor, owner); ValidateV1(p);
        Require(owner.PendingCastId == "" && owner.LastCastSequence is >= 0 and <= MaximumCasts, "promotion_pending_cast");
        return RabbitV1Prefix.Capture(p, actor, owner);
    }
    internal static RabbitPromotion DescribePromotion(StoredAdventurePlayer p, LearningActor actor, StoredActiveSkillOwner owner)
        => new(2, Policy, Hash(p.NoviceHunting), Hash(owner.OrdinaryTraining), p.CharacterId, p.CharacterGeneration,
            actor.Id, p.NoviceHunting!.Acceptances[279], p.Revision, actor.Revision, owner.Revision,
            MaximumBasicHits - p.NoviceHunting.Hits.Count, owner.LastCastSequence, owner.Whole!.ProbabilitySeed, owner.Whole.ByteSeed);
    private static void ValidateTarget(StoredAdventurePlayer p, LearningActor actor, StoredActiveSkillOwner owner, RabbitTargetReference target)
        => Require(target is not null && target == AuthorizeTarget(p, actor, owner, target.LocalId), "target_reference");

    internal static RabbitDamageReceipt PrepareBasic(StoredAdventurePlayer p, LearningActor actor, StoredActiveSkillOwner owner,
        RabbitV1Prefix prefix, IReadOnlyList<RabbitDamageReceipt> history, RabbitTargetReference target, long now, string transitionId)
    {
        ValidateCanonical(p, actor, owner, prefix, history); ValidateTarget(p, actor, owner, target);
        Require(!history.Any(r => r.TransitionId == transitionId), "transition_duplicate");
        Require(now >= (history.Count > 0 ? history[^1].UnixMs : prefix.CopyPlayer().NoviceHunting!.Hits.LastOrDefault()?.UnixMs ?? 0), "time_regression");
        Require(owner.PendingCastId == "", "basic_pending_whole_cast");
        Require(history.Count(r => r.Kind == Basic) < prefix.Promotion.BasicBudget && history.Count < MaximumReceipts, "basic_capacity");
        Require(now >= p.NoviceHunting!.NextAttackUnixMs, "basic_cooldown");
        return Prepare(p, actor, owner, target, now, transitionId, Basic, Math.Min(OrdinaryHeadgearDamage.BasicInput(NovicePolicy.AttackDamage,HeadgearFocus.HeadgearFocusHistory.At(p,actor.Revision,p.Revision)),
            p.NoviceHunting.Rabbits.Single(r => r.Id == target.LocalId).Hp), null);
    }
    internal static RabbitStageContext CaptureCanonicalStage(StoredAdventurePlayer p, LearningActor actor, StoredActiveSkillOwner owner,
        RabbitV1Prefix prefix, IReadOnlyList<RabbitDamageReceipt> history, RabbitCastAuthorization authorization, StoredLuohanCast cast, StoredLuohanSlot slot)
    {
        ValidateCanonical(p, actor, owner, prefix, history); ValidateTarget(p, actor, owner, authorization.Target);
        Require(owner.Whole!.Casts.Any(c => ReferenceEquals(c, cast)) && cast.Slots.Any(s => ReferenceEquals(s, slot)), "context_membership");
        return new(StageIssuer, Hash(new { p, actor, owner, authorization, slot.Slot }));
    }
    internal static RabbitDamageReceipt PrepareSkill(StoredAdventurePlayer p, LearningActor actor, StoredActiveSkillOwner owner,
        RabbitV1Prefix prefix, IReadOnlyList<RabbitDamageReceipt> history, RabbitCastAuthorization authorization,
        StoredLuohanCast cast, StoredLuohanSlot slot, RabbitStageContext context, long now, string transitionId)
    {
        Require(context is not null && ReferenceEquals(context.Issuer, StageIssuer) &&
            context.Fingerprint == Hash(new { p, actor, owner, authorization, slot.Slot }), "stage_context_stale_missing_foreign");
        ValidateCanonical(p, actor, owner, prefix, history); ValidateTarget(p, actor, owner, authorization.Target);
        Require(!history.Any(r => r.TransitionId == transitionId) && history.Count < MaximumReceipts, "transition_duplicate_capacity");
        Require(now >= (history.Count > 0 ? history[^1].UnixMs : prefix.CopyPlayer().NoviceHunting!.Hits.LastOrDefault()?.UnixMs ?? 0), "time_regression");
        Require(cast is not null && slot is not null && owner.Whole!.Casts.Any(c => ReferenceEquals(c, cast)) &&
            cast.Slots.Any(s => ReferenceEquals(s, slot)) && cast.Status == "pending" && slot.Status == "pending" &&
            owner.PendingCastId == cast.CastId && owner.LastCastSequence == authorization.Sequence && cast.CastId == authorization.CastId &&
            cast.AcceptedMs == authorization.AcceptedMs && authorization.Sequence > prefix.Promotion.FirstCastSequence && authorization.Sequence <= MaximumCasts &&
            authorization.CastId == $"35-{p.CharacterId}-{p.CharacterGeneration}-{authorization.Sequence}" && cast.Intent is { SkillId: 35, SkillLevel: 1 } &&
            cast.Intent.CastSequence == authorization.Sequence && cast.Intent.ExpectedRevision + 1 == authorization.AdmissionActiveRevision &&
            cast.Intent.PositionRevision + 1 == authorization.AdmissionPlayerRevision && cast.Intent.CasterGeneration == p.CharacterGeneration && cast.Intent.TargetId == authorization.Target.LocalId &&
            cast.Intent.TargetGeneration == 1 && cast.CasterPosition == p.Position,
            "cast_canonical_binding");
        Require(authorization.AdmissionPlayerRevision <= p.Revision && authorization.AdmissionActorRevision <= actor.Revision &&
            authorization.AdmissionActiveRevision <= owner.Revision && authorization.AdmissionPlayerRevision > prefix.Promotion.PlayerRevision &&
            authorization.AdmissionActorRevision > prefix.Promotion.ActorRevision && authorization.AdmissionActiveRevision > prefix.Promotion.ActiveRevision,
            "cast_admission_revision");
        Require(slot!.Slot is 1 or 3 && slot.RequestedSkill == (slot.Slot == 1 ? 35 : 177), "slot_domain");
        long due = checked(cast!.AcceptedMs + (slot.Slot == 1 ? Profile.Clock.FirstImpactMs : Profile.Clock.ChildOneMainMs));
        Require(slot.DueMs == due && now >= due, "slot_clock");
        var previous = history.Where(r => r.Source?.Cast.CastId == cast.CastId).ToArray();
        Require(!previous.Any(r => r.Source!.Slot == slot.Slot) && (slot.Slot == 1 ? previous.Length == 0 :
            previous.Length == 1 && previous[0].Source!.Slot == 1 && previous[0].Source!.Cast == authorization), "slot_order_target");
        var whole = owner.Whole!;
        var selection = slot.Slot == 3 ? LuohanSubSelection.Resolve(LuohanSource.Row(177, 1), Profile, whole.ByteSeed) : null;
        var row = LuohanSource.Row(selection?.SelectedSkill ?? 35, 1);
        int hp = p.NoviceHunting!.Rabbits.Single(r => r.Id == authorization.Target.LocalId).Hp;
        var impact = LuohanSource.Resolve(row, OrdinaryHeadgearDamage.Profile(Profile,cast.HeadgearFocus), hp, whole.ProbabilitySeed);
        return Prepare(p, actor, owner, authorization.Target, now, transitionId, Skill, impact.Damage?.Damage ?? 0,
            new(authorization, slot.Slot, due, row, selection, impact));
    }
    private static RabbitDamageReceipt Prepare(StoredAdventurePlayer p, LearningActor actor, StoredActiveSkillOwner owner,
        RabbitTargetReference target, long now, string id, string kind, int damage, RabbitSourceReceipt? source)
    {
        Require(now >= p.CreatedUtc.ToUnixTimeMilliseconds() && now <= TimeProvider.System.GetUtcNow().ToUnixTimeMilliseconds() &&
            now <= DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() - NovicePolicy.CooldownMs,
            "time_domain");
        Require(Guid.TryParseExact(id, "N", out _), "transition_id");
        var n = p.NoviceHunting!; var r = n.Rabbits.Single(r => r.Id == target.LocalId);
        int after = checked(r.Hp - damage); long revision = checked(p.Revision + 1);
        long exp = after == 0 ? Math.Min(StarterStoryPolicy.ExperienceCap, checked(p.Experience + 2)) : p.Experience;
        var focus=source is null?HeadgearFocus.HeadgearFocusHistory.At(p,actor.Revision,p.Revision):owner.Whole!.Casts.Single(c=>c.CastId==source.Cast.CastId).HeadgearFocus;
        OrdinaryHeadgearDamage.ValidateCut(p,focus,source is null?actor.Revision:source.Cast.AdmissionActorRevision-1,
            source is null?p.Revision:source.Cast.AdmissionPlayerRevision-1,source?.Cast.AcceptedMs??now);
        return new(2, Policy, kind, id, target, new(p.Revision, revision, actor.Revision, checked(actor.Revision + 1),
            owner.Revision, checked(owner.Revision + (source is null ? 0 : 1))), now, r.Hp, after, damage,
            n.NextAttackUnixMs, source is null ? checked(now + NovicePolicy.CooldownMs) : n.NextAttackUnixMs,
            p.Experience, exp, source, after == 0 ? new(revision, p.Experience, exp, r.DropsTail) : null)
        {HeadgearFocus=focus};
    }

    // Cold replay consumes actual immutable source rows and RNG traces and checks
    // the RESULT against current canonical rabbits. It is not a digest-only test.
    // The whole-game store/lesson/admission and navigation validators remain the
    // host's required boundary; this adapter never substitutes for those checks.
    internal static void ValidateCanonical(StoredAdventurePlayer p, LearningActor actor, StoredActiveSkillOwner owner,
        RabbitV1Prefix prefix, IReadOnlyList<RabbitDamageReceipt> history)
    {
        ValidateOwners(p, actor, owner);
        Require(prefix is not null && history is not null && history.Count <= MaximumReceipts && history.All(r => r is not null), "history_shape");
        var legacy = prefix!.CopyPlayer(); ValidateV1(legacy); var frozen = legacy.NoviceHunting!; var n = p.NoviceHunting!; var promotion = prefix.Promotion;
        Require(promotion == DescribePromotion(legacy, prefix.CopyActor(), prefix.CopyOwner()) && promotion.Version == 2 && promotion.Policy == Policy && promotion.LegacyPrefixSha256 == Hash(frozen) &&
            promotion.CharacterId == p.CharacterId && promotion.Generation == p.CharacterGeneration && promotion.ActorId == actor.Id &&
            promotion.Admission279Revision == n.Acceptances[279] && p.Revision >= promotion.PlayerRevision &&
            actor.Revision >= promotion.ActorRevision && owner.Revision >= promotion.ActiveRevision && promotion.LessonSha256 == Hash(owner.OrdinaryTraining) &&
            n.Hits.SequenceEqual(frozen.Hits) && Hash(n.Acceptances) == Hash(frozen.Acceptances) && Hash(n.Completions) == Hash(frozen.Completions), "prefix_identity");
        var originalOwner = prefix.CopyOwner(); var originalWhole = originalOwner.Whole!;
        Require(Hash(owner.Whole!.Casts.Take(originalWhole.Casts.Count).ToArray()) == Hash(originalWhole.Casts.ToArray()) &&
            Hash(owner.Target) == Hash(originalOwner.Target) && Hash(owner.Learned) == Hash(originalOwner.Learned) &&
            owner.InitialGas == originalOwner.InitialGas && owner.Whole.InitialProbabilitySeed == originalWhole.InitialProbabilitySeed &&
            owner.Whole.InitialByteSeed == originalWhole.InitialByteSeed && owner.Whole.TargetPresent == originalWhole.TargetPresent &&
            owner.Whole.ExternalTargetDeath == originalWhole.ExternalTargetDeath && Hash(owner.Whole.TargetLifecycle) == Hash(originalWhole.TargetLifecycle),
            "immutable_active_prefix");
        int gas = legacy.CombatResources!.Gas; long admittedSequence = promotion.FirstCastSequence;
        long previousAccepted = originalWhole.Casts.LastOrDefault()?.AcceptedMs ?? -Profile.Clock.CooldownMs;
        foreach (var admitted in owner.Whole.Casts.Skip(originalWhole.Casts.Count))
        {
            int cost = ActiveSkillArithmetic.GasCost(1, Profile.GasReduction, Profile.GasPercent, gas);
            Require(admitted.Intent is { SkillId: 35, SkillLevel: 1 } && admitted.Intent.CastSequence == ++admittedSequence &&
                admittedSequence <= MaximumCasts && admitted.CastId == $"35-{p.CharacterId}-{p.CharacterGeneration}-{admittedSequence}" &&
                admitted.Intent.CasterGeneration == p.CharacterGeneration && admitted.Intent.TargetId is >= 1 and <= NovicePolicy.RabbitCount &&
                admitted.Intent.TargetGeneration == 1 && AdventureInitialPolicy.PositionDomain(admitted.CasterPosition) && admitted.CasterPosition.Map == GsMap &&
                AdventureNavigation.Distance(AdventureNavigation.Project(admitted.CasterPosition), AdventureNavigation.Project(NoviceContacts.RabbitPosition((int)admitted.Intent.TargetId))) <= 1.5 &&
                admitted.AcceptedMs >= legacy.CreatedUtc.ToUnixTimeMilliseconds() && admitted.AcceptedMs >= (frozen.Hits.LastOrDefault()?.UnixMs ?? 0) &&
                admitted.Intent.ExpectedRevision + 1 > promotion.ActiveRevision && admitted.Intent.ExpectedRevision + 1 <= owner.Revision &&
                admitted.Intent.PositionRevision + 1 > promotion.PlayerRevision && admitted.Intent.PositionRevision + 1 <= p.Revision &&
                admitted.AcceptedMs >= checked(previousAccepted + Profile.Clock.CooldownMs) &&
                admitted.AcceptedMs <= TimeProvider.System.GetUtcNow().ToUnixTimeMilliseconds() &&
                admitted.GasBefore == gas && admitted.GasCost == cost && admitted.GasAfter == gas - cost && admitted.GasAfter >= 0,
                "canonical_cast_admission_gas");
            Require(admitted.Status is "pending" or "completed" && admitted.Slots.Count == 2 &&
                admitted.Slots.Select(s => s.Slot).Order().SequenceEqual(new[] { 1, 3 }), "canonical_cast_slots");
            foreach (var slot in admitted.Slots)
            {
                Require(slot.RequestedSkill == (slot.Slot == 1 ? 35 : 177) &&
                    slot.DueMs == checked(admitted.AcceptedMs + (slot.Slot == 1 ? Profile.Clock.FirstImpactMs : Profile.Clock.ChildOneMainMs)), "canonical_slot_clock");
                var matches = history.Where(r => r.Source?.Cast.CastId == admitted.CastId && r.Source.Slot == slot.Slot).ToArray();
                if (slot.Status == "resolved") Require(matches.Length == 1 && slot.Impact is not null && slot.Source is not null, "canonical_resolved_receipt_required");
                else Require(slot.Status is "pending" or "cancelled" && matches.Length == 0 && slot.Impact is null && slot.Sub is null && slot.ResolvedMs == 0 &&
                    (slot.Slot == 1 ? slot.Source == LuohanSource.Row(35, 1) && slot.StageSkill == 35 && slot.DispatchLevel == 1 :
                        slot.Source is null && slot.StageSkill == 0 && slot.DispatchLevel == 0), "canonical_unresolved_slot");
            }
            OrdinaryHeadgearDamage.ValidateCut(p,admitted.HeadgearFocus,admitted.HeadgearFocus?.ActorRevision??0,admitted.Intent.PositionRevision,admitted.AcceptedMs);
            gas = admitted.GasAfter; previousAccepted = admitted.AcceptedMs;
        }
        var pending = owner.Whole.Casts.Where(c => c.Status == "pending").ToArray();
        Require(owner.PendingCastId == "" ? pending.Length == 0 : pending.Length == 1 && pending[0].CastId == owner.PendingCastId, "canonical_pending_cast");
        Require(owner.LastCastSequence == admittedSequence && p.CombatResources!.Gas == gas && owner.CooldownUntilMs ==
            (owner.Whole.Casts.Count == 0 ? 0 : checked(previousAccepted + Profile.Clock.CooldownMs)), "canonical_cast_resource_chain");
        Require(history!.Count(r => r.Kind == Basic) <= promotion.BasicBudget && history.Count(r => r.Kind == Skill) <= MaximumSkillImpacts, "history_capacity");
        var hp = frozen.Rabbits.ToDictionary(r => r.Id, r => r.Hp);
        var deaths = frozen.Rabbits.ToDictionary(r => r.Id, r => (r.DeathRevision, r.ExperienceBefore, r.ExperienceAfter));
        long exp = legacy.Experience, clock = frozen.NextAttackUnixMs, lastPlayer = promotion.PlayerRevision,
            lastActor = promotion.ActorRevision, lastActive = promotion.ActiveRevision, time = frozen.Hits.Count == 0 ? legacy.CreatedUtc.ToUnixTimeMilliseconds() : frozen.Hits[^1].UnixMs;
        uint probability = promotion.ProbabilitySeed, bytes = promotion.ByteSeed;
        HashSet<string> transitions = []; Dictionary<string, RabbitSourceReceipt> roots = [];
        HashSet<string> childSlots = []; long sequence = promotion.FirstCastSequence;
        foreach (var receipt in history)
        {
            var t = receipt.Target; var v = receipt.Revisions;
            Require(t is not null && t.Version == 1 && t.Scope == Scope && t.Kind == RabbitTargetKind.OwnedNoviceRabbit &&
                t.ActorId == actor.Id && t.ActorGeneration == actor.Generation && t.CharacterId == p.CharacterId &&
                t.CharacterGeneration == p.CharacterGeneration && t.Admission279Revision == promotion.Admission279Revision &&
                t.LocalId is >= 1 and <= NovicePolicy.RabbitCount && t.TargetGeneration == 1 && t.GsMap == GsMap && t.ClientMap == ClientMap,
                "history_target");
            Require(receipt.Version == 2 && receipt.Policy == Policy && Guid.TryParseExact(receipt.TransitionId, "N", out _) && transitions.Add(receipt.TransitionId) &&
                v is not null && v.PlayerBefore >= lastPlayer && v.PlayerAfter == checked(v.PlayerBefore + 1) && v.PlayerAfter <= p.Revision &&
                v.ActorBefore >= lastActor && v.ActorAfter == checked(v.ActorBefore + 1) && v.ActorAfter <= actor.Revision &&
                v.ActiveBefore >= lastActive && v.ActiveAfter <= owner.Revision &&
                receipt.UnixMs >= legacy.CreatedUtc.ToUnixTimeMilliseconds() && receipt.UnixMs >= time &&
                receipt.UnixMs <= TimeProvider.System.GetUtcNow().ToUnixTimeMilliseconds() &&
                receipt.UnixMs <= DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() - NovicePolicy.CooldownMs &&
                hp[t!.LocalId] > 0 && receipt.HpBefore == hp[t.LocalId] && receipt.NextBasicBefore == clock && receipt.ExperienceBefore == exp,
                "history_fence");
            int damage;
            if (receipt.Kind == Basic)
            {
                Require(receipt.Source is null && v!.ActiveAfter == v.ActiveBefore && receipt.UnixMs >= clock &&
                    receipt.NextBasicAfter == checked(receipt.UnixMs + NovicePolicy.CooldownMs), "history_basic");
                OrdinaryHeadgearDamage.ValidateCut(p,receipt.HeadgearFocus,v.ActorBefore,v.PlayerBefore,receipt.UnixMs);
                damage = Math.Min(OrdinaryHeadgearDamage.BasicInput(NovicePolicy.AttackDamage,receipt.HeadgearFocus), hp[t!.LocalId]);
            }
            else
            {
                var source = receipt.Source;
                Require(receipt.Kind == Skill && source is not null && source.Cast is not null && source.Cast.Target == t &&
                    source.Cast.Sequence is > 0 and <= MaximumCasts && source.Cast.CastId == $"35-{p.CharacterId}-{p.CharacterGeneration}-{source.Cast.Sequence}" &&
                    source.Cast.AdmissionPlayerRevision > promotion.PlayerRevision && source.Cast.AdmissionPlayerRevision <= v!.PlayerBefore &&
                    source.Cast.AdmissionActorRevision > promotion.ActorRevision && source.Cast.AdmissionActorRevision <= v.ActorBefore &&
                    source.Cast.AdmissionActiveRevision > promotion.ActiveRevision && source.Cast.AdmissionActiveRevision <= v.ActiveBefore &&
                    source.Cast.AcceptedMs >= legacy.CreatedUtc.ToUnixTimeMilliseconds() && v.ActiveAfter == checked(v.ActiveBefore + 1) &&
                    receipt.NextBasicAfter == clock && source.Slot is 1 or 3 &&
                    source.DueMs == checked(source.Cast.AcceptedMs + (source.Slot == 1 ? Profile.Clock.FirstImpactMs : Profile.Clock.ChildOneMainMs)) &&
                    receipt.UnixMs >= source.DueMs, "history_skill");
                var retained = owner.Whole!.Casts.SingleOrDefault(c => c.CastId == source!.Cast.CastId);
                var retainedSlot = retained?.Slots.SingleOrDefault(s => s.Slot == source!.Slot);
                Require(retained is not null && retainedSlot is not null && retained.AcceptedMs == source!.Cast.AcceptedMs &&
                    retained.Intent is { SkillId: 35, SkillLevel: 1 } && retained.Intent.CastSequence == source.Cast.Sequence && owner.LastCastSequence >= source.Cast.Sequence &&
                    retained.Intent.ExpectedRevision + 1 == source.Cast.AdmissionActiveRevision && retained.Intent.PositionRevision + 1 == source.Cast.AdmissionPlayerRevision &&
                    retained.Intent.CasterGeneration == p.CharacterGeneration && retained.Intent.TargetId == t!.LocalId && retained.Intent.TargetGeneration == 1 &&
                    retainedSlot.Status == "resolved" && retainedSlot.RequestedSkill == (source.Slot == 1 ? 35 : 177) &&
                    retainedSlot.DueMs == source.DueMs && retainedSlot.ResolvedMs == receipt.UnixMs && retainedSlot.Source == source.Row &&
                    retainedSlot.StageSkill == source.Row.SkillId && retainedSlot.DispatchLevel == 1 && retainedSlot.Sub == source.Selection && retainedSlot.Impact == source.Impact,
                    "canonical_cast_slot");
                Require(receipt.HeadgearFocus==retained!.HeadgearFocus, "headgear_cast_receipt");
                OrdinaryHeadgearDamage.ValidateCut(p,receipt.HeadgearFocus,source!.Cast.AdmissionActorRevision-1,source.Cast.AdmissionPlayerRevision-1,source.Cast.AcceptedMs);
                if (source!.Slot == 1)
                {
                    Require(source.Selection is null && source.Cast.Sequence > sequence && roots.TryAdd(source.Cast.CastId, source), "history_root");
                    sequence = source.Cast.Sequence;
                }
                else
                {
                    Require(roots.TryGetValue(source.Cast.CastId, out var root) && root.Cast == source.Cast && childSlots.Add(source.Cast.CastId), "history_child");
                    var selected = LuohanSubSelection.Resolve(LuohanSource.Row(177, 1), Profile, bytes);
                    Require(source.Selection == selected, "selection_replay"); bytes = selected.SeedAfter;
                }
                var row = LuohanSource.Row(source.Selection?.SelectedSkill ?? 35, 1);
                var impact = LuohanSource.Resolve(row, OrdinaryHeadgearDamage.Profile(Profile,receipt.HeadgearFocus), hp[t!.LocalId], probability);
                Require(source.Row == row && source.Impact == impact, "source_replay"); probability = impact.SeedAfter;
                damage = impact.Damage?.Damage ?? 0;
            }
            int after = hp[t!.LocalId] - damage;
            long nextExp = after == 0 ? Math.Min(StarterStoryPolicy.ExperienceCap, checked(exp + 2)) : exp;
            var death = after == 0 ? new RabbitDeathProposal(v!.PlayerAfter, exp, nextExp, frozen.Rabbits.Single(r => r.Id == t.LocalId).DropsTail) : null;
            Require(receipt.Damage == damage && receipt.HpAfter == after && receipt.ExperienceAfter == nextExp && receipt.Death == death, "damage_death_replay");
            hp[t.LocalId] = after; if (death is not null) deaths[t.LocalId] = (death.Revision, death.ExperienceBefore, death.ExperienceAfter);
            exp = nextExp; clock = receipt.NextBasicAfter; time = receipt.UnixMs;
            lastPlayer = v!.PlayerAfter; lastActor = v.ActorAfter; lastActive = v.ActiveAfter;
        }
        Require(p.Experience == exp && n.NextAttackUnixMs == clock && owner.Whole!.ProbabilitySeed == probability && owner.Whole.ByteSeed == bytes,
            "canonical_exp_clock_rng");
        foreach (var rabbit in n.Rabbits)
        {
            var old = frozen.Rabbits.Single(r => r.Id == rabbit.Id);
            Require(rabbit.Hp == hp[rabbit.Id] && (rabbit.DeathRevision, rabbit.ExperienceBefore, rabbit.ExperienceAfter) == deaths[rabbit.Id] &&
                rabbit.DropsTail == old.DropsTail && rabbit.PickupRevision == old.PickupRevision && rabbit.ItemInstance == old.ItemInstance,
                "canonical_rabbit");
        }
        Require(Hash(p.Inventory) == Hash(legacy.Inventory) && Hash(p.Tasks) == Hash(legacy.Tasks), "no_pickup_quest_mutation");
    }

    // Checks the caller's detached FULL player/actor composition, including that
    // rewards, inventory, quest, movement, resources and unrelated rabbits did not
    // change. No Save/Apply/Publish exists here; only a future atomic host may make
    // this delta durable, then expose death/tail availability to the client.
    internal static void ValidateComposition(StoredAdventurePlayer before, LearningActor actorBefore,
        StoredAdventurePlayer after, LearningActor actorAfter, StoredActiveSkillOwner ownerBefore, StoredActiveSkillOwner ownerAfter,
        RabbitV1Prefix prefix, IReadOnlyList<RabbitDamageReceipt> history, RabbitDamageReceipt receipt)
    {
        ValidateCanonical(before, actorBefore, ownerBefore, prefix, history);
        RabbitDamageReceipt regenerated;
        if (receipt.Kind == Basic)
            regenerated = PrepareBasic(before, actorBefore, ownerBefore, prefix, history, receipt.Target, receipt.UnixMs, receipt.TransitionId);
        else
        {
            Require(receipt.Kind == Skill && receipt.Source is not null, "composition_source");
            var evidence = receipt.Source;
            var cast = ownerBefore.Whole!.Casts.Single(c => c.CastId == evidence.Cast.CastId);
            var slot = cast.Slots.Single(s => s.Slot == evidence.Slot);
            var context = CaptureCanonicalStage(before, actorBefore, ownerBefore, prefix, history, evidence.Cast, cast, slot);
            regenerated = PrepareSkill(before, actorBefore, ownerBefore, prefix, history, evidence.Cast, cast, slot, context, receipt.UnixMs, receipt.TransitionId);
        }
        Require(regenerated == receipt, "composition_regenerated_receipt");
        ValidateCanonical(after, actorAfter, ownerAfter, prefix, history.Append(receipt).ToArray());
        Require(receipt.Revisions.PlayerBefore == before.Revision && receipt.Revisions.ActorBefore == actorBefore.Revision &&
            receipt.Target.CharacterId == before.CharacterId && receipt.Target.ActorId == actorBefore.Id &&
            receipt.Revisions.ActiveBefore == ownerBefore.Revision && receipt.Revisions.ActiveAfter == ownerAfter.Revision, "composition_owner");
        var expected = JsonSerializer.Deserialize<StoredAdventurePlayer>(JsonSerializer.Serialize(before, BusinessStore.Json), BusinessStore.Json)!;
        var expectedActor = JsonSerializer.Deserialize<LearningActor>(JsonSerializer.Serialize(actorBefore, BusinessStore.Json), BusinessStore.Json)!;
        var rabbit = expected.NoviceHunting!.Rabbits.Single(r => r.Id == receipt.Target.LocalId);
        Require(rabbit.Hp == receipt.HpBefore && expected.Experience == receipt.ExperienceBefore &&
            expected.NoviceHunting.NextAttackUnixMs == receipt.NextBasicBefore && rabbit.DeathRevision == 0, "composition_before");
        rabbit.Hp = receipt.HpAfter; expected.Experience = receipt.ExperienceAfter;
        expected.Revision = receipt.Revisions.PlayerAfter; expectedActor.Revision = receipt.Revisions.ActorAfter;
        expected.NoviceHunting.NextAttackUnixMs = receipt.NextBasicAfter;
        if (receipt.Death is { } death) { rabbit.DeathRevision = death.Revision; rabbit.ExperienceBefore = death.ExperienceBefore; rabbit.ExperienceAfter = death.ExperienceAfter; }
        Require(Hash(expected) == Hash(after) && Hash(expectedActor) == Hash(actorAfter), "composition_exact_delta");
        var expectedOwner = JsonSerializer.Deserialize<StoredActiveSkillOwner>(JsonSerializer.Serialize(ownerBefore, BusinessStore.Json), BusinessStore.Json)!;
        expectedOwner.Revision = receipt.Revisions.ActiveAfter;
        if (receipt.Source is { } source)
        {
            expectedOwner.Whole!.ProbabilitySeed = source.Impact.SeedAfter;
            if (source.Selection is { } selection) expectedOwner.Whole.ByteSeed = selection.SeedAfter;
            var slot = expectedOwner.Whole.Casts.Single(c => c.CastId == source.Cast.CastId).Slots.Single(s => s.Slot == source.Slot);
            Require(slot.Status == "pending", "composition_slot_pending");
            slot.Status = "resolved"; slot.Source = source.Row; slot.Impact = source.Impact; slot.Sub = source.Selection;
            slot.StageSkill = source.Row.SkillId; slot.DispatchLevel = 1; slot.ResolvedMs = receipt.UnixMs;
        }
        Require(Hash(expectedOwner) == Hash(ownerAfter), "composition_exact_active_delta");
    }
}
