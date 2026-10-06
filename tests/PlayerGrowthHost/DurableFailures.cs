using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;

internal sealed partial class GrowthSuite
{
    private static OnlineState Disk(GrowthFixture fixture) => JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(fixture.SavePath, "business-world.json")), BusinessStore.Json)!;
    private async Task DurableFailures()
    {
        int growthWrites = 0, timerWrites = 0;
        var fixture = Fixture("durable-baseline"); var clock = new CombatClock(); await fixture.Seed(clock);
        await using (var server = fixture.Server(clock))
        {
            await server.StartAsync(); await using var client = await fixture.Login(server);
            var state = await GrowthFixture.State(client);
            server.Store.BeforeReplace = () => growthWrites++;
            var reply = (await client.Call(PlayerGrowthOp.Upgrade, GrowthFixture.Request(state.State!))).Json<PlayerGrowthReply>();
            server.Store.BeforeReplace = null;
            Check(reply.Accepted && reply.Saved && growthWrites >= 8, "count_actual_growth_durable_writes");
            server.Store.BeforeReplace = () => timerWrites++;
            await Timer(server, client, clock, 0);
            server.Store.BeforeReplace = null;
            Check(timerWrites >= 3, "count_actual_timer_durable_writes");
        }
        for (int n = 1; n <= growthWrites; n++)
        { int target = n; await Test("growth-durable-prefix-" + n + "-separate-os-reopen", () => DurablePrefix(target, timer: false)); }
        for (int n = 1; n <= timerWrites; n++)
        { int target = n; await Test("timer-durable-prefix-" + n + "-separate-os-reopen", () => DurablePrefix(target, timer: true)); }
        _outcomes.Add(new { growthWrites, timerWrites, everyObservedDurableWriteFaulted = true, failedWritesHeldThroughShutdown = true });
    }
    private async Task DurablePrefix(int failAt, bool timer)
    {
        var fixture = Fixture((timer ? "timer" : "growth") + "-prefix-" + failAt); var clock = new CombatClock(); await fixture.Seed(clock);
        var server = fixture.Server(clock); bool failed = false, shutdownRejected = false; int seen = 0, attempts = 0, sourceCalls = 0;
        byte[]? prefix = null; string phase = "";
        try
        {
            server.PlayerGrowth!.ObserveHostForTest = _ => sourceCalls++;
            await server.StartAsync(); await using var client = await fixture.Login(server);
            var state = await GrowthFixture.State(client);
            if (timer) { await Upgrade(server, client, fixture); state = await GrowthFixture.State(client); }
            server.Store.BeforeReplace = () =>
            {
                attempts++;
                if (!failed && ++seen == failAt)
                {
                    failed = true; prefix = File.ReadAllBytes(Path.Combine(fixture.SavePath, "business-world.json"));
                    var disk = Disk(fixture);
                    phase = timer ? disk.PlayerGrowth[1].Timer?.Phase ?? "None" : disk.PlayerGrowth[1].Receipt?.Phase ?? "None";
                }
                if (failed) throw new IOException("fixture_persistent_growth_write_failure");
            };
            if (timer)
            {
                clock.Advance(TimeSpan.FromMilliseconds(1100));
                for (int n = 0; !failed; n++) { Check(n < 50, "requested_timer_fault_reached"); await Task.Delay(50); await GrowthFixture.State(client); }
            }
            else await client.Call(PlayerGrowthOp.Upgrade, GrowthFixture.Request(state.State!));
            Check(failed && prefix is not null && prefix.SequenceEqual(File.ReadAllBytes(Path.Combine(fixture.SavePath, "business-world.json"))), "exact_successful_disk_prefix_preserved");
            int calls = sourceCalls; clock.Advance(TimeSpan.FromSeconds(5)); await Task.Delay(150);
            Check(sourceCalls == calls && prefix!.SequenceEqual(File.ReadAllBytes(Path.Combine(fixture.SavePath, "business-world.json"))), "no_source_or_timer_progress_after_failed_write");
        }
        finally
        {
            try { await server.DisposeAsync(); }
            catch (IOException error) when (failed && error.Message == "shutdown_snapshot_failed") { shutdownRejected = true; }
        }
        Check(failed && shutdownRejected && attempts > failAt && prefix!.SequenceEqual(File.ReadAllBytes(Path.Combine(fixture.SavePath, "business-world.json"))),
            "durable_fault_remains_active_through_shutdown");
        await GrowthFreshProcess.Run(fixture, clock, "prefix", 0);
        _outcomes.Add(new { mode = timer ? "timer-prefix" : "growth-prefix", failAt, phase, separateAuthenticatedOsReopen = true, noBlindSourceReplay = true });
    }
}
