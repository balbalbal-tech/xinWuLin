using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessHost.WantedRecovery;
using Jianxia2.Shared;
using Jianxia2.BusinessScripts;

if (args.Length != 3) throw new ArgumentException("usage: WantedRecovery.Tests repo-root maps-package result-path");
string root = Path.GetFullPath(args[0]), maps = Path.GetFullPath(args[1]), resultPath = Path.GetFullPath(args[2]);
string data = Path.Combine(root, "server-business/Online/WantedQuest"), scripts = Path.Combine(root, "server-business/ModernLua/data/npc-learning");
string config = Path.Combine(root, "config/wanted-combat-v1.json"), death = Path.Combine(root, "server-business/Online/WantedCombat/DeathSources");
var profiles = WantedCombatProfiles.Load(config); var clock = new Clock();
string temp = Path.Combine(Path.GetTempPath(), "wanted-recovery-unit-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(temp);
int assertions = 0; List<string> checks = []; List<object> capacityEvidence = [];
void Check(bool value, string label) { assertions++; if (!value) { Console.Error.WriteLine("FAILED: " + label); throw new InvalidOperationException(label); } }
void Reject(Action action, string label) { assertions++; try { action(); } catch (InvalidDataException) { return; } throw new Exception(label); }
string Seed(string name, bool lifecycle = true, bool combat = true, int hp = 1)
{
    string path = Path.Combine(temp, name); using var store = new BusinessStore(path, WantedLifecycleWorlds.All);
    foreach (string account in new[] { "lifecycleqa", "lifecycleqb" }) { var password = PasswordCredentials.Create("isolated-test-only"); store.State.Accounts.Add(account, new() { Username = account, Salt = password.Salt, PasswordHash = password.Hash }); } store.Save();
    store.Import(FixtureData.Characters());
    if (lifecycle) store.ImportWantedLifecycle(FixtureData.Profiles(), data);
    if (combat) store.ImportWantedCombat(new() { Version = 1, ProvenanceKind = "new-test-fixture", ProvenanceDescription = "Explicit unit-only known HP/EXP fixture; TCP suite proves actual downing",
        Players = [new() { CharacterId = 1, CharacterGeneration = 1, Profile = profiles.TestPlayerProfile, Hp = hp, ObservedLevel = 86, Experience = 321, NextLevelExperience = 10000000,
            ExperienceObservation = "Explicit fixture known threshold", LingShiCounters = Enumerable.Range(2320, 6).ToDictionary(id => id, _ => 7L) }] }, profiles);
    return path;
}
BusinessServer Server(string path, bool enabled = true) => new(new(scripts, path, maps, 0, WantedLifecycleRoot: data, WantedCombatConfig: config, WantedDeathSourceRoot: death, WantedRecoveryEnabled: enabled), clock);
WantedLifecycleReply Accept(BusinessServer server)
{
    var p = server.Store.State.WantedLifecycles[1]; server.WantedLifecycle!.RandomForTest = (min, max) => min;
    var menu = server.WantedLifecycle.Open(1, new() { ProfileGeneration = p.ProfileGeneration, Revision = p.Revision });
    Check(menu.ScriptSucceeded && menu.Dialogue is not null, "real officer menu: " + menu.Code);
    var accepted = server.WantedLifecycle.Choose(1, new() { ProfileGeneration = p.ProfileGeneration, Revision = p.Revision,
        Session = menu.Dialogue!.Session, DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token });
    Check(accepted.ScriptSucceeded && accepted.State!.Tasks[1100] == 1, "real acceptance: " + accepted.Code); return accepted;
}
void DownForUnit(BusinessServer server)
{
    // Deliberately direct isolated unit setup. The separate TCP suite uses actual strikes.
    var p = server.Store.State.WantedCombat!.Players[1]; p.Hp = 0; p.Status = "downed"; p.Revision++;
    p.NextPlayerAttackUtc = clock.Now.AddMinutes(1); server.Store.Save();
}
WantedRecoveryRequest Request(WantedRecoveryReply state) => new() { ProfileGeneration = state.State!.ProfileGeneration, Revision = state.State.Revision,
    LifecycleRevision = state.State.LifecycleRevision, CombatRevision = state.State.CombatRevision, ActorRevision = state.State.ActorRevision };
try
{
    {
        await using var server = Server(Seed("unknown-no-profile", lifecycle: false)); var reply = server.WantedRecovery!.State(1);
        Check(reply.State is null && reply.Lifecycle is null && reply.Combat is null && reply.Actor is not null, "unknown lifecycle coherent envelope");
        checks.Add("old no-profile envelope stays Unknown");
    }
    {
        await using var server = Server(Seed("unknown-combat", combat: false)); var reply = server.WantedRecovery!.State(1);
        Check(reply.State is { CanRecover: false, AvailabilityCode: "wanted_recovery_combat_unknown", TrustedReturnPoint: null }, "no invented combat defaults");
    }
    {
        await using var server = Server(Seed("old-downed", hp: 0)); Accept(server); var reply = server.WantedRecovery!.State(1);
        Check(reply.State is { CanRecover: false, TrustedReturnPoint: null }, "already downed acceptance never manufactures historical point");
    }
    {
        string path = Seed("legacy-acceptance");
        await using (var server = Server(path, enabled: false)) { Accept(server); DownForUnit(server); }
        await using (var server = Server(path)) Check(server.WantedRecovery!.State(1).State is { TrustedReturnPoint: null, CanRecover: false }, "old successful acceptance not retroactively captured");
        checks.Add("known alive future safe acceptance required; legacy and downed point stays Unknown");
    }
    foreach (long reputation in new long[] { -3, 0, 1, 2, 7 })
    {
        await using var server = Server(Seed("penalty-" + reputation)); Accept(server);
        var lifecycle = server.Store.State.WantedLifecycles[1]; lifecycle.Reputation = reputation; DownForUnit(server);
        var state = server.WantedRecovery!.State(1); Check(state.State!.CanRecover && state.State.TrustedReturnPoint is not null, "safe acceptance point available");
        long cash = server.Store.State.Gameplay.Actors[1].Economy!.Cash!.Value, experience = server.Store.State.WantedCombat!.Players[1].Experience;
        var tasks = lifecycle.Tasks.ToDictionary(pair => pair.Key, pair => pair.Value); var deadline = server.Store.State.WantedCombat.Players[1].NextPlayerAttackUtc;
        var request = Request(state); var result = server.WantedRecovery.Recover(1, request);
        if (!result.Saved) { try { BusinessStore.Validate(server.Store.State); } catch (Exception ex) { Console.Error.WriteLine(ex); } Console.Error.WriteLine(JsonSerializer.Serialize(result.State)); }
        Check(result.Accepted && result.Saved && result.State is { Phase: "Completed", CancelApplied: true, CleanupApplied: true, ReturnApplied: true, HpRestored: true }, "completed NEW recovery: " + result.Code);
        Check(lifecycle.Reputation == (reputation >= 2 ? reputation - 2 : reputation >= 0 ? 0 : reputation), "exact source reputation floor");
        Check(lifecycle.Tasks[1100] == 0 && lifecycle.Tasks[1107] == 0 && lifecycle.Inventory.Items.All(i => i.Particular != 338), "source task and warrant cancellation");
        Check(result.Combat!.Player!.Hp == result.Combat.Player.MaxHp && result.Actor!.Cash == cash && result.Combat.Player.Experience == experience &&
            server.Store.State.WantedCombat.Players[1].NextPlayerAttackUtc == deadline, "full known HP no cash/EXP/cooldown changes");
        Check(tasks.All(pair => pair.Key is 1100 or 1107 || lifecycle.Tasks[pair.Key] == pair.Value), "source timestamps untouched");
        Check(result.Actor!.GsMap == 100 && result.Actor.X == 1607 && result.Actor.Y == 2970 && result.Actor.FightState == 0 && server.Npc.WorldMemberships().Single(w => w.Map == 100).Actors.Contains(1), "held safe return and peace mode");
        long revision = lifecycle.Revision; var duplicate = server.WantedRecovery.Recover(1, request);
        Check(duplicate.Accepted && duplicate.Saved && lifecycle.Revision == revision && lifecycle.Reputation == result.Lifecycle!.Reputation, "duplicate request never repeats penalty");
    }
    checks.Add("source cancellation reputation -3/0/1/2/7, cash and prior XP retained, exact cooldowns, full known HP, duplicate receipt");
    {
        await using var server = Server(Seed("unsafe-next")); Accept(server); string first = server.Store.State.WantedRecoveries[1].ReturnPoint!.AcceptanceOperationId;
        clock.Now += TimeSpan.FromSeconds(1900); server.WantedLifecycle!.TickDue();
        Check(server.SetPositionFromServer(1, 100, 1608, 2970).ScriptSucceeded, "controlled unit unsafe location"); Accept(server);
        Check(server.Store.State.WantedRecoveries[1].ReturnPoint is null && server.Store.State.WantedLifecycles[1].OperationId != first, "unsafe fresh acceptance clears stale checkpoint");
        DownForUnit(server); Check(!server.WantedRecovery!.State(1).State!.CanRecover, "unsafe later assignment cannot recover to older point");
        checks.Add("unsafe later acceptance invalidates older checkpoint");
    }
    {
        string path = Seed("failed-next"); await using var server = Server(path); Accept(server);
        Check(server.Store.State.WantedRecoveries[1].ReturnPoint is not null, "prior genuine capture exists");
        clock.Now += TimeSpan.FromSeconds(1900); server.WantedLifecycle!.TickDue();
        var p = server.Store.State.WantedLifecycles[1];
        var menu = server.WantedLifecycle.Open(1, new() { ProfileGeneration = p.ProfileGeneration, Revision = p.Revision });
        server.WantedLifecycle.ObserveHostForTest = call => { if (call.Name == "random") throw new InvalidOperationException("new acceptance fails before activation"); };
        var result = server.WantedLifecycle.Choose(1, new() { ProfileGeneration = p.ProfileGeneration, Revision = p.Revision,
            Session = menu.Dialogue!.Session, DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token });
        var disk = JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(path, "business-world.json")), BusinessStore.Json)!;
        Check(!result.ScriptSucceeded && server.Store.State.WantedRecoveries[1].ReturnPoint is null && disk.WantedRecoveries[1].ReturnPoint is null,
            "failed new acceptance atomically invalidates prior durable capture");
        server.WantedLifecycle.ObserveHostForTest = null;
        checks.Add("failed new source acceptance destroys stale captured point durably");
    }
    {
        string path = Seed("capture-commit-failure"); await using var server = Server(path);
        bool fail = true;
        server.Store.BeforeReplace = () => { var p = server.Store.State.WantedLifecycles[1]; if (fail && p.ScriptSucceeded && p.Tasks[1100] == 1 && p.PendingEntry.Length == 0) throw new IOException("final acceptance commit fails"); };
        var result = Accept(server);
        var disk = JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(path, "business-world.json")), BusinessStore.Json)!;
        Check(result.ScriptSucceeded && !result.Saved && server.Store.State.WantedRecoveries[1].ReturnPoint is not null && disk.WantedRecoveries[1].ReturnPoint is null,
            "checkpoint is captured only together with successful final source state");
        Check(!server.WantedRecovery!.State(1).Saved, "capture failed-save aggregate barrier");
        fail = false; server.Store.BeforeReplace = null; Check(server.WantedRecovery.Checkpoint(), "commit exact successful capture without source rerun");
        checks.Add("successful acceptance capture shares final source commit and dirty barrier");
    }
    {
        string path = Seed("interrupted-source");
        await using (var server = Server(path))
        {
            Accept(server); DownForUnit(server); int punish = 0;
            server.WantedLifecycle!.ObserveHostForTest = call => { if (call.Name == "ModifyReputation") { punish++; throw new InvalidOperationException("explicit source fault before reputation effect"); } };
            var request = Request(server.WantedRecovery!.State(1)); var result = server.WantedRecovery.Recover(1, request);
            Check(result.State is { Phase: "Blocked", CancelApplied: false, HpRestored: false } && result.Lifecycle!.Tasks[1100] == 0 && result.Lifecycle.Reputation == 7, "durable cancellation prefix blocked: " + result.Code);
            server.WantedLifecycle.ObserveHostForTest = null; server.WantedRecovery.Recover(1, request); server.WantedRecovery.ResumePending();
            Check(punish == 1 && server.Store.State.WantedCombat!.Players[1].Hp == 0 && server.Store.State.WantedLifecycles[1].Reputation == 7, "no source replay after task0 partial");
        }
        await using (var server = Server(path)) { server.WantedRecovery!.ResumePending(); Check(server.WantedRecovery.State(1).State!.Phase == "Blocked" && server.Store.State.WantedCombat!.Players[1].Hp == 0, "blocked source prefix survives restart"); }
        checks.Add("interrupted source prefix survives restart and never reexecutes source");
    }
    foreach (string phase in new[] { "Reserved", "Cancelling", "Cancelled", "Cleaned", "Returned", "Completed" })
    {
        await using var server = Server(Seed("phase-" + phase)); Accept(server); DownForUnit(server);
        var request = Request(server.WantedRecovery!.State(1)); server.WantedRecovery.BeforePhaseForTest = current => { if (current == phase) throw new IOException("controlled phase fault"); };
        var result = server.WantedRecovery.Recover(1, request); Check(result.Accepted && !result.Saved, "phase failure truthful save " + phase);
        Check(result.State!.HpRestored == (phase == "Completed") && result.State.ReturnApplied == (phase is "Returned" or "Completed"), "phase exact visible prefix " + phase);
        server.WantedRecovery.BeforePhaseForTest = null; Check(server.WantedRecovery.Checkpoint(), "phase checkpoint " + phase); server.WantedRecovery.ResumePending();
        var final = server.WantedRecovery.State(1); Check(final.Saved && final.State!.Phase == "Completed" && final.Combat!.Player!.Hp == final.Combat.Player.MaxHp && server.Store.State.WantedLifecycles[1].Reputation == 5, "phase resumed once " + phase + ":" + final.Code);
    }
    checks.Add("all six NEW phase persistence failures retain truthful prefix and resume once");
    {
        await using var server = Server(Seed("enabled-ordinary-movement-retry")); Accept(server); await server.StartAsync();
        var selection = server.Store.State.WantedLifecycles[1].Selection!;
        bool fail = true; server.Npc.BeforeSave = () => { if (fail) throw new IOException("ordinary movement failure before combined store"); };
        var moved = server.SetPositionFromServer(1, selection.Map, selection.RawWorldX, selection.RawWorldY);
        Check(moved.ScriptSucceeded && !moved.Saved && server.Store.State.WantedMapEntries.ContainsKey(1), "enabled ordinary movement captures failed pre-store receipt");
        fail = false; server.Npc.BeforeSave = null;
        for (int tick = 0; server.Store.State.WantedLifecycles[1].Stage != "world-active"; tick++)
        { Check(tick < 60, "enabled healthy scheduler retries ordinary movement"); await Task.Delay(50); }
        Check(server.Npc.IsSaved && server.Store.State.WantedMapEntries.Count == 0 && server.Store.State.WantedCombat!.Entities.Count == 1 &&
            server.Store.State.WantedRecoveries[1].Receipt is null && server.Store.State.WantedCombat.Players[1].Hp == 1,
            "enabled no-recovery journal does not starve ordinary arrival replay");
        checks.Add("recovery-enabled healthy scheduler checkpoints ordinary pre-store movement failure and dispatches arrival");
    }
    {
        await using var server = Server(Seed("pending-arrival")); Accept(server);
        var selection = server.Store.State.WantedLifecycles[1].Selection!;
        server.Store.BeforeReplace = () => throw new IOException("retain actual movement before arrival dispatch");
        var moved = server.SetPositionFromServer(1, selection.Map, selection.RawWorldX, selection.RawWorldY);
        Check(moved.ScriptSucceeded && !moved.Saved && server.Store.State.WantedMapEntries.ContainsKey(1), "real unsaved movement captures pending arrival");
        server.Store.BeforeReplace = null; DownForUnit(server); Check(server.WantedRecovery!.Checkpoint(), "pending actual arrival prefix saved");
        var pending = server.WantedRecovery.State(1); byte[] before = JsonSerializer.SerializeToUtf8Bytes(server.Store.State, BusinessStore.Json);
        var denied = server.WantedRecovery.Recover(1, Request(pending));
        Check(!denied.Accepted && denied.Code == "wanted_recovery_combat_busy" && pending.State is { CanRecover: false } &&
            before.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(server.Store.State, BusinessStore.Json)), "pending actual arrival cannot be overtaken by manual cancellation");
        checks.Add("actual undelivered map-arrival receipt blocks recovery without mutation");
    }
    {
        await using var server = Server(Seed("bounds")); Accept(server); DownForUnit(server);
        var state = server.Store.State; var p = state.WantedRecoveries[1]; var point = p.ReturnPoint!;
        point.Map++; Reject(() => BusinessStore.Validate(state), "reject forged map"); point.Map--;
        string region = point.RegionRegistrationId; point.RegionRegistrationId = new string('a', 64); Reject(() => BusinessStore.Validate(state), "reject cross-assignment point"); point.RegionRegistrationId = region;
        p.CharacterGeneration++; Reject(() => BusinessStore.Validate(state), "reject wrong owner generation"); p.CharacterGeneration--;
        var request = Request(server.WantedRecovery!.State(1));
        foreach (var stale in new[] { request with { ProfileGeneration = request.ProfileGeneration + 1 }, request with { LifecycleRevision = request.LifecycleRevision + 1 },
            request with { ActorRevision = request.ActorRevision + 1 }, request with { CombatRevision = request.CombatRevision + 1 }, request with { Revision = request.Revision + 1 } })
            Check(!server.WantedRecovery.Recover(1, stale).Accepted, "each independent fence rejected");
        server.WantedRecovery.BeforePhaseForTest = stage => { if (stage == "Reserved") throw new IOException("capacity observation"); }; server.WantedRecovery.Recover(1, request);
        Check(OnlineSnapshotCapacity.RecoveryReserveBytes(state) == WantedRecoveryPolicy.SnapshotGrowthReserveBytes + WantedLifecycleService.SnapshotGrowthReserveBytes, "independent NEW and unstarted source reservations");
        int room = checked((int)(OnlineSnapshotCapacity.MaximumBytes - OnlineSnapshotCapacity.ProtectedBytes(state)));
        Check(OnlineSnapshotCapacity.CanAdmit(state, room) && !OnlineSnapshotCapacity.CanAdmit(state, room + 1), "exact shared reader cap includes recovery reserve");
        server.WantedRecovery.BeforePhaseForTest = null; server.WantedRecovery.Checkpoint(); server.WantedRecovery.ResumePending();
        checks.Add("owner/assignment validation, five request fences, source and recovery protected capacity exact boundary");
    }
    {
        await using var server = Server(Seed("shared-budget-boundary")); Accept(server); DownForUnit(server);
        var state = server.Store.State;
        var original = JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json), BusinessStore.Json)!;
        T Copy<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value, BusinessStore.Json), BusinessStore.Json)!;
        try
        {
            // Explicit capacity-only owners and bounded text fill real independent
            // sections, while all readers and all outstanding reserves still fit.
            var accountTemplate = state.Accounts.Values.First(); var donor = state.WantedCombat!.Players[1];
            for (uint id = 3; id <= 500; id++)
            {
                string accountName = "sharedcap" + (id / 4);
                if (!state.Accounts.ContainsKey(accountName)) state.Accounts.Add(accountName, new() { Username = accountName, Salt = accountTemplate.Salt, PasswordHash = accountTemplate.PasswordHash });
                state.Characters.Add(id, new(id, accountName, "S" + id, "new-test-fixture", "Explicit synthetic capacity owner", []));
                var actor = Copy(state.Gameplay.Actors[1]); actor.Id = id; state.Gameplay.Actors.Add(id, actor);
                if (id <= 51) { var profile = Copy(state.WantedLifecycles[1]); profile.CharacterId = id; profile.ProfileGeneration = 100000 + id; state.WantedLifecycles.Add(id, profile); }
                var player = Copy(donor); player.CharacterId = id; player.ProvenanceDescription = new string('测', 512); player.ExperienceObservation = new string('测', 512);
                player.Profile = player.Profile with { Provenance = "NEW " + new string('测', 508) }; state.WantedCombat.Players.Add(id, player);
                state.NextCharacterId = id + 1;
                if (id > 51 && JsonSerializer.SerializeToUtf8Bytes(state.WantedCombat, BusinessStore.Json).Length >= 2600000) break;
            }
            string message = Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes(new string('a', 4096)));
            while (OnlineSnapshotCapacity.ProtectedBytes(state) <= OnlineSnapshotCapacity.MaximumBytes - 60000)
            {
                Check(state.Gameplay.Events.Count < NpcLearningService.EventWindow, "shared capacity remains within event window");
                long sequence = state.Gameplay.NextSequence++;
                state.Gameplay.Events.Add(new(sequence, 1, "Say", message, [message, message, message]));
            }
            BusinessStore.Validate(state); OnlineSnapshotCapacity.RequireImportRoom(state); server.Store.Save();
            long protectedBytes = OnlineSnapshotCapacity.ProtectedBytes(state);
            Check(protectedBytes <= OnlineSnapshotCapacity.MaximumBytes && JsonSerializer.SerializeToUtf8Bytes(state.WantedLifecycles, BusinessStore.Json).Length < WantedLifecycleService.MaximumBytes,
                "shared capacity fixture is a valid admitted whole snapshot with all source reservations");
            var pending = server.WantedRecovery!.State(1); var request = Request(pending); byte[] before = JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json);
            byte[] disk = File.ReadAllBytes(Path.Combine(temp, "shared-budget-boundary", "business-world.json"));
            var denied = server.WantedRecovery.Recover(1, request);
            Check(!denied.Accepted && denied.Code == "wanted_recovery_capacity" && before.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json)) &&
                disk.SequenceEqual(File.ReadAllBytes(Path.Combine(temp, "shared-budget-boundary", "business-world.json"))), "valid whole-save shared capacity rejection changes no journal/revision/source/disk bytes");
            capacityEvidence.Add(new { kind = "admitted-whole-snapshot", snapshotBytes = OnlineSnapshotCapacity.Bytes(state), protectedBytes,
                snapshotLimit = OnlineSnapshotCapacity.MaximumBytes, recoveryCode = denied.Code, stateAndDiskBytesUnchanged = true, fullSnapshotAdmitted = true });
            checks.Add("actual valid whole snapshot at shared protected budget rejects recovery with state and disk unchanged");
        }
        finally
        {
            state.Accounts = original.Accounts; state.Characters = original.Characters; state.Gameplay.Actors = original.Gameplay.Actors;
            state.Gameplay.Events = original.Gameplay.Events; state.Gameplay.NextSequence = original.Gameplay.NextSequence;
            state.WantedLifecycles = original.WantedLifecycles; state.WantedCombat = original.WantedCombat; state.WantedRecoveries = original.WantedRecoveries; state.NextCharacterId = original.NextCharacterId;
        }
    }
    {
        await using var server = Server(Seed("journal-section-boundary")); Accept(server); DownForUnit(server);
        Check(server.WantedRecovery!.Recover(1, Request(server.WantedRecovery.State(1))).State!.Phase == "Completed", "capacity donor uses completed real source recovery");
        DownForUnit(server);
        var state = server.Store.State;
        var secondBeforeCapacity = state.WantedLifecycles[2];
        var capacityMenu = server.WantedLifecycle!.Open(2, new() { ProfileGeneration = secondBeforeCapacity.ProfileGeneration, Revision = secondBeforeCapacity.Revision });
        Check(capacityMenu.ScriptSucceeded && capacityMenu.Dialogue is not null, "capacity actor menu created in valid original snapshot");
        var original = JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json), BusinessStore.Json)!;
        T Copy<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value, BusinessStore.Json), BusinessStore.Json)!;
        try
        {
            // Build a valid recovery-section boundary in isolation. The independently
            // enforced lifecycle2MiB cap dominates this near1MiB aggregate; it is
            // intentionally never saved or admitted as a production snapshot.
            var donorLifecycle = Copy(state.WantedLifecycles[1]); donorLifecycle.ProvenanceDescription = "x";
            donorLifecycle.Calendar.TimeZoneObservation = "x"; donorLifecycle.VerificationBinding.Observation = "x";
            donorLifecycle.Events.Clear(); donorLifecycle.NextEventSequence = 1; donorLifecycle.Selection = null; donorLifecycle.Timer500 = null;
            donorLifecycle.Revision = WantedLifecycleService.MaximumRevision; donorLifecycle.AcceptedRevision = donorLifecycle.Revision - 1;
            foreach (int key in donorLifecycle.Tasks.Keys.ToArray()) donorLifecycle.Tasks[key] = 0;
            donorLifecycle.Inventory.Width = 1; donorLifecycle.Inventory.Height = 1; donorLifecycle.Inventory.Grid = [0];
            var donorRecovery = Copy(state.WantedRecoveries[1]); donorRecovery.Receipt!.Code = new string('a', 96);
            donorRecovery.Revision = WantedLifecycleService.MaximumRevision; donorRecovery.Receipt.AcceptedRevision = donorRecovery.Revision - 1;
            donorRecovery.Receipt.LifecycleRevision = donorLifecycle.Revision - 1; donorRecovery.Receipt.ActorRevision = long.MaxValue - 2;
            donorRecovery.Receipt.CombatRevision = long.MaxValue - 2; donorRecovery.ReturnPoint!.AcceptanceRevision = donorLifecycle.Revision - 2;
            donorRecovery.ReturnPoint.ActorRevision = long.MaxValue - 3;
            var donorCombat = Copy(state.WantedCombat!.Players[1]); donorCombat.ProvenanceDescription = "x"; donorCombat.ExperienceObservation = "x";
            donorCombat.Events.Clear(); donorCombat.NextEventSequence = 1; donorCombat.Revision = long.MaxValue - 2;
            var accountTemplate = state.Accounts.Values.First();
            for (uint id = 3; id <= 1000 && JsonSerializer.SerializeToUtf8Bytes(state.WantedRecoveries, BusinessStore.Json).Length <= WantedRecoveryPolicy.MaximumBytes - WantedRecoveryPolicy.AdmissionGrowthBytes; id++)
            {
                string accountName = "capacity" + (id / 4);
                if (!state.Accounts.ContainsKey(accountName)) state.Accounts.Add(accountName, new() { Username = accountName, Salt = accountTemplate.Salt, PasswordHash = accountTemplate.PasswordHash });
                state.Characters.Add(id, new(id, accountName, "C" + id, "new-test-fixture", "x", []));
                var actor = Copy(state.Gameplay.Actors[1]); actor.Id = id; actor.Revision = long.MaxValue - 2; state.Gameplay.Actors.Add(id, actor);
                var lifecycle = Copy(donorLifecycle); lifecycle.CharacterId = id; lifecycle.ProfileGeneration = 100000 + id; state.WantedLifecycles.Add(id, lifecycle);
                var combat = Copy(donorCombat); combat.CharacterId = id; state.WantedCombat.Players.Add(id, combat);
                var recovery = Copy(donorRecovery); recovery.CharacterId = id; recovery.ProfileGeneration = lifecycle.ProfileGeneration; state.WantedRecoveries.Add(id, recovery);
                state.NextCharacterId = id + 1;
            }
            int section = JsonSerializer.SerializeToUtf8Bytes(state.WantedRecoveries, BusinessStore.Json).Length;
            Check(section <= WantedRecoveryPolicy.MaximumBytes && section > WantedRecoveryPolicy.MaximumBytes - WantedRecoveryPolicy.AdmissionGrowthBytes,
                "valid journal fixture approaches own section limit: " + section);
            WantedRecoveryService.Validate(state);
            try { BusinessStore.Validate(state); throw new InvalidOperationException("expected existing lifecycle cap to dominate synthetic aggregate"); }
            catch (InvalidDataException ex) when (ex.Message == "wanted_lifecycle_store_budget") { Check(true, "existing lifecycle cap independently rejects oversized aggregate"); }
            var request = Request(server.WantedRecovery.State(1)); byte[] before = JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json);
            var denied = server.WantedRecovery.Recover(1, request);
            Check(!denied.Accepted && denied.Code == "wanted_recovery_store_budget" && before.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json)),
                "near journal cap rejects new receipt before any revision or source mutation");
            var second = state.WantedLifecycles[2];
            var menu = capacityMenu;
            before = JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json);
            var acceptance = server.WantedLifecycle.Choose(2, new() { ProfileGeneration = second.ProfileGeneration, Revision = second.Revision,
                Session = menu.Dialogue!.Session, DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token });
            Check(!acceptance.ScriptSucceeded && acceptance.Code == "wanted_recovery_capacity" && !state.WantedRecoveries.ContainsKey(2) &&
                before.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json)), "near journal cap rejects first capture allocation before source and revisions");
            capacityEvidence.Add(new { profiles = state.WantedRecoveries.Count, sectionBytes = section, sectionLimit = WantedRecoveryPolicy.MaximumBytes, headroomBytes = WantedRecoveryPolicy.MaximumBytes - section, lifecycleBytes = JsonSerializer.SerializeToUtf8Bytes(state.WantedLifecycles, BusinessStore.Json).Length, snapshotBytes = OnlineSnapshotCapacity.Bytes(state), recoveryCode = denied.Code, captureCode = acceptance.Code, stateBytesUnchanged = true, recoverySectionSchemaValidated = true, fullSnapshotAdmitted = false, dominantAggregateLimit = "wanted_lifecycle_store_budget" });
            checks.Add("valid near1MiB recovery section rejects receipt/capture unchanged; lifecycle2MiB independently forbids whole synthetic aggregate");
        }
        finally
        {
            state.Accounts = original.Accounts; state.Characters = original.Characters; state.Gameplay.Actors = original.Gameplay.Actors;
            state.WantedLifecycles = original.WantedLifecycles; state.WantedCombat = original.WantedCombat; state.WantedRecoveries = original.WantedRecoveries;
            state.NextCharacterId = original.NextCharacterId;
        }
    }
    Directory.CreateDirectory(Path.GetDirectoryName(resultPath)!);
    File.WriteAllText(resultPath, JsonSerializer.Serialize(new { status = "pass", assertions, checks, capacityEvidence, policy = WantedRecoveryPolicy.Id,
        scope = "NEW isolated authority units; direct downed setup explicitly limited to this suite; TCP suite separately proves real combat downing; no original GS executed" }, new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine(JsonSerializer.Serialize(new { status = "pass", assertions, checks = checks.Count }));
}
finally { Directory.Delete(temp, true); }
internal sealed class Clock : TimeProvider { internal DateTimeOffset Now = new(2026, 10, 6, 12, 0, 0, TimeSpan.Zero); public override DateTimeOffset GetUtcNow() => Now; }
