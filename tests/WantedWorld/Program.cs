using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

if (args.Length != 1) throw new ArgumentException("usage: WantedWorld.Tests repository-root");
string root = Path.GetFullPath(args[0]);
var config = WantedCombatProfiles.Load(Path.Combine(root, "config/wanted-combat-v1.json"));
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance); var gbk = Encoding.GetEncoding(936);
int assertions = 0;
void Check(bool condition, string label) { assertions++; if (!condition) throw new Exception("wanted_world:" + label); }
void Throws<T>(Action action, string label) where T : Exception
{ assertions++; try { action(); } catch (T) { return; } throw new Exception("wanted_world_missing_rejection:" + label); }
byte[] Bytes(OnlineState state) => JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json);
OnlineState Reload(byte[] bytes) => JsonSerializer.Deserialize<OnlineState>(bytes, BusinessStore.Json)!;
OnlineState Base()
{
    var state = new OnlineState();
    for (uint id = 1; id <= 2; id++)
    {
        state.Characters[id] = new(id, "fixture", "世界测试" + id, "new-test-fixture", "explicit test-only owner", []);
        state.Gameplay.Actors[id] = new() { Id = id, Generation = 1, Level = 70, Map = 100, X = 100, Y = 100, Skills = [] };
        state.WantedLifecycles[id] = new()
        {
            CharacterId = id, CharacterGeneration = 1, ProfileGeneration = 1, Revision = 1,
            Tasks = WantedTaskAccess.LifecycleIds.ToDictionary(key => key, key => key == 1100 ? 1L : 0L),
            Region600 = new() { RegistrationId = Guid.NewGuid().ToString("N"), State = "fired" }
        };
    }
    return state;
}
ImportedWantedCombatPlayer Input(uint id = 1) => new()
{
    CharacterId = id, CharacterGeneration = 1, Profile = config.TestPlayerProfile, Hp = 180,
    ObservedLevel = 70, Experience = 100, NextLevelExperience = 10_000_000,
    ExperienceObservation = "Explicit trusted isolated test fixture, no inferred original curve",
    LingShiCounters = Enumerable.Range(2320, 6).ToDictionary(key => key, _ => 0L)
};
TrustedWantedCombatImport Grant(params ImportedWantedCombatPlayer[] players) => new()
{ Version = 1, ProvenanceKind = "new-test-fixture", ProvenanceDescription = "explicit NEW owner fixture", Players = players.ToList() };
OnlineState Seed(Action<ImportedWantedCombatPlayer>? change = null)
{
    var state = Base(); var input = Input(); change?.Invoke(input);
    WantedWorldService.Import(state, Grant(input, Input(2)), config);
    foreach (var player in state.WantedCombat!.Players.Values) { player.AttackRng = 0x12345678; player.ProbabilityRng = 42; }
    return state;
}
List<WantedCreationArgument> Arguments(string template = "杀手70", int count = 1, int x = 100, string name = "杀手测试") =>
    [WantedCreationArgument.Text(gbk.GetBytes(template)), WantedCreationArgument.Text(gbk.GetBytes(name)),
        WantedCreationArgument.Int(100), WantedCreationArgument.Int(x), WantedCreationArgument.Int(100),
        WantedCreationArgument.Int(-1), WantedCreationArgument.Int(count), WantedCreationArgument.Int(1), WantedCreationArgument.Int(count == 1 ? 450 : 200)];
int Spawn(WantedWorldService world, OnlineState state, int template = 1036)
{
    var p = state.WantedLifecycles[1];
    int id = world.SpawnPrimary(1, p.ProfileGeneration, p.Region600!.RegistrationId, template, "杀手测试", 100, 100, 100, Arguments("杀手" + (template - 966)));
    world.SetNpcLifeTime(1, id, 600); world.SetNpcScript(1, id, WantedWorldService.TalkScript); p.Tasks[1105] = id;
    return id;
}
void Fight(WantedWorldService world, int id) { world.SetNpcScript(1, id, WantedDeathSource.Script); world.EnableFighting(1, id); }
WantedCombatTargetRequest Request(WantedWorldService world, int id)
{
    var snapshot = world.Snapshot(1); var e = world.RequireNpc(1, id);
    return new() { ProfileGeneration = snapshot.ProfileGeneration, ProfileRevision = snapshot.ProfileRevision,
        CombatRevision = snapshot.CombatRevision, EntityId = id, EntityGeneration = e.EntityGeneration };
}
void Kill(WantedWorldService world, OnlineState state, Clock clock, int id)
{
    for (int i = 0; i < 100 && world.RequireNpc(1, id).Hp > 0; i++)
    {
        Check(world.Attack(1, Request(world, id)).Accepted, "valid owner strike admitted");
        clock.Now += TimeSpan.FromMilliseconds(config.Policy.PlayerCooldownMilliseconds);
    }
    Check(world.RequireNpc(1, id).Status == "dead", "server arithmetic actually kills target");
}

{
    var state = Base(); var world = new WantedWorldService(state, config, () => { }, new Clock());
    Check(world.Snapshot(1).Player is null && world.Snapshot(1).Entities.Count == 0, "missing import remains unknown");
    Throws<InvalidOperationException>(() => Spawn(world, state), "no test fixture fallback");
    Check(state.WantedCombat is null, "rejected unknown player has no effect");
}
foreach (var mutate in new Action<ImportedWantedCombatPlayer>[]
    { p => p.Profile = null!, p => p.Hp = 181, p => p.Hp = -1, p => p.CharacterGeneration = 2,
      p => p.ObservedLevel = 69, p => p.Experience = -1, p => p.NextLevelExperience = 100,
      p => p.ExperienceObservation = "", p => p.LingShiCounters.Remove(2320), p => p.LingShiCounters[2326] = 0,
      p => p.LingShiCounters[2321] = -1, p => p.LingShiCounters[2325] = (long)int.MaxValue + 1 })
{
    var state = Base(); var entry = Input(); mutate(entry); byte[] before = Bytes(state);
    Throws<InvalidDataException>(() => WantedWorldService.Import(state, Grant(entry), config), "strict explicit player import");
    Check(Bytes(state).SequenceEqual(before), "rejected import is atomic");
}
{
    var state = Seed(); byte[] before = Bytes(state);
    Throws<InvalidDataException>(() => WantedWorldService.Import(state, Grant(Input()), config), "no player overwrite");
    Check(Bytes(state).SequenceEqual(before), "duplicate import is atomic");
}
{
    var state = Seed(p => p.NextLevelExperience = 100 + 70 * 70 * 12); var world = new WantedWorldService(state, config, () => { }, new Clock());
    byte[] before = Bytes(state);
    Throws<InvalidOperationException>(() => Spawn(world, state), "exact next-level threshold rejected before spawn");
    Check(Bytes(state).SequenceEqual(before), "unsupported level gain has no creation effect");
}
foreach (int extremeLevel in new[] { 15000, int.MaxValue })
{
    var state = Base(); state.Gameplay.Actors[1].Level = extremeLevel; var input = Input();
    input.ObservedLevel = extremeLevel; input.NextLevelExperience = long.MaxValue;
    WantedWorldService.Import(state, Grant(input), config); var world = new WantedWorldService(state, config, () => { }, new Clock());
    byte[] before = Bytes(state);
    Throws<InvalidOperationException>(() => Spawn(world, state), "unsupported source EXP amount rejected before multiplication or effects");
    Check(Bytes(state).SequenceEqual(before), "extreme imported level refusal preserves all bytes");
}
{
    var state = Seed(); var clock = new Clock(); List<byte[]> saves = [];
    var world = new WantedWorldService(state, config, () => saves.Add(Bytes(state)), clock);
    int id = Spawn(world, state); var e = world.RequireNpc(1, id);
    var reserved = Reload(saves[0]); var committed = Reload(saves[1]);
    Check(reserved.WantedCombat!.NextEntityId == 2 && reserved.WantedCombat.Entities.Count == 0, "identity reserved in earlier durable snapshot");
    Check(committed.WantedCombat!.Entities[id].EntityGeneration > 0, "real entity saved before positive index returned");
    Check(e.CreationArguments.SequenceEqual(Arguments()) && e.TemplateId == 1036, "all nine source arguments retained as provenance");
    Check(e.Hp == config.RequireMonster(1036).Stats.MaxHp && world.Snapshot(1).Entities.Single().CanTalk, "main starts with actual HP and talk");
    Check(world.Snapshot(1).Entities.Single().Kind == "main" && world.Snapshot(1).Player!.ExperiencePolicy == "explicit-known-no-level-change-v1", "locked client vocabulary agrees");
    Check(world.Snapshot(2).Entities.Count == 0, "other owner receives no entities");
    Throws<InvalidOperationException>(() => world.RequireEntity(2, id, e.EntityGeneration), "other owner cannot address NPC");
    Throws<InvalidOperationException>(() => world.RequireEntity(1, id, e.EntityGeneration + 1), "generation fence");
    Check(!world.Attack(1, Request(world, id)).Accepted, "talk NPC cannot be attacked");
    Throws<InvalidOperationException>(() => Spawn(world, state), "source create cannot replay for same encounter");
    Fight(world, id);
    var request = Request(world, id); var attack = world.Attack(1, request);
    Check(attack.Accepted && attack.Events.Count == 1 && attack.Events[0].Kind is "attack" or "miss", "one authoritative strike event");
    var strike = attack.Events[0];
    Check(strike.Damage == strike.HpBefore - strike.HpAfter && strike.Hit == (strike.Kind == "attack"), "actual damage and hit indicator");
    Throws<InvalidOperationException>(() => world.Attack(1, request), "old combat revision rejects replay");
    Check(world.Attack(1, Request(world, id)).Code == "wanted_attack_cooldown", "server clock cooldown");
    clock.Now += TimeSpan.FromMilliseconds(600);
    state.Gameplay.Actors[1].Map = 101;
    Check(world.Attack(1, Request(world, id)).Code == "wanted_combat_target_out_of_range", "real map gate");
    state.Gameplay.Actors[1].Map = 100; state.Gameplay.Actors[1].X = 10000;
    Check(world.Attack(1, Request(world, id)).Code == "wanted_combat_target_out_of_range", "real raw coordinate radius gate");
    state.Gameplay.Actors[1].X = 100;
    Check(world.Snapshot(1).Entities.Single().CanAttack, "restored actual position allows combat");
}
// Source save failures retain their effects; NEW HP/RNG proposal failures are discarded together.
{
    var state = Seed(); var clock = new Clock(); var world = new WantedWorldService(state, config, () => { }, clock);
    int id = Spawn(world, state); Fight(world, id); world.Tick(new HashSet<uint> { 1 });
    state.WantedLifecycles[1].RecoveryBlocked = true; clock.Now += TimeSpan.FromSeconds(2);
    Check(!world.Snapshot(1).Entities.Single().CanAttack && world.Attack(1, Request(world, id)).Code == "wanted_combat_source_recovery_blocked", "blocked source prefix advertises no usable attack");
    int hp = state.WantedCombat!.Players[1].Hp; Check(world.Tick(new HashSet<uint> { 1 }).Count == 0 && state.WantedCombat.Players[1].Hp == hp, "blocked source prefix suspends NPC attacks");
    state.WantedLifecycles[1].RecoveryBlocked = false;
    state.WantedCombat.Players[1].NextLevelExperience = state.WantedCombat.Players[1].Experience + 70 * 70 * 12;
    Check(!world.Snapshot(1).Entities.Single().CanAttack, "unknown level advancement disables attack capability before packet");
}
{
    var state = Seed(); state.WantedCombat!.NextEntityId = (long)int.MaxValue - 10;
    var world = new WantedWorldService(state, config, () => { }, new Clock()); Spawn(world, state);
    var second = state.WantedLifecycles[2]; long next = state.WantedCombat.NextEntityId;
    Throws<InvalidOperationException>(() => world.RequirePrimarySpawnAdmission(2, second.ProfileGeneration, second.Region600!.RegistrationId, 1036), "future companion ID range protected from another owner");
    Check(state.WantedCombat.NextEntityId == next && WantedWorldService.SnapshotReserveBytes(state) == WantedWorldService.PrimaryDeathReserveBytes, "failed admission preserves identities and complete death byte reserve");
}
foreach (int failAt in new[] { 1, 2 })
{
    var state = Seed(); var clock = new Clock(); int saves = 0; bool fail = true; byte[]? durable = null;
    var world = new WantedWorldService(state, config, () => { if (++saves == failAt && fail) throw new IOException("injected"); durable = Bytes(state); }, clock);
    Throws<IOException>(() => Spawn(world, state), "source create persistence failure");
    Check(!world.IsSaved && state.WantedCombat!.NextEntityId == 2, "identity remains burned in dirty source state");
    Check(state.WantedCombat!.Entities.Count == (failAt == 1 ? 0 : 1), "source partial effect retained exactly");
    fail = false; Check(world.RetrySave() && durable is not null, "same effects become durable without source replay");
    var reload = Reload(durable!); var restarted = new WantedWorldService(reload, config, () => { }, clock);
    if (failAt == 1) Check(Spawn(restarted, reload) == 2, "burned ID never reused after restart");
    else Throws<InvalidOperationException>(() => Spawn(restarted, reload), "committed partial primary cannot replay");
}
{
    var state = Seed(); var clock = new Clock(); bool fail = false;
    var world = new WantedWorldService(state, config, () => { if (fail) throw new IOException("injected"); }, clock);
    int id = Spawn(world, state); Fight(world, id); byte[] before = Bytes(state); fail = true;
    var result = world.Attack(1, Request(world, id));
    Check(!result.Accepted && result.Code == "wanted_combat_save_failed" && result.Events.Count == 0, "failed strike exposes no success event");
    Check(Bytes(state).SequenceEqual(before), "HP RNG cooldown and revision roll back together");
    fail = false; Check(world.RetrySave(), "failed strike persistence recovered");
    Check(world.Attack(1, Request(world, id)).Accepted, "retry starts from original strike state");
}
{
    var state = Seed(); var clock = new Clock(); var world = new WantedWorldService(state, config, () => { }, clock);
    int id = Spawn(world, state); Fight(world, id);
    int hp = state.WantedCombat!.Players[1].Hp;
    clock.Now += TimeSpan.FromSeconds(10); Check(world.Tick(new HashSet<uint>()).Count == 0, "no offline attacks");
    Check(world.Tick(new HashSet<uint> { 1 }).Count == 0, "reconnect does not catch up");
    clock.Now += TimeSpan.FromMilliseconds(config.Policy.NpcCadenceMilliseconds - 1);
    Check(world.Tick(new HashSet<uint> { 1 }).Count == 0, "online grace before cadence");
    clock.Now += TimeSpan.FromMilliseconds(1);
    Check(world.Tick(new HashSet<uint> { 1 }).SequenceEqual(new uint[] { 1 }), "one due NPC action online");
    Check(world.Events(1).Last().Actor == "target" && world.Events(1).Last().Target == "player", "real player HP target");
    Check(world.Tick(new HashSet<uint> { 1 }).Count == 0, "no repeated same-time NPC attack");
    int count = world.Events(1).Count;
    clock.Now += TimeSpan.FromSeconds(30); world.Tick(new HashSet<uint> { 1 });
    Check(world.Events(1).Count == count + 1, "late tick gives one attack and no backlog");
    state.WantedLifecycles[1].Region600!.RegistrationId = Guid.NewGuid().ToString("N");
    clock.Now += TimeSpan.FromSeconds(2);
    Check(world.Tick(new HashSet<uint> { 1 }).Count == 0 && world.RequireNpc(1, id).Status == "fighting", "new registration suspends old entity until original TTL");
    Check(!world.Attack(1, Request(world, id)).Accepted, "old lineage cannot grant kill rights");
    clock.Now += TimeSpan.FromSeconds(600);
    Check(world.Tick(new HashSet<uint>()).SequenceEqual(new uint[] { 1 }) && world.RequireNpc(1, id).Status == "expired", "TTL progresses offline");
    Check(world.PendingDeaths(1).Count == 0, "expiry never fabricates a death callback");
}
{
    var state = Seed(p => p.Hp = 1); var clock = new Clock(); var world = new WantedWorldService(state, config, () => { }, clock);
    int id = Spawn(world, state); Fight(world, id); world.Tick(new HashSet<uint> { 1 });
    for (int i = 0; i < 100 && state.WantedCombat!.Players[1].Hp > 0; i++)
    { clock.Now += TimeSpan.FromMilliseconds(1500); world.Tick(new HashSet<uint> { 1 }); }
    Check(state.WantedCombat!.Players[1].Hp == 0 && state.WantedCombat.Players[1].Status == "downed", "zero HP persists explicit downed state");
    Check(world.Attack(1, Request(world, id)).Code == "wanted_combat_player_downed", "downed owner cannot attack");
    clock.Now += TimeSpan.FromSeconds(10); Check(world.Tick(new HashSet<uint> { 1 }).Count == 0, "downed owner gets no extra attacks");
    Check(new WantedWorldService(Reload(Bytes(state)), config, () => { }, clock).Snapshot(1).Player!.Hp == 0, "no restart resurrection");
}
{
    var state = Seed(); var clock = new Clock(); var world = new WantedWorldService(state, config, () => { }, clock);
    int id = Spawn(world, state); Fight(world, id); Kill(world, state, clock, id);
    var e = world.RequireNpc(1, id); var receipt = world.PendingDeaths(1).Single();
    Check(receipt.SourceScript == WantedDeathSource.Script && receipt.EntityId == id, "death preserves source and real index");
    string operation = Guid.NewGuid().ToString("N"); world.BeginDeath(1, id, e.EntityGeneration, operation);
    Check(world.PendingDeaths(1).Count == 0 && receipt.SourceOperationId == operation, "one durable dispatch reservation");
    Throws<InvalidOperationException>(() => world.BeginDeath(1, id, e.EntityGeneration), "same death cannot run twice");
    var restarted = new WantedWorldService(Reload(Bytes(state)), config, () => { }, clock);
    Check(restarted.PendingDeaths(1).Count == 0, "interrupted callback never reruns after restart");
    world.SetNpcLifeTime(1, id, 0); world.SetNpcScript(1, id, "");
    Check(world.RequireNpc(1, id).Death == receipt && receipt.SourceScript == WantedDeathSource.Script, "source cleanup preserves immutable death context");
    state.WantedLifecycles[1].Tasks[1100] = 2;
    long before = world.GetExperience(1); world.ModifyExperience(1, 70d * 70 * 12);
    Check(world.GetExperience(1) == before + 70 * 70 * 12 && state.Gameplay.Actors[1].Level == 70, "real non-crossing experience committed before subsequent level read");
    world.SetLingShi(1, 2323, 1); Check(world.GetLingShi(1, 2323) == 1, "explicit actual spirit counter");
    Throws<InvalidOperationException>(() => world.GetLingShi(1, 2326), "unknown counter not zero");
    var p = state.WantedLifecycles[1];
    var companions = world.SpawnCompanions(1, p.ProfileGeneration, p.Region600!.RegistrationId, 1006, "杀手同伴", 100, 100, 100, 3, Arguments("杀手同伴70", 3, name: "杀手同伴"));
    Check(companions.Count == 3 && companions.Distinct().Count() == 3 && companions.All(n => world.RequireNpc(1, n).Kind == "companion"), "all returned companions actually exist");
    foreach (int companion in companions) { world.SetNpcScript(1, companion, WantedDeathSource.CompanionScript); world.SetNpcLifeTime(1, companion, 600); }
    Check(companions.All(n => world.RequireNpc(1, n).Status == "fighting"), "source companion script enables fighting");
    Check(world.Snapshot(1).Entities.Count == 4 && world.Snapshot(1).Entities.Count(n => n.CanAttack) == 3, "companions remain valid after task two");
    Throws<InvalidOperationException>(() => world.SpawnCompanions(1, p.ProfileGeneration, p.Region600.RegistrationId, 1006, "杀手同伴", 100, 100, 100, 3, Arguments("杀手同伴70", 3, name: "杀手同伴")), "companion group creation cannot replay");
    world.CompleteDeath(1, id, e.EntityGeneration, true, "");
    Throws<InvalidOperationException>(() => world.CompleteDeath(1, id, e.EntityGeneration, true, ""), "death completion cannot replay");
    Check(world.RequireNpc(1, id).Status == "dead" && world.RequireNpc(1, id).Death!.State == "completed", "dead tombstone remains renderable");
    long experience = world.GetExperience(1); long taskState = state.WantedLifecycles[1].Tasks[1100];
    Kill(world, state, clock, companions[0]); var companionDeath = world.PendingDeaths(1).Single();
    string longOperation = new string('b', 64); world.BeginDeath(1, companionDeath.EntityId, companionDeath.EntityGeneration, longOperation);
    world.SetNpcLifeTime(1, companionDeath.EntityId, 0); world.SetNpcScript(1, companionDeath.EntityId, "");
    world.CompleteDeath(1, companionDeath.EntityId, companionDeath.EntityGeneration, true, "");
    Check(companionDeath.SourceScript == WantedDeathSource.CompanionScript && companionDeath.SourceOperationId == longOperation, "companion death captures correct source with full64hex operation");
    Check(world.GetExperience(1) == experience && state.WantedLifecycles[1].Tasks[1100] == taskState, "companion cleanup creates no task progress or experience");
    Check(world.Events(1).All(entry => entry.Kind is "spawn" or "attack" or "miss" or "death" or "source" or "expiry"), "all emitted audit kinds accepted by client");
    Check(WireJson.Encode(new WantedCombatReply { Snapshot = world.Snapshot(1), Events = world.Events(1) }).Length < FrameCodec.MaxPayload, "complete populated reply fits wire budget");
    WantedWorldService.Validate(state.WantedCombat, state, config);
}
// Source noncombat victory clears a talking NPC after task becomes two, without a fake kill.
{
    var state = Seed(); var world = new WantedWorldService(state, config, () => { }, new Clock()); int id = Spawn(world, state);
    state.WantedLifecycles[1].Tasks[1100] = 2; world.SetNpcScript(1, id, ""); world.SetNpcLifeTime(1, id, 0);
    Check(world.RequireNpc(1, id).Status == "expired" && world.PendingDeaths(1).Count == 0, "source peaceful victory cleanup has no death reward");
}
// Saved metadata is a trust boundary even when all JSON fields are present.
{
    var state = Seed(); var world = new WantedWorldService(state, config, () => { }, new Clock()); Spawn(world, state);
    long worldReserve = WantedWorldService.SnapshotReserveBytes(state);
    long lifeReserve = OnlineSnapshotCapacity.LifecycleReserveBytes(state, WantedLifecycleService.SnapshotGrowthReserveBytes);
    long protectedBytes = OnlineSnapshotCapacity.ProtectedBytes(state);
    Check(protectedBytes == OnlineSnapshotCapacity.Bytes(state) + lifeReserve + worldReserve, "shared protected bytes include both canonical and world reservation");
    int headroom = checked((int)(OnlineSnapshotCapacity.MaximumBytes - protectedBytes));
    Check(OnlineSnapshotCapacity.CanAdmit(state, headroom) && !OnlineSnapshotCapacity.CanAdmit(state, headroom + 1), "unrelated growth cannot consume one byte of world source reserve");
    int own = WantedWorldService.PrimaryDeathReserveBytes + WantedLifecycleService.SnapshotGrowthReserveBytes;
    Check(OnlineSnapshotCapacity.CanAdmit(state, headroom + own, spendingLifecycle: 1) &&
        !OnlineSnapshotCapacity.CanAdmit(state, headroom + own + 1, spendingLifecycle: 1), "owned terminal source can spend exactly its two reservations");
    Check(!OnlineSnapshotCapacity.CanAdmit(state, headroom + own, spendingLifecycle: 2), "different owner cannot spend another death reservation");
    state.WantedLifecycles[1].RecoveryBlocked = true;
    Check(WantedWorldService.SnapshotReserveBytes(state) == worldReserve, "temporarily blocked source invocation retains its world reserve");
}
{
    var state = Seed(); var clock = new Clock(); var world = new WantedWorldService(state, config, () => { }, clock);
    for (int i = 0; i < 20; i++)
    {
        state.WantedLifecycles[1].Region600!.RegistrationId = Guid.NewGuid().ToString("N");
        int id = Spawn(world, state); world.SetNpcLifeTime(1, id, 0);
        Check(id == i + 1 && world.Snapshot(1).Entities.Count == 1, "new encounter has new identity and only its own snapshot");
    }
    Check(state.WantedCombat!.Entities.Count == WantedWorldService.MaximumEntitiesPerOwner && state.WantedCombat.NextEntityId == 21,
        "bounded tombstone retirement never recycles identity counters");
    Throws<InvalidOperationException>(() => world.RequireEntity(1, 1, 1), "retired target identity stays stale");
}
{
    var state = Seed(); var clock = new Clock(); byte[] durable = Bytes(state);
    var world = new WantedWorldService(state, config, () => durable = Bytes(state), clock);
    int id = Spawn(world, state); Fight(world, id); Kill(world, state, clock, id);
    var death = world.PendingDeaths(1).Single(); world.BeginDeath(1, id, death.EntityGeneration);
    state.WantedLifecycles[1].Tasks[1100] = 2; var p = state.WantedLifecycles[1];
    var five = world.SpawnCompanions(1, p.ProfileGeneration, p.Region600!.RegistrationId, 1006, "杀手同伴", 100, 100, 100, 5, Arguments("杀手同伴70", 5, name: "杀手同伴"));
    var saved = Reload(durable);
    Check(five.Count == 5 && five.All(n => saved.WantedCombat!.Entities.ContainsKey(n)) && five.Distinct().Count() == 5,
        "maximum five returned companion IDs were all durably committed first");
    foreach (int companion in five) world.SetNpcScript(1, companion, WantedDeathSource.CompanionScript);
    world.CompleteDeath(1, id, death.EntityGeneration, true, "");
    Check(five.All(n => !world.Snapshot(1).Entities.Single(e => e.EntityId == n).CanAttack), "partial companion script without actual lifetime remains unavailable");
    world.Tick(new HashSet<uint> { 1 }); clock.Now += TimeSpan.FromSeconds(2);
    Check(world.Tick(new HashSet<uint> { 1 }).Count == 0, "unknown source lifetime never creates endless NPC attacks");
}
{
    var state = Seed(); var world = new WantedWorldService(state, config, () => { }, new Clock());
    world.RecordSourceEffect(1, "TaskTip", "实际源消息");
    Check(world.Events(1).Single() is { EntityId: 0, EntityGeneration: 0, Actor: "system", Target: "system" }, "source-before-entity uses explicit system event");
    int id = Spawn(world, state); long prior = world.Snapshot(1).LastEventSequence;
    for (int i = 0; i < 100; i++) world.RecordSourceEffect(1, "Msg2Player", new string('灵', 500) + i, id);
    var events = world.Events(1);
    Check(events.Count <= 64 && WireJson.Encode(events).Length <= WantedWorldService.MaximumEventWireBytes, "source history remains bounded by count and actual wire bytes");
    Check(world.Snapshot(1).LastEventSequence == prior + 100 && events.Last().Text.EndsWith("99", StringComparison.Ordinal), "source sequence remains monotonic while oldest audit retires");
    Check(events.Zip(events.Skip(1)).All(pair => pair.Second.Sequence == pair.First.Sequence + 1), "retained source suffix is contiguous");
    Check(WireJson.Encode(new WantedCombatReply { Snapshot = world.Snapshot(1), Events = events }).Length < FrameCodec.MaxPayload, "long source messages retain complete wire envelope room");
    WantedWorldService.Validate(state.WantedCombat, state, config);
}
// Actual owner transition is significant even when no empty online-set poll occurs in between.
{
    var state = Seed(); var clock = new Clock(); var world = new WantedWorldService(state, config, () => { }, clock);
    int id = Spawn(world, state); Fight(world, id); world.Tick(new HashSet<uint> { 1 });
    clock.Now += TimeSpan.FromSeconds(2); world.Detach(1);
    byte[] before = Bytes(state);
    Check(world.Tick(new HashSet<uint> { 1 }).Count == 0 && before.SequenceEqual(Bytes(state)), "same-poll reconnect starts a new grace interval");
    clock.Now += TimeSpan.FromMilliseconds(config.Policy.NpcCadenceMilliseconds - 1);
    Check(world.Tick(new HashSet<uint> { 1 }).Count == 0, "reconnected owner receives full cadence grace");
    clock.Now += TimeSpan.FromMilliseconds(1);
    Check(world.Tick(new HashSet<uint> { 1 }).SequenceEqual(new uint[] { 1 }), "normal NPC cadence resumes after reconnect grace");
}

// Real serialized near-limit section: NPC cadence must not consume a reserved death suffix,
// nor throw out of the host timer when an older crowded snapshot has no ordinary growth room.
foreach (bool protectedLimit in new[] { true, false })
{
    var state = Seed(); var clock = new Clock(); var world = new WantedWorldService(state, config, () => { }, clock);
    int id = Spawn(world, state); Fight(world, id); world.Tick(new HashSet<uint> { 1 });
    var store = state.WantedCombat!;
    int SectionBytes() => JsonSerializer.SerializeToUtf8Bytes(store, BusinessStore.Json).Length;
    long reserve = WantedWorldService.SnapshotReserveBytes(state);
    int target = checked(WantedWorldService.MaximumBytes - (protectedLimit ? (int)reserve : 0) - 1);
    var fillers = new List<StoredWantedCombatPlayer>();
    for (uint owner = 3; SectionBytes() < target; owner++)
    {
        if (owner > 1000) throw new InvalidOperationException("near_limit_fixture_player_budget");
        state.Characters[owner] = state.Characters[2] with { Id = owner };
        state.Gameplay.Actors[owner] = new() { Id = owner, Generation = 1, Level = 70, Map = 100, X = 100, Y = 100, Skills = [] };
        var filler = JsonSerializer.Deserialize<StoredWantedCombatPlayer>(JsonSerializer.SerializeToUtf8Bytes(store.Players[2], BusinessStore.Json), BusinessStore.Json)!;
        filler.CharacterId = owner; filler.NextEventSequence = 9;
        filler.Events = Enumerable.Range(1, 8).Select(sequence => new WantedCombatEventView(sequence, "source", 0, 0, "system", "system", false, 0, 0, 0, new string('x', 2000))).ToList();
        store.Players.Add(owner, filler); fillers.Add(filler);
    }
    int excess = SectionBytes() - target;
    foreach (var filler in fillers.AsEnumerable().Reverse())
        for (int i = 0; i < filler.Events.Count && excess > 0; i++)
        {
            var entry = filler.Events[i]; int remove = Math.Min(excess, entry.Text.Length - 1);
            filler.Events[i] = entry with { Text = entry.Text[..^remove] }; excess -= remove;
        }
    Check(excess == 0 && SectionBytes() == target, "near-limit fixture uses actual serialized bytes");
    WantedWorldService.Validate(store, state, config);
    if (protectedLimit) world.RequirePrimaryDeathAdmission(1, id);
    byte[] before = Bytes(state); clock.Now += TimeSpan.FromSeconds(2);
    Check(world.Tick(new HashSet<uint> { 1 }).Count == 0 && before.SequenceEqual(Bytes(state)), "capacity-refused NPC tick preserves HP RNG schedule and all bytes");
    Check(world.IsSaved, "capacity refusal does not misreport persistence failure");
    if (protectedLimit) { world.RequirePrimaryDeathAdmission(1, id); Check(true, "NPC tick preserved previously admitted death room"); }
}

foreach (var mutate in new Action<StoredWantedCombat>[]
    { s => s.NextEntityId = 1, s => s.NextEntityGeneration = 1, s => s.Players[1].AttackRng = 0,
      s => s.Players[1].Hp = -1, s => s.Players[1].Profile = null!, s => s.Players[1].Profile = s.Players[1].Profile with { Stats = null! },
      s => s.Players[1].LingShiCounters.Remove(2320), s => s.Entities.Values.First().Profile = null!,
      s => s.Entities.Values.First().Profile = s.Entities.Values.First().Profile with { Stats = null! },
      s => s.Entities.Values.First().CreationArguments[2] = WantedCreationArgument.Int(101),
      s => s.Entities.Values.First().EntityGeneration = 0, s => s.Entities.Values.First().Status = "dead",
      s => s.Entities.Values.First().OwnerCharacterId = 99, s => s.ConfigurationRevision++ })
{
    var state = Seed(); var world = new WantedWorldService(state, config, () => { }, new Clock()); Spawn(world, state);
    mutate(state.WantedCombat!);
    Throws<InvalidDataException>(() => WantedWorldService.Validate(state.WantedCombat, state, config), "malformed store fails closed");
}
Console.WriteLine(JsonSerializer.Serialize(new { passed = true, assertions, mode = "NEW owned world combat; no original GS execution", configurationSha256 = config.Sha256 }));

sealed class Clock : TimeProvider
{
    internal DateTimeOffset Now = new(2026, 10, 6, 12, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => Now;
}
