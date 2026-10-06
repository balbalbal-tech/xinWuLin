using System.Runtime.InteropServices;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;

internal static class GrowthServeFixture
{
    internal static async Task Run(string[] args)
    {
        if (args.Length != 4) throw new ArgumentException("--serve repository-root maps-pak growth-mode new-private-config");
        string configPath = Path.GetFullPath(args[3]), parent = Path.GetDirectoryName(configPath)!;
        if (File.Exists(configPath) || !Directory.Exists(parent)) throw new InvalidOperationException("fixture_new_private_config_required");
        if (!OperatingSystem.IsWindows() && (File.GetUnixFileMode(parent) & (UnixFileMode.GroupRead | UnixFileMode.GroupWrite | UnixFileMode.GroupExecute | UnixFileMode.OtherRead | UnixFileMode.OtherWrite | UnixFileMode.OtherExecute)) != 0)
            throw new InvalidOperationException("fixture_private_parent_required");
        string signal = Path.Combine(parent, "host.signal"), path = Path.Combine(parent, "fixture-save");
        var fixture = new GrowthFixture(Path.GetFullPath(args[0]), Path.GetFullPath(args[1]), path, args[2]);
        var clock = new CombatClock(realtime: true); BusinessServer? server = null;
        bool written = false, completed = false, arrived = false, deferredFailure = false, resumed = false;
        GrowthWarrantEvidence? warrant = null;
        using var stop = new CancellationTokenSource();
        using var terminate = !OperatingSystem.IsWindows() ? PosixSignalRegistration.Create(PosixSignal.SIGTERM, e => { e.Cancel = true; stop.Cancel(); }) : null;
        try
        {
            await fixture.Seed(clock); server = fixture.Server(clock); fixture.SourceDraws(server); await server.StartAsync();
            if (fixture.Mode == "warrant") { warrant = new(server, path); server.WantedWarrant!.ObserveHostForTest = warrant.Observe; }
            if (fixture.Mode.StartsWith("deferred-", StringComparison.Ordinal))
                server.PlayerGrowth!.BeforePhaseForTest = phase =>
                {
                    if (deferredFailure || phase != (fixture.Mode == "deferred-reserved" ? "Reserved" : "ArithmeticApplied")) return;
                    deferredFailure = true;
                    server.Store.BeforeReplace = () => throw new IOException("fixture_deferred_live_growth_failure");
                };
            var background = server.WaitForBackgroundExit();
            var options = new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write, Share = FileShare.None };
            if (!OperatingSystem.IsWindows()) options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
            await using (var config = new FileStream(configPath, options))
            {
                written = true;
                await JsonSerializer.SerializeAsync(config, new { host = "127.0.0.1", port = server.Port, username = fixture.First,
                    password = fixture.Password, characterId = 1, mode = fixture.Mode, hostSignalPath = signal,
                    initialExperience = fixture.Balance, eligible = fixture.Eligible,
                    expectedExperienceBefore = fixture.Remaining, expectedExperienceAfter = fixture.Remaining + GrowthFixture.Award87,
                    expectedNextLevelExperience = GrowthFixture.Next }, cancellationToken: stop.Token);
            }
            Console.WriteLine(JsonSerializer.Serialize(new { @event = "ready", port = server.Port, mode = fixture.Mode })); Console.Out.Flush();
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
                    string value = File.ReadAllText(signal);
                    if (value == "resume-growth\n" && deferredFailure && !resumed)
                    { File.Delete(signal); server.Store.BeforeReplace = null; server.PlayerGrowth!.BeforePhaseForTest = null; resumed = true; }
                    else if (value == "accepted\n" && !arrived && fixture.Mode != "warrant") { File.Delete(signal); CombatFixture.Arrive(server); arrived = true; }
                    else if (value.Length != 0) throw new InvalidOperationException("fixture_signal_wrong_phase");
                }
                if (background.IsCompleted) { await background; throw new InvalidOperationException("fixture_background_stopped"); }
                await Task.Delay(20, stop.Token);
            }
            if (fixture.Mode.StartsWith("deferred-", StringComparison.Ordinal) && (!deferredFailure || !resumed))
                throw new InvalidOperationException("fixture_deferred_live_growth_not_observed");
            await server.DisposeAsync(); server = null;
            if (fixture.Eligible && (fixture.Mode != "warrant" && !arrived || !fixture.Experience.LaterSourceLevelBranchObserved || fixture.Experience.LaterSourceActualLevel != 87 ||
                fixture.Experience.LaterSourceExperience != fixture.Remaining + GrowthFixture.Award87))
                throw new InvalidOperationException("fixture_actual_growth_source_workflow_incomplete");
            if (fixture.Mode == "warrant" && (arrived || warrant?.Verified != true)) throw new InvalidOperationException("fixture_growth_source_warrant_proof_failed");
            await GrowthFreshProcess.Run(fixture, clock, fixture.Eligible ? "rewarded" : "refused",
                fixture.Eligible ? fixture.Remaining + GrowthFixture.Award87 : fixture.Balance);
            Console.WriteLine(JsonSerializer.Serialize(new { @event = "persisted-reload-verified", mode = fixture.Mode,
                separateAuthenticatedOsReopen = true, actualLevel = fixture.Eligible ? 87 : 86, potential = fixture.Mode == "unknown" ? (long?)null : fixture.Eligible ? 48 : 37,
                actualSourceAccepted = fixture.Experience.LaterSourceLevelBranchObserved,
                testHostArrivalUsed = arrived, actualSourceWarrantTravel = warrant?.Verified ?? false,
                durableNewWorldBeforeFight = warrant?.DurableArrivalBeforeFight ?? false, sourceTravelEffects = warrant?.Effects.ToArray() ?? [], actualMainDeath = fixture.Experience.LaterSourceLevelBranchObserved,
                sourceReward = fixture.Eligible ? GrowthFixture.Award87 : 0, originalGsExecuted = false })); Console.Out.Flush(); completed = true;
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
