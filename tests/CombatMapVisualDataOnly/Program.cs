using System.IO.Compression;
using System.Text;
using System.Text.Json.Nodes;
using Jianxia2.Client.Business;

int passed = 0;
void Check(bool value, string name) { if (!value) throw new Exception(name); passed++; Console.WriteLine("PASS " + name); }
void Reject(Action action, string name) { try { action(); } catch (InvalidDataException) { Check(true, name); return; } throw new Exception("accepted:" + name); }
byte[] Gzip(string text) { using var output = new MemoryStream(); using (var zip = new GZipStream(output, CompressionLevel.Fastest, true)) zip.Write(Encoding.UTF8.GetBytes(text)); return output.ToArray(); }
string root = Path.Combine(Path.GetTempPath(), "combat-map-visual-" + Guid.NewGuid().ToString("N"));
string folder = Path.Combine(root, "assets/characters");
try
{
    Directory.CreateDirectory(folder);
    string[] models = ["monster_10025", "monster_10026", "monster_10027", "monster_10019", "monster_10023"];
    foreach (string model in models)
    {
        var data = new JsonObject { ["asset"] = new JsonObject { ["version"] = "2.0" }, ["buffers"] = new JsonArray(new JsonObject { ["uri"] = model + ".bin", ["byteLength"] = 4 }), ["images"] = new JsonArray(), ["animations"] = new JsonArray(new[] { "idle", "run", "attack", "hurt", "death" }.Select(n => (JsonNode)new JsonObject { ["name"] = n }).ToArray()) };
        File.WriteAllText(Path.Combine(folder, model + ".gltf"), data.ToJsonString());
        File.WriteAllBytes(Path.Combine(folder, model + ".bin"), BitConverter.GetBytes(1f));
    }
    CombatTestMapAssets.VerifyMonsterModels(root, default); Check(true, "five_named_model_structures_admitted_without_historical_digest");
    string path = Path.Combine(folder, models[0] + ".gltf"), binary = Path.Combine(folder, models[0] + ".bin");
    string json = File.ReadAllText(path); File.WriteAllText(path, " " + json + "\n"); File.WriteAllBytes(binary, BitConverter.GetBytes(2f));
    CombatTestMapAssets.VerifyMonsterModels(root, default); Check(true, "valid_changed_json_and_same_length_buffer_admitted");
    File.WriteAllBytes(binary, new byte[3]); Reject(() => CombatTestMapAssets.VerifyMonsterModels(root, default), "buffer_length_mismatch_refused"); File.WriteAllBytes(binary, BitConverter.GetBytes(2f));
    File.WriteAllText(path, json.Replace(models[0] + ".bin", "../escaped.bin")); Reject(() => CombatTestMapAssets.VerifyMonsterModels(root, default), "unsafe_buffer_identity_refused");
    File.WriteAllText(path, json.Replace("death", "other")); Reject(() => CombatTestMapAssets.VerifyMonsterModels(root, default), "missing_required_animation_refused"); File.WriteAllText(path, json);
    var textures = new HashSet<string>(StringComparer.Ordinal) { "texture" };
    const string rendering = "{\"schemaVersion\":1,\"meshes\":{\"mesh\":{\"texture\":\"texture\"}}}";
    CombatTestMapAssets.VerifyRendering(Gzip(" " + rendering + "\n"), textures); Check(true, "changed_gzip_json_rendering_admitted");
    Reject(() => CombatTestMapAssets.VerifyRendering(Gzip(rendering.Replace(":1,", ":2,")), textures), "rendering_schema_refused");
    Reject(() => CombatTestMapAssets.VerifyRendering(Gzip(rendering), new HashSet<string> { "other" }), "rendering_texture_closure_refused");
    Console.WriteLine($"COMBAT_MAP_VISUAL_DATA_ONLY_PASS {passed}");
}
finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
