using System.Runtime.InteropServices;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;

internal static class RecoveryServeFixture
{
    internal static async Task Run(string[] args)
    {
        if (args.Length != 4) throw new ArgumentException("--serve repository-root maps-pak mode new-private-config-path");
        string root = Path.GetFullPath(args[0]), maps = Path.GetFullPath(args[1]), mode = args[2], configPath = Path.GetFullPath(args[3]);
        string parent = Path.GetDirectoryName(configPath)!;
        if (mode != "downed" || File.Exists(configPath) || !Directory.Exists(parent))
            throw new InvalidOperationException("fixture_new_private_config_required");
        if (!OperatingSystem.IsWindows() && (File.GetUnixFileMode(parent) & (UnixFileMode.GroupRead | UnixFileMode.GroupWrite | UnixFileMode.GroupExecute | UnixFileMode.OtherRead | UnixFileMode.OtherWrite | UnixFileMode.OtherExecute)) != 0)
            throw new InvalidOperationException("fixture_private_parent_required");
        string path = Path.Combine(parent, "fixture-save"); var fixture = new RecoveryFixture(root, maps, path, mode); var clock = new WarrantClock(realtime: true);
        bool written = false, completed = false, durableArrivalBeforeFight = false; BusinessServer? server = null; List<string> effects = [];
        using var stop = new CancellationTokenSource();
        using var terminate = !OperatingSystem.IsWindows() ? PosixSignalRegistration.Create(PosixSignal.SIGTERM, e => { e.Cancel = true; stop.Cancel(); }) : null;
        using var interrupt = !OperatingSystem.IsWindows() ? PosixSignalRegistration.Create(PosixSignal.SIGINT, e => { e.Cancel = true; stop.Cancel(); }) : null;
        try
        {
            await fixture.Seed(); server = fixture.Server(clock); RecoveryFixture.SourceDraws(server);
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
                    password = fixture.Password, characterId = 1, mode, initialHp = 1, maxHp = RecoveryFixture.MaxHp,
                    clockPolicyId = WarrantFixture.ClockPolicy }, cancellationToken: stop.Token);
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
            using (var disk = new BusinessStore(path, WantedLifecycleWorlds.All)) RecoveryFixture.RequireTerminal(disk.State, mode);
            if (!durableArrivalBeforeFight || !effects.SequenceEqual(new[] { "NewWorld", "SetFightState" }))
                throw new InvalidOperationException("fixture_source_travel_proof_failed");
            await RecoveryFreshProcess.Run(fixture, clock);
            Console.WriteLine(JsonSerializer.Serialize(new { @event = "persisted-reload-verified", mode,
                sourceAccepted = true, actualSourceItemUse = true, actualSourceTravel = true, actualSourceEffects = effects,
                durableArrivalBeforeFight, testHostArrivalUsed = false, actualTargetCreated = true, actualNpcDowned = true,
                sourceCancellation = true, actualReturnMembership = true, fullHp = RecoveryFixture.MaxHp,
                actualFreshProcessAuthenticated = true, clockPolicyId = WarrantFixture.ClockPolicy }));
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
