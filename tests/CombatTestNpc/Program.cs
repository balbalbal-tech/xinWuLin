using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

string root = Path.Combine(Path.GetTempPath(), "combat-test-npc-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(root); int checks = 0; bool passed = false;
if(args.Length != 3 || args[2] is not ("quick" or "capacity")) throw new ArgumentException("report.json, composed production tree and quick|capacity required");
string phase = args[2]; bool itemIntegrationRan = false;
QaEnvironment.Initialize(Path.GetFullPath(args[1]));
void Check(bool pass, string label) { checks++; if (!pass) throw new InvalidOperationException("assertion:" + label); }
void Reject(Action action, string label) { checks++; try { action(); } catch (InvalidDataException) { return; } throw new InvalidOperationException("accepted:" + label); }
byte[] Snapshot(BusinessStore store) => JsonSerializer.SerializeToUtf8Bytes(store.State, BusinessStore.Json);
OnlineState Copy(OnlineState value) => JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(value, BusinessStore.Json), BusinessStore.Json)!;
try
{
    if (phase == "quick")
    {
    using (var f = new Fixture(Path.Combine(root, "disabled"), false))
    {
        Check(f.Store.State.CombatTestWorld is null, "default-off has no marker or player mutation");
        Check(f.Service.Open(f.Caller).Code == "combat_test_disabled", "default-off open refused");
        Check(f.Service.Command(f.Caller, new()).Code == "combat_test_disabled", "default-off command refused");
        byte[] ordinaryBefore = Snapshot(f.Store), ordinaryDisk = File.ReadAllBytes(f.File);
        Reject(() => f.Store.EnableCombatTestWorld(true, f.Clock.GetUtcNow().ToUnixTimeMilliseconds()), "populated ordinary save cannot be relabeled");
        Check(ordinaryBefore.SequenceEqual(Snapshot(f.Store)) && ordinaryDisk.SequenceEqual(File.ReadAllBytes(f.File)), "ordinary save unchanged after rejected opt-in");
    }
    byte[] ordinaryOpenDisk = File.ReadAllBytes(Path.Combine(root, "disabled", "business-world.json"));
    Reject(() => { using var rejected = QaEnvironment.OpenStore(Path.Combine(root, "disabled"), true); }, "ordinary populated store rejects test flag before normal validation");
    Check(ordinaryOpenDisk.SequenceEqual(File.ReadAllBytes(Path.Combine(root, "disabled", "business-world.json"))), "flag rejection preserves ordinary disk bytes");
    using (var ordinary = QaEnvironment.OpenStore(Path.Combine(root, "disabled"), false))
        Check(ordinary.State.CombatTestWorld is null && ordinary.State.Gameplay.Actors[1].Level == 1, "ordinary cold default-off profile unchanged");
    string happy = Path.Combine(root, "happy"); CombatTestActionRequest level, learn; string learnedHash;
    using (var f = new Fixture(happy, true))
    {
        Check(CombatTestCatalog.Definitions.Count == 1245 && CombatTestCatalog.Definitions.Count(s => s.IsDerived) == 512, "all pinned school source rows classified");
        Check(CombatTestCatalog.EarnedPotential(1, 60) == 333 && CombatTestCatalog.Thresholds[61] == 2672969, "complete original growth rows");
        var world = f.Store.State; var player = world.AdventurePlayers[1]; var actor = world.Gameplay.Actors[1];
        f.Contact = false; Check(!f.Service.Open(f.Caller).Accepted, "cannot remotely open NPC"); f.Contact = true;
        Check(f.Service.Open(f.Caller).Accepted, "server contact menu opens"); level = f.Request("level-60", 1);
        var result = f.Service.Command(f.Caller, level);
        Check(result is { Accepted: true, Saved: true, WasReplay: false }, "level60 committed");
        Check(actor.Level == 60 && actor.Potential == 333 && player.Hp == 3000 && player.MaxHp == 3000 &&
            world.CombatTestWorld!.Players[1].Resources is { Mana: 70, MaxMana: 70, Stamina: 100, MaxStamina: 100 }, "canonical level potential HP MP and declared stamina");
        Check(ReferenceEquals(world, f.Store.State) && ReferenceEquals(actor, f.Store.State.Gameplay.Actors[1]) && ReferenceEquals(player, f.Store.State.AdventurePlayers[1]), "held canonical references preserved");
        byte[] before = Snapshot(f.Store), disk = File.ReadAllBytes(f.File);
        Check(f.Service.Command(f.Caller, level) is { Accepted: true, WasReplay: true } && before.SequenceEqual(Snapshot(f.Store)) && disk.SequenceEqual(File.ReadAllBytes(f.File)), "same nonce replay has zero effects");
        Check(f.Service.Command(f.Caller, level with { Action = "learn-all-skills" }).Code == "combat_test_operation_conflict", "same nonce different action rejected");
        f.Contact = false; Check(f.Service.Command(f.Caller, level).WasReplay, "durable observational replay does not require stale menu");
        f.Authenticated = false; Check(!f.Service.Command(f.Caller, level).Accepted && f.Service.View(f.Caller) is null, "revoked auth cannot replay or query actor"); f.Authenticated = true; f.Contact = true;
        Check(f.Service.Open(f.Caller).Accepted, "separate learning menu opens"); learn = f.Request("learn-all-skills", 2);
        result = f.Service.Command(f.Caller, learn);
        Check(result.Accepted && world.CombatTestWorld!.Players[1].Learned.Count == 1245 && world.CombatTestWorld.Players[1].Learned.Values.All(x => x == 1), "one independent learning action grants each source row once");
        var first = f.Service.View(f.Caller)!; learnedHash = first.LearnedSkillsSha256;
        Check(first.Skills.Count == 48 && first.SkillPageCount == 26 && first.LearnedSkillCount == 1245 && first.Level == 60, "wire paging count and canonical level");
        Check(first.Skills.All(s => !s.Executable && s.ExecutionKind == "unsupported"), "base service never invents executable effects");
        var all = Enumerable.Range(0, first.SkillPageCount).SelectMany(page => f.Service.View(f.Caller, page)!.Skills).ToArray();
        Check(all.Length == 1245 && all.Select(s => s.SkillId).Distinct().Count() == 1245 && f.Service.View(f.Caller, -1) is null && f.Service.View(f.Caller, 26) is null, "bounded exact page coverage");
        foreach (int page in Enumerable.Range(0, 26)) Check(WireJson.Encode(new CombatTestReply { State = f.Service.View(f.Caller, page) }).Length < FrameCodec.MaxPayload, "actual wire page budget " + page);
        Check(f.Service.Command(f.Caller, learn with { RequestId = "new-rpc", MenuToken = "retired", MovementSession = "new-session" }).WasReplay, "cold/transport session-independent exact semantic nonce");
        Check(f.Service.Command(f.Caller with { Account = "other" }, learn).Code == "combat_test_owner_required", "account cannot acquire someone else's test ownership");
        Check(f.Service.Open(f.Caller).Accepted, "repeat menu"); var duplicate = f.Request("level-60", 3);
        before = Snapshot(f.Store); Check(f.Service.Command(f.Caller, duplicate).Code == "combat_test_already_level60" && before.SequenceEqual(Snapshot(f.Store)), "new nonce repeated level is a no-op");
        // Synthetic boundary state is used only to exercise the real admission
        // helper; it is never saved or presented as a valid combat ledger.
        var boundary = Copy(world); var bt = boundary.CombatTestWorld!.Players[1];
        bt.Receipts = Enumerable.Range(0, CombatTestService.MaximumReceipts - 1).Select(_ => new StoredCombatTestReceipt()).ToList();
        Check(CombatTestService.MutationCapacityCode(boundary, 1, "travel-out") == "combat_test_return_capacity_reserved", "departure cannot consume last return receipt");
        boundary.AdventurePlayers[1].Position = boundary.AdventurePlayers[1].Position with { Map = 105 };
        Check(CombatTestService.MutationCapacityCode(boundary, 1, "cast-skill") == "combat_test_return_capacity_reserved" &&
            CombatTestService.MutationCapacityCode(boundary, 1, "travel-return") == "", "field receipts preserve one return");
        Check(CombatTestService.ReturnReserveBytes(boundary) == 16 * 1024 && CombatTestService.ReturnActorReserveBytes(boundary) == 512, "field byte reservations are global and actor scoped");
        bt.Receipts.Clear(); boundary.Gameplay.Actors[1].Revision = AdventureInitialPolicy.MaximumRevision - 2;
        Check(CombatTestService.MutationCapacityCode(boundary, 1, "cast-skill") == "combat_test_return_capacity_reserved" &&
            CombatTestService.MutationCapacityCode(boundary, 1, "travel-return") == "", "field final actor revision reserved for return");
        boundary.Gameplay.Actors[1].Revision = 3; boundary.AdventurePlayers[1].Revision = AdventureInitialPolicy.MaximumRevision - 2;
        Check(CombatTestService.MutationCapacityCode(boundary, 1, "use-potion") == "combat_test_return_capacity_reserved" &&
            CombatTestService.MutationCapacityCode(boundary, 1, "travel-return") == "", "field final player revision reserved for return");
        var forged = Copy(world); forged.Gameplay.Actors[1].Potential++;
        Reject(() => BusinessStore.Validate(forged), "forged potential rejected on cold validator");
        forged = Copy(world); forged.CombatTestWorld!.Players[1].Learned.Remove(35);
        Reject(() => BusinessStore.Validate(forged), "partial forged learned set rejected");
        forged = Copy(world); forged.CombatTestWorld!.Players[1].Receipts[1].OperationId = forged.CombatTestWorld.Players[1].Receipts[0].OperationId;
        Reject(() => BusinessStore.Validate(forged), "duplicate durable receipt rejected");
    }
    byte[] testOpenDisk = File.ReadAllBytes(Path.Combine(happy, "business-world.json"));
    Reject(() => { using var rejected = QaEnvironment.OpenStore(happy, false); }, "default-off store fails before marked save domain validation");
    Check(testOpenDisk.SequenceEqual(File.ReadAllBytes(Path.Combine(happy, "business-world.json"))), "store mode rejection preserves disk bytes");
    using (var store = QaEnvironment.OpenStore(happy, true))
    {
        byte[] testBefore = Snapshot(store), testDisk = File.ReadAllBytes(Path.Combine(happy, "business-world.json"));
        Reject(() => new CombatTestService(store, false, (_, _) => null, _ => null, () => true, new TestClock()), "marked test save cannot reopen in ordinary mode");
        Check(testBefore.SequenceEqual(Snapshot(store)) && testDisk.SequenceEqual(File.ReadAllBytes(Path.Combine(happy, "business-world.json"))), "disabled reopening leaves marked save byte-identical");
        var service = new CombatTestService(store, true, (_, _) => null, _ => null, () => true, new TestClock());
        var caller = new CombatTestCaller(1, 1, "testowner", 1);
        Check(service.Command(caller, level).WasReplay && service.Command(caller, learn).WasReplay, "cold replays no extra grants");
        Check(service.View(caller)!.LearnedSkillsSha256 == learnedHash && store.State.Gameplay.Actors[1].Level == 60, "cold state and learned hash preserved");
    }
    using (var f = new Fixture(Path.Combine(root, "pre-replace"), true))
    {
        f.Service.Open(f.Caller); var request = f.Request("level-60", 4); byte[] before = Snapshot(f.Store), disk = File.ReadAllBytes(f.File);
        f.Store.BeforeReplace = () => throw new IOException("controlled before replacement"); var result = f.Service.Command(f.Caller, request);
        Check(!result.Accepted && !result.Saved && !f.Service.Faulted && !f.Store.WholeTransitionUnpublished, "definite pre-replace failure remains retryable");
        Check(before.SequenceEqual(Snapshot(f.Store)) && disk.SequenceEqual(File.ReadAllBytes(f.File)), "failed proposal fully discarded");
        f.Store.BeforeReplace = null; Check(f.Service.Command(f.Caller, request).Accepted, "same failed intent safely retried");
    }
    string uncertain = Path.Combine(root, "post-replace"); CombatTestActionRequest recover;
    using (var f = new Fixture(uncertain, true))
    {
        f.Service.Open(f.Caller); recover = f.Request("level-60", 5); byte[] before = Snapshot(f.Store), disk = File.ReadAllBytes(f.File);
        f.Store.AfterWholeTransitionReplace = () => throw new IOException("controlled after durable replacement"); var result = f.Service.Command(f.Caller, recover);
        Check(!result.Accepted && !result.Saved && f.Service.Faulted && f.Store.WholeTransitionUnpublished, "committed-but-unpublished failure fails closed");
        Check(before.SequenceEqual(Snapshot(f.Store)) && !disk.SequenceEqual(File.ReadAllBytes(f.File)), "post-replace never rewrites stale memory to disk");
        Check(f.Service.View(f.Caller) is null, "ambiguous live state is never observable as actor data");
        Check(f.Service.Command(f.Caller, recover).Code == "combat_test_recovery_required", "ambiguous state cannot reexecute");
    }
    using (var store = QaEnvironment.OpenStore(uncertain, true))
    {
        var service = new CombatTestService(store, true, (_, _) => null, _ => null, () => true, new TestClock());
        Check(service.Command(new(1, 1, "testowner", 1), recover).WasReplay && store.State.Gameplay.Actors[1].Potential == 333, "cold recovery observes one durable grant");
    }
    using (var f = new Fixture(Path.Combine(root, "stale-fence"), true))
    {
        f.Service.Open(f.Caller); var request = f.Request("level-60", 6); byte[] before = Snapshot(f.Store), disk = File.ReadAllBytes(f.File);
        f.Service.BeforeStageForTest = _ => f.Authenticated = false;
        Check(!f.Service.Command(f.Caller, request).Accepted && before.SequenceEqual(Snapshot(f.Store)) && disk.SequenceEqual(File.ReadAllBytes(f.File)), "final auth fence rejects revoked owner before commit");
        f.Authenticated = true; f.Service.BeforeStageForTest = null;
        Check(f.Service.Command(f.Caller, request) is { Accepted: true, Saved: true, WasReplay: false }, "same intent succeeds once after authority restoration");
    }
    foreach (bool expires in new[] { false, true })
    {
        using var f = new Fixture(Path.Combine(root, expires ? "expiry-at-final-replace" : "revocation-at-final-replace"), true);
        f.Service.Open(f.Caller); var request = f.Request("level-60", expires ? 8 : 7);
        byte[] before = Snapshot(f.Store), disk = File.ReadAllBytes(f.File);
        f.Store.BeforeReplace = () =>
        {
            if (expires) f.AuthorizedUntilUnixMs = f.Clock.GetUtcNow().ToUnixTimeMilliseconds();
            else f.Authenticated = false;
        };
        var result = f.Service.Command(f.Caller, request);
        Check(!result.Accepted && !f.Service.Faulted && !f.Store.WholeTransitionUnpublished, "authority loss at exact pre-replace fence is noncommitted:" + expires);
        Check(before.SequenceEqual(Snapshot(f.Store)) && disk.SequenceEqual(File.ReadAllBytes(f.File)) && f.Service.View(f.Caller) is null,
            "final fence revoked/expired delegate blocks write and actor query:" + expires);
        f.Store.BeforeReplace = null; f.Authenticated = true; f.AuthorizedUntilUnixMs = long.MaxValue;
        Check(f.Service.Command(f.Caller, request) is { Accepted: true, Saved: true, WasReplay: false }, "re-authorized owner may safely retry uncommitted nonce:" + expires);
    }
    if (args.Length >= 2)
    {
        string sourceRoot = QaEnvironment.ItemsRoot;
        using var f = new Fixture(Path.Combine(root, "items-validator-integration"), true);
        var items = new CombatTestItemPolicy(sourceRoot);
        f.Service.ApplyExtraCommand = (state, id, q, now) => items.Apply(state, id, q.Action, q.ItemInstanceId, q.ItemGeneration, q.EquipmentSlot, q.OperationId, now);
        f.Service.Open(f.Caller); var grant = f.Request("grant-equipment", 50);
        var result = f.Service.Command(f.Caller, grant);
        Check(result.Accepted && result.Saved, "real equipment grant passes all ordinary/test store validators");
        var p = f.Store.State.AdventurePlayers[1];
        Check(p.Inventory.Items.Count == 19 && p.Inventory.Version == 2 && p.Inventory.Equipment.Count == 0, "level1 equipment enters only canonical bag");
        f.Service.Open(f.Caller); result = f.Service.Command(f.Caller, f.Request("level-60", 51));
        Check(result.Accepted && result.Saved && p.Inventory.Equipment.Count == 5, "level60 after grant fills source default empty slots");
        f.Service.Open(f.Caller); result = f.Service.Command(f.Caller, f.Request("grant-potions", 52));
        Check(result.Accepted && result.Saved && p.Inventory.Items.Values.Count(i => i.Genre == 1) == 30, "three real source potion stocks commit through full validator closure");
        BusinessStore.Validate(f.Store.State); itemIntegrationRan = true;
    }
    }
    QaCases.Run(root, Check, phase, Path.Combine(Path.GetDirectoryName(Path.GetFullPath(args[0]))!, "capacity-artifacts"));
    var report = new { status = "passed", phase, checks, itemIntegrationRan, qaMetrics = QaCases.Metrics, scope = "actual in-process production service/store; not TCP, shared outbound race, Godot, or original native parity" };
    string json = JsonSerializer.Serialize(report); Console.WriteLine(json); File.WriteAllText(args[0], json + "\n"); passed = true;
}
finally { if (passed) Directory.Delete(root, true); else Console.Error.WriteLine("FAILED_FIXTURES_RETAINED=" + root); }

internal sealed class TestClock : TimeProvider
{
    private DateTimeOffset now = new(2026, 10, 10, 8, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => now;
    internal void Advance(int milliseconds = 1000) => now = now.AddMilliseconds(milliseconds);
}
internal sealed class Fixture : IDisposable
{
    internal BusinessStore Store { get; }
    internal CombatTestService Service { get; }
    internal TestClock Clock { get; } = new();
    internal bool Authenticated = true, Contact = true;
    internal long AuthorizedUntilUnixMs = long.MaxValue;
    internal CombatTestCaller Caller { get; } = new(1, 1, "testowner", 1);
    internal string File { get; }
    internal CombatTestCombatRules Rules { get; }
    internal Fixture(string path, bool enabled, Jianxia2.BusinessHost.CombatTest.CombatTestCombatRules? rules = null)
    {
        Rules = rules ?? CombatTestCombatRules.Load(null);
        Store = QaEnvironment.OpenStore(path, enabled, Rules); File = Path.Combine(path, "business-world.json");
        Service = new(Store, enabled, (_, _) => Authenticated && Clock.GetUtcNow().ToUnixTimeMilliseconds() < AuthorizedUntilUnixMs ? null : "revoked", _ => Contact ? null : "combat_test_npc_out_of_range", () => true, Clock);
        QaEnvironment.HookService(Service, Rules, Clock);
        var credential = PasswordCredentials.Create("NEW local test fixture password");
        Store.State.Accounts.Add("testowner", new() { Username = "testowner", Salt = credential.Salt, PasswordHash = credential.Hash }); Store.Save();
        string nonce = AdventureInitialPolicy.Digest("creation");
        Store.CreateAdventurePlayer("testowner", AdventureInitialPolicy.CreationKey("testowner", nonce), nonce,
            AdventureInitialPolicy.RequestDigest("测试角色", 1011, "male"), "测试角色", 1011, "male", Clock.GetUtcNow(), (_, _) => () => { });
    }
    internal CombatTestActionRequest Request(string action, int nonce)
    {
        var view = Service.View(Caller)!;
        return new() { RequestId = nonce.ToString(), OperationId = nonce.ToString("x32"), Action = action, Generation = 1,
            ExpectedActorRevision = view.ActorRevision, ExpectedPlayerRevision = view.PlayerRevision, ExpectedTestRevision = view.Revision, MenuToken = view.MenuToken };
    }
    public void Dispose() => Store.Dispose();
}
