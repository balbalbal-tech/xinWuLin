using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.FactionTravel;

// Real candidate parsers and asset readers; synthetic World input, no Host or gameplay mutation.
int checks = 0;
void Check(bool condition, string label) { if (!condition) throw new Exception(label); checks++; Console.WriteLine("PASS " + label); }
Packet Packet(AdventureWorldState state) => new(AdventureOp.World, WireJson.Encode(state));
var xuanming = new AdventureVisibleNpc(FactionTravelAssets.XuanmingKey, "玄明", "npc_10052", new(84.71839904785156f, 0, 75.4999008178711f), 180, false, false);
var jingyuan = new AdventureVisibleNpc(FactionTravelAssets.ReturnKey, "净圆", "npc_10048", new(73.77429962158203f, 0, 52.20989990234375f), 180, false, true);
var xuanci = new AdventureVisibleNpc(FactionTravelAssets.XuanciKey, "玄慈", "npc_10018", new(102.88800048828125f, 0, 70.89469909667969f), 180, false, true);
Check(xuanming == XuanmingPresence.Visible, "actual_server_presence_matches_client_exact_identity");
Check(XuanmingPresence.SourceSpawnId == 15285 && XuanmingPresence.SourceEntryId == 1240 && XuanmingPresence.SourceModelId == 4082, "original_source_identity_constants");
Check(FactionTravelAssets.SourceSpawnId(xuanming) == 15285, "exact_source_spawn_15285");
Check(!FactionTravelAssets.IsTravelNpc(xuanming.Key), "display_identity_is_not_travel_permission");
Check(AdventureNpcAssets.NpcValid(xuanming, 204), "exact_original_display_binding");
foreach (var invalid in new[] { xuanming with { Key = "xuanming" }, xuanming with { Name = "玄慈" }, xuanming with { ModelResource = "npc_10018" },
    xuanming with { Position = xuanming.Position with { X = 84 } }, xuanming with { Position = xuanming.Position with { Y = 1 } },
    xuanming with { Position = xuanming.Position with { Z = 75 } }, xuanming with { HeadingDegrees = 0 },
    xuanming with { Position = new(float.NaN, 0, 0) }, xuanming with { CanContact = true }, xuanming with { InteractionImplemented = true } })
    Check(!AdventureNpcAssets.NpcValid(invalid, 204), "reject_changed_xuanming_identity_or_authority");
Check(!AdventureNpcAssets.NpcValid(xuanming, 100) && !AdventureNpcAssets.NpcValid(xuanming, 999), "reject_cross_map_xuanming");
var profile = AdventureMapProfiles.Shaolin;
var position = new Vec3((float)(profile.AnchorX + .32 * (1501 - profile.AnchorGsX)), 0, (float)(profile.AnchorZ - .16 * (3328 - profile.AnchorGsY)));
var movement = new AdventureMovementState { CharacterId = 1, CharacterGeneration = 1, PositionRevision = 1, Session = new('c', 32),
    PolicyId = profile.Policy, PolicyVersion = profile.Version, NavigationSha256 = profile.NavigationHash, GsMap = 204, ClientMap = 10007,
    XQ16 = 1501L * 65536, YQ16 = 3328L * 65536, Position = position, Destination = position, Saved = true, Speed = 4 };
var self = new AdventurePlayerSummary { CharacterId = 1, CharacterGeneration = 1, Revision = 1, AppearanceId = 1011, Gender = "male",
    Hp = 100, MaxHp = 100, PolicyId = AdventureEnvelope.CreationPolicy, PolicyVersion = 1, PolicySha256 = new('a', 64) };
var world = new AdventureWorldState { CharacterId = 1, CharacterGeneration = 1, Sequence = 1, PolicyId = profile.Policy, PolicyVersion = profile.Version,
    NavigationSha256 = profile.NavigationHash, GsMap = 204, ClientMap = 10007, MapName = "少林", Saved = true, Self = self, Movement = movement,
    Npcs = [jingyuan, xuanci, xuanming] };
Check(AdventureEnvelope.TryWorld(Packet(world), out var parsed) && parsed.Npcs.Count == 3, "accept_exact_three_npc_world");
Check(AdventureEnvelope.TryWorld(Packet(world with { Npcs = [jingyuan, xuanci] }), out _), "retain_legacy_two_npc_world_parser");
foreach (var invalid in new[] { world with { Npcs = [jingyuan, xuanci, xuanming, xuanming] }, world with { Npcs = [jingyuan, xuanming, xuanming] },
    world with { Npcs = [jingyuan, xuanci, xuanming with { Key = "fake" }] }, world with { Npcs = [jingyuan, xuanci, xuanming with { CanContact = true }] },
    world with { Npcs = [jingyuan, xuanci, xuanming with { InteractionImplemented = true }] }, world with { GsMap = 100 }, world with { ClientMap = 10025 } })
    Check(!AdventureEnvelope.TryWorld(Packet(invalid), out _), "reject_malformed_three_npc_world");
string json = Encoding.UTF8.GetString(Packet(world).Payload);
var root = JsonNode.Parse(json)!.AsObject(); root["npcs"]![2]!["unknownAuthority"] = true;
Check(!AdventureEnvelope.TryWorld(new(AdventureOp.World, Encoding.UTF8.GetBytes(root.ToJsonString())), out _), "reject_unknown_npc_field");
root = JsonNode.Parse(json)!.AsObject(); root["npcs"]![2]!.AsObject().Remove("canContact");
Check(!AdventureEnvelope.TryWorld(new(AdventureOp.World, Encoding.UTF8.GetBytes(root.ToJsonString())), out _), "reject_missing_canContact");

if (args.Length != 1) throw new ArgumentException("Pass a complete isolated client project path for actual asset-reader missing/restoration checks.");
string temporary = Path.Combine(Path.GetTempPath(), "xuanming-source-assets-" + Guid.NewGuid().ToString("N"));
try
{
    string folder = "assets/characters/";
    foreach (string model in new[] { "npc_10018", "npc_10048", "npc_10052" })
    {
        foreach (string extension in new[] { ".gltf", ".bin" }) Copy(folder + model + extension);
        using var doc = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(args[0], folder + model + ".gltf")));
        foreach (var image in doc.RootElement.GetProperty("images").EnumerateArray()) Copy(folder + image.GetProperty("uri").GetString()!);
    }
    FactionTravelAssets.VerifyNpcs(temporary, 204, CancellationToken.None); Check(true, "all_three_model_closures_valid");
    foreach (string relative in new[] { folder + "npc_10052.gltf", folder + "npc_10052.bin", folder + "textures/bed17843a58ed6a5.png" })
    {
        string path = Path.Combine(temporary, relative); byte[] exact = File.ReadAllBytes(path); File.Delete(path);
        bool denied = false;
        try { FactionTravelAssets.VerifyNpcs(temporary, 204, CancellationToken.None); }
        catch (InvalidDataException e) { denied = e.Message.Contains(relative, StringComparison.Ordinal); }
        Check(denied, "missing_resource_denied:" + relative);
        File.WriteAllBytes(path, exact);
        FactionTravelAssets.VerifyNpcs(temporary, 204, CancellationToken.None); Check(true, "exact_resource_restoration:" + relative);
    }
    void Copy(string relative)
    {
        string destination = Path.Combine(temporary, relative); Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        File.Copy(Path.Combine(args[0], relative), destination, true);
    }
}
finally { if (Directory.Exists(temporary)) Directory.Delete(temporary, true); }
Console.WriteLine($"XUANMING_PRESENCE_CLIENT_PASS checks={checks} native=false host=false syntheticWorld=true");
