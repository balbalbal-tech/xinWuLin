using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

internal sealed partial class WarrantHostSuite
{
    private async Task PersistenceFaults()
    {
        await Test("missing-resource-preflight-and-exact-NewWorld-no-effects", MissingResource);
        foreach (string phase in new[] { "Reserved", "NewWorldPending", "NewWorldApplied", "FightPending", "FightApplied", "Finished" })
            await Test("persistent-save-failure-at-" + phase + "-direct-restart", () => PersistenceFault(phase));
    }

    private async Task MissingResource()
    {
        var fixture = Fixture("missing-resource"); await fixture.Seed(); var clock = new WarrantClock();
        await using var server = fixture.Server(clock); WarrantFixture.SourceDraws(server); await server.StartAsync(); await using var client = await fixture.Login(server);
        await Accept(server, client); var menu = await Menu(client); int calls = 0, checks = 0;
        server.WantedWarrant!.ObserveHostForTest = _ => calls++;
        server.WantedWarrant.WorldAvailableForTest = _ => false;
        string actor = Bytes(server.Store.State.Gameplay.Actors[1]);
        Check(WarrantRejected(await client.Call(WantedWarrantOp.Choose, Choice(menu))) && calls == 0 && actor == Bytes(server.Store.State.Gameplay.Actors[1]),
            "explicit restrictive missing-resource preflight denies before source");
        server.WantedWarrant.WorldAvailableForTest = null;
        menu = await Menu(client); calls = 0;
        server.WantedWarrant.WorldAvailableForTest = _ => ++checks == 1;
        var reply = (await client.Call(WantedWarrantOp.Choose, Choice(menu))).Json<WantedWarrantReply>();
        Check(reply.Accepted && !reply.ScriptSucceeded && reply.Saved && !reply.NewWorldApplied && !reply.FightApplied && calls == 1 && checks == 2,
            "resource disappearance at actual NewWorld throws before Fight1");
        Check(actor == Bytes(server.Store.State.Gameplay.Actors[1]) && server.Store.State.WantedMapEntries.Count == 0 && server.Store.State.WantedCombat!.Entities.Count == 0,
            "resource rejection retains actual actor membership and no target");
        server.WantedWarrant.WorldAvailableForTest = null;
    }

    private async Task PersistenceFault(string phase)
    {
        var fixture = Fixture("fault-" + phase); await fixture.Seed(); var clock = new WarrantClock();
        var server = fixture.Server(clock); string save = Path.Combine(fixture.SavePath, "business-world.json");
        bool blocked = false; int blockedWrites = 0; byte[]? durable = null;
        List<string> sourceCalls = []; WantedWarrantChooseRequest? choice = null; WantedLifecycleSelectionView? selection = null;
        try
        {
            WarrantFixture.SourceDraws(server); await server.StartAsync(); await using var client = await fixture.Login(server);
            await Accept(server, client); selection = server.WantedLifecycle!.State(1).State!.Selection!;
            var menu = await Menu(client); choice = Choice(menu, id: "fault-choice");
            server.WantedWarrant!.ObserveHostForTest = call => sourceCalls.Add(call.Name);
            server.Store.BeforeReplace = () => { if (blocked) { blockedWrites++; throw new IOException("fixture_persistent_warrant_save_failure"); } };
            server.WantedWarrant.BeforePhaseForTest = current =>
            {
                if (blocked || current == phase)
                {
                    if (!blocked) durable = File.ReadAllBytes(save);
                    blocked = true; blockedWrites++; throw new IOException("fixture_persistent_warrant_save_failure");
                }
            };
            var reply = (await client.Call(WantedWarrantOp.Choose, choice)).Json<WantedWarrantReply>();
            Check(blocked && durable is not null && !reply.ScriptSucceeded && !reply.Saved, phase + " failed save never publishes full success");
            bool movedInMemory = phase is "NewWorldApplied" or "FightPending" or "FightApplied" or "Finished";
            bool fightInMemory = phase is "FightApplied" or "Finished";
            Check(reply.NewWorldApplied == movedInMemory && reply.FightApplied == fightInMemory &&
                server.Store.State.Gameplay.Actors[1].Map == (movedInMemory ? selection.Map : 100) &&
                server.Store.State.Gameplay.Actors[1].Travel!.FightState == (fightInMemory ? 1 : 0), phase + " reply retains exact actually applied in-memory prefix");
            string[] expectedCalls = phase == "Reserved" ? [] : phase is "NewWorldPending" or "NewWorldApplied" ? ["NewWorld"] : ["NewWorld", "SetFightState"];
            Check(sourceCalls.SequenceEqual(expectedCalls), phase + " source stops at original effect prefix");
            Check(durable!.SequenceEqual(File.ReadAllBytes(save)) && server.Store.State.WantedCombat!.Entities.Count == 0,
                phase + " unsaved prefix is never mistaken for a dispatched arrival");
        }
        finally
        {
            try { await server.DisposeAsync(); }
            catch (IOException) when (blocked) { }
        }
        Check(blockedWrites >= 2 && durable is not null && durable.SequenceEqual(File.ReadAllBytes(save)), phase + " continued writes remain denied through shutdown");
        bool movedOnDisk = phase is "FightPending" or "FightApplied" or "Finished";
        bool fightOnDisk = phase == "Finished";
        using (var disk = new BusinessStore(fixture.SavePath, WantedLifecycleWorlds.All))
        {
            var actor = disk.State.Gameplay.Actors[1]; var receipt = disk.State.WantedWarrants[1].Receipt;
            Check(actor.Map == (movedOnDisk ? selection!.Map : 100) && actor.Travel!.FightState == (fightOnDisk ? 1 : 0) &&
                disk.State.WantedMapEntries.ContainsKey(1) == movedOnDisk && disk.State.WantedCombat!.Entities.Count == 0,
                phase + " fresh stopped-store retains exact durable movement/fight/arrival prefix");
            string expectedPhase = phase switch { "Reserved" => "Finished", "NewWorldPending" => "Reserved", "NewWorldApplied" => "NewWorldPending",
                "FightPending" => "NewWorldApplied", "FightApplied" => "FightPending", _ => "FightApplied" };
            Check(receipt!.Phase == expectedPhase && receipt.NewWorldApplied == movedOnDisk && receipt.FightApplied == fightOnDisk,
                phase + " durable reservation does not imply uncommitted effect");
        }
        int callsAfterRestart = 0;
        await using (var restarted = fixture.Server(clock))
        {
            WarrantFixture.SourceDraws(restarted); restarted.WantedWarrant!.ObserveHostForTest = _ => callsAfterRestart++;
            await restarted.StartAsync(); await using var client = await fixture.Login(restarted);
            var state = await Warrant(client); var combat = await Combat(client);
            await client.Call(WantedWarrantOp.Choose, choice! with { RequestId = "restart-failed-choice" });
            Check(callsAfterRestart == 0 && state.ScriptSucceeded == (phase == "Reserved"), phase + " restart never reruns source tail or resurrects in-memory menu");
            Check(restarted.Store.State.Gameplay.Actors[1].Map == (movedOnDisk ? selection!.Map : 100) &&
                restarted.Store.State.Gameplay.Actors[1].Travel!.FightState == (fightOnDisk ? 1 : 0), phase + " restart never synthesizes missing Fight1");
            Check(combat.Snapshot!.Entities.Count == (movedOnDisk ? 1 : 0) && restarted.Store.State.WantedMapEntries.Count == 0,
                phase + " only actual durable map receipt creates one source entity on restart");
            clock.Advance(TimeSpan.FromSeconds(1800)); await Warrant(client); await Lifecycle(client);
            Check(restarted.Store.State.WantedLifecycles[1].Tasks[1100] == 0 && restarted.Store.State.WantedLifecycles[1].Stage == "expired" && callsAfterRestart == 0,
                phase + " interrupted warrant never freezes original lifecycle deadline");
        }
        _outcomes.Add(new { mode = "save-failure", phase, sourceCalls, durableMoved = movedOnDisk, durableFightState = fightOnDisk ? 1 : 0,
            callsAfterRestart, continuedWritesDeniedThroughShutdown = true, directDiskAndHostRestart = true,
            actualArrivalRecoveredOnce = movedOnDisk, noInventedArrival = !movedOnDisk, lifecycleTimeoutStillWorks = true,
            durablePrefixSha256 = Convert.ToHexString(SHA256.HashData(durable!)).ToLowerInvariant() });
    }
}
