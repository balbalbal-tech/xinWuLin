using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

internal sealed partial class LifecycleHostSuite
{
    private async Task<string> CapacityPath(string label)
    {
        string path = await Seed(label);
        await using (var server = Server(path))
        {
            server.WantedLifecycle!.RandomForTest = (lo, _) => lo; await server.StartAsync();
            await using var a = await Login(server); await using var b = await Login(server, "lifecycleqb", 2);
            await Accept(a); await Accept(b);
        }
        using (var store = new BusinessStore(path))
        {
            var sizes = SnapshotCapacityFixture.Populate(store.State, _root, OnlineSnapshotCapacity.MaximumBytes - 1024);
            Check(sizes.SnapshotBytes == OnlineSnapshotCapacity.MaximumBytes - 1024 && sizes.EventCount == 120 && sizes.CharacterCount == 1000,
                "valid combined near-limit fixture uses bounded known sections");
            Check(store.State.WantedLifecycles[1].Timer500!.State == "running" && store.State.WantedLifecycles[2].Timer500!.State == "running",
                "capacity fixture preserves both real accepted timers");
            store.Save();
        }
        return path;
    }
    private static Task<Packet> NpcOpen(TcpFixture client) => client.Call(BusinessOp.NpcOpen,
        new BusinessOpenRequest { Npc = new(NpcLearningService.LiFengShou.Token.Key, 1) });
    private async Task SharedSnapshotCapacity()
    {
        string path = await CapacityPath("shared-capacity");
        await using (var server = Server(path))
        {
            await server.StartAsync(); await using var client = await Login(server);
            string before = Snapshot(server.Store.State); byte[] disk = File.ReadAllBytes(Path.Combine(path, "business-world.json"));
            var denied = (await NpcOpen(client)).Json<BusinessResult>();
            Check(!denied.ScriptSucceeded && denied.Saved && denied.Code == "online_snapshot_budget" && denied.Dialogue is null,
                "real NPC open refuses crowded shared snapshot before source effects");
            Check(before == Snapshot(server.Store.State) && disk.SequenceEqual(File.ReadAllBytes(Path.Combine(path, "business-world.json"))),
                "crowded shared-admission rejection leaves memory and disk byte-identical");
        }
        using (var store = new BusinessStore(path))
        {
            int safe = checked(OnlineSnapshotCapacity.MaximumBytes - OnlineSnapshotCapacity.NpcEntryGrowthBytes -
                (int)OnlineSnapshotCapacity.LifecycleReserveBytes(store.State, WantedLifecycleService.SnapshotGrowthReserveBytes) - 1024);
            Check(SnapshotCapacityFixture.Retune(store.State, safe).SnapshotBytes == safe, "fixture restored exact combined admission headroom"); store.Save();
        }
        var clock = new ManualClock();
        await using (var server = Server(path, clock))
        {
            await server.StartAsync(); await using var a = await Login(server); await using var b = await Login(server, "lifecycleqb", 2);
            var allowed = (await NpcOpen(a)).Json<BusinessResult>();
            Check(allowed.ScriptSucceeded && allowed.Saved && allowed.Dialogue is not null, "actual NPC source open succeeds with complete protected headroom");
            Check(server.Store.State.Gameplay.Events.Count > 120, "permitted source really appended its bounded event");
            clock.Advance(TimeSpan.FromSeconds(1801));
            var expiryA = (await a.WaitFor(WantedLifecycleOp.Changed, TimeSpan.FromSeconds(25))).Json<WantedLifecycleReply>();
            var expiryB = (await b.WaitFor(WantedLifecycleOp.Changed, TimeSpan.FromSeconds(25))).Json<WantedLifecycleReply>();
            Check(expiryA.ScriptSucceeded && expiryA.Saved && expiryA.State!.Stage == "expired" &&
                expiryB.ScriptSucceeded && expiryB.Saved && expiryB.State!.Stage == "expired", "two real scheduler timeout sources spend separate reserved capacity");
            Check(new[] { expiryA, expiryB }.All(r => r.State!.Reputation == 5 && r.State.Tasks[1100] == 0 && r.State.InventoryItems.Count == 0),
                "both owners receive once-only canonical source penalties and warrant cleanup");
            Check(new FileInfo(Path.Combine(path, "business-world.json")).Length <= OnlineSnapshotCapacity.MaximumBytes, "combined terminal snapshot remains within reader limit");
        }
        using (var store = new BusinessStore(path))
            Check(new uint[] { 1, 2 }.All(id => store.State.WantedLifecycles[id].Stage == "expired" && store.State.WantedLifecycles[id].Reputation == 5),
                "both near-limit terminal states reload from committed disk");
    }
    private async Task SharedCapacityArchiveRecovery()
    {
        string path = await CapacityPath("shared-capacity-archive");
        using (var store = new BusinessStore(path))
        {
            // Existing legal message shape, appended only in explicit stopped fixture setup.
            var source = store.State.Gameplay.Events.First(e => e.Player == 1000);
            store.State.Gameplay.Events.Add(source with { Sequence = store.State.Gameplay.NextSequence++ });
            SnapshotCapacityFixture.Retune(store.State, OnlineSnapshotCapacity.MaximumBytes - 1024); store.Save();
        }
        await using var server = Server(path); await server.StartAsync(); await using var client = await Login(server);
        var result = (await NpcOpen(client)).Json<BusinessResult>();
        Check(result.ScriptSucceeded && result.Saved && result.Dialogue is not null, "required actual history archival recovers aggregate headroom before source admission");
        Check(server.Store.State.Gameplay.FirstRetainedSequence == 65 && server.Store.State.Gameplay.Events.Count < 120 && server.Store.State.Gameplay.ArchiveHead.Length == 64,
            "real archival owner commits expected retained window and hash chain");
        Check(OnlineSnapshotCapacity.CanAdmit(server.Store.State, WantedLifecycleService.SnapshotGrowthReserveBytes, spendingLifecycle: 1),
            "archive recovery still protects the other real owner's timeout reserve");
    }
}
