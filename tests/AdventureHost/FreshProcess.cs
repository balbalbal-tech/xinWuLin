using System.Diagnostics;
using System.Text.Json;
using Jianxia2.Shared;

internal sealed record AdventureVerificationInput(string Root, string Maps, string Save, AuthRequest Credentials,
    AdventureCreateRequest Intent, AdventureMovementState Expected, long Ticks);

internal static class AdventureFreshProcess
{
    internal static async Task<bool> Run(AdventureVerificationInput input)
    {
        // The only cross-process credential handoff is a private mode0600 file in
        // the already mode0700 temporary test directory. It is never published.
        string config = Path.Combine(Path.GetDirectoryName(input.Save)!, "private-verify-" + Guid.NewGuid().ToString("N") + ".json");
        var options = new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write, Share = FileShare.None };
        if (!OperatingSystem.IsWindows()) options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
        try
        {
            await using (var file = new FileStream(config, options)) await JsonSerializer.SerializeAsync(file, input);
            string executable = Environment.ProcessPath ?? throw new InvalidOperationException("adventure_test_process_path_missing");
            var start = new ProcessStartInfo(executable) { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true };
            if (Path.GetFileNameWithoutExtension(executable) == "dotnet") start.ArgumentList.Add(typeof(AdventureFreshProcess).Assembly.Location);
            start.ArgumentList.Add("--verify"); start.ArgumentList.Add(config);
            using var process = Process.Start(start) ?? throw new InvalidOperationException("adventure_test_verifier_start_failed");
            var output = process.StandardOutput.ReadToEndAsync(); var error = process.StandardError.ReadToEndAsync();
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(40));
            try { await process.WaitForExitAsync(timeout.Token); }
            catch { if (!process.HasExited) process.Kill(entireProcessTree: true); throw; }
            string result = await output; string errors = await error;
            if (process.ExitCode != 0)
            {
                string safeLabel = System.Text.RegularExpressions.Regex.Match(errors, @"adventure_verify_[a-z_]+").Value;
                throw new InvalidOperationException("adventure_test_separate_process_failed:" + safeLabel);
            }
            return result.Split('\n').Any(line => line.Trim() == "ADVENTURE_FRESH_PROCESS_VERIFIED");
        }
        finally { if (File.Exists(config)) File.Delete(config); }
    }
    internal static async Task Verify(string[] args)
    {
        if (args.Length != 1) throw new ArgumentException("private-verification-config");
        var input = JsonSerializer.Deserialize<AdventureVerificationInput>(File.ReadAllBytes(args[0]))!;
        await using var fixture = new AdventureFixture(input.Root, input.Maps, input.Save);
        fixture.Clock.Advance(TimeSpan.FromTicks(input.Ticks)); await fixture.Host.StartAsync();
        await using var client = await fixture.Login(input.Credentials);
        string before = fixture.StateJson(); byte[] disk = File.ReadAllBytes(fixture.StoreFile);
        var replay = await AdventureFixture.Create(client, input.Intent with { RequestId = Guid.NewGuid().ToString("N") });
        if (!replay.Accepted || !replay.Saved || !replay.WasReplay || replay.CharacterId != input.Expected.CharacterId || replay.Characters.Count != 1 ||
            before != fixture.StateJson() || !disk.SequenceEqual(File.ReadAllBytes(fixture.StoreFile))) throw new InvalidOperationException("adventure_verify_durable_creation_replay");
        var state = await AdventureFixture.Select(client, replay.CharacterId);
        if (!state.Saved || state.Moving || state.Session == input.Expected.Session || state.XQ16 != input.Expected.XQ16 ||
            state.YQ16 != input.Expected.YQ16 || state.PositionRevision != input.Expected.PositionRevision || state.LastSequence != 0)
            throw new InvalidOperationException("adventure_verify_position_and_session");
        var oldRequest = AdventureFixture.Move(input.Expected, AdventureFixture.Target("weapons"));
        var rejected = (await client.Call(AdventureMovementOp.Move, oldRequest)).Json<AdventureMovementReply>();
        if (rejected.Accepted || rejected.Code != "movement_context_mismatch") throw new InvalidOperationException("adventure_verify_old_session_fence");
        fixture.Clock.Advance(TimeSpan.FromSeconds(30)); await Task.Delay(150);
        var later = await AdventureFixture.State(client);
        if (later.Moving || later.XQ16 != state.XQ16 || later.YQ16 != state.YQ16 || later.PositionRevision != state.PositionRevision ||
            before != fixture.StateJson() || fixture.Host.Store.State.AdventurePlayers.Count != 1 || fixture.Host.Store.State.AdventureCreations.Count != 1)
            throw new InvalidOperationException("adventure_verify_no_latent_route_or_duplicate_actor");
        Console.WriteLine("ADVENTURE_FRESH_PROCESS_VERIFIED");
    }
}
