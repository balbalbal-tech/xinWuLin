using System.Runtime.InteropServices;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;

internal static class ExperienceServeFixture
{
    internal static async Task Run(string[] args)
    {
        if (args.Length != 4) throw new ArgumentException("--serve repository-root maps-pak experience-case new-private-config-path");
        string root = Path.GetFullPath(args[0]), maps = Path.GetFullPath(args[1]), configPath = Path.GetFullPath(args[3]);
        var scenario = ExperienceCase.Find(args[2]);
        string parent = Path.GetDirectoryName(configPath)!;
        if (File.Exists(configPath) || !Directory.Exists(parent)) throw new InvalidOperationException("fixture_new_private_config_required");
        if (!OperatingSystem.IsWindows() && (File.GetUnixFileMode(parent) & (UnixFileMode.GroupRead | UnixFileMode.GroupWrite | UnixFileMode.GroupExecute | UnixFileMode.OtherRead | UnixFileMode.OtherWrite | UnixFileMode.OtherExecute)) != 0)
            throw new InvalidOperationException("fixture_private_parent_required");
        string signal = Path.Combine(parent, "host.signal"), path = Path.Combine(parent, "fixture-save");
        if (File.Exists(signal)) throw new InvalidOperationException("fixture_fresh_signal_required");
        var fixture = new ExperienceFixture(root, maps, path, scenario); var clock = new CombatClock(realtime: true);
        bool written = false, completed = false, arrived = false; BusinessServer? server = null;
        using var stop = new CancellationTokenSource();
        using var terminate = !OperatingSystem.IsWindows() ? PosixSignalRegistration.Create(PosixSignal.SIGTERM, e => { e.Cancel = true; stop.Cancel(); }) : null;
        using var interrupt = !OperatingSystem.IsWindows() ? PosixSignalRegistration.Create(PosixSignal.SIGINT, e => { e.Cancel = true; stop.Cancel(); }) : null;
        try
        {
            await fixture.Seed(); server = fixture.Server(clock); fixture.SourceDraws(server); await server.StartAsync();
            var background = server.WaitForBackgroundExit();
            var options = new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write, Share = FileShare.None };
            if (!OperatingSystem.IsWindows()) options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
            await using (var config = new FileStream(configPath, options))
            {
                written = true;
                await JsonSerializer.SerializeAsync(config, new { host = "127.0.0.1", port = server.Port, username = fixture.First,
                    password = fixture.Password, characterId = 1, mode = scenario.Mode, hostSignalPath = signal,
                    expectedExperienceBefore = scenario.Before, expectedExperienceAfter = scenario.After,
                    expectedNextLevelExperience = fixture.Threshold }, cancellationToken: stop.Token);
                await config.FlushAsync(stop.Token);
            }
            Console.WriteLine(JsonSerializer.Serialize(new { @event = "ready", port = server.Port, mode = scenario.Mode })); Console.Out.Flush();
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
                    if (text == "accepted\n" && !arrived) { File.Delete(signal); CombatFixture.Arrive(server); arrived = true; }
                    else if (text.Length != 0) throw new InvalidOperationException("fixture_signal_wrong_phase");
                }
                if (background.IsCompleted) { await background; throw new InvalidOperationException("fixture_background_stopped"); }
                await Task.Delay(20, stop.Token);
            }
            await server.DisposeAsync(); server = null;
            if (!arrived || !fixture.LaterSourceLevelBranchObserved || fixture.LaterSourceActualLevel != 86 || fixture.LaterSourceExperience != scenario.After)
                throw new InvalidOperationException("fixture_actual_source_workflow_incomplete");
            using (var persisted = new BusinessStore(path, WantedLifecycleWorlds.All)) fixture.RequireTerminal(persisted.State);
            await using (var restarted = fixture.Server(clock))
            {
                restarted.WantedLifecycle!.RandomForTest = (_, _) => throw new InvalidOperationException("fixture_restart_must_not_redraw");
                await restarted.StartAsync(); await using var client = await fixture.Login(restarted); fixture.RequireTerminal(restarted.Store.State);
            }
            Console.WriteLine(JsonSerializer.Serialize(new { @event = "persisted-reload-verified", mode = scenario.Mode,
                sourceAccepted = true, actualTargetCreated = true, actualDeath = true, completedCompanionDeaths = 3,
                sourceOfficerTurnIn = true, restartedAuth = true, experienceBefore = scenario.Before, experienceAfter = scenario.After,
                requestedDelta = ExperienceCase.Award, appliedDelta = scenario.After - scenario.Before,
                nextLevelExperience = fixture.Threshold, actualLevel = 86, laterSourceLevelBranchObserved = true,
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
