using System.Diagnostics;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

internal static class GrowthFreshProcess
{
    internal static async Task Run(GrowthFixture fixture, TimeProvider clock, string kind, long expectedExperience, bool reads = true)
    {
        string config = Path.Combine(Path.GetDirectoryName(fixture.SavePath)!, "growth-verify-" + Guid.NewGuid().ToString("N") + ".json");
        var options = new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write, Share = FileShare.None };
        if (!OperatingSystem.IsWindows()) options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
        try
        {
            await using (var file = new FileStream(config, options))
                await JsonSerializer.SerializeAsync(file, new { root = fixture.Root, maps = fixture.Maps, save = fixture.SavePath,
                    username = fixture.First, password = fixture.Password, mode = fixture.Mode, clockAtUtc = clock.GetUtcNow(),
                    kind, expectedExperience, reads });
            var start = new ProcessStartInfo(Environment.ProcessPath ?? throw new InvalidOperationException("fixture_process_path_missing")) {
                UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true };
            start.ArgumentList.Add(typeof(GrowthFixture).Assembly.Location); start.ArgumentList.Add("--verify"); start.ArgumentList.Add(config);
            using var process = Process.Start(start) ?? throw new InvalidOperationException("fixture_verifier_start_failed");
            var output = process.StandardOutput.ReadToEndAsync(); var errors = process.StandardError.ReadToEndAsync();
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(40));
            try { await process.WaitForExitAsync(timeout.Token); }
            catch { if (!process.HasExited) process.Kill(entireProcessTree: true); throw; }
            string result = await output; string error = await errors;
            if (process.ExitCode != 0 || !result.Split('\n').Any(line => line.Trim() == "FRESH_PROCESS_GROWTH_VERIFIED"))
                throw new InvalidOperationException("fixture_fresh_process_verification_failed:" +
                    System.Text.RegularExpressions.Regex.Match(error, @"fixture_[a-z_]+").Value);
        }
        finally { if (File.Exists(config)) File.Delete(config); }
    }
    internal static async Task Verify(string[] args)
    {
        if (args.Length != 1) throw new ArgumentException("private-verification-config");
        using var json = JsonDocument.Parse(File.ReadAllBytes(args[0])); var input = json.RootElement;
        string save = input.GetProperty("save").GetString()!, mode = input.GetProperty("mode").GetString()!, kind = input.GetProperty("kind").GetString()!;
        long expected = input.GetProperty("expectedExperience").GetInt64(); bool reads = input.GetProperty("reads").GetBoolean();
        var fixture = new GrowthFixture(input.GetProperty("root").GetString()!, input.GetProperty("maps").GetString()!, save, mode);
        var clock = new CombatClock(); clock.Advance(input.GetProperty("clockAtUtc").GetDateTimeOffset() - clock.GetUtcNow());
        int sourceCalls = 0;
        await using (var server = fixture.Server(clock))
        {
            server.PlayerGrowth!.ObserveHostForTest = _ => sourceCalls++;
            if (server.WantedWarrant is not null) server.WantedWarrant.ObserveHostForTest = _ => sourceCalls++;
            server.WantedLifecycle!.RandomForTest = (_, _) => throw new InvalidOperationException("fixture_restart_must_not_redraw");
            await server.StartAsync(); await using var client = await TcpFixture.Connect(server.Port);
            if (!(await client.Call(Op.AuthLogin, new AuthRequest { Username = input.GetProperty("username").GetString()!, Password = input.GetProperty("password").GetString()! })).Json<AuthResult>().Success ||
                !(await client.Call(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 1 })).Json<ActionResult>().Success)
                throw new InvalidOperationException("fixture_restart_auth_failed");
            var reply = await GrowthFixture.State(client);
            if (kind == "refused")
            {
                if (!reply.Saved || reply.State is not { CanUpgrade: false, Level: 86 } || reply.State.Experience != expected ||
                    reply.State.Potential != (mode == "unknown" ? null : 37) || sourceCalls != 0)
                    throw new InvalidOperationException("fixture_refusal_restart_changed");
            }
            else if (kind == "prefix")
            {
                // Startup may finish only phases that precede any source dispatch.
                // Once dispatched, the actual durable source prefix must stay blocked.
                for (int n = 0; reply.State!.Phase is not ("Completed" or "Blocked" or "Ready" or "Idle"); n++)
                {
                    if (n > 40) throw new InvalidOperationException("fixture_prefix_restart_not_terminal");
                    await Task.Delay(50); reply = await GrowthFixture.State(client);
                }
                if (!reply.Saved || reply.State!.Level is not (86 or 87) || reply.State.Potential != (reply.State.Level == 87 ? 48 : 37) ||
                    reply.State.Experience != (reply.State.Level == 87 ? 0 : GrowthFixture.Cost))
                    throw new InvalidOperationException("fixture_prefix_restart_arithmetic");
                if (reply.State.Blocked && sourceCalls != 0) throw new InvalidOperationException("fixture_prefix_restart_blind_source_replay");
                if (reply.State.Phase == "Idle")
                {
                    var retry = (await client.Call(PlayerGrowthOp.Upgrade, GrowthFixture.Request(reply.State))).Json<PlayerGrowthReply>();
                    GrowthFixture.RequireCompleted(retry, 0, timer: false);
                    if (!retry.Accepted) throw new InvalidOperationException("fixture_uncommitted_growth_retry_failed");
                }
                if (reply.State.Blocked || reply.State.Phase == "Completed")
                {
                    string before = JsonSerializer.Serialize(server.Store.State, BusinessStore.Json);
                    await client.Call(PlayerGrowthOp.Upgrade, GrowthFixture.Request(reply.State));
                    clock.Advance(TimeSpan.FromSeconds(5)); await Task.Delay(120);
                    if (reply.State.Blocked && (sourceCalls != 0 || before != JsonSerializer.Serialize(server.Store.State, BusinessStore.Json)))
                        throw new InvalidOperationException("fixture_blocked_prefix_mutated");
                }
            }
            else
            {
                GrowthFixture.RequireCompleted(reply, expected, reads: reads);
                if (sourceCalls != 0) throw new InvalidOperationException("fixture_completed_restart_replayed_source");
                if (kind == "rewarded")
                {
                    if (mode == "warrant") GrowthWarrantEvidence.RequireTerminal(server.Store.State);
                    var life = server.Store.State.WantedLifecycles[1];
                    if (life.Stage != "completed" || life.Tasks[1100] != 0 || life.Reputation != 17 ||
                        server.Store.State.WantedCombat!.Entities.Values.Any(e => e.Status != "dead" || e.Death?.State != "completed"))
                        throw new InvalidOperationException("fixture_reward_restart_changed");
                }
            }
        }
        Console.WriteLine("FRESH_PROCESS_GROWTH_VERIFIED");
    }
}
