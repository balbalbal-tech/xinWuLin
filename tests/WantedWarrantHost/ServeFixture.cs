using System.Runtime.InteropServices;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;

internal static class WarrantServeFixture
{
    internal static async Task Run(string[] args)
    {
        if (args.Length != 4) throw new ArgumentException("--serve repository-root maps-pak mode new-private-config-path");
        string root = Path.GetFullPath(args[0]), maps = Path.GetFullPath(args[1]), mode = args[2], configPath = Path.GetFullPath(args[3]);
        string parent = Path.GetDirectoryName(configPath)!;
        if (mode is not ("vip" or "nonvip" or "expired" or "unknown") || File.Exists(configPath) || !Directory.Exists(parent))
            throw new InvalidOperationException("fixture_new_private_config_required");
        if (!OperatingSystem.IsWindows() && (File.GetUnixFileMode(parent) & (UnixFileMode.GroupRead | UnixFileMode.GroupWrite | UnixFileMode.GroupExecute | UnixFileMode.OtherRead | UnixFileMode.OtherWrite | UnixFileMode.OtherExecute)) != 0)
            throw new InvalidOperationException("fixture_private_parent_required");
        string path = Path.Combine(parent, "fixture-save"); var fixture = new WarrantFixture(root, maps, path); var clock = new WarrantClock(realtime: true);
        bool written = false, completed = false, durableArrivalBeforeFight = false; BusinessServer? server = null; List<string> effects = [];
        using var stop = new CancellationTokenSource();
        using var terminate = !OperatingSystem.IsWindows() ? PosixSignalRegistration.Create(PosixSignal.SIGTERM, e => { e.Cancel = true; stop.Cancel(); }) : null;
        using var interrupt = !OperatingSystem.IsWindows() ? PosixSignalRegistration.Create(PosixSignal.SIGINT, e => { e.Cancel = true; stop.Cancel(); }) : null;
        try
        {
            await fixture.Seed(mode); server = fixture.Server(clock); WarrantFixture.SourceDraws(server);
            server.WantedWarrant!.ObserveHostForTest = call =>
            {
                if (call.Name is "NewWorld" or "SetFightState") effects.Add(call.Name);
                if (call.Name != "SetFightState") return;
                var disk = JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(path, "business-world.json")), BusinessStore.Json)!;
                var selection = disk.WantedLifecycles[1].Selection!; var actor = disk.Gameplay.Actors[1];
                durableArrivalBeforeFight = actor.Map == selection.Map && actor.X == selection.RawWorldX + 3 && actor.Y == selection.RawWorldY + 3 &&
                    actor.Travel!.FightState == 0 && disk.WantedMapEntries.ContainsKey(1) && disk.WantedCombat!.Entities.Count == 0 &&
                    disk.WantedWarrants[1].Receipt is { NewWorldApplied: true, FightApplied: false };
            };
            await server.StartAsync(); var background = server.WaitForBackgroundExit();
            var options = new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write, Share = FileShare.None };
            if (!OperatingSystem.IsWindows()) options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
            await using (var config = new FileStream(configPath, options))
            {
                written = true;
                await JsonSerializer.SerializeAsync(config, new { host = "127.0.0.1", port = server.Port, username = fixture.First,
                    password = fixture.Password, characterId = 1, mode, clockPolicyId = WarrantFixture.ClockPolicy,
                    playerProfile = WarrantFixture.PlayerProfile, playerMaxHp = 1500, initialFightState = 0,
                    expectedExperienceBefore = 100, expectedExperienceAfter = 100 + 86 * 86 * 12,
                    expectedNextLevelExperience = 10000000 }, cancellationToken: stop.Token);
                await config.FlushAsync(stop.Token);
            }
            Console.WriteLine(JsonSerializer.Serialize(new { @event = "ready", port = server.Port, mode })); Console.Out.Flush();
            Task<string?> stdin = Task.Run(() => Console.In.ReadLine());
            while (!stop.IsCancellationRequested)
            {
                if (stdin.IsCompleted)
                {
                    string? command = await stdin; if (command is null or "stop") break;
                    stdin = Task.Run(() => Console.In.ReadLine());
                }
                if (background.IsCompleted) { await background; throw new InvalidOperationException("fixture_background_stopped"); }
                await Task.Delay(20, stop.Token);
            }
            await server.DisposeAsync(); server = null;
            using (var disk = new BusinessStore(path, WantedLifecycleWorlds.All)) WarrantFixture.RequireOutcome(disk.State, mode);
            if (mode == "vip" ? !durableArrivalBeforeFight || !effects.SequenceEqual(new[] { "NewWorld", "SetFightState" }) : effects.Count != 0)
                throw new InvalidOperationException("fixture_source_travel_proof_failed");
            await WarrantFreshProcess.Run(fixture, clock, mode);
            Console.WriteLine(JsonSerializer.Serialize(new { @event = "persisted-reload-verified", mode,
                sourceAccepted = true, actualSourceItemUse = true, actualSourceTravel = mode == "vip", actualSourceEffects = effects,
                durableArrivalBeforeFight, testHostArrivalUsed = false, actualTargetCreated = mode == "vip", actualDeath = mode == "vip",
                completedCompanionDeaths = mode == "vip" ? 3 : 0, sourceOfficerTurnIn = mode == "vip", actualFreshProcessAuthenticated = true,
                experienceBefore = 100, experienceAfter = mode == "vip" ? 100 + 86 * 86 * 12 : 100, actualLevel = 86,
                clockPolicyId = WarrantFixture.ClockPolicy, playerProfile = WarrantFixture.PlayerProfile, playerMaxHp = 1500 }));
            Console.Out.Flush(); completed = true;
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested) { }
        finally
        {
            try { if (server is not null) await server.DisposeAsync(); }
            finally
            {
                if (written && File.Exists(configPath)) File.Delete(configPath);
                if (Directory.Exists(path)) Directory.Delete(path, true);
            }
        }
        if (!completed) throw new InvalidOperationException("fixture_stopped_before_verified_outcome");
    }
}
