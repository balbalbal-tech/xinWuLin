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
string report = JsonSerializer.Serialize(new { success = true, count = cases.Count, cases, scope = "Pure production envelope, not rendered or host acceptance" }, new JsonSerializerOptions { WriteIndented = true });
if (args.Length == 1) File.WriteAllText(args[0], report + "\n");
Console.WriteLine(report);
