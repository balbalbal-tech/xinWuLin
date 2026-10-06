using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessHost.WantedCombat.Experience;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

internal sealed record ExperienceCase(string Mode, long Before, long After, int GlobalCap = 99,
    bool Predicate5 = false, bool Predicate6 = false, bool Source = true)
{
    internal const long Award = 86 * 86 * 12;
    internal static readonly ExperienceCase[] All =
    [
        new("exact86", 477675627, 477764379),
        new("already-ready", 477764379, 477853131),
        new("capped", 1999999999, 2000000000),
        new("at-cap", 2000000000, 2000000000),
        new("gate-cap", 477675627, 477675627, GlobalCap: 86),
        new("gate-predicate", 477675627, 477675627, Predicate5: true),
        new("gate-predicate6", 477675627, 477675627, Predicate6: true),
        new("legacy", 100, 100 + Award, Source: false)
    ];
    internal static ExperienceCase Find(string mode) => All.Single(item => item.Mode == mode);
}

internal sealed class ExperienceFixture
{
    internal readonly string Root, Maps, SavePath;
    internal readonly ExperienceCase Case;
    internal readonly string First = "qa" + Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant();
    internal readonly string Second = "qb" + Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant();
    internal readonly string Password = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
    internal string Data => Path.Combine(Root, "server-business/ModernLua/data/npc-learning");
    internal string Lifecycle => Path.Combine(Root, "server-business/Online/WantedQuest");
    internal string Death => Path.Combine(Root, "server-business/Online/WantedCombat/DeathSources");
    internal string ExperienceRoot => Path.Combine(Root, "server-business/Online/WantedCombat/ExperienceSources");
    internal string ConfigPath => Path.Combine(Root, "config/wanted-combat-v1.json");
    internal WantedCombatProfiles Config => WantedCombatProfiles.Load(ConfigPath);
    internal OrdinaryExperienceCatalog Catalog => OrdinaryExperienceCatalog.Load(ExperienceRoot);
    internal long Threshold => Case.Source ? Catalog.Threshold(87) : 10000000;
    internal bool LaterSourceLevelBranchObserved { get; private set; }
    internal int LaterSourceActualLevel { get; private set; }
    internal long LaterSourceExperience { get; private set; }
    internal ExperienceFixture(string root, string maps, string path, ExperienceCase scenario)
    { Root = root; Maps = maps; SavePath = path; Case = scenario; }
    internal BusinessServer Server(TimeProvider clock, bool includeExperience = true) => new(new(Data, SavePath, Maps, 0,
        WantedLifecycleRoot: Lifecycle, WantedCombatConfig: ConfigPath, WantedDeathSourceRoot: Death,
        WantedExperienceRoot: includeExperience ? ExperienceRoot : null), clock);

    internal TrustedWantedExperienceImport Import(BusinessStore store, uint characterId = 1) => new()
    {
        Version = 1,
        Policy = new() { Version = 1, ProvenanceKind = "new-test-fixture",
            Observation = "NEW isolated ordinary experience policy from explicit trusted fixture facts",
            ConfiguredGlobalCap = Case.GlobalCap, CatalogSha256 = Catalog.Sha256 },
        Players = [new() { CharacterId = characterId, CharacterGeneration = 1,
            ExpectedCombatRevision = store.State.WantedCombat!.Players[characterId].Revision,
            Facts = new() { Selector = 0, Predicate5 = Case.Predicate5, Predicate6 = Case.Predicate6,
                Observation = "NEW explicitly observed selector and both native predicates; no original state inferred",
                ProvenanceKind = "new-test-fixture" } }]
    };

    internal async Task Seed(bool importExperience = true)
    {
        if (Directory.Exists(SavePath)) throw new InvalidOperationException("fixture_fresh_save_required");
        Directory.CreateDirectory(SavePath);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(SavePath, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        await using (var registration = new BusinessServer(new(Data, SavePath, Maps, 0)))
        {
            await registration.StartAsync(); await using var client = await TcpFixture.Connect(registration.Port);
            foreach (string account in new[] { First, Second })
                if (!(await client.Call(Op.AuthRegister, new AuthRequest { Username = account, Password = Password })).Json<AuthResult>().Success)
                    throw new InvalidOperationException("fixture_registration_failed");
        }
        using var store = new BusinessStore(SavePath);
        store.Import(FixtureData.Characters(First, Second));
        store.ImportWantedLifecycle(FixtureData.Profiles(), Lifecycle);
        var combat = FixtureData.Combat(Config);
        combat.Players[0].Experience = Case.Before;
        // This is an explicit prior legacy observation, then trusted experience import derives T(87).
        // No entity, completion, death, damage or reward is seeded.
        combat.Players[0].NextLevelExperience = Case.Source ? 2000000001 : Threshold;
        store.ImportWantedCombat(combat, Config);
        if (Case.Source && importExperience) store.ImportWantedExperience(Import(store), Catalog);
        if (store.State.WantedLifecycles.Values.Any(p => p.Tasks[1100] != 0 || p.Selection is not null || p.Timer500 is not null || p.Region600 is not null) ||
            store.State.WantedCombat!.Entities.Count != 0 || store.State.WantedMapEntries.Count != 0)
            throw new InvalidOperationException("fixture_imported_assignment_forbidden");
    }

    internal async Task<TcpFixture> Login(BusinessServer server, uint actorId = 1)
    {
        var client = await TcpFixture.Connect(server.Port);
        if (!(await client.Call(Op.AuthLogin, new AuthRequest { Username = actorId == 1 ? First : Second, Password = Password })).Json<AuthResult>().Success ||
            !(await client.Call(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = actorId })).Json<ActionResult>().Success)
        { await client.DisposeAsync(); throw new InvalidOperationException("fixture_login_failed"); }
        return client;
    }

    internal void SourceDraws(BusinessServer server) => server.WantedLifecycle!.RandomForTest = (minimum, maximum) =>
    {
        // killer_fight.lua reaches random(2,5) only after its third, post-ModifyExp GetLevel.
        // Observe the same real actor at that source branch; never alter combat RNG or actor level.
        if (minimum == 2 && maximum == 5)
        {
            LaterSourceLevelBranchObserved = true;
            LaterSourceActualLevel = server.Store.State.Gameplay.Actors[1].Level;
            LaterSourceExperience = server.Store.State.WantedCombat!.Players[1].Experience;
        }
        return minimum;
    };

    internal void RequireTerminal(OnlineState state)
    {
        var profile = state.WantedLifecycles[1]; var combat = state.WantedCombat!; var player = combat.Players[1];
        var main = combat.Entities.Values.Single(e => e.OwnerCharacterId == 1 && e.Kind == "main");
        var companions = combat.Entities.Values.Where(e => e.OwnerCharacterId == 1 && e.Kind == "companion").ToArray();
        if (!profile.ScriptSucceeded || profile.PendingEntry != "" || profile.Tasks[1100] != 0 || profile.Stage != "completed" ||
            profile.Inventory.Items.Any(item => item.Genre == 2 && item.Detail == 0 && item.Particular == 338) ||
            state.WantedMapEntries.Count != 0 || profile.Reputation != 17 || profile.Inventory.Items.Count != 1 ||
            !profile.Inventory.Items.Any(item => item.Genre == 2 && item.Detail == 2 && item.Particular == 8 && item.Quantity == 1) ||
            profile.Tasks[1108] != 261006 * 256 + 1 || profile.Timer500?.State != "cancelled")
            throw new InvalidOperationException("fixture_terminal_lifecycle_failed");
        if (main.Status != "dead" || main.Hp != 0 || main.Death is not { State: "completed", SourceScript: WantedDeathSource.Script } ||
            companions.Length != 3 || companions.Any(e => e.Hp != 0 || e.Death is not { State: "completed", SourceScript: WantedDeathSource.CompanionScript }) ||
            player.Experience != Case.After || player.NextLevelExperience != Threshold || player.ObservedLevel != 86 ||
            state.Gameplay.Actors[1].Level != 86 || player.LingShiCounters[2322] != 8 || player.LingShiCounters.Values.Sum() != 43 ||
            state.Gameplay.Actors[1].Economy!.Cash != 1254567 || (player.ExperienceFacts is not null) != Case.Source)
            throw new InvalidOperationException("fixture_terminal_experience_failed");
        // This second actor deliberately receives no source facts, even when global source policy exists.
        if (combat.Players[2].Experience != 100 || combat.Players[2].ExperienceFacts is not null)
            throw new InvalidOperationException("fixture_legacy_actor_changed");
    }
}
