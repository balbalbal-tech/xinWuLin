using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

// NEW isolated initial observations. No assignment, arrival, downed player, entity,
// damage, reward, recovery point or recovery receipt is seeded.
internal sealed class RecoveryFixture(string root, string maps, string path, string mode = "downed")
{
    internal readonly WarrantFixture Warrant = new(root, maps, path);
    internal string Root => root;
    internal string Maps => maps;
    internal string SavePath => path;
    internal string Mode => mode;
    internal string First => Warrant.First;
    internal string Password => Warrant.Password;
    internal const int MaxHp = 1500;
    internal BusinessServer Server(TimeProvider clock, bool enabled = true) => new(new(Warrant.Data, path, maps, 0,
        WantedLifecycleRoot: Warrant.Lifecycle, WantedCombatConfig: Warrant.ConfigPath,
        WantedDeathSourceRoot: Warrant.Death, WantedWarrantRoot: Warrant.Warrant, WantedRecoveryEnabled: enabled), clock);
    internal Task<TcpFixture> Login(BusinessServer server, uint actor = 1) => Warrant.Login(server, actor);
    internal static void SourceDraws(BusinessServer server) => WarrantFixture.SourceDraws(server);
    internal async Task Seed()
    {
        if (Directory.Exists(path)) throw new InvalidOperationException("fixture_fresh_save_required");
        Directory.CreateDirectory(path);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        await using (var registration = new BusinessServer(new(Warrant.Data, path, maps, 0)))
        {
            await registration.StartAsync(); await using var client = await TcpFixture.Connect(registration.Port);
            foreach (string account in new[] { Warrant.First, Warrant.Second })
                if (!(await client.Call(Op.AuthRegister, new AuthRequest { Username = account, Password = Password })).Json<AuthResult>().Success)
                    throw new InvalidOperationException("fixture_registration_failed");
        }
        using var store = new BusinessStore(path, WantedLifecycleWorlds.All);
        var actors = FixtureData.Characters(Warrant.First, Warrant.Second);
        actors.ProvenanceDescription = "NEW explicit level86 safe-station actors with FightState0; no original player defaults inferred";
        foreach (var actor in actors.Characters) actor.Travel!.FightState = 0;
        store.Import(actors);
        var profiles = FixtureData.Profiles();
        if (mode == "earned")
        {
            // Explicit stopped preexisting item observation for retention proof.
            // It is not a reward claimed to have been earned in this new encounter.
            profiles.ProvenanceDescription += "; NEW earned-mode prior owned GDP(2,2,8) item observation";
            profiles.Profiles[0].Inventory.Items.Add(new() { ItemIndex = 1, Genre = 2, Detail = 2, Particular = 8, Quantity = 1, RawStatus = 1 });
            profiles.Profiles[0].Inventory.Grid[0] = 1; profiles.Profiles[0].Inventory.NextItemIndex = 2;
        }
        store.ImportWantedLifecycle(profiles, Warrant.Lifecycle);
        var combat = FixtureData.Combat(Warrant.Config);
        combat.ProvenanceDescription = "NEW isolated recovery fixture: initial HP1/MaxHp1500, explicit deterministic RNG, and optional attack500 for actual prior-award main death. No downed state imported.";
        combat.Players[0].Hp = 1;
        combat.Players[0].Profile = combat.Players[0].Profile with
        {
            Id = "new-recovery-acceptance-player-v1",
            Provenance = "NEW isolated test input: MaxHp1500, initial HP1, Dodge1, optional Attack500 for finite real combat. Not original GS statistics.",
            Stats = combat.Players[0].Profile.Stats with { Dodge = 1,
                AttackMinimum = mode == "earned" ? 500 : 60,
                AttackMaximumExclusive = mode == "earned" ? 501 : 101,
                Hit = mode == "earned" ? 1000000 : 70 }
        };
        store.ImportWantedCombat(combat, Warrant.Config);
        // Only while stopped, before any runtime or task exists. Actual strikes use
        // production arithmetic and update these seeds; no draw results are injected.
        store.State.WantedCombat!.Players[1].AttackRng = 1;
        store.State.WantedCombat.Players[1].ProbabilityRng = 1;
        store.Save();
        store.ImportWantedWarrantVip(Warrant.Import(store, checked((int)WarrantClock.Epoch.ToUnixTimeSeconds()) + 7200));
        if (store.State.WantedLifecycles.Values.Any(p => p.Tasks[1100] != 0 || p.Selection is not null || p.Inventory.Items.Any(i => i.Genre == 2 && i.Detail == 0 && i.Particular == 338)) ||
            store.State.WantedCombat.Entities.Count != 0 || store.State.WantedCombat.Players[1].Hp != 1 || store.State.WantedMapEntries.Count != 0)
            throw new InvalidOperationException("fixture_initial_state_not_honest");
    }
    internal static void RequireTerminal(OnlineState state, string mode)
    {
        var p = state.WantedLifecycles[1]; var actor = state.Gameplay.Actors[1]; var combat = state.WantedCombat!; var player = combat.Players[1];
        if (actor.Map != 100 || actor.X != 1607 || actor.Y != 2970 || actor.Travel?.FightState != 0 ||
            player.Hp != player.Profile.Stats.MaxHp || player.Hp != MaxHp || player.Status != "alive" ||
            p.Tasks[1100] != 0 || p.Tasks[1107] != 0 || p.Timer500?.State == "running" || p.Region600?.State == "registered" || p.Reputation != 5 || p.Inventory.Items.Any(i => i.Genre == 2 && i.Detail == 0 && i.Particular == 338) ||
            state.WantedMapEntries.Count != 0 || combat.Entities.Values.Any(e => e.OwnerCharacterId == 1 && e.Status is "talk" or "fighting"))
            throw new InvalidOperationException("fixture_recovery_terminal_failed");
        if (p.Inventory.Items.Count != (mode == "earned" ? 1 : 0) ||
            mode == "earned" && !p.Inventory.Items.Any(i => i is { Genre: 2, Detail: 2, Particular: 8, Quantity: 1 }) ||
            player.Experience != (mode == "earned" ? 88852 : 100) || actor.Economy!.Cash != 1234567 ||
            state.Gameplay.Actors[2].Map != 100 || combat.Players[2].Hp != MaxHp || combat.Players[2].Experience != 100)
            throw new InvalidOperationException("fixture_recovery_retention_or_foreign_owner_failed");
    }
}
