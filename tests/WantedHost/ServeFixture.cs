using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.MonsterConfiguration;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

// Explicit QA-only process. The production host CLI never accepts deterministic
// random draws or creates fixture accounts/characters/assignments.
internal static class WantedServeFixture
{
    internal static async Task Run(string[] args)
    {
        if (args.Length != 5) throw new ArgumentException("--serve npc-data maps-pak original-wanted-source catalog-source new-private-config-path");
        string data = Path.GetFullPath(args[0]), maps = Path.GetFullPath(args[1]);
        string source = Path.GetFullPath(args[2]), catalogRoot = Path.GetFullPath(args[3]);
        string configPath = Path.GetFullPath(args[4]);
        if (File.Exists(configPath) || !Directory.Exists(Path.GetDirectoryName(configPath)))
            throw new InvalidOperationException("new_private_config_path_with_existing_parent_required");
        string path = Path.Combine(Path.GetTempPath(), "wanted-godot-fixture-" + Guid.NewGuid().ToString("N"));
        string password = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
        bool configCreated = false;
        BusinessServer? server = null;
        using var stop = new CancellationTokenSource();
        using var termination = !OperatingSystem.IsWindows()
            ? PosixSignalRegistration.Create(PosixSignal.SIGTERM, context => { context.Cancel = true; stop.Cancel(); }) : null;
        using var interrupt = !OperatingSystem.IsWindows()
            ? PosixSignalRegistration.Create(PosixSignal.SIGINT, context => { context.Cancel = true; stop.Cancel(); }) : null;
        try
        {
            Directory.CreateDirectory(path);
            if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            // Register both accounts over the same real protocol used by the client.
            // Stop the server completely before either trusted import acquires its lease.
            await using (var registration = new BusinessServer(new(data, path, maps, 0)))
            {
                await registration.StartAsync();
                await using var first = await TcpFixture.Connect(registration.Port);
                await using var second = await TcpFixture.Connect(registration.Port);
                foreach (var account in new[] { (first, "wantedqa"), (second, "wantedqb") })
                {
                    var reply = (await account.Item1.Call(Op.AuthRegister, new AuthRequest { Username = account.Item2, Password = password })).Json<AuthResult>();
                    if (!reply.Success || reply.Characters.Count != 0) throw new InvalidOperationException("fixture_registration_failed");
                }
            }
            var catalog = WantedKillerCatalog.Load(catalogRoot);
            using (var store = new BusinessStore(path))
            {
                store.Import(new()
                {
                    Version = 1, ProvenanceKind = "new-test-fixture",
                    ProvenanceDescription = "NEW explicit Godot controller TCP fixture: existing map-100 business position, level 70; no original actor initial values inferred",
                    Characters = [Actor("wantedqa", "通缉验收甲"), Actor("wantedqb", "通缉验收乙")]
                });
                store.ImportWanted(new()
                {
                    Version = 1, ProvenanceKind = "new-test-fixture",
                    ProvenanceDescription = "NEW logical audited target context from verified catalog; not a spawned monster, combat actor, or original kill/reward authorization",
                    Assignments = [Assignment(1, catalog), Assignment(2, catalog)]
                }, catalog);
            }
            stop.Token.ThrowIfCancellationRequested();
            server = new(new(data, path, maps, 0, source, catalogRoot));
            server.Wanted!.RandomForTest = (_, _) => 91;
            await server.StartAsync();
            var options = new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write, Share = FileShare.None };
            if (!OperatingSystem.IsWindows()) options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
            await using (var config = new FileStream(configPath, options))
            {
                configCreated = true;
                await JsonSerializer.SerializeAsync(config, new
                {
                    host = "127.0.0.1", port = server.Port, username = "wantedqa", password, characterId = 1,
                    mode = "NEW isolated logical wanted dialogue QA fixture; no world monster/combat/rewards"
                }, cancellationToken: stop.Token);
                await config.FlushAsync(stop.Token);
            }
            // Health signal deliberately excludes credentials, account snapshots and tokens.
            Console.WriteLine(JsonSerializer.Serialize(new { @event = "ready", port = server.Port }));
            Console.Out.Flush();
            // Some Console readers do not cancel an in-flight line read. Race the
            // background stdin reader against the signal task so SIGTERM always
            // reaches owner disposal even while a controller keeps stdin open.
            Task stdin = Task.Run(async () =>
            {
                for (;;)
                {
                    string? command = await Console.In.ReadLineAsync();
                    if (command is null || command.Equals("stop", StringComparison.OrdinalIgnoreCase)) return;
                }
            });
            await Task.WhenAny(stdin, Task.Delay(Timeout.InfiniteTimeSpan, stop.Token));
            if (stdin.IsCompleted) await stdin;
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested) { }
        finally
        {
            try { if (server is not null) await server.DisposeAsync(); }
            finally
            {
                if (configCreated && File.Exists(configPath)) File.Delete(configPath);
                if (Directory.Exists(path)) Directory.Delete(path, true);
            }
        }
    }

    private static ImportedActor Actor(string account, string name) => new()
    {
        Account = account, Name = name, Level = 70, Map = 100, X = 1607, Y = 2970,
        AuthorizedBusinessNpcs = [NpcLearningService.LiFengShou.Token.Key], Skills = [new(3, 69, 79, 0)],
        Economy = new() { Cash = 1234567, ForgetTask1941 = 0, Skill3Recipes = [501, 502] },
        Travel = new() { FightState = 1, PartyId = null, InteractionDomain = "owned-npc-only" }
    };
    private static ImportedWantedAssignment Assignment(uint character, WantedKillerCatalog catalog) => new()
    {
        CharacterId = character, CharacterGeneration = 1, TargetIdentity = 8800 + character, TargetGeneration = 3,
        TargetName = character == 1 ? "通缉验收目标" : "第二角色目标", PlayerSex = "少侠",
        SourceCommit = WantedQuestSource.Commit, KillerId = 1036, PositionId = 1001,
        TemplateName = catalog.ResolveSelection(70, 1036, 1001).Template.TemplateName,
        Map = 204, RawWorldX = 1453, RawWorldY = 3468, RawSpawnArguments = [204, 1453, 3468, -1, 1, 1, 450],
        ScriptBinding = WantedQuestContext.TalkScript, LifetimeSeconds = 450,
        Timer500Handle = 9500 + character, Timer500Active = true,
        Tasks = new() { [1100] = 1, [1105] = 8800 + character }
    };
}
