using Jianxia2.BusinessHost;
using Jianxia2.Shared;
using System.Security.Cryptography;
using System.Text.Json;

if (OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("private_fixture_unix_only");
if (args.Length != 6) throw new ArgumentException("FROZEN_RESOURCE_ROOT MAPS PRIVATE_CHECKPOINT PRIVATE_FRESH_SAVE OUTPUT PORT");
string root = Path.GetFullPath(args[0]), maps = Path.GetFullPath(args[1]), input = Path.GetFullPath(args[2]), save = Path.GetFullPath(args[3]), output = Path.GetFullPath(args[4]);
if (!save.StartsWith("/tmp/", StringComparison.Ordinal) || Directory.Exists(save) || File.Exists(save)) throw new InvalidOperationException("fresh_private_tmp_save_required");
byte[] original = File.ReadAllBytes(input);
string inputHash = Convert.ToHexString(SHA256.HashData(original)).ToLowerInvariant();
if (inputHash != "61866037381f8410035c07fac0ed22a2c3e8ae0566cb86a953a8d131b3f22071")
{
    using var meta = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(input)!, "earned282-level1-manifest.json")));
    if (Environment.GetEnvironmentVariable("XUANMING_LIVE_MODE") != "cold-return" || meta.RootElement.GetProperty("kind").GetString() != "actual-tcp-travel-departure" ||
        meta.RootElement.GetProperty("sha256").GetString() != inputHash || meta.RootElement.GetProperty("sourceSha256").GetString() != "61866037381f8410035c07fac0ed22a2c3e8ae0566cb86a953a8d131b3f22071")
        throw new InvalidOperationException("genuine_tcp_away_provenance_required");
}
Directory.CreateDirectory(save, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
string saveFile = Path.Combine(save, "business-world.json"); File.WriteAllBytes(saveFile, original); File.SetUnixFileMode(saveFile, UnixFileMode.UserRead | UnixFileMode.UserWrite);
Directory.CreateDirectory(output);
string runId = Environment.GetEnvironmentVariable("XUANMING_RUN_ID") ?? "";
if (runId.Length != 32 || !runId.All(char.IsAsciiHexDigit)) throw new InvalidOperationException("fresh_host_run_id_required");
string R(string component) => Path.Combine(root, "server-business/Online", component, "Resources");
await using var host = new BusinessServer(new(Path.Combine(root, "server-business/ModernLua/data/npc-learning"), save, maps, int.Parse(args[5]),
 AdventureNavigationPath: Path.Combine(R("Adventure"), "quanzhou-navigation.json.gz"), StarterStoryRoot: R("StarterStory"), StarterStoryEnabled: true,
 CityTourRoot: R("CityTour"), StarterTrainingRoot: R("StarterTraining"), StarterTownRoot: R("StarterTown"), StarterTownTeacherGuardPolicy: "new-local-teacher-anti-enthrallment0-v1",
 NoviceHuntingRoot: R("NoviceHunting"), OrdinaryCraftingRoot: R("OrdinaryCrafting"), OrdinaryGrowthRoot: Path.Combine(root, "server-business/ModernLua/data/player-growth"),
 OrdinaryGrowthExperienceRoot: Path.Combine(root, "server-business/Online/WantedCombat/ExperienceSources"), ActiveSkillQaEnabled: true, OrdinaryCombatEnabled: true,
 OrdinaryStorageEnabled: true, FactionTravelEnabled: true, ShaolinNavigationPath: Path.Combine(R("FactionTravel"), "shaolin-navigation.json.gz"), Quest283Enabled: true));
object Facts() => host.Store.State.AdventurePlayers.OrderBy(p => p.Key).Select(pair => new {
    characterId = pair.Key, pair.Value.Experience, pair.Value.Sect, task3359 = pair.Value.Tasks[3359],
    quest283 = pair.Value.Quest283, skills = host.Store.State.Gameplay.Actors[pair.Key].Skills
}).ToArray();
string StateHash() => Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(Facts(), BusinessStore.Json))).ToLowerInvariant();
string protectedBefore = StateHash();
var counts = new Dictionary<ushort, int>(); object gate = new();
void Trace()
{
    string path = Path.Combine(output, "trace.json"); File.WriteAllText(path + ".tmp", JsonSerializer.Serialize(new { counts })); File.Move(path + ".tmp", path, true);
}
// Read-only opcode counts. No altered clocks, fabricated replies, rewards,
// coordinates or movement ticks: the actual production scheduler runs normally.
host.BeforeHandle = p => { lock (gate) { counts[p.Opcode] = counts.GetValueOrDefault(p.Opcode) + 1; Trace(); } };
Trace(); await host.StartAsync();
File.WriteAllText(Path.Combine(output, "host-ready.json"), JsonSerializer.Serialize(new {
    runId, port = host.Port, processId = Environment.ProcessId, quest283Registered = true, inputSha256 = inputHash,
    authority = "candidate fixed04 plus Xuanming projection; actual production Host/TCP and real clock/scheduler"
}));
while (!File.Exists(Path.Combine(output, "stop.request"))) await Task.Delay(100);
await host.DisposeAsync();
string protectedAfter = StateHash();
bool unchanged = File.ReadAllBytes(input).SequenceEqual(original), noQuestCommit = counts.GetValueOrDefault(Quest283Op.Commit) == 0;
File.WriteAllText(Path.Combine(output, "host-final-facts.json"), JsonSerializer.Serialize(new {
    originalCheckpointUnchanged = unchanged, protectedGameplayUnchanged = protectedBefore == protectedAfter, protectedBefore, protectedAfter, noQuestCommit,
    durableSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(saveFile))).ToLowerInvariant(),
    source = "read-only hashes after production Host shutdown; no credentials or save body included"
}));
if (!unchanged || protectedBefore != protectedAfter || !noQuestCommit) throw new InvalidOperationException("presence_run_changed_protected_gameplay");
