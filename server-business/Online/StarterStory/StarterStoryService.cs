using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CityTour;
using Jianxia2.BusinessHost.StarterTraining;
using Jianxia2.BusinessHost.StarterTown;
using Jianxia2.BusinessHost.NoviceHunting;
using Jianxia2.BusinessScripts;

namespace Jianxia2.BusinessHost.StarterStory;

// NEW transaction boundary: source-rule effects are applied in source success
// order to one private full OnlineState. Nothing is published until the owning
// store durably replaces that same full snapshot. This is not a claim about
// original GS exception, rollback, equipment-lifecycle or filesystem semantics.
internal sealed partial class StarterStoryService
{
    private readonly OnlineState state;
    private readonly StarterStoryCatalog catalog;
    private readonly AdventureNavigation navigation;
    private readonly Func<StarterStoryCaller, string?> authorize;
    private readonly Action<OnlineState, Action> commit;
    private readonly Func<bool> isSaved;
    private readonly Func<long, int, long> awardExperience;
    private readonly TimeProvider time;
    private bool executing, commitContractFailed;
    private readonly bool storageEnabled;
    internal bool Faulted => commitContractFailed;

    // authorize must check current authenticated selected owner plus all shared
    // unsaved-operation gates, including movement. commit must write(proposal),
    // then invoke the supplied preallocated no-throw publish exactly once, inline.
    // It must not call user code between disk replacement and publication.
    internal StarterStoryService(OnlineState state, StarterStoryCatalog catalog, AdventureNavigation navigation,
        Func<StarterStoryCaller, string?> authorize, Action<OnlineState, Action> commit,
        Func<bool> isSaved,
        Func<long, int, long>? awardExperience = null, TimeProvider? time = null, bool storageEnabled = false, StarterStoryMobileV2Catalog? mobileTaskFlow=null)
    {
        this.mobileTaskFlow=mobileTaskFlow;
        this.storageEnabled = storageEnabled;
        this.state = state ?? throw new ArgumentNullException(nameof(state));
        this.catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        this.navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));
        this.authorize = authorize ?? throw new ArgumentNullException(nameof(authorize));
        this.commit = commit ?? throw new ArgumentNullException(nameof(commit));
        this.isSaved = isSaved ?? throw new ArgumentNullException(nameof(isSaved));
        this.awardExperience = awardExperience ?? StarterStoryPolicy.AwardExperience;
        this.time = time ?? TimeProvider.System;
        Validate(state);MobileTaskFlowPolicy.Validate(state,mobileTaskFlow);
        if(mobileTaskFlow is not null&&state.AdventurePlayers.Values.Any(p=>p.MobileTaskFlow is not null&&MobileTaskSourceItemPolicy.CommittedTime(p)>this.time.GetUtcNow().ToUnixTimeMilliseconds()))throw new InvalidDataException("mobile_task_clock_rollback");
        if (catalog.CityTour is null && state.AdventurePlayers.Values.Any(p => p.CityTour is not null))
            throw new InvalidDataException("city_catalog_required_for_existing_state");
        if (catalog.CityTour is not null) { catalog.CityTour.RequireSavedProjections(state); CityTourContacts.Validate(navigation); }
        if (catalog.Town is null && state.AdventurePlayers.Values.Any(p => p.StarterTown is not null))
            throw new InvalidDataException("starter_town_catalog_required_for_existing_state");
        if (catalog.Town is not null) StarterTownContacts.Validate(navigation);
        if (catalog.Novice is not null) ValidateNoviceNavigation();
        if (NorthStorageEnabled && (!AdventureNavigation.TryQuantize(OrdinaryStorageNpcIdentity.NorthPosition.X, OrdinaryStorageNpcIdentity.NorthPosition.Z, out var north) ||
            !navigation.Contains(north) || !navigation.TryPlan(AdventureNavigation.NewSpawn, OrdinaryStorageNpcIdentity.NorthPosition.X,
                OrdinaryStorageNpcIdentity.NorthPosition.Z, out _, out _))) throw new InvalidDataException("north_storage_anchor_unreachable");
        if (NorthStorageEnabled && (!AdventureNavigation.TryQuantize(OrdinaryStorageNpcIdentity.EastPosition.X, OrdinaryStorageNpcIdentity.EastPosition.Z, out var east) ||
            !navigation.Contains(east) || !navigation.TryPlan(AdventureNavigation.NewSpawn, OrdinaryStorageNpcIdentity.EastPosition.X,
                OrdinaryStorageNpcIdentity.EastPosition.Z, out _, out _))) throw new InvalidDataException("east_storage_anchor_unreachable");
        if (catalog.Novice is null && state.AdventurePlayers.Values.Any(p=>p.NoviceHunting is not null))throw new InvalidDataException("novice_catalog_required_for_existing_state");
        if (catalog.Training is null && state.AdventurePlayers.Values.Any(p => p.StarterTraining is not null))
            throw new InvalidDataException("starter_training_catalog_required_for_existing_state");
        if (catalog.Training is not null)
        {
            StarterTrainingPolicy.ValidateNavigation(navigation);
            long now = this.time.GetUtcNow().ToUnixTimeMilliseconds();
            if (state.AdventurePlayers.Values.Any(p => p.StarterTraining is { } training && training.NextAttackUnixMs > now + 300_000))
                throw new InvalidDataException("starter_training_persisted_clock_future");
        }
    }

    private IReadOnlyList<AdventureNavigationNpc> BaseNpcBindings => catalog.Novice is not null ? NoviceContacts.AllNpcs : catalog.Town is not null ? StarterTownContacts.AllNpcs : catalog.CityTour is null ? AdventureNavigation.Npcs : CityTourContacts.ExtendedNpcs;
    private IReadOnlyList<AdventureNavigationNpc> BaseNpcBindingsFor(string gender) => catalog.Novice is not null ? NoviceContacts.ForGender(gender) : catalog.Town is not null ? StarterTownContacts.ForGender(gender) : catalog.CityTour is null ? AdventureNavigation.Npcs :
        gender == "female" ? CityTourContacts.FemaleNpcs : CityTourContacts.AllNpcs;
    private bool NorthStorageEnabled => storageEnabled && catalog.Novice is not null;
    private static readonly AdventureNavigationNpc NorthStorageNpc = new(OrdinaryStorageNpcIdentity.NorthKey,
        OrdinaryStorageNpcIdentity.NorthName, OrdinaryStorageNpcIdentity.GsHintX, OrdinaryStorageNpcIdentity.GsHintY,
        OrdinaryStorageNpcIdentity.NorthSpawnId, OrdinaryStorageNpcIdentity.NorthEntryId, OrdinaryStorageNpcIdentity.Model,
        OrdinaryStorageNpcIdentity.NorthPosition, OrdinaryStorageNpcIdentity.Heading, 1.3504020601085944,
        "Explicitly named original Unity north display; NEW GS100 semantic contact, not native GS spawn proof");
    private static readonly AdventureNavigationNpc EastStorageNpc = new(OrdinaryStorageNpcIdentity.EastKey,
        OrdinaryStorageNpcIdentity.EastName, OrdinaryStorageNpcIdentity.EastGsHintX, OrdinaryStorageNpcIdentity.EastGsHintY,
        OrdinaryStorageNpcIdentity.EastSpawnId, OrdinaryStorageNpcIdentity.EastEntryId, OrdinaryStorageNpcIdentity.Model,
        OrdinaryStorageNpcIdentity.EastPosition, OrdinaryStorageNpcIdentity.Heading, 0.7342375056399669,
        "Explicitly named original Unity east display; NEW GS100 semantic contact, not native GS spawn proof");
    private IReadOnlyList<AdventureNavigationNpc> WithStorageNpc(IReadOnlyList<AdventureNavigationNpc> npcs) =>
        NorthStorageEnabled ? npcs.Append(NorthStorageNpc).Append(EastStorageNpc).ToArray() : npcs;
    internal IReadOnlyList<AdventureNavigationNpc> NpcBindings => WithStorageNpc(mobileTaskFlow?.ContactNpcBindings??BaseNpcBindings);
    internal IReadOnlyList<AdventureNavigationNpc> NpcBindingsFor(string gender) => WithStorageNpc(mobileTaskFlow?.ContactNpcBindings??BaseNpcBindingsFor(gender));
    // Service-only menu capability. No synthetic quest and no task endpoint alias.
    internal bool CanOpenNpc(string key) => OffersNpc(key) || NorthStorageEnabled && (key is OrdinaryStorageNpcIdentity.NorthKey or OrdinaryStorageNpcIdentity.EastKey);
    private bool CanContactNorthStorage(AdventurePosition position, string key) => NorthStorageEnabled && key == OrdinaryStorageNpcIdentity.NorthKey &&
        navigation.Contains(position) && AdventureNavigation.TryQuantize(NorthStorageNpc.Position.X, NorthStorageNpc.Position.Z, out var target) &&
        AdventureNavigation.Distance(AdventureNavigation.Project(position), NorthStorageNpc.Position) <= AdventureNavigation.InteractionRadius &&
        navigation.ContainsSegment(position, target);
    private bool CanContactEastStorage(AdventurePosition position, string key) => NorthStorageEnabled && key == OrdinaryStorageNpcIdentity.EastKey &&
        navigation.Contains(position) && AdventureNavigation.TryQuantize(EastStorageNpc.Position.X, EastStorageNpc.Position.Z, out var target) &&
        AdventureNavigation.Distance(AdventureNavigation.Project(position), EastStorageNpc.Position) <= AdventureNavigation.InteractionRadius &&
        navigation.ContainsSegment(position, target);
    internal bool CanContactStorage(AdventurePosition position) => storageEnabled &&
        (CanContact(position, OrdinaryStorageNpcIdentity.WestKey) || CanContactNorthStorage(position, OrdinaryStorageNpcIdentity.NorthKey) || CanContactEastStorage(position, OrdinaryStorageNpcIdentity.EastKey));
    internal bool NoviceHuntingEnabled => catalog.Novice is not null;
    internal bool CityTourEnabled => catalog.CityTour is not null;
    internal bool StarterTrainingEnabled => catalog.Training is not null;
    internal bool OffersNpc(string key) => catalog.Definitions.Values.Any(d => d.FromKey == key || d.ToKey == key);
    internal bool CanContact(AdventurePosition position, string key) => navigation.CanContact(position, key) ||
        mobileTaskFlow is not null && MobileTaskNpcContacts.CanContact(navigation,position,key,mobileTaskFlow.ContactNpcBindings) ||
        catalog.CityTour is not null && CityTourContacts.CanContact(navigation, position, key) ||
        catalog.Town is not null && StarterTownContacts.CanContact(navigation, position, key) ||
        catalog.Novice is not null && NoviceContacts.CanContact(navigation, position, key) || CanContactNorthStorage(position, key) || CanContactEastStorage(position, key);

    internal StarterStoryReply Accept(StarterStoryCaller caller, string npcKey, int taskId, long expectedRevision) =>
        IsMobileV2(caller) ? ExecuteMobileV2(caller,npcKey,taskId,expectedRevision,false) :
        Execute(caller, expectedRevision, (player, actor) => AcceptCode(player, actor, npcKey, taskId), (next, player, actor, effects) =>
        {
            if (taskId == CityTourPolicy.FirstTask(player.Gender) && player.CityTour is null)
            {
                CityTourPolicy.Adopt(player, taskId, catalog.CityTour!.ConsumedIdentity(player.Gender));
                effects.Add(new("city-adoption", taskId, 1, 2, player.CityTour!.Kind));
            }
            if(taskId == 279) NovicePolicy.Adopt(player);
            if(NovicePolicy.IsTask(taskId))player.NoviceHunting!.Acceptances.Add(taskId,checked(player.Revision+1));
            int slot = Enumerable.Range(2968, 10).First(slot => player.Tasks[slot] == 0);
            long prior = player.Tasks[StarterStoryPolicy.CompletionVariable(taskId)]; player.Tasks[StarterStoryPolicy.CompletionVariable(taskId)] &= ~StarterStoryPolicy.CompletionMask(taskId);
            effects.Add(new("completion-bit-clear", taskId, prior, player.Tasks[StarterStoryPolicy.CompletionVariable(taskId)]));
            player.Tasks[slot] = taskId; effects.Add(new("active-task", slot, 0, taskId));
            if (catalog.Definitions[taskId].Actions is { } sourceActions)
                ApplySourceActions(player, actor, sourceActions.Accept, effects);
            else
            {
                prior = player.Tasks[3359]; player.Tasks[3359] = checked(prior + 1); effects.Add(new("task-variable-add", 241, prior, player.Tasks[3359], "3359"));
            }
            if (StarterTownPolicy.IsTask(taskId)) AcceptTown(player, taskId, effects);
            if (taskId == 268) effects.Add(new("statistic", 965, 0, 1, "MainTask_New6B"));
            if (taskId == 273)
            {
                //241 has already run; preserve source966 then706 order.
                effects.Add(new("statistic", 966, 0, 1, "MainTask_New11B"));
                StarterTrainingPolicy.Adopt(player);
                player.Tasks[slot + 10] = StarterTrainingPolicy.TriggerCountRepresentation;
                effects.Add(new("trigger-register", 706, 0, 6731, "type0/template1806; target-name新手练功木桩; count3"));
            }
        });

    internal StarterStoryReply Finish(StarterStoryCaller caller, string npcKey, int taskId, long expectedRevision) =>
        IsMobileV2(caller) ? ExecuteMobileV2(caller,npcKey,taskId,expectedRevision,true) :
        Execute(caller, expectedRevision, (player, actor) => FinishCode(player, actor, npcKey, taskId), (next, player, actor, effects) =>
        {
            int slot = ActiveSlot(player, taskId);
            // No item-condition deletion in261..263: condition7000 only observes
            // currently equipped identity, so the equipped reward remains owned.
            for (int offset = 0; offset <= 30; offset += 10)
            {
                long before = player.Tasks[slot + offset]; player.Tasks[slot + offset] = 0;
                effects.Add(new("active-task-clear", slot + offset, before, 0));
            }
            long prior = player.Tasks[StarterStoryPolicy.CompletionVariable(taskId)]; player.Tasks[StarterStoryPolicy.CompletionVariable(taskId)] |= StarterStoryPolicy.CompletionMask(taskId);
            effects.Add(new("completion-bit-set", taskId, prior, player.Tasks[StarterStoryPolicy.CompletionVariable(taskId)]));
            if (NovicePolicy.IsTask(taskId)) { ApplyNoviceRewards(player,actor,taskId,effects); return; }
            if (taskId == 273) { ApplyStarterTrainingRewards(player, actor, effects); return; }
            if (StarterTownPolicy.IsTask(taskId)) { ApplyTownRewards(player, actor, taskId, effects); return; }
            if (CityTourPolicy.IsCityTask(taskId))
            {
                ApplyCityRewards(player, actor, taskId, effects);
                return;
            }
            var sourceActions = catalog.Definitions[taskId].Actions ?? throw new InvalidDataException("starter_action_rules_required");
            ApplySourceActions(player, actor, sourceActions.Finish, effects);
        });

    // Equipment is a NEW authoritative transfer of an existing singleton owned
    // instance. It has no source NPC requirement. The client may identify only
    // the selected owned instance/generation and exact source slot2; it supplies
    // no item identity, stats, quantities, rewards, actor or currency values.
    internal StarterStoryReply Equip(StarterStoryCaller caller, long instanceId, int itemGeneration, int equipmentSlot, long expectedRevision) =>
        Execute(caller, expectedRevision, (player, actor) => EquipCode(player, actor, instanceId, itemGeneration, equipmentSlot),
            (next, player, actor, effects) =>
            {
                int cell = player.Inventory.BagSlots.IndexOf(instanceId);
                long old = player.Inventory.Equipment.GetValueOrDefault(equipmentSlot);
                player.Inventory.BagSlots[cell] = old;
                player.Inventory.Equipment[equipmentSlot] = instanceId;
                effects.Add(new("equipment", equipmentSlot, old, instanceId, "NEW owned-instance bag/equipment swap"));
            });

    internal StarterStoryReply Unequip(StarterStoryCaller caller, long instanceId, int itemGeneration, int equipmentSlot, long expectedRevision) =>
        Execute(caller, expectedRevision, (player, actor) => UnequipCode(player, instanceId, itemGeneration, equipmentSlot),
            (next, player, actor, effects) =>
            {
                int cell = player.Inventory.BagSlots.IndexOf(0);
                player.Inventory.Equipment.Remove(equipmentSlot); player.Inventory.BagSlots[cell] = instanceId;
                effects.Add(new("unequip", equipmentSlot, instanceId, 0, "NEW owned-instance equipment/bag transfer"));
            });

    internal StarterStoryView? View(StarterStoryCaller caller, string npcKey = "") =>
        TryContext(caller, out var player, out var actor, out _) ? Project(player, actor, npcKey) : null;

    private StarterStoryReply Execute(StarterStoryCaller caller, long expectedRevision,
        Func<StoredAdventurePlayer, LearningActor, string> canApply,
        Action<OnlineState, StoredAdventurePlayer, LearningActor, List<StarterStoryEffect>> stage)
    {
        if (executing) return Rejected("starter_reentry");
        if (commitContractFailed) return Rejected("starter_commit_contract_failed", false);
        if (!TryContext(caller, out var heldPlayer, out var heldActor, out string code)) return Rejected(code);
        if (expectedRevision != heldPlayer.Revision) return Rejected("starter_revision_stale");
        if (heldPlayer.Revision >= AdventureInitialPolicy.MaximumRevision || heldActor.Revision == long.MaxValue)
            return Rejected("starter_revision_exhausted");
        code = canApply(heldPlayer, heldActor);
        if (code.Length != 0) return Rejected(code);
        executing = true; int published = 0; bool handoff = false;
        try
        {
            BusinessStore.Validate(state); Validate(state);MobileTaskFlowPolicy.Validate(state,mobileTaskFlow);
            var next = JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json), BusinessStore.Json)!;
            var player = next.AdventurePlayers[caller.CharacterId]; var actor = next.Gameplay.Actors[caller.CharacterId];
            List<StarterStoryEffect> effects = [];
            stage(next, player, actor, effects);
            player.Revision = checked(player.Revision + 1); actor.Revision = checked(actor.Revision + 1);
            OrdinaryCombat.Ordinary35UpgradeCashTail.Capture(player,actor,heldActor.Economy!.Cash!.Value,heldActor.Revision);
            BusinessStore.Validate(next); Validate(next);MobileTaskFlowPolicy.Validate(next,mobileTaskFlow);
            if (!OnlineSnapshotCapacity.CanCommitStaged(next, OnlineSnapshotCapacity.ProtectedBytes(state)) || !OnlineSnapshotCapacity.CanAdmitActor(next, 0))
                return Rejected("starter_snapshot_capacity");
            // Complete allocations/projection before the write. Retain live
            // OnlineState, Gameplay, actor, player and economy object identities.
            var success = new StarterStoryReply(true, true, "", Project(player, actor, "",itemAuthorityState:next), effects.AsReadOnly());
            Action publish = () =>
            {
                if(++published != 1) { commitContractFailed = true; return; }
                heldPlayer.Tasks = player.Tasks; heldPlayer.Inventory = player.Inventory; heldPlayer.CityTour = player.CityTour; heldPlayer.StarterTraining = player.StarterTraining; heldPlayer.StarterTown = player.StarterTown; heldPlayer.NoviceHunting = player.NoviceHunting; heldPlayer.OrdinaryStorage = player.OrdinaryStorage; heldPlayer.HeadgearUse = player.HeadgearUse;
                heldPlayer.MobileTaskFlow=player.MobileTaskFlow;
                heldPlayer.OrdinaryPractice=player.OrdinaryPractice;
                heldPlayer.Ordinary35CashCheckpoints=player.Ordinary35CashCheckpoints;
                heldPlayer.Experience = player.Experience; heldPlayer.Revision = player.Revision;
                heldActor.Economy!.Cash = actor.Economy!.Cash; heldActor.Revision = actor.Revision;

            };
            // Revalidate the server owner/save gate and current canonical contact
            // immediately before the durable handoff. No await or external callback
            // is permitted to release the host gate in this synchronous operation.
            string? denied = authorize(caller);
            if (denied is not null) return Rejected(denied);
            if (!isSaved()) return Rejected("starter_existing_save_pending");
            if (expectedRevision != heldPlayer.Revision) return Rejected("starter_revision_stale");
            code = canApply(heldPlayer, heldActor);
            if (code.Length != 0) return Rejected(code);
            handoff = true; commit(next, publish);
            if (published != 1 || commitContractFailed) { commitContractFailed = true; return Rejected("starter_commit_contract_failed", false); }
            return success;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A durable handoff may replace the snapshot before throwing without publishing.
            // Its outcome is unknown; fence subsequent writes until authoritative recovery.
            if (handoff || published != 0) commitContractFailed = true;
            return Rejected(commitContractFailed ? "starter_commit_contract_failed" : "starter_save_failed", false);
        }
        catch (Exception ex) when (ex is InvalidDataException or InvalidOperationException or OverflowException or JsonException)
        {
            if (handoff || published != 0) commitContractFailed = true;
            return Rejected(commitContractFailed ? "starter_commit_contract_failed" : "starter_admission_failed", !commitContractFailed);
        }
        finally { executing = false; }
    }

    private bool TryContext(StarterStoryCaller caller, out StoredAdventurePlayer player, out LearningActor actor, out string code)
    {
        player = null!; actor = null!; code = "starter_owner_required";
        if (caller is null || caller.OwnerToken <= 0 || !state.Characters.TryGetValue(caller.CharacterId, out var owned) || owned.Account != caller.Account ||
            owned.ProvenanceKind != AdventureInitialPolicy.ProvenanceKind || !state.AdventurePlayers.TryGetValue(caller.CharacterId, out var p) ||
            !state.Gameplay.Actors.TryGetValue(caller.CharacterId, out var a) || caller.Generation != p.CharacterGeneration || caller.Generation != a.Generation) return false;
        string? denied = authorize(caller); if (denied is not null) { code = denied; return false; }
        if (!isSaved()) { code = "starter_existing_save_pending"; return false; }
        if (p.CharacterId != caller.CharacterId || a.Id != caller.CharacterId || p.Position.Map != a.Map ||
            p.Position.ScriptX != a.X || p.Position.ScriptY != a.Y || !navigation.Contains(p.Position) || p.Hp <= 0 ||
            a.Travel is not { FightState: 0 } || a.Economy?.Cash is null)
        { code = "starter_actor_unavailable"; return false; }
        try { ValidatePlayer(p, a, state.MobileMetricRecords.TryGetValue(caller.CharacterId,out var mobileMetric)&&MobileMedicineInventoryPolicy.HasMedicine(mobileMetric),allowHeadgearFocus:HeadgearFocus.HeadgearBirthPolicy.Authorised(state,p));
            if(p.CityTour is {} adoption) catalog.CityTour?.RequireSavedProjection(p.Gender,adoption.ConsumedProjectionIdentity); }
        catch (Exception error) when (error is InvalidDataException or OverflowException)
        { code = "starter_state_invalid"; return false; }
        if (p.CityTour is not null && catalog.CityTour is null) { code = "city_catalog_required_for_existing_state"; return false; }
        if (p.StarterTraining is not null && catalog.Training is null) { code = "starter_training_catalog_required_for_existing_state"; return false; }
        if (p.StarterTown is not null && catalog.Town is null) { code = "starter_town_catalog_required_for_existing_state"; return false; }
        if (p.NoviceHunting is not null && catalog.Novice is null) { code="novice_catalog_required"; return false; }
        player = p; actor = a; code = ""; return true;
    }

    private string AcceptCode(StoredAdventurePlayer player, LearningActor actor, string npcKey, int taskId)
    {
        if(player.MobileTaskFlow is not null)return MobileV2Code(player,actor,npcKey,taskId,false);
        if (!catalog.Definitions.TryGetValue(taskId, out var task) || !TaskVisible(player, taskId)) return "starter_task_unsupported";
        if (taskId is >= 261 and <= 263 && task.Conditions is null) return "starter_condition_missing";
        string contact = ContactCode(player, npcKey, task.FromKey); if (contact.Length != 0) return contact;
        if (Complete(player, taskId)) return "starter_task_completed";
        if (ActiveSlot(player, taskId) != 0) return "starter_task_already_accepted";
        if (!Enumerable.Range(2968, 10).Any(slot => player.Tasks[slot] == 0)) return "starter_task_slots_full";
        if (!HasRoom(player, task.AcceptReserve)) return "starter_inventory_reserve";
        if (task.Conditions is { } conditions && !ConditionsMet(conditions, player, actor, taskId, false)) return "starter_prerequisite";
        if (CityTourPolicy.IsCityTask(taskId))
        {
            if (catalog.CityTour is null || !Complete(player, CityTourPolicy.PreviousTask(taskId, player.Gender))) return "starter_prerequisite";
            if (taskId != CityTourPolicy.FirstTask(player.Gender) && player.CityTour is null) return "city_adoption_required";
        }
        else if (taskId > 261 && !Complete(player, taskId - 1)) return "starter_prerequisite";
        if (player.Tasks[3359] == int.MaxValue) return "starter_task_counter_exhausted";
        // Project the same ordered Int64 cash additions before any accept effects.
        long projectedCash = actor.Economy!.Cash!.Value;
        try
        {
            if (task.Actions is { } acceptActions)
                foreach (var action in acceptActions.Accept)
                    if (action.Kind == StarterStoryActionKind.Cash)
                        projectedCash = checked(projectedCash + action.Amount);
        }
        catch (OverflowException) { return "starter_cash_overflow"; }
        string itemCode = OrdinarySourceGrantCapacityCode(player, task.Actions?.Accept);
        if (itemCode.Length != 0) return itemCode;
        return OrdinarySourceVariableCode(player, taskId, task.Actions?.Accept, false);
    }
    private string FinishCode(StoredAdventurePlayer player, LearningActor actor, string npcKey, int taskId)
    {
        if(player.MobileTaskFlow is not null)return MobileV2Code(player,actor,npcKey,taskId,true);
        if (!catalog.Definitions.TryGetValue(taskId, out var task) || !TaskVisible(player, taskId)) return "starter_task_unsupported";
        if (taskId is >= 261 and <= 263 && task.Conditions is null) return "starter_condition_missing";
        string contact = ContactCode(player, npcKey, task.ToKey); if (contact.Length != 0) return contact;
        if (Complete(player, taskId)) return "starter_task_completed";
        if (ActiveSlot(player, taskId) == 0) return "starter_task_not_accepted";
        if (task.Conditions is { } conditions && !ConditionsMet(conditions, player, actor, taskId, true)) return "starter_equipment_required";
        if (taskId == 273 && !ObjectiveMet(player, taskId)) return "starter_training_objective_required";
        if (taskId == 274 && !ObjectiveMet(player, taskId)) return "starter_teacher_visit_required";
        if (taskId == 277 && !ObjectiveMet(player, taskId)) return "starter_team_required";
        if (!HasRoom(player, task.FinishReserve)) return "starter_inventory_reserve";
        if(taskId is 279 or 282 && !ObjectiveMet(player,taskId))return "novice_actual_items_required";
        if(taskId == 281 && player.Inventory.NextInstanceId > int.MaxValue)return "starter_item_identity_exhausted";
        if(taskId == 280 && actor.Economy!.Cash > long.MaxValue-50)return "starter_cash_overflow";
        if (task.Actions is { } sourceActions)
        {
            if (sourceActions.FinishItemCount != 0 && player.Inventory.NextInstanceId > int.MaxValue) return "starter_item_identity_exhausted";
            if (actor.Economy!.Cash > long.MaxValue - sourceActions.FinishCash) return "starter_cash_overflow";
        }
        if ((taskId is 264 or 265 or 266 or 267 or 268) && player.Inventory.NextInstanceId > int.MaxValue) return "starter_item_identity_exhausted";
        if (taskId == 273)
        {
            var plan = catalog.Training?.RewardPlan ?? throw new InvalidDataException("starter_training_reward_scope");
            if (actor.Economy!.Cash > long.MaxValue - plan.Cash) return "starter_cash_overflow";
        }
        if (taskId is 275 or 276 or 278)
        {
            var plan = catalog.Town?.RewardPlans[taskId] ?? throw new InvalidDataException("starter_town_reward_scope");
            if (actor.Economy!.Cash > long.MaxValue - plan.Cash) return "starter_cash_overflow";
        }
        if ((taskId is 269 or 270 or 271) && actor.Economy!.Cash > long.MaxValue - 50) return "starter_cash_overflow";
        string itemCode = OrdinarySourceGrantCapacityCode(player, task.Actions?.Finish);
        if (itemCode.Length != 0) return itemCode;
        return OrdinarySourceVariableCode(player, taskId, task.Actions?.Finish, true);
    }
    private bool TaskVisible(StoredAdventurePlayer player, int taskId) =>
        player.MobileTaskFlow is not null ? catalog.Definitions.ContainsKey(taskId) :
        taskId is >= 261 and <= 263 || taskId is >= 273 and <= 282 || CityTourPolicy.CityTasks(player.Gender).Contains(taskId);
    private string ContactCode(StoredAdventurePlayer player, string actualKey, string expectedKey)
    {
        if (actualKey != expectedKey) return "starter_wrong_npc";
        return CanContact(player.Position, actualKey) ? "" : "starter_npc_contact_required";
    }
    private static string EquipCode(StoredAdventurePlayer player, LearningActor actor, long id, int generation, int slot)
    {
        if (slot != StarterStoryCatalog.RewardEquipmentSlot) return "starter_equipment_slot_unsupported";
        if (!player.Inventory.Items.TryGetValue(id, out var item) || item.Generation != generation) return "starter_item_not_owned";
        if (!IsSourceWeapon(item) || item.EquipmentSlot != slot || item.RequiredLevel > actor.Level) return "starter_item_not_equippable";
        if (player.Inventory.Equipment.GetValueOrDefault(slot) == id) return "starter_item_already_equipped";
        if (!player.Inventory.BagSlots.Contains(id)) return "starter_item_not_in_bag";
        return "";
    }
    private static string UnequipCode(StoredAdventurePlayer player, long id, int generation, int slot)
    {
        if (slot != StarterStoryCatalog.RewardEquipmentSlot) return "starter_equipment_slot_unsupported";
        if (!player.Inventory.Items.TryGetValue(id, out var item) || item.Generation != generation) return "starter_item_not_owned";
        if (player.Inventory.Equipment.GetValueOrDefault(slot) != id) return "starter_item_not_equipped";
        return player.Inventory.FreeCells > 0 ? "" : "starter_inventory_full";
    }
    private static void Reset3378(StoredAdventurePlayer player, List<StarterStoryEffect> effects)
    {
        long before = player.Tasks[3378]; player.Tasks[3378] = 0; effects.Add(new("task-variable-set", 657, before, 0, "3378"));
    }
    private void GrantWeapon(StoredAdventurePlayer player, StarterStoryAction action, List<StarterStoryEffect> effects)
    {
        // Defense in depth after whole-phase admission, before any item mutation.
        string capacity = OrdinarySourceGrantCapacityCode(player, [action]);
        if (capacity.Length != 0) throw new InvalidDataException(capacity);
        int cell = player.Inventory.BagSlots.IndexOf(0);
        if (cell < 0) throw new InvalidDataException("starter_inventory_capacity");
        long id = player.Inventory.NextInstanceId;
        var reward = catalog.OriginalReward;
        var item = new StoredAdventureItem { InstanceId = id, Generation = 1, Genre = reward.Genre,
            Detail = reward.Detail, Particular = reward.Particular, Name = reward.Name,
            Quantity = 1, Weight = reward.Weight, RequiredLevel = reward.RequiredLevel,
            EquipmentSlot = StarterStoryCatalog.RewardEquipmentSlot, SourceCatalogSha256 = StarterStoryCatalog.SourceSha256 };
        player.Inventory.Items.Add(id, item); player.Inventory.BagSlots[cell] = id; player.Inventory.NextInstanceId = checked(id + 1);
        effects.Add(new("item-grant", action.SourceId, 0, id, action.Text));
    }
    private static bool ConditionsMet(StarterStoryConditionRules conditions, StoredAdventurePlayer player, LearningActor actor, int taskId, bool finish) =>
        // Unsupported ordinary leaf kinds must not become bypassable OR branches.
        !(finish?conditions.Finish:conditions.Accept).Any(c=>c.Kind==StarterStoryConditionKind.SourceItemAvailability) &&
        ((finish?conditions.FinishExpression:conditions.AcceptExpression) is null ||
            !(finish?conditions.Finish:conditions.Accept).Any(c=>c.Kind is StarterStoryConditionKind.SpecifiedTaskComplete or StarterStoryConditionKind.SpecifiedTaskNotTaken or StarterStoryConditionKind.PlayerSex)) &&
        conditions.Evaluate(finish, new StarterStoryConditionContext(actor.Level,
            (key, expected) => player.Tasks.TryGetValue(key, out long value) && value == expected,
            () => !StarterStoryPolicy.ValidRoute(player.Route),
            () => taskId > 261 && Complete(player, taskId - 1),
            // These kinds were not enabled in the ordinary evaluator. Sharing the
            // registry must not import the mobile profile's extra capabilities.
            _ => false,
            _ => false,
            condition => player.Inventory.Equipment.TryGetValue(condition.Key, out long id) &&
                player.Inventory.Items.TryGetValue(id, out var item) && IsSourceWeapon(item),
            (key, expected) => player.Tasks.TryGetValue(key, out long value) && value > expected,
            (key, expected, mode) => player.Tasks.TryGetValue(key,out long value) && GsTaskVariableComparison.Matches(value,expected,mode)));
    private static bool HasRoom(StoredAdventurePlayer p, TaskSpaceReserve reserve) => p.Inventory.FreeCells >= reserve.FreeCells &&
        (long)p.Inventory.MaximumWeight - p.Inventory.CurrentWeight >= reserve.FreeWeight;

    // NEW ordinary adapter safety, separate from the original per-phase reserve.
    // ApplySourceActions executes these lists in order. Its ordinary SourceItem
    // branch grants one pinned original reward weapon; no other supported action
    // changes item cells, carried weight or NextInstanceId. This is not a generic
    // configured-item adapter and must change together with GrantWeapon if that
    // adapter changes. Mobile schema4 and bounded legacy handlers do not use it.
    private string OrdinarySourceGrantCapacityCode(StoredAdventurePlayer player, IReadOnlyList<StarterStoryAction>? actions)
    {
        if (actions is null) return "";
        int freeCells = player.Inventory.FreeCells;
        long freeWeight = (long)player.Inventory.MaximumWeight - player.Inventory.CurrentWeight;
        long nextId = player.Inventory.NextInstanceId;
        foreach (var action in actions)
        {
            if (action.Kind != StarterStoryActionKind.SourceItem) continue;
            // Ordinary storage/equipment owns only the original singleton weapon.
            // Other source-admitted Item grants require the separate MobileV2 adapter.
            if (action.Text != "0,0,10015,1,1,-1,-1,-1,-1,-1,-1" || action.SourceName != StarterStoryCatalog.RewardName)
                return "starter_item_capability_unsupported";
            if (nextId > int.MaxValue) return "starter_item_identity_exhausted";
            if (freeCells < 1 || freeWeight < catalog.OriginalReward.Weight) return "starter_inventory_capacity";
            freeCells--; freeWeight -= catalog.OriginalReward.Weight; nextId++;
        }
        return "";
    }
    // Ordinary 261..263 storage protocol only; later handlers and MobileV2 own
    // their separate transitions. Project configured Tv actions, never repair them.
    private static string OrdinarySourceVariableCode(StoredAdventurePlayer player, int taskId,
        IReadOnlyList<StarterStoryAction>? actions, bool finish)
    {
        if (taskId is < 261 or > 263 || actions is null) return "";
        long counter = player.Tasks[3359], flag = player.Tasks[3378];
        try
        {
            foreach (var action in actions)
            {
                if (action.Kind is not (StarterStoryActionKind.AddTaskVariable or StarterStoryActionKind.SetTaskVariable)) continue;
                // The unchanged action compiler admits only these two variables.
                if (action.Key is not (3359 or 3378)) return "starter_task_variable_domain";
                long prior = action.Key == 3359 ? counter : flag;
                long value = action.Kind == StarterStoryActionKind.AddTaskVariable ? checked(prior + action.Amount) : action.Amount;
                if (action.Key == 3359) counter = value; else flag = value;
            }
            if (counter is < int.MinValue or > int.MaxValue || flag is < int.MinValue or > int.MaxValue)
                return "starter_task_variable_domain";
            // Accept adds one active task; Finish replaces active with completed.
            if (counter != checked(player.Tasks[3359] + (finish ? 0 : 1))) return "starter_task_progress_order";
            if (player.StarterTown is null && (taskId == 263 || Complete(player, 263) || ActiveSlot(player, 263) != 0) && flag != 0)
                return "starter_task3378_partial";
        }
        catch (OverflowException) { return "starter_task_variable_domain"; }
        return "";
    }
    private static int ActiveSlot(StoredAdventurePlayer p, int taskId) => p.MobileTaskFlow is not null ? MobileTaskFlowPolicy.Active(p,taskId) : Enumerable.Range(2968, 10).FirstOrDefault(slot => p.Tasks[slot] == taskId);
    private static bool Complete(StoredAdventurePlayer p, int taskId) => p.MobileTaskFlow is not null ? MobileTaskFlowPolicy.Complete(p,taskId) : (p.Tasks.GetValueOrDefault(StarterStoryPolicy.CompletionVariable(taskId)) & StarterStoryPolicy.CompletionMask(taskId)) != 0;
    private static bool ObjectiveMet(StoredAdventurePlayer p, int taskId) => taskId is 279 or 282 ? NovicePolicy.ObjectiveMet(p,taskId) : taskId == 274 ? p.Tasks[3378] == 1 : taskId == 277 ? StarterTownPolicy.HasTeam(p) : taskId == 273 ? p.StarterTraining?.TriggerCompleted == true : taskId != 263 ||
        (p.Inventory.Equipment.TryGetValue(StarterStoryCatalog.RewardEquipmentSlot, out long id) &&
        p.Inventory.Items.TryGetValue(id, out var item) && IsSourceWeapon(item));
    private static bool IsSourceWeapon(StoredAdventureItem item) => item.Genre == StarterStoryCatalog.RewardGenre &&
        item.Detail == StarterStoryCatalog.RewardDetail && item.Particular == StarterStoryCatalog.RewardParticular &&
        item.Name == StarterStoryCatalog.RewardName && item.Weight == StarterStoryCatalog.RewardWeight && item.Quantity == 1 &&
        item.RequiredLevel == StarterStoryCatalog.RewardRequiredLevel && item.EquipmentSlot == StarterStoryCatalog.RewardEquipmentSlot &&
        item.SourceCatalogSha256 == StarterStoryCatalog.SourceSha256;
    private StarterStoryReply Rejected(string code, bool? saved = null) => new(false, saved ?? isSaved(), code, null, Array.Empty<StarterStoryEffect>());
}

