using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

if (args.Length != 3) throw new ArgumentException("usage: AdventureCreation.Tests repository-root verified-maps report-json");
string root = Path.GetFullPath(args[0]), maps = Path.GetFullPath(args[1]), report = Path.GetFullPath(args[2]);
string temporary = Path.Combine(Path.GetTempPath(), "adventure-creation-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(temporary);
int assertions = 0; List<string> checks = [];
void Check(bool value, string label) { assertions++; if (!value) throw new InvalidOperationException("adventure_creation_assertion:" + label); }
void Reject(Action action, string label) { assertions++; try { action(); } catch (Exception ex) when (ex is InvalidDataException or JsonException) { return; } throw new InvalidOperationException("adventure_creation_accepted:" + label); }
T Copy<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value, BusinessStore.Json), BusinessStore.Json)!;
string Nonce(int n) => n.ToString("x32", System.Globalization.CultureInfo.InvariantCulture);
string Seed(string name, bool legacy = false)
{
    string path = Path.Combine(temporary, name); using var store = new BusinessStore(path, WantedLifecycleWorlds.All);
    foreach (string account in new[] { "normalone", "normaltwo", "lifecycleqa", "lifecycleqb" })
    {
        var credential = PasswordCredentials.Create(Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));
        store.State.Accounts.Add(account, new() { Username = account, Salt = credential.Salt, PasswordHash = credential.Hash });
    }
    store.Save();
    if (legacy) { store.Import(FixtureData.Characters()); store.ImportWantedLifecycle(FixtureData.Profiles(), Path.Combine(root, "server-business/Online/WantedQuest")); }
    return path;
}
try
{
    string path = Seed("fresh"); uint first;
    using (var fixture = new CreationFixture(root, maps, path))
    {
        var store = fixture.Store; var state = store.State; var gameplay = state.Gameplay; var actors = gameplay.Actors;
        Check(state.AdventurePlayers.Count == 0 && state.AdventureCreations.Count == 0 && state.Characters.Count == 0, "ordinary account starts with no imported characters");
        var result = fixture.Service.Create("normalone", Nonce(10), "江湖新客", 1011, "male"); first = result.CharacterId;
        Check(result is { Accepted: true, Saved: true, WasReplay: false, Code: "" } && first == 1, "real owned creation committed");
        Check(ReferenceEquals(state, store.State) && ReferenceEquals(gameplay, store.State.Gameplay) && ReferenceEquals(actors, store.State.Gameplay.Actors), "live state gameplay and actor dictionary references retained");
        var actor = fixture.Npc.ActorSnapshot(new(first, 1)); var player = state.AdventurePlayers[first];
        Check(actor.Level == 1 && actor.Potential == 0 && actor.Economy is { Cash: 0, ForgetTask1941: 0 } && actor.Skills.Count == 0 && actor.Economy.Skill3Recipes!.Count == 0,
            "NEW fresh level potential money and skills are explicit real actor values");
        Check(player.Experience == 0 && player.Route == 0 && player.Sect == 0 && player.Hp == 100 && player.MaxHp == 100 && player.Gender == "male", "NEW unique normal-player economy and health");
        Check(player.Position == AdventureInitialPolicy.Spawn && actor.Map == 100 && actor.X == 1450 && actor.Y == 2805 &&
            fixture.Npc.WorldMemberships().Single(w => w.Map == 100).Actors.Contains(first), "committed fixed-point spawn held by real NPC world membership");
        Check(player.Tasks.Count == 44 && player.Tasks.Values.All(v => v == 0) && player.Inventory is { FreeCells: 64, CurrentWeight: 0, MaximumWeight: 1000, NextInstanceId: 1 } &&
            player.Inventory.Items.Count == 0 && player.Inventory.Equipment.Count == 0, "real empty inventory and finite fresh task domain, no source task accepted/completed");
        Check(state.WantedLifecycles.Count == 0 && state.WantedCombat is null && state.PlayerGrowth.Count == 0 && state.WantedRecoveries.Count == 0, "creation fabricates no wanted or level86 growth authority");
        Check(state.Characters[first].Account == "normalone" && state.Characters[first].ProvenanceKind == AdventureInitialPolicy.ProvenanceKind && state.Characters[first].AuthorizedBusinessNpcs.Count == 0,
            "authenticated owner and distinct NEW origin; no old NPC grant invented");
        byte[] before = JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json), disk = File.ReadAllBytes(fixture.File);
        var replay = fixture.Service.Create("normalone", Nonce(10).ToUpperInvariant(), "江湖新客", 1011, "male");
        Check(replay is { Accepted: true, Saved: true, WasReplay: true } && replay.CharacterId == first && before.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json)) && disk.SequenceEqual(File.ReadAllBytes(fixture.File)), "durable nonce replay returns same actor without state/disk mutation");
        Check(fixture.Service.Create("normalone", Nonce(10), "其他名字", 1011, "male").Code == "adventure_creation_nonce_conflict", "same nonce different name conflicts");
        Check(fixture.Service.Create("normalone", Nonce(10), "江湖新客", 1012, "male").Code == "adventure_creation_nonce_conflict", "same nonce different presentation conflicts before fresh policy checks");
        Check(fixture.Service.Create("normaltwo", Nonce(10), "另一新客", 1011, "male") is { Accepted: true, CharacterId: 2 }, "same nonce is scoped to authenticated account");
        Check(fixture.Service.Create("normalone", Nonce(11), "江湖新客", 1011, "male").Code == "adventure_character_name_taken", "duplicate global name refused");
        Check(fixture.Service.Create("missing", Nonce(12), "新客甲", 1011, "male").Code == "adventure_account_unknown", "unregistered account cannot create");
        Check(fixture.Service.Create("normalone", "short", "新客甲", 1011, "male").Code == "adventure_creation_nonce_invalid", "creation nonce must be32hex");
        Check(fixture.Service.Create("normalone", Nonce(13), "x", 1011, "male").Code == "adventure_character_name_invalid", "name policy enforced");
        Check(fixture.Service.Create("normalone", Nonce(14), null!, 1011, "male").Code == "adventure_character_name_invalid", "null name rejected");
        Check(fixture.Service.Create("normalone", Nonce(15), "新客甲", 1012, "male").Code == "adventure_presentation_unsupported", "unsupported avatar does not create");
        Check(fixture.Service.Create("normalone", Nonce(16), "新客甲", 1011, "female").Code == "adventure_presentation_unsupported", "current fixed male presentation capability enforced");
        for (int n = 20; n < 23; n++) Check(fixture.Service.Create("normalone", Nonce(n), "新客" + n, 1011, "male").Accepted, "remaining account slots are real");
        Check(fixture.Service.Create("normalone", Nonce(23), "名额已满", 1011, "male").Code == "adventure_character_slots_full", "four-character limit includes all owned characters");
        Check(fixture.Service.Create("normalone", Nonce(10), "江湖新客", 1011, "male") is { Accepted: true, WasReplay: true, CharacterId: 1 }, "replay remains valid with full account");
        Check(JsonNode.DeepEquals(JsonNode.Parse(JsonSerializer.Serialize(state, BusinessStore.Json)), JsonNode.Parse(File.ReadAllBytes(fixture.File))), "disk and original live snapshot agree after creation");
        checks.Add("normal owned creation; shared live references; exact NEW seed; real held world; scoped durable nonce; four-character limit; source domains remain absent");
    }
    using (var restarted = new CreationFixture(root, maps, path))
    {
        var replay = restarted.Service.Create("normalone", Nonce(10), "江湖新客", 1011, "male");
        Check(replay is { Accepted: true, Saved: true, WasReplay: true, CharacterId: 1 } && restarted.Npc.WorldMemberships().Single(w => w.Map == 100).Actors.Contains(first), "cold reload authentic ownership nonce and actual membership survive");
    }
    {
        string failedPath = Seed("failed-write"); using var fixture = new CreationFixture(root, maps, failedPath);
        byte[] before = JsonSerializer.SerializeToUtf8Bytes(fixture.Store.State, BusinessStore.Json), disk = File.ReadAllBytes(fixture.File);
        fixture.Store.BeforeReplace = () => throw new IOException("NEW controlled creation commit failure");
        var failed = fixture.Service.Create("normalone", Nonce(30), "未提交角色", 1011, "male");
        Check(failed is { Accepted: false, Saved: false, CharacterId: 0, Code: "adventure_creation_save_failed" }, "failed durable write reports no created actor");
        Check(before.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(fixture.Store.State, BusinessStore.Json)) && disk.SequenceEqual(File.ReadAllBytes(fixture.File)) &&
            fixture.Npc.WorldMemberships().All(w => w.Actors.Count == 0), "failed creation leaves no ownership actor nonce or membership half-state");
        fixture.Store.BeforeReplace = null;
        var retried = fixture.Service.Create("normalone", Nonce(30), "未提交角色", 1011, "male");
        Check(retried is { Accepted: true, Saved: true, CharacterId: 1, WasReplay: false }, "same stable nonce safely retries after wholly uncommitted failure");
        checks.Add("write failure exposes no partial character and exact original intent can retry");
    }
    {
        using var fixture = new CreationFixture(root, maps, Seed("navigation"), valid: _ => false);
        var denied = fixture.Service.Create("normalone", Nonce(40), "没有导航", 1011, "male");
        Check(denied.Code == "adventure_spawn_not_on_navigation" && fixture.Store.State.Characters.Count == 0, "creation cannot bypass navigation admission");
    }
    {
        using var fixture = new CreationFixture(root, maps, Seed("schema")); fixture.Service.Create("normalone", Nonce(50), "校验新客", 1011, "male");
        var original = fixture.Store.State; var copy = Copy(original); copy.Gameplay.Actors[1].X++;
        Reject(() => BusinessStore.Validate(copy), "integer position cannot diverge from fixed-point authority");
        copy = Copy(original); copy.AdventurePlayers[1].Tasks.Remove(3359);
        Reject(() => BusinessStore.Validate(copy), "missing task is never inferred zero");
        copy = Copy(original); copy.AdventureCreations.Clear();
        Reject(() => BusinessStore.Validate(copy), "origin must have durable owned creation receipt");
        copy = Copy(original); copy.AdventureCreations.Values.First().Account = "normaltwo";
        Reject(() => BusinessStore.Validate(copy), "receipt cannot grant another account ownership");
        copy = Copy(original); copy.AdventurePlayers[1].PolicySha256 = new string('a', 64);
        Reject(() => BusinessStore.Validate(copy), "initial NEW policy identity is pinned");
        copy = Copy(original); copy.WantedLifecycles.Add(1, new());
        Reject(() => AdventureCreationService.Validate(copy), "normal actor cannot have another authoritative task/inventory domain");
        copy = Copy(original); copy.WantedCombat = new() { Players = new() { [1] = new() } };
        Reject(() => AdventureCreationService.Validate(copy), "normal HP/EXP cannot have competing wanted authority");
        var p = Copy(original).AdventurePlayers[1]; p.Inventory.NextInstanceId = 2;
        p.Inventory.Items.Add(1, new() { InstanceId = 1, Generation = 1, Genre = 0, Detail = 0, Particular = 10015, Name = "侠少护腕", Quantity = 1, Weight = 35,
            RequiredLevel = 1, EquipmentSlot = 2, SourceCatalogSha256 = "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e" });
        p.Inventory.BagSlots[0] = 1; AdventureCreationService.ValidateInventory(p.Inventory, 1);
        Check(p.Inventory.CurrentWeight == 35 && p.Inventory.FreeCells == 63, "real owned item has one location and derived weight/capacity");
        p.Inventory.Equipment.Add(2, 1); Reject(() => AdventureCreationService.ValidateInventory(p.Inventory, 1), "same instance cannot occupy bag and equipment together");
        p.Inventory.BagSlots[0] = 0; AdventureCreationService.ValidateInventory(p.Inventory, 1);
        Check(p.Inventory.FreeCells == 64 && p.Inventory.Equipment[2] == 1 && p.Inventory.CurrentWeight == 35, "real equip location preserves carried item weight");
        p.Inventory.Equipment[2] = 2; Reject(() => AdventureCreationService.ValidateInventory(p.Inventory, 1), "equipment cannot reference nonexistent/unowned instance");
        checks.Add("single position/EXP/HP/task authority; real inventory/equipment location and bounded schema");
    }
    {
        string mixedPath = Seed("legacy-and-resolved", legacy: true); using var fixture = new CreationFixture(root, maps, mixedPath);
        var state = fixture.Store.State; var oldActor = Copy(state.Gameplay.Actors[1]);
        // Structural test fixture for the existing cleanup primitive, not a claim
        // that an original source cancellation was executed by this creation test.
        var life = state.WantedLifecycles[1]; life.Revision = 2; life.AcceptedRevision = 1; life.OperationId = new string('a', 64);
        life.AcceptedOpcode = WantedLifecycleOp.Changed; life.ScriptSucceeded = true; life.Stage = "cancelled"; life.NextTriggerHandle = 2;
        life.Region600 = new() { Handle = 1, CustomId = 600, TriggerId = 1600, TargetMap = 103, State = "cancelled", Callback = "CreateKiller", RegistrationId = new string('b', 64) };
        state.Gameplay.Actors[1].Revision = 3;
        state.WantedMapEntries.Add(1, new() { CharacterId = 1, CharacterGeneration = 1, ProfileGeneration = life.ProfileGeneration, ProfileRevision = 2,
            RegionHandle = 1, RegionRegistrationId = life.Region600.RegistrationId, PreviousMap = 100, EnteredMap = 103, ActorRevision = 2 });
        BusinessStore.Validate(state); Check(WantedMapEntryPersistence.HasResolved(state), "explicit resolved receipt fixture passes real store schema");
        byte[] before = JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json), disk = File.ReadAllBytes(fixture.File);
        fixture.Store.BeforeReplace = () => throw new IOException("NEW creation fault before resolved-arrival cleanup commits");
        Check(!fixture.Service.Create("normalone", Nonce(60), "同行新客", 1011, "male").Accepted && state.WantedMapEntries.Count == 1 &&
            before.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json)) && disk.SequenceEqual(File.ReadAllBytes(fixture.File)), "failed staged creation never cleans old live receipt early");
        fixture.Store.BeforeReplace = null;
        var created = fixture.Service.Create("normalone", Nonce(60), "同行新客", 1011, "male");
        Check(created is { Accepted: true, Saved: true, CharacterId: 3 } && state.WantedMapEntries.Count == 0 &&
            JsonNode.DeepEquals(JsonNode.Parse(JsonSerializer.Serialize(state, BusinessStore.Json)), JsonNode.Parse(File.ReadAllBytes(fixture.File))), "successful cleanup is mirrored to original live state together with character");
        Check(state.Gameplay.Actors[1].Level == oldActor.Level && state.Gameplay.Actors[1].Potential is null && !state.AdventurePlayers.ContainsKey(1), "legacy actor remains unbackfilled and keeps real old level");
        checks.Add("resolved map-receipt deletions mirror committed proposal; no old actor receives new defaults");
    }
    Directory.CreateDirectory(Path.GetDirectoryName(report)!);
    File.WriteAllText(report, JsonSerializer.Serialize(new { success = true, assertions, checks,
        scope = "NEW isolated production creation authority, real shared store/NPC membership; static navigation predicate in this suite; real navigation and TCP handled by integration suites" }, new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine(JsonSerializer.Serialize(new { success = true, assertions, checks = checks.Count }));
}
finally { Directory.Delete(temporary, true); }

internal sealed class CreationFixture : IDisposable
{
    internal BusinessStore Store { get; }
    internal NpcLearningService Npc { get; }
    internal AdventureCreationService Service { get; }
    internal string File { get; }
    private readonly TransferWorldCatalog _worlds;
    internal CreationFixture(string root, string maps, string path, Func<AdventurePosition, bool>? valid = null)
    {
        File = Path.Combine(path, "business-world.json"); Store = new(path, WantedLifecycleWorlds.All); _worlds = TransferWorldCatalog.Load(maps);
        Npc = new(Path.Combine(root, "server-business/ModernLua/data/npc-learning"), Store.State.Gameplay, Path.Combine(path, "history"), _ => Store.Save(), _worlds,
            TimeProvider.System, entry => OnlineSnapshotCapacity.NpcAdmission(Store.State, entry));
        Service = new(Store, Npc, TimeProvider.System, valid ?? (p => p == AdventureInitialPolicy.Spawn));
    }
    public void Dispose() { Npc.Dispose(); _worlds.Dispose(); Store.Dispose(); }
}
