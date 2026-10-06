using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.PlayerGrowth;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessHost.WantedCombat.Experience;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

if (args.Length != 3) throw new ArgumentException("usage: PlayerGrowthAuthority.Tests repo-root maps-package result-path");
string root = Path.GetFullPath(args[0]), maps = Path.GetFullPath(args[1]), result = Path.GetFullPath(args[2]);
string temp = Path.Combine(Path.GetTempPath(), "player-growth-authority-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(temp);
var catalog = OrdinaryExperienceCatalog.Load(Path.Combine(root, "server-business/Online/WantedCombat/ExperienceSources"));
var profiles = WantedCombatProfiles.Load(Path.Combine(root, "config/wanted-combat-v1.json"));
int count = 0; List<string> checks = []; List<object> capacityEvidence = [];
void Check(bool value, string label) { count++; if (!value) throw new InvalidOperationException(label); }
void Reject(Action action, string label) { count++; try { action(); } catch (Exception ex) when (ex is InvalidDataException or JsonException or OverflowException) { return; } throw new InvalidOperationException("accepted: " + label); }
T Clone<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value, BusinessStore.Json), BusinessStore.Json)!;
string Seed(string name)
{
    string path = Path.Combine(temp, name); using BusinessStore store = new(path, WantedLifecycleWorlds.All);
    foreach (string account in new[] { "lifecycleqa", "lifecycleqb" })
    { var pass = PasswordCredentials.Create("new-authority-fixture-only"); store.State.Accounts.Add(account, new() { Username = account, Salt = pass.Salt, PasswordHash = pass.Hash }); }
    store.Save(); store.Import(FixtureData.Characters()); store.ImportWantedLifecycle(FixtureData.Profiles(), Path.Combine(root, "server-business/Online/WantedQuest"));
    store.ImportWantedCombat(new() { Version = 1, ProvenanceKind = "new-test-fixture", ProvenanceDescription = "NEW explicit authority-only known combat fixture", Players = [new() {
        CharacterId = 1, CharacterGeneration = 1, Profile = profiles.TestPlayerProfile, Hp = 100, ObservedLevel = 86, Experience = 477764379,
        NextLevelExperience = 2000000000, ExperienceObservation = "NEW explicit initial stored experience", LingShiCounters = Enumerable.Range(2320, 6).ToDictionary(n => n, _ => 0L) }] }, profiles);
    store.ImportWantedExperience(new() { Version = 1, Policy = new() { Version = 1, ProvenanceKind = "new-test-fixture", Observation = "NEW explicit ordinary global cap disabled", ConfiguredGlobalCap = 0, CatalogSha256 = catalog.Sha256 },
        Players = [new() { CharacterId = 1, CharacterGeneration = 1, ExpectedCombatRevision = 1, Facts = new() { Selector = 0, Predicate5 = false, Predicate6 = false, ProvenanceKind = "new-test-fixture", Observation = "NEW ordinary selector and clear known gates" } }] }, catalog);
    return path;
}
TrustedPlayerGrowthImport Input(BusinessStore store)
{
    var actor = store.State.Gameplay.Actors[1]; var life = store.State.WantedLifecycles[1]; var combat = store.State.WantedCombat!.Players[1];
    return new() { Version = 1, Players = [new() { CharacterId = 1, CharacterGeneration = 1, ProfileGeneration = life.ProfileGeneration,
        ExpectedActorRevision = actor.Revision, ExpectedCombatRevision = combat.Revision, ExpectedLifecycleRevision = life.Revision, Potential = 37,
        Policy = new() { Version = 1, Id = PlayerGrowthPolicy.Contract, Provenance = "NEW explicit base profile and per-level gains, preserve actual HP",
            RefreshPolicy = PlayerGrowthPolicy.Refresh, EffectPolicy = PlayerGrowthPolicy.Effects, SetBytePolicy = PlayerGrowthPolicy.BytePolicy,
            TriggerPolicy = PlayerGrowthPolicy.TimerPolicy, TimePolicy = PlayerGrowthPolicy.ClockPolicy, TriggerDelayMilliseconds = 1000, BaseProfile = combat.Profile,
            MaxHpGain = 120, AttackGain = 12, HitGain = 10, DodgeGain = 2, FixedDefenseGain = 1 },
        Context = new() { ProvenanceKind = "new-test-fixture", Observation = "NEW explicitly empty equipment and status effects with known task values",
            UpgradeForbidden = false, PkEnmity = 0, Tasks = new() { [3510] = 23, [1538] = 0x01020304, [2499] = 100 },
            ActorNpcIndex = 1, BehaviorStatus = 0, EquippedBookIndex = 0, OwnedBook = null, BookSubDataKind = "nil", BookSubDataBoolean = false,
            BookSubDataNumber = 0, ReadSpeed = 3, InitialEffectsEmpty = true, ExistingTrigger2024 = false, NextTriggerHandle = 1 } }] };
}
try
{
    string path = Seed("import");
    using (var store = new BusinessStore(path, WantedLifecycleWorlds.All))
    {
        var initial = Clone(store.State); var input = Input(store); var row = input.Players[0];
        Check(store.State.Gameplay.Actors[1].Potential is null && store.State.PlayerGrowth.Count == 0, "old profile remains Unknown");
        var badRows = new ImportedPlayerGrowth[] {
            row with { CharacterId = 99 }, row with { CharacterGeneration = 2 }, row with { ProfileGeneration = 99 },
            row with { ExpectedActorRevision = row.ExpectedActorRevision + 1 }, row with { ExpectedLifecycleRevision = row.ExpectedLifecycleRevision + 1 },
            row with { ExpectedCombatRevision = row.ExpectedCombatRevision + 1 }, row with { Potential = -1 }, row with { Potential = (long)int.MaxValue + 1 },
            row with { Policy = row.Policy with { MaxHpGain = 0 } }, row with { Policy = row.Policy with { AttackGain = 0 } },
            row with { Policy = row.Policy with { TriggerDelayMilliseconds = 0 } }, row with { Policy = row.Policy with { RefreshPolicy = "native" } },
            row with { Context = row.Context with { ExistingTrigger2024 = true } }, row with { Context = row.Context with { InitialEffectsEmpty = false } },
            row with { Context = row.Context with { Tasks = new() { [3510] = 23, [1538] = 0 } } },
            row with { Context = row.Context with { BookSubDataKind = "number" } },
            row with { Context = row.Context with { EquippedBookIndex = 7 } },
            row with { Context = row.Context with { BehaviorStatus = 99 } },
            row with { Context = row.Context with { OwnedBook = new("book", 1, 1, 7, 11, "NEW") } }
        };
        foreach (var bad in badRows)
        {
            string before = JsonSerializer.Serialize(store.State, BusinessStore.Json);
            Reject(() => store.ImportPlayerGrowth(input with { Players = [bad] }, catalog), "invalid import rejected");
            Check(JsonSerializer.Serialize(store.State, BusinessStore.Json) == before, "invalid import leaves full state intact");
        }
        Reject(() => store.ImportPlayerGrowth(input with { Players = [row, row] }, catalog), "duplicate batch");
        Reject(() => store.ImportPlayerGrowth(input with { Players = [row, row with { CharacterId = 2 }] }, catalog), "later invalid row atomic batch");
        Check(store.State.PlayerGrowth.Count == 0 && store.State.Gameplay.Actors[1].Potential is null, "no partial earlier row");
        var added = store.ImportPlayerGrowth(input, catalog); Check(added.SequenceEqual(new uint[] { 1 }), "import one known player");
        var actor = store.State.Gameplay.Actors[1]; var combat = store.State.WantedCombat!.Players[1];
        Check(actor.Potential == 37 && actor.Level == 86 && actor.Revision == initial.Gameplay.Actors[1].Revision + 1, "actual known potential imported without level");
        Check(combat.Hp == 100 && combat.Experience == 477764379 && combat.Profile == initial.WantedCombat!.Players[1].Profile && combat.Revision == initial.WantedCombat.Players[1].Revision + 1, "combat preserved and fence invalidated");
        row.Context.Tasks[3510] = 500; row.Context.ReadSpeed = 700;
        Check(store.State.PlayerGrowth[1].Context.Tasks[3510] == 23 && store.State.PlayerGrowth[1].Context.ReadSpeed == 3, "caller cannot mutate owned imported facts");
        Reject(() => store.ImportPlayerGrowth(Input(store), catalog), "known profile cannot reimport");
        var copied = Clone(store.State); copied.Gameplay.Actors[1].Level = 87;
        Reject(() => BusinessStore.Validate(copied), "actor observed mismatch rejected");
        copied = Clone(store.State); copied.PlayerGrowth[1].Context.Tasks.Remove(3510);
        Reject(() => BusinessStore.Validate(copied), "missing task cannot become zero");
        var derived = store.State.PlayerGrowth[1].Policy.Derive(97, 2); var beforeStats = combat.Profile.Stats;
        Check(derived.Stats.MaxHp == beforeStats.MaxHp + 120 && derived.Stats.AttackMinimum == beforeStats.AttackMinimum + 109 &&
            derived.Stats.AttackMaximumExclusive == beforeStats.AttackMaximumExclusive + 109 && derived.Revision == combat.Profile.Revision + 3, "declared refresh plus source destiny amount changes real derived stats");
        Check(PlayerGrowthService.FilterDamage(store.State, 1, "poison", 100) == 100, "absent immunity cannot block poison");
        Check(catalog.Threshold(87) == 477764379 && catalog.Potential(87) == 11 && catalog.Threshold(88) == 554206680, "pinned source arithmetic");
        string json = JsonSerializer.Serialize(input, BusinessStore.Json);
        Reject(() => JsonSerializer.Deserialize<TrustedPlayerGrowthImport>(json.Replace("\"Potential\": 37,", ""), BusinessStore.Json), "missing potential rejected");
        Reject(() => JsonSerializer.Deserialize<TrustedPlayerGrowthImport>(json.Replace("\"UpgradeForbidden\": false,", ""), BusinessStore.Json), "missing false forbid rejected");
        checks.Add("strict atomic import, actor ownership/revisions, explicit zero/false, old Unknown, source arithmetic, NEW derived profile");
    }
    using (var reopened = new BusinessStore(path, WantedLifecycleWorlds.All))
    {
        Check(reopened.State.Gameplay.Actors[1].Potential == 37 && reopened.State.PlayerGrowth[1].Context.Tasks[3510] == 23, "actual facts survive disk reload");
        Check(reopened.State.PlayerGrowth[1].Timer is null && reopened.State.PlayerGrowth[1].Receipt is null, "import executes no source and invents no timer");
    }
    {
        string capacityPath = Seed("valid-capacity");
        using (var store = new BusinessStore(capacityPath, WantedLifecycleWorlds.All)) store.ImportPlayerGrowth(Input(store), catalog);
        await using var server = new BusinessServer(new(Path.Combine(root, "server-business/ModernLua/data/npc-learning"), capacityPath, maps, 0,
            WantedLifecycleRoot: Path.Combine(root, "server-business/Online/WantedQuest"), WantedCombatConfig: Path.Combine(root, "config/wanted-combat-v1.json"),
            WantedDeathSourceRoot: Path.Combine(root, "server-business/Online/WantedCombat/DeathSources"),
            WantedExperienceRoot: Path.Combine(root, "server-business/Online/WantedCombat/ExperienceSources"), PlayerGrowthRoot: Path.Combine(root, "server-business/ModernLua/data/player-growth")));
        var state = server.Store.State; var lifecycle = state.WantedLifecycles[1]; server.WantedLifecycle!.RandomForTest = (min, max) => min;
        var menu = server.WantedLifecycle.Open(1, new() { ProfileGeneration = lifecycle.ProfileGeneration, Revision = lifecycle.Revision });
        var accepted = server.WantedLifecycle.Choose(1, new() { ProfileGeneration = lifecycle.ProfileGeneration, Revision = lifecycle.Revision,
            Session = menu.Dialogue!.Session, DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token });
        Check(accepted.ScriptSucceeded && accepted.Saved && lifecycle.Tasks[1100] == 1, "capacity donor is real source acceptance");
        var accountTemplate = state.Accounts.Values.First(); var donor = state.WantedCombat!.Players[1];
        for (uint id = 3; id <= 500; id++)
        {
            string account = "growthcap" + id / 4;
            if (!state.Accounts.ContainsKey(account)) state.Accounts.Add(account, new() { Username = account, Salt = accountTemplate.Salt, PasswordHash = accountTemplate.PasswordHash });
            state.Characters.Add(id, new(id, account, "G" + id, "new-test-fixture", "NEW explicit synthetic capacity-only actor", []));
            var actor = Clone(state.Gameplay.Actors[1]); actor.Id = id; actor.Potential = null; state.Gameplay.Actors.Add(id, actor);
            if (id <= 51) { var life = Clone(lifecycle); life.CharacterId = id; life.ProfileGeneration = 100000 + id; state.WantedLifecycles.Add(id, life); }
            var combat = Clone(donor); combat.CharacterId = id; combat.ProvenanceDescription = new string('测', 512); combat.ExperienceObservation = new string('测', 512);
            combat.Profile = combat.Profile with { Provenance = "NEW " + new string('测', 508) }; state.WantedCombat.Players.Add(id, combat); state.NextCharacterId = id + 1;
            if (id > 51 && JsonSerializer.SerializeToUtf8Bytes(state.WantedCombat, BusinessStore.Json).Length >= 2600000) break;
        }
        string message = Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes(new string('a', 4096)));
        while (OnlineSnapshotCapacity.ProtectedBytes(state) <= OnlineSnapshotCapacity.MaximumBytes - 32000)
        {
            Check(state.Gameplay.Events.Count < NpcLearningService.EventWindow, "capacity event window bounded");
            state.Gameplay.Events.Add(new(state.Gameplay.NextSequence++, 1, "Say", message, [message, message, message]));
        }
        BusinessStore.Validate(state); OnlineSnapshotCapacity.RequireImportRoom(state); server.Store.Save();
        long protectedBytes = OnlineSnapshotCapacity.ProtectedBytes(state);
        Check(protectedBytes <= OnlineSnapshotCapacity.MaximumBytes && OnlineSnapshotCapacity.MaximumBytes - protectedBytes < 32768, "valid full snapshot reaches growth admission boundary");
        var view = server.PlayerGrowth!.State(1); byte[] before = JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json), disk = File.ReadAllBytes(Path.Combine(capacityPath, "business-world.json"));
        var g = view.State!; var denied = server.PlayerGrowth.Upgrade(1, new() { ProfileGeneration = g.ProfileGeneration, Revision = g.Revision, ActorRevision = g.ActorRevision, CombatRevision = g.CombatRevision, LifecycleRevision = g.LifecycleRevision });
        Check(!denied.Accepted && denied.Code == "player_growth_capacity" && before.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json)) &&
            disk.SequenceEqual(File.ReadAllBytes(Path.Combine(capacityPath, "business-world.json"))), "shared capacity rejects upgrade before any memory or disk write");
        int room = checked((int)(OnlineSnapshotCapacity.MaximumBytes - protectedBytes));
        Check(OnlineSnapshotCapacity.CanAdmit(state, room) && !OnlineSnapshotCapacity.CanAdmit(state, room + 1), "exact shared protected byte boundary");
        capacityEvidence.Add(new { fullSnapshotAdmitted = true, snapshotBytes = OnlineSnapshotCapacity.Bytes(state), protectedBytes, maximum = OnlineSnapshotCapacity.MaximumBytes,
            code = denied.Code, stateAndDiskUnchanged = true });
        checks.Add("valid admitted full snapshot includes outstanding lifecycle reserves and rejects growth with exact byte boundary and no state/disk mutation");
    }
    {
        string pendingPath = Seed("pending-timer-domain"); var clock = new AuthorityClock();
        using (var store = new BusinessStore(pendingPath, WantedLifecycleWorlds.All))
        {
            var input = Input(store); var row = input.Players[0];
            input = input with { Players = [row with { Context = row.Context with { EquippedBookIndex = 7, BehaviorStatus = 17, BookSubDataKind = "number",
                OwnedBook = new("new-capacity-owned-book", 1, 1, 7, 11, "NEW explicit capacity-test owned book") } }] };
            store.ImportPlayerGrowth(input, catalog);
        }
        await using var server = new BusinessServer(new(Path.Combine(root, "server-business/ModernLua/data/npc-learning"), pendingPath, maps, 0,
            WantedLifecycleRoot: Path.Combine(root, "server-business/Online/WantedQuest"), WantedCombatConfig: Path.Combine(root, "config/wanted-combat-v1.json"),
            WantedDeathSourceRoot: Path.Combine(root, "server-business/Online/WantedCombat/DeathSources"), WantedExperienceRoot: Path.Combine(root, "server-business/Online/WantedCombat/ExperienceSources"),
            PlayerGrowthRoot: Path.Combine(root, "server-business/ModernLua/data/player-growth")), clock);
        var state = server.Store.State; var baseCombat = Clone(state.WantedCombat!.Players[1]); var g = server.PlayerGrowth!.State(1).State!;
        var upgraded = server.PlayerGrowth.Upgrade(1, new() { ProfileGeneration = g.ProfileGeneration, Revision = g.Revision, ActorRevision = g.ActorRevision, CombatRevision = g.CombatRevision, LifecycleRevision = g.LifecycleRevision });
        Check(upgraded.Saved && upgraded.State is { Phase: "Completed", Timer.Phase: "Waiting" }, "real callback leaves independently durable pending timer");
        var wrong = Clone(state); wrong.PlayerGrowth[1].Timer!.Phase = "Created";
        Reject(() => BusinessStore.Validate(wrong), "completed main cannot carry created timer");
        wrong = Clone(state); wrong.PlayerGrowth[1].Receipt!.SourceReceipts.Add("SetReadSpeed"); wrong.PlayerGrowth[1].Context.ReadSpeed = 9999999;
        wrong.PlayerGrowth[1].Timer!.ReadSpeedApplied = true; wrong.PlayerGrowth[1].Timer!.Phase = "Completed";
        Reject(() => BusinessStore.Validate(wrong), "timer cannot complete after first reading effect only");
        var accountTemplate = state.Accounts.Values.First(); var donor = state.PlayerGrowth[1];
        for (uint id = 3; id < 1000; id++)
        {
            string account = "growthdomain" + id / 4;
            if (!state.Accounts.ContainsKey(account)) state.Accounts.Add(account, new() { Username = account, Salt = accountTemplate.Salt, PasswordHash = accountTemplate.PasswordHash });
            state.Characters.Add(id, new(id, account, "D" + id, "new-test-fixture", "NEW explicit growth-domain capacity actor", []));
            var actor = Clone(state.Gameplay.Actors[2]); actor.Id = id; actor.Potential = 37; state.Gameplay.Actors.Add(id, actor);
            var life = Clone(state.WantedLifecycles[2]); life.CharacterId = id; life.ProfileGeneration = 100000 + id; state.WantedLifecycles.Add(id, life);
            var combat = Clone(baseCombat); combat.CharacterId = id; state.WantedCombat.Players.Add(id, combat);
            state.PlayerGrowth.Add(id, new() { CharacterId = id, CharacterGeneration = 1, ProfileGeneration = life.ProfileGeneration,
                Policy = donor.Policy with { Provenance = "NEW " + new string('测', 496) },
                Context = Clone(donor.Context) with { Observation = new string('测', 500), ActorNpcIndex = checked((int)id), EquippedBookIndex = 0,
                    OwnedBook = null, BookSubDataKind = "nil", BookSubDataBoolean = false, BookSubDataNumber = 0 } });
            state.NextCharacterId = id + 1;
            if (PlayerGrowthService.ProtectedSectionBytes(state) > PlayerGrowthService.MaximumBytes - 1000)
            { state.PlayerGrowth.Remove(id); state.WantedCombat.Players.Remove(id); state.WantedLifecycles.Remove(id); state.Gameplay.Actors.Remove(id); state.Characters.Remove(id); break; }
        }
        var combat2 = Clone(baseCombat); combat2.CharacterId = 2;
        combat2.Profile = combat2.Profile with { Provenance = "NEW " + new string('测', 764) }; state.WantedCombat.Players.Add(2, combat2);
        var a2 = state.Gameplay.Actors[2]; var l2 = state.WantedLifecycles[2];
        var proposal = new TrustedPlayerGrowthImport { Version = 1, Players = [new() { CharacterId = 2, CharacterGeneration = 1, ProfileGeneration = l2.ProfileGeneration,
            ExpectedActorRevision = a2.Revision, ExpectedLifecycleRevision = l2.Revision, ExpectedCombatRevision = combat2.Revision, Potential = 37,
            Policy = donor.Policy with { BaseProfile = combat2.Profile, Provenance = "NEW " + new string('测', 508) },
            Context = Clone(donor.Context) with { Observation = new string('测', 512), ActorNpcIndex = 2, EquippedBookIndex = 0, OwnedBook = null,
                BookSubDataKind = "nil", BookSubDataBoolean = false, BookSubDataNumber = 0 } }] };
        BusinessStore.Validate(state); OnlineSnapshotCapacity.RequireImportRoom(state); server.Store.Save();
        long sectionBefore = JsonSerializer.SerializeToUtf8Bytes(state.PlayerGrowth, BusinessStore.Json).LongLength;
        long protectedBefore = PlayerGrowthService.ProtectedSectionBytes(state);
        Check(sectionBefore < PlayerGrowthService.MaximumBytes && protectedBefore <= PlayerGrowthService.MaximumBytes, "pending-timer whole snapshot and growth reservation admitted");
        byte[] before = JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json), disk = File.ReadAllBytes(Path.Combine(pendingPath, "business-world.json"));
        var preview = Clone(state);
        try { PlayerGrowthService.Import(preview, proposal, catalog); throw new InvalidOperationException("pending timer reserve not protected"); }
        catch (InvalidDataException ex) { Check(ex.Message == "player_growth_reserved_store_budget", "own growth reservation causes exact stopped import refusal"); }
        Check(JsonSerializer.SerializeToUtf8Bytes(preview.PlayerGrowth, BusinessStore.Json).Length <= PlayerGrowthService.MaximumBytes &&
            PlayerGrowthService.ProtectedSectionBytes(preview) > PlayerGrowthService.MaximumBytes, "actual section fits but consumed pending reservation correctly refuses");
        Reject(() => server.Store.ImportPlayerGrowth(proposal, catalog), "real stopped-store authority refuses reserved growth space");
        Check(before.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json)) && disk.SequenceEqual(File.ReadAllBytes(Path.Combine(pendingPath, "business-world.json"))), "reserved import rejection preserves full memory and disk");
        clock.Now += TimeSpan.FromSeconds(2); server.PlayerGrowth.Tick(new HashSet<uint> { 1 });
        var completed = server.PlayerGrowth.State(1);
        Check(completed.Saved && completed.State is { Timer.Phase: "Completed", ReadSpeed: 9999999 } && completed.State.Tasks[2499] == clock.Now.ToUnixTimeSeconds(),
            "earlier pending timer spends held room for real source effects and completion");
        capacityEvidence.Add(new { kind = "growth-domain-pending-timer", fullSnapshotAdmitted = true, sectionBefore, protectedBefore,
            sectionLimit = PlayerGrowthService.MaximumBytes, rejection = "player_growth_reserved_store_budget", unchangedOnRejection = true, laterTimerSaved = completed.Saved });
        checks.Add("own1MiB reservation survives refused stopped import; real pending timer later executes both source effects and saves successfully");
    }
    {
        string worldPath = Seed("reserved-world-domain");
        using (var store = new BusinessStore(worldPath, WantedLifecycleWorlds.All))
        {
            var input = Input(store); var row = input.Players[0];
            store.ImportPlayerGrowth(input with { Players = [row with { Policy = row.Policy with { Provenance = "NEW " + new string('测', 508) } }] }, catalog);
        }
        await using var server = new BusinessServer(new(Path.Combine(root, "server-business/ModernLua/data/npc-learning"), worldPath, maps, 0,
            WantedLifecycleRoot: Path.Combine(root, "server-business/Online/WantedQuest"), WantedCombatConfig: Path.Combine(root, "config/wanted-combat-v1.json"),
            WantedDeathSourceRoot: Path.Combine(root, "server-business/Online/WantedCombat/DeathSources"), WantedExperienceRoot: Path.Combine(root, "server-business/Online/WantedCombat/ExperienceSources"),
            PlayerGrowthRoot: Path.Combine(root, "server-business/ModernLua/data/player-growth")));
        var state = server.Store.State; var g = server.PlayerGrowth!.State(1).State!;
        server.PlayerGrowth.BeforePhaseForTest = phase => { if (phase == "Reserved") throw new IOException("NEW controlled pre-source reservation fault"); };
        var reserved = server.PlayerGrowth.Upgrade(1, new() { ProfileGeneration = g.ProfileGeneration, Revision = g.Revision, ActorRevision = g.ActorRevision, CombatRevision = g.CombatRevision, LifecycleRevision = g.LifecycleRevision });
        server.PlayerGrowth.BeforePhaseForTest = null;
        Check(reserved.Accepted && !reserved.Saved && server.PlayerGrowth.Checkpoint() && state.PlayerGrowth[1].Receipt!.Phase == "Reserved", "pre-callback reservation persisted without source replay");
        Check(WantedWorldService.SnapshotReserveBytes(state) == 8192, "persisted pre-callback growth owns exact world8KiB reserve");
        var accountTemplate = state.Accounts.Values.First(); var donor = state.WantedCombat!.Players[1];
        for (uint id = 3; id < 1000; id++)
        {
            string account = "worlddomain" + id / 4;
            if (!state.Accounts.ContainsKey(account)) state.Accounts.Add(account, new() { Username = account, Salt = accountTemplate.Salt, PasswordHash = accountTemplate.PasswordHash });
            state.Characters.Add(id, new(id, account, "W" + id, "new-test-fixture", "NEW explicit world-domain capacity actor", []));
            var actor = Clone(state.Gameplay.Actors[2]); actor.Id = id; state.Gameplay.Actors.Add(id, actor);
            var combat = Clone(donor); combat.CharacterId = id; combat.ProvenanceDescription = new string('测', 256); combat.ExperienceObservation = new string('测', 256);
            combat.Profile = combat.Profile with { Provenance = "NEW " + new string('测', 128) }; state.WantedCombat.Players.Add(id, combat); state.NextCharacterId = id + 1;
            if (JsonSerializer.SerializeToUtf8Bytes(state.WantedCombat, BusinessStore.Json).LongLength + WantedWorldService.SnapshotReserveBytes(state) > WantedWorldService.MaximumBytes - 1000)
            { state.WantedCombat.Players.Remove(id); state.Gameplay.Actors.Remove(id); state.Characters.Remove(id); break; }
        }
        BusinessStore.Validate(state); OnlineSnapshotCapacity.RequireImportRoom(state); server.Store.Save();
        long worldBytes = JsonSerializer.SerializeToUtf8Bytes(state.WantedCombat, BusinessStore.Json).LongLength;
        Check(worldBytes + 8192 <= WantedWorldService.MaximumBytes, "world-domain full snapshot and pending reserve admitted");
        var input2 = new TrustedWantedCombatImport { Version = 1, ProvenanceKind = "new-test-fixture", ProvenanceDescription = new string('测', 512), Players = [new() {
            CharacterId = 2, CharacterGeneration = 1, Profile = profiles.TestPlayerProfile with { Provenance = "NEW " + new string('测', 256) }, Hp = 100,
            ObservedLevel = 86, Experience = 0, NextLevelExperience = 2000000000, ExperienceObservation = new string('测', 512),
            LingShiCounters = Enumerable.Range(2320, 6).ToDictionary(n => n, _ => 0L) }] };
        byte[] before = JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json), disk = File.ReadAllBytes(Path.Combine(worldPath, "business-world.json"));
        try { server.Store.ImportWantedCombat(input2, profiles); throw new InvalidOperationException("pending world reserve not protected"); }
        catch (InvalidDataException ex) { Check(ex.Message == "wanted_combat_reserved_store_budget", "combat import cannot consume pending derived-profile reserve"); }
        Check(before.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json)) && disk.SequenceEqual(File.ReadAllBytes(Path.Combine(worldPath, "business-world.json"))), "world-reserve import refusal leaves state and disk unchanged");
        server.PlayerGrowth.ResumePending(); var completed = server.PlayerGrowth.State(1);
        Check(completed.Saved && completed.State is { Phase: "Completed", CallbackCompleted: true } && state.WantedCombat.Players[1].Profile.Provenance == state.PlayerGrowth[1].Policy.Provenance &&
            WantedWorldService.SnapshotReserveBytes(state) == 0, "reserved real profile refresh completes and releases world reserve");
        Check(JsonSerializer.SerializeToUtf8Bytes(state.WantedCombat, BusinessStore.Json).LongLength > worldBytes, "declared long NEW profile provenance spends actual held world bytes");
        capacityEvidence.Add(new { kind = "world-domain-pre-callback-growth", fullSnapshotAdmitted = true, worldBytes, protectedWorldBytes = worldBytes + 8192,
            worldLimit = WantedWorldService.MaximumBytes, refusal = "wanted_combat_reserved_store_budget", unchangedOnRejection = true, laterCallbackSaved = completed.Saved });
        checks.Add("exact8KiB pre-callback world reserve survives refused combat import and funds real later profile refresh/source completion");
    }
    {
        string retryPath = Seed("completed-save-retry");
        using (var store = new BusinessStore(retryPath, WantedLifecycleWorlds.All)) store.ImportPlayerGrowth(Input(store), catalog);
        await using var server = new BusinessServer(new(Path.Combine(root, "server-business/ModernLua/data/npc-learning"), retryPath, maps, 0,
            WantedLifecycleRoot: Path.Combine(root, "server-business/Online/WantedQuest"), WantedCombatConfig: Path.Combine(root, "config/wanted-combat-v1.json"),
            WantedDeathSourceRoot: Path.Combine(root, "server-business/Online/WantedCombat/DeathSources"), WantedExperienceRoot: Path.Combine(root, "server-business/Online/WantedCombat/ExperienceSources"),
            PlayerGrowthRoot: Path.Combine(root, "server-business/ModernLua/data/player-growth")));
        var growth = server.PlayerGrowth!; int sourceCalls = 0; growth.ObserveHostForTest = _ => sourceCalls++;
        var g = growth.State(1).State!;
        growth.BeforePhaseForTest = phase => { if (phase == "Completed") throw new IOException("NEW controlled final completed-save fault"); };
        var failed = growth.Upgrade(1, new() { ProfileGeneration = g.ProfileGeneration, Revision = g.Revision, ActorRevision = g.ActorRevision, CombatRevision = g.CombatRevision, LifecycleRevision = g.LifecycleRevision });
        Check(failed.Accepted && !failed.Saved && failed.Code == "player_growth_save_failed" && failed.State is { Phase: "Completed", CallbackCompleted: true }, "final save fault retains completed exact source effects but truthful unsaved status");
        growth.BeforePhaseForTest = null; int before = sourceCalls;
        server.Store.BeforeReplace = () => throw new IOException("NEW controlled checkpoint retry fault");
        Check(!growth.Checkpoint() && !growth.IsSaved && server.Store.State.PlayerGrowth[1].Receipt!.Code == "player_growth_save_failed", "failed checkpoint retains transient error and unsaved barrier");
        Check(sourceCalls == before && server.Store.State.Gameplay.Actors[1].Potential == 48, "failed checkpoint repeats no source and no potential award");
        server.Store.BeforeReplace = null;
        Check(growth.Checkpoint(), "completed exact prefix checkpoint succeeds");
        var restored = growth.State(1); growth.ResumePending();
        Check(restored.Saved && restored.Code == "" && restored.State is { Phase: "Completed", CallbackCompleted: true, Potential: 48 } && sourceCalls == before, "successful checkpoint clears only completed transient error without source replay");
        var disk = JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(retryPath, "business-world.json")), BusinessStore.Json)!;
        Check(disk.PlayerGrowth[1].Receipt!.Code == "" && disk.Gameplay.Actors[1].Level == 87 && disk.Gameplay.Actors[1].Potential == 48, "cleared successful retry and exact arithmetic are durable together");
        checks.Add("final completed-save retry clears transient error only upon durable success; repeated failed retry stays unsaved and never reexecutes source");
    }
    Directory.CreateDirectory(Path.GetDirectoryName(result)!);
    File.WriteAllText(result, JsonSerializer.Serialize(new { assertions = count, passed = true, checks, capacityEvidence }, new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine(JsonSerializer.Serialize(new { assertions = count, passed = true }));
}
finally { Directory.Delete(temp, true); }
internal sealed class AuthorityClock : TimeProvider
{
    internal DateTimeOffset Now = new(2026, 10, 6, 20, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => Now;
}
