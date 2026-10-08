using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.OrdinaryProgression;

// Infrastructure only: intentionally NOT constructed by BusinessServer and has
// no opcode. The owning future quest transaction must authenticate its selected
// owner and validate actual 283 contact/acceptance/completion before admission.
// This method grants no EXP, quests, items, transport, skills, or resources.
internal sealed class OrdinaryProgressionService(
    OnlineState state,
    Func<OrdinaryGrowthCaller, bool, string?> authorize,
    Func<bool> otherSaved,
    Action<OnlineState, Action> commit,
    TimeProvider time)
{
    private bool executing, faulted;
    internal bool Faulted => faulted;
    internal OrdinaryProgressionResult AdoptShaolinProfile(OrdinaryGrowthCaller caller, OrdinaryProgressionRequest request)
    {
        if (executing) return Reject("ordinary_progression_reentry");
        if (faulted) return Reject("ordinary_progression_commit_contract_failed", false);
        if (caller is null || caller.OwnerToken <= 0 || !state.Characters.TryGetValue(caller.CharacterId, out var owned) ||
            owned.Account != caller.Account || owned.ProvenanceKind != AdventureInitialPolicy.ProvenanceKind ||
            !state.AdventurePlayers.TryGetValue(caller.CharacterId, out var heldPlayer) ||
            !state.Gameplay.Actors.TryGetValue(caller.CharacterId, out var heldActor) ||
            heldPlayer.CharacterGeneration != caller.Generation || heldActor.Generation != caller.Generation)
            return Reject("ordinary_progression_owner_required");
        string? denial = authorize(caller, false); if (denial is not null) return Reject(denial);
        if (request is null || !OrdinaryGrowthPolicy.RequestValid(request.RequestId) || request.Generation < 1 ||
            request.ExpectedActorRevision < 1 || request.ExpectedPlayerRevision < 1) return Reject("ordinary_progression_request_invalid");
        if (request.Generation != caller.Generation) return Reject("ordinary_progression_generation_stale");
        if (heldPlayer.OrdinaryProgression is { } prior)
            return prior.RequestId != request.RequestId ? Reject("ordinary_progression_already_adopted") :
                prior.Generation == request.Generation && prior.ExpectedActorRevision == request.ExpectedActorRevision && prior.ExpectedPlayerRevision == request.ExpectedPlayerRevision
                    ? new(true, otherSaved(), "", true) : Reject("ordinary_progression_request_id_conflict");
        if (!otherSaved()) return Reject("ordinary_progression_save_pending", false);
        denial = authorize(caller, true); if (denial is not null) return Reject(denial);
        string Eligible()
        {
            if (heldActor.Revision != request.ExpectedActorRevision || heldPlayer.Revision != request.ExpectedPlayerRevision)
                return "ordinary_progression_revision_stale";
            if (heldPlayer.OrdinaryProgression is not null) return "ordinary_progression_already_adopted";
            if (!AdventureInitialPolicy.ProfileValid(heldPlayer) || heldPlayer.Sect != 0 || heldPlayer.Route != 0 ||
                heldPlayer.MaxHp != AdventureInitialPolicy.InitialHp || (heldPlayer.CombatResources is not null&&!OrdinaryCombat.OrdinaryCombatTrainingPolicy.IsResourceShapeValid(heldPlayer.CombatResources)) ||
                state.CombatSkills.ContainsKey(caller.CharacterId) || (state.ActiveSkills.ContainsKey(caller.CharacterId)&&!ActiveSkills.ActiveSkillService.IsOrdinaryOwner(state,caller.CharacterId))) return "ordinary_progression_profile_unsupported";
            if (heldPlayer.Gender != "male") return "ordinary_progression_shaolin_unavailable";
            if (heldPlayer.Hp <= 0 || heldActor.Level < 10 || heldActor.Level > 12 || heldPlayer.OrdinaryGrowth is null) return "ordinary_progression_actor_unavailable";
            if (heldPlayer.OrdinaryGrowth.Receipts.Any(r => !r.Timer.Completed)) return "ordinary_progression_timer_pending";
            return "";
        }
        string code = Eligible(); if (code.Length != 0) return Reject(code);
        if (heldActor.Revision == long.MaxValue || heldPlayer.Revision == AdventureInitialPolicy.MaximumRevision)
            return Reject("ordinary_progression_revision_exhausted");
        long now = time.GetUtcNow().ToUnixTimeMilliseconds();
        if (now < heldPlayer.OrdinaryGrowth!.Receipts[^1].Timer.CompletedUnixMs) return Reject("ordinary_progression_clock_unsupported");
        executing = true; bool handoff = false; int published = 0;
        try
        {
            BusinessStore.Validate(state);
            var next = JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json), BusinessStore.Json)!;
            var p = next.AdventurePlayers[caller.CharacterId]; var a = next.Gameplay.Actors[caller.CharacterId];
            StageShaolinProfile(p, a, request, now);
            // Staging must be validated inside the SAME durable proposal as any
            // future quest effects; never checkpoint faction ahead of rewards.
            BusinessStore.Validate(next);
            if (!OnlineSnapshotCapacity.CanCommitStaged(next, OnlineSnapshotCapacity.ProtectedBytes(state)) || !OnlineSnapshotCapacity.CanAdmitActor(next, 0))
                return Reject("ordinary_progression_snapshot_capacity");
            Action publish = () =>
            {
                if (++published != 1) { faulted = true; return; }
                heldPlayer.Sect = p.Sect; heldPlayer.OrdinaryProgression = p.OrdinaryProgression; heldPlayer.Revision = p.Revision;
                heldActor.Revision = a.Revision;
            };
            denial = authorize(caller, true); if (denial is not null) return Reject(denial);
            if (!otherSaved()) return Reject("ordinary_progression_save_pending", false);
            code = Eligible(); if (code.Length != 0) return Reject(code);
            handoff = true; commit(next, publish);
            if (published != 1 || faulted) { faulted = true; return Reject("ordinary_progression_commit_contract_failed", false); }
            return new(true, true, "");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            if (published != 0) faulted = true;
            return Reject(faulted ? "ordinary_progression_commit_contract_failed" : "ordinary_progression_save_failed", false);
        }
        catch (Exception e) when (e is InvalidDataException or InvalidOperationException or OverflowException or JsonException)
        {
            if (handoff || published != 0) faulted = true;
            return Reject(faulted ? "ordinary_progression_commit_contract_failed" : "ordinary_progression_admission_failed", !faulted && otherSaved());
        }
        finally { executing = false; }
    }
    // Composable proposal seam for the future actual quest owner. Caller MUST
    // clone and validate the prior state, perform the authenticated admission
    // and pending-timer checks, then commit all effects atomically. This mutates
    // a private proposal only; it is not a public/client mutation command.
    internal static void StageShaolinProfile(StoredAdventurePlayer player, LearningActor actor, OrdinaryProgressionRequest request, long now)
    {
        if (player.OrdinaryProgression is not null || player.Gender != "male" || player.Sect != 0 || player.Route != 0 ||
            !AdventureInitialPolicy.ProfileValid(player) || actor.Level is < 10 or > 12 || player.OrdinaryGrowth?.Receipts is not { Count: >= 9 and <= 11 } receipts ||
            receipts.Any(r => !r.Timer.Completed) || actor.Revision != request.ExpectedActorRevision || player.Revision != request.ExpectedPlayerRevision ||
            request.Generation != player.CharacterGeneration || request.Generation != actor.Generation || !OrdinaryGrowthPolicy.RequestValid(request.RequestId))
            throw new InvalidDataException("ordinary_progression_stage_not_admitted");
        long nextPlayerRevision = checked(player.Revision + 1), nextActorRevision = checked(actor.Revision + 1);
        if (nextPlayerRevision > AdventureInitialPolicy.MaximumRevision || now < receipts[^1].Timer.CompletedUnixMs ||
            player.MaxHp != AdventureInitialPolicy.InitialHp || (player.CombatResources is not null&&!OrdinaryCombat.OrdinaryCombatTrainingPolicy.IsResourceShapeValid(player.CombatResources)) || player.Hp <= 0)
            throw new InvalidDataException("ordinary_progression_stage_not_admitted");
        player.OrdinaryProgression = new()
        {
            CreationSha256 = player.PolicySha256, RequestId = request.RequestId, Generation = request.Generation,
            ExpectedActorRevision = actor.Revision, ExpectedPlayerRevision = player.Revision, AcceptedUnixMs = now,
            HistoricalReceiptCount = receipts.Count, HistoricalReceiptsSha256 = OrdinaryProgressionPolicy.HistoryDigest(receipts),
            EarnedPotentialAtAdoption = receipts.Sum(r => r.PotentialGain)
        };
        player.Sect = 1; player.Revision = nextPlayerRevision; actor.Revision = nextActorRevision;
    }
    private OrdinaryProgressionResult Reject(string code, bool? saved = null) => new(false, saved ?? (!faulted && otherSaved()), code);
}
