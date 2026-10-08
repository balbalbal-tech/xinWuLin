using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterStory;

if (args.Length != 2) throw new ArgumentException("usage: StarterStory.Tests repository-root report-json");
string root = Path.GetFullPath(args[0]), report = Path.GetFullPath(args[1]);
string temporary = Path.Combine(Path.GetTempPath(), "starter-story-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(temporary);
int assertions = 0; List<string> checks = [];
void Check(bool condition, string label) { assertions++; if (!condition) throw new InvalidOperationException("starter_assertion:" + label); }
void Reject(Action action, string label)
{
    assertions++; try { action(); } catch (Exception ex) when (ex is InvalidDataException or JsonException) { return; }
    throw new InvalidOperationException("starter_accepted:" + label);
}
T Copy<T>(T state) => JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json), BusinessStore.Json)!;
string Dir(string label) => Path.Combine(temporary, label);
try
{
    var catalog = StarterStoryCatalog.Load(Path.Combine(root, "server-business/Online", StarterStoryCatalog.ResourceRelativePath));
    Check(catalog.Definitions.Count == 3 && catalog.Definitions[261].Name == "拜见野叟" && catalog.Definitions[263].Name == "第一次装备", "exact finite original task names");
    Check(catalog.Definitions[261].FinishDialogue.Count == 0 && catalog.Definitions[262].FinishDialogue.Count == 0 &&
        catalog.Definitions[263].FinishDialogue.Single().EndsWith("           ", StringComparison.Ordinal), "source empty dialogue and trailing whitespace preserved");
    Check(catalog.Definitions[263].AcceptDialogue.Single().Contains("侠少护腕", StringComparison.Ordinal) && catalog.Definitions.Values.All(d => d.AcceptTip == ""), "original equipment instruction; source tip cell24 remains empty");
    Check(StarterStoryPolicy.CompletionMask(261) == 4096 && StarterStoryPolicy.CompletionMask(262) == 8192 && StarterStoryPolicy.CompletionMask(263) == 16384, "declared one-based ordinal mask policy");
    string chainDir = Dir("chain");
    using (var f = new StoryFixture(root, chainDir))
    {
        var stateRef = f.Store.State; var gameplayRef = stateRef.Gameplay; var actorsRef = gameplayRef.Actors;
        var playerRef = f.Player; var actorRef = f.Actor; var economyRef = f.Actor.Economy;
        Check(f.Player.Tasks.Values.All(v => v == 0) && f.Player.Experience == 0 && f.Player.Inventory.Items.Count == 0, "new player has no autoaccepted tutorial or reward");
        f.At("yesou"); var view = f.Service.View(f.Caller, "yesou")!;
        Check(view.Tasks.Single(t => t.TaskId == 261).CanAccept && !view.Tasks.Single(t => t.TaskId == 262).CanAccept, "actual contact offers original earliest eligible step only");
        Check(view.Tasks.Single(t => t.TaskId == 261).AcceptDialogue.Single().Contains("<color=green>野叟<color>", StringComparison.Ordinal) &&
            !view.Tasks.Single(t => t.TaskId == 261).AcceptDialogue.Single().Contains("NpcName", StringComparison.Ordinal), "source dialogue placeholder resolves original giver name");
        Check(f.Finish(261, "yesou").Code == "starter_task_not_accepted", "cannot finish unaccepted task");
        Check(f.Accept(262, "yesou").Code == "starter_prerequisite", "cannot skip261");
        Check(f.Accept(652, "yesou").Code == "starter_task_unsupported", "regional story not invented");
        var accepted = f.Accept(261, "yesou");
        Check(accepted.Accepted && accepted.Saved && f.Player.Tasks[2968] == 261 && f.Player.Tasks[3359] == 1 && f.Player.Experience == 0, "accept261 really persists original slot and counter only");
        int writes = f.Writes; byte[] before = f.Bytes();
        Check(f.Accept(261, "yesou").Code == "starter_task_already_accepted" && f.Writes == writes && before.SequenceEqual(f.Bytes()), "repeat acceptance does not increment counter or write");
        var finished = f.Finish(261, "yesou");
        Check(finished.Accepted && f.Player.Experience == 10 && f.Actor.Level == 1 && f.Actor.Potential == 0 && f.Player.Tasks[3016] == 4096 && f.Player.Tasks[2968] == 0,
            "finish261 yields real EXP10 and original bit; no implicit level or potential");
        Check(finished.State!.MainTaskNew1B == 1 && finished.Effects.Select(e => e.Kind).SequenceEqual(new[] { "active-task-clear", "active-task-clear", "active-task-clear", "active-task-clear", "completion-bit-set", "experience", "statistic" }), "source completion-before-EXP-before-stat order");
        writes = f.Writes; before = f.Bytes();
        Check(f.Finish(261, "yesou").Code == "starter_task_completed" && before.SequenceEqual(f.Bytes()) && f.Writes == writes, "repeat finish grants nothing");
        Check(f.Accept(261, "yesou").Code == "starter_task_completed", "completed task cannot be reaccepted");
        Check(f.Accept(262, "yesou").Accepted && f.Player.Tasks[3359] == 2, "source next step unlocked after261");
        Check(f.Finish(262, "yesou").Code == "starter_wrong_npc", "262 requires weapon seller, not giver");
        Check(f.Finish(262, "weapons").Code == "starter_npc_contact_required", "NPC key alone cannot grant distance authority");
        f.At("weapons"); finished = f.Finish(262, "weapons");
        Check(finished.Accepted && f.Player.Experience == 20 && f.Player.Inventory.Items.Count == 1 && f.Player.Inventory.BagSlots[0] == 1 && f.Player.Inventory.CurrentWeight == 35, "first exact weapon reward is actual owned bag instance");
        var item = f.Player.Inventory.Items[1];
        Check(item.Particular == 10015 && item.Genre == 0 && item.Detail == 0 && item.Generation == 1 && item.Name == "侠少护腕" && item.EquipmentSlot == 2 && item.SourceCatalogSha256 == StarterStoryCatalog.SourceSha256, "tutorial identity differs from same-name particular1");
        Check(finished.Effects.TakeLast(2).Select(e => e.Kind).SequenceEqual(new[] { "experience", "item-grant" }), "262 EXP precedes item source effect");
        f.Player.Tasks[3378] = 7; f.Persist();
        Check(f.Accept(263, "weapons").Accepted && f.Player.Tasks[3378] == 0 && f.Player.Tasks[3359] == 3, "263 acceptance increments3359 and actually resets3378");
        Check(f.Finish(263, "weapons").Code == "starter_equipment_required", "bag item alone does not satisfy equipment objective");
        Check(f.Equip(slot: 1).Code == "starter_equipment_slot_unsupported", "wrong equipment source slot refused");
        Check(f.Equip(generation: 2).Code == "starter_item_not_owned" && f.Equip(999).Code == "starter_item_not_owned", "stale generation and nonexistent instance refused");
        Check(f.Equip().Accepted && f.Player.Inventory.BagSlots[0] == 0 && f.Player.Inventory.Equipment[2] == 1 && f.Player.Inventory.Items.Count == 1, "equip transfers same instance without duplication");
        Check(f.Equip().Code == "starter_item_already_equipped", "repeated equip is no second effect");
        Check(f.Unequip().Accepted && f.Finish(263, "weapons").Code == "starter_equipment_required", "objective reads current equipment after unequip");
        Check(f.Equip().Accepted, "reequip succeeds");
        f.Move(AdventureInitialPolicy.Spawn);
        Check(f.Finish(263, "weapons").Code == "starter_npc_contact_required", "position gone after equipment still cannot finish remotely");
        f.At("weapons"); finished = f.Finish(263, "weapons");
        Check(finished.Accepted && f.Player.Experience == 30 && f.Actor.Economy!.Cash == 50 && f.Player.Tasks[3016] == 28672 &&
            f.Player.Tasks[3359] == 3 && f.Player.Tasks[3378] == 0 && f.Player.Inventory.Equipment[2] == 1 && f.Actor.Level == 1, "closed chain commits30EXP50copper and keeps original equipment");
        Check(finished.Effects.TakeLast(3).Select(e => e.Kind).SequenceEqual(new[] { "experience", "cash", "task-variable-set" }), "263 EXP then cash then3378 source order");
        var spentCash = Copy(f.Store.State); spentCash.Gameplay.Actors[1].Economy!.Cash = 0;
        StarterStoryService.Validate(spentCash);
        Check(spentCash.AdventurePlayers[1].Tasks[3016] == 28672, "legitimate later cash spending does not invalidate historical completion");
        Check(f.Finish(263, "weapons").Code == "starter_task_completed" && f.Actor.Economy!.Cash == 50, "terminal repeat cannot duplicate copper");
        Check(ReferenceEquals(stateRef, f.Store.State) && ReferenceEquals(gameplayRef, f.Store.State.Gameplay) && ReferenceEquals(actorsRef, f.Store.State.Gameplay.Actors) &&
            ReferenceEquals(playerRef, f.Player) && ReferenceEquals(actorRef, f.Actor) && ReferenceEquals(economyRef, f.Actor.Economy), "production helper retains live state Gameplay actor dictionary player actor and economy references throughout");
        Check(f.Bytes().SequenceEqual(File.ReadAllBytes(f.FilePath)), "whole committed disk snapshot equals held state");
        checks.Add("original261→262→263 success order, real tasks EXP cash item equipment, shared references, no source narration invention");
    }
    using (var f = new StoryFixture(root, chainDir))
    {
        var view = f.Service.View(f.Caller, "weapons")!;
        Check(view.Tasks.All(t => t.Completed && !t.Accepted) && view.Experience == 30 && view.Cash == 50 && view.MainTaskNew1B == 1 && view.Items.Single().EquipmentSlot == 2,
            "cold store reload reconstructs canonical progress inventory equipment and derived statistic");
        Check(f.Finish(262, "weapons").Code == "starter_task_completed" && f.Player.Inventory.Items.Count == 1, "restart has no duplicate reward replay");
        Check(f.Unequip().Accepted && f.Player.Tasks[3016] == 28672, "equipment can be removed after task completion without losing history");
        checks.Add("disk reload and terminal replay");
    }

    using (var f = new StoryFixture(root, Dir("authority")))
    {
        f.At("yesou"); long revision = f.Player.Revision;
        Check(f.Service.Accept(f.Caller with { Account = "otheruser" }, "yesou", 261, revision).Code == "starter_owner_required", "wrong account rejected");
        Check(f.Service.Accept(f.Caller with { CharacterId = 2 }, "yesou", 261, revision).Code == "starter_owner_required", "wire target cannot select another actor");
        Check(f.Service.Accept(f.Caller with { Generation = 2 }, "yesou", 261, revision).Code == "starter_owner_required", "wrong actor generation rejected");
        Check(f.Service.Accept(f.Caller with { OwnerToken = 101 }, "yesou", 261, revision).Code == "starter_owner_replaced", "old connection owner rejected");
        Check(f.Service.Accept(f.Caller, "yesou", 261, revision - 1).Code == "starter_revision_stale", "stale UI intent rejected");
        f.Denied = "movement_save_failed";
        var dirty = f.Accept(261, "yesou");
        Check(dirty.Code == "movement_save_failed" && !dirty.Saved && f.Player.Tasks[3359] == 0, "dirty movement gate blocks story transaction and remains visibly unsaved");
        f.Denied = null; f.Player.Hp = 0;
        Check(f.Accept(261, "yesou").Code == "starter_actor_unavailable", "dead actor cannot contact"); f.Player.Hp = 100;
        f.Actor.Travel!.FightState = 1;
        Check(f.Accept(261, "yesou").Code == "starter_actor_unavailable", "combat actor cannot contact"); f.Actor.Travel!.FightState = 0;
        f.Player.Route = 2;
        Check(f.Accept(261, "yesou").Code == "starter_prerequisite", "actual valid route blocks original261 condition822");
        f.Player.Route = 1;
        Check(f.Accept(261, "yesou").Accepted, "positive but invalid route still passes exact original valid-route predicate");
        checks.Add("selected account connection generation and revision authority; live contact health combat route and dirty-save gates");
    }
    using (var f = new StoryFixture(root, Dir("room")))
    {
        f.At("yesou"); for (int i = 0; i < 62; i++) f.Filler(); f.Persist();
        Check(f.Accept(261, "yesou").Code == "starter_inventory_reserve" && f.Player.Tasks[3359] == 0, "even task261 requires original3freecells reserve");
        long last = f.Player.Inventory.BagSlots.Last(id => id != 0); f.Player.Inventory.BagSlots[f.Player.Inventory.BagSlots.IndexOf(last)] = 0; f.Player.Inventory.Items.Remove(last); f.Persist();
        Check(f.Accept(261, "yesou").Accepted && f.Finish(261, "yesou").Accepted && f.Accept(262, "yesou").Accepted, "exact3freecells permits source admission");
        f.At("weapons"); f.Filler(); f.Persist(); byte[] before = f.Bytes();
        Check(f.Finish(262, "weapons").Code == "starter_inventory_reserve" && before.SequenceEqual(f.Bytes()) && f.Player.Experience == 10, "full reward reserve refuses whole finish before EXP or completion");
    }
    using (var f = new StoryFixture(root, Dir("weight")))
    {
        f.At("yesou"); f.Filler(951); f.Persist();
        Check(f.Accept(261, "yesou").Code == "starter_inventory_reserve", "49remainingweight fails source50 reserve");
        f.Player.Inventory.Items[1].Weight = 950; f.Persist();
        Check(f.Accept(261, "yesou").Accepted, "50remainingweight passes reserve");
        checks.Add("original3/50 source reserve projected onto explicit NEW bag and carrying policy");
    }
    using (var f = new StoryFixture(root, Dir("bad-equipment")))
    {
        f.Through262(); f.Accept(263, "weapons"); long filler = f.Filler(); f.Persist();
        Check(f.Equip(filler).Code == "starter_item_not_equippable", "owned wrong item cannot substitute reward");
        var original = Copy(f.Store.State);
        foreach (int bad in new[] { 1, 10014, 10016 })
        {
            var tampered = Copy(original); tampered.AdventurePlayers[1].Inventory.Items[1].Particular = bad;
            Reject(() => StarterStoryService.Validate(tampered), "same-name lookalike item rejected by pinned metadata");
        }
        var wrongSlot = Copy(original); wrongSlot.AdventurePlayers[1].Inventory.Items[1].EquipmentSlot = 1;
        Reject(() => StarterStoryService.Validate(wrongSlot), "forged slot is not source slot2");
        var doubleLocation = Copy(original); doubleLocation.AdventurePlayers[1].Inventory.Equipment[2] = 1;
        Reject(() => StarterStoryService.Validate(doubleLocation), "one instance cannot exist in bag and equipment simultaneously");
        var consumed = Copy(original); consumed.AdventurePlayers[1].Inventory.Items.Remove(1); consumed.AdventurePlayers[1].Inventory.BagSlots[0] = 0;
        StarterStoryService.Validate(consumed);
        Check(consumed.AdventurePlayers[1].Tasks[3016] == (4096 | 8192), "legitimate later item consumption preserves completion history");
        // A different, legitimately owned slot2 item does not meet condition7000.
        // Its identity is explicitly a test fixture, not a grant from this service.
        f.Player.Inventory.Items[filler].EquipmentSlot = 2;
        f.Player.Inventory.BagSlots[f.Player.Inventory.BagSlots.IndexOf(filler)] = 0;
        f.Player.Inventory.Equipment[2] = filler; f.Persist();
        Check(f.Finish(263, "weapons").Code == "starter_equipment_required", "wrong item actually equipped in source slot2 cannot satisfy objective");
        Check(f.Equip().Accepted && f.Player.Inventory.Equipment[2] == 1 && f.Player.Inventory.BagSlots[0] == filler,
            "real reward equips and displaced owned item moves into its freed bag cell");
        while (f.Player.Inventory.FreeCells > 0) f.Filler(); f.Persist();
        Check(f.Unequip().Code == "starter_inventory_full" && f.Player.Inventory.Equipment[2] == 1, "full bag cannot lose equipped instance on unequip");
        checks.Add("wrong item identity/source slot, forged metadata, duplicate location, legitimate later reward consumption and full-bag unequip");
    }
    foreach (int task in new[] { 261, 262, 263 })
    {
        string path = Dir("save-failure" + task);
        using (var f = new StoryFixture(root, path))
        {
            if (task == 261) { f.At("yesou"); f.Accept(261, "yesou"); }
            if (task == 262) { f.Through261(); f.Accept(262, "yesou"); f.At("weapons"); }
            if (task == 263) { f.Through262(); f.Accept(263, "weapons"); f.Equip(); }
            string npc = task == 261 ? "yesou" : "weapons";
            byte[] before = f.Bytes(), disk = File.ReadAllBytes(f.FilePath);
            f.Store.BeforeReplace = () => throw new IOException("NEW controlled atomic replace failure");
            var reply = f.Finish(task, npc);
            Check(!reply.Accepted && !reply.Saved && reply.Code == "starter_save_failed" && reply.Effects.Count == 0, "save failure returns no success or exposed source effects for" + task);
            Check(before.SequenceEqual(f.Bytes()) && disk.SequenceEqual(File.ReadAllBytes(f.FilePath)), "failed replacement preserves live and disk entirely for" + task);
            f.Store.BeforeReplace = null;
        }
        using (var f = new StoryFixture(root, path))
        {
            Check(f.Finish(task, task == 261 ? "yesou" : "weapons").Accepted, "restart safely retries wholly uncommitted finish" + task);
        }
    }
    using (var f = new StoryFixture(root, Dir("accept-save-failure")))
    {
        f.At("yesou"); byte[] before = f.Bytes();
        f.Store.BeforeReplace = () => throw new IOException("NEW controlled acceptance write failure");
        Check(f.Accept(261, "yesou").Code == "starter_save_failed" && before.SequenceEqual(f.Bytes()), "accept save failure does not leak counter or slot");
        f.Store.BeforeReplace = null; Check(f.Accept(261, "yesou").Accepted, "same acceptance can retry");
    }
    using (var f = new StoryFixture(root, Dir("resolved-arrival")))
    {
        f.At("yesou"); f.SeedArrivalSnapshots();
        var heldState = f.Store.State; var heldGameplay = heldState.Gameplay; var heldActors = heldGameplay.Actors;
        var heldPlayer = f.Player; var heldActor = f.Actor; var heldEconomy = heldActor.Economy;
        var heldEntries = heldState.WantedMapEntries; var heldProfiles = heldState.WantedLifecycles;
        var resolved = heldEntries[2]; var pending = heldEntries[3]; var otherActor = heldActors[2]; var otherProfile = heldProfiles[2];
        byte[] before = f.Bytes(), disk = File.ReadAllBytes(f.FilePath);
        f.Store.BeforeReplace = () => throw new IOException("NEW controlled production helper replacement failure");
        Check(f.Accept(261, "yesou").Code == "starter_save_failed", "production helper replacement failure is reported");
        Check(before.SequenceEqual(f.Bytes()) && disk.SequenceEqual(File.ReadAllBytes(f.FilePath)) && ReferenceEquals(heldEntries[2], resolved) && ReferenceEquals(heldEntries[3], pending),
            "failed production write neither consumes resolved arrival nor loses pending arrival in memory or disk");
        f.Store.BeforeReplace = null;
        Check(f.Accept(261, "yesou").Accepted && f.Writes == 1, "production helper commits exactly one successful story operation");
        var persisted = JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(f.FilePath), BusinessStore.Json)!;
        Check(!heldEntries.ContainsKey(2) && !persisted.WantedMapEntries.ContainsKey(2) && heldEntries.ContainsKey(3) && persisted.WantedMapEntries.ContainsKey(3),
            "resolved arrival retired together on disk and live state while unresolved registration survives");
        Check(ReferenceEquals(heldState, f.Store.State) && ReferenceEquals(heldGameplay, f.Store.State.Gameplay) && ReferenceEquals(heldActors, f.Store.State.Gameplay.Actors) &&
            ReferenceEquals(heldPlayer, f.Player) && ReferenceEquals(heldActor, f.Actor) && ReferenceEquals(heldEconomy, f.Actor.Economy) &&
            ReferenceEquals(heldEntries, f.Store.State.WantedMapEntries) && ReferenceEquals(heldProfiles, f.Store.State.WantedLifecycles) &&
            ReferenceEquals(otherActor, f.Store.State.Gameplay.Actors[2]) && ReferenceEquals(otherProfile, f.Store.State.WantedLifecycles[2]) && ReferenceEquals(pending, heldEntries[3]),
            "production helper preserves all held selected and unrelated actor/profile/dictionary/receipt object references");
        Check(f.Bytes().SequenceEqual(File.ReadAllBytes(f.FilePath)), "production resolved-arrival synchronization leaves complete live and disk snapshots equal");
        checks.Add("production CommitStarterStory failure/success, resolved-arrival retirement, unresolved preservation, and all held object identities");
    }
    using (var f = new StoryFixture(root, Dir("resolved-arrival")))
    {
        Check(!f.Store.State.WantedMapEntries.ContainsKey(2) && f.Store.State.WantedMapEntries.ContainsKey(3) && f.Player.Tasks[2968] == 261,
            "cold reload preserves production helper receipt synchronization and story acceptance");
    }
    using (var f = new StoryFixture(root, Dir("equip-save-failure")))
    {
        f.Through262(); byte[] before = f.Bytes();
        f.Store.BeforeReplace = () => throw new IOException("NEW controlled equipment write failure");
        Check(f.Equip().Code == "starter_save_failed" && before.SequenceEqual(f.Bytes()) && f.Player.Inventory.BagSlots[0] == 1, "equipment write failure preserves original bag placement");
    }
    using (var f = new StoryFixture(root, Dir("partial-stage"), (_, _) => throw new InvalidDataException("NEW controlled EXP adapter failure")))
    {
        f.At("yesou"); f.Accept(261, "yesou"); byte[] before = f.Bytes();
        Check(f.Finish(261, "yesou").Code == "starter_admission_failed" && before.SequenceEqual(f.Bytes()), "source-stage fault after private completion cannot leak completed bit");
    }
    using (var f = new StoryFixture(root, Dir("second-contact")))
    {
        f.At("yesou"); int count = 0;
        f.OnAuthorize = () => { if (++count == 2) f.Move(AdventureInitialPolicy.Spawn); };
        var reply = f.Accept(261, "yesou");
        Check(reply.Code == "starter_revision_stale" && f.Player.Tasks[3359] == 0 && f.Writes == 0,
            "position/revision changed by trusted owner before handoff invalidates already staged task");
    }
    using (var f = new StoryFixture(root, Dir("reentry")))
    {
        f.At("yesou"); string? nestedCode = null;
        f.BeforeWrite = _ => nestedCode = f.Accept(261, "yesou").Code;
        Check(f.Accept(261, "yesou").Accepted && nestedCode == "starter_reentry" && f.Player.Tasks[3359] == 1,
            "commit callback cannot recursively consume second story operation");
    }
    using (var f = new StoryFixture(root, Dir("exp-cap")))
    {
        f.At("yesou"); f.Player.Experience = StarterStoryPolicy.ExperienceCap - 1; f.Persist(); f.Accept(261, "yesou");
        var result = f.Finish(261, "yesou");
        Check(result.Accepted && f.Player.Experience == StarterStoryPolicy.ExperienceCap && result.Effects.Single(e => e.Kind == "experience").After - result.Effects.Single(e => e.Kind == "experience").Before == 1,
            "NEW finite EXP cap reports actual applied delta");
    }
    using (var f = new StoryFixture(root, Dir("cash-overflow")))
    {
        f.Through262(); f.Accept(263, "weapons"); f.Equip(); f.Actor.Economy!.Cash = long.MaxValue - 49; f.Persist(); byte[] before = f.Bytes();
        Check(f.Finish(263, "weapons").Code == "starter_cash_overflow" && before.SequenceEqual(f.Bytes()), "cash overflow rejected before partial rewards");
    }
    using (var f = new StoryFixture(root, Dir("slot-overflow")))
    {
        f.Through261(); f.Accept(262, "yesou"); f.At("weapons"); f.Player.Inventory.NextInstanceId = (long)int.MaxValue + 1; f.Persist();
        Check(f.Finish(262, "weapons").Code == "starter_item_identity_exhausted" && f.Player.Experience == 10, "item identity exhaustion cannot consume task");
    }
    checks.Add("accept/finish/equip durable failures, cold retry, private partial-stage discard, EXP cap and overflow admission");

    using (var f = new StoryFixture(root, Dir("validation")))
    {
        var original = Copy(f.Store.State);
        var partial = Copy(original); partial.AdventurePlayers[1].Tasks[3016] = StarterStoryPolicy.CompletionMask(262);
        Reject(() => StarterStoryService.Validate(partial), "completion cannot skip261");
        partial = Copy(original); partial.AdventurePlayers[1].Tasks[2968] = 261;
        Reject(() => StarterStoryService.Validate(partial), "acceptance without counter rejected");
        var spentExperience = Copy(original); spentExperience.AdventurePlayers[1].Tasks[3016] = StarterStoryPolicy.CompletionMask(261); spentExperience.AdventurePlayers[1].Tasks[3359] = 1;
        StarterStoryService.Validate(spentExperience);
        Check(spentExperience.AdventurePlayers[1].Experience == 0, "legitimate later EXP spending does not falsify task completion");
        partial = Copy(original); partial.AdventurePlayers[1].Tasks.Remove(3378);
        Reject(() => StarterStoryService.Validate(partial), "missing task state is not zero initialized");
        f.At("yesou"); f.SkipPublish = true;
        Check(f.Accept(261, "yesou").Code == "starter_commit_contract_failed" && f.Accept(261, "yesou").Code == "starter_commit_contract_failed", "broken store handoff poisons module instead of repeating uncertain commit");
        checks.Add("partial-state schema and ambiguous commit fail-closed");
    }
    using (var f = new StoryFixture(root, Dir("validation")))
    {
        Check(f.Player.Tasks[2968] == 261 && f.Player.Tasks[3359] == 1 && f.Accept(261, "yesou").Code == "starter_task_already_accepted",
            "cold reload resolves already durable snapshot after deliberately broken live publish");
        Check(f.Finish(261, "yesou").Accepted && f.Player.Experience == 10, "recovered durable acceptance grants its finish once");
    }
    foreach(string fault in new[]{"skip","double","throw-after-durable"})
    {
        using(var f=new StoryFixture(root,Dir("publication-"+fault)))
        {
            f.At("yesou");f.SkipPublish=fault=="skip";f.DoublePublish=fault=="double";f.ThrowAfterDurable=fault=="throw-after-durable";
            var reply=f.Accept(261,"yesou");Check(!reply.Accepted&&!reply.Saved&&f.Service.Faulted,"publication fault globally latches:"+fault);
            byte[] disk=File.ReadAllBytes(f.FilePath);bool blocked=false;try{f.Store.Save();}catch(InvalidOperationException){blocked=true;}
            Check(blocked&&disk.SequenceEqual(File.ReadAllBytes(f.FilePath)),"unrelated full-snapshot writer cannot overwrite durable acceptance:"+fault);
        }
        using(var cold=new StoryFixture(root,Dir("publication-"+fault)))
            Check(cold.Player.Tasks[2968]==261&&cold.Accept(261,"yesou").Code=="starter_task_already_accepted","cold durable acceptance after publication fault:"+fault);
    }
    string sources = Path.Combine(root, "server-business/Online", StarterStoryCatalog.ResourceRelativePath), copied = Dir("mutated-sources");
    foreach (string path in Directory.EnumerateFiles(sources, "*", SearchOption.AllDirectories))
    { string target = Path.Combine(copied, Path.GetRelativePath(sources, path)); Directory.CreateDirectory(Path.GetDirectoryName(target)!); File.Copy(path, target); }
    string dialogueFile = Path.Combine(copied, "original/settings/gtask/gtask_dialog.txt"); byte[] raw = File.ReadAllBytes(dialogueFile); raw[raw.Length / 2] ^= 1; File.WriteAllBytes(dialogueFile, raw);
    Reject(() => StarterStoryCatalog.Load(copied), "changed original dialogue bytes fail resource closure");
    File.Copy(Path.Combine(sources, "original/settings/gtask/gtask_dialog.txt"), dialogueFile, true);
    File.AppendAllText(Path.Combine(copied, "first-slice-source-contract.json"), " ");
    Reject(() => StarterStoryCatalog.Load(copied), "changed normalized extracted contract rejected");
    checks.Add("complete source resource closure rejects changed originals and extraction");
    Directory.CreateDirectory(Path.GetDirectoryName(report)!);
    File.WriteAllText(report, JsonSerializer.Serialize(new { Passed = true, Assertions = assertions, Checks = checks, SourceCommit = StarterStoryCatalog.SourceCommit,
        SourceCatalogSha256 = StarterStoryCatalog.SourceSha256, Policy = StarterStoryPolicy.Id, OriginalExecuted = false }, new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine(JsonSerializer.Serialize(new { Passed = true, Assertions = assertions, Report = report }));
}
finally { Directory.Delete(temporary, true); }
