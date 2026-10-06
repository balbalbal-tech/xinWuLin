using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

if (args.Length != 1) throw new ArgumentException("repository-root required");
string root = Path.GetFullPath(args[0]);
int assertions = 0, cases = 0;
void Check(bool condition, string message) { assertions++; if (!condition) throw new InvalidOperationException(message); }
void Test(string label, Action action) { action(); cases++; Console.WriteLine("PASS " + label); }
byte[] Bytes(OnlineState state) => JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json);

Test("missing explicit combat import defers before source trigger reservation", () =>
{
    using var f = new Fixture(root, imported: false); f.Accept(); long revision = f.Profile.Revision;
    f.Arrive(); Check(f.Profile.Revision == revision && f.Profile.Region600!.State == "registered" && f.Profile.Tasks[1105] == 0 && f.Profile.Stage == "waiting-arrival", "missing import consumed arrival or invented entity");
});
Test("source spawn exact actual identity and protected owner menu", () =>
{
    using var f = new Fixture(root); f.Accept(); f.Arrive(); var e = f.Main;
    Check(e.EntityId > 0 && f.Profile.Tasks[1105] == e.EntityId && e.CreationArguments.Count == 9 && e.Script == WantedWorldService.TalkScript, "source spawn actual ID/script");
    Check(f.Profile.Stage == "world-active" && f.Profile.Region600!.State == "fired" && f.Profile.Timer500!.State == "running", "source resources/stage");
    var request = f.Request(e); var menu = f.Service.OpenTarget(1, request);
    Check(menu.Accepted && menu.Saved && menu.Dialogue?.Options.Count == 2 && menu.Dialogue.Title.Contains(e.Name), "real source target menu");
    byte[] before = Bytes(f.State);
    var foreign = f.Service.OpenTarget(2, request); Check(!foreign.Accepted && before.SequenceEqual(Bytes(f.State)), "foreign request effect");
    var oldApi = f.Service.Choose(1, new() { ProfileGeneration = f.Profile.ProfileGeneration, Revision = f.Profile.Revision,
        Session = menu.Dialogue!.Session, DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token });
    Check(!oldApi.ScriptSucceeded && before.SequenceEqual(Bytes(f.State)), "old officer API consumed target menu");
    var choice = f.Choice(menu); f.State.Gameplay.Actors[1].X += 1000; f.State.Gameplay.Actors[1].Revision++;
    Check(!f.Service.ChooseTarget(1, choice).Accepted && f.Main.Status == "talk", "position/revision change ignored");
});
Test("source10percent surrender finishes same canonical task without death EXP", () =>
{
    using var f = new Fixture(root); f.Accept(); f.Arrive(); f.Draws.Enqueue(91);
    var menu = f.Service.OpenTarget(1, f.Request(f.Main)); var choice = f.Choice(menu); var result = f.Service.ChooseTarget(1, choice);
    Check(result.Accepted && result.Saved && f.Profile.Tasks[1100] == 2 && f.Profile.Stage == "ready", "source surrender state");
    Check(f.Main.Status == "expired" && f.Main.Death is null && f.Main.Script == "" && f.Profile.Timer500!.State == "cancelled", "source surrender cleanup");
    Check(f.State.WantedCombat!.Players[1].Experience == 100, "surrender invented death EXP");
    byte[] before = Bytes(f.State); Check(f.Service.ChooseTarget(1, choice).Accepted && before.SequenceEqual(Bytes(f.State)), "surrender replay effects");
});
Test("source main and companion OnDeath preserve actual order and once-only reward", () =>
{
    using var f = new Fixture(root); f.Accept(); f.Arrive(); f.StartFight(); f.Kill(f.Main);
    Check(f.Main.Death is { State: "pending" } && f.Profile.Tasks[1100] == 1, "reward occurred before source dispatch");
    f.Calls.Clear(); foreach (int draw in new[] { 3, 1, 1, 1, 1, 2 }) f.Draws.Enqueue(draw);
    var changed = f.Service.DispatchPendingDeaths();
    Check(changed.SequenceEqual(new uint[] { 1 }) && f.Profile.ScriptSucceeded && f.Profile.Tasks[1100] == 2 && f.Profile.Tasks[1106] == 1006 && f.Profile.Stage == "ready", "source death canonical state");
    Check(f.Main.Death is { State: "completed", SourceScript: WantedDeathSource.Script } receipt && receipt.SourceOperationId == f.Profile.OperationId && receipt.SourceOperationId.Length == 64, "death receipt binding/cleared script");
    Check(f.Main.Script == "" && f.State.WantedCombat!.Players[1].Experience == 100 + 86 * 86 * 12 && f.Profile.Draws.Count == 6, "actual source EXP/six draws");
    var companions = f.State.WantedCombat!.Entities.Values.Where(e => e.Kind == "companion").ToArray();
    Check(companions.Length == 3 && companions.All(e => e.TemplateId == 1006 && e.Status == "fighting" && e.Script == WantedDeathSource.CompanionScript && e.DeadlineUtc == f.Clock.Now.AddSeconds(600)), "source real companions/scalar adapter");
    Check(f.State.WantedCombat.Players[1].LingShiCounters[2322] == 8 && f.State.WantedCombat.Players[1].LingShiCounters.Values.Sum() == 43, "imported nonzero counters lost or reward wrong");
    string[] names = f.Calls.Select(c => c.Name).ToArray(); int modify = Array.IndexOf(names, "ModifyExp");
    Check(names.Take(modify).Count(n => n == "GetLevel") == 2 && names.Skip(modify + 1).Count(n => n == "GetLevel") == 1, "eager or cached level observation");
    Check(f.Calls.FindIndex(c => c.Name == "SetTask" && c.Arguments[0].RequireInteger() == 1106) < f.Calls.FindIndex(c => c.Name == "SetTask" && c.Arguments[0].RequireInteger() == 1100), "source1106 prefix reordered");
    byte[] terminal = Bytes(f.State); Check(f.Service.DispatchPendingDeaths().Count == 0 && terminal.SequenceEqual(Bytes(f.State)), "main death replayed");
    f.Kill(companions[0]); long experience = f.State.WantedCombat.Players[1].Experience; long spirit = f.State.WantedCombat.Players[1].LingShiCounters.Values.Sum();
    f.Calls.Clear(); f.Service.DispatchPendingDeaths();
    Check(f.Calls.Select(c => c.Name).SequenceEqual(new[] { "SetNpcLifeTime", "SetNpcScript" }) && f.World.RequireNpc(1, companions[0].EntityId).Death is { State: "completed" }, "companion death source scope");
    Check(f.State.WantedCombat.Players[1].Experience == experience && f.State.WantedCombat.Players[1].LingShiCounters.Values.Sum() == spirit, "companion paid main reward");
    using var restart = new Fixture(root, restored: Bytes(f.State)); Check(restart.Service.DispatchPendingDeaths().Count == 0 && restart.Calls.Count == 0, "restart repeated terminal death");
});
Test("failed source retains1106 prefix and restart does not retry death", () =>
{
    using var f = new Fixture(root); f.Accept(); f.Arrive(); f.StartFight(); f.Kill(f.Main);
    f.Draws.Enqueue(3); f.Draws.Enqueue(1); bool injected = false;
    f.Service.ObserveHostForTest = call => { f.Calls.Add(call); if (call.Name == "GetWorldPos") { injected = true; throw new InvalidOperationException("injected_worldpos_failure"); } };
    f.Service.DispatchPendingDeaths();
    Check(injected && f.Profile.Tasks[1106] == 1006 && f.Profile.Tasks[1100] == 1 && f.State.WantedCombat!.Players[1].Experience == 100, "source failure prefix lost/reward precomputed");
    Check(f.Profile.RecoveryBlocked && f.Main.Death is { State: "failed" } && f.Profile.PendingEntry == "OnDeath", "failed prefix replay not blocked");
    using var restart = new Fixture(root, restored: Bytes(f.State));
    byte[] before = Bytes(restart.State); Check(restart.Service.DispatchPendingDeaths().Count == 0 && restart.Calls.Count == 0 && before.SequenceEqual(Bytes(restart.State)), "failed source replay after restart");
});
Test("every death persistence boundary retains prefix and never duplicates after restart", () =>
{
    int deathSaves;
    using (var measured = new Fixture(root))
    {
        measured.Accept(); measured.Arrive(); measured.StartFight(); measured.Kill(measured.Main);
        foreach (int draw in new[] { 3, 1, 1, 1, 1, 2 }) measured.Draws.Enqueue(draw);
        int before = measured.SaveCalls; measured.Service.DispatchPendingDeaths(); deathSaves = measured.SaveCalls - before;
    }
    Check(deathSaves > 30, "death checkpoints absent");
    for (int boundary = 1; boundary <= deathSaves; boundary++)
    {
        using var f = new Fixture(root); f.Accept(); f.Arrive(); f.StartFight(); f.Kill(f.Main);
        foreach (int draw in new[] { 3, 1, 1, 1, 1, 2 }) f.Draws.Enqueue(draw);
        int start = f.SaveCalls; bool failed = false;
        f.BeforeSave = () => { if (f.SaveCalls - start == boundary) { failed = true; throw new IOException("injected_checkpoint"); } };
        f.Service.DispatchPendingDeaths();
        Check(failed, "checkpoint not reached:" + boundary);
        f.BeforeSave = null;
        // Persist exactly the stopped result. This may finish a receipt but cannot run source again.
        f.Service.DispatchPendingDeaths();
        using var restarted = new Fixture(root, restored: f.Durable!);
        int calls = 0; restarted.Service.ObserveHostForTest = _ => calls++;
        byte[] before = Bytes(restarted.State); restarted.Service.DispatchPendingDeaths(); restarted.Service.DispatchPendingDeaths();
        Check(calls == 0 && before.SequenceEqual(Bytes(restarted.State)), "death source replay after checkpoint:" + boundary);
        long exp = restarted.State.WantedCombat!.Players[1].Experience;
        Check(exp == 100 || exp == 100 + 86 * 86 * 12, "EXP duplicated at checkpoint:" + boundary);
        Check(restarted.State.WantedCombat.Players[1].LingShiCounters.Values.Sum() is 42 or 43 &&
            restarted.State.WantedCombat.Entities.Values.Count(e => e.Kind == "companion") is 0 or 3, "reward/companions duplicated at checkpoint:" + boundary);
    }
});
Test("crash directly at every durable death prefix never redispatches Lua", () =>
{
    using var f = new Fixture(root); f.Accept(); f.Arrive(); f.StartFight(); f.Kill(f.Main);
    foreach (int draw in new[] { 3, 1, 1, 1, 1, 2 }) f.Draws.Enqueue(draw);
    f.CapturedSnapshots = []; f.Service.DispatchPendingDeaths();
    Check(f.CapturedSnapshots.Count > 30, "durable death prefixes missing");
    foreach (byte[] snapshot in f.CapturedSnapshots)
    {
        using var crashed = new Fixture(root, restored: snapshot);
        byte[] before = Bytes(crashed.State); int calls = 0; crashed.Service.ObserveHostForTest = _ => calls++;
        crashed.Service.DispatchPendingDeaths();
        Check(calls == 0 && before.SequenceEqual(Bytes(crashed.State)), "crash prefix redispatched source or rewrote outcome");
        Check(crashed.Main.Death is { SourceScript: WantedDeathSource.Script } receipt &&
            (receipt.State == "pending" || receipt.SourceOperationId == crashed.Profile.OperationId), "crash receipt/script binding");
        long experience = crashed.State.WantedCombat!.Players[1].Experience;
        Check(experience == 100 || experience == 100 + 86 * 86 * 12, "crash reward outside prefix");
    }
});
Test("genuine pending death leaves task mismatch guard inside original source", () =>
{
    foreach (bool mismatchState in new[] { true, false })
    {
        using var f = new Fixture(root); f.Accept(); f.Arrive(); f.StartFight(); f.Kill(f.Main);
        if (mismatchState) f.Profile.Tasks[1100] = 0; else f.Profile.Tasks[1105] = f.Main.EntityId + 1;
        using var restored = new Fixture(root, restored: Bytes(f.State));
        restored.Draws.Enqueue(3); restored.Draws.Enqueue(1); restored.Service.DispatchPendingDeaths();
        Check(restored.Profile.ScriptSucceeded && restored.Main.Death is { State: "completed" } && !restored.Profile.RecoveryBlocked, "real death mismatched task blocked before source");
        Check(restored.Profile.Tasks[1106] == 1006 && restored.Profile.Draws.Count == 2 && restored.Main.Script == "" && restored.Main.DeadlineUtc == restored.Clock.Now, "mismatch dropped original draws1106cleanup prefix");
        Check(!restored.Calls.Any(c => c.Name == "ModifyExp" || c.Name == "CreateNpc" || c.Name == "GetLevel") &&
            restored.State.WantedCombat!.Players[1].Experience == 100 && restored.Profile.Timer500!.State == "running", "mismatch bypassed original reward guard");
    }
});
Console.WriteLine(JsonSerializer.Serialize(new { scenarios = cases, assertions, result = "passed" }));

internal sealed class Fixture : IDisposable
{
    internal OnlineState State;
    internal readonly TestClock Clock = new();
    internal readonly WantedCombatProfiles Config;
    internal readonly Queue<int> Draws = new();
    internal readonly List<WantedHostCall> Calls = [];
    internal Action? BeforeSave;
    internal byte[]? Durable;
    internal List<byte[]>? CapturedSnapshots;
    internal int SaveCalls;
    internal WantedWorldService World;
    internal WantedLifecycleService Service;
    internal StoredWantedLifecycle Profile => State.WantedLifecycles[1];
    internal StoredWantedEntity Main => State.WantedCombat!.Entities.Values.Single(e => e.OwnerCharacterId == 1 && e.Kind == "main");
    internal Fixture(string root, bool imported = true, byte[]? restored = null)
    {
        string source = Path.Combine(root, "server-business/Online/WantedQuest");
        Config = WantedCombatProfiles.Load(Path.Combine(root, "config/wanted-combat-v1.json"));
        State = restored is null ? new() : JsonSerializer.Deserialize<OnlineState>(restored, BusinessStore.Json)!;
        if (restored is null)
        {
            for (uint id = 1; id <= 2; id++)
            {
                State.Characters[id] = new(id, "test", "源主机" + id, "new-test-fixture", "explicit isolated actor fixture", []);
                State.Gameplay.Actors[id] = new() { Id = id, Generation = 1, Level = 86, Map = 100, X = 1607, Y = 2970, Skills = [],
                    Economy = new() { Cash = 1234567, ForgetTask1941 = 0, Skill3Recipes = [501, 502] },
                    Travel = new() { FightState = 1, PartyId = null, InteractionDomain = "owned-npc-only" } };
            }
            WantedLifecycleService.Import(State, FixtureData.Profiles(), source);
            if (imported) WantedWorldService.Import(State, new() { Version = 1, ProvenanceKind = "new-test-fixture", ProvenanceDescription = "explicit source-host fixture",
                Players = [new() { CharacterId = 1, CharacterGeneration = 1, Profile = Config.TestPlayerProfile, Hp = 180, ObservedLevel = 86, Experience = 100,
                    NextLevelExperience = 10000000, ExperienceObservation = "explicit test threshold", LingShiCounters = Enumerable.Range(2320, 6).ToDictionary(id => id, _ => 7L) }] }, Config);
        }
        void Save()
        {
            SaveCalls++; WantedLifecycleService.Validate(State.WantedLifecycles, State); WantedWorldService.Validate(State.WantedCombat, State, Config);
            BeforeSave?.Invoke(); Durable = JsonSerializer.SerializeToUtf8Bytes(State, BusinessStore.Json); CapturedSnapshots?.Add(Durable);
        }
        World = new(State, Config, Save, Clock);
        Service = new(State, source, Save, Clock, (min, _) => Draws.Count == 0 ? min : Draws.Dequeue(), World, Path.Combine(root, "server-business/Online/WantedCombat/DeathSources"));
        Service.ObserveHostForTest = Calls.Add;
    }
    internal void Accept()
    {
        var menu = Service.Open(1, new() { ProfileGeneration = Profile.ProfileGeneration, Revision = Profile.Revision });
        if (!menu.ScriptSucceeded || menu.Dialogue is null) throw new InvalidOperationException("fixture officer:" + menu.Code);
        var result = Service.Choose(1, new() { ProfileGeneration = Profile.ProfileGeneration, Revision = Profile.Revision, Session = menu.Dialogue.Session, DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token });
        if (!result.ScriptSucceeded || Profile.Tasks[1100] != 1) throw new InvalidOperationException("fixture accept:" + result.Code);
    }
    internal void Arrive()
    {
        var selected = Profile.Selection!; var actor = State.Gameplay.Actors[1]; int old = actor.Map;
        actor.Map = selected.Map; actor.X = selected.RawWorldX; actor.Y = selected.RawWorldY; actor.Revision++;
        Service.ObserveAuthoritativeMap(1, old);
        if (State.WantedCombat is not null && Profile.Stage != "world-active") throw new InvalidOperationException("fixture spawn:" + Profile.ResultCode + ";pending=" + Profile.PendingEffect);
    }
    internal WantedCombatTargetRequest Request(StoredWantedEntity e)
    {
        var snapshot = World.Snapshot(1); return new() { ProfileGeneration = snapshot.ProfileGeneration, ProfileRevision = snapshot.ProfileRevision, CombatRevision = snapshot.CombatRevision, EntityId = e.EntityId, EntityGeneration = e.EntityGeneration };
    }
    internal WantedCombatChooseRequest Choice(WantedCombatReply menu) => new() { ProfileGeneration = menu.Snapshot!.ProfileGeneration, ProfileRevision = menu.Snapshot.ProfileRevision,
        CombatRevision = menu.Snapshot.CombatRevision, EntityId = Main.EntityId, EntityGeneration = Main.EntityGeneration, Session = menu.Dialogue!.Session,
        DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token };
    internal void StartFight()
    {
        Draws.Enqueue(1); var menu = Service.OpenTarget(1, Request(Main)); if (!menu.Accepted) throw new InvalidOperationException("fixture target:" + menu.Code);
        var result = Service.ChooseTarget(1, Choice(menu)); if (!result.Accepted || Main.Status != "fighting") throw new InvalidOperationException("fixture fight:" + result.Code);
    }
    internal void Kill(StoredWantedEntity entity)
    {
        for (int attempt = 0; attempt < 100 && World.RequireNpc(1, entity.EntityId).Hp > 0; attempt++)
        {
            var result = World.Attack(1, Request(World.RequireNpc(1, entity.EntityId)));
            if (!result.Accepted) throw new InvalidOperationException("fixture attack:" + result.Code);
            Clock.Now += TimeSpan.FromMilliseconds(Config.Policy.PlayerCooldownMilliseconds);
        }
        if (World.RequireNpc(1, entity.EntityId).Status != "dead") throw new InvalidOperationException("fixture could not kill");
    }
    public void Dispose() => Service.Dispose();
}
internal sealed class TestClock : TimeProvider
{
    internal DateTimeOffset Now = new(2026, 10, 6, 12, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => Now;
}
