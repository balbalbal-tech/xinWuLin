using System.Diagnostics;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

internal static class RecoveryFreshProcess
{
    internal static async Task Run(RecoveryFixture fixture, TimeProvider clock)
    {
        string config = Path.Combine(Path.GetDirectoryName(fixture.SavePath)!, "verify-" + Guid.NewGuid().ToString("N") + ".json");
        var options = new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write, Share = FileShare.None };
        if (!OperatingSystem.IsWindows()) options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
        try
        {
            await using (var file = new FileStream(config, options))
                await JsonSerializer.SerializeAsync(file, new { root = fixture.Root, maps = fixture.Maps, save = fixture.SavePath,
                    username = fixture.First, password = fixture.Password, mode = fixture.Mode, clockAtUtc = clock.GetUtcNow() });
            var start = new ProcessStartInfo(Environment.ProcessPath ?? throw new InvalidOperationException("fixture_process_path_missing"))
            { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true };
            start.ArgumentList.Add(typeof(RecoveryFixture).Assembly.Location); start.ArgumentList.Add("--verify"); start.ArgumentList.Add(config);
            using var process = Process.Start(start) ?? throw new InvalidOperationException("fixture_verifier_start_failed");
            var output = process.StandardOutput.ReadToEndAsync(); var errors = process.StandardError.ReadToEndAsync();
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(40));
            try { await process.WaitForExitAsync(timeout.Token); }
            catch { if (!process.HasExited) process.Kill(entireProcessTree: true); throw; }
            string result = await output; await errors;
            if (process.ExitCode != 0 || !result.Split('\n').Any(line => line.Trim() == "FRESH_PROCESS_RECOVERY_VERIFIED"))
                throw new InvalidOperationException("fixture_fresh_process_verification_failed");
        }
        finally { if (File.Exists(config)) File.Delete(config); }
    }

    internal static async Task Verify(string[] args)
    {
        if (args.Length != 1) throw new ArgumentException("private-verification-config");
        using var json = JsonDocument.Parse(File.ReadAllBytes(args[0])); var input = json.RootElement;
        string root = input.GetProperty("root").GetString()!, maps = input.GetProperty("maps").GetString()!, save = input.GetProperty("save").GetString()!, mode = input.GetProperty("mode").GetString()!;
        using (var store = new BusinessStore(save, WantedLifecycleWorlds.All)) RecoveryFixture.RequireTerminal(store.State, mode);
        var fixture = new RecoveryFixture(root, maps, save, mode); var clock = new WarrantClock();
        clock.Advance(input.GetProperty("clockAtUtc").GetDateTimeOffset() - WarrantClock.Epoch);
        int sourceCalls = 0;
        await using (var server = fixture.Server(clock))
        {
            server.WantedLifecycle!.RandomForTest = (_, _) => throw new InvalidOperationException("fixture_restart_must_not_redraw");
            server.WantedWarrant!.ObserveHostForTest = _ => sourceCalls++;
            server.WantedLifecycle.ObserveHostForTest = _ => sourceCalls++;
            await server.StartAsync(); await using var client = await TcpFixture.Connect(server.Port);
            if (!(await client.Call(Op.AuthLogin, new AuthRequest { Username = input.GetProperty("username").GetString()!, Password = input.GetProperty("password").GetString()! })).Json<AuthResult>().Success ||
                !(await client.Call(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 1 })).Json<ActionResult>().Success)
                throw new InvalidOperationException("fixture_restart_auth_failed");
            var recovery = (await client.Call(WantedRecoveryOp.StateRequest, new WantedRecoveryStateRequest())).Json<WantedRecoveryReply>();
            RecoveryFixture.RequireTerminal(server.Store.State, mode);
            if (!recovery.Saved || sourceCalls != 0 || recovery.State is not { Phase: "Completed", CanRecover: false } ||
                recovery.Actor is not { GsMap: 100, X: 1607, Y: 2970, FightState: 0 } || recovery.Combat?.Player is not { Hp: 1500, MaxHp: 1500 })
                throw new InvalidOperationException("fixture_restart_source_or_save_failed");

        }
        Console.WriteLine("FRESH_PROCESS_RECOVERY_VERIFIED");
    }
}
