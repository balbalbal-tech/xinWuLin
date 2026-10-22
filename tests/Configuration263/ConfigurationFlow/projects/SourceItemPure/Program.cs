using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;

var root = Path.GetFullPath(args.Length == 0 ? ".." : args[0]);
var policyBytes = File.ReadAllBytes(Path.Combine(root, "config/source-item-capabilities.json"));
var sourceBytes = File.ReadAllBytes(Path.Combine(root, "source/weapon.txt"));
var sources = new Dictionary<string, byte[]> { ["settings/item/weapon.txt"] = sourceBytes };
var policyHash = File.ReadAllText(Path.Combine(root, "config/source-item-capabilities.sha256")).Trim();
var catalog = SourceItemCatalog.Load(policyBytes, policyHash, sources);
var definition = catalog.RequireGrant(new(0, 0, 10015));
const string reward = "0,0,10015,1,1,-1,-1,-1,-1,-1,-1";
var results = new List<object>();
string Hash(string s) => SourceItemCatalog.Digest(s);
void Check(bool value, string why = "assertion") { if (!value) throw new Exception(why); }
void Test(string name, Action run) { run(); results.Add(new { name, passed = true }); Console.WriteLine("PASS " + name); }
void Reject(Action action, string? expected = null)
{
    Exception? caught = null;
    try { action(); } catch (Exception e) when (e is InvalidDataException or InvalidOperationException or JsonException or OverflowException) { caught = e; }
    Check(caught is not null, "expected rejection");
    if (expected is not null) Check(caught!.Message.Contains(expected, StringComparison.Ordinal), "wrong rejection: " + caught.Message);
}
SourceItemGrantContext Context(int task = 262, int action = 244, long revision = 3, long sequence = 4) =>
    new(sequence, task, action, Hash("verified task definition " + task), Hash("server finish " + task), Hash("request " + task), 7, 1, revision, revision + 1, 1000 + revision);
SourceItemInventorySnapshot Empty(long revision = 3) => new(7, 1, revision, SharedDynamicInventoryAllocator.DynamicStart, 8, 8, 500,
    Array.AsReadOnly(new long[64]), new Dictionary<int, long>(), new Dictionary<long, SourceInventoryObservedItem>());
AuthorizedTaskItemGrant Authority(SourceItemGrantContext? c = null) => AuthorizedTaskItemGrant.FromCompiledFinish(catalog, c ?? Context(), reward, "侠少护腕");
SourceItemInventorySnapshot Apply(SourceItemInventorySnapshot s, SourceItemGrantProposal p)
{
    var a = p.Append ?? throw new Exception("no append");
    var bag = s.BagCells.ToArray(); bag[a.BagCell] = a.InstanceId;
    var items = s.Items.ToDictionary();
    items.Add(a.InstanceId, new(a.InstanceId, a.InstanceGeneration, a.Quantity, a.Weight, a.Key, a.Name, a.RequiredLevelMetadata, 0, a.DefinitionIdentity));
    return s with { BagCells = Array.AsReadOnly(bag), Items = items, NextInstanceId = p.NextInstanceId, PlayerRevision = p.Receipt.Context.PlayerRevisionAfter };
}
SourceItemCatalog ChangedPolicy(Action<JsonObject> change)
{
    var node = JsonNode.Parse(policyBytes)!.AsObject(); change(node); byte[] bytes = Encoding.UTF8.GetBytes(node.ToJsonString());
    return SourceItemCatalog.Load(bytes, SourceItemCatalog.Digest(bytes), sources);
}
var initial = Empty();
var proposal = TaskOnlySourceItemInventoryAdapter.Stage(catalog, Authority(), initial, [], 3, 50);
var owned = Apply(initial, proposal);
var receipt = proposal.Receipt;
if (args.Contains("--cold"))
{
    var cold = JsonSerializer.Deserialize<ProbeSavedState>(File.ReadAllBytes(Path.Combine(root, "evidence/new-test-task-state.json")))!;
    TaskOnlySourceItemInventoryAdapter.Validate(catalog, cold.Inventory, cold.Receipts);
    Check(cold.Experience == 10 && cold.Completed.SequenceEqual(new[] { 262 }));
    var view = SourceItemInventoryView.Build(catalog, cold.Inventory, cold.Receipts).Single();
    Check(view.Name == "侠少护腕" && !view.CanUse && !view.CanEquip && !view.CombatStatsAvailable);
    Check(TaskOnlySourceItemInventoryAdapter.Stage(catalog, Authority(), cold.Inventory, cold.Receipts, 999, 999).Replayed);
    Console.WriteLine("PASS independent-process cold read and no-repeat grant (pure adapter fixture, not Host)");
    return;
}
Test("whole-source 671894 bytes, 2772 physical data rows, 2738 descriptors, one admitted capability", () =>
{
    Check(sourceBytes.Length == 671894 && catalog.Rows.Count == 2772 && catalog.Rows.Count(r => r.Key is not null) == 2738 && catalog.Grants.Count == 1);
    Check(definition.Row.Cells.Count == 30 && definition.Row.Headers.Count == 30 && definition.Row.Origin.PhysicalLine == 988);
    Check(definition.Row.Cells[5] == "" && definition.Row.Cells[7] == "40" && definition.Row.Cells[9] == "10;20" && definition.Row.Cells[10] == "9;17");
    Check(definition.Name == "侠少护腕" && definition.Weight == 35 && definition.RequiredLevelMetadata == 1);
    Check(!definition.CanUse && !definition.CanEquip && !definition.HasExecutableCombatStats);
});
Test("trusted full directory loading rejects bad policy pin and symlinks", () =>
{
    string dir = Path.Combine(Path.GetTempPath(), "source-item-catalog-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(Path.Combine(dir, "original/settings/item"));
    File.WriteAllBytes(Path.Combine(dir, "source-item-capabilities.json"), policyBytes);
    File.WriteAllBytes(Path.Combine(dir, "original/settings/item/weapon.txt"), sourceBytes);
    Check(SourceItemCatalog.LoadDirectory(dir, policyHash).RequireGrant(new(0,0,10015)).Identity == definition.Identity);
    Reject(() => SourceItemCatalog.LoadDirectory(dir, Hash("not authority")), "source_item_policy_hash");
    string linked = dir + "-linked"; Directory.CreateSymbolicLink(linked, dir);
    Reject(() => SourceItemCatalog.LoadDirectory(linked, policyHash), "source_item_symlink");
});
Test("parsed tuple and same name do not grant permission", () =>
{
    Check(catalog.Rows.Any(r => r.Key == new SourceItemKey(0, 0, 1) && r.Cells[0] == "侠少护腕"));
    Reject(() => catalog.RequireGrant(new(0, 0, 1)), "capability_missing");
    Reject(() => catalog.RequireGrant(new(0, 0, 10001)), "capability_missing");
});
Test("whole file tamper, extracted row substitute, incorrect policy hash rejected", () =>
{
    var altered = (byte[])sourceBytes.Clone(); altered[100] ^= 1;
    Reject(() => SourceItemCatalog.Load(policyBytes, policyHash, new Dictionary<string, byte[]> { ["settings/item/weapon.txt"] = altered }), "whole_source_identity");
    Reject(() => SourceItemCatalog.Load(policyBytes, policyHash, new Dictionary<string, byte[]> { ["settings/item/weapon.txt"] = Encoding.UTF8.GetBytes(string.Join('\t', definition.Row.Cells)) }), "whole_source_identity");
    Reject(() => SourceItemCatalog.Load(policyBytes, Hash("other policy"), sources), "policy_hash");
});
Test("row hash, line, tuple, duplicate grants and unsupported equip capability rejected", () =>
{
    Reject(() => ChangedPolicy(n => n["grants"]![0]!["rowSha256"] = Hash("altered")), "row_identity");
    Reject(() => ChangedPolicy(n => n["grants"]![0]!["physicalLine"] = 25), "row_identity");
    Reject(() => ChangedPolicy(n => n["grants"]![0]!["key"]!["particular"] = 1), "row_identity");
    Reject(() => ChangedPolicy(n => n["grants"]!.AsArray().Add(n["grants"]![0]!.DeepClone())), "duplicate_grant");
    Reject(() => ChangedPolicy(n => n["grants"]![0]!["capabilities"] = new JsonArray("grant", "equip")), "capability_unsupported");
});
Test("no arbitrary AddItem flags, count, source tuple or display-name substitution", () =>
{
    Reject(() => AuthorizedTaskItemGrant.FromCompiledFinish(catalog, Context(), reward.Replace("10015", "1"), "侠少护腕"), "capability_missing");
    Reject(() => AuthorizedTaskItemGrant.FromCompiledFinish(catalog, Context(), reward, "刀"), "not_admitted");
    Reject(() => AuthorizedTaskItemGrant.FromCompiledFinish(catalog, Context(), "0,0,10015,2,1,-1,-1,-1,-1,-1,-1", "侠少护腕"), "not_admitted");
    Reject(() => AuthorizedTaskItemGrant.FromCompiledFinish(catalog, Context(), reward.Replace(",1,-1", ",2,-1"), "侠少护腕"), "not_admitted");
    Reject(() => AuthorizedTaskItemGrant.FromCompiledFinish(catalog, Context(), "+" + reward, "侠少护腕"), "arguments");
    Reject(() => Authority(Context() with { TaskDefinitionIdentity = "client says yes" }), "authorization_shape");
});
Test("same mechanism new source item enabled by configuration alone, not hard-coded 10015", () =>
{
    var row = catalog.Rows.Single(r => r.Key == new SourceItemKey(0, 0, 10001));
    var changed = ChangedPolicy(n =>
    {
        var g = n["grants"]![0]!.DeepClone(); g["key"]!["particular"] = 10001;
        g["physicalLine"] = row.Origin.PhysicalLine; g["rowSha256"] = row.Origin.RowSha256; n["grants"]!.AsArray().Add(g);
    });
    var auth = AuthorizedTaskItemGrant.FromCompiledFinish(changed, Context(9000, 9001), "0,0,10001,1,1,-1,-1,-1,-1,-1,-1", "飞鱼手");
    var p = TaskOnlySourceItemInventoryAdapter.Stage(changed, auth, Empty(), [], 3, 50);
    Check(p.Append!.Name == "飞鱼手" && p.Append.Key.Particular == 10001 && p.Append.InstanceId == 10);
    Check(SourceItemInventoryView.Build(changed, Apply(Empty(), p), new[] { p.Receipt }).Single().Name == "飞鱼手");
});
Test("proposal has real descriptor/name/weight, one bag cell, no equipment or usable stats", () =>
{
    Check(proposal.Append is { InstanceId: 10, Quantity: 1, BagCell: 0, Name: "侠少护腕", Weight: 35 });
    Check(proposal.NextInstanceId == 11 && !proposal.Replayed && initial.Items.Count == 0 && initial.NextInstanceId == 10 && initial.BagCells.All(i => i == 0));
    TaskOnlySourceItemInventoryAdapter.Validate(catalog, owned, new[] { receipt });
    var view = SourceItemInventoryView.Build(catalog, owned, new[] { receipt }).Single();
    Check(view.SourceKey == new SourceItemKey(0, 0, 10015) && view.Name == "侠少护腕" && view.Capability == "grant-only");
    Check(!view.CanEquip && !view.CanUse && !view.CombatStatsAvailable && view.PresentationKind == "NEW-text-placeholder-not-source-art");
});
Test("durable replay returns no append, changed operation refuses repeat", () =>
{
    var replay = TaskOnlySourceItemInventoryAdapter.Stage(catalog, Authority(), owned, new[] { receipt }, 999, 999);
    Check(replay.Replayed && replay.Append is null && replay.NextInstanceId == 11 && replay.Receipt == receipt);
    Reject(() => TaskOnlySourceItemInventoryAdapter.Stage(catalog, Authority(Context() with { OperationId = Hash("repeat") }), owned, new[] { receipt }, 3, 50), "duplicate_finish_conflict");
});
Test("stale revision, wrong owner/generation, source reserve, full bag fail without mutation", () =>
{
    string before = JsonSerializer.Serialize(initial);
    Reject(() => TaskOnlySourceItemInventoryAdapter.Stage(catalog, Authority(Context() with { OwnerGeneration = 2 }), initial, [], 3, 50), "owner_or_generation");
    Reject(() => TaskOnlySourceItemInventoryAdapter.Stage(catalog, Authority(Context() with { OwnerId = 8 }), initial, [], 3, 50), "owner_or_generation");
    Reject(() => TaskOnlySourceItemInventoryAdapter.Stage(catalog, Authority(Context(revision: 2)), initial, [], 3, 50), "stale");
    Reject(() => TaskOnlySourceItemInventoryAdapter.Stage(catalog, Authority(), initial with { MaximumWeight = 49 }, [], 3, 50), "free_weight");
    Reject(() => TaskOnlySourceItemInventoryAdapter.Stage(catalog, Authority(), initial with { Width = 2, Height = 1, BagCells = new long[2] }, [], 3, 50), "free_cells");
    var full = initial with { NextInstanceId = 74, BagCells = Enumerable.Range(10, 64).Select(n => (long)n).ToArray(), Items = Enumerable.Range(10, 64).ToDictionary(n => (long)n, n => new SourceInventoryObservedItem(n, 1, 1, 0)) };
    Reject(() => SourceItemGrantPolicy.Stage(Authority(), full, null, [], 3, 50), "free_cells");
    Check(before == JsonSerializer.Serialize(initial));
});
Test("duplicate location, forged metadata, equipped reward and missing actual item rejected", () =>
{
    var cells = owned.BagCells.ToArray(); cells[1] = 10;
    Reject(() => TaskOnlySourceItemInventoryAdapter.Validate(catalog, owned with { BagCells = cells }, new[] { receipt }), "bag_ownership");
    var wrong = owned.Items.ToDictionary(); wrong[10] = wrong[10] with { Name = "刀" };
    Reject(() => SourceItemInventoryView.Build(catalog, owned with { Items = wrong }, new[] { receipt }), "actual_inventory_mismatch");
    cells = owned.BagCells.ToArray(); cells[0] = 0;
    Reject(() => TaskOnlySourceItemInventoryAdapter.Validate(catalog, owned with { BagCells = cells, Equipment = new Dictionary<int, long> { [2] = 10 } }, new[] { receipt }), "task_only_inventory_membership");
    Reject(() => TaskOnlySourceItemInventoryAdapter.Validate(catalog, Empty() with { NextInstanceId = 11 }, new[] { receipt }), "membership");
    Reject(() => TaskOnlySourceItemInventoryAdapter.Validate(catalog, owned, new[] { receipt, receipt }), "duplicate");
    Reject(() => SourceItemInventoryView.Build(catalog, owned, new[] { receipt with { DefinitionIdentity = Hash("forged") } }), "view_definition");
});
Test("one shared historical allocator unites weapon medicine task and reserves 1-9", () =>
{
    var owner = new DynamicInventoryOwner(7, 1);
    ValidatedDynamicInventoryProducer Producer(string kind, long id, long revision) => new(owner, kind,
        new[] { new DynamicInventoryGrantStamp(id, 1000 + revision, revision, Hash(kind + " operation"), Hash(kind + " receipt")) });
    var producers = new[] { Producer("equipment-owner5", 10, 2), Producer("medicine-owner3-including-consumed", 11, 3), Producer("task", 12, 4) };
    Check(SharedDynamicInventoryAllocator.ExpectedNext(owner, producers) == 13);
    Check(SharedDynamicInventoryAllocator.ExpectedNext(owner, []) == 10);
    Check(SharedDynamicInventoryAllocator.Validate(owner, producers, 13) == 13);
    Check(SharedDynamicInventoryAllocator.Reserve(owner, producers, 13, 4, 1).InstanceIds.Single() == 13);
    Reject(() => SharedDynamicInventoryAllocator.Validate(owner, new[] { producers[0], producers[2] }, 13), "union_gap");
    Reject(() => SharedDynamicInventoryAllocator.Validate(owner, new[] { producers[0], Producer("medicine", 10, 3) }, 12), "union_gap");
    Reject(() => SharedDynamicInventoryAllocator.Validate(owner, new[] { Producer("task", 8, 2) }, 9), "grant_shape");
    Reject(() => SharedDynamicInventoryAllocator.Validate(owner, new[] { Producer("task", 9, 2) }, 10), "grant_shape");
    Reject(() => SharedDynamicInventoryAllocator.Validate(owner, producers, 12), "actual_next");
    Reject(() => SharedDynamicInventoryAllocator.Validate(new(7, 2), producers, 13), "producer_owner");
});
Test("root cross-producer revisions remain strict, client string equality cannot merge transactions", () =>
{
    var owner = new DynamicInventoryOwner(7, 1); string same = Hash("same client string");
    var p = new ValidatedDynamicInventoryProducer(owner, "task", new[] {
        new DynamicInventoryGrantStamp(10, 100, 4, same, Hash("r1")), new DynamicInventoryGrantStamp(11, 100, 4, same, Hash("r2")) });
    Reject(() => SharedDynamicInventoryAllocator.Validate(owner, new[] { p }, 12), "union_gap_duplicate_or_order");
    Reject(() => SharedDynamicInventoryAllocator.Reserve(owner, [], 10, 1, 2), "count");
});
Test("allocation exhaustion boundary never wraps, restarts or reuses low ids", () =>
{
    SharedDynamicInventoryAllocator.RequireCapacity(int.MaxValue - 1L, 1);
    Reject(() => SharedDynamicInventoryAllocator.RequireCapacity(int.MaxValue, 1), "exhausted");
    Reject(() => SharedDynamicInventoryAllocator.RequireCapacity(long.MaxValue, 1), "capacity_domain");
    Reject(() => SharedDynamicInventoryAllocator.RequireCapacity(9, 1), "capacity_domain");
    Reject(() => SharedDynamicInventoryAllocator.Validate(new(7, 1), [], int.MaxValue), "actual_next");
});
Test("forged allocation cannot bypass shared next/owner/reservation checks", () =>
{
    Reject(() => SourceItemGrantPolicy.Stage(Authority(), initial, new(new(7, 1), 3, 10, 12, new long[] { 11 }), [], 3, 50), "shared_allocation");
    Reject(() => SourceItemGrantPolicy.Stage(Authority(), initial, new(new(7, 2), 3, 10, 11, new long[] { 10 }), [], 3, 50), "shared_allocation");
});
Test("proposal composition fixture: failed write leaves item EXP flag and next unchanged; retry exact once", () =>
{
    var live = new ProbeSavedState(initial, [], 0, []); string before = JsonSerializer.Serialize(live);
    var candidate = new ProbeSavedState(owned, new[] { receipt }, 10, new[] { 262 });
    try { throw new IOException("injected write failure before publish"); } catch (IOException) { }
    Check(JsonSerializer.Serialize(live) == before && live.Inventory.NextInstanceId == 10 && live.Experience == 0);
    // This proves composition of the pure proposal only. Actual Host fsync/rename failure tests are the task owner's integration gate.
    live = candidate; Check(live.Inventory.Items.Count == 1 && live.Inventory.NextInstanceId == 11 && live.Experience == 10 && live.Completed.Length == 1);
    File.WriteAllBytes(Path.Combine(root, "evidence/new-test-task-state.json"), JsonSerializer.SerializeToUtf8Bytes(live));
});
Test("existing verified root operation hashes retain uppercase spelling without weakening receipt hashes", () =>
{
    var owner = new DynamicInventoryOwner(7, 1);
    var stamp = new DynamicInventoryGrantStamp(10, 100, 4, Hash("native uppercase operation").ToUpperInvariant(), Hash("receipt"));
    var producer = new ValidatedDynamicInventoryProducer(owner, "root-medicine", new[] { stamp });
    Check(SharedDynamicInventoryAllocator.ExpectedNext(owner, new[] { producer }) == 11);
    Reject(() => SharedDynamicInventoryAllocator.ExpectedNext(owner, new[] { producer with { AllHistoricalGrants = new[] { stamp with { ReceiptIdentity = stamp.ReceiptIdentity.ToUpperInvariant() } } } }));
    Reject(() => SharedDynamicInventoryAllocator.ExpectedNext(owner, new[] { producer with { AllHistoricalGrants = new[] { stamp with { OperationId = new string('Z',64) } } } }));
});
Test("shared wire capability and task-bound receipt validate exact bag metadata only", () =>
{
    var cap = SourceItemWireProjection.Capability(definition);
    var wire = SourceItemWireProjection.Receipt(receipt);
    var binding = new SourceItemTaskGrantBinding(262, 244, receipt.Context.TaskDefinitionIdentity, definition.Identity, reward);
    var entry = new SourceItemGrantBagEntry(10, 1, 0, 0, 10015, "侠少护腕", 1, 0, 0, 35, 1, definition.Identity);
    bool Valid(SourceItemGrantCapability c, SourceItemTaskGrantBinding b, SourceItemGrantReceiptView r, SourceItemGrantBagEntry i) =>
        SourceItemGrantContract.IsBagStateValid(new[] { c }, new[] { b }, new[] { r }, new[] { i }, policyHash, 7, 1, 4);
    Check(Valid(cap, binding, wire, entry));
    Check(!Valid(cap with { Name = "刀" }, binding, wire, entry));
    Check(!Valid(cap with { Weight = 0 }, binding, wire, entry));
    Check(!Valid(cap with { CanEquip = true }, binding, wire, entry));
    Check(!Valid(cap with { SourceIdentity = Hash("fake") }, binding, wire, entry));
    Check(!Valid(cap, binding with { TaskId = 999 }, wire, entry));
    Check(!Valid(cap, binding, wire with { OwnerId = 8 }, entry));
    Check(!Valid(cap, binding, wire with { InstanceId = 11 }, entry));
    Check(!Valid(cap, binding, wire, entry with { Name = "刀" }));
    Check(!Valid(cap, binding, wire, entry with { EquipmentSlot = 2 }));
    Check(!Valid(cap, binding, wire, entry with { Particular = 1 }));
    Check(!SourceItemGrantContract.IsBagStateValid(new[] { cap }, new[] { binding }, new[] { wire }, Array.Empty<SourceItemGrantBagEntry>(), policyHash, 7, 1, 4));
});
Test("shared source hashes and receipt binding are culture independent", () =>
{
    var prior = System.Globalization.CultureInfo.CurrentCulture;
    try
    {
        var unusual = (System.Globalization.CultureInfo)System.Globalization.CultureInfo.GetCultureInfo("ar-SA").Clone();
        unusual.NumberFormat.NegativeSign = "!";
        System.Globalization.CultureInfo.CurrentCulture = unusual;
        var cultureCatalog = SourceItemCatalog.Load(policyBytes, policyHash, sources);
        Check(cultureCatalog.RequireGrant(new(0, 0, 10015)).Identity == definition.Identity);
        var cap = SourceItemWireProjection.Capability(definition);
        var wire = SourceItemWireProjection.Receipt(receipt);
        Check(SourceItemGrantContract.IsCapabilityValid(cap));
        Check(wire.ReceiptIdentity == SourceItemGrantContract.ReceiptIdentity(wire));
    }
    finally { System.Globalization.CultureInfo.CurrentCulture = prior; }
});
File.WriteAllText(Path.Combine(root, "evidence/pure-test-results.json"), JsonSerializer.Serialize(new {
    scope = "independent source IR, shared allocator core, read-only snapshot, append proposal; not Host/Shared/Client integration",
    passed = results.Count, policyHash, rows = catalog.Rows.Count, parsedDescriptors = catalog.Rows.Count(r => r.Key is not null), tests = results
}, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"PASS {results.Count} independent tests; Host integration remains pending");
internal sealed record ProbeSavedState(SourceItemInventorySnapshot Inventory, SourceItemGrantReceipt[] Receipts, long Experience, int[] Completed);
