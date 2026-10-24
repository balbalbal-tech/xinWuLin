using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using StarterStoryReply = Jianxia2.BusinessHost.StarterStory.StarterStoryReply;

string root = Path.GetFullPath(args[0]);
string output = Path.GetFullPath(args[1]);
if (Directory.Exists(output)) throw new Exception("fresh output required");
Directory.CreateDirectory(output);
const string oldPolicyIdentity = "284802d3eb0c8fd76ff7a02ef777a6196cebe2be0f64c8ed43b2e1b471d41e2b";
const string oldCatalogIdentity = "c4bf4ba1626ca96967f13c086dc4d5baa1a7814265bafb530453f53f5dfbaa05";
const string bundleRaw = "2,96,1,1";
const string bundleName = "新手上衣包";
int behaviorChecks = 0, sourceCapabilityChecks = 0, parserChecks = 0, symbolChecks = 0, sourceDocuments = 0, pdbGuidChecks = 0;
bool transactionPhase = false;
void Check(bool ok, string label)
{
    if (!ok) throw new Exception(label);
    if (transactionPhase) behaviorChecks++; else sourceCapabilityChecks++;
    Console.WriteLine((transactionPhase ? "PASS behavior: " : "PASS source-capability: ") + label);
}
void ParserCheck(bool ok, string label)
{
    if (!ok) throw new Exception(label);
    parserChecks++;
    Console.WriteLine("PASS parser: " + label);
}
void RejectParser(Action action, string label)
{
    try { action(); }
    catch (InvalidDataException) { ParserCheck(true, label); return; }
    throw new Exception("accepted malformed input: " + label);
}
string Json(object value) => JsonSerializer.Serialize(value, BusinessStore.Json);
T Clone<T>(T value) => JsonSerializer.Deserialize<T>(Json(value!), BusinessStore.Json)!;
string Sha(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
object Symbols(string dll)
{
    using var pe = new PEReader(File.OpenRead(dll));
    var cv = pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(x => x.Type == DebugDirectoryEntryType.CodeView));
    string pdb = Path.ChangeExtension(dll, "pdb");
    using var provider = MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(pdb));
    var reader = provider.GetMetadataReader();
    if (new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()) != cv.Guid)
        throw new Exception("PDB GUID mismatch: " + dll);
    symbolChecks++; pdbGuidChecks++;
    int documents = 0;
    foreach (var handle in reader.Documents)
    {
        var document = reader.GetDocument(handle);
        string path = reader.GetString(document.Name);
        if (!File.Exists(path)) throw new Exception("PDB source missing: " + path);
        byte[] expected = reader.GetBlobBytes(document.Hash);
        if (expected.Length != 32 || !expected.SequenceEqual(SHA256.HashData(File.ReadAllBytes(path))))
            throw new Exception("PDB current source checksum mismatch: " + path);
        documents++; sourceDocuments++;
        symbolChecks++;
    }
    if (documents == 0) throw new Exception("PDB has no source documents: " + dll);
    return new { assembly = Path.GetFileName(dll), documents, dllSha256 = Sha(File.ReadAllBytes(dll)), pdbSha256 = Sha(File.ReadAllBytes(pdb)) };
}
var symbols = new[] { Symbols(typeof(BusinessStore).Assembly.Location), Symbols(typeof(SourceItemGrantContract).Assembly.Location), Symbols(Assembly.GetExecutingAssembly().Location) };
File.WriteAllText(Path.Combine(output, "symbols.json"), JsonSerializer.Serialize(new { symbolChecks, assemblies = symbols }, new JsonSerializerOptions { WriteIndented = true }));

string originalResources = Path.Combine(root, "server-business/Online/StarterStory/Resources");
var shipping = StarterStoryMobileV2Catalog.Load(originalResources, 2);
Console.WriteLine("SHIPPING_IDENTITY catalog=" + shipping.Identity + " policy=" + shipping.SourceItems.Identity);
Check(shipping.SourceItems.Identity != oldPolicyIdentity && shipping.Identity != oldCatalogIdentity,
    "new shipping source policy propagates into task catalog identity; old identity is not reused");
// Explicit causal identity check: the new binary must reproduce the historical identity
// from the exact old trusted policy, not merely accept a newly observed replacement hash.
byte[] legacyPolicyBytes = File.ReadAllBytes(Path.Combine(root, "tests/SourceBundleGrant/Fixtures/legacy-source-item-capabilities.json"));
Check(Sha(legacyPolicyBytes) == oldPolicyIdentity, "legacy policy fixture is the exact pre-change trusted policy");
string legacyResources = Path.Combine(output, "legacy-policy-test-config");
Directory.CreateDirectory(legacyResources);
foreach (string file in Directory.EnumerateFiles(originalResources, "*", SearchOption.AllDirectories))
{
    string destination = Path.Combine(legacyResources, Path.GetRelativePath(originalResources, file));
    Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
    File.Copy(file, destination);
    if (!File.ReadAllBytes(file).SequenceEqual(File.ReadAllBytes(destination)))
        throw new Exception("legacy task-source copy differs: " + file);
}
string legacyItems = Path.Combine(legacyResources, "source-item-grants");
Directory.CreateDirectory(Path.Combine(legacyItems, "original/settings/item"));
File.WriteAllBytes(Path.Combine(legacyItems, "source-item-capabilities.json"), legacyPolicyBytes);
File.WriteAllText(Path.Combine(legacyItems, "source-item-capabilities.sha256"), oldPolicyIdentity + "\n");
File.Copy(Path.Combine(AppContext.BaseDirectory, "SourceItems/Resources/original/settings/item/weapon.txt"), Path.Combine(legacyItems, "original/settings/item/weapon.txt"));
var legacy = StarterStoryMobileV2Catalog.Load(legacyResources, 2);
Check(legacy.SourceItems.Identity == oldPolicyIdentity && legacy.Identity == oldCatalogIdentity,
    "same new binary recomputes exact historical catalog identity from historical policy");
Check(legacy.Story.Definitions.Keys.Where(x => legacy.Capability(x) == "").Order().SequenceEqual(new[] { 261, 262, 263 }),
    "historical policy configuration still admits exactly original261 262 263");
Check(legacy.SourceItems.Grants.Count == 1 && shipping.SourceItems.Grants.Count == 2
    && legacy.SourceItems.RequireGrant(new(0, 0, 10015)).Row.Origin == shipping.SourceItems.RequireGrant(new(0, 0, 10015)).Row.Origin
    && legacy.SourceItems.RequireGrant(new(0, 0, 10015)).NativeArgumentTail.SequenceEqual(shipping.SourceItems.RequireGrant(new(0, 0, 10015)).NativeArgumentTail),
    "new policy adds one grant while retaining exact original equipment source origin and raw11 tail");
Check(legacy.Story.SourceAdmission!.Tables.Keys.Order().SequenceEqual(shipping.Story.SourceAdmission!.Tables.Keys.Order())
    && legacy.Story.SourceAdmission.Tables.All(table => Json(table.Value) == Json(shipping.Story.SourceAdmission.Tables[table.Key]))
    && Json(legacy.Story.SourceAdmission.NpcRoles) == Json(shipping.Story.SourceAdmission.NpcRoles)
    && legacy.EquipmentEnabled == shipping.EquipmentEnabled && legacy.CashEnabled == shipping.CashEnabled
    && legacy.ExperienceRulesVersion == shipping.ExperienceRulesVersion,
    "all pinned task rows, NPC bindings and runtime modes remain identical across old and new policy");
Check(shipping.Story.Definitions.Keys.Where(x => shipping.Capability(x) == "").Order().SequenceEqual(new[] { 261, 262, 263 }),
    "shipping enabled tasks remain exactly original261 262 263");
foreach (int id in new[] { 264, 265, 266, 267 })
    Check(shipping.Capability(id) != "", "original future task remains fail-closed " + id);
Check(shipping.ItemBindings.All(x => x.TaskId is 261 or 262 or 263) && shipping.ItemBindings.All(x => x.RawSourceArguments != bundleRaw),
    "shipping no task receives the bundle merely because source descriptor is admitted");
var bundle = shipping.SourceItems.RequireGrant(new(2, 96, 1));
Check(bundle is { Name: bundleName, Quantity: 1, SourceArgumentCount: 4, CanGrant: true, CanShowInBag: true, CanEquip: false, CanUse: false, HasExecutableCombatStats: false }
    && bundle.NativeArgumentTail.Count == 0 && bundle.Equipment is null,
    "raw4 descriptor is singleton grant and bag view only, without invented native defaults");
Check(bundle.Row.Origin is { SourcePath: "settings/item/other.txt", PhysicalLine: 5597 }
    && bundle.Row.Origin.RowSha256 == "939d04ade1db436d5924ef8ad3727d2afc5179d331dbe30329cd60c7a957a21d",
    "bundle descriptor remains bound to pinned full GS other table row5597");
var originalPrize = shipping.Story.SourceAdmission!.Tables["prize"].Single(x => x.Id == 253);
Check(originalPrize.Origin == "original-gs-pinned" && originalPrize.Cells[1] == "Item" && originalPrize.Cells[2] == bundleRaw && originalPrize.Cells[3] == bundleName,
    "prize253 supplies original exact four arguments and original name");
StarterStoryActionRules Compile(string raw, string name = bundleName)
{
    string[] row = ["253", "Item", raw, name, "", "", "", "", "", ""];
    using var doc = JsonDocument.Parse(JsonSerializer.Serialize(new[] { new { cells = row } }));
    return StarterStoryActionRules.Compile("", "253", doc.RootElement, shipping.SourceItems);
}
ParserCheck(Compile(bundleRaw).Finish.Single() is { Kind: StarterStoryActionKind.SourceItem, SourceId: 253, Amount: 1, Text: bundleRaw, SourceName: bundleName },
    "normal action compiler preserves exact raw4");
var oldAction = shipping.Story.Definitions[262].Actions!.Finish.Single(x => x.Kind == StarterStoryActionKind.SourceItem);
ParserCheck(shipping.SourceItems.ResolveGrantArguments(oldAction.Text, oldAction.SourceName) is { SourceArgumentCount: 11, Quantity: 1, CanEquip: true },
    "original raw11 equipment action remains admitted unchanged");
string[] malformedArguments = [
    "2,96,1,0", "2,96,1,2", "2,96,1,-1", "2,96,1,01", "2,96,1,+1", "2,96,1,1.0",
    "2,96,1,2147483648", "2,96,1, 1", "2,96,1,1 ", "02,96,1,1", "2,+96,1,1", "2,96,01,1",
    "2,96,1", "2,96,1,1,", "2,96,1,1,0", "2,96,1,1,1,-1,-1,-1,-1,-1",
    "2,96,1,1,1,-1,-1,-1,-1,-1,-1", "2,96,1,1,0,0,0,0,0,0,0", "2,96,1,1,1,-1,-1,-1,-1,-1,-1,-1",
    "2,96,2,1", "2,96,1,1\n", "", "0,0,10015,1"
];
foreach (string raw in malformedArguments)
    RejectParser(() => Compile(raw), "reject malformed count, descriptor or padded/truncated shape: " + Json(raw));
RejectParser(() => Compile(bundleRaw, bundleName + " "), "reward name must exactly match pinned descriptor");

// Policy parser cases use complete pinned source files and a freshly computed test policy digest.
// A trusted policy digest does not waive singleton count or exact raw argument shape restrictions.
string itemResources = Path.Combine(AppContext.BaseDirectory, "SourceItems/Resources");
byte[] policyBytes = File.ReadAllBytes(Path.Combine(itemResources, "source-item-capabilities.json"));
var policyNode = JsonNode.Parse(policyBytes)!.AsObject();
var sourceBytes = policyNode["sources"]!.AsArray().ToDictionary(
    x => x!["sourcePath"]!.GetValue<string>(),
    x => File.ReadAllBytes(Path.Combine(itemResources, "original", x!["sourcePath"]!.GetValue<string>())));
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
string[] otherLines = Encoding.GetEncoding("gb18030").GetString(sourceBytes["settings/item/other.txt"]).Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
Check(otherLines[7848] == "" && shipping.SourceItems.Rows.All(x => x.Origin.SourcePath != "settings/item/other.txt" || x.Origin.PhysicalLine != 7849),
    "pinned other.txt blank physical line7849 is not fabricated into a descriptor");
Check(shipping.SourceItems.Rows.Single(x => x.Origin.SourcePath == "settings/item/other.txt" && x.Origin.PhysicalLine == 7850).Cells.SequenceEqual(otherLines[7849].Split('\t')),
    "skipping empty source record preserves later physical row positions");
Check(shipping.SourceItems.Rows.Count(x => x.Key == new SourceItemKey(2, 96, 1)) == 1,
    "bundle tuple resolves uniquely across complete pinned source tables");
void RejectPolicy(Action<JsonObject> change, string label)
{
    var candidate = JsonNode.Parse(policyBytes)!.AsObject();
    change(candidate["grants"]!.AsArray().Single(x => x!["key"]!["genre"]!.GetValue<int>() == 2)!.AsObject());
    byte[] changed = Encoding.UTF8.GetBytes(candidate.ToJsonString());
    RejectParser(() => SourceItemCatalog.Load(changed, Sha(changed), sourceBytes), label);
}
RejectPolicy(g => g["quantity"] = 2, "trusted NEW policy still rejects quantity2 expansion");
RejectPolicy(g => g["quantity"] = 0, "trusted NEW policy still rejects quantity0");
RejectPolicy(g => g["sourceArgumentCount"] = 5, "trusted NEW policy rejects raw5 shape");
RejectPolicy(g => g["nativeArgumentTail"] = new JsonArray(1, -1, -1, -1, -1, -1, -1), "raw4 policy rejects padded native tail");
RejectPolicy(g => g["sourceArgumentCount"] = 11, "raw11 policy rejects missing seven native arguments");
RejectPolicy(g => g.Remove("sourceArgumentCount"), "raw4 policy cannot silently fall back to legacy raw11");

// These are server-owned NEW test configuration files. Pinned original files are copied, never edited.
string resources = Path.Combine(output, "new-test-config");
Directory.CreateDirectory(resources);
foreach (string file in Directory.EnumerateFiles(originalResources, "*", SearchOption.AllDirectories))
{
    string destination = Path.Combine(resources, Path.GetRelativePath(originalResources, file));
    Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
    File.Copy(file, destination);
}
string[] template = shipping.Story.SourceAdmission.Tables["main"].Single(x => x.Id == 261).Cells.ToArray();
string[] Main(int id)
{
    var row = template.ToArray();
    row[0] = "NEW TEST singleton bundle " + id;
    row[1] = id.ToString();
    row[5] = "";
    row[6] = "";
    row[7] = "241";
    row[8] = "243&253";
    return row;
}
File.WriteAllText(Path.Combine(resources, "task-content-overrides.json"), JsonSerializer.Serialize(new
{
    schemaVersion = 1,
    classification = "NEW-reconstruction-content-not-original-GS",
    tables = new { main = new[] { Main(250), Main(251) } }
}));
var catalog = StarterStoryMobileV2Catalog.Load(resources, 2);
Check(catalog.Story.Definitions.Keys.Where(x => catalog.Capability(x) == "").Order().SequenceEqual(new[] { 250, 251, 261, 262, 263 }),
    "normal parsed isolated catalog adds only NEW250 and NEW251");
Check(catalog.Identity != shipping.Identity && catalog.SourceItems.Identity == shipping.SourceItems.Identity,
    "NEW config binds a distinct task catalog without changing shipping item policy");
foreach (int id in new[] { 250, 251 })
{
    var definition = catalog.Story.Definitions[id];
    Check(definition.SourceOrigin == "NEW-reconstruction-content-not-original-GS" && definition.FromKey == "yesou" && definition.ToKey == "yesou"
        && definition.Actions!.Finish.Single(x => x.Kind == StarterStoryActionKind.SourceItem) is { SourceId: 253, Text: bundleRaw, SourceName: bundleName },
        "NEW task " + id + " reuses original prize253 through normal config parser");
}
var capability = catalog.ItemCapabilities.Single(x => x.Genre == 2 && x.Detail == 96 && x.Particular == 1);
Check(capability is { GrantOnly: true, CanEquip: false, CanUse: false, CombatStatsAvailable: false, SourceArgumentCount: 4, EquipmentSlot: 0, SourceEquipmentSlot: 0 }
    && SourceItemGrantContract.IsCapabilityValid(capability), "authenticated wire capability declares raw4 grant-only, never equip or use");
var bindings = catalog.ItemBindings.Where(x => x.ActionSourceId == 253).OrderBy(x => x.TaskId).ToArray();
Check(bindings.Select(x => x.TaskId).SequenceEqual(new[] { 250, 251 }) && bindings.All(x => x.RawSourceArguments == bundleRaw && SourceItemGrantContract.IsTaskBindingValid(x, catalog.ItemCapabilities)),
    "two task bindings share source253 and descriptor while retaining separate task identities");
ParserCheck(!SourceItemGrantContract.IsTaskBindingValid(bindings[0] with { RawSourceArguments = bundleRaw + "," + SourceItemGrantContract.NativeArgumentTail }, catalog.ItemCapabilities),
    "wire binding rejects raw4 padded to raw11");
ParserCheck(!SourceItemGrantContract.IsTaskBindingValid(bindings[0] with { RawSourceArguments = "2,96,1,2" }, catalog.ItemCapabilities),
    "wire binding rejects quantity expansion");
ParserCheck(!SourceItemGrantContract.IsCapabilityValid(capability with { SourceArgumentCount = 11 }),
    "wire capability raw shape is identity bound");

var nav = AdventureNavigation.Load(Path.Combine(root, "server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"));
var metric = MetricNavigation.Load(Path.Combine(root, "server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"), MobileMapDefinition.Resolve(25, true));
var navs = new Dictionary<uint, MetricNavigation>
{
    { 25, metric },
    { 8, MetricNavigation.Load(Path.Combine(root, "server-business/Online/CombatTestMap/Resources/quanzhou-west-navigation.json.gz"), MobileMapDefinition.Resolve(8, true)) }
};
BusinessStore Open(string directory) => new(directory,
    permittedWorlds: Jianxia2.BusinessHost.WantedQuest.WantedLifecycleWorlds.All.Append(105).ToHashSet(),
    freshMobileNavigation: metric, portalNavigations: navs, mobileTaskFlowCatalog: catalog);
string world = Path.Combine(output, "fresh-world");
string history, inventory;
OnlineState completed;
long[] grantedInstances;
transactionPhase = true;
using (var store = Open(world))
{
    var credentials = PasswordCredentials.Create("temporary-bundle-test-only");
    store.State.Accounts.Add("bundle", new() { Username = "bundle", Salt = credentials.Salt, PasswordHash = credentials.Hash });
    store.Save();
    string nonce = AdventureInitialPolicy.Digest("fresh-bundle-recovery");
    uint id = store.CreateAdventurePlayer("bundle", AdventureInitialPolicy.CreationKey("bundle", nonce), nonce,
        AdventureInitialPolicy.RequestDigest("上衣包复验", 1011, "male"), "上衣包复验", 1011, "male", DateTimeOffset.UtcNow, (_, _) => () => { });
    var player = store.State.AdventurePlayers[id];
    var caller = new StarterStoryCaller(id, 1, "bundle", 1);
    var service = new StarterStoryService(store.State, catalog.Story, nav, _ => null,
        (next, publish) => store.CommitStarterStory(next, publish), () => true, mobileTaskFlow: catalog);
    Check(player.Tasks.Values.All(x => x == 0) && player.MobileTaskFlow!.Receipts.Count == 0 && player.Inventory.Items.Count == 0,
        "production fresh creation starts with zero task bits, receipts and inventory");
    var npc = AdventureNavigation.Npcs.Single(x => x.Key == "yesou");
    var position = store.State.MobileMetricRecords[id];
    typeof(BusinessStore).GetMethod("CommitMetricRecord", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(store,
        new object[] { id, position with { Revision = position.Revision + 1, XBits = MobileMetricStorePolicy.Bits((float)npc.Position.X), ZBits = MobileMetricStorePolicy.Bits((float)npc.Position.Z) } });
    StarterStoryReply Accept(int task) => service.Accept(caller, "yesou", task, player.Revision);
    StarterStoryReply Finish(int task) => service.Finish(caller, "yesou", task, player.Revision);
    void Fault(Func<StarterStoryReply> operation, string label)
    {
        string before = Json(store.State);
        byte[] disk = File.ReadAllBytes(Path.Combine(world, "business-world.json"));
        store.BeforeReplace = () => throw new IOException("NEW test-only before replacement fault");
        try
        {
            var reply = operation();
            Check(!reply.Accepted && !reply.Saved, label + " denied save");
        }
        finally { store.BeforeReplace = null; }
        Check(before == Json(store.State) && disk.SequenceEqual(File.ReadAllBytes(Path.Combine(world, "business-world.json"))),
            label + " restores exact memory and disk, including allocator, EXP, inventory and receipts");
    }
    foreach (int task in new[] { 250, 251 })
    {
        Check(Accept(task) is { Accepted: true, Saved: true }, "actual service Accept NEW" + task);
        Fault(() => Finish(task), "NEW" + task + " finish fault before durable replace");
        Check(Finish(task) is { Accepted: true, Saved: true }, "actual service Finish NEW" + task);
        Check(player.MobileTaskFlow!.Receipts.Last().ItemGrants.Single() is { RawSourceArguments: bundleRaw, Quantity: 1, Name: bundleName }
            && player.MobileTaskFlow.Receipts.Last().ItemGrants.Single().Context.TaskId == task,
            "real finish persisted exact raw4 grant receipt for NEW" + task);
        string before = Json(store.State);
        byte[] disk = File.ReadAllBytes(Path.Combine(world, "business-world.json"));
        Check(Finish(task).Code == "starter_task_completed" && before == Json(store.State) && disk.SequenceEqual(File.ReadAllBytes(Path.Combine(world, "business-world.json"))),
            "duplicate NEW" + task + " finish denied without memory or disk mutation");
    }
    var receipts = MobileTaskSourceItemPolicy.Receipts(player);
    grantedInstances = receipts.Select(x => x.InstanceId).ToArray();
    Check(receipts.Count == 2 && grantedInstances.Distinct().Count() == 2 && receipts.Select(x => x.Context.TaskId).SequenceEqual(new[] { 250, 251 })
        && receipts.All(x => x.Context.ActionSourceId == 253 && x.RawSourceArguments == bundleRaw && x.Quantity == 1),
        "shared action253 emits two distinct singleton instances, not a duplicate source-action collision");
    Check(player.Inventory.Items.Count == 2 && player.Inventory.Items.Values.All(x => x is { Genre: 2, Detail: 96, Particular: 1, Name: bundleName, Quantity: 1, EquipmentSlot: 0 })
        && player.Inventory.Equipment.Count == 0 && player.Inventory.NextInstanceId == grantedInstances.Max() + 1,
        "actual bag contains two singleton grant-only source bundles and exact allocator advance");
    Check(player.Experience == 20 && player.MobileTaskFlow!.Receipts.Count == 4 && player.MobileTaskFlow.Receipts.Select(x => (x.TaskId, x.Finish)).SequenceEqual(new[] { (250, false), (250, true), (251, false), (251, true) }),
        "only production accept/finish generated ordered four-event history and EXP20");
    var views = SourceItemInventoryView.Build(catalog.SourceItems, SourceItemInventoryHostAdapter.Observe(player), receipts);
    Check(views.Count == 2 && views.All(x => x is { Name: bundleName, Quantity: 1, CanEquip: false, CanUse: false, CombatStatsAvailable: false, Capability: "grant-only" }),
        "bag view exposes no equip, open/use or combat capability");
    foreach (long instance in grantedInstances)
    {
        string before = Json(store.State);
        byte[] disk = File.ReadAllBytes(Path.Combine(world, "business-world.json"));
        var denied = service.EquipMobileTask(caller, instance, player.Inventory.Items[instance].Generation, true, player.Revision, "deny-bundle-" + instance);
        Check(!denied.Accepted && denied.Code == "task_equipment_eligibility" && before == Json(store.State)
            && disk.SequenceEqual(File.ReadAllBytes(Path.Combine(world, "business-world.json"))),
            "real equip service rejects grant-only instance " + instance + " without mutation");
    }
    history = Json(player.MobileTaskFlow!);
    inventory = Json(player.Inventory);
    completed = Clone(store.State);
    BusinessStore.Validate(store.State);
}
using (var store = Open(world))
{
    var player = store.State.AdventurePlayers.Values.Single();
    Check(history == Json(player.MobileTaskFlow!) && inventory == Json(player.Inventory) && player.Experience == 20,
        "fresh BusinessStore cold reopen replays exact real history, inventory and EXP");
    var service = new StarterStoryService(store.State, catalog.Story, nav, _ => null,
        (next, publish) => store.CommitStarterStory(next, publish), () => true, mobileTaskFlow: catalog);
    foreach (int task in new[] { 250, 251 })
    {
        string before = Json(store.State);
        byte[] disk = File.ReadAllBytes(Path.Combine(world, "business-world.json"));
        Check(service.Finish(new(player.CharacterId, 1, "bundle", 1), "yesou", task, player.Revision).Code == "starter_task_completed"
            && before == Json(store.State) && disk.SequenceEqual(File.ReadAllBytes(Path.Combine(world, "business-world.json"))),
            "cold duplicate finish remains denied NEW" + task);
    }
}
void ColdReject(Action<OnlineState> corrupt, string label, string? requiredReason = null)
{
    var bad = Clone(completed);
    corrupt(bad);
    string directory = Path.Combine(output, "rejected-" + label);
    Directory.CreateDirectory(directory);
    byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(bad, BusinessStore.Json);
    string file = Path.Combine(directory, "business-world.json");
    File.WriteAllBytes(file, bytes);
    try { using var accepted = Open(directory); throw new Exception("cold accepted corrupted world: " + label); }
    catch (InvalidDataException ex)
    {
        Check(requiredReason is null || ex.Message == requiredReason, "cold rejects " + label + ": " + ex.Message);
    }
    Check(bytes.SequenceEqual(File.ReadAllBytes(file)), "cold rejection never rewrites " + label);
}
StoredAdventurePlayer Player(OnlineState state) => state.AdventurePlayers.Values.Single();
void AlterGrant(OnlineState state, Func<SourceItemGrantReceipt, SourceItemGrantReceipt> change)
{
    var history = Player(state).MobileTaskFlow!;
    int index = history.Receipts.FindIndex(x => x.Finish);
    var receipt = history.Receipts[index];
    history.Receipts[index] = receipt with { ItemGrants = new[] { change(receipt.ItemGrants.Single()) } };
}
ColdReject(s => AlterGrant(s, g => g with { RawSourceArguments = bundleRaw + "," + SourceItemGrantContract.NativeArgumentTail }), "raw4-padded-as11", "mobile_task_item_receipt_source_binding");
ColdReject(s => AlterGrant(s, g => g with { RawSourceArguments = "2,96,1,2" }), "raw-quantity2", "mobile_task_item_receipt_source_binding");
ColdReject(s => AlterGrant(s, g => g with { Quantity = 2 }), "receipt-quantity2");
ColdReject(s => Player(s).Inventory.Items[grantedInstances[0]].Quantity = 2, "inventory-quantity2");
ColdReject(s => { AlterGrant(s, g => g with { Quantity = 2 }); Player(s).Inventory.Items[grantedInstances[0]].Quantity = 2; }, "matching-receipt-and-inventory-quantity2", "adventure_item_schema");
ColdReject(s => AlterGrant(s, g => g with { SourceIdentity = new string('0', 64) }), "corrupted-source-receipt", "mobile_task_item_receipt_source_binding");
ColdReject(s => AlterGrant(s, g => g with { CapabilityIdentity = oldPolicyIdentity }), "old-source-policy-identity", "mobile_task_item_receipt_source_binding");
ColdReject(s => AlterGrant(s, g => g with { Context = g.Context with { ActionSourceId = 254 } }), "wrong-source-action", "mobile_task_item_receipt_source_binding");
ColdReject(s => AlterGrant(s, g => g with { Context = g.Context with { TaskId = 251 } }), "receipt-cross-task-transplant", "mobile_task_item_receipt_source_binding");
ColdReject(s => { s.MobileTaskFlowWorld = s.MobileTaskFlowWorld! with { CatalogIdentity = oldCatalogIdentity }; Player(s).MobileTaskFlow!.CatalogIdentity = oldCatalogIdentity; }, "old-catalog-identity", "mobile_task_v2_world_identity");
ColdReject(s => Player(s).MobileTaskFlow!.CatalogIdentity = oldCatalogIdentity, "old-player-catalog-identity", "mobile_task_v2_trusted_catalog_required");
ColdReject(s =>
{
    var h = Player(s).MobileTaskFlow!;
    int index = h.Receipts.FindIndex(x => x.Finish);
    h.Receipts[index] = h.Receipts[index] with { ItemGrants = [] };
}, "missing-finish-item-receipt");
ColdReject(s =>
{
    var p = Player(s);
    p.Inventory.BagSlots[p.Inventory.BagSlots.IndexOf(grantedInstances[0])] = 0;
    p.Inventory.Equipment[2] = grantedInstances[0];
    p.Inventory.Items[grantedInstances[0]].EquipmentSlot = 2;
}, "grant-only-item-forced-into-equipment");

File.WriteAllText(Path.Combine(output, "result.json"), JsonSerializer.Serialize(new
{
    passed = true,
    behaviorChecks,
    sourceCapabilityChecks,
    parserChecks,
    sourceDocuments,
    pdbGuidChecks,
    symbolVerificationChecks = symbolChecks,
    sourceChecksExcludedFromBehavior = true,
    legacyCatalogIdentity = legacy.Identity,
    legacySourcePolicyIdentity = legacy.SourceItems.Identity,
    shippingCatalogIdentity = shipping.Identity,
    shippingSourcePolicyIdentity = shipping.SourceItems.Identity,
    isolatedNewCatalogIdentity = catalog.Identity,
    shippingEnabled = new[] { 261, 262, 263 },
    isolatedNewTasks = new[] { 250, 251 },
    rawSourceArguments = bundleRaw,
    grantedInstances,
    quantityPerInstance = 1,
    sourcePrize = 253,
    originalTasks264To267Enabled = false,
    manufacturedSuccessHistory = false,
    originalExecutableRun = false,
    listenerStarted = false
}, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"FINALPASS behavior={behaviorChecks} source-capability={sourceCapabilityChecks} parser={parserChecks} source-documents={sourceDocuments} pdb-guids={pdbGuidChecks}");
