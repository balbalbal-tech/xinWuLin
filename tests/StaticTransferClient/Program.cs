using System.Text;
using System.Text.Json.Nodes;
using Jianxia2.Client.Business.StaticTransfer;

string root = Path.GetFullPath(args.Length == 0 ? "client" : args[0]);
byte[] input = File.ReadAllBytes(Path.Combine(root, StaticTransferCatalog.ResourcePath));
int passed = 0;
void Test(string name, Action run) { run(); Console.WriteLine("PASS " + name); passed++; }
void Check(bool ok) { if (!ok) throw new Exception("assertion_failed"); }
void Rejected(Action run) { try { run(); } catch (InvalidDataException) { return; } throw new Exception("expected_rejection"); }
byte[] Changed(Action<JsonObject> change)
{ var value = JsonNode.Parse(input)!.AsObject(); change(value); return Encoding.UTF8.GetBytes(value.ToJsonString()); }
StaticTransferCatalog Parse(Action<JsonObject> change) => StaticTransferCatalog.Parse(Changed(change));
JsonObject North(JsonObject value) => value["objects"]![1]!.AsObject();
var catalog = StaticTransferCatalog.Parse(input);
Test("three model-independent transfers", () => Check(catalog.Objects.Count == 3 && catalog.Objects.All(row => row.ModelId == 0 && row.ModelSfx is null)));
Test("north exact source join", () => { var n = catalog.Objects.Single(row => row.SpawnId == 282); Check(n.PrototypeId == 1166 && n.SourceMapId == 25 && n.SourceMapType == 1 && n.Position == new StaticTransferPoint(117.9229965209961, 0, 77.54789733886719) && n.Destination.Id == 119 && n.Destination.SourceMapId == 9 && n.Destination.Position == new StaticTransferPoint(16.059999465942383, 0, 10.289999961853027)); });
Test("radii remain separate and script inert", () => Check(catalog.Objects.All(row => row.SpawnTriggerRadius == 0 && row.PrototypeTriggerRadius == 2 && row.InteractiveBestDistance == 0 && row.TriggerSpellId == 0 && row.PlayScriptIds.SequenceEqual(new uint[] { 16 }))));
Test("nonzero model does not become character", () => Check(Parse(value => North(value)["prototype"]!["modelId"] = 123).Objects[1].ModelId == 123));
Test("source change has no hash gate", () => Check(Parse(value => North(value)["spawn"]!["x"] = 118.1).Objects[1].Position.X == 118.1));
Test("unknown or Shaolin map hidden", () => { foreach (var maps in new[] { (204,10007), (100,10007), (108,10009), (0,0) }) { var s = new StaticTransferSession(); s.Mount(catalog,maps.Item1,maps.Item2,5); Check(s.Objects.Count == 0 && !s.TrySelect(catalog.Objects[1].Key,5,out _)); } });
Test("selection stays unavailable", () => { var s = new StaticTransferSession(); s.Mount(catalog,100,10025,5); Check(s.TrySelect(catalog.Objects[1].Key,5,out var selected) && selected is { TransferAvailable: false } && selected.Message == "泉州-泉州府北：目的地暂未开放。"); Check(s.TrySelect(catalog.Objects[1].Key,5,out _)); });
Test("stale epoch blocked", () => { var s = new StaticTransferSession(); s.Mount(catalog,100,10025,5); Check(!s.TrySelect(catalog.Objects[1].Key,4,out _)); s.Mount(catalog,100,10025,6); Check(!s.TrySelect(catalog.Objects[1].Key,5,out _)); });
Test("clear removes retained key", () => { var s = new StaticTransferSession(); s.Mount(catalog,100,10025,5); s.TrySelect(catalog.Objects[1].Key,5,out _); s.Clear(); Check(s.Objects.Count == 0 && s.SelectedKey is null && !s.TrySelect(catalog.Objects[1].Key,5,out _)); });
Test("remount Shaolin removes Quanzhou", () => { var s = new StaticTransferSession(); s.Mount(catalog,100,10025,5); s.Mount(null,204,10007,6); Check(s.Objects.Count == 0 && !s.TrySelect(catalog.Objects[1].Key,5,out _)); });
Test("invisible source not selectable", () => { var c = Parse(value => North(value)["prototype"]!["sobjFlags"]!["isClientInvisible"] = true); var s = new StaticTransferSession(); s.Mount(c,100,10025,5); Check(!s.TrySelect(c.Objects[1].Key,5,out _)); });
Test("unknown source key blocked", () => { var s = new StaticTransferSession(); s.Mount(catalog,100,10025,5); Check(!s.TrySelect("sect-guide",5,out _)); });
Test("invalid map fails before file read", () => Check(StaticTransferAssets.Load("/does/not/exist",204,10007,CancellationToken.None) is null));
Test("catalogue reads within bound", () => Check(StaticTransferAssets.Load(root,100,10025,CancellationToken.None)!.Objects.Count == 3));
Test("cancellation preserved", () => { using var stop = new CancellationTokenSource(); stop.Cancel(); try { StaticTransferAssets.Load(root,100,10025,stop.Token); } catch(OperationCanceledException) { return; } throw new Exception("expected cancellation"); });
foreach (var (name, change) in new (string, Action<JsonObject>)[] {
    ("wrong version", value => value["formatVersion"] = 2),
    ("wrong client map", value => value["scope"]!["clientMapId"] = 10007),
    ("wrong source map", value => North(value)["spawn"]!["map_id"] = 7),
    ("missing field", value => North(value)["spawn"]!.AsObject().Remove("x")),
    ("extra field", value => North(value)["spawn"]!["eventOpcode"] = 156),
    ("prototype mismatch", value => North(value)["spawn"]!["entry"] = 1138),
    ("destination mismatch", value => North(value)["destination"]!["Id"] = 207),
    ("empty target map", value => North(value)["destination"]!["map_id"] = 0),
    ("not transfer", value => North(value)["prototype"]!["sobjFlags"]!["isTransfer"] = false),
    ("invalid boolean", value => North(value)["prototype"]!["sobjFlags"]!["isTransfer"] = "true"),
    ("boolean id", value => North(value)["spawn"]!["spawnId"] = true),
    ("negative radius", value => North(value)["prototype"]!["triggerRadius"] = -1),
    ("huge coordinates", value => North(value)["spawn"]!["x"] = 1e100),
    ("huge text", value => North(value)["prototype"]!["sobjRemark"] = new string('x',257)),
    ("control text", value => North(value)["prototype"]!["sobjRemark"] = "bad\nname"),
    ("mismatched script arguments", value => North(value)["prototype"]!["playScriptArgs"] = new JsonArray()),
    ("transport enable refused", value => value["presentation"]!["transferEnabled"] = true),
    ("invented fx refused", value => value["presentation"]!["originalFx"] = "similar-effect"),
    ("invented trigger refused", value => value["presentation"]!["originalTriggerMode"] = "on-enter"),
    ("duplicate spawn", value => value["objects"]!.AsArray().Add(value["objects"]![1]!.DeepClone())),
    ("empty objects", value => value["objects"] = new JsonArray()),
    ("oversized objects", value => { var row = North(value).DeepClone(); value["objects"] = new JsonArray(Enumerable.Range(0,257).Select(_=>row.DeepClone()).ToArray()); }),
}) Test(name, () => Rejected(() => Parse(change)));
Test("duplicate JSON properties", () => Rejected(() => StaticTransferCatalog.Parse(Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(input).Replace("\"formatVersion\": 1", "\"formatVersion\": 1, \"formatVersion\": 1")))));
Test("byte limit", () => Rejected(() => StaticTransferCatalog.Parse(new byte[StaticTransferCatalog.MaxBytes+1])));
Test("empty bytes", () => Rejected(() => StaticTransferCatalog.Parse([])));
Test("invalid JSON", () => Rejected(() => StaticTransferCatalog.Parse("[]"u8.ToArray())));
string temporary = Path.Combine(Path.GetTempPath(), "static-transfer-tests-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(Path.Combine(temporary, "assets/data"));
try
{
    string file = Path.Combine(temporary, StaticTransferCatalog.ResourcePath);
    Test("only catalogue needed without characters", () => { File.WriteAllBytes(file,input); Check(StaticTransferAssets.Load(temporary,100,10025,CancellationToken.None)!.Objects.Count == 3); });
    Test("empty catalogue file refused", () => { File.WriteAllBytes(file,[]); Rejected(() => StaticTransferAssets.Load(temporary,100,10025,CancellationToken.None)); });
    Test("oversized file refused before parse", () => { File.WriteAllBytes(file,new byte[StaticTransferCatalog.MaxBytes+1]); Rejected(() => StaticTransferAssets.Load(temporary,100,10025,CancellationToken.None)); });
    Test("symlink catalogue refused", () => { File.Delete(file); string other = Path.Combine(temporary,"other.json"); File.WriteAllBytes(other,input); File.CreateSymbolicLink(file,other); try { Rejected(() => StaticTransferAssets.Load(temporary,100,10025,CancellationToken.None)); } finally { File.Delete(file); } });
}
finally { Directory.Delete(temporary,true); }
Console.WriteLine($"STATIC_TRANSFER_TESTS_PASS {passed}");
