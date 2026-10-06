using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

// Only new test code: both optional modules share one production host and save.
internal sealed class CompositionFixture(string root, string maps, string path, ExperienceCase scenario)
{
    internal readonly WarrantFixture Warrant = new(root, maps, path);
    internal readonly ExperienceFixture Experience = new(root, maps, path, scenario);
    internal ExperienceCase Case => scenario;
    internal string Root => root;
    internal string Maps => maps;
    internal string SavePath => path;
    internal string First => Warrant.First;
    internal string Password => Warrant.Password;
    internal BusinessServer Server(TimeProvider clock) => new(new(Warrant.Data, path, maps, 0,
        WantedLifecycleRoot: Warrant.Lifecycle, WantedCombatConfig: Warrant.ConfigPath,
        WantedDeathSourceRoot: Warrant.Death, WantedWarrantRoot: Warrant.Warrant,
        WantedExperienceRoot: Experience.ExperienceRoot), clock);
    internal Task<TcpFixture> Login(BusinessServer server, uint actorId = 1) => Warrant.Login(server, actorId);
    internal void SourceDraws(BusinessServer server) => Experience.SourceDraws(server);

    internal async Task Seed(bool knownVip = true)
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
        var characters = FixtureData.Characters(Warrant.First, Warrant.Second);
        characters.ProvenanceDescription = "NEW isolated level86 idle actors, explicit FightState0 and no party; no original state inferred";
        foreach (var actor in characters.Characters) actor.Travel!.FightState = 0;
        store.Import(characters);
        store.ImportWantedLifecycle(FixtureData.Profiles(), Warrant.Lifecycle);
        var combat = FixtureData.Combat(Warrant.Config);
        combat.Players[0].Experience = Case.Before;
        // A declared prior observation is superseded only by the stopped trusted
        // ordinary-EXP import; no live fixture writes are used.
        combat.Players[0].NextLevelExperience = 2000000001;
        store.ImportWantedCombat(combat, Warrant.Config);
        store.ImportWantedExperience(Experience.Import(store), Experience.Catalog);
        if (knownVip)
            store.ImportWantedWarrantVip(Warrant.Import(store, checked((int)WarrantClock.Epoch.ToUnixTimeSeconds()) + 7200));
        if (store.State.WantedLifecycles.Values.Any(p => p.Tasks[1100] != 0 || p.Selection is not null || p.Timer500 is not null || p.Region600 is not null || p.Inventory.Items.Count != 0) ||
            store.State.WantedCombat!.Entities.Count != 0 || store.State.WantedMapEntries.Count != 0)
            throw new InvalidOperationException("fixture_imported_assignment_forbidden");
    }

    internal void RequireTerminal(OnlineState state)
    {
        Experience.RequireTerminal(state);
        var actor = state.Gameplay.Actors[1]; var selected = state.WantedLifecycles[1].Selection;
        if (selected is null || actor.Map != selected.Map || actor.X != selected.RawWorldX + 3 || actor.Y != selected.RawWorldY + 3 || actor.Travel?.FightState != 1 ||
            state.Gameplay.Actors[2].Map != 100 || state.Gameplay.Actors[2].Travel?.FightState != 0 ||
            state.WantedCombat!.ExperiencePolicy?.ConfiguredGlobalCap != Case.GlobalCap ||
            state.WantedCombat.ExperiencePolicy.CatalogSha256 != Experience.Catalog.Sha256 ||
            state.WantedCombat.Players[1].ExperienceFacts is not { Selector: 0, Predicate5: false, Predicate6: false })
            throw new InvalidOperationException("fixture_composition_terminal_failed");
    }
}
