using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared;

internal static partial class QaCases
{
    // These are real service/store transitions in the existing quick phase.
    // No inventory, receipt, revision or resource is fabricated for the fault.
    private static void EquipmentBagFaults(string root)
    {
        foreach (bool afterReplace in new[] { false, true })
        {
            string path = Path.Combine(root, afterReplace ? "equipment-bag-post-replace" : "equipment-bag-pre-replace");
            CombatTestActionRequest request;
            long equippedId;
            int target, slot;
            using (var f = new Fixture(path, true))
            {
                Act(f, "level-60"); Act(f, "grant-equipment");
                var inventory = f.Store.State.AdventurePlayers[1].Inventory;
                var worn = inventory.Equipment.OrderBy(pair => pair.Key).First();
                slot = worn.Key; equippedId = worn.Value;
                target = inventory.BagSlots.FindLastIndex(id => id == 0);
                check(target >= 0, "equipment bag fixture has empty explicit target");
                f.Clock.Advance();
                request = Request(f, CombatTestEquipmentBagDrop.Action) with
                {
                    MenuToken = "", ItemInstanceId = equippedId,
                    ItemGeneration = inventory.Items[equippedId].Generation,
                    EquipmentSlot = slot,
                    EquipmentBagDrop = new() { TargetCell = target }
                };
                int occupied = inventory.BagSlots.FindIndex(id => id != 0);
                check(occupied >= 0, "equipment bag fixture has occupied rejection target");
                RejectedUnchanged(f, request with { EquipmentBagDrop = new() { TargetCell = occupied } },
                    "occupied equipment bag destination", code: "combat_test_equipment_bag_target_occupied");
                RejectedUnchanged(f, request with { ItemGeneration = request.ItemGeneration + 1 },
                    "stale equipment generation", code: "combat_test_item_not_equipped");
                byte[] before = Bytes(f.Store.State), disk = File.ReadAllBytes(f.File);
                int faultHits = 0;
                Action fault = () => { faultHits++; throw new IOException("qa equipment bag persistence failure"); };
                if (afterReplace) f.Store.AfterWholeTransitionReplace = fault;
                else f.Store.BeforeReplace = fault;
                var failed = f.Service.Command(Caller(), request);
                check(faultHits == 1, "equipment bag fault reached actual persistence boundary");
                check(!failed.Accepted && !failed.Saved, "equipment bag failed persistence not acknowledged");
                check(before.SequenceEqual(Bytes(f.Store.State)), "equipment bag failed persistence retains live bytes");
                check(f.Service.Faulted == afterReplace && f.Store.WholeTransitionUnpublished == afterReplace,
                    "equipment bag distinguishes unpublished durable commit from retryable failure");
                check(disk.SequenceEqual(File.ReadAllBytes(f.File)) != afterReplace,
                    "equipment bag disk changes only after durable replacement");
                if (afterReplace)
                {
                    check(f.Service.View(Caller()) is null, "equipment bag uncertain publication hides stale inventory");
                    check(!f.Service.Command(Caller(), request).Accepted && faultHits == 1,
                        "equipment bag failed closed until reopen");
                }
                else
                {
                    f.Store.BeforeReplace = null;
                    var retry = f.Service.Command(Caller(), request);
                    check(retry.Accepted && retry.Saved && !retry.WasReplay,
                        "equipment bag identical failed intent retries successfully");
                    AssertEquipmentBagDestination(f.Store, slot, equippedId, target);
                    before = Bytes(f.Store.State); disk = File.ReadAllBytes(f.File);
                    check(f.Service.Command(Caller(), request).WasReplay && before.SequenceEqual(Bytes(f.Store.State)) &&
                        disk.SequenceEqual(File.ReadAllBytes(f.File)), "equipment bag live replay is observational");
                }
            }
            VerifyCold(path, assert: store =>
            {
                AssertEquipmentBagDestination(store, slot, equippedId, target);
                var service = new CombatTestService(store, true, (_, _) => null, _ => null, () => true, new TestClock());
                byte[] before = Bytes(store.State), disk = File.ReadAllBytes(Path.Combine(path, "business-world.json"));
                check(service.Command(Caller(), request).WasReplay, "equipment bag cold replay resolves durable receipt");
                var conflict = service.Command(Caller(), request with { EquipmentBagDrop = new() { TargetCell = (target + 1) % 64 } });
                check(!conflict.Accepted && conflict.Code == "combat_test_operation_conflict",
                    "equipment bag receipt binds exact target cell");
                check(before.SequenceEqual(Bytes(store.State)) && disk.SequenceEqual(File.ReadAllBytes(Path.Combine(path, "business-world.json"))),
                    "equipment bag cold replay and conflicting target preserve live and disk bytes");
                check(store.State.CombatTestWorld!.Players[1].Receipts.Count(r => r.OperationId == request.OperationId) == 1,
                    "equipment bag intent produces exactly one durable receipt");
            });
        }
    }

    private static void AssertEquipmentBagDestination(BusinessStore store, int slot, long id, int target)
    {
        var inventory = store.State.AdventurePlayers[1].Inventory;
        check(!inventory.Equipment.ContainsKey(slot) && inventory.BagSlots[target] == id,
            "equipment bag explicit target and removed equipment slot persist together");
        check(inventory.BagSlots.Count(value => value == id) == 1 && !inventory.Equipment.Values.Contains(id) && inventory.Items.ContainsKey(id),
            "equipment bag item retained exactly once without duplication");
    }
}
