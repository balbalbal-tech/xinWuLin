using System.Runtime.InteropServices;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;

internal static class CombatServeFixture
{
    internal static async Task Run(string[] args)
    {
        if (args.Length != 4) throw new ArgumentException("--serve repository-root maps-pak defeat|surrender|expiry new-private-config-path");
        string root = Path.GetFullPath(args[0]), maps = Path.GetFullPath(args[1]), mode = args[2], configPath = Path.GetFullPath(args[3]);
        if (mode is not ("defeat" or "surrender" or "expiry")) throw new ArgumentException("fixture_mode_invalid");
        string parent = Path.GetDirectoryName(configPath)!;
        if (File.Exists(configPath) || !Directory.Exists(parent)) throw new InvalidOperationException("fixture_new_private_config_required");
        if (!OperatingSystem.IsWindows() && (File.GetUnixFileMode(parent) & (UnixFileMode.GroupRead | UnixFileMode.GroupWrite | UnixFileMode.GroupExecute | UnixFileMode.OtherRead | UnixFileMode.OtherWrite | UnixFileMode.OtherExecute)) != 0)
            throw new InvalidOperationException("fixture_private_parent_required");
        string signal = Path.Combine(parent, "host.signal"), path = Path.Combine(parent, "fixture-save");
        if (File.Exists(signal)) throw new InvalidOperationException("fixture_fresh_signal_required");
        var fixture = new CombatFixture(root, maps, path); var clock = new CombatClock(realtime: true);
        bool written = false, completed = false, arrived = false, advanced = false;
        BusinessServer? server = null;
        using var stop = new CancellationTokenSource();
        using var terminate = !OperatingSystem.IsWindows() ? PosixSignalRegistration.Create(PosixSignal.SIGTERM, e => { e.Cancel = true; stop.Cancel(); }) : null;
        using var interrupt = !OperatingSystem.IsWindows() ? PosixSignalRegistration.Create(PosixSignal.SIGINT, e => { e.Cancel = true; stop.Cancel(); }) : null;
        try
        {
            await fixture.Seed(); server = fixture.Server(clock); CombatFixture.SourceDraws(server, mode); await server.StartAsync();
            var background = server.WaitForBackgroundExit();
            var options = new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write, Share = FileShare.None };
            if (!OperatingSystem.IsWindows()) options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
            await using (var config = new FileStream(configPath, options))
            {
                written = true;
                await JsonSerializer.SerializeAsync(config, new { host = "127.0.0.1", port = server.Port, username = fixture.First,
                    password = fixture.Password, characterId = 1, acceptLifecycle = true, mode, hostSignalPath = signal }, cancellationToken: stop.Token);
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
                if (File.Exists(signal))
                {
                    if (new FileInfo(signal).Length > 32) throw new InvalidOperationException("fixture_signal_invalid");
                    string text = File.ReadAllText(signal);
                    if (text == "accepted\n" && !arrived)
                    { File.Delete(signal); CombatFixture.Arrive(server); arrived = true; }
                    else if (text == "expire\n" && arrived && !advanced && mode == "expiry")
                    {
                        var p = server.Store.State.WantedLifecycles[1];
                        if (p.Tasks[1100] != 1 || p.Stage != "world-active" || p.Timer500?.State != "running" ||
                            !server.Store.State.WantedCombat!.Entities.Values.Any(e => e.OwnerCharacterId == 1 && e.Kind == "main" && e.Status == "fighting"))
                            throw new InvalidOperationException("fixture_expiry_before_actual_fight");
                        File.Delete(signal); clock.Advance(TimeSpan.FromSeconds(1801)); advanced = true;
                    }
                    else if (text.Length != 0) throw new InvalidOperationException("fixture_signal_wrong_phase");
                }
                if (background.IsCompleted) { await background; throw new InvalidOperationException("fixture_background_stopped"); }
                await Task.Delay(20, stop.Token);
            }
            await server.DisposeAsync(); server = null;
            if (!arrived || (mode == "expiry" && !advanced)) throw new InvalidOperationException("fixture_host_signals_incomplete");
            using (var persisted = new BusinessStore(path, WantedLifecycleWorlds.All)) CombatFixture.RequireTerminal(persisted.State, mode);
            // A new production host also revalidates the saved profiles and source receipts.
            await using (var restarted = fixture.Server(clock))
            {
                await restarted.StartAsync(); await using var client = await fixture.Login(restarted);
                CombatFixture.RequireTerminal(restarted.Store.State, mode);
            }
            Console.WriteLine(JsonSerializer.Serialize(new { @event = "persisted-reload-verified", mode, sourceAccepted = true,
                actualTargetCreated = true, terminalStage = mode == "expiry" ? "expired" : "completed", actualDeath = mode == "defeat",
                completedCompanionDeaths = mode == "defeat" ? 3 : 0, sourceOfficerTurnIn = mode != "expiry", restartedAuth = true,
                playerProfile = "new-wanted-acceptance-player-1500-v1", playerMaxHp = 1500 })); Console.Out.Flush(); completed = true;
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested) { }
        finally
        {
            try { if (server is not null) await server.DisposeAsync(); }
            finally
            {
                if (written && File.Exists(configPath)) File.Delete(configPath);
                if (File.Exists(signal)) File.Delete(signal);
                if (Directory.Exists(path)) Directory.Delete(path, true);
            }
        }
        if (!completed) throw new InvalidOperationException("fixture_stopped_before_verified_terminal_state");
    }
}
