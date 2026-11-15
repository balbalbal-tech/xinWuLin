using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryCrafting;

// NEW bounded recipe1 adapter. Paid reservation, output and terminal receipt are
// one durable proposal. No offline completion and no implied eating/regeneration.
internal sealed partial class OrdinaryCraftingService
{
    private readonly OnlineState state;
    private readonly Func<OrdinaryCraftingCaller, bool, string?> authorize;
    private readonly Func<bool> otherSaved;
    private readonly Action<OnlineState, Action> commit;
    private readonly TimeProvider time;
    private readonly bool restEnabled;
    private readonly string epoch = Guid.NewGuid().ToString("N");
    private readonly HashSet<(uint Character, int Generation, string Request)> interrupted = [];
    private bool executing, faulted;
    internal bool IsSaved => !faulted;
    internal bool Faulted => faulted;
    internal OrdinaryCraftingService(OnlineState state, string root, Func<OrdinaryCraftingCaller, bool, string?> authorize,
        Func<bool> otherSaved, Action<OnlineState, Action> commit, TimeProvider? time = null, bool restEnabled = false)
    {
        if(OrdinaryRestDefinitions.Policy!=OrdinaryRestModel.Policy||OrdinaryRestDefinitions.PolicyVersion!=OrdinaryRestModel.Version||
            OrdinaryRestDefinitions.DurationMs!=OrdinaryRestModel.DurationMs||OrdinaryRestDefinitions.MaximumCredit!=OrdinaryRestModel.Credit||
            OrdinaryRestDefinitions.MaximumStamina!=OrdinaryRestModel.MaximumStamina||OrdinaryRestDefinitions.MaximumAttempts!=OrdinaryRestModel.MaximumAttempts||
            !OrdinaryRestCreationPolicy.Known(new(OrdinaryRestDefinitions.CreationId,OrdinaryRestDefinitions.CreationVersion,OrdinaryRestDefinitions.CreationSha256)))
            throw new InvalidDataException("rest_wire_policy_mismatch");
        this.restEnabled=restEnabled;
        this.state = state; this.authorize = authorize; this.otherSaved = otherSaved; this.commit = commit;
        this.time = time ?? TimeProvider.System; _ = new OrdinaryCraftingCatalog(root); Validate(state);
    }
    private long Now => time.GetUtcNow().ToUnixTimeMilliseconds();
    internal bool HasPending(uint id) => state.AdventurePlayers.TryGetValue(id, out var p) && (OrdinaryCraftingPolicy.Pending(p) is not null || OrdinaryCraftingRestHistory.Pending(p) is not null);
    internal OrdinaryCraftingState? View(OrdinaryCraftingCaller caller)
    {
        if (!Owner(caller, out var p, out var a, out _)) return null;
        var c = p.OrdinaryCrafting; var pending = OrdinaryCraftingPolicy.Pending(p); var last = c?.Receipts.LastOrDefault();
        string code = Eligibility(p, a, 1);
        if (code.Length == 0) code = authorize(caller, true) ?? "";
        if (code.Length == 0 && (!otherSaved() || !IsSaved)) code = "craft_save_pending";
        OrdinaryCraftingOffer Offer(int id)
        {
            string reason = Eligibility(p, a, id);
            if (reason.Length == 0) reason = authorize(caller, true) ?? "";
            if (reason.Length == 0 && (!otherSaved() || !IsSaved)) reason = "craft_save_pending";
            return new(OrdinaryCraftingCatalog.RecipeFor(id, 1), reason.Length == 0, reason);
        }
        int stamina = c?.Stamina ?? OrdinaryCraftingPolicy.InitialStamina;
        return new(caller.CharacterId, caller.Generation, a.Revision, p.Revision, c is not null, p.RestCreation is null?OrdinaryCraftingPolicy.Id:OrdinaryRestModel.Policy, p.RestCreation is null?OrdinaryCraftingDefinitions.Version:OrdinaryRestModel.Version,
            stamina, OrdinaryCraftingPolicy.InitialStamina, pending is null ? 0 : OrdinaryCraftingPolicy.RecipeCost(pending.RecipeId), stamina, code.Length == 0, code, OrdinaryCraftingCatalog.Recipe(1),
            pending is null ? null : new(pending.RequestId, pending.StartedUnixMs, pending.DueUnixMs, pending.RecipeId),
            last is null ? null : new(last.RequestId, last.Status, last.Code, last.ItemInstanceId, last.RecipeId), new[] { Offer(1), Offer(2) }) { Rest=RestView(caller,p,a), BagFreeCells=IsSaved&&otherSaved()?p.Inventory.FreeCells:null };
    }
    internal OrdinaryCraftingResult Start(OrdinaryCraftingCaller caller, OrdinaryCraftingStartRequest request)
    {
        if (!Owner(caller, out var p, out var a, out var code)) return Reject(code);
        if (!Valid(request)) return Reject("craft_request_invalid");
        if (request.Generation != caller.Generation) return Reject("craft_generation_stale");
        var old = p.OrdinaryCrafting?.Receipts.SingleOrDefault(r => r.RequestId == request.RequestId);
        if (old is not null) return old.RecipeId == request.RecipeId && Same(old, request)
            ? new(true, IsSaved && otherSaved(), old.Code, true) : Reject("craft_request_id_conflict");
        if (p.OrdinaryCrafting?.RestReceipts?.Any(r => r.Start.Id == request.RequestId || r.Cancel?.Id == request.RequestId) == true || p.OrdinaryCrafting?.Receipts.Any(r => r.CancelRequestId == request.RequestId) == true) return Reject("craft_request_id_conflict");
        if (!OrdinaryCraftingDefinitions.KnownId(request.RecipeId)) return Reject("craft_recipe_unsupported");
        code = Eligibility(p, a, request.RecipeId); if (code.Length != 0) return Reject(code);
        if (request.ExpectedActorRevision != a.Revision || request.ExpectedPlayerRevision != p.Revision) return Reject("craft_revision_stale");
        long now = Now;
        if (now < p.CreatedUtc.ToUnixTimeMilliseconds() || now > DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() - OrdinaryCraftingPolicy.DurationMs) return Reject("craft_clock_unsupported");
        return Transaction(caller, p, a, true, (np, na) =>
        {
            if (np.OrdinaryCrafting is null)
            {
                np.OrdinaryCrafting = new() { OriginalCreationPolicySha256 = np.PolicySha256, Generation = caller.Generation,
                    AdoptionActorRevision = na.Revision, AdoptionPlayerRevision = np.Revision,
                    Version = np.RestCreation is null ? OrdinaryCraftingDefinitions.Version : OrdinaryRestModel.Version,
                    PolicyId = np.RestCreation is null ? OrdinaryCraftingPolicy.Id : OrdinaryRestModel.Policy,
                    RestReceipts = np.RestCreation is null ? null : [] };
                na.Skills.Add(1, new(1, 1, 1, 0));
            }
            np.OrdinaryCrafting.Stamina -= OrdinaryCraftingPolicy.RecipeCost(request.RecipeId);
            np.OrdinaryCrafting.Receipts.Add(new() { RequestId = request.RequestId, Generation = caller.Generation, RecipeId = request.RecipeId,
                ExpectedActorRevision = request.ExpectedActorRevision, ExpectedPlayerRevision = request.ExpectedPlayerRevision,
                StartedUnixMs = now, DueUnixMs = now + OrdinaryCraftingPolicy.DurationMs, ExecutionEpoch = epoch, OwnerSession = caller.OwnerToken, StartPosition = np.Position });
        });
    }
    internal OrdinaryCraftingResult Cancel(OrdinaryCraftingCaller caller, OrdinaryCraftingCancelRequest request)
    {
        if (!Owner(caller, out var p, out var a, out var code)) return Reject(code);
        if (!Valid(request) || !OrdinaryCraftingPolicy.RequestValid(request.CraftRequestId)) return Reject("craft_request_invalid");
        if (request.Generation != caller.Generation) return Reject("craft_generation_stale");
        var receipt = p.OrdinaryCrafting?.Receipts.SingleOrDefault(r => r.RequestId == request.CraftRequestId);
        var prior = p.OrdinaryCrafting?.Receipts.SingleOrDefault(r => r.CancelRequestId == request.RequestId);
        if (prior is not null) return prior == receipt && prior.CancelExpectedActorRevision == request.ExpectedActorRevision && prior.CancelExpectedPlayerRevision == request.ExpectedPlayerRevision
            ? new(true, IsSaved && otherSaved(), prior.Code, true) : Reject("craft_request_id_conflict");
        if (p.OrdinaryCrafting?.RestReceipts?.Any(r => r.Start.Id == request.RequestId || r.Cancel?.Id == request.RequestId) == true || p.OrdinaryCrafting?.Receipts.Any(r => r.RequestId == request.RequestId) == true) return Reject("craft_request_id_conflict");
        if (receipt is not { Status: "pending" }) return Reject("craft_not_pending");
        if (request.ExpectedActorRevision != a.Revision || request.ExpectedPlayerRevision != p.Revision) return Reject("craft_revision_stale");
        return Finish(caller, p, a, "craft_cancelled", request);
    }
    // Record the interruption even when disk replacement fails. Same connection
    // reselect cannot turn its failed logout cancellation into a completed craft.
    internal OrdinaryCraftingResult Interrupt(OrdinaryCraftingCaller caller)
    {
        if (!Owner(caller, out var p, out var a, out var code)) return Reject(code);
        if (OrdinaryCraftingRestHistory.Pending(p) is not null) return TickRest(caller,p,a,true);
        var pending = OrdinaryCraftingPolicy.Pending(p); if (pending is null) return Reject("craft_not_pending");
        interrupted.Add((caller.CharacterId, caller.Generation, pending.RequestId));
        return Finish(caller, p, a, "craft_interrupted", null);
    }
    internal OrdinaryCraftingResult Tick(OrdinaryCraftingCaller caller)
    {
        if (!Owner(caller, out var p, out var a, out var code)) return Reject(code);
        if (OrdinaryCraftingRestHistory.Pending(p) is not null) return TickRest(caller,p,a,false);
        var pending = OrdinaryCraftingPolicy.Pending(p); if (pending is null) return Reject("craft_not_pending");
        bool stop = pending.ExecutionEpoch != epoch || pending.OwnerSession != caller.OwnerToken || interrupted.Contains((caller.CharacterId, caller.Generation, pending.RequestId)) ||
            pending.StartPosition != p.Position || p.Hp <= 0 || a.Travel is not { FightState: 0 };
        if (stop) return Finish(caller, p, a, "craft_interrupted", null);
        if (Now < pending.DueUnixMs) return Reject("craft_not_due");
        code = OutputRoom(p);
        return Finish(caller, p, a, code, null);
    }
    private OrdinaryCraftingResult Finish(OrdinaryCraftingCaller caller, StoredAdventurePlayer p, LearningActor a, string reason, OrdinaryCraftingCancelRequest? cancel)
    {
        long now = Now;
        if (now < OrdinaryCraftingPolicy.Pending(p)!.StartedUnixMs) return Reject("craft_clock_unsupported");
        return Transaction(caller, p, a, false, (np, na) =>
        {
            var r = OrdinaryCraftingPolicy.Pending(np)!;
            r.Code = reason; r.Status = reason.Length == 0 ? "completed" : "cancelled";
            r.TerminalUnixMs = now; r.TerminalActorRevision = na.Revision + 1; r.TerminalPlayerRevision = np.Revision + 1;
            if (cancel is not null) { r.CancelRequestId = cancel.RequestId; r.CancelExpectedActorRevision = cancel.ExpectedActorRevision; r.CancelExpectedPlayerRevision = cancel.ExpectedPlayerRevision; }
            if (reason.Length != 0) np.OrdinaryCrafting!.Stamina += OrdinaryCraftingPolicy.RecipeCost(r.RecipeId);
            else
            {
                var recipe = OrdinaryCraftingDefinitions.Recipe(r.RecipeId);
                long id = np.Inventory.NextInstanceId++;
                np.Inventory.Items.Add(id, new() { InstanceId = id, Generation = 1, Genre = recipe.OutputGenre, Detail = recipe.OutputDetail, Particular = recipe.OutputParticular,
                    Name = recipe.Name, Quantity = 1, Weight = recipe.OutputWeight, RequiredLevel = 1, EquipmentSlot = 0, SourceCatalogSha256 = OrdinaryCraftingPolicy.SourceSha256 });
                np.Inventory.BagSlots[np.Inventory.BagSlots.IndexOf(0)] = id; r.ItemInstanceId = id;
            }
        }, fullAdmission: reason.Length == 0);
    }
    private OrdinaryCraftingResult Transaction(OrdinaryCraftingCaller caller, StoredAdventurePlayer held, LearningActor actor, bool start, Action<StoredAdventurePlayer, LearningActor> stage, bool fullAdmission = false)
    {
        if (executing) return Reject("craft_reentry");
        if (faulted) return Reject("craft_commit_contract_failed", false);
        if (!otherSaved()) return Reject("craft_save_pending", false);
        // Terminal refunds need identity/durability, but never need a still-active
        // craft pose or NPC context. Start and successful completion use full gate.
        string? denial = authorize(caller, start || fullAdmission); if (denial is not null) return Reject(denial);
        // A terminal spends the pending command already included in the aggregate.
        int reserve = OrdinaryStorage.OrdinaryStoragePolicy.ReservedRevisions(held) + (start ? 2 : 0);
        if (actor.Revision > long.MaxValue - reserve || held.Revision > AdventureInitialPolicy.MaximumRevision - reserve) return Reject("craft_revision_exhausted");
        long ar = actor.Revision, pr = held.Revision; executing = true; int published = 0; bool handoff = false;
        try
        {
            BusinessStore.Validate(state);
            var next = JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json), BusinessStore.Json)!;
            var p = next.AdventurePlayers[caller.CharacterId]; var a = next.Gameplay.Actors[caller.CharacterId];
            stage(p, a); p.Revision++; a.Revision++;
            BusinessStore.Validate(next);
            if (!OnlineSnapshotCapacity.CanCommitStaged(next, OnlineSnapshotCapacity.ProtectedBytes(state)) || !OnlineSnapshotCapacity.CanAdmitActor(next, 0)) return Reject("craft_snapshot_capacity");
            Action publish = () =>
            {
                if (++published != 1) { faulted = true; return; }
                held.OrdinaryCrafting = p.OrdinaryCrafting; held.Inventory = p.Inventory; held.Revision = p.Revision;
                actor.Skills = a.Skills; actor.Revision = a.Revision;
            };
            denial = authorize(caller, start || fullAdmission); if (denial is not null) return Reject(denial);
            if (!otherSaved()) return Reject("craft_save_pending", false);
            if (ar != actor.Revision || pr != held.Revision) return Reject("craft_revision_stale");
            handoff = true; commit(next, publish);
            if (published != 1 || faulted) { faulted = true; return Reject("craft_commit_contract_failed", false); }
            return new(true, true, "");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        { if (handoff || published != 0) faulted = true; return Reject(faulted ? "craft_commit_contract_failed" : "craft_save_failed", false); }
        catch (Exception e) when (e is InvalidDataException or InvalidOperationException or OverflowException or JsonException)
        { if (handoff || published != 0) faulted = true; return Reject(faulted ? "craft_commit_contract_failed" : "craft_admission_failed", !faulted); }
        finally { executing = false; }
    }
    private bool Owner(OrdinaryCraftingCaller c, out StoredAdventurePlayer p, out LearningActor a, out string code)
    {
        p = null!; a = null!; code = "craft_owner_required";
        if (c is null || c.OwnerToken <= 0 || !state.Characters.TryGetValue(c.CharacterId, out var owned) || owned.Account != c.Account || owned.ProvenanceKind != AdventureInitialPolicy.ProvenanceKind ||
            !state.AdventurePlayers.TryGetValue(c.CharacterId, out var player) || !state.Gameplay.Actors.TryGetValue(c.CharacterId, out var actor) || player.CharacterGeneration != c.Generation || actor.Generation != c.Generation) return false;
        string? denied = authorize(c, false); if (denied is not null) { code = denied; return false; }
        p = player; a = actor; code = ""; return true;
    }
    private string Eligibility(StoredAdventurePlayer p, LearningActor a, int recipeId)
    {
        if (!AdventureInitialPolicy.ProfileValid(p) || state.CombatSkills.ContainsKey(p.CharacterId) || (state.ActiveSkills.ContainsKey(p.CharacterId)&&!ActiveSkills.ActiveSkillService.IsOrdinaryOwner(state,p.CharacterId)) || (p.CombatResources is not null&&!OrdinaryCombat.OrdinaryCombatTrainingPolicy.IsResourceShapeValid(p.CombatResources)) ||
            p.Sect != 0 || p.Route != 0 || p.MaxHp != AdventureInitialPolicy.InitialHp) return "craft_profile_unsupported";
        if (p.OrdinaryCrafting is null && a.Skills.ContainsKey(1)) return "craft_history_unknown";
        if (p.Hp <= 0 || a.Travel is not { FightState: 0 }) return "craft_actor_unavailable";
        if (p.OrdinaryGrowth?.Receipts.LastOrDefault()?.Timer is { Completed: false }) return "craft_growth_pending";
        if (OrdinaryCraftingPolicy.Pending(p) is not null || OrdinaryCraftingRestHistory.Pending(p) is not null) return "craft_pending";
        if (p.OrdinaryCrafting?.Receipts.Count >= OrdinaryCraftingPolicy.MaximumReceipts) return "craft_history_capacity";
        if ((p.OrdinaryCrafting?.Stamina ?? OrdinaryCraftingPolicy.InitialStamina) < OrdinaryCraftingPolicy.RecipeCost(recipeId)) return "craft_stamina_insufficient";
        return OutputRoom(p);
    }
    private static string OutputRoom(StoredAdventurePlayer p) => p.Inventory.FreeCells < 1 ? "craft_inventory_full" :
        p.Inventory.CurrentWeight > p.Inventory.MaximumWeight ? "craft_weight_exceeded" : p.Inventory.NextInstanceId > int.MaxValue ? "craft_item_identity_exhausted" : "";
    private static bool Valid(OrdinaryCraftingCommand r) => OrdinaryCraftingPolicy.RequestValid(r.RequestId) && r.Generation > 0 && r.ExpectedActorRevision > 0 && r.ExpectedPlayerRevision > 0;
    private static bool Same(StoredCraftReceipt r, OrdinaryCraftingCommand q) => r.Generation == q.Generation && r.ExpectedActorRevision == q.ExpectedActorRevision && r.ExpectedPlayerRevision == q.ExpectedPlayerRevision;
    private OrdinaryCraftingResult Reject(string code, bool? saved = null) => new(false, saved ?? (IsSaved && otherSaved()), code);
    internal static long ReserveBytes(OnlineState s) => (long)s.AdventurePlayers.Values.Count(p => OrdinaryCraftingPolicy.Pending(p) is not null) * OrdinaryCraftingPolicy.TerminalReserveBytes + OrdinaryCraftingRestHistory.ReserveBytes(s);
    // Keep the pre-existing storage/quest caller surface loaf-only.
    internal static bool IsOwnedProduct(StoredAdventurePlayer p, StoredAdventureItem i) => OrdinaryCraftingPolicy.IsProduct(i) && IsOwnedRecipeProduct(p, i);
    internal static bool IsOwnedRecipeProduct(StoredAdventurePlayer p, StoredAdventureItem i)
    {
        var receipts = p.OrdinaryCrafting?.Receipts.Where(r => r.Status == "completed" && r.ItemInstanceId == i.InstanceId).ToArray();
        if (receipts is not { Length: 1 } || !OrdinaryCraftingDefinitions.KnownId(receipts[0].RecipeId)) return false;
        var recipe = OrdinaryCraftingDefinitions.Recipe(receipts[0].RecipeId);
        return i.Generation == 1 && i.Name == recipe.Name && i.Quantity == 1 && i.Genre == recipe.OutputGenre && i.Detail == recipe.OutputDetail &&
            i.Particular == recipe.OutputParticular && i.Weight == recipe.OutputWeight && i.RequiredLevel == 1 && i.EquipmentSlot == 0 && i.SourceCatalogSha256 == OrdinaryCraftingPolicy.SourceSha256;
    }
    internal static void Validate(OnlineState s)
    {
        foreach (var (id, p) in s.AdventurePlayers)
        {
            var c = p.OrdinaryCrafting; var a = s.Gameplay.Actors[id];
            if (c is not null)
            {
                if (!AdventureInitialPolicy.ProfileValid(p) || s.CombatSkills.ContainsKey(id) || (s.ActiveSkills.ContainsKey(id)&&!ActiveSkills.ActiveSkillService.IsOrdinaryOwner(s,id)) || (p.CombatResources is not null&&!OrdinaryCombat.OrdinaryCombatTrainingPolicy.IsResourceShapeValid(p.CombatResources)) ||
                    !OrdinaryCraftingRestHistory.PolicyMatches(s,p,c) || c.SourceSha256 != OrdinaryCraftingPolicy.SourceSha256 || c.OriginalCreationPolicySha256 != p.PolicySha256 ||
                    c.Generation != p.CharacterGeneration || c.AdoptionActorRevision < 1 || c.AdoptionActorRevision >= a.Revision || c.AdoptionPlayerRevision < 1 || c.AdoptionPlayerRevision >= p.Revision ||
                    c.Stamina is < 0 or > OrdinaryCraftingPolicy.InitialStamina || c.Receipts is not { Count: >= 1 and <= OrdinaryCraftingPolicy.MaximumReceipts } || c.Receipts.Any(r => r is null) ||
                    !a.Skills.TryGetValue(1, out var skill) || skill != new LifeSkill(1, 1, 1, 0)) throw new InvalidDataException("craft_schema");
                HashSet<string> ids = []; HashSet<long> products = []; long ar = c.AdoptionActorRevision, pr = c.AdoptionPlayerRevision, at = p.CreatedUtc.ToUnixTimeMilliseconds();
                foreach (var r in c.Receipts)
                {
                    if (!OrdinaryCraftingPolicy.RequestValid(r.RequestId) || !ids.Add(r.RequestId) || r.Generation != c.Generation || !OrdinaryCraftingDefinitions.KnownId(r.RecipeId) ||
                        r.ExpectedActorRevision < ar || r.ExpectedActorRevision >= a.Revision || r.ExpectedPlayerRevision < pr || r.ExpectedPlayerRevision >= p.Revision ||
                        r.StartedUnixMs < at || r.StartedUnixMs > DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() - OrdinaryCraftingPolicy.DurationMs || r.DueUnixMs != r.StartedUnixMs + OrdinaryCraftingPolicy.DurationMs ||
                        !Guid.TryParseExact(r.ExecutionEpoch, "N", out _) || r.OwnerSession <= 0 || !AdventureInitialPolicy.PositionDomain(r.StartPosition)) throw new InvalidDataException("craft_receipt");
                    if (r.Status == "pending")
                    {
                        if (r != c.Receipts[^1] || r.TerminalUnixMs != 0 || r.TerminalActorRevision != 0 || r.TerminalPlayerRevision != 0 || r.ItemInstanceId != 0 || r.Code != "" ||
                            a.Revision == long.MaxValue || p.Revision == AdventureInitialPolicy.MaximumRevision) throw new InvalidDataException("craft_pending_schema");
                    }
                    else
                    {
                        if (r.Status is not ("completed" or "cancelled") || r.TerminalUnixMs < r.StartedUnixMs || r.TerminalUnixMs > DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() ||
                            r.TerminalActorRevision <= r.ExpectedActorRevision + 1 || r.TerminalActorRevision > a.Revision || r.TerminalPlayerRevision <= r.ExpectedPlayerRevision + 1 || r.TerminalPlayerRevision > p.Revision)
                            throw new InvalidDataException("craft_terminal_schema");
                        if (r.Status == "completed" ? r.TerminalUnixMs < r.DueUnixMs || r.Code != "" || r.ItemInstanceId < 1 || r.ItemInstanceId >= p.Inventory.NextInstanceId || !products.Add(r.ItemInstanceId) :
                            r.ItemInstanceId != 0 || r.Code is not ("craft_cancelled" or "craft_interrupted" or "craft_inventory_full" or "craft_weight_exceeded" or "craft_item_identity_exhausted"))
                            throw new InvalidDataException("craft_output_receipt");
                        ar = r.TerminalActorRevision; pr = r.TerminalPlayerRevision; at = r.TerminalUnixMs;
                    }
                    if (r.CancelRequestId.Length != 0)
                    {
                        if (!OrdinaryCraftingPolicy.RequestValid(r.CancelRequestId) || !ids.Add(r.CancelRequestId) || r.Status != "cancelled" || r.Code != "craft_cancelled" ||
                            r.CancelExpectedActorRevision != r.TerminalActorRevision - 1 || r.CancelExpectedPlayerRevision != r.TerminalPlayerRevision - 1) throw new InvalidDataException("craft_cancel_receipt");
                    }
                    else if (r.CancelExpectedActorRevision != 0 || r.CancelExpectedPlayerRevision != 0 || r.Code == "craft_cancelled") throw new InvalidDataException("craft_cancel_missing");
                }
                OrdinaryCraftingRestHistory.ValidateResourceHistory(s,p,a.Revision);
            }
            // Shape-only: full source/history validation runs later through Storage.
            OrdinaryLoafDiscard.OrdinaryLoafDiscardPolicy.ValidateShape(p.LoafDiscards);
            // Every completed recipe1 issuance must remain live or have exactly one
            // authenticated consumption. This is driven by issuance, not by the
            // presence of the optional discard ledger (which could be removed).
            foreach (var receipt in c?.Receipts.Where(r => r.Status == "completed" && r.RecipeId == 1) ?? [])
            {
                var retained = p.Inventory.Items.Values.Where(i => i.InstanceId == receipt.ItemInstanceId)
                    .Concat(p.NoviceHunting?.Completions.Values.SelectMany(q => q.Consumed).Where(i => i.InstanceId == receipt.ItemInstanceId) ?? [])
                    .Concat((p.LoafDiscards?.Receipts ?? []).Where(r => r.Command.InstanceId == receipt.ItemInstanceId).Select(r => r.Consumed))
                    .ToArray();
                if (retained.Length != 1 || retained[0] is null || retained[0].InstanceId != receipt.ItemInstanceId || !IsOwnedProduct(p, retained[0]))
                    throw new InvalidDataException("craft_recipe1_issuance_conservation");
            }
            foreach (var item in p.Inventory.Items.Values)
                if ((OrdinaryCraftingPolicy.IsKnownRecipeProduct(item) || item.SourceCatalogSha256 == OrdinaryCraftingPolicy.SourceSha256) && !IsOwnedRecipeProduct(p, item)) throw new InvalidDataException("craft_unowned_product");
        }
    }
}
