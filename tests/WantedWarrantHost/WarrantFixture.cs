using System.Diagnostics;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

internal sealed class WarrantFixture(string root, string maps, string path)
{
    internal const string ClockPolicy = "new-utc-unix-seconds-int32-v1";
    internal const string PlayerProfile = "new-wanted-acceptance-player-1500-v1";
    internal readonly string First = "qa" + Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant();
    internal readonly string Second = "qb" + Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant();
    internal readonly string Password = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
    internal string Root => root;
    internal string Maps => maps;
    internal string SavePath => path;
    internal string Data => Path.Combine(root, "server-business/ModernLua/data/npc-learning");
    internal string Lifecycle => Path.Combine(root, "server-business/Online/WantedQuest");
    internal string Death => Path.Combine(root, "server-business/Online/WantedCombat/DeathSources");
    internal string Warrant => Path.Combine(Lifecycle, "WarrantSources");
    internal string ConfigPath => Path.Combine(root, "config/wanted-combat-v1.json");
    internal WantedCombatProfiles Config => WantedCombatProfiles.Load(ConfigPath);
    internal BusinessServer Server(TimeProvider clock) => new(new(Data, path, maps, 0,
        WantedLifecycleRoot: Lifecycle, WantedCombatConfig: ConfigPath,
        WantedDeathSourceRoot: Death, WantedWarrantRoot: Warrant), clock);

    internal TrustedWantedWarrantVipImport Import(BusinessStore store, int task1301, uint owner = 1) => new()
    {
        Version = 1, ProvenanceKind = "new-test-fixture",
        ProvenanceDescription = "NEW isolated exact VIP observations, fixed UTC Unix-int32 clock policy; no production entitlement inferred or granted",
        Observations = [new() { CharacterId = owner, CharacterGeneration = 1,
            ProfileGeneration = store.State.WantedLifecycles[owner].ProfileGeneration,
            ObservationVersion = 1, ObservationRevision = 1, Task1300 = 0, Task1301 = task1301,
            ClockPolicyId = ClockPolicy, ObservedAtUtc = WarrantClock.Epoch }]
    };

    internal async Task Seed(string mode = "vip", int originMap = 100, bool importVip = true)
    {
        if (Directory.Exists(path)) throw new InvalidOperationException("fixture_fresh_save_required");
        Directory.CreateDirectory(path);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        await using (var registration = new BusinessServer(new(Data, path, maps, 0)))
        {
            await registration.StartAsync(); await using var client = await TcpFixture.Connect(registration.Port);
            foreach (string account in new[] { First, Second })
                if (!(await client.Call(Op.AuthRegister, new AuthRequest { Username = account, Password = Password })).Json<AuthResult>().Success)
                    throw new InvalidOperationException("fixture_registration_failed");
        }
        using var store = new BusinessStore(path, WantedLifecycleWorlds.All);
        var characters = FixtureData.Characters(First, Second);
        characters.ProvenanceDescription = "NEW explicit level86 idle actors with known FightState0, no party; no source starting state claimed";
        foreach (var actor in characters.Characters) actor.Travel!.FightState = 0;
        characters.Characters[0].Map = originMap;
        store.Import(characters);
        store.ImportWantedLifecycle(FixtureData.Profiles(), Lifecycle);
        store.ImportWantedCombat(FixtureData.Combat(Config), Config);
        if (mode != "unknown" && importVip)
        {
            int now = checked((int)WarrantClock.Epoch.ToUnixTimeSeconds());
            int expiry = mode switch { "nonvip" => 0, "expired" => now, "short-vip" => now + 60, _ => now + 7200 };
            store.ImportWantedWarrantVip(Import(store, expiry));
        }
        if (store.State.WantedLifecycles.Values.Any(p => p.Tasks[1100] != 0 || p.Selection is not null || p.Timer500 is not null || p.Region600 is not null || p.Inventory.Items.Count != 0) ||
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

    internal static void SourceDraws(BusinessServer server) => server.WantedLifecycle!.RandomForTest = (minimum, _) => minimum;

    internal static void RequireTerminal(OnlineState state)
    {
        var p = state.WantedLifecycles[1]; var combat = state.WantedCombat!; var player = combat.Players[1];
        var main = combat.Entities.Values.Single(e => e.OwnerCharacterId == 1 && e.Kind == "main");
        var companions = combat.Entities.Values.Where(e => e.OwnerCharacterId == 1 && e.Kind == "companion").ToArray();
        if (!p.ScriptSucceeded || p.PendingEntry != "" || p.Tasks[1100] != 0 || p.Stage != "completed" ||
            p.Inventory.Items.Any(i => i.Genre == 2 && i.Detail == 0 && i.Particular == 338) ||
            state.WantedMapEntries.Count != 0 || p.Reputation != 17 || p.Inventory.Items.Count != 1 ||
            !p.Inventory.Items.Any(i => i.Genre == 2 && i.Detail == 2 && i.Particular == 8 && i.Quantity == 1) ||
            p.Tasks[1108] != 261006 * 256 + 1 || p.Timer500?.State != "cancelled")
            throw new InvalidOperationException("fixture_terminal_lifecycle_failed");
        if (main.Status != "dead" || main.Hp != 0 || main.Death is not { State: "completed", SourceScript: WantedDeathSource.Script } ||
            companions.Length != 3 || companions.Any(e => e.Hp != 0 || e.Death is not { State: "completed", SourceScript: WantedDeathSource.CompanionScript }) ||
            player.Experience != 100 + 86 * 86 * 12 || player.NextLevelExperience != 10000000 || player.ObservedLevel != 86 ||
            state.Gameplay.Actors[1].Level != 86 || player.LingShiCounters[2322] != 8 || player.LingShiCounters.Values.Sum() != 43 ||
            state.Gameplay.Actors[1].Economy!.Cash != 1254567 || state.Gameplay.Actors[1].Travel?.FightState != 1)
            throw new InvalidOperationException("fixture_terminal_source_rewards_failed");
        if (combat.Players[2].Experience != 100 || state.Gameplay.Actors[2].Map != 100 || state.Gameplay.Actors[2].Travel?.FightState != 0)
            throw new InvalidOperationException("fixture_foreign_owner_changed");
        var actor = state.Gameplay.Actors[1]; var selected = p.Selection;
        if (selected is null || actor.Map != selected.Map || actor.X != selected.RawWorldX + 3 || actor.Y != selected.RawWorldY + 3)
            throw new InvalidOperationException("fixture_terminal_actual_destination_failed");
    }

    internal static void RequireOutcome(OnlineState state, string mode)
    {
        if (mode == "vip") { RequireTerminal(state); return; }
        var p = state.WantedLifecycles[1]; var actor = state.Gameplay.Actors[1];
        if (mode is not ("nonvip" or "expired" or "unknown") || actor.Map != 100 || actor.Travel?.FightState != 0 ||
            p.Tasks[1100] != 1 || p.Stage != "waiting-arrival" || p.Inventory.Items.Count != 1 ||
            !p.Inventory.Items.Any(i => i.Genre == 2 && i.Detail == 0 && i.Particular == 338 && i.Quantity == 1) ||
            state.WantedMapEntries.Count != 0 || state.WantedCombat!.Entities.Count != 0 ||
            p.Reputation != 7 || actor.Economy!.Cash != 1234567 || state.WantedCombat.Players[1].Experience != 100)
            throw new InvalidOperationException("fixture_ineligible_outcome_failed");
    }
}

// Explicit NEW test provider. No wire request can change the clock or VIP facts.
internal sealed class WarrantClock(bool realtime = false) : TimeProvider
{
    internal static readonly DateTimeOffset Epoch = new(2026, 10, 6, 12, 0, 0, TimeSpan.Zero);
    private readonly Stopwatch _elapsed = Stopwatch.StartNew();
    private long _advance;
    public override DateTimeOffset GetUtcNow() => Epoch.AddMilliseconds(Interlocked.Read(ref _advance) + (realtime ? _elapsed.ElapsedMilliseconds : 0));
    internal void Advance(TimeSpan value) => Interlocked.Add(ref _advance, checked((long)value.TotalMilliseconds));
}
