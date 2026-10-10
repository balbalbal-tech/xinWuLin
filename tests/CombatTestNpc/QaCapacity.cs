using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

internal static partial class QaCases
{
    private static uint AddActor(Fixture f, string name)
    {
        string nonce = AdventureInitialPolicy.Digest("qa-creation-" + name);
        return f.Store.CreateAdventurePlayer("testowner", AdventureInitialPolicy.CreationKey("testowner", nonce), nonce,
            AdventureInitialPolicy.RequestDigest(name, 1011, "male"), name, 1011, "male", f.Clock.GetUtcNow(), (_, _) => () => { });
    }
    private static void ReceiptAndByteCapacity(string root)
    {
        string path = Path.Combine(root, "real-return-capacity"); CombatTestActionRequest finalReturn;
        using (var f = new Fixture(path, true))
        {
            check(AddActor(f, "容量角色二") == 2 && AddActor(f, "容量角色三") == 3, "three ordinary creations in isolated source world");
            foreach (uint id in new uint[] { 1, 2, 3 })
            { Act(f, "level-60", id); Act(f, "learn-all-skills", id); Act(f, "grant-equipment", id); Act(f, "grant-potions", id); Act(f, "travel-out", id); }
            // Every receipt below is produced by the actual service, its real item
            // policy, the full store validators and durable replacement. No private
            // replica of the transaction/ledger is used to manufacture capacity.
            while (f.Store.State.CombatTestWorld!.Players[1].Receipts.Count < CombatTestService.MaximumReceipts - 1)
            {
                int receipts = f.Store.State.CombatTestWorld.Players[1].Receipts.Count;
                if (receipts % 128 == 0) Console.WriteLine($"QA_CAPACITY owner1_receipts={receipts} test_bytes={TestBytes(f.Store.State)}");
                var inventory = f.Store.State.AdventurePlayers[1].Inventory;
                long sword = inventory.Items.Values.Single(i => i.Genre == 0 && i.Detail == 2).InstanceId;
                bool equipped = inventory.Equipment.ContainsKey(2);
                Act(f, equipped ? "unequip" : "equip", configure: q => q with { ItemInstanceId = sword, ItemGeneration = 1, EquipmentSlot = 2 });
            }
            check(f.Store.State.CombatTestWorld.Players[1].Receipts.Count == 1023, "1023 actual durable receipts preserve last return slot");
            RejectedUnchanged(f, Request(f, "reset-monsters"), "last receipt cannot be spent on reset", code: "combat_test_return_capacity_reserved");
            bool byteCeiling = false; int filled = 0;
            foreach (uint id in new uint[] { 2, 3 })
            {
                while (f.Store.State.CombatTestWorld.Players[id].Receipts.Count < CombatTestService.MaximumReceipts - 1)
                {
                    f.Clock.Advance(); var q = Request(f, "reset-monsters", id);
                    byte[] before = Bytes(f.Store.State), disk = File.ReadAllBytes(f.File);
                    var result = f.Service.Command(Caller(id), q);
                    if (result.Accepted)
                    {
                        check(result.Saved, "byte-fill command durably saved"); filled++;
                        if (filled % 128 == 0) Console.WriteLine($"QA_CAPACITY fill_commands={filled} owner={id} test_bytes={TestBytes(f.Store.State)}");
                        continue;
                    }
                    check(result.Code is "combat_test_admission_failed" or "combat_test_snapshot_capacity", "byte ceiling is explicit bounded admission:" + result.Code);
                    check(before.SequenceEqual(Bytes(f.Store.State)) && disk.SequenceEqual(File.ReadAllBytes(f.File)) && !f.Service.Faulted,
                        "capacity-rejected proposal leaves original file and live graph unchanged");
                    byteCeiling = true; break;
                }
                if (byteCeiling) break;
            }
            check(byteCeiling, "actual legal histories reach test-segment byte ceiling before all reservations are spent");
            var state = f.Store.State; long reserve = CombatTestService.ReturnReserveBytes(state);
            long segmentProtected = TestBytes(state) + reserve;
            check(reserve == 3L * CombatTestService.ReturnSnapshotReserveBytes && segmentProtected <= 2 * 1024 * 1024 &&
                2 * 1024 * 1024 - segmentProtected < CombatTestService.ReturnSnapshotReserveBytes, "near2MiB legal snapshot still reserves all three exits");
            check(OnlineSnapshotCapacity.ProtectedBytes(state) <= OnlineSnapshotCapacity.MaximumBytes &&
                OnlineSnapshotCapacity.Bytes(state) + reserve <= OnlineSnapshotCapacity.MaximumBytes, "same actual snapshot also fits global8MiB reservations");
            Metrics["capacityActualFillCommands"] = filled;
            Metrics["capacityBeforeWholeBytes"] = Bytes(state).Length;
            Metrics["capacityBeforeTestBytes"] = TestBytes(state);
            Metrics["capacityBeforeProtectedTestBytes"] = segmentProtected;
            Metrics["global8MiBNote"] = "Actual valid fixture hits stricter2MiB test-segment cap first; no fabricated ordinary padding used.";
            // A billion movement ticks are not executed. Seed ONLY existing actor
            // and player revision counters at the maximum legal pre-return values,
            // preserving every genuine command receipt. Full production Save and
            // cold/replay validators must accept this explicit boundary fixture.
            state.Gameplay.Actors[1].Revision = AdventureInitialPolicy.MaximumRevision - 2;
            state.AdventurePlayers[1].Revision = AdventureInitialPolicy.MaximumRevision - 2;
            f.Store.Save();
            string beforeDirectory = Path.Combine(artifacts, "before-return"); Directory.CreateDirectory(beforeDirectory);
            string beforeFile = Path.Combine(beforeDirectory, "business-world.json"); File.Copy(f.File, beforeFile);
            Metrics["beforeReturnSnapshotFile"] = beforeFile;
            Metrics["beforeReturnSnapshotSha256"] = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(beforeFile))).ToLowerInvariant();
            VerifyCold(beforeDirectory, assert: cold => check(cold.State.AdventurePlayers[1].Position.Map == 105 && cold.State.Gameplay.Actors[1].Revision == AdventureInitialPolicy.MaximumRevision - 2,
                "last-slot/revision/byte boundary fixture also passes actual cold load"));
            check(CombatTestService.MutationCapacityCode(state, 1, "travel-return") == "", "last canonical revisions still admit return");
            RejectedUnchanged(f, Request(f, "reset-monsters"), "near-limit actor/player cannot consume safe exit", code: "combat_test_return_capacity_reserved");
            int fullBefore = Bytes(state).Length, segmentBefore = TestBytes(state);
            finalReturn = Act(f, "travel-return");
            int fullDelta = Bytes(state).Length - fullBefore, segmentDelta = TestBytes(state) - segmentBefore;
            check(fullDelta <= CombatTestService.ReturnSnapshotReserveBytes && segmentDelta <= CombatTestService.ReturnSnapshotReserveBytes,
                "actual complete return receipt+resolution+canonical scalar JSON growth fits reservation");
            check(state.Gameplay.Actors[1].Revision == AdventureInitialPolicy.MaximumRevision - 1 && state.AdventurePlayers[1].Revision == AdventureInitialPolicy.MaximumRevision - 1 &&
                state.CombatTestWorld.Players[1].Receipts.Count == 1024 && state.AdventurePlayers[1].Position.Map == 100, "last receipt and canonical revision jointly return safely");
            Metrics["capacityReturnFullSnapshotDeltaBytes"] = fullDelta; Metrics["capacityReturnTestSegmentDeltaBytes"] = segmentDelta;
            check(CombatTestService.ReturnReserveBytes(state) == 2L * CombatTestService.ReturnSnapshotReserveBytes, "successful return releases only its own reservation");
            foreach (uint id in new uint[] { 2, 3 })
            {
                int bytes = Bytes(state).Length; Act(f, "travel-return", id);
                check(Bytes(state).Length - bytes <= CombatTestService.ReturnSnapshotReserveBytes, "another owner retains actual safe-return bytes");
            }
            check(CombatTestService.ReturnReserveBytes(state) == 0 && state.AdventurePlayers.Values.All(p => p.Position.Map == 100), "all near-capacity owners can return");
            string afterDirectory = Path.Combine(artifacts, "after-return"); Directory.CreateDirectory(afterDirectory);
            string afterFile = Path.Combine(afterDirectory, "business-world.json"); File.Copy(f.File, afterFile);
            Metrics["afterReturnSnapshotFile"] = afterFile;
            Metrics["afterReturnSnapshotSha256"] = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(afterFile))).ToLowerInvariant();
            check(f.Service.Open(Caller()).Accepted, "exhausted town owner can still observe NPC menu");
            RejectedUnchanged(f, Request(f, "travel-out"), "exhausted town owner cannot depart again", code: "combat_test_return_capacity_reserved");
        }
        VerifyCold(path, assert: store =>
        {
            var service = new CombatTestService(store, true, (_, _) => null, _ => null, () => true, new TestClock());
            byte[] before = Bytes(store.State), disk = File.ReadAllBytes(Path.Combine(path, "business-world.json"));
            check(service.Command(Caller(), finalReturn).WasReplay && before.SequenceEqual(Bytes(store.State)) && disk.SequenceEqual(File.ReadAllBytes(Path.Combine(path, "business-world.json"))),
                "near-capacity final return cold nonce replay remains observational");
            check(store.State.Gameplay.Actors[1].Revision == AdventureInitialPolicy.MaximumRevision - 1 && store.State.AdventurePlayers.Values.All(p => p.Position.Map == 100),
                "near-capacity cold snapshot preserves all safe returns");
        });
    }
}
