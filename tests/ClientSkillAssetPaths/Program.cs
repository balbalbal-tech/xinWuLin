using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.World;

string sourceRoot = Path.GetFullPath(args[0]);
string scratch = Path.Combine(Path.GetTempPath(), "skill-asset-path-probe-" + Guid.NewGuid());
Directory.CreateDirectory(scratch);
int passed = 0;
void Check(string name, Action action) { action(); Console.WriteLine("PASS " + name); passed++; }
void Reject(string name, Action action, string? contains = null) => Check(name, () =>
{
    try { action(); }
    catch (Exception error)
    {
        if (error is TargetInvocationException { InnerException: not null } invocation) error = invocation.InnerException!;
        if (error is not InvalidDataException) throw new Exception("Wrong rejection type", error);
        if (contains is not null && !error.Message.Contains(contains, StringComparison.Ordinal)) throw new Exception("Missing path diagnostic", error);
        return;
    }
    throw new Exception("Expected rejection");
});
object Parse(Type type, string text)
{
    using var doc = JsonDocument.Parse(text);
    return type.GetConstructor(BindingFlags.NonPublic | BindingFlags.Instance, null, new[] { typeof(JsonElement) }, null)!.Invoke(new object[] { doc.RootElement });
}
try
{
    foreach (var item in new[] { (Name: "luohan", Folder: "Source", Type: typeof(LuohanSourceData)), (Name: "jiaye", Folder: "JiayeSource", Type: typeof(JiayeSourceData)) })
    {
        string relative = "SkillVisual/" + item.Folder + "/" + item.Name + "-unity.json";
        string text = File.ReadAllText(Path.Combine(sourceRoot, "client", relative));
        string target = Path.Combine(scratch, relative); Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.WriteAllText(target, text.Replace("\n", "\r\n"));
        Check(item.Name + "_crlf_path_load", () => Parse(item.Type, Encoding.UTF8.GetString(AssetFile.Read(scratch, relative, CancellationToken.None, 200_000))));
        var changed = JsonNode.Parse(text)!;
        changed["Particles"]![1]!["StartSize"] = .81;
        Check(item.Name + "_valid_changed_visual_value", () => Parse(item.Type, changed.ToJsonString()));
        var invalid = JsonNode.Parse(text)!; invalid["Tracks"]![0]!["Keys"]![0]![1] = new JsonArray(1, 2);
        Reject(item.Name + "_bad_track_dimensions", () => Parse(item.Type, invalid.ToJsonString()));
        invalid = JsonNode.Parse(text)!; invalid["MeshIndices"]![0] = 999;
        Reject(item.Name + "_bad_mesh_index", () => Parse(item.Type, invalid.ToJsonString()));
        invalid = JsonNode.Parse(text)!; invalid["Particles"]![1]!["Lifetime"] = 0;
        Reject(item.Name + "_zero_lifetime", () => Parse(item.Type, invalid.ToJsonString()));
        invalid = JsonNode.Parse(text)!; invalid["Particles"]![1]!["Capacity"] = -1;
        Reject(item.Name + "_negative_capacity", () => Parse(item.Type, invalid.ToJsonString()));
        invalid = JsonNode.Parse(text)!; invalid["Particles"]![1]!["Position"]![0] = 1e100;
        Reject(item.Name + "_nonfinite_float", () => Parse(item.Type, invalid.ToJsonString()));
    }
    foreach (string name in new[] { "luohan", "jiaye" })
    {
        string relative = "SkillVisual/Presentation/" + name + "-rabbit-impact-placement-v1.json";
        string text = File.ReadAllText(Path.Combine(sourceRoot, "client", relative));
        string target = Path.Combine(scratch, relative); Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.WriteAllText(target, text.Replace("\n", "\r\n"));
        Check(name + "_placement_crlf_load", () =>
        {
            string loaded = Encoding.UTF8.GetString(AssetFile.Read(scratch, relative, CancellationToken.None, 4096));
            if (name == "luohan") LuohanImpactPlacement.ParseRabbitConfiguration(loaded);
            else JiayeImpactPlacement.ParseRabbitConfiguration(loaded);
        });
        Reject(name + "_placement_oversize", () => AssetFile.Read(scratch, relative, CancellationToken.None, 12), relative);
    }
    Reject("missing_asset_names_relative_path", () => AssetFile.Read(scratch, "SkillVisual/Source/missing.json", CancellationToken.None), "SkillVisual/Source/missing.json");
    Reject("parent_traversal_refused", () => AssetFile.Read(scratch, "../outside.json", CancellationToken.None));
    File.WriteAllText(Path.Combine(scratch, "duplicate.json"), "{\"Version\":2,\"Version\":2}");
    Reject("duplicate_json_refused", () => AssetFile.Read(scratch, "duplicate.json", CancellationToken.None));
    Console.WriteLine($"Passed {passed} checks. Engine texture decode and actor/target lifecycle are not exercised by this pure .NET probe.");
}
finally { Directory.Delete(scratch, true); }
