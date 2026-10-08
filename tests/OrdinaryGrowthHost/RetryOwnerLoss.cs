using System.Text.Json;
using Jianxia2.Shared;
using StoryReply = Jianxia2.Shared.StarterStoryReply;
internal sealed partial class OrdinaryGrowthHostSuite
{
    internal async Task RunRetryOwners()
    {
        if (Directory.Exists(report)) throw new InvalidOperationException("fresh_report_required");
        Directory.CreateDirectory(report); Directory.CreateDirectory(temporary);
        try
        {
            foreach (string loss in new[] { "logout", "disconnect", "ticket-expiry", "character-switch", "replacement-old-peer" }) await RetryOwnerLoss(loss);
            File.WriteAllText(Path.Combine(report, "report.json"), JsonSerializer.Serialize(new { Passed = true, Assertions = assertions,
                Cases = new[] { "logout", "disconnect", "ticket-expiry", "character-switch", "replacement-old-peer" }, Movements = movements,
                Authority = "Two fresh real TCP accounts and source261-earned EXP; real store replace fault and actual scheduler; no injected actor rewards or source callbacks",
                OfflineSourceCallbacks = 0, PendingReceiptPreserved = true, ReauthenticationCompletesOnce = true, OriginalGsExecuted = false }, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine("PASS ordinary timer owner-loss TCP " + assertions + " assertions");
        }
        finally { Directory.Delete(temporary, true); }
    }
    private async Task WaitRetry(Func<bool> condition, string label)
    {
        var deadline = DateTime.UtcNow.AddSeconds(6);
        while (!condition()) { if (DateTime.UtcNow >= deadline) throw new TimeoutException(label); await Task.Delay(120); }
        Check(true, label);
    }
    private async Task<StoryReply> EarnFirstReward(TrainingHostFixture f, TrainingHostWire c)
    {
        await WalkNpc(f, c, "yesou"); var story = await Open(c, "yesou");
        story = await Story(c, StarterStoryOp.Accept, Intent(story, 261)); Check(story.Accepted, "real source261 accepted");
        story = await Story(c, StarterStoryOp.Finish, Intent(story, 261));
        Check(story.Accepted && story.State is { Level: 1, Experience: 10 }, "real source261 supplies only upgrade EXP"); return story;
    }
    private async Task RetryOwnerLoss(string loss)
    {
        // The no-reading source context requires UTC seconds >1. Start this
        // short journey at an explicit nonzero test clock, not the Unix origin.
        await using var f = new TrainingHostFixture(root, maps, Path.Combine(temporary, loss), initialClockTicks: TimeSpan.FromMinutes(1).Ticks);
        await f.Host.StartAsync(); var authA = TrainingHostFixture.Credentials(); var authB = TrainingHostFixture.Credentials();
        TrainingHostWire? a = null, b = null, replacement = null, returned = null;
        try
        {
            a = await f.Register(authA); b = await f.Register(authB);
            var bornA = await TrainingHostFixture.Create(a, TrainingHostFixture.Intent("失主测试甲")); Check(bornA.Accepted, "fresh ownerA");
            var spare = await TrainingHostFixture.Create(a, TrainingHostFixture.Intent("失主备用角")); Check(spare.Accepted, "fresh switch character");
            var bornB = await TrainingHostFixture.Create(b, TrainingHostFixture.Intent("失主测试乙")); Check(bornB.Accepted, "fresh independent ownerB");
            await TrainingHostFixture.Select(a, bornA.CharacterId); await TrainingHostFixture.Select(b, bornB.CharacterId);
            await EarnFirstReward(f, a);
            var quote = (await Growth(a, OrdinaryGrowthOp.StateRequest, new EmptyRequest())).State!;
            var request = new OrdinaryGrowthRequest { RequestId = Guid.NewGuid().ToString("N"), Generation = quote.Generation,
                ExpectedActorRevision = quote.ActorRevision, ExpectedPlayerRevision = quote.PlayerRevision };
            Check((await Growth(a, OrdinaryGrowthOp.Upgrade, request)).Accepted, "source-earned level2 committed");
            await f.Fault(b, true); f.Clock.Advance(TimeSpan.FromMilliseconds(1000));
            await WaitRetry(() => f.Host.OrdinaryGrowth?.IsSaved == false, loss + ":real due timer replace failure");
            var observedDirty = (await b.Call(BusinessOp.StateRequest, new EmptyRequest())).Json<BusinessActorState>();
            Check(!observedDirty.Saved, "other live owner sees global save barrier"); int recoveryStart = b.Observed.Count;
            var playerA = f.Host.Store.State.AdventurePlayers[bornA.CharacterId];
            string receipt = JsonSerializer.Serialize(playerA.OrdinaryGrowth);
            Check(playerA.OrdinaryGrowth!.Receipts.Count == 1 && !playerA.OrdinaryGrowth.Receipts[0].Timer.Completed, "failed private timer proposal leaves durable pending receipt");
            var blocked = await b.Call(AdventureMovementOp.Move, TrainingHostFixture.Move(await TrainingHostFixture.State(b), TrainingHostFixture.Target("yesou")));
            Check(blocked.Opcode == Op.Result && blocked.Json<ActionResult>().Error == "ordinary_growth_save_pending", "while owner live global retry barrier blocks another mutation");
            if (loss == "logout") Check((await a.Call(Op.Logout, new EmptyRequest())).Json<ActionResult>().Success, "actual logout");
            else if (loss == "disconnect") { await a.DisposeAsync(); a = null; }
            else if (loss == "ticket-expiry")
            {
                f.Clock.Advance(TimeSpan.FromHours(3));
                // No packet from A: the owning scheduler must notice silent expiry.
                await WaitRetry(() => f.Host.OrdinaryGrowth!.IsSaved, "silent expired ticket releases only discarded proposal latch");
                await b.DisposeAsync(); b = await f.Login(authB); await TrainingHostFixture.Select(b, bornB.CharacterId);
            }
            else if (loss == "character-switch") await TrainingHostFixture.Select(a, spare.CharacterId);
            else
            {
                replacement = await f.Login(authA); await TrainingHostFixture.Select(replacement, bornA.CharacterId);
                await WaitRetry(() => !f.Host.OrdinaryGrowth!.IsSaved, "replacement owner has its own failed timer retry");
                Check((await a.Call(Op.Logout, new EmptyRequest())).Json<ActionResult>().Success, "retired old peer logs out after replacement failure");
                await a.DisposeAsync(); a = null; await Task.Delay(240);
                Check(!f.Host.OrdinaryGrowth!.IsSaved, "old peer cleanup cannot erase live replacement owner's retry barrier");
                Check((await replacement.Call(Op.Logout, new EmptyRequest())).Json<ActionResult>().Success, "replacement actual logout");
            }
            await WaitRetry(() => f.Host.OrdinaryGrowth!.IsSaved, loss + ":absent selected owner clears volatile retry barrier");
            Check(JsonSerializer.Serialize(playerA.OrdinaryGrowth) == receipt, "owner loss does not run callback or change pending receipt");
            await f.Fault(b, false);
            if (loss != "ticket-expiry")
            {
                for (int i = 0; i < 30 && !b.Observed.Skip(recoveryStart).Any(p => p.Opcode == BusinessOp.State && p.Json<BusinessActorState>() is { Saved: true } state && state.Revision == observedDirty.Revision); i++)
                { await Task.Delay(120); await b.Call(Op.Ping, new EmptyRequest()); }
                Check(b.Observed.Skip(recoveryStart).Any(p => p.Opcode == BusinessOp.State && p.Json<BusinessActorState>() is { Saved: true } state && state.Revision == observedDirty.Revision),
                    "same-revision unsolicited recovery reaches stationary other owner without a new action");
            }
            await EarnFirstReward(f, b);
            Check(JsonSerializer.Serialize(playerA.OrdinaryGrowth) == receipt && !playerA.OrdinaryGrowth!.Receipts[0].Timer.Completed,
                "other owner completed actual source action; offline timer still pending and unchanged");
            returned = await f.Login(authA); await TrainingHostFixture.Select(returned, bornA.CharacterId);
            await WaitRetry(() => playerA.OrdinaryGrowth!.Receipts[0].Timer.Completed, loss + ":authenticated return completes one timer");
            var replay = await Growth(returned, OrdinaryGrowthOp.Upgrade, request);
            Check(replay.Accepted && replay.WasReplay && replay.State is { Level: 2, Experience: 0, Potential: 3, PendingTimer: false }, "return replays purchase without new EXP or level");
            long completed = playerA.OrdinaryGrowth!.Receipts[0].Timer.CompletedUnixMs;
            f.Clock.Advance(TimeSpan.FromSeconds(10)); await Task.Delay(240);
            Check(playerA.OrdinaryGrowth.Receipts[0].Timer.CompletedUnixMs == completed && playerA.OrdinaryGrowth.Receipts.Count == 1,
                "no repeated completion after authenticated recovery");
            Console.WriteLine("PASS ordinary retry owner loss " + loss);
        }
        finally
        {
            // Clear only the test's filesystem-fault seam; production service
            // cleanup and owner retirement are exercised by real socket disposal.
            f.Host.Store.BeforeReplace = null;
            if (a is not null) await a.DisposeAsync(); if (b is not null) await b.DisposeAsync();
            if (replacement is not null) await replacement.DisposeAsync(); if (returned is not null) await returned.DisposeAsync();
        }
    }
}
