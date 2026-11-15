using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.WantedCombat.Experience;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryGrowth;

// NEW full-snapshot proposal/rollback and one-shot scheduler policy. Source Lua
// runs only against a private proposal; the store replaces it durably before a
// preallocated publish preserves all existing live actor/player identities.
internal sealed class OrdinaryGrowthService
{
    private readonly OnlineState state;
    private readonly OrdinaryExperienceCatalog catalog;
    private readonly OrdinaryGrowthLua lua;
    private readonly Func<OrdinaryGrowthCaller, bool, string?> authorize;
    private readonly Func<bool> otherSaved;
    private readonly Action<OnlineState, Action> commit;
    private readonly TimeProvider time;
    private bool executing, contractFailed;
    private readonly HashSet<uint> timerSavePending = [];
    private readonly Dictionary<uint, string> timerErrors = [];
    internal bool IsSaved => !contractFailed && timerSavePending.Count == 0;
    internal bool Faulted => contractFailed;
    // A failed timer proposal was discarded before replacement: only the
    // already durable pending receipt remains. Its volatile retry barrier belongs
    // to a currently authenticated selected owner, not to an offline actor.
    // This never runs Lua, mutates a receipt, writes a snapshot, or clears the
    // ambiguous durable-publication fault that requires a cold reload.
    internal IReadOnlyList<uint> ReleaseUnownedRetries(IReadOnlySet<uint> authenticatedOwners)
    {
        ArgumentNullException.ThrowIfNull(authenticatedOwners);
        if (contractFailed) return Array.Empty<uint>();
        if (executing) throw new InvalidOperationException("ordinary_growth_retry_release_reentry");
        uint[] retired = timerSavePending.Where(id => !authenticatedOwners.Contains(id)).ToArray();
        foreach (uint id in retired) { timerSavePending.Remove(id); timerErrors.Remove(id); }
        return retired;
    }
    internal IReadOnlyList<string> LastTrace { get; private set; } = [];
    internal Action<string>? BeforeHostCall { get => lua.BeforeHostCall; set => lua.BeforeHostCall = value; }
    internal OrdinaryGrowthService(OnlineState state, string growthRoot, string experienceRoot,
        Func<OrdinaryGrowthCaller, bool, string?> authorize, Func<bool> otherSaved,
        Action<OnlineState, Action> commit, TimeProvider? time = null)
    {
        this.state = state; this.authorize = authorize; this.otherSaved = otherSaved; this.commit = commit;
        this.time = time ?? TimeProvider.System;
        catalog = OrdinaryExperienceCatalog.Load(experienceRoot);
        for (int level = 2; level <= OrdinaryGrowthPolicy.MaximumLevel; level++)
            if (catalog.Threshold(level) != OrdinaryGrowthPolicy.Costs[level] || catalog.Potential(level) != OrdinaryGrowthPolicy.Potential(level))
                throw new InvalidDataException("ordinary_growth_source_rows");
        lua = new(growthRoot); Validate(state);
        long now = Now;
        if (state.AdventurePlayers.Values.Any(p => p.OrdinaryProgression?.AcceptedUnixMs > now) ||
            state.AdventurePlayers.Values.SelectMany(p => p.OrdinaryGrowth?.Receipts ?? []).Any(r => r.AcceptedUnixMs > now || r.Timer.CompletedUnixMs > now))
            throw new InvalidDataException("ordinary_growth_future_clock");
    }
    private long Now => time.GetUtcNow().ToUnixTimeMilliseconds();
    internal OrdinaryGrowthState? View(OrdinaryGrowthCaller caller, int maximumLevel = OrdinaryGrowthPolicy.LegacyMaximumLevel)
    {
        if (!Owner(caller, out var player, out var actor, out _) || actor.Potential is null) return null;
        string code = maximumLevel > OrdinaryGrowthPolicy.LegacyMaximumLevel && state.MobileMetricRecords.ContainsKey(caller.CharacterId)
            ? "ordinary_growth_profile_unsupported" : Eligibility(player, actor, maximumLevel);
        if (code.Length == 0) code = authorize(caller, true) ?? "";
        if (code.Length == 0 && (!otherSaved() || !IsSaved)) code = "ordinary_growth_save_pending";
        if (timerErrors.TryGetValue(caller.CharacterId, out string? timerCode)) code = timerCode;
        var timer = player.OrdinaryGrowth?.Receipts.LastOrDefault()?.Timer;
        return new(caller.CharacterId, caller.Generation, actor.Revision, player.Revision, actor.Level,
            player.Experience, actor.Potential.Value, actor.Level >= 1 && actor.Level < maximumLevel ? catalog.Threshold(actor.Level + 1) : null,
            code.Length == 0, code, timer is { Completed: false }, timer?.DueUnixMs ?? 0);
    }
    internal OrdinaryGrowthResult Upgrade(OrdinaryGrowthCaller caller, OrdinaryGrowthRequest request)
    {
        if (request.Version is not (1 or 2)) return Reject("unsupported_version");
        if (executing) return Reject("ordinary_growth_reentry");
        if (contractFailed) return Reject("ordinary_growth_commit_contract_failed", false);
        if (!Owner(caller, out var player, out var actor, out string code)) return Reject(code);
        if (request.Version == 2 && state.MobileMetricRecords.ContainsKey(caller.CharacterId)) return Reject("ordinary_growth_profile_unsupported");
        if (!OrdinaryGrowthPolicy.RequestValid(request.RequestId) || request.Generation <= 0 || request.ExpectedActorRevision < 1 || request.ExpectedPlayerRevision < 1)
            return Reject("ordinary_growth_request_invalid");
        if (request.Generation != caller.Generation) return Reject("ordinary_growth_generation_stale");
        var prior = player.OrdinaryGrowth?.Receipts.SingleOrDefault(r => r.RequestId == request.RequestId);
        if (prior is not null && request.Version == 1 && prior.TargetLevel > OrdinaryGrowthPolicy.LegacyMaximumLevel) return Reject("unsupported_version");
        if (prior is not null)
            return prior.Generation == request.Generation && prior.ExpectedActorRevision == request.ExpectedActorRevision && prior.ExpectedPlayerRevision == request.ExpectedPlayerRevision
                ? new(true, IsSaved && otherSaved(), "", true) : Reject("ordinary_growth_request_id_conflict");
        if (!IsSaved || !otherSaved()) return Reject("ordinary_growth_save_pending", false);
        code = authorize(caller, true) ?? ""; if (code.Length != 0) return Reject(code);
        if (request.ExpectedActorRevision != actor.Revision || request.ExpectedPlayerRevision != player.Revision) return Reject("ordinary_growth_revision_stale");
        int maximumLevel = OrdinaryGrowthWire.MaximumLevel(request.Version);
        code = Eligibility(player, actor, maximumLevel); if (code.Length != 0) return Reject(code);
        if (request.Version == 1 && actor.Level >= OrdinaryGrowthPolicy.LegacyMaximumLevel) return Reject("ordinary_growth_level_cap");
        long now = Now;
        if (now < player.CreatedUtc.ToUnixTimeMilliseconds() || now > DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() - OrdinaryGrowthPolicy.TimerDelayMs)
            return Reject("ordinary_growth_clock_unsupported");
        return Transaction(caller, player, actor, () =>
        {
            if (request.ExpectedActorRevision != actor.Revision || request.ExpectedPlayerRevision != player.Revision) return "ordinary_growth_revision_stale";
            return Eligibility(player, actor, maximumLevel);
        }, (nextPlayer, nextActor) =>
        {
            int target = checked(nextActor.Level + 1);
            nextPlayer.OrdinaryGrowth ??= new();
            // Version transition occurs only inside the same durable upgrade proposal.
            // Existing receipt objects and their historical hashes remain unchanged.
            if (target > OrdinaryGrowthPolicy.LegacyMaximumLevel)
            { nextPlayer.OrdinaryGrowth.PolicyId = OrdinaryGrowthPolicy.ExtendedId; nextPlayer.OrdinaryGrowth.Version = 2; }
            var receipt = new StoredOrdinaryGrowthReceipt { RequestId = request.RequestId, Generation = caller.Generation,
                ExpectedActorRevision = request.ExpectedActorRevision, ExpectedPlayerRevision = request.ExpectedPlayerRevision,
                TargetLevel = target, Cost = catalog.Threshold(target), PotentialGain = catalog.Potential(target), AcceptedUnixMs = now,
                Timer = new() { Handle = target - 1, DueUnixMs = checked(now + OrdinaryGrowthPolicy.TimerDelayMs) } };
            nextPlayer.Experience = checked(nextPlayer.Experience - receipt.Cost);
            nextActor.Level = target; nextActor.Potential = checked(nextActor.Potential!.Value + receipt.PotentialGain);
            LastTrace = lua.LevelUp(nextPlayer, target, receipt.Timer);
            nextPlayer.OrdinaryGrowth.Receipts.Add(receipt);
        }, false);
    }
    internal OrdinaryGrowthResult Tick(OrdinaryGrowthCaller caller)
    {
        if (contractFailed) return Reject("ordinary_growth_commit_contract_failed", false);
        if (executing) return Reject("ordinary_growth_reentry");
        if (!Owner(caller, out var player, out var actor, out string code)) return Reject(code);
        var receipt = player.OrdinaryGrowth?.Receipts.LastOrDefault();
        if (receipt?.Timer is not { Completed: false } timer || Now < timer.DueUnixMs) return Reject("ordinary_growth_timer_not_due");
        // No offline iteration: only an authenticated selected owner reaches here.
        // Defer while another source/movement save or active context holds the gate.
        if (!otherSaved()) return Reject("ordinary_growth_save_pending", false);
        code = authorize(caller, true) ?? ""; if (code.Length != 0) return Reject(code);
        if (player.Inventory.Equipment.ContainsKey(11))
        { timerErrors[caller.CharacterId] = "ordinary_growth_book_unsupported"; return Reject("ordinary_growth_book_unsupported"); }
        long actorRevision = actor.Revision, playerRevision = player.Revision, now = Now;
        var result = Transaction(caller, player, actor, () =>
            actor.Revision != actorRevision || player.Revision != playerRevision ? "ordinary_growth_revision_stale" : "",
            (nextPlayer, nextActor) =>
            {
                var staged = nextPlayer.OrdinaryGrowth!.Receipts[^1].Timer;
                LastTrace = lua.Fire(nextPlayer, staged, now / 1000);
                staged.Completed = true; staged.CompletedUnixMs = now;
                staged.CompletedActorRevision = checked(nextActor.Revision + 1);
                staged.CompletedPlayerRevision = checked(nextPlayer.Revision + 1);
            }, true);
        if (result.Accepted) { timerSavePending.Remove(caller.CharacterId); timerErrors.Remove(caller.CharacterId); }
        else if (result.Code == "ordinary_growth_save_failed")
        { timerSavePending.Add(caller.CharacterId); timerErrors[caller.CharacterId] = result.Code; }
        else if (result.Code == "ordinary_growth_admission_failed") timerErrors[caller.CharacterId] = result.Code;
        return result;
    }
    private OrdinaryGrowthResult Transaction(OrdinaryGrowthCaller caller, StoredAdventurePlayer heldPlayer, LearningActor heldActor,
        Func<string> recheck, Action<StoredAdventurePlayer, LearningActor> stage, bool timer)
    {
        long requiredRevisions = timer ? 1 : 2; // Purchase reserves its later terminal callback.
        if (heldActor.Revision > long.MaxValue - requiredRevisions || heldPlayer.Revision > AdventureInitialPolicy.MaximumRevision - requiredRevisions)
            return Reject("ordinary_growth_revision_exhausted");
        executing = true; int published = 0; bool handoff = false;
        try
        {
            BusinessStore.Validate(state);
            var next = JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json), BusinessStore.Json)!;
            var player = next.AdventurePlayers[caller.CharacterId]; var actor = next.Gameplay.Actors[caller.CharacterId];
            int hp = player.Hp, maximumHp = player.MaxHp; long cash = actor.Economy!.Cash!.Value;
            stage(player, actor);
            player.Revision = checked(player.Revision + 1); actor.Revision = checked(actor.Revision + 1);
            if (player.Hp != hp || player.MaxHp != maximumHp || actor.Economy.Cash != cash)
                throw new InvalidDataException("ordinary_growth_frozen_stats_changed");
            BusinessStore.Validate(next);
            if (!OnlineSnapshotCapacity.CanCommitStaged(next, OnlineSnapshotCapacity.ProtectedBytes(state)) || !OnlineSnapshotCapacity.CanAdmitActor(next, 0))
                return Reject("ordinary_growth_snapshot_capacity");
            Action publish = () =>
            {
                if (++published != 1) { contractFailed = true; return; }
                heldPlayer.Experience = player.Experience; heldPlayer.OrdinaryGrowth = player.OrdinaryGrowth; heldPlayer.Revision = player.Revision;
                heldActor.Level = actor.Level; heldActor.Potential = actor.Potential; heldActor.Revision = actor.Revision;
            };
            string? denial = authorize(caller, true); if (denial is not null) return Reject(denial);
            if (!otherSaved() || !timer && !IsSaved) return Reject("ordinary_growth_save_pending", false);
            string code = recheck(); if (code.Length != 0) return Reject(code);
            handoff = true; commit(next, publish);
            if (published != 1 || contractFailed) { contractFailed = true; return Reject("ordinary_growth_commit_contract_failed", false); }
            return new(true, true, "");
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            // Production commit only throws these before replacement. A custom
            // commit that throws after publication violates the explicit contract.
            if (published != 0) contractFailed = true;
            return Reject(contractFailed ? "ordinary_growth_commit_contract_failed" : "ordinary_growth_save_failed", false);
        }
        catch (Exception error) when (error is InvalidDataException or InvalidOperationException or OverflowException or JsonException)
        {
            if (handoff || published != 0) contractFailed = true;
            return Reject(contractFailed ? "ordinary_growth_commit_contract_failed" : "ordinary_growth_admission_failed", !contractFailed);
        }
        finally { executing = false; }
    }
    private bool Owner(OrdinaryGrowthCaller caller, out StoredAdventurePlayer player, out LearningActor actor, out string code)
    {
        player = null!; actor = null!; code = "ordinary_growth_owner_required";
        if (caller is null || caller.OwnerToken <= 0 || !state.Characters.TryGetValue(caller.CharacterId, out var owned) || owned.Account != caller.Account ||
            owned.ProvenanceKind != AdventureInitialPolicy.ProvenanceKind || !state.AdventurePlayers.TryGetValue(caller.CharacterId, out var p) ||
            !state.Gameplay.Actors.TryGetValue(caller.CharacterId, out var a) || p.CharacterGeneration != caller.Generation || a.Generation != caller.Generation) return false;
        string? denied = authorize(caller, false); if (denied is not null) { code = denied; return false; }
        player = p; actor = a; code = ""; return true;
    }
    private string Eligibility(StoredAdventurePlayer player, LearningActor actor, int maximumLevel)
    {
        if (!AdventureInitialPolicy.ProfileValid(player) || actor.Potential is null ||
            state.CombatSkills.ContainsKey(player.CharacterId) || (state.ActiveSkills.ContainsKey(player.CharacterId)&&!ActiveSkills.ActiveSkillService.IsOrdinaryOwner(state,player.CharacterId)) ||
            !OrdinaryProgression.OrdinaryProgressionPolicy.GrowthProfileValid(player))
            return "ordinary_growth_profile_unsupported";
        if (player.OrdinaryGrowth is null && (actor.Level != 1 || actor.Potential != 0)) return "ordinary_growth_history_unknown";
        if (player.Hp <= 0 || actor.Travel is not { FightState: 0 }) return "ordinary_growth_actor_unavailable";
        if (player.Inventory.Equipment.ContainsKey(11)) return "ordinary_growth_book_unsupported";
        if (player.OrdinaryGrowth?.Receipts.LastOrDefault()?.Timer is { Completed: false }) return "ordinary_growth_timer_pending";
        if (actor.Level >= maximumLevel) return "ordinary_growth_level_cap";
        // Do not strand a Route0 newcomer beyond the existing <=12 admission window.
        if (actor.Level >= OrdinaryGrowthPolicy.LegacyMaximumLevel && player.OrdinaryProgression is null) return "ordinary_growth_progression_required";
        if (actor.Level < 1) return "ordinary_growth_history_unknown";
        if (player.Experience < catalog.Threshold(actor.Level + 1)) return "ordinary_growth_experience_insufficient";
        if (actor.Potential > int.MaxValue - catalog.Potential(actor.Level + 1)) return "ordinary_growth_potential_overflow";
        return "";
    }
    private OrdinaryGrowthResult Reject(string code, bool? saved = null) => new(false, saved ?? (IsSaved && otherSaved()), code);
    internal static long ReserveBytes(OnlineState state) => checked((long)state.AdventurePlayers.Values.Count(p => p.OrdinaryGrowth?.Receipts?.LastOrDefault()?.Timer is { Completed: false }) * OrdinaryGrowthPolicy.TimerReserveBytes);
    internal static bool TimerRevisionReserved(OnlineState state, uint id) =>
        state.AdventurePlayers.TryGetValue(id, out var player) && player.OrdinaryGrowth?.Receipts?.LastOrDefault()?.Timer is { Completed: false } &&
        (player.Revision >= AdventureInitialPolicy.MaximumRevision - 1 || state.Gameplay.Actors[id].Revision >= long.MaxValue - 1);
    internal static void Validate(OnlineState state)
    {
        OrdinaryProgression.OrdinaryProgressionPolicy.Validate(state);
        foreach (var (id, player) in state.AdventurePlayers)
        {
            var growth = player.OrdinaryGrowth; if (growth is null) continue;
            var actor = state.Gameplay.Actors[id];
            bool legacy = growth.PolicyId == OrdinaryGrowthPolicy.Id && growth.Version == 1;
            bool extended = growth.PolicyId == OrdinaryGrowthPolicy.ExtendedId && growth.Version == 2;
            if ((!legacy && !extended) || extended && player.OrdinaryProgression is null || growth.SourceSha256 != OrdinaryGrowthPolicy.SourceSha256 ||
                growth.ModuleSha256 != VerifiedPlayerGrowthEntry.ModuleSha256 || growth.Receipts is null || growth.Receipts.Count < (legacy ? 1 : OrdinaryGrowthPolicy.LegacyMaximumLevel) || growth.Receipts.Count > (legacy ? OrdinaryGrowthPolicy.LegacyMaximumLevel - 1 : OrdinaryGrowthPolicy.MaximumLevel - 1) || growth.Receipts.Any(r => r is null) ||
                state.CombatSkills.ContainsKey(id) || (state.ActiveSkills.ContainsKey(id)&&!ActiveSkills.ActiveSkillService.IsOrdinaryOwner(state,id)) || !OrdinaryProgression.OrdinaryProgressionPolicy.GrowthProfileValid(player) ||
                actor.Level != growth.Receipts.Count + 1 || actor.Potential != growth.Receipts.Sum(r => r.PotentialGain))
                throw new InvalidDataException("ordinary_growth_schema");
            HashSet<string> operations = []; long priorActor = 0, priorPlayer = 0, priorTime = player.CreatedUtc.ToUnixTimeMilliseconds();
            for (int index = 0; index < growth.Receipts.Count; index++)
            {
                var r = growth.Receipts[index]; int target = index + 2;
                if (r is null || !OrdinaryGrowthPolicy.RequestValid(r.RequestId) || !operations.Add(r.RequestId) || r.Generation != player.CharacterGeneration ||
                    r.TargetLevel != target || r.Cost != OrdinaryGrowthPolicy.Costs[target] || r.PotentialGain != OrdinaryGrowthPolicy.Potential(target) ||
                    r.ExpectedActorRevision < 1 || r.ExpectedActorRevision < priorActor || r.ExpectedActorRevision >= actor.Revision ||
                    r.ExpectedPlayerRevision < 1 || r.ExpectedPlayerRevision < priorPlayer || r.ExpectedPlayerRevision >= player.Revision ||
                    r.AcceptedUnixMs < priorTime || r.AcceptedUnixMs > DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() - OrdinaryGrowthPolicy.TimerDelayMs ||
                    r.Timer is not { } t || t.ContextPolicy != OrdinaryGrowthPolicy.TimerContext || t.Handle != index + 1 || t.Task2499 != 0 ||
                    t.DueUnixMs != r.AcceptedUnixMs + OrdinaryGrowthPolicy.TimerDelayMs)
                    throw new InvalidDataException("ordinary_growth_receipt_schema");
                if (t.Completed)
                {
                    if (t.CompletedUnixMs < t.DueUnixMs || t.CompletedUnixMs > DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() ||
                        t.CompletedActorRevision <= r.ExpectedActorRevision + 1 || t.CompletedActorRevision > actor.Revision ||
                        t.CompletedPlayerRevision <= r.ExpectedPlayerRevision + 1 || t.CompletedPlayerRevision > player.Revision)
                        throw new InvalidDataException("ordinary_growth_timer_completed_schema");
                    priorActor = t.CompletedActorRevision; priorPlayer = t.CompletedPlayerRevision; priorTime = t.CompletedUnixMs;
                }
                else if (index != growth.Receipts.Count - 1 || t.CompletedUnixMs != 0 || t.CompletedActorRevision != 0 || t.CompletedPlayerRevision != 0 ||
                    actor.Revision == long.MaxValue || player.Revision == AdventureInitialPolicy.MaximumRevision)
                    throw new InvalidDataException("ordinary_growth_timer_pending_schema");
            }
        }
    }
}
