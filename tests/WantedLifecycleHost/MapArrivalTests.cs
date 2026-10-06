using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

internal sealed partial class LifecycleHostSuite
{
    private async Task<string> AcceptedPath(string label)
    {
        string path = await Seed(label);
        await using var server = Server(path); server.WantedLifecycle!.RandomForTest = (lo, _) => lo;
        await server.StartAsync(); await using var client = await Login(server); await Accept(client); return path;
    }
    private static OnlineState Disk(string path) => JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(path, "business-world.json")), BusinessStore.Json)!;
    private void ActualMembership(BusinessServer server, int map)
    {
        Check(server.Store.State.Gameplay.Actors[1].Map == map && server.Npc.WorldMemberships().Single(w => w.Map == map).Actors.Contains(1) &&
            server.Npc.WorldMemberships().Where(w => w.Map != map).All(w => !w.Actors.Contains(1)), "exact actor and held membership agree");
    }
    private async Task ArrivalWriteFailure()
    {
        string path = await AcceptedPath("arrival-write-failure");
        await using var server = Server(path); var selection = server.WantedLifecycle!.State(1).State!.Selection!;
        byte[] before = File.ReadAllBytes(Path.Combine(path, "business-world.json"));
        server.Store.BeforeReplace = () => throw new IOException("isolated movement write failure");
        try
        {
            var move = server.SetPositionFromServer(1, selection.Map, selection.RawWorldX, selection.RawWorldY);
            Check(move.ScriptSucceeded && !move.Saved && move.Code == "storage_save_failed", "actual movement effects retained after snapshot failure");
            ActualMembership(server, selection.Map);
            Check(server.Store.State.WantedMapEntries.ContainsKey(1) && before.SequenceEqual(File.ReadAllBytes(Path.Combine(path, "business-world.json"))), "real arrival retained only in memory until movement commit");
            Check(server.Store.State.WantedLifecycles[1].Region600!.State == "registered", "uncommitted movement cannot dispatch source callback");
        }
        finally { server.Store.BeforeReplace = null; }
        int creates = 0; server.WantedLifecycle.ObserveHostForTest = call => { if (call.Name == "CreateNpc") creates++; };
        var retry = server.SetPositionFromServer(1, selection.Map, selection.RawWorldX + 1, selection.RawWorldY);
        Check(retry.Saved && server.Store.State.WantedLifecycles[1].Stage == "spawn-unsupported" && creates == 1, "same-destination retry commits earlier actual arrival and attempts source once");
        Check(server.Store.State.WantedMapEntries.Count == 0 && Disk(path).WantedMapEntries.Count == 0, "fired receipt retired atomically on disk");
        server.SetPositionFromServer(1, selection.Map, selection.RawWorldX + 2, selection.RawWorldY);
        Check(creates == 1 && server.Store.State.WantedLifecycles[1].Tasks[1105] == 0, "no duplicate callback or invented target index");
    }
    private async Task ArrivalBeforeStoreFailure()
    {
        string path = await AcceptedPath("arrival-before-store");
        await using var server = Server(path); var selection = server.WantedLifecycle!.State(1).State!.Selection!;
        server.Npc.BeforeSave = () => throw new IOException("isolated before-store failure");
        try
        {
            var move = server.SetPositionFromServer(1, selection.Map, selection.RawWorldX, selection.RawWorldY);
            Check(move.ScriptSucceeded && !move.Saved && server.Store.State.WantedMapEntries.ContainsKey(1), "finally captures actual arrival even before store save hook");
            Check(Disk(path).Gameplay.Actors[1].Map == 100 && Disk(path).WantedMapEntries.Count == 0, "failed pre-store hook publishes no disk arrival");
        }
        finally { server.Npc.BeforeSave = null; }
        await server.StartAsync();
        await Until(() => server.WantedLifecycle.State(1).State!.Stage == "spawn-unsupported", "ticker retries captured real movement");
        Check(server.Store.State.WantedMapEntries.Count == 0 && Disk(path).Gameplay.Actors[1].Map == selection.Map, "actual ticker persists and consumes captured arrival");
    }
    // This fault is injected only in memory after the movement bytes are already
    // serialized. Disk always records the original profile revision and real move.
    private (long Revision, long AcceptedRevision) BlockArrivalAfterMovement(BusinessServer server)
    {
        var profile = server.Store.State.WantedLifecycles[1];
        var original = (profile.Revision, profile.AcceptedRevision);
        server.Store.BeforeReplace = () => { profile.Revision = WantedLifecycleService.MaximumRevision; profile.AcceptedRevision = profile.Revision - 1; };
        var selection = profile.Selection!;
        try
        {
            var move = server.SetPositionFromServer(1, selection.Map, selection.RawWorldX, selection.RawWorldY);
            Check(move.ScriptSucceeded && move.Saved && server.Store.State.WantedMapEntries.ContainsKey(1) && profile.Region600!.State == "registered", "source admission refusal preserves committed arrival receipt");
        }
        finally { server.Store.BeforeReplace = null; }
        return original;
    }
    private async Task ArrivalBlockedReopenAway()
    {
        string path = await AcceptedPath("arrival-blocked-away");
        await using (var server = Server(path))
        {
            var original = BlockArrivalAfterMovement(server); var profile = server.Store.State.WantedLifecycles[1];
            var receipt = server.Store.State.WantedMapEntries[1];
            var movedAway = server.SetPositionFromServer(1, 100, 1607, 2970);
            Check(movedAway.ScriptSucceeded && movedAway.Saved && ReferenceEquals(receipt, server.Store.State.WantedMapEntries[1]), "departure cannot replace earlier real arrival");
            profile.Revision = original.Revision; profile.AcceptedRevision = original.AcceptedRevision; server.Store.Save();
            Check(Disk(path).Gameplay.Actors[1].Map == 100 && Disk(path).WantedMapEntries[1].EnteredMap == 204, "earlier actual arrival persisted while actor is elsewhere");
        }
        await using (var server = Server(path))
        {
            int creates = 0; server.WantedLifecycle!.ObserveHostForTest = call => { if (call.Name == "CreateNpc") creates++; };
            await server.StartAsync(); await Until(() => server.WantedLifecycle.State(1).State!.Stage == "spawn-unsupported", "reopened arrival replay");
            Check(creates == 1 && server.Store.State.WantedMapEntries.Count == 0, "reopened ticker consumes recorded actual arrival exactly once");
            ActualMembership(server, 100); await Task.Delay(1100); Check(creates == 1, "replayed receipt cannot redispatch on later ticks");
        }
    }
    private async Task ArrivalReservationFailure()
    {
        string path = await AcceptedPath("arrival-reservation-failure");
        await using var server = Server(path); var profile = server.Store.State.WantedLifecycles[1]; var selection = profile.Selection!;
        int sourceCalls = 0; server.WantedLifecycle!.ObserveHostForTest = _ => sourceCalls++;
        server.Store.BeforeReplace = () => { if (profile.Region600!.State == "fired") throw new IOException("isolated callback reservation failure"); };
        try
        {
            server.SetPositionFromServer(1, selection.Map, selection.RawWorldX, selection.RawWorldY);
            Check(profile.Region600!.State == "fired" && profile.PendingEntry == "CreateKiller" && server.Store.State.WantedMapEntries.ContainsKey(1), "failed fired reservation retains receipt in memory");
            var disk = Disk(path); Check(disk.WantedLifecycles[1].Region600!.State == "registered" && disk.WantedMapEntries.ContainsKey(1), "disk still has dispatchable prior committed arrival");
            Check(sourceCalls == 0, "source is never invoked before reservation commits");
        }
        finally { server.Store.BeforeReplace = null; }
        var state = server.WantedLifecycle.State(1);
        Check(state.Saved && server.Store.State.WantedMapEntries.Count == 0 && Disk(path).WantedMapEntries.Count == 0, "retry commits fired prefix and receipt removal atomically");
        server.SetPositionFromServer(1, selection.Map, selection.RawWorldX + 1, selection.RawWorldY);
        Check(sourceCalls == 0 && profile.Tasks[1105] == 0, "retained fired prefix never replays an uncertain callback or invents an NPC");
    }
    private async Task ArrivalExpiryBeforeReplay()
    {
        string path = await AcceptedPath("arrival-expiry-before-replay");
        await using (var server = Server(path))
        {
            var original = BlockArrivalAfterMovement(server); var profile = server.Store.State.WantedLifecycles[1];
            profile.Revision = original.Revision; profile.AcceptedRevision = original.AcceptedRevision; server.Store.Save();
        }
        var clock = new ManualClock(); clock.Advance(TimeSpan.FromSeconds(1801));
        await using var reopened = Server(path, clock); int creates = 0;
        reopened.WantedLifecycle!.ObserveHostForTest = call => { if (call.Name == "CreateNpc") creates++; };
        await reopened.StartAsync(); await Until(() => reopened.WantedLifecycle.State(1).State!.Stage == "expired", "expiry takes priority over queued arrival");
        Check(creates == 0 && reopened.Store.State.WantedMapEntries.Count == 0 && Disk(path).WantedMapEntries.Count == 0, "real timeout cancels receipt without late target attempt");
        Check(reopened.Store.State.WantedLifecycles[1].Reputation == 5, "queued receipt does not duplicate timeout penalty");
    }
    private async Task ArrivalReceiptValidation()
    {
        string path = await AcceptedPath("arrival-receipt-validation");
        await using var server = Server(path); var original = BlockArrivalAfterMovement(server); var profile = server.Store.State.WantedLifecycles[1];
        profile.Revision = original.Revision; profile.AcceptedRevision = original.AcceptedRevision; server.Store.Save();
        string snapshot = Snapshot(server.Store.State);
        foreach (var corrupt in new Action<OnlineState>[]
        {
            s => s.WantedMapEntries = null!, s => s.WantedMapEntries[1] = null!,
            s => s.WantedMapEntries[2] = s.WantedMapEntries[1], s => s.WantedMapEntries[1].CharacterId = 2,
            s => s.WantedMapEntries[1].CharacterGeneration++, s => s.WantedMapEntries[1].ProfileGeneration++,
            s => s.WantedMapEntries[1].RegionHandle++, s => s.WantedMapEntries[1].RegionRegistrationId = new string('0', 64),
            s => s.WantedMapEntries[1].EnteredMap = 207, s => s.WantedMapEntries[1].ProfileRevision = 1,
            s => s.WantedMapEntries[1].ProfileRevision = s.WantedLifecycles[1].Revision + 1,
            s => s.WantedMapEntries[1].ActorRevision = 1, s => s.WantedMapEntries[1].ActorRevision = s.Gameplay.Actors[1].Revision + 1,
            s => s.WantedMapEntries[1].PreviousMap = s.WantedMapEntries[1].EnteredMap,
            s => s.WantedMapEntries[1].PreviousMap = 99999, s => s.Gameplay.Actors[1].Map = 100
        })
        {
            var clone = JsonSerializer.Deserialize<OnlineState>(snapshot, BusinessStore.Json)!; corrupt(clone);
            Throws<InvalidDataException>(() => BusinessStore.Validate(clone), "invalid arrival receipt rejected");
        }
        Check(snapshot == Snapshot(server.Store.State), "negative validation never mutates canonical state");
    }
    private async Task ArrivalNoTransition()
    {
        string path = await Seed("arrival-no-transition"); await using var server = Server(path);
        server.WantedLifecycle!.RandomForTest = (lo, _) => lo;
        Check(server.SetPositionFromServer(1, 204, 100, 100).Saved, "trusted placement before acceptance");
        await server.StartAsync(); await using var client = await Login(server); var accepted = await Accept(client);
        server.SetPositionFromServer(1, 204, 101, 100); await Task.Delay(1100);
        Check(server.Store.State.WantedMapEntries.Count == 0 && (await State(client)).State!.Region600!.State == "registered", "existing target-map residence and same-map movement cannot fabricate arrival");
        Check(server.Store.State.WantedLifecycles[1].Revision == accepted.Revision, "same-map movement leaves source callback uninvoked");
    }
    private async Task ArrivalBeforeMovementFailure()
    {
        string path = await AcceptedPath("arrival-before-movement"); await using var server = Server(path);
        for (int i = 0; i < 121; i++) Check(server.SetPositionFromServer(1, 100, 1607 + i, 2970).Saved, "real event queue populated without map transition");
        var before = server.Npc.ActorSnapshot(new(1, 1)); var selection = server.WantedLifecycle!.State(1).State!.Selection!;
        server.Store.BeforeReplace = () => throw new IOException("isolated archival checkpoint failure");
        try
        {
            var move = server.SetPositionFromServer(1, selection.Map, selection.RawWorldX, selection.RawWorldY);
            Check(!move.ScriptSucceeded && !move.Saved && move.Code == "history_checkpoint_failed_before_effects", "failed pre-movement archive rejects movement");
            Check(server.Store.State.WantedMapEntries.Count == 0 && Snapshot(server.Npc.ActorSnapshot(new(1, 1))) == Snapshot(before), "pre-movement checkpoint never captures a planned destination");
        }
        finally { server.Store.BeforeReplace = null; }
    }
}
