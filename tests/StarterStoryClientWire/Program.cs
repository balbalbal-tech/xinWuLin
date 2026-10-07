using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Client.Business;
using Jianxia2.Shared;

var cases = new List<string>();
void Check(bool value, string name) { if (!value) throw new InvalidOperationException(name); cases.Add(name); }
StarterStoryTaskState TaskState(int id) => new(id, "源任务" + id, id < 263 ? "yesou" : "weapons", id == 261 ? "yesou" : "weapons", false, false, id < 263, false, false,
    "starter_wrong_npc", "starter_wrong_npc", ["原文<color=green>野叟<color>"], id < 263 ? [] : ["原文完成"]);
var tasks = Enumerable.Range(261, 3).Select(TaskState).ToArray();
var state = new StarterStoryState(7, 1, 9, 1, 20, 0, 63, 35, 1000, 2, 0, tasks,
    [new(1, 1, 0, 0, 10015, "侠少护腕", 1, 0, 0, 35, 1, StarterStoryEnvelope.Catalog)], 1, StarterStoryEnvelope.Catalog, "new-original-starter261-263-atomic-v1");
var menu = new StarterStoryMenu(new string('a', 64), 7, 1, 9, "yesou", "野叟", 24849, 1116, DateTimeOffset.UtcNow.AddMinutes(1).ToUnixTimeMilliseconds(), tasks);
var context = new StarterStoryInventoryContext(new string('b', 64), 7, 1, 9, menu.ExpiresUnixMs);
var valid = new StarterStoryReply { RequestId = "request", RequestOpcode = StarterStoryOp.Open, Enabled = true, Accepted = true, Saved = true,
    State = state, Menu = menu, InventoryContext = context, SwitchPolicy = "new-explicit-starter261-263-enable-v1" };
bool Valid(StarterStoryReply reply) => StarterStoryEnvelope.TryReply(new(StarterStoryOp.Reply, WireJson.Encode(reply)), out _);
bool JsonValid(string json) => StarterStoryEnvelope.TryReply(new(StarterStoryOp.Reply, Encoding.UTF8.GetBytes(json)), out _);
Check(Valid(valid), "valid finite original-story reply");
var baseline = JsonNode.Parse(WireJson.Encode(valid))!.AsObject();
foreach (string branch in new[] { "", "state", "menu", "inventoryContext", "state.tasks.0", "state.items.0", "menu.tasks.0" })
{
    JsonObject Locate(JsonObject root)
    {
        JsonNode node = root;
        foreach (string part in branch.Split('.', StringSplitOptions.RemoveEmptyEntries)) node = int.TryParse(part, out int index) ? node[index]! : node[part]!;
        return node.AsObject();
    }
    foreach (string field in Locate(baseline).Select(p => p.Key).ToArray())
    {
        var copy = baseline.DeepClone().AsObject(); Locate(copy).Remove(field);
        Check(!JsonValid(copy.ToJsonString()), "missing " + branch + "." + field);
    }
    var added = baseline.DeepClone().AsObject(); Locate(added)["injectedAuthority"] = 1;
    Check(!JsonValid(added.ToJsonString()), "unknown " + branch);
}
Check(!JsonValid(baseline.ToJsonString().Replace("\"version\":1", "\"version\":1,\"version\":1")), "duplicate root field");
Check(!Valid(valid with { Version = 2 }), "foreign version");
Check(!Valid(valid with { State = state with { CharacterId = 0 } }), "zero owner");
Check(!Valid(valid with { State = state with { Generation = 0 } }), "zero generation");
Check(!Valid(valid with { State = state with { Revision = 0 } }), "zero revision");
Check(!Valid(valid with { State = state with { SourceCatalogSha256 = new string('0',64) } }), "foreign source catalog");
Check(!Valid(valid with { State = state with { PolicyId = "invented" } }), "foreign source policy");
Check(!Valid(valid with { State = state with { Cash = -1 } }), "negative cash");
Check(!Valid(valid with { State = state with { Experience = -1 } }), "negative experience");
Check(!Valid(valid with { Menu = menu with { CharacterId = 8 } }), "foreign menu owner");
Check(!Valid(valid with { Menu = menu with { Generation = 2 } }), "foreign menu generation");
Check(!Valid(valid with { Menu = menu with { Revision = 8 } }), "stale menu revision");
Check(!Valid(valid with { Menu = menu with { NpcName = "冒名野叟" } }), "foreign NPC name");
Check(!Valid(valid with { Menu = menu with { SourceSpawnId = 1 } }), "foreign source spawn");
Check(!Valid(valid with { Menu = menu with { SourceEntryId = 1 } }), "foreign source entry");
Check(!Valid(valid with { Menu = menu with { Session = "short" } }), "malformed NPC token");
Check(!Valid(valid with { InventoryContext = context with { Session = menu.Session } }), "inventory token cannot substitute NPC token");
Check(!Valid(valid with { InventoryContext = context with { CharacterId = 8 } }), "foreign inventory owner");
Check(!Valid(valid with { InventoryContext = context with { Generation = 2 } }), "foreign inventory generation");
Check(!Valid(valid with { InventoryContext = context with { Revision = 8 } }), "stale inventory revision");
Check(!Valid(valid with { State = state with { Tasks = [tasks[0],tasks[0],tasks[2]] } }), "duplicate task");
Check(!Valid(valid with { State = state with { Items = [state.Items[0],state.Items[0]] } }), "duplicate owned instance");
Check(!Valid(valid with { State = state with { Items = [state.Items[0] with { EquipmentSlot = 2 }] } }), "instance cannot be in bag and equipped");
Check(!Valid(valid with { State = state with { Items = [state.Items[0] with { BagCell = -1 }] } }), "instance requires one owner container");
Check(!Valid(valid with { State = null, Menu = null, InventoryContext = null }), "accepted reply requires state");
Check(!Valid(valid with { Enabled = false }), "accepted reply requires explicit enable");
Check(!Valid(valid with { WasReplay = true, Effects = [new("cash",245,0,50,"")] }), "replay cannot repeat effects");
Check(!Valid(valid with { Accepted = false, Effects = [new("cash",245,0,50,"")] }), "denial cannot grant effects");
Check(Valid(valid with { WasReplay = true }), "exact replay with no effects accepted");
Check(Valid(valid with { Menu = null }), "inventory needs no NPC");
Check(Valid(new() { RequestOpcode = StarterStoryOp.StateRequest, Code = "starter_not_enabled", Saved = true }), "default switch remains unknown");
foreach (string malformed in new[] { "null", "[]", "{}", "{", "\"fake\"" }) Check(!JsonValid(malformed), "malformed JSON " + malformed);
// City wire is a finite extension of the legacy envelope, never an arbitrary task/item schema.
var cityRoute = new (int Id, string From, string To)[] { (261,"yesou","yesou"),(262,"yesou","weapons"),(263,"weapons","weapons"),
    (264,"weapons","mens-clothing"),(266,"mens-clothing","accessories"),(268,"accessories","medicine"),
    (269,"medicine","general-store"),(270,"general-store","yesou"),(271,"yesou","city-guard"),(272,"city-guard","martial-teacher") };
var cityTasks = cityRoute.Select(t => new StarterStoryTaskState(t.Id,"任务"+t.Id,t.From,t.To,false,false,true,false,false,"not_now","not_now",[],[])).ToArray();
var cityState = state with { Tasks = cityTasks, SourceCatalogSha256 = StarterStoryEnvelope.CityCatalog,
    PolicyId = "new-original-citytour264-272-unopened-rewards-v1", Items = [], Task3359 = 0 };
var city = valid with { State = cityState, Menu = menu with { Tasks = cityTasks }, SwitchPolicy = "new-explicit-starter261-272-enable-v1" };
Check(Valid(city), "city catalog is visible before explicit adoption");
var adoptedTasks = cityTasks.Select(t => t with { Completed = t.TaskId <= 264 }).ToArray();
var cityItems = new StarterStoryItemState[] {
    state.Items[0] with { BagCell = -1, EquipmentSlot = 2 },
    new(2,1,2,96,1,"新手上衣包",1,0,0,0,1,StarterStoryEnvelope.CityCatalog),
    new(3,1,0,102,45,"新手玉佩",1,1,0,2,1,StarterStoryEnvelope.CityCatalog),
    new(4,1,1,0,2,"金创散",20,2,0,0,1,StarterStoryEnvelope.CityCatalog)
};
var adoptedState = cityState with { Tasks = adoptedTasks, InventoryVersion = 2, Task3359 = 4, Items = [cityItems[0],cityItems[1]] };
Check(Valid(city with { State = adoptedState, Menu = city.Menu! with { Tasks = adoptedTasks } }), "city bag preserves exact owned source identity");
var completedTasks = cityTasks.Select(t => t with { Completed = true }).ToArray();
var completedState = cityState with { Tasks = completedTasks, InventoryVersion = 2, MainTaskNew6B = 1, Task3359 = 10, Experience = 310, Cash = 200, Items = cityItems };
var completed = city with { State = completedState, Menu = city.Menu! with { Tasks = completedTasks } };
Check(Valid(completed), "completed city inventory admits original unopened bag jade and medicine20");
foreach (var npc in new (string Key,string Name,uint Spawn,uint Entry)[] { ("mens-clothing","男装店老板",24831,1441), ("accessories","饰品店老板",24855,1443),
    ("medicine","药店老板",24884,1439),("general-store","杂货店老板",24879,1440),("city-guard","城门卫兵",24854,1484),("martial-teacher","武师",24843,1152) })
{
    var contact = completed.Menu! with { NpcKey = npc.Key, NpcName = npc.Name, SourceSpawnId = npc.Spawn, SourceEntryId = npc.Entry };
    Check(Valid(completed with { Menu = contact }), "city exact NPC " + npc.Key);
    Check(!Valid(completed with { Menu = contact with { SourceSpawnId = npc.Spawn + 1 } }), "city foreign NPC spawn " + npc.Key);
    Check(!Valid(valid with { Menu = contact with { Tasks = tasks } }), "legacy mode cannot receive city NPC " + npc.Key);
}
foreach (var invalid in new[] {
    completedState with { InventoryVersion = 1 }, completedState with { MainTaskNew6B = 0 }, completedState with { Task3359 = 11 },
    cityState with { InventoryVersion = 2 }, cityState with { MainTaskNew6B = 1 },
    completedState with { Tasks = completedTasks.Select(t => t.TaskId == 272 ? t with { TaskId = 273 } : t).ToArray() },
    completedState with { Tasks = completedTasks.Select(t => t.TaskId == 264 ? t with { ToNpcKey = "medicine" } : t).ToArray() },
    completedState with { Items = [cityItems[2] with { EquipmentSlot = 4, BagCell = -1 }] },
    completedState with { Items = [cityItems[3] with { Quantity = 1000 }] },
    completedState with { Items = [cityItems[3] with { SourceCatalogSha256 = StarterStoryEnvelope.Catalog }] },
    completedState with { Items = [cityItems[3] with { Name = "替代药品" }] },
    completedState with { Items = [cityItems[3] with { Particular = 3 }] },
    completedState with { Items = [cityItems[1],cityItems[2] with { BagCell = 0 }] }
}) Check(!Valid(completed with { State = invalid }), "city rejects altered schema or source " + cases.Count);
Check(!Valid(completed with { SwitchPolicy = valid.SwitchPolicy }), "city cannot claim first-three switch");
Check(!Valid(valid with { SwitchPolicy = completed.SwitchPolicy }), "first-three cannot claim city switch");
var legacyShape = baseline.DeepClone().AsObject();
legacyShape["state"]!.AsObject().Remove("mainTaskNew6B"); legacyShape["state"]!.AsObject().Remove("inventoryVersion");
Check(JsonValid(legacyShape.ToJsonString()), "exact old first-three shape remains readable");
var cityShape = JsonNode.Parse(WireJson.Encode(completed))!.AsObject();
foreach (string field in cityShape["state"]!.AsObject().Select(p => p.Key).ToArray())
{
    var altered = cityShape.DeepClone(); altered["state"]!.AsObject().Remove(field);
    Check(!JsonValid(altered.ToJsonString()), "city state requires " + field);
}
foreach (var npc in new AdventureVisibleNpc[] {
    new("mens-clothing","男装店老板","npc_10072",new(40.494300842285156f,0,45.32830047607422f),180,true,true),
    new("accessories","饰品店老板","npc_10074",new(98.22570037841797f,0,60.675498962402344f),180,true,true),
    new("medicine","药店老板","npc_10070",new(71.91259765625f,0,58.49720001220703f),180,true,true),
    new("general-store","杂货店老板","npc_10071",new(84.7780990600586f,0,48.216400146484375f),180,true,true),
    new("city-guard","城门卫兵","npc_10093",new(101.875f,0,68.70130157470703f),180,true,true),
    new("martial-teacher","武师","npc_10094",new(66.97689819335938f,0,79.5916976928711f),180,true,true) })
{
    Check(AdventureNpcAssets.NpcValid(npc), "city visual exact " + npc.Key);
    Check(!AdventureNpcAssets.NpcValid(npc with { Key = "unknown" }), "city visual key bound " + npc.Key);
    Check(!AdventureNpcAssets.NpcValid(npc with { ModelResource = "npc_10069" }), "city original actor cannot substitute " + npc.Key);
    Check(!AdventureNpcAssets.NpcValid(npc with { HeadingDegrees = 0 }), "city exact heading " + npc.Key);
    Check(!AdventureNpcAssets.NpcValid(npc with { Position = npc.Position with { X = npc.Position.X + 1 } }), "city exact visual placement " + npc.Key);
}

string report = JsonSerializer.Serialize(new { success = true, count = cases.Count, cases, scope = "Pure production envelope, not rendered or host acceptance" }, new JsonSerializerOptions { WriteIndented = true });
if (args.Length == 1) File.WriteAllText(args[0], report + "\n");
Console.WriteLine(report);
