using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.BusinessHost.OrdinaryProgression;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.Quest283Transactions;

internal sealed record Quest283Caller(uint CharacterId, int Generation, string Account, long OwnerToken);
internal enum Quest283Action { Accept, Finish }
internal sealed record Quest283Result(bool Accepted, bool Saved, string Code, bool WasReplay = false);

// Whole-store transaction; the optional production Host registration supplies
// real same-gate authority. Internal callers do not gain wire authority.
// The future host owns one synchronous serialization gate through this call.
// authorize: CURRENT authenticated selected owner, alive/stopped/no pending combat,
// no conflicting interaction. contact: server-owned 野叟/玄慈 contact for action.
// otherSaved: ALL OTHER source services, excluding this store's own whole hold.
// None of those callbacks may mutate canonical state or call external services.
internal sealed class Quest283Transaction(
    BusinessStore store,
    Func<Quest283Caller, bool, string?> authorize,
    Func<Quest283Caller, Quest283Action, string?> contact,
    Func<bool> otherSaved,
    TimeProvider clock)
{
    private bool executing, faulted;
    internal bool Faulted => faulted || store.WholeTransitionUnpublished || store.SecondLessonUnpublished ||
        store.HasUnpublishedDurableSnapshot?.Invoke() == true;
    internal Quest283Result Apply(Quest283Caller caller, Quest283Action action, Quest283Request request)
    {
        if (executing) return Reject("quest283_reentry");
        executing = true; bool ownsHold = false;
        try
        {
            // The aggregate store signal is a trusted callback too.
            if (Faulted) return Reject("quest283_cold_reload_required", false);
            Quest283Admission.RequireStoreAvailable(store);
            if (action is not (Quest283Action.Accept or Quest283Action.Finish) || request is null ||
                !OrdinaryGrowthPolicy.RequestValid(request.RequestId) || request.Generation < 1 ||
                request.ExpectedActorRevision < 1 || request.ExpectedPlayerRevision < 1 ||
                request.HostIntentSha256 is not null && !AdventureInitialPolicy.HashValid(request.HostIntentSha256))
                return Reject("quest283_request_invalid");
            BusinessStore.Validate(store.State);
            if (caller is null || caller.OwnerToken <= 0 ||
                !store.State.Characters.TryGetValue(caller.CharacterId, out var owned) || owned.Account != caller.Account ||
                owned.ProvenanceKind != AdventureInitialPolicy.ProvenanceKind ||
                !store.State.AdventurePlayers.TryGetValue(caller.CharacterId, out var heldPlayer) ||
                !store.State.Gameplay.Actors.TryGetValue(caller.CharacterId, out var heldActor) ||
                caller.Generation != heldPlayer.CharacterGeneration || caller.Generation != heldActor.Generation)
                return Reject("quest283_owner_required");
            var heldState = store.State; var heldGameplay = heldState.Gameplay;
            var heldPlayers = heldState.AdventurePlayers; var heldActors = heldGameplay.Actors;
            var heldCharacters = heldState.Characters; var heldAccounts = heldState.Accounts;
            var heldAccount = heldAccounts[caller.Account];
            var heldInventory = heldPlayer.Inventory; var heldEconomy = heldActor.Economy;
            var heldSkills = heldActor.Skills; var heldTravel = heldActor.Travel;
            var heldTasks = heldPlayer.Tasks; var heldGrowth = heldPlayer.OrdinaryGrowth;
            var heldGrowthReceipts = heldGrowth?.Receipts;
            var heldHunting = heldPlayer.NoviceHunting; var heldCrafting = heldPlayer.OrdinaryCrafting;
            var heldProgression = heldPlayer.OrdinaryProgression; var heldQuest = heldPlayer.Quest283;
            var heldResources = heldPlayer.CombatResources; var heldStorage = heldPlayer.OrdinaryStorage;
            var heldHeadgear = heldPlayer.HeadgearUse; var heldCity = heldPlayer.CityTour;
            var heldTraining = heldPlayer.StarterTraining; var heldTown = heldPlayer.StarterTown;
            var heldJournal = heldPlayer.FactionTravel; var heldJournalReceipts = heldJournal?.Receipts;
            var heldSkillIdentity = new Quest283SkillIdentity(heldState,caller.CharacterId);
            var heldBag = heldInventory.BagSlots; var heldEquipment = heldInventory.Equipment;
            var heldItems = heldInventory.Items; var heldStorageSlots = heldInventory.StorageSlots;
            void RequireHeldIdentity()
            {
                heldSkillIdentity.RequireUnchanged(store.State,caller.CharacterId);
                if (!ReferenceEquals(store.State, heldState) || !ReferenceEquals(heldState.Gameplay, heldGameplay) ||
                    !ReferenceEquals(heldState.AdventurePlayers, heldPlayers) || !ReferenceEquals(heldGameplay.Actors, heldActors) ||
                    !ReferenceEquals(heldState.Characters, heldCharacters) || !ReferenceEquals(heldState.Accounts, heldAccounts) ||
                    !heldPlayers.TryGetValue(caller.CharacterId, out var currentPlayer) || !ReferenceEquals(currentPlayer, heldPlayer) ||
                    !heldActors.TryGetValue(caller.CharacterId, out var currentActor) || !ReferenceEquals(currentActor, heldActor) ||
                    !heldCharacters.TryGetValue(caller.CharacterId, out var currentCharacter) || !ReferenceEquals(currentCharacter, owned) ||
                    !heldAccounts.TryGetValue(caller.Account, out var currentAccount) || !ReferenceEquals(currentAccount, heldAccount) ||
                    !ReferenceEquals(heldPlayer.Inventory, heldInventory) || !ReferenceEquals(heldActor.Economy, heldEconomy) ||
                    !ReferenceEquals(heldActor.Skills, heldSkills) || !ReferenceEquals(heldActor.Travel, heldTravel) ||
                    !ReferenceEquals(heldPlayer.Tasks, heldTasks) || !ReferenceEquals(heldPlayer.FactionTravel, heldJournal) ||
                    !ReferenceEquals(heldJournal?.Receipts, heldJournalReceipts) || !ReferenceEquals(heldPlayer.OrdinaryGrowth, heldGrowth) ||
                    !ReferenceEquals(heldGrowth?.Receipts, heldGrowthReceipts) || !ReferenceEquals(heldPlayer.NoviceHunting, heldHunting) ||
                    !ReferenceEquals(heldPlayer.OrdinaryCrafting, heldCrafting) || !ReferenceEquals(heldPlayer.OrdinaryProgression, heldProgression) ||
                    !ReferenceEquals(heldPlayer.Quest283, heldQuest) || !ReferenceEquals(heldPlayer.CombatResources, heldResources) ||
                    !ReferenceEquals(heldPlayer.OrdinaryStorage, heldStorage) || !ReferenceEquals(heldPlayer.HeadgearUse, heldHeadgear) ||
                    !ReferenceEquals(heldPlayer.CityTour, heldCity) || !ReferenceEquals(heldPlayer.StarterTraining, heldTraining) ||
                    !ReferenceEquals(heldPlayer.StarterTown, heldTown) || !ReferenceEquals(heldInventory.BagSlots, heldBag) ||
                    !ReferenceEquals(heldInventory.Equipment, heldEquipment) || !ReferenceEquals(heldInventory.Items, heldItems) ||
                    !ReferenceEquals(heldInventory.StorageSlots, heldStorageSlots))
                    throw new InvalidOperationException("quest283_canonical_identity_changed");
            }
            string? denied = authorize(caller, false); RequireHeldIdentity(); if (denied is not null) return Reject(denied);
            var previous = new[] { heldPlayer.Quest283?.Acceptance, heldPlayer.Quest283?.Completion }
                .FirstOrDefault(r => r?.Data.Request.RequestId == request.RequestId);
            string kind = action == Quest283Action.Accept ? "accept" : "finish";
            if (previous is not null)
                return previous.Data.Request == request && previous.Data.Action == kind
                    ? new(true, otherSaved(), "", true) : Reject("quest283_request_id_conflict");
            if (request.Generation != caller.Generation) return Reject("quest283_generation_stale");
            if (!otherSaved()) return Reject("quest283_other_save_pending", false);
            denied = authorize(caller, true); if (denied is not null) return Reject(denied);
            denied = contact(caller, action); if (denied is not null) return Reject(denied);
            long now = clock.GetUtcNow().ToUnixTimeMilliseconds();
            PreparedQuest283Prerequisites? prepared = null;
            if (action == Quest283Action.Accept)
            {
                if (heldPlayer.Quest283 is not null) return Reject("quest283_already_accepted");
                var admission = Quest283Admission.PrepareAccept(store, caller.CharacterId, request, now);
                if (!admission.Ready) return Reject(admission.Code);
                prepared = admission.Prepared!;
            }
            else
            {
                string code = FinishEligibility(store.State, heldPlayer, heldActor, request, now);
                if (code.Length > 0) return Reject(code);
            }
            string before = prepared?.BeforeSha256 ?? Quest283Admission.Fingerprint(store.State);
            var next = JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(store.State, BusinessStore.Json), BusinessStore.Json)!;
            var p = next.AdventurePlayers[caller.CharacterId]; var a = next.Gameplay.Actors[caller.CharacterId];
            long beforeExp = p.Experience;
            if (action == Quest283Action.Accept)
            {
                int slot = Enumerable.Range(2968, 10).First(s => p.Tasks[s] == 0);
                p.Tasks[slot] = Quest283Policy.Task;
                p.Tasks[3017] &= ~Quest283Policy.CompletionMask;
                p.Tasks[3359] = 21; // source1098 SET, not generic241 increment.
                p.Quest283 = new(); // source969, one persisted statistic.
            }
            else
            {
                int slot = Enumerable.Range(2968, 10).Single(s => p.Tasks[s] == Quest283Policy.Task);
                for (int offset = 0; offset <= 30; offset += 10) p.Tasks[slot + offset] = 0;
                p.Tasks[3017] |= Quest283Policy.CompletionMask;
                p.Experience = StarterStoryPolicy.AwardExperience(p.Experience, 500); //251 before783.
                StageProfile(p, a, request, now); // pure staging, no revision increment.
            }
            p.Revision = checked(p.Revision + 1); a.Revision = checked(a.Revision + 1);
            var history = p.OrdinaryGrowth?.Receipts ?? [];
            var receipt = Quest283Policy.Receipt(new(kind, request, now, a.Revision, p.Revision,
                beforeExp, p.Experience, a.Level, a.Potential!.Value, history.Count,
                OrdinaryProgressionPolicy.HistoryDigest(history), Quest283Policy.Completion282Hash(p),
                action == Quest283Action.Accept ? "" : p.Quest283!.Acceptance.Sha256));
            if (action == Quest283Action.Accept) p.Quest283!.Acceptance = receipt; else p.Quest283!.Completion = receipt;
            BusinessStore.Validate(next);
            if (!OnlineSnapshotCapacity.CanCommitStaged(next, OnlineSnapshotCapacity.ProtectedBytes(store.State)) ||
                !OnlineSnapshotCapacity.CanAdmitActor(next, 0)) return Reject("quest283_snapshot_capacity");
            var success = new Quest283Result(true, true, ""); // allocate BEFORE durable replace.
            void Fence()
            {
                RequireHeldIdentity();
                if (Quest283Admission.Fingerprint(store.State) != before) throw new InvalidOperationException("quest283_preimage_stale");
                string? code = authorize(caller, true) ?? contact(caller, action);
                if (code is not null) throw new InvalidOperationException(code);
                if (!otherSaved()) throw new InvalidOperationException("quest283_other_save_pending");
                RequireHeldIdentity();
                if (Quest283Admission.Fingerprint(store.State) != before) throw new InvalidOperationException("quest283_preimage_stale");
            }
            prepared?.RequireUnchanged(store);
            Fence();
            // The store owns replacement-attempted tracking. An exception after
            // any possible replacement is recovery-required, regardless of type.
            ownsHold = true;
            store.WritePreparedWholeTransition(next, before, Fence);
            // No callbacks, allocations or validations after this point. Retain
            // OnlineState, Gameplay, player, actor, inventory/economy identities.
            heldPlayer.Tasks = p.Tasks;
            heldPlayer.Experience = p.Experience;
            heldPlayer.Sect = p.Sect;
            heldPlayer.OrdinaryProgression = p.OrdinaryProgression;
            heldPlayer.Quest283 = p.Quest283;
            heldPlayer.Revision = p.Revision;
            heldActor.Revision = a.Revision;
            store.CompletePreparedWholePublication(); ownsHold = false;
            return success;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidOperationException or InvalidDataException or JsonException or OverflowException)
        {
            if (store.WholeTransitionUnpublished || store.WholeTransitionReplacementAttempted)
            {
                faulted = true; store.LatchWholeTransitionRecoveryRequired();
                return Reject("quest283_cold_reload_required", false);
            }
            return Reject(e is IOException or UnauthorizedAccessException ? "quest283_save_failed" : "quest283_admission_failed", false);
        }
        finally
        {
            if (ownsHold && !store.WholeTransitionUnpublished && !store.WholeTransitionReplacementAttempted)
                store.CompletePreparedWholePublication();
            if (ownsHold && (store.WholeTransitionUnpublished || store.WholeTransitionReplacementAttempted)) faulted = true;
            executing = false;
        }
    }
    internal static string FinishEligibility(OnlineState state, StoredAdventurePlayer p, LearningActor a, Quest283Request request, long now)
    {
        if (p.Quest283 is null) return "quest283_acceptance_required";
        if (p.Quest283.Completion is not null) return "quest283_already_completed";
        if (p.Revision != request.ExpectedPlayerRevision || a.Revision != request.ExpectedActorRevision) return "quest283_revision_stale";
        int reserve = FactionTravel.FactionTravelPolicy.ReservedRevisions(p);
        if (p.Revision >= AdventureInitialPolicy.MaximumRevision-reserve || a.Revision >= long.MaxValue-reserve) return "quest283_revision_exhausted";
        if (p.Hp <= 0 || !Quest283SkillCompatibility.FinishMapFightSupported(p,a) || p.Sect != 0 || p.Route != 0 || p.OrdinaryProgression is not null) return "quest283_actor_unavailable";
        if (!Quest283SkillCompatibility.PersistedIdle(state,p.CharacterId)) return "quest283_skill_pending";
        if (now < Quest283SkillCompatibility.LatestCompatibleTime(state,p.CharacterId)) return "quest283_clock_unsupported";
        if (p.OrdinaryGrowth?.Receipts.Any(r => !r.Timer.Completed) == true) return "quest283_growth_timer_pending";
        if ((OrdinaryCraftingPolicy.Pending(p) is not null || Jianxia2.BusinessHost.OrdinaryCrafting.OrdinaryCraftingRestHistory.Pending(p) is not null)) return "quest283_craft_pending";
        if (now < p.Quest283.Acceptance.Data.UnixMs || now > DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() ||
            p.OrdinaryGrowth?.Receipts.Any(r => r.Timer.CompletedUnixMs > now) == true ||
            (p.OrdinaryCrafting?.Receipts.Any(r => r.TerminalUnixMs > now) == true || Jianxia2.BusinessHost.OrdinaryCrafting.OrdinaryCraftingRestHistory.Times(p).Any(t=>t>now))) return "quest283_clock_unsupported";
        if (p.Inventory.FreeCells < 3 || p.Inventory.MaximumWeight - p.Inventory.CurrentWeight < 50) return "quest283_inventory_reserve";
        return "";
    }
    // v2 StageShaolinProfile is deliberately unchanged and not called here.
    private static void StageProfile(StoredAdventurePlayer p, LearningActor a, Quest283Request request, long now)
    {
        var receipts = p.OrdinaryGrowth?.Receipts ?? [];
        p.OrdinaryProgression = new()
        {
            Version = OrdinaryProgressionPolicy.Quest283Version, PolicyId = OrdinaryProgressionPolicy.Quest283Id,
            CreationSha256 = p.PolicySha256, RequestId = request.RequestId, Generation = request.Generation,
            ExpectedActorRevision = a.Revision, ExpectedPlayerRevision = p.Revision, AcceptedUnixMs = now,
            HistoricalReceiptCount = receipts.Count, HistoricalReceiptsSha256 = OrdinaryProgressionPolicy.HistoryDigest(receipts),
            EarnedPotentialAtAdoption = a.Potential!.Value
        };
        p.Sect = 1;
    }
    private static Quest283Result Reject(string code, bool saved = true) => new(false, saved, code);
}
