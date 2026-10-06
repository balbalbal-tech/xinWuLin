using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

// QA-only process. The production host exposes neither fixture credentials nor a
// clock/map setter. The private file signal advances this test's clock only after
// the real TCP client has actually accepted the source quest.
internal static class LifecycleServeFixture
{
    internal static async Task Run(string[] args)
    {
        if (args.Length != 5) throw new ArgumentException("--serve npc-data maps-pak lifecycle-data cancel|expiry new-private-config-path");
        string data = Path.GetFullPath(args[0]), maps = Path.GetFullPath(args[1]), root = Path.GetFullPath(args[2]);
        string mode = args[3], configPath = Path.GetFullPath(args[4]);
        if (mode is not ("cancel" or "expiry")) throw new ArgumentException("fixture_mode_invalid");
        string parent = Path.GetDirectoryName(configPath)!;
        if (File.Exists(configPath) || !Directory.Exists(parent)) throw new InvalidOperationException("new_private_config_path_with_existing_parent_required");
        if (!OperatingSystem.IsWindows() && (File.GetUnixFileMode(parent) & (UnixFileMode.GroupRead | UnixFileMode.GroupWrite | UnixFileMode.GroupExecute | UnixFileMode.OtherRead | UnixFileMode.OtherWrite | UnixFileMode.OtherExecute)) != 0)
            throw new InvalidOperationException("private_config_parent_required");
        string path = Path.Combine(parent, "fixture-save"), signalPath = Path.Combine(parent, "accepted.signal");
        if (Directory.Exists(path) || File.Exists(signalPath)) throw new InvalidOperationException("fresh_fixture_directory_required");
        string first = "qa" + Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant();
        string second = "qb" + Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant();
        string password = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
        bool configCreated = false, completed = false;
        BusinessServer? server = null;
        var clock = new ManualClock();
        using var stop = new CancellationTokenSource();
        using var termination = !OperatingSystem.IsWindows()
            ? PosixSignalRegistration.Create(PosixSignal.SIGTERM, context => { context.Cancel = true; stop.Cancel(); }) : null;
        using var interrupt = !OperatingSystem.IsWindows()
            ? PosixSignalRegistration.Create(PosixSignal.SIGINT, context => { context.Cancel = true; stop.Cancel(); }) : null;
        try
        {
            Directory.CreateDirectory(path);
            if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            await using (var registration = new BusinessServer(new(data, path, maps, 0)))
            {
                await registration.StartAsync(); await using var client = await TcpFixture.Connect(registration.Port);
                foreach (string account in new[] { first, second })
                {
                    var response = (await client.Call(Op.AuthRegister, new AuthRequest { Username = account, Password = password })).Json<AuthResult>();
                    if (!response.Success || response.Characters.Count != 0) throw new InvalidOperationException("fixture_registration_failed");
                }
            }
            using (var store = new BusinessStore(path))
            {
                store.Import(FixtureData.Characters(first, second)); store.ImportWantedLifecycle(FixtureData.Profiles(), root);
                if (store.State.WantedLifecycles.Values.Any(p => p.Selection is not null || p.Timer500 is not null || p.Region600 is not null))
                    throw new InvalidOperationException("fixture_must_not_import_assignment");
            }
            stop.Token.ThrowIfCancellationRequested();
            server = new(new(data, path, maps, 0, WantedLifecycleRoot: root), clock);
            server.WantedLifecycle!.RandomForTest = (minimum, _) => minimum;
            await server.StartAsync();
            Task background = server.WaitForBackgroundExit();
            var options = new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write, Share = FileShare.None };
            if (!OperatingSystem.IsWindows()) options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
            await using (var config = new FileStream(configPath, options))
            {
                configCreated = true;
                await JsonSerializer.SerializeAsync(config, new { host = "127.0.0.1", port = server.Port, username = first, password,
                    characterId = 1, mode, hostSignalPath = mode == "expiry" ? signalPath : "" }, cancellationToken: stop.Token);
                await config.FlushAsync(stop.Token);
            }
            Console.WriteLine(JsonSerializer.Serialize(new { @event = "ready", port = server.Port, mode })); Console.Out.Flush();
            Task<string?> stdin = Task.Run(() => Console.In.ReadLine());
            bool advanced = false;
            while (!stop.IsCancellationRequested)
            {
                if (stdin.IsCompleted)
                {
                    string? command = await stdin;
                    if (command is null || command == "stop") break;
                    stdin = Task.Run(() => Console.In.ReadLine());
                }
                if (mode == "expiry" && !advanced && File.Exists(signalPath))
                {
                    if (new FileInfo(signalPath).Length > 32 || File.ReadAllText(signalPath) != "accepted\n")
                        throw new InvalidOperationException("fixture_clock_signal_invalid");
                    var accepted = server.WantedLifecycle.State(1).State;
                    if (accepted is not { Stage: "waiting-arrival", Selection: not null, Timer500.State: "running", Region600.State: "registered" } ||
                        accepted.Tasks[1100] != 1 || accepted.InventoryItems.Count(item => item is { Genre: 2, Detail: 0, Particular: 338, Quantity: 1 }) != 1)
                        throw new InvalidOperationException("fixture_clock_before_actual_acceptance");
                    File.Delete(signalPath); clock.Advance(TimeSpan.FromSeconds(1801)); advanced = true;
                }
                if (background.IsCompleted) { await background; throw new InvalidOperationException("fixture_background_stopped"); }
                await Task.Delay(20, stop.Token);
            }
            // Dispose the actual host before acquiring a fresh persisted-store owner.
            await server.DisposeAsync(); server = null;
            using (var persisted = new BusinessStore(path, WantedLifecycleWorlds.All))
            {
                var profile = persisted.State.WantedLifecycles[1];
                if (profile.Stage != (mode == "expiry" ? "expired" : "cancelled") || !profile.ScriptSucceeded || profile.PendingEntry != "" ||
                    profile.Tasks[1100] != 0 || profile.Tasks[1107] != 0 || profile.Reputation != 5 || profile.Inventory.Items.Count != 0 ||
                    profile.Timer500?.State is not ("fired" or "cancelled") || profile.Region600?.State != "cancelled" ||
                    persisted.State.Gameplay.Actors[1].Economy!.Cash != 1234567 || persisted.State.WantedMapEntries.Count != 0 ||
                    (mode == "expiry" && !advanced)) throw new InvalidOperationException("fixture_terminal_disk_reload_failed");
                Console.WriteLine(JsonSerializer.Serialize(new { @event = "persisted-reload-verified", mode, profile.Stage, profile.Revision,
                    noTargetNpcCreated = true, noCombatOrKill = true })); Console.Out.Flush(); completed = true;
            }
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested) { }
        finally
        {
            try { if (server is not null) await server.DisposeAsync(); }
            finally
            {
                if (configCreated && File.Exists(configPath)) File.Delete(configPath);
                if (File.Exists(signalPath)) File.Delete(signalPath);
                if (Directory.Exists(path)) Directory.Delete(path, true);
                password = "";
            }
        }
        if (!completed) throw new InvalidOperationException("fixture_stopped_before_verified_terminal_state");
    }
}
