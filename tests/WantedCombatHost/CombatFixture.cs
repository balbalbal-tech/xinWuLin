using System.Diagnostics;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

internal sealed class CombatFixture
{
    internal readonly string Root, Maps, SavePath;
    internal readonly string First = "qa" + Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant();
    internal readonly string Second = "qb" + Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant();
    internal readonly string Password = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
    internal string Data => Path.Combine(Root, "server-business/ModernLua/data/npc-learning");
    internal string Lifecycle => Path.Combine(Root, "server-business/Online/WantedQuest");
    internal string Death => Path.Combine(Root, "server-business/Online/WantedCombat/DeathSources");
    internal string ConfigPath => Path.Combine(Root, "config/wanted-combat-v1.json");
    internal WantedCombatProfiles Config => WantedCombatProfiles.Load(ConfigPath);
    internal CombatFixture(string root, string maps, string path) { Root = root; Maps = maps; SavePath = path; }
    internal BusinessServer Server(TimeProvider clock) => new(new(Data, SavePath, Maps, 0,
        WantedLifecycleRoot: Lifecycle, WantedCombatConfig: ConfigPath, WantedDeathSourceRoot: Death), clock);
    internal async Task Seed(bool ordinaryPlayer = false)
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
        store.ImportWantedCombat(FixtureData.Combat(Config, ordinaryPlayer), Config);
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
    internal static void SourceDraws(BusinessServer server, string mode) => server.WantedLifecycle!.RandomForTest = (minimum, maximum) =>
        mode == "surrender" && minimum == 1 && maximum == 100 ? 91 : minimum;
    internal static void Arrive(BusinessServer server)
    {
        var profile = server.WantedLifecycle!.State(1).State;
        if (profile is not { Stage: "waiting-arrival", Selection: not null, Timer500.State: "running", Region600.State: "registered" } ||
            profile.Tasks[1100] != 1 || profile.Tasks[1105] != 0 ||
            profile.InventoryItems.Count(item => item is { Genre: 2, Detail: 0, Particular: 338, Quantity: 1 }) != 1)
            throw new InvalidOperationException("fixture_arrival_before_actual_acceptance");
        var selected = profile.Selection;
        var moved = server.SetPositionFromServer(1, selected.Map, selected.RawWorldX, selected.RawWorldY);
        var state = server.Store.State;
        if (!moved.ScriptSucceeded || !moved.Saved || state.WantedLifecycles[1].Stage != "world-active" ||
            state.WantedCombat!.Entities.Values.Count(e => e.Kind == "main" && e.OwnerCharacterId == 1) != 1 ||
            !server.Npc.WorldMemberships().Single(world => world.Map == selected.Map).Actors.Contains(1))
            throw new InvalidOperationException("fixture_actual_source_arrival_failed");
    }
    internal static void RequireTerminal(OnlineState state, string mode)
    {
        var p = state.WantedLifecycles[1]; var combat = state.WantedCombat!; var player = combat.Players[1];
        var main = combat.Entities.Values.Single(e => e.OwnerCharacterId == 1 && e.Kind == "main");
        var companions = combat.Entities.Values.Where(e => e.OwnerCharacterId == 1 && e.Kind == "companion").ToArray();
        if (!p.ScriptSucceeded || p.PendingEntry != "" || p.Tasks[1100] != 0 || p.Inventory.Items.Any(item => item.Genre == 2 && item.Detail == 0 && item.Particular == 338) ||
            state.WantedMapEntries.Count != 0 || p.Stage != (mode == "expiry" ? "expired" : "completed"))
            throw new InvalidOperationException("fixture_terminal_lifecycle_failed");
        if (mode != "expiry" && (p.Reputation != 17 || p.Inventory.Items.Count != 1 ||
            !p.Inventory.Items.Any(item => item.Genre == 2 && item.Detail == 2 && item.Particular == 8 && item.Quantity == 1)))
            throw new InvalidOperationException("fixture_terminal_officer_award_failed");
        if (mode == "defeat")
        {
            if (main.Status != "dead" || main.Hp != 0 || main.Death is not { State: "completed", SourceScript: WantedDeathSource.Script } ||
                companions.Length != 3 || companions.Any(e => e.Hp != 0 || e.Death is not { State: "completed", SourceScript: WantedDeathSource.CompanionScript }) ||
                player.Experience != 100 + 86 * 86 * 12 || player.LingShiCounters[2322] != 8 || player.LingShiCounters.Values.Sum() != 43 ||
                p.Timer500!.State != "cancelled" || state.Gameplay.Actors[1].Economy!.Cash != 1254567)
                throw new InvalidOperationException("fixture_terminal_death_rewards_failed");
        }
        else if (main.Status != "expired" || main.Death is not null || companions.Length != 0 || player.Experience != 100 || player.LingShiCounters.Values.Sum() != 42 ||
            (mode == "surrender" && (p.Timer500!.State != "cancelled" || state.Gameplay.Actors[1].Economy!.Cash != 1254567)) ||
            (mode == "expiry" && (p.Timer500!.State != "fired" || p.Reputation != 5 || state.Gameplay.Actors[1].Economy!.Cash != 1234567)))
            throw new InvalidOperationException("fixture_terminal_non_death_failed");
    }
}

// Fixed UTC test calendar with opt-in real elapsed time. Advancing this clock is
// a private host fixture seam; no network packet can set it.
internal sealed class CombatClock(bool realtime = false) : TimeProvider
{
    private readonly Stopwatch _elapsed = Stopwatch.StartNew();
    private long _advance;
    public override DateTimeOffset GetUtcNow() => new DateTimeOffset(2026, 10, 6, 12, 0, 0, TimeSpan.Zero)
        .AddMilliseconds(Interlocked.Read(ref _advance) + (realtime ? _elapsed.ElapsedMilliseconds : 0));
    internal void Advance(TimeSpan value) => Interlocked.Add(ref _advance, checked((long)value.TotalMilliseconds));
}
