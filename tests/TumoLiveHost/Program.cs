using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTest;

return await TumoLiveHost.Run(args);

// Test launcher only. Every account, actor and gameplay change must arrive from
// the normal Client HUD through the production Host's own TCP request handlers.
internal static class TumoLiveHost
{
    private const string Schema = "tumo-live-host-v1";
    private static readonly JsonSerializerOptions ReportJson = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    internal static async Task<int> Run(string[] args)
    {
        string? ownedOutput = null;
        string phase = "arguments";
        try
        {
            var input = Inputs.Parse(args);
            phase = "claim-output";
            Directory.CreateDirectory(input.Output);
            using var lease = new FileStream(Path.Combine(input.Output, "launcher.lock"), FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None);
            ownedOutput = input.Output;
            string save = Path.Combine(input.Output, "private-save");
            string disk = Path.Combine(save, "business-world.json");
            var options = new BusinessServerOptions(
                Path.Combine(input.Root, "server-business", "ModernLua", "data", "npc-learning"),
                save, input.Maps, 0,
                AdventureNavigationPath: Resource(input.Root, "Adventure", "quanzhou-navigation.json.gz"),
                CombatTestEnabled: true,
                CombatTestMapRoot: Resource(input.Root, "CombatTestMap"),
                CombatTestItemRoot: Resource(input.Root, "CombatTestItems"));
            // Load the exact default type used by InitializeCombatTest. No custom
            // rules path, clock, seed, profile injection or RPC client exists here.
            var rules = CombatTestCombatRules.Load(null);
            var skill = CombatTestCatalog.Definitions.Single(s => s.SkillId == 2359);
            var policy = new PolicyReport(rules.PolicyId, rules.HitPercent, rules.CooldownMs,
                rules.SourceRangeScale, .5, 12, skill.UseRange,
                Math.Clamp(skill.UseRange * rules.SourceRangeScale, .5, 12),
                rules.ManaCost, rules.StaminaCost, rules.MonsterRetaliates);
            phase = "live-construct";
            await using (var host = new BusinessServer(options))
            {
                phase = "live-start";
                await host.StartAsync();
                if (host.Port is < 1 or > 65535) throw new InvalidOperationException("bound_port_required");
                WriteReport(input.Output, "ready.json", new ReadyReport(Schema, "ready", host.Port, "system", true, policy));
                phase = "await-stop";
                // Parent owns the 480-second guard. Only the fixture writes this
                // after observing the normal Client's successful logout.
                while (!File.Exists(Path.Combine(input.Output, "stop.request"))) await Task.Delay(100);
                phase = "live-dispose";
            }
            // Live Host is fully disposed: no timer, listener or writer owns the
            // private save. Cold construction validates the complete real ledger.
            phase = "read-final-save";
            byte[] before = ReadSave(disk);
            CountsReport counts;
            phase = "cold-construct";
            await using (var cold = new BusinessServer(options))
            {
                // Deliberately do not StartAsync: no listener or lifecycle tick.
                if (!before.SequenceEqual(ReadSave(disk))) throw new InvalidDataException("cold_constructor_changed_save");
                phase = "count-validated-save";
                counts = Count(cold.Store.State);
                phase = "cold-dispose";
            }
            phase = "compare-cold-save";
            byte[] after = ReadSave(disk);
            if (!before.SequenceEqual(after)) throw new InvalidDataException("cold_disposal_changed_save");
            phase = "completed-report";
            WriteReport(input.Output, "completed.json", new CompletedReport(Schema,
                "host-stopped-and-cold-validated", true, true, true, true, before.Length, counts, policy));
            Console.WriteLine("TUMO_LIVE_HOST_COMPLETED");
            return 0;
        }
        catch (Exception error)
        {
            // Never publish exception messages, account data, tokens, absolute
            // private paths, raw save bytes or arbitrary object serialization.
            if (ownedOutput is not null)
            {
                try { WriteReport(ownedOutput, "failed.json", new FailedReport(Schema, "failed", phase, FailureKind(error))); }
                catch { /* Exit status and fixed stderr remain authoritative. */ }
            }
            Console.Error.WriteLine("TUMO_LIVE_HOST_FAILED");
            return 1;
        }
    }

    private static string Resource(string root, string domain, string? file = null)
    {
        string directory = Path.Combine(root, "server-business", "Online", domain, "Resources");
        return file is null ? directory : Path.Combine(directory, file);
    }
    private static byte[] ReadSave(string file)
    {
        var info = new FileInfo(file);
        if (!info.Exists || info.Length is < 1 or > 8 * 1024 * 1024) throw new InvalidDataException("private_save_size");
        return File.ReadAllBytes(file);
    }
    private static CountsReport Count(OnlineState state)
    {
        var world = state.CombatTestWorld ?? throw new InvalidDataException("combat_test_world_required");
        var players = world.Players.Values.ToArray();
        var combats = players.Where(p => p.Combat is not null).Select(p => p.Combat!).ToArray();
        return new CountsReport(state.Accounts.Count, state.Characters.Count, state.AdventurePlayers.Count,
            players.Length, combats.Length, players.Sum(p => p.Receipts.Count),
            combats.Sum(c => c.Resolutions.Count),
            combats.Sum(c => c.Resolutions.Count(r => r.Intent.Action == "cast-skill" && r.Intent.SkillId == 2359)),
            combats.Sum(c => c.Events.Count),
            combats.Sum(c => c.Events.Count(e => e.SkillId == 2359 && e.Kind == "Damage")),
            combats.Sum(c => c.Events.Count(e => e.SkillId == 2359 && e.Kind == "Miss")),
            combats.Sum(c => c.Events.Count(e => e.SkillId == 2359 && e.Kind == "Completed")),
            combats.Sum(c => c.Respawns?.Count ?? 0));
    }
    private static string FailureKind(Exception error) => error switch
    {
        ArgumentException => "arguments",
        InvalidDataException => "invalid-data",
        UnauthorizedAccessException => "access",
        IOException => "io",
        AggregateException => "aggregate",
        InvalidOperationException => "invalid-operation",
        _ => "other"
    };
    private static void WriteReport<T>(string output, string name, T value)
    {
        byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(value, ReportJson);
        if (bytes.Length > 4096) throw new InvalidDataException("report_size");
        string temporary = Path.Combine(output, name + ".tmp");
        using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        { stream.Write(bytes); stream.Flush(true); }
        File.Move(temporary, Path.Combine(output, name), false);
    }

    private sealed record Inputs(string Root, string Maps, string Output)
    {
        internal static Inputs Parse(string[] args)
        {
            if (args.Length != 6 || args[0] != "--source-root" || args[2] != "--maps" || args[4] != "--output")
                throw new ArgumentException("expected_source_root_maps_fresh_output");
            string root = Absolute(args[1]), maps = Absolute(args[3]), output = Absolute(args[5]);
            if (!Directory.Exists(root) || !File.Exists(maps) ||
                !File.Exists(Path.Combine(root, "server-business", "Online", "Jianxia2.BusinessHost.csproj")) ||
                !Directory.Exists(Path.Combine(root, "server-business", "ModernLua", "data", "npc-learning")) ||
                !File.Exists(Resource(root, "Adventure", "quanzhou-navigation.json.gz")) ||
                !Directory.Exists(Resource(root, "CombatTestMap")) || !Directory.Exists(Resource(root, "CombatTestItems")))
                throw new ArgumentException("source_resources_and_maps_required");
            if (Directory.Exists(output) || File.Exists(output) || !Directory.Exists(Path.GetDirectoryName(output)))
                throw new ArgumentException("fresh_output_with_existing_parent_required");
            return new(root, maps, output);
        }
        private static string Absolute(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || !Path.IsPathFullyQualified(value) || value.IndexOf('\0') >= 0)
                throw new ArgumentException("absolute_path_required");
            string normalized = Path.TrimEndingDirectorySeparator(Path.GetFullPath(value));
            if (!string.Equals(normalized, Path.TrimEndingDirectorySeparator(value), StringComparison.Ordinal))
                throw new ArgumentException("canonical_path_required");
            return normalized;
        }
    }

    private sealed record PolicyReport(string PolicyId, int HitPercent, int CooldownMs,
        double SourceRangeScale, double MinimumRange, double MaximumRange, int Gs2359SourceRange,
        double Gs2359EffectiveRange, int ManaCost, int StaminaCost, bool MonsterRetaliates);
    private sealed record CountsReport(int Accounts, int Characters, int AdventurePlayers,
        int CombatTestPlayers, int CombatProfiles, int Receipts, int Resolutions, int Gs2359CastResolutions,
        int RetainedEvents, int Gs2359RetainedDamage, int Gs2359RetainedMiss, int Gs2359RetainedCompleted, int RespawnRows);
    private sealed record ReadyReport(string Schema, string Status, int Port, string Clock, bool TestMode, PolicyReport Policy);
    private sealed record CompletedReport(string Schema, string Status, bool StopObserved,
        bool LiveDisposed, bool ColdConstructorValidated, bool ColdBytesUnchanged,
        int SaveBytes, CountsReport Counts, PolicyReport Policy);
    private sealed record FailedReport(string Schema, string Status, string Phase, string ErrorKind);
}
