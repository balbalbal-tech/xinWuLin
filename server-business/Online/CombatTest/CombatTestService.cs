using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.CombatTest;

// NEW isolated test mutations. Canonical HP/inventory/position remain the actual
// AdventurePlayer; level/potential remain the actual LearningActor. All changes
// are staged and validated before one durable full snapshot is replaced.
internal sealed partial class CombatTestService
{
    private readonly BusinessStore store;
    private readonly Func<CombatTestCaller, bool, string?> authorize;
    private readonly Func<CombatTestCaller, string?> contact;
    private readonly Func<bool> otherSaved;
    private readonly TimeProvider clock;
    private bool executing;
    private readonly Dictionary<long, MenuLease> menus = [];
    private sealed record MenuLease(uint CharacterId, int Generation, string Token, long Expires, long ActorRevision, long PlayerRevision);
    internal bool Enabled { get; }
    internal bool Faulted { get; private set; }
    internal bool IsSaved => !Faulted && !store.WholeTransitionUnpublished;
    internal const int MaximumReceipts = 1024, MaximumPlayers = 16;
    internal Func<OnlineState, uint, CombatTestActionRequest, long, string?>? ApplyExtraCommand { get; set; }
    // The returned closure is preallocated before replacement and MUST NOT throw.
    internal Func<OnlineState, uint, CombatTestActionRequest, (Action Validate, Action Publish)>? PrepareExtraPublication { get; set; }
    internal Func<OnlineState, uint, CombatTestSkillSnapshot, CombatTestSkillSnapshot>? DecorateSkill { get; set; }
    internal Func<OnlineState, uint, CombatTestState, CombatTestState>? DecorateState { get; set; }
    internal Func<string>? SourcePrimaryAdmission { get; set; }
    private string SourcePrimaryAdmissionCode()=>SourcePrimaryAdmission?.Invoke()??"combat_test_source_executor_unavailable";
    internal Action<string>? BeforeStageForTest { get; set; }
    internal CombatTestService(BusinessStore store, bool enabled, Func<CombatTestCaller, bool, string?> authorize,
        Func<CombatTestCaller, string?> contact, Func<bool> otherSaved, TimeProvider? clock = null, string? approachRulesSha256 = null)
    {
        if (!enabled && store.State.CombatTestWorld is not null) throw new InvalidDataException("combat_test_mode_required_for_existing_save");
        this.store = store; Enabled = enabled; this.authorize = authorize; this.contact = contact;
        this.otherSaved = otherSaved; this.clock = clock ?? TimeProvider.System;
        store.EnableCombatTestWorld(enabled, Now, approachRulesSha256); Validate(store.State);
    }
    private long Now => clock.GetUtcNow().ToUnixTimeMilliseconds();
    internal void Invalidate(long peerId) => menus.Remove(peerId);
    private static bool Token(string? value) => value is { Length: 32 } && value.All(c => char.IsAsciiHexDigit(c) && !char.IsAsciiLetterUpper(c));
    private bool Owned(CombatTestCaller caller, out StoredAdventurePlayer p, out LearningActor a, out string code)
    {
        p = null!; a = null!; code = "combat_test_owner_required";
        var state = store.State;
        if (!Enabled || state.CombatTestWorld is null) { code = "combat_test_disabled"; return false; }
        if (caller is null || caller.PeerId <= 0 || !state.Characters.TryGetValue(caller.CharacterId, out var c) || c.Account != caller.Account ||
            !state.AdventurePlayers.TryGetValue(caller.CharacterId, out var player) || !state.Gameplay.Actors.TryGetValue(caller.CharacterId, out var actor) ||
            actor.Generation != caller.Generation || player.CharacterGeneration != caller.Generation) return false;
        var deny = authorize(caller, false); if (deny is not null) { code = deny; return false; }
        p = player; a = actor; code = ""; return true;
    }
    internal CombatTestResult Open(CombatTestCaller caller)
    {
        if (!Owned(caller, out var p, out var a, out string code)) return Reject(code);
        if (!IsSaved || !otherSaved()) return Reject("combat_test_save_pending", false);
        code = authorize(caller, true) ?? contact(caller) ?? FreshProfileCode(store.State, caller.CharacterId);
        if (code.Length != 0) return Reject(code);
        menus[caller.PeerId] = new(caller.CharacterId, caller.Generation, Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant(),
            checked(Now + 30000), a.Revision, p.Revision);
        return new(true, true, "");
    }
    // Independent canonical skill producer: never invokes DecorateState or builds world/items/menu.
    internal IReadOnlyList<CombatTestSkillSnapshot>? ViewSkills(CombatTestCaller caller)
    {
        if (!IsSaved || !otherSaved() || !Owned(caller, out _, out _, out _)) return null;
        var state = store.State;
        var learned = state.CombatTestWorld!.Players.GetValueOrDefault(caller.CharacterId)?.Learned;
        if ((learned?.Count ?? 0) > CombatTestSkillSyncCodec.MaximumCount)
            throw new InvalidDataException("combat_test_skill_capacity");
        return (learned ?? []).OrderBy(x => x.Key)
            .Select(x => CombatTestCatalog.View(CombatTestCatalog.Definitions.Single(s => s.SkillId == x.Key), x.Value))
            .Select(s => DecorateSkill?.Invoke(state, caller.CharacterId, s) ?? s).ToArray();
    }
    internal CombatTestState? View(CombatTestCaller caller, int page = 0, bool skillsDetached = false)
    {
        if (!IsSaved || page < 0 || !Owned(caller, out var p, out var a, out _)) return null;
        var state = store.State; var row = state.CombatTestWorld!.Players.GetValueOrDefault(caller.CharacterId);
        int pageSize=CombatTestContract.PageSizeFor(row?.Combat?.DeploymentId);
        int count = row?.Learned.Count ?? 0, pages = skillsDetached ? 1 : Math.Max(1, (count + pageSize - 1) / pageSize);
        if (page >= pages) return null;
        var skills = skillsDetached ? Array.Empty<CombatTestSkillSnapshot>() : (row?.Learned ?? []).OrderBy(x => x.Key).Skip(page * pageSize).Take(pageSize)
            .Select(x => CombatTestCatalog.View(CombatTestCatalog.Definitions.Single(s => s.SkillId == x.Key), x.Value))
            .Select(s => DecorateSkill?.Invoke(state, caller.CharacterId, s) ?? s).ToArray();
        bool menuValid = menus.TryGetValue(caller.PeerId, out var menu) && menu.CharacterId == caller.CharacterId && menu.Generation == caller.Generation &&
            menu.Expires > Now && menu.ActorRevision == a.Revision && menu.PlayerRevision == p.Revision && contact(caller) is null;
        string denied = FreshProfileCode(state, caller.CharacterId);
        bool ready = IsSaved && otherSaved() && menuValid && denied.Length == 0;
        var view = new CombatTestState { CharacterId = caller.CharacterId, Generation = caller.Generation, Enabled = Enabled,
            ActorRevision = a.Revision, PlayerRevision = p.Revision, Revision = row?.Revision ?? 0, Level = a.Level, Potential = a.Potential ?? 0,
            NextLevelExperience = a.Level < 61 ? CombatTestCatalog.Thresholds[a.Level + 1] : 0, Hp = p.Hp, MaxHp = p.MaxHp,
            Mana = row?.Resources.Mana ?? 0, MaxMana = row?.Resources.MaxMana ?? 0, Stamina = row?.Resources.Stamina ?? 0, MaxStamina = row?.Resources.MaxStamina ?? 0,
            Map = p.Position.Map, SkillPage = page, SkillPageCount = pages, LearnedSkillCount = count, SkillCatalogSha256 = CombatTestCatalog.Sha256, LearnedSkillsSha256 = LearnedDigest(row),
            Skills = skills, MenuToken = menuValid ? menu!.Token : "", MenuExpiresUnixMs = menuValid ? menu!.Expires : 0,
            Menu = [new("level-60", "提升到60级", ready && a.Level < 60, a.Level >= 60 ? "combat_test_already_level60" : denied),
                new("learn-all-skills", "学习所有门派技能（1级）", ready && count == 0, count > 0 ? "combat_test_already_learned" : denied),
                new(CombatTestSourcePrimaryPolicy.Action,"NEW：均衡分配当前潜能并启用六族主伤害",ready&&a.Level==60&&a.Potential==333&&count>0&&row?.SourcePrimary is null&&SourcePrimaryAdmissionCode()=="",
                    row?.SourcePrimary is not null?"combat_test_source_already_enabled":SourcePrimaryAdmissionCode()!=""?SourcePrimaryAdmissionCode():a.Level!=60||count==0?"combat_test_training_required":denied),
                new("grant-equipment", "领取测试装备", ready), new("grant-potions", "补满测试药品", ready),
                new("grant-appearance-weapons", "领取外观测试武器", ready && row?.Items?.Grants.Any(g => g.Action == "grant-appearance-weapons") != true,
                    row?.Items?.Grants.Any(g => g.Action == "grant-appearance-weapons") == true ? "combat_test_appearance_weapons_already_owned" : denied),
                new(CombatTestBasicWeaponCatalog.Action,"NEW60级：领取竹木弓、判官笔、柳叶双刀（原文：新手禁用）",ready&&a.Level>=CombatTestBasicWeaponCatalog.MinimumLevel&&row?.Items?.Grants.Any(g=>g.Action==CombatTestBasicWeaponCatalog.Action)!=true,
                    a.Level<CombatTestBasicWeaponCatalog.MinimumLevel?"combat_test_basic_weapon_level60_required":row?.Items?.Grants.Any(g=>g.Action==CombatTestBasicWeaponCatalog.Action)==true?"combat_test_equipment_already_owned":denied),
                new(ConfiguredCombatTestItemCatalog.Action, "领取配置测试装备", ready && CombatTestItemPolicy.ConfiguredGrantUnavailable(p,row?.Items,ConfiguredCombatTestItemCatalog.Action) is null,
                    CombatTestItemPolicy.ConfiguredGrantUnavailable(p,row?.Items,ConfiguredCombatTestItemCatalog.Action) ?? denied),
                new("travel-out", "前往野外测试区", ready && a.Level == 60 && count > 0,
                    a.Level == 60 && count > 0 ? denied : "combat_test_training_required"),
                ..ConfiguredCombatTestItemCatalog.Registry.Definitions.Select(d=>
                {
                    string action=CombatTestItemPolicy.ConfiguredSingleAction(d.Key);
                    string? unavailable=CombatTestItemPolicy.ConfiguredGrantUnavailable(p,row?.Items,action);
                    return new CombatTestMenuOption(action,"领取配置装备："+d.Name,ready&&unavailable is null,unavailable??denied);
                }),
                ..ConfiguredConsumableCatalog.Registry.Definitions.Select(d=>
                {
                    string action=CombatTestItemPolicy.ConfiguredConsumableAction(d.Key);
                    string? unavailable=CombatTestItemPolicy.ConsumableGrantUnavailable(row?.Items,action);
                    return new CombatTestMenuOption(action,"领取配置药品（1个，仅一次）："+d.Name,ready&&unavailable is null,unavailable??denied);
                })],
            InventoryFreeCells = p.Inventory.FreeCells, InventoryWeight = p.Inventory.CurrentWeight, InventoryMaximumWeight = p.Inventory.MaximumWeight };
        return DecorateState?.Invoke(state, caller.CharacterId, view) ?? view;
    }
    private static string Intent(CombatTestActionRequest r) => AdventureInitialPolicy.Digest(JsonSerializer.Serialize(r with
        { RequestId = "", MenuToken = "", MovementSession = "" }, BusinessStore.Json));
    internal CombatTestResult Command(CombatTestCaller caller, CombatTestActionRequest request)
    {
        if (executing) return Reject("combat_test_reentry");
        if (Faulted || store.WholeTransitionUnpublished) return Reject("combat_test_recovery_required", false);
        if (!Owned(caller, out var heldPlayer, out var heldActor, out string code)) return Reject(code);
        if (request is null || request.Version != 1 || !Token(request.OperationId) || request.Generation != caller.Generation ||
            request.ExpectedActorRevision < 1 || request.ExpectedPlayerRevision < 1 || request.ExpectedTestRevision < 0 || !KnownAction(request.Action))
            return Reject("combat_test_request_invalid");
        var state = store.State; var world = state.CombatTestWorld!; var heldTest = world.Players.GetValueOrDefault(caller.CharacterId);
        // Owner and request checks precede policy validation, including observational replay.
        // No item ledger is manufactured for fresh/non-item commands.
        if (heldTest is not null)
        {
            try { CombatTestItemPolicy.ValidatePlayer(heldPlayer, heldTest, heldActor.Level); }
            catch (Exception e) when (e is InvalidDataException or OverflowException)
            { return Reject("combat_test_item_state_invalid"); }
        }
        string digest = Intent(request);
        // Authentication precedes even observational replay. Never use replay to
        // regrant, refill, change revisions, or bypass ownership after reconnect.
        var prior = heldTest?.Receipts.SingleOrDefault(r => r.OperationId == request.OperationId);
        if (prior is not null) return prior.IntentSha256 == digest ? new(true, IsSaved && otherSaved(), "", true) : Reject("combat_test_operation_conflict");
        if (!IsSaved || !otherSaved()) return Reject("combat_test_save_pending", false);
        string? denied = authorize(caller, true); if (denied is not null) return Reject(denied);
        code = FreshProfileCode(state, caller.CharacterId); if (code.Length != 0) return Reject(code);
        if (RequiresNpc(request.Action))
        {
            denied = contact(caller); if (denied is not null) return Reject(denied);
            if (!menus.TryGetValue(caller.PeerId, out var menu) || menu.CharacterId != caller.CharacterId || menu.Generation != caller.Generation ||
                menu.Token != request.MenuToken || menu.Expires <= Now || menu.ActorRevision != heldActor.Revision || menu.PlayerRevision != heldPlayer.Revision)
                return Reject("combat_test_menu_stale");
        }
        if (heldActor.Revision != request.ExpectedActorRevision || heldPlayer.Revision != request.ExpectedPlayerRevision || (heldTest?.Revision ?? 0) != request.ExpectedTestRevision)
            return Reject("combat_test_revision_stale");
        if (heldPlayer.Hp <= 0 && request.Action != "travel-return") return Reject("combat_test_actor_dead");
        code = MutationCapacityCode(state, caller.CharacterId, request.Action);
        if (code.Length != 0) return Reject(code);
        long now = Now; if (now < heldPlayer.CreatedUtc.ToUnixTimeMilliseconds() || now < world.CreatedUnixMs) return Reject("combat_test_clock_invalid");
        executing = true; int published = 0;
        try
        {
            BusinessStore.Validate(state); string before = PreparedWholeTransition.Fingerprint(state);
            var next = JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json), BusinessStore.Json)!;
            var p = next.AdventurePlayers[caller.CharacterId]; var a = next.Gameplay.Actors[caller.CharacterId];
            if (!next.CombatTestWorld!.Players.TryGetValue(caller.CharacterId, out var t))
            {
                t = new() { CharacterId = caller.CharacterId, Generation = caller.Generation, Revision = 0, CatalogSha256 = CombatTestCatalog.Sha256 };
                next.CombatTestWorld.Players.Add(caller.CharacterId, t);
            }
            BeforeStageForTest?.Invoke("before-stage");
            var coreCode = ApplyCore(next, caller.CharacterId, request);
            code = coreCode ?? (ApplyExtraCommand is null ? "combat_test_action_unimplemented" : ApplyExtraCommand(next, caller.CharacterId, request, now) ?? "");
            if (code.Length != 0) return Reject(code);
            a.Revision = checked(a.Revision + 1); p.Revision = checked(p.Revision + 1); t.Revision = checked(t.Revision + 1);
            t.Receipts.Add(new() { OperationId = request.OperationId, IntentSha256 = digest, Action = request.Action, AcceptedUnixMs = now,
                ActorRevision = a.Revision, PlayerRevision = p.Revision, TestRevision = t.Revision });
            BeforeStageForTest?.Invoke("after-stage"); BusinessStore.Validate(next); store.ValidateCombatTestExtra?.Invoke(next);
            if (!OnlineSnapshotCapacity.CanCommitStaged(next, OnlineSnapshotCapacity.ProtectedBytes(state)) || !OnlineSnapshotCapacity.CanAdmitActor(next, 0))
                return Reject("combat_test_snapshot_capacity");
            var extra = PrepareExtraPublication?.Invoke(next, caller.CharacterId, request);
            world.Players.EnsureCapacity(world.Players.Count + (heldTest is null ? 1 : 0));
            Action publish = () =>
            {
                if (++published != 1) throw new InvalidOperationException("combat_test_double_publication");
                // Assign only preallocated graph pieces; retained actor/player
                // identities are required by movement and all business services.
                heldActor.Level = a.Level; heldActor.Potential = a.Potential; heldActor.Revision = a.Revision;
                heldActor.Map = a.Map; heldActor.X = a.X; heldActor.Y = a.Y;
                heldActor.Travel!.FightState = a.Travel!.FightState;
                heldPlayer.Hp = p.Hp; heldPlayer.MaxHp = p.MaxHp; heldPlayer.Experience = p.Experience; heldPlayer.Revision = p.Revision;
                heldPlayer.Position = p.Position; heldPlayer.Inventory = p.Inventory;
                heldPlayer.MovementProfileId = p.MovementProfileId; heldPlayer.MovementProfileRevision = p.MovementProfileRevision;
                world.Players[caller.CharacterId] = t;
                extra?.Publish.Invoke();
            };
            void Fence()
            {
                extra?.Validate.Invoke();
                if (authorize(caller, true) is not null || (!store.WholeTransitionUnpublished && !otherSaved()) || PreparedWholeTransition.Fingerprint(state) != before)
                    throw new InvalidOperationException("combat_test_context_changed");
                if (RequiresNpc(request.Action) && contact(caller) is not null) throw new InvalidOperationException("combat_test_contact_changed");
            }
            Fence(); store.CommitCombatTest(next, publish, Fence);
            if (published != 1) { Faulted = true; return Reject("combat_test_publication_failed", false); }
            menus.Remove(caller.PeerId);
            return new(true, true, "");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException or OverflowException or JsonException)
        {
            Faulted |= published != 0 || store.WholeTransitionUnpublished;
            return Reject(Faulted ? "combat_test_recovery_required" : e is IOException or UnauthorizedAccessException ? "combat_test_save_failed" : "combat_test_admission_failed", !Faulted && e is not (IOException or UnauthorizedAccessException) && otherSaved());
        }
        finally { executing = false; }
    }
    internal static bool RequiresNpc(string action) => CombatTestItemPolicy.IsGrantAction(action)||action is CombatTestSourcePrimaryPolicy.Action or "level-60" or "learn-all-skills" or "travel-out";
    internal static bool KnownAction(string action) => CombatTestItemPolicy.IsGrantAction(action)||action is CombatTestSourcePrimaryPolicy.Action or "level-60" or "learn-all-skills" or "equip" or "unequip" or "use-potion" or CombatTestBagOrder.Action or CombatTestUnequipAll.Action or CombatTestFillEmpty.Action or CombatTestBagMove.Action or CombatTestEquipmentBagDrop.Action or "travel-out" or "travel-return" or "cast-skill" or "reset-monsters";
    private string? ApplyCore(OnlineState next, uint id, CombatTestActionRequest request)
    {
        if(request.Action!=CombatTestEquipmentBagDrop.Action&&request.EquipmentBagDrop is not null)return "combat_test_extraneous_fields";
        if(request.Action==CombatTestEquipmentBagDrop.Action&&(request.EquipmentBagDrop is null||!CombatTestEquipmentBagDrop.Cells(request.EquipmentSlot,request.EquipmentBagDrop.TargetCell)||request.TargetMap!=0||request.SkillId!=0||request.TargetId!=0||request.TargetGeneration!=0||request.ExpectedTargetRevision!=0||request.SkillLevel!=0||request.CombatEpoch!=""||request.MenuToken!=""))return "combat_test_extraneous_fields";
        if(request.Action!=CombatTestBagMove.Action&&request.BagMove is not null)return "combat_test_extraneous_fields";
        if(request.Action==CombatTestBagMove.Action&&(request.BagMove is null||request.EquipmentSlot!=0||request.TargetMap!=0||request.SkillId!=0||request.TargetId!=0||request.TargetGeneration!=0||request.ExpectedTargetRevision!=0||request.SkillLevel!=0||request.CombatEpoch!=""||request.MenuToken!=""))return "combat_test_extraneous_fields";
        if((request.Action==CombatTestBagOrder.Action||request.Action==CombatTestUnequipAll.Action||request.Action==CombatTestFillEmpty.Action) && (request.ItemInstanceId!=0||request.ItemGeneration!=0||request.EquipmentSlot!=0||
            request.TargetMap!=0||request.SkillId!=0||request.TargetId!=0||request.TargetGeneration!=0||request.ExpectedTargetRevision!=0||
            request.SkillLevel!=0||request.CombatEpoch!=""||request.MenuToken!=""))return "combat_test_extraneous_fields";
        if ((request.Action=="grant-appearance-weapons"||request.Action==CombatTestBasicWeaponCatalog.Action||CombatTestItemPolicy.IsConfiguredGrant(request.Action)||CombatTestItemPolicy.TryConfiguredConsumable(request.Action,out _)) && (request.TargetMap != 0 || request.SkillId != 0 ||
            request.TargetId != 0 || request.TargetGeneration != 0 || request.ExpectedTargetRevision != 0 || request.SkillLevel != 0 || request.CombatEpoch != ""))
            return "combat_test_extraneous_fields";
        if (request.Action is not (CombatTestSourcePrimaryPolicy.Action or "level-60" or "learn-all-skills")) return null;
        if (request.ItemInstanceId != 0 || request.ItemGeneration != 0 || request.EquipmentSlot != 0 || request.TargetMap != 0 || request.SkillId != 0 ||
            request.TargetId != 0 || request.TargetGeneration != 0 || request.ExpectedTargetRevision != 0 || request.SkillLevel != 0 || request.CombatEpoch != "") return "combat_test_extraneous_fields";
        var a = next.Gameplay.Actors[id]; var p = next.AdventurePlayers[id]; var t = next.CombatTestWorld!.Players[id];
        if(request.Action==CombatTestSourcePrimaryPolicy.Action)
        {
            if(t.SourcePrimary is not null)return "combat_test_source_already_enabled";
            string admission=SourcePrimaryAdmissionCode();if(admission!="")return admission;
            if(a.Level!=60||a.Potential!=333||p.Position.Map!=100||t.Learned.Count==0)return "combat_test_source_activation_required";
            t.SourcePrimary=CombatTestSourcePrimaryPolicy.Create(next,id,request.OperationId);a.Potential=0;return "";
        }
        if (request.Action == "learn-all-skills")
        {
            if (t.Learned.Count != 0) return "combat_test_already_learned";
            foreach (var skill in CombatTestCatalog.Definitions) t.Learned.Add(skill.SkillId, 1);
            return "";
        }
        if (a.Level >= 60 || t.Growth is not null) return "combat_test_already_level60";
        if (a.Level != 1 || a.Potential != 0 || p.Sect != 0 || p.Route != 0) return "combat_test_growth_origin_required";
        int potential = CombatTestCatalog.EarnedPotential(a.Level, 60);
        t.Growth = new() { OperationId = request.OperationId, FromLevel = a.Level, PotentialBefore = a.Potential.Value, PotentialGain = potential,
            UpLevelSha256 = CombatTestCatalog.UpLevelSha256, LifeLevelSha256 = CombatTestCatalog.LifeLevelSha256, MaxHpBefore = p.MaxHp, HpGain = 3000 - p.MaxHp };
        // Original no-route intrinsic table at60: HP3000, MP70. No full-heal,
        // expenditure, fictitious source callback or allocation is manufactured.
        a.Level = 60; a.Potential = checked(a.Potential.Value + potential); p.MaxHp = 3000;
        p.Hp = Math.Min(p.MaxHp, checked(p.Hp + t.Growth.HpGain));
        t.Resources.MaxMana = 70; t.Resources.Mana = 70;
        // Explicit NEW neutral stamina bridge until native stamina is recovered.
        t.Resources.MaxStamina = 100; t.Resources.Stamina = 100;
        CombatTestItems.CombatTestItemPolicy.CompleteDefaultLoadoutIfReady(next, id);
        return "";
    }
    private CombatTestResult Reject(string code, bool? saved = null) => new(false, saved ?? (IsSaved && otherSaved()), code);
}
