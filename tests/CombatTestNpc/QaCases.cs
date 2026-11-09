using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

internal static partial class QaCases
{
    internal static Dictionary<string, object> Metrics { get; } = [];
    private static int sequence = 10000;
    private static Action<bool, string> check = null!;
    private static string artifacts = "";
    private static byte[] Bytes(OnlineState state) => JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json);
    private static int TestBytes(OnlineState state) => JsonSerializer.SerializeToUtf8Bytes(state.CombatTestWorld, BusinessStore.Json).Length;
    private static CombatTestCaller Caller(uint id = 1) => new(id, 1, "testowner", id);
    private static CombatTestActionRequest Request(Fixture f, string action, uint id = 1)
    {
        var view = f.Service.View(Caller(id)) ?? throw new Exception("qa owner view unavailable");
        int nonce = sequence++;
        return new() { RequestId = "qa-" + nonce, OperationId = nonce.ToString("x32"), Action = action, Generation = 1,
            ExpectedActorRevision = view.ActorRevision, ExpectedPlayerRevision = view.PlayerRevision, ExpectedTestRevision = view.Revision,
            MenuToken = view.MenuToken, TargetMap = action == "travel-out" ? 105 : action == "travel-return" ? 100 : 0 };
    }
    private static CombatTestActionRequest Act(Fixture f, string action, uint id = 1, Func<CombatTestActionRequest, CombatTestActionRequest>? configure = null)
    {
        f.Clock.Advance();
        if (CombatTestService.RequiresNpc(action)) check(f.Service.Open(Caller(id)).Accepted, "menu opens for " + action);
        var q = Request(f, action, id); if (configure is not null) q = configure(q);
        var result = f.Service.Command(Caller(id), q);
        check(result is { Accepted: true, Saved: true, WasReplay: false }, "committed " + action + ":" + result.Code);
        return q;
    }
    private static void RejectedUnchanged(Fixture f, CombatTestActionRequest q, string label, uint id = 1, string? code = null)
    {
        byte[] before = Bytes(f.Store.State), disk = File.ReadAllBytes(f.File);
        var result = f.Service.Command(Caller(id), q);
        check(!result.Accepted && (code is null || result.Code == code), label + ":" + result.Code);
        check(before.SequenceEqual(Bytes(f.Store.State)) && disk.SequenceEqual(File.ReadAllBytes(f.File)), label + " retains live/disk exact bytes");
    }
    private static void VerifyCold(string path, CombatTestCombatRules? rules = null, Action<BusinessStore>? assert = null)
    {
        using var store = QaEnvironment.OpenStore(path, true, rules);
        BusinessStore.Validate(store.State); store.ValidateCombatTestExtra!(store.State);
        assert?.Invoke(store); check(true, "actual cold store + source combat/item ledger validation");
    }
    private static void RejectColdTamper(string path, OnlineState valid, CombatTestCombatRules rules, Action<OnlineState> mutate, string label)
    {
        var altered = JsonSerializer.Deserialize<OnlineState>(Bytes(valid), BusinessStore.Json)!; mutate(altered);
        Directory.CreateDirectory(path); string file = Path.Combine(path, "business-world.json"); File.WriteAllBytes(file, Bytes(altered));
        byte[] before = File.ReadAllBytes(file); bool rejected = false;
        try { using var unexpected = QaEnvironment.OpenStore(path, true, rules); }
        catch (InvalidDataException) { rejected = true; }
        check(rejected && before.SequenceEqual(File.ReadAllBytes(file)), label + " cold reader rejects without rewriting file");
    }
    internal static void Run(string root, Action<bool, string> assertion, string phase, string artifactDirectory)
    {
        check = assertion; artifacts = artifactDirectory;
        if (phase == "quick")
        {
            Console.WriteLine("QA_STAGE equipment_orders"); EquipmentOrders(root);
            Console.WriteLine("QA_STAGE item_atomic_faults"); ItemFaults(root);
            Console.WriteLine("QA_STAGE equipment_bag_atomic_faults"); EquipmentBagFaults(root);
            Console.WriteLine("QA_STAGE combat_potions_death"); ConsumablesAndDeath(root);
        }
        else if (phase == "capacity")
        {
            Console.WriteLine("QA_STAGE actual_capacity_histories"); ReceiptAndByteCapacity(root);
        }
        else throw new ArgumentException("qa phase");
    }
    private static void EquipmentOrders(string root)
    {
        foreach (bool equipmentFirst in new[] { false, true })
        {
            string path = Path.Combine(root, equipmentFirst ? "order-equipment-first" : "order-level-first");
            CombatTestActionRequest issued;
            using (var f = new Fixture(path, true))
            {
                if (equipmentFirst)
                {
                    issued = Act(f, "grant-equipment");
                    var bag = f.Store.State.AdventurePlayers[1].Inventory;
                    check(bag.Equipment.Count == 0, "before60 grant does not equip underlevel gear");
                    long dagger = bag.Items.Values.Single(i => i.Genre == 0 && i.Detail == 14).InstanceId;
                    Act(f, "equip", configure: q => q with { ItemInstanceId = dagger, ItemGeneration = 1, EquipmentSlot = 2 });
                    Act(f, "level-60");
                    check(bag != f.Store.State.AdventurePlayers[1].Inventory, "published inventory is replacement graph");
                    check(f.Store.State.AdventurePlayers[1].Inventory.Equipment[2] == dagger, "later level60 preserves selected source level1 dagger");
                }
                else
                {
                    Act(f, "level-60"); issued = Act(f, "grant-equipment");
                    check(f.Store.State.AdventurePlayers[1].Inventory.Items[f.Store.State.AdventurePlayers[1].Inventory.Equipment[2]].Detail == 2,
                        "level60 first uses default original sword");
                }
                var inventory = f.Store.State.AdventurePlayers[1].Inventory;
                check(inventory.Equipment.Count == 5 && inventory.Items.Count == 19, "both orders produce19 source items and5 equipped");
                byte[] before = Bytes(f.Store.State), disk = File.ReadAllBytes(f.File);
                check(f.Service.Command(Caller(), issued).WasReplay && before.SequenceEqual(Bytes(f.Store.State)) && disk.SequenceEqual(File.ReadAllBytes(f.File)),
                    "equipment receipt replay has no duplicate instances or changes");
                f.Service.Open(Caller()); RejectedUnchanged(f, Request(f, "grant-equipment"), "fresh nonce repeat equipment", code: "combat_test_equipment_already_owned");
                Act(f, "learn-all-skills"); Act(f, "grant-potions");
                var pages = Enumerable.Range(0, 26).Select(page => f.Service.View(Caller(), page)!).ToArray();
                check(pages.SelectMany(v => v.Skills).Select(s => s.SkillId).Distinct().Count() == 1245 && pages.All(v => v.Items.Count == 49),
                    "all26 pages include1245 learned skills with full canonical49-item projection");
                foreach (var page in pages) check(WireJson.Encode(new CombatTestReply { State = page }).Length <= FrameCodec.MaxPayload, "full item/skill page actual wire bytes " + page.SkillPage);
                check(inventory != f.Store.State.AdventurePlayers[1].Inventory, "potion transaction retains canonical player not stale inventory graph");
            }
            VerifyCold(path, assert: s => check(s.State.AdventurePlayers[1].Inventory.Items.Count == 49 && s.State.CombatTestWorld!.Players[1].Learned.Count == 1245,
                "both orders cold retain all gear/potions/learned skills"));
        }
    }
    private static void ItemFaults(string root)
    {
        string path = Path.Combine(root, "real-item-faults"); CombatTestActionRequest after;
        using (var f = new Fixture(path, true))
        {
            Act(f, "level-60"); f.Service.Open(Caller()); var q = Request(f, "grant-equipment");
            byte[] before = Bytes(f.Store.State), disk = File.ReadAllBytes(f.File);
            f.Store.BeforeReplace = () => throw new IOException("qa equipment before replace");
            var failed = f.Service.Command(Caller(), q);
            check(!failed.Accepted && !failed.Saved && !f.Service.Faulted && !f.Store.WholeTransitionUnpublished, "real equipment pre-replace is retryable");
            check(before.SequenceEqual(Bytes(f.Store.State)) && disk.SequenceEqual(File.ReadAllBytes(f.File)), "equipment failure retains disk/live byte-for-byte");
            f.Store.BeforeReplace = null; check(f.Service.Command(Caller(), q).Accepted, "same failed equipment intent retries once");
            f.Service.Open(Caller()); after = Request(f, "grant-potions"); before = Bytes(f.Store.State); disk = File.ReadAllBytes(f.File);
            f.Store.AfterWholeTransitionReplace = () => throw new IOException("qa potion after replacement before publication");
            failed = f.Service.Command(Caller(), after);
            check(!failed.Accepted && !failed.Saved && f.Service.Faulted && f.Store.WholeTransitionUnpublished, "real potion post-replace latches recovery");
            check(before.SequenceEqual(Bytes(f.Store.State)) && !disk.SequenceEqual(File.ReadAllBytes(f.File)), "potion durable state cannot be rolled back to old memory");
            check(f.Service.View(Caller()) is null && !f.Service.Command(Caller(), after).Accepted, "post-replace exposes no stale snapshot and cannot execute twice");
        }
        VerifyCold(path, assert: store =>
        {
            var service = new CombatTestService(store, true, (_, _) => null, _ => null, () => true, new TestClock());
            byte[] before = Bytes(store.State), disk = File.ReadAllBytes(Path.Combine(path, "business-world.json"));
            check(service.Command(Caller(), after).WasReplay, "cold potion nonce resolves exactly once");
            check(before.SequenceEqual(Bytes(store.State)) && disk.SequenceEqual(File.ReadAllBytes(Path.Combine(path, "business-world.json"))), "cold potion replay is observational");
            foreach (int kind in new[] { 42, 45, 48 }) check(store.State.AdventurePlayers[1].Inventory.Items.Values.Where(i => i.Genre == 1 && i.Particular == kind).Sum(i => i.Quantity) == 990,
                "cold potion source stock990 " + kind);
        });
    }
    // Position is a fixture setup through canonical state and full validation.
    // This is intentionally not presented as proof of the TCP movement subsystem.
    private static void PlaceAtMonster(Fixture f, long target)
    {
        var p = f.Store.State.AdventurePlayers[1]; var a = f.Store.State.Gameplay.Actors[1];
        var monster = f.Store.State.CombatTestWorld!.Players[1].Combat!.Monsters[target];
        p.Position = monster.Position; p.Revision++; a.Map = p.Position.Map; a.X = p.Position.ScriptX; a.Y = p.Position.ScriptY; a.Revision++;
        f.Store.Save();
    }
    private static CombatTestActionRequest Cast(Fixture f, long target)
    {
        var t = f.Store.State.CombatTestWorld!.Players[1]; var m = t.Combat!.Monsters[target];
        int weapon = CombatTestItemPolicy.EquippedStats(f.Store.State.AdventurePlayers[1]).WeaponType;
        var skill = CombatTestCatalog.Definitions.First(s => CombatTestCombatService.Executable(s) && CombatTestCombatService.WeaponAllowed(s.WeaponRequirement, weapon));
        return Act(f, "cast-skill", configure: q => q with { SkillId = skill.SkillId, SkillLevel = 1, CombatEpoch = t.Combat.Epoch,
            TargetId = target, TargetGeneration = m.Generation, ExpectedTargetRevision = m.Revision });
    }
    private static void ConsumablesAndDeath(string root)
    {
        var rules = CombatTestCombatRules.Load(null) with { HitPercent = 0 };
        rules.Validate(); string path = Path.Combine(root, "real-combat-potions");
        using (var f = new Fixture(path, true, rules))
        {
            Act(f, "level-60"); Act(f, "learn-all-skills"); Act(f, "grant-potions");
            long potion = f.Store.State.AdventurePlayers[1].Inventory.Items.Values.First(i => i.Genre == 1 && i.Particular == 48).InstanceId;
            RejectedUnchanged(f, Request(f, "use-potion") with { ItemInstanceId = potion, ItemGeneration = 1 }, "full resources never consume potion", code: "combat_test_potion_resources_full");
            Act(f, "travel-out"); var t = f.Store.State.CombatTestWorld!.Players[1]; long target = t.Combat!.Monsters.Values.MaxBy(m => m.PhysicalMax + m.Level)!.EntityId;
            PlaceAtMonster(f, target); var cast = Cast(f, target);
            check(f.Store.State.AdventurePlayers[1].Hp < 3000 && t != f.Store.State.CombatTestWorld.Players[1], "real authoritative combat creates HP and mana deficit");
            int before = f.Store.State.AdventurePlayers[1].Inventory.Items[potion].Quantity;
            var use = Act(f, "use-potion", configure: q => q with { ItemInstanceId = potion, ItemGeneration = 1 });
            check(f.Store.State.AdventurePlayers[1].Inventory.Items[potion].Quantity == before - 1 && f.Store.State.AdventurePlayers[1].Hp == 3000 && f.Store.State.CombatTestWorld.Players[1].Resources.Mana == 70,
                "source dual potion consumes one and refills real deficits");
            byte[] saved = Bytes(f.Store.State); check(f.Service.Command(Caller(), use).WasReplay && saved.SequenceEqual(Bytes(f.Store.State)), "potion nonce cannot consume twice");
            var current = f.Store.State.CombatTestWorld.Players[1].Combat!;
            Act(f, "reset-monsters");
            RejectedUnchanged(f, Request(f, "cast-skill") with { SkillId = cast.SkillId, SkillLevel = 1, CombatEpoch = current.Epoch,
                TargetId = target, TargetGeneration = cast.TargetGeneration, ExpectedTargetRevision = cast.ExpectedTargetRevision }, "reset retires old target generation");
            var returned = Act(f, "travel-return");
            Act(f, "travel-out");
            PlaceAtMonster(f, target); Cast(f, target);
            var live = f.Store.State; byte[] replayBefore = Bytes(live), replayDisk = File.ReadAllBytes(f.File);
            check(live.AdventurePlayers[1].Hp < 3000 && live.CombatTestWorld!.Players[1].Resources.Mana < 70, "replay test has genuine later HP/mana deficit");
            check(f.Service.Command(Caller(), returned).WasReplay && replayBefore.SequenceEqual(Bytes(live)) && replayDisk.SequenceEqual(File.ReadAllBytes(f.File)) &&
                live.AdventurePlayers[1].Position.Map == 105 && live.AdventurePlayers[1].Hp < 3000,
                "old return nonce cannot teleport or refill a later field session");
            RejectedUnchanged(f, returned with { Action = "reset-monsters" }, "return nonce cannot be repurposed", code: "combat_test_operation_conflict");
            RejectColdTamper(Path.Combine(root, "tamper-combat-hp"), live, rules,
                x => x.CombatTestWorld!.Players[1].Combat!.Monsters[target].Hp--, "forged monster HP");
            RejectColdTamper(Path.Combine(root, "tamper-combat-mana"), live, rules,
                x => x.CombatTestWorld!.Players[1].Resources.Mana++, "forged canonical mana");
            RejectColdTamper(Path.Combine(root, "tamper-combat-missing-resolution"), live, rules,
                x => x.CombatTestWorld!.Players[1].Combat!.Resolutions.RemoveAt(0), "missing combat resolution");
            RejectColdTamper(Path.Combine(root, "tamper-combat-intent"), live, rules,
                x => { var row = x.CombatTestWorld!.Players[1].Combat!.Resolutions.First(r => r.Intent.Action == "travel-return"); row.Intent = row.Intent with { TargetMap = 105 }; },
                "tampered historical return intent");
            RejectColdTamper(Path.Combine(root, "tamper-item-issuance"), live, rules,
                x => x.CombatTestWorld!.Players[1].Items!.Issued[potion].TotalGranted++, "forged source issuance total");
            Act(f, "travel-return");
        }
        VerifyCold(path, rules);
        var deathRules = rules with { ManaCost = 0, StaminaCost = 0 };
        deathRules.Validate(); path = Path.Combine(root, "real-death-return");
        using (var f = new Fixture(path, true, deathRules))
        {
            Act(f, "level-60"); Act(f, "learn-all-skills"); Act(f, "grant-potions"); Act(f, "travel-out");
            var test = f.Store.State.CombatTestWorld!.Players[1]; long target = test.Combat!.Monsters.Values.MaxBy(m => m.PhysicalMax + m.Level)!.EntityId;
            PlaceAtMonster(f, target); int casts = 0;
            while (f.Store.State.AdventurePlayers[1].Hp > 0 && casts < 900) { Cast(f, target); casts++; }
            check(f.Store.State.AdventurePlayers[1].Hp == 0, "death produced by actual source-monster retaliation");
            long potion = f.Store.State.AdventurePlayers[1].Inventory.Items.Values.First(i => i.Genre == 1).InstanceId;
            RejectedUnchanged(f, Request(f, "use-potion") with { ItemInstanceId = potion, ItemGeneration = 1 }, "dead actor cannot revive by potion", code: "combat_test_actor_dead");
            int bytes = Bytes(f.Store.State).Length; Act(f, "travel-return");
            int delta = Bytes(f.Store.State).Length - bytes;
            check(delta <= CombatTestService.ReturnSnapshotReserveBytes && f.Store.State.AdventurePlayers[1].Hp == 3000 && f.Store.State.AdventurePlayers[1].Position.Map == 100,
                "dead safe return actually commits within full serialized reserve");
            Metrics["deathActualCasts"] = casts; Metrics["deathReturnFullSnapshotDeltaBytes"] = delta;
        }
        VerifyCold(path, deathRules);
    }
}
