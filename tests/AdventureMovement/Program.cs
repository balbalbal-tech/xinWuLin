using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

if (args.Length != 1) throw new ArgumentException("usage: AdventureMovement.Tests repository-root");
string root = Path.GetFullPath(args[0]);
string navigationFile = Path.Combine(root, "server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
var nav = AdventureNavigation.Load(navigationFile);
string temp = Path.Combine(Path.GetTempPath(), "adventure-movement-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(temp);
int assertions = 0, scenarios = 0;
void Check(bool value, string label) { assertions++; if (!value) throw new Exception("adventure_movement:" + label); }
void Throws<T>(Action action, string label) where T : Exception
{
    assertions++;
    try { action(); } catch (T) { return; }
    throw new Exception("adventure_movement_missing_rejection:" + label);
}
OnlineState Seed()
{
    var state = new OnlineState { NextCharacterId = 2 };
    state.Characters[1] = new(1, "movement-test", "步行回归", AdventureInitialPolicy.ProvenanceKind,
        AdventureInitialPolicy.Provenance, []);
    state.AdventurePlayers[1] = AdventureInitialPolicy.NewPlayer(1, DateTimeOffset.UnixEpoch, 1011, "male");
    state.Accounts["movement-test"] = new() { Username = "movement-test", Salt = Convert.ToBase64String(new byte[16]), PasswordHash = Convert.ToBase64String(new byte[32]) };
    string nonce = new('a', 64);
    state.AdventureCreations[AdventureInitialPolicy.CreationKey("movement-test", nonce)] = new()
    {
        Account = "movement-test", NonceSha256 = nonce, RequestSha256 = AdventureInitialPolicy.RequestDigest("步行回归", 1011, "male"),
        Name = "步行回归", CharacterId = 1, CharacterGeneration = 1, AppearanceId = 1011, Gender = "male",
        PolicyId = AdventureInitialPolicy.Id, PolicySha256 = AdventureInitialPolicy.Sha256, CreatedUtc = DateTimeOffset.UnixEpoch
    };
    var position = state.AdventurePlayers[1].Position;
    state.Gameplay.Actors[1] = new()
    {
        Id = 1, Generation = 1, Revision = 1, Map = position.Map, X = position.ScriptX, Y = position.ScriptY,
        Level = 1, Potential = 0, Skills = [], Economy = new() { Cash = 0, ForgetTask1941 = 0, Skill3Recipes = [] },
        Travel = new() { FightState = 0, PartyId = null, InteractionDomain = "owned-npc-only" }
    };
    return state;
}
AdventureMoveRequest MoveRequest(AdventureMovementState binding, Vec3 destination, long sequence = 1) => new()
{
    RequestId = Guid.NewGuid().ToString("N"), CharacterId = binding.CharacterId,
    CharacterGeneration = binding.CharacterGeneration, Session = binding.Session,
    PolicyId = binding.PolicyId, PolicyVersion = binding.PolicyVersion,
    Sequence = sequence, TargetX = destination.X, TargetZ = destination.Z
};
AdventureStopRequest StopRequest(AdventureMovementState binding, long sequence) => new()
{
    RequestId = Guid.NewGuid().ToString("N"), CharacterId = binding.CharacterId,
    CharacterGeneration = binding.CharacterGeneration, Session = binding.Session,
    PolicyId = binding.PolicyId, PolicyVersion = binding.PolicyVersion, Sequence = sequence
};
Vec3 Target(string key) => AdventureNavigation.Npcs.Single(n => n.Key == key).Position;
HashSet<uint> online = [1];

try
{
    scenarios++;
    Check(nav.Contains(AdventureInitialPolicy.Spawn), "new spawn on original navigation");
    Check(AdventureNavigation.NewSpawn == AdventureInitialPolicy.Spawn, "creation and movement share one spawn");
    Check(!nav.Contains(AdventureInitialPolicy.Spawn with { Map = 108 }), "wrong map is rejected");
    Check(AdventureNavigation.ScriptInteger(-1) == -1, "script views use floor, including negative fraction");
    Check(new AdventurePosition(100, -1, 0).ScriptX == AdventureNavigation.ScriptInteger(-1), "one integer rounding contract");
    Check(!nav.TryPlan(AdventureInitialPolicy.Spawn, double.NaN, 50, out _, out _), "nonfinite target rejected");
    Check(!nav.TryPlan(AdventureInitialPolicy.Spawn, double.PositiveInfinity, 50, out _, out _), "infinite target rejected");
    Check(!nav.TryPlan(AdventureInitialPolicy.Spawn, -1000, -1000, out _, out _), "out of navigation target rejected");
    Check(!AdventureNavigation.TryQuantize(double.MaxValue, 0, out _), "overflow target rejected before conversion");
    Check(AdventureNavigation.TryQuantize(Target("weapons").X, Target("weapons").Z, out var weaponPoint), "known NPC point quantizes");
    Check(!nav.ContainsSegment(AdventureInitialPolicy.Spawn, weaponPoint), "reachable original NPC lies behind a navigation obstruction");
    Check(nav.TryAdvance(AdventureInitialPolicy.Spawn, Target("weapons"), 1000).Code == "invalid_movement_step", "kernel refuses oversized trusted budget too");
    Check(nav.TryAdvance(AdventureInitialPolicy.Spawn, Target("weapons"), double.NaN).Code == "invalid_movement_step", "kernel refuses nonfinite budget");
    byte[] damaged = File.ReadAllBytes(navigationFile); damaged[50] ^= 1;
    string bad = Path.Combine(temp, "bad-navigation.gz"); File.WriteAllBytes(bad, damaged);
    Throws<InvalidDataException>(() => AdventureNavigation.Load(bad), "exact navigation hash");
    File.WriteAllBytes(bad, damaged[..^1]);
    Throws<InvalidDataException>(() => AdventureNavigation.Load(bad), "exact navigation length");

    foreach (var npc in AdventureNavigation.Npcs)
    {
        scenarios++;
        Check(nav.TryPlan(AdventureInitialPolicy.Spawn, npc.Position.X, npc.Position.Z, out var plan, out _), "original NPC path:" + npc.Key);
        Check(plan!.Length <= 256 && plan.Waypoints.Count <= 256, "bounded NPC path:" + npc.Key);
        var state = Seed(); var clock = new Clock(); int saves = 0;
        var service = new AdventureMovementService(state, nav, () => saves++, _ => null, clock);
        var binding = service.Bind(1, 10);
        var initial = state.AdventurePlayers[1].Position;
        Check(service.Move(1, 10, MoveRequest(binding, npc.Position)).Accepted, "normal destination accepted:" + npc.Key);
        Check(state.AdventurePlayers[1].Position == initial && saves == 0, "intent is not teleport:" + npc.Key);
        int ticks = 0;
        while (service.State(1, 10)!.Moving && ticks++ < 1200)
        {
            var before = state.AdventurePlayers[1].Position;
            clock.Advance(TimeSpan.FromMilliseconds(100));
            service.Tick(online);
            var after = state.AdventurePlayers[1].Position;
            Check(nav.ContainsSegment(before, after), "every actual server segment inside navigation:" + npc.Key);
            Check(AdventureNavigation.Distance(AdventureNavigation.Project(before), AdventureNavigation.Project(after)) <= .400001,
                "per tick budget:" + npc.Key);
            Check(state.Gameplay.Actors[1].X == after.ScriptX && state.Gameplay.Actors[1].Y == after.ScriptY, "integer mirror derived:" + npc.Key);
        }
        Check(ticks < 1200 && !service.State(1, 10)!.Moving, "route terminates:" + npc.Key);
        Check(nav.CanContact(state.AdventurePlayers[1].Position, npc.Key), "original NPC contact radius and segment:" + npc.Key);
        Check(state.WantedMapEntries.Count == 0, "same map walk emits no arrival receipt:" + npc.Key);
    }

    {
        scenarios++;
        var state = Seed(); var clock = new Clock(); int saves = 0;
        var service = new AdventureMovementService(state, nav, () => saves++, _ => null, clock);
        var binding = service.Bind(1, 10);
        var request = MoveRequest(binding, Target("li-feng-shou"));
        Check(service.Move(1, 10, request).Accepted, "speed scenario starts");
        Check(service.Bind(1, 10).Session == binding.Session, "same owner bind is stable");
        Check(service.State(1, 10)!.Session == binding.Session && service.State(1, 10)!.Moving, "poll does not reset movement");
        var before = state.AdventurePlayers[1].Position;
        clock.Advance(TimeSpan.FromSeconds(30)); service.Tick(online);
        var after = state.AdventurePlayers[1].Position;
        Check(after != before && AdventureNavigation.Distance(AdventureNavigation.Project(before), AdventureNavigation.Project(after)) <= .400001, "30 second lag allows one step only");
        int saved = saves;
        for (int i = 0; i < 100; i++) service.Tick(online);
        Check(state.AdventurePlayers[1].Position == after && saves == saved, "repeated ticks without elapsed time cannot move");
        Check(!service.Move(1, 10, request).Accepted, "old sequence cannot replace route");
        Check(!service.Move(1, 11, request with { Sequence = 2 }).Accepted, "wrong selected owner rejected");
        Check(!service.Move(1, 10, request with { Sequence = 2, Session = "forged" }).Accepted, "forged session rejected");
        Check(!service.Move(1, 10, request with { Sequence = 2, CharacterId = 2 }).Accepted, "cross character rejected");
        Check(!service.Move(1, 10, request with { Sequence = 2, CharacterGeneration = 2 }).Accepted, "stale actor generation rejected");
        Check(!service.Move(1, 10, request with { Sequence = 2, PolicyVersion = 2 }).Accepted, "unknown movement policy rejected");
        Check(service.Stop(1, 10, StopRequest(binding, 2)).Accepted, "explicit stop accepted");
        clock.Advance(TimeSpan.FromMinutes(1)); service.Tick(online);
        Check(state.AdventurePlayers[1].Position == after && !service.State(1, 10)!.Moving, "stop cancels no deferred movement");
    }

    {
        scenarios++;
        var state = Seed(); var clock = new Clock();
        var service = new AdventureMovementService(state, nav, () => { }, _ => null, clock);
        var binding = service.Bind(1, 10);
        for (int i = 1; i <= 10; i++) Check(service.Move(1, 10, MoveRequest(binding, Target("wang-ye-wei"), i)).Accepted, "finite intent rate within window");
        Check(service.Move(1, 10, MoveRequest(binding, Target("yesou"), 11)).Code == "movement_rate_limited", "eleventh request refused");
        Check(state.AdventurePlayers[1].Position == AdventureInitialPolicy.Spawn, "intent flood never advances position");
        Check(service.Stop(1, 10, StopRequest(binding, 11)).Accepted, "stop stays available after rate limit");
        clock.Advance(TimeSpan.FromSeconds(1));
        Check(service.Move(1, 10, MoveRequest(binding, Target("yesou"), 12)).Accepted, "rate window recovers");
        service.Unbind(1, 10);
        clock.Advance(TimeSpan.FromSeconds(5)); service.Tick(online);
        Check(state.AdventurePlayers[1].Position == AdventureInitialPolicy.Spawn, "disconnect cancels move");
        var rebound = service.Bind(1, 11);
        Check(rebound.Session != binding.Session && !rebound.Moving, "reconnect gets new stopped session");
        Check(!service.Move(1, 11, MoveRequest(binding, Target("yesou"), 13)).Accepted, "late prior connection input refused");
    }

    {
        scenarios++;
        var state = Seed(); var clock = new Clock(); string? deny = null;
        var service = new AdventureMovementService(state, nav, () => { }, _ => deny, clock);
        var binding = service.Bind(1, 10);
        state.AdventurePlayers[1].Hp = 0;
        Check(service.Move(1, 10, MoveRequest(binding, Target("yesou"))).Code == "dead", "dead actor cannot start");
        state.AdventurePlayers[1].Hp = 100;
        Check(service.Move(1, 10, MoveRequest(binding, Target("yesou"))).Accepted, "live actor starts");
        deny = "source_checkpoint_in_progress";
        clock.Advance(TimeSpan.FromMilliseconds(100)); service.Tick(online);
        Check(!service.State(1, 10)!.Moving && state.AdventurePlayers[1].Position == AdventureInitialPolicy.Spawn, "business isolation stops movement before effect");
        deny = null;
        Check(service.Move(1, 10, MoveRequest(binding, Target("wang-ye-wei"), 2)).Accepted, "new intent after isolation");
        state.AdventurePlayers[1].Revision++;
        clock.Advance(TimeSpan.FromMilliseconds(100)); service.Tick(online);
        Check(service.State(1, 10)!.Code == "movement_authority_changed", "new authority revision retires path");
    }

    {
        scenarios++;
        var state = Seed(); var clock = new Clock(); bool fail = false;
        string file = Path.Combine(temp, "persisted-state.json"); int saves = 0;
        void Save()
        {
            if (fail) throw new IOException("injected before replace");
            BusinessStore.Validate(state);
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json);
            string staging = file + ".tmp"; File.WriteAllBytes(staging, bytes); File.Move(staging, file, true); saves++;
        }
        Save();
        var service = new AdventureMovementService(state, nav, Save, _ => null, clock);
        var binding = service.Bind(1, 10);
        Check(service.Move(1, 10, MoveRequest(binding, Target("wang-ye-wei"))).Accepted, "persistent route starts");
        clock.Advance(TimeSpan.FromMilliseconds(100)); service.Tick(online);
        var savedPosition = state.AdventurePlayers[1].Position;
        var loaded = JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(file), BusinessStore.Json)!;
        Check(loaded.AdventurePlayers[1].Position == savedPosition && loaded.Gameplay.Actors[1].X == savedPosition.ScriptX, "disk reopen preserves sole authority and mirror");
        var restarted = new AdventureMovementService(loaded, nav, () => { }, _ => null, clock);
        var rebinding = restarted.Bind(1, 11);
        Check(!rebinding.Moving && rebinding.Session != binding.Session, "restart restores position but never path/session");
        Check(!restarted.Move(1, 11, MoveRequest(binding, Target("yesou"), 2)).Accepted, "pre-restart packet fenced");

        fail = true;
        clock.Advance(TimeSpan.FromMilliseconds(100)); service.Tick(online);
        var failedPosition = state.AdventurePlayers[1].Position;
        long failedRevision = state.AdventurePlayers[1].Revision;
        Check(failedPosition != savedPosition && !service.IsSaved && !service.State(1, 10)!.Moving, "failed commit freezes unsaved exact prefix");
        int saveCount = saves;
        clock.Advance(TimeSpan.FromSeconds(30)); service.Tick(online);
        Check(state.AdventurePlayers[1].Position == failedPosition && state.AdventurePlayers[1].Revision == failedRevision && saves == saveCount, "failed retry never advances or reapplies");
        Check(!service.Move(1, 10, MoveRequest(binding, Target("yesou"), 2)).Accepted, "no new intent while unsaved");
        loaded = JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(file), BusinessStore.Json)!;
        Check(loaded.AdventurePlayers[1].Position == savedPosition, "failed save preserves prior disk snapshot");
        fail = false;
        clock.Advance(TimeSpan.FromMilliseconds(100));
        Check(service.Checkpoint(), "same prefix retry succeeds");
        loaded = JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(file), BusinessStore.Json)!;
        Check(loaded.AdventurePlayers[1].Position == failedPosition && loaded.AdventurePlayers[1].Revision == failedRevision, "retry saves exact prefix once");
        clock.Advance(TimeSpan.FromSeconds(30)); service.Tick(online);
        Check(state.AdventurePlayers[1].Position == failedPosition && !service.State(1, 10)!.Moving, "successful retry does not resurrect movement");
    }

    {
        scenarios++;
        var state = Seed(); var clock = new Clock(); int saves = 0;
        var service = new AdventureMovementService(state, nav, () => saves++, _ => null, clock);
        for (uint id = 2; id <= 33; id++)
        {
            state.Characters[id] = new(id, "movement-test", "批量步行" + id, AdventureInitialPolicy.ProvenanceKind, AdventureInitialPolicy.Provenance, []);
            state.AdventurePlayers[id] = AdventureInitialPolicy.NewPlayer(id, DateTimeOffset.UnixEpoch, 1011, "male");
            var p = state.AdventurePlayers[id].Position;
            state.Gameplay.Actors[id] = new() { Id = id, Generation = 1, Revision = 1, Level = 1, Map = 100, X = p.ScriptX, Y = p.ScriptY, Skills = [] };
        }
        var selected = Enumerable.Range(1, 33).Select(i => (uint)i).ToHashSet();
        for (uint id = 1; id <= 32; id++)
        {
            var binding = service.Bind(id, id);
            Check(service.Move(id, id, MoveRequest(binding, Target("yesou"))).Accepted, "bounded concurrent actor admitted");
        }
        var extra = service.Bind(33, 33);
        Check(service.Move(33, 33, MoveRequest(extra, Target("yesou"))).Code == "movement_capacity", "thirty-third active route refused");
        for (int i = 0; i < 100; i++)
        { clock.Advance(TimeSpan.FromMilliseconds(1)); service.Tick(selected); }
        Check(saves == 1, "100 caller ticks with 32 actors produce exactly one whole-state save at 100ms");
        Check(state.AdventurePlayers.Take(32).All(p => p.Value.Position != AdventureInitialPolicy.Spawn), "one atomic batch advances admitted actors");
        Check(state.AdventurePlayers[33].Position == AdventureInitialPolicy.Spawn, "capacity refusal never moves extra actor");
    }

    Console.WriteLine(JsonSerializer.Serialize(new { passed = true, scenarios, assertions,
        navigationSha256 = AdventureNavigation.NavigationSha256, runtimeScope = "pure navigation plus persistent same-map movement service; no Godot rendering or original GS execution" }));
}
finally { Directory.Delete(temp, true); }

sealed class Clock : TimeProvider
{
    private long _stamp;
    public override long TimestampFrequency => TimeSpan.TicksPerSecond;
    public override long GetTimestamp() => _stamp;
    public override DateTimeOffset GetUtcNow() => DateTimeOffset.UnixEpoch.AddTicks(_stamp);
    internal void Advance(TimeSpan duration) => _stamp = checked(_stamp + duration.Ticks);
}
