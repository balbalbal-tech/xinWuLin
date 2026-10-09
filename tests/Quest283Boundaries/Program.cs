using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.Quest283Transactions;

if (args.Length != 2) throw new ArgumentException("usage: Quest283Boundaries.Tests PRIVATE_EARNED_FIXTURE_MALE_DIR FRESH_REPORT_FILE");
string fixture = Path.GetFullPath(args[0]), report = Path.GetFullPath(args[1]);
if (File.Exists(report)) throw new InvalidOperationException("fresh_report_required");
using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(fixture, "fixture.json")));
uint id = manifest.RootElement.GetProperty("characterId").GetUInt32();
long now = manifest.RootElement.GetProperty("clock").GetProperty("utcNow").GetDateTimeOffset().ToUnixTimeMilliseconds();
byte[] bytes = File.ReadAllBytes(Path.Combine(fixture, "save/business-world.json"));
string inputSha = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant();
if (inputSha != manifest.RootElement.GetProperty("save").GetProperty("sha256").GetString()) throw new InvalidDataException("earned_fixture_digest_mismatch");
string temp = Path.Combine(Path.GetTempPath(), "quest283-boundaries-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(temp);
if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(temp, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
int checks = 0, coldCheckpoints = 0;
void Check(bool value, string name) { checks++; if (!value) throw new InvalidOperationException("FAIL:" + name); }
try
{
    foreach (string name in new[] { "first", "second" }) { Directory.CreateDirectory(Path.Combine(temp, name)); File.WriteAllBytes(Path.Combine(temp, name, "business-world.json"), bytes); }
    using var first = new BusinessStore(Path.Combine(temp, "first"));
    using var second = new BusinessStore(Path.Combine(temp, "second"));
    var p = first.State.AdventurePlayers[id]; var a = first.State.Gameplay.Actors[id];
    Quest283Request Request() => new("bounded-probe", p.CharacterGeneration, a.Revision, p.Revision);
    void Denied(string expected)
    { var r = Quest283Admission.PrepareAccept(first, id, Request(), now); Check(!r.Ready && r.Prepared is null && r.Code == expected, expected + ":actual=" + r.Code); }
    var preparation = Quest283Admission.PrepareAccept(first, id, Request(), now).Prepared ?? throw new InvalidOperationException("real_fixture_not_ready");
    Check(p.Experience == 358 && a.Level == 10 && a.Potential == 28 && p.NoviceHunting!.Completions.ContainsKey(282), "exact real earned endpoint");
    first.HoldPreparedWholeTransition(); Denied("quest283_store_transition_pending"); first.CompletePreparedWholePublication();
    first.PendingWantedMapEntry = new(new(), 0, 0); // Rejection-only pending marker; never Capture/Save/commit.
    Denied("quest283_store_transition_pending");
    bool pendingRejected = false; try { preparation.RequireUnchanged(first); } catch (InvalidOperationException e) { pendingRejected = e.Message == "quest283_store_transition_pending"; }
    Check(pendingRejected, "prepared input cannot bypass a later pending map transition"); first.PendingWantedMapEntry = null;
    long ar = a.Revision, pr = p.Revision;
    a.Revision = long.MaxValue; Denied("quest283_revision_exhausted"); a.Revision = ar;
    p.Revision = AdventureInitialPolicy.MaximumRevision; Denied("quest283_revision_exhausted"); p.Revision = pr;
    // Equal state bytes in another exclusive store are allowed by a *preimage*
    // comparison. This MUST NOT be misreported as authenticated owner authority.
    preparation.RequireUnchanged(second);
    Check(!preparation.ProductionAdmission, "same-state second store does not create production authorization");
    Check(typeof(PreparedQuest283Prerequisites).GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
        .All(property => property.PropertyType != typeof(OnlineState) && property.PropertyType != typeof(StoredAdventurePlayer)), "no mutable state reference in prepared data");
    Check(Quest283Admission.Fingerprint(first.State) == Quest283Admission.Fingerprint(second.State), "negative fixtures fully restored");
    string checkpointRoot = Path.Combine(Directory.GetParent(fixture)!.FullName, "quest283-checkpoints");
    foreach (string checkpointManifest in Directory.GetFiles(checkpointRoot, "*-manifest.json").Order())
    {
        using var m = JsonDocument.Parse(File.ReadAllBytes(checkpointManifest));
        string label = m.RootElement.GetProperty("label").GetString()!;
        byte[] actual = File.ReadAllBytes(Path.Combine(checkpointRoot, label + ".json"));
        string actualSha = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(actual)).ToLowerInvariant();
        Check(actualSha == m.RootElement.GetProperty("sha256").GetString(), "actual checkpoint manifest digest:" + label);
        string copy = Path.Combine(temp, "checkpoint-" + label); Directory.CreateDirectory(copy);
        File.WriteAllBytes(Path.Combine(copy, "business-world.json"), actual);
        using var checkpoint = new BusinessStore(copy);
        uint cid = m.RootElement.GetProperty("characterId").GetUInt32();
        var cp = checkpoint.State.AdventurePlayers[cid]; var ca = checkpoint.State.Gameplay.Actors[cid];
        var result = Quest283Admission.PrepareAccept(checkpoint, cid, new("latest-cold", cp.CharacterGeneration, ca.Revision, cp.Revision), m.RootElement.GetProperty("unixMs").GetInt64());
        bool pending = m.RootElement.GetProperty("pending").GetBoolean();
        Check(pending ? !result.Ready && result.Code == "quest283_growth_timer_pending" : result.Ready, "latest actual checkpoint admission:" + label);
        Check(File.ReadAllBytes(Path.Combine(copy, "business-world.json")).SequenceEqual(actual), "latest cold load does not rewrite checkpoint:" + label);
        coldCheckpoints++;
    }
    Check(coldCheckpoints == 19, "all nineteen actual earned or pending checkpoints consumed");
    Check(File.ReadAllBytes(Path.Combine(temp, "first/business-world.json")).SequenceEqual(bytes) &&
        File.ReadAllBytes(Path.Combine(temp, "second/business-world.json")).SequenceEqual(bytes), "all probe disks retain exact earned input bytes");
}
finally { Directory.Delete(temp, true); }
File.WriteAllText(report, JsonSerializer.Serialize(new { passed = true, checks, coldCheckpoints, realFixtureDigestVerified = true,
    boundaries = new[] { "held whole proposal", "pending map entry", "actor revision exhaustion", "player revision exhaustion", "equal preimage is never owner authorization" },
    originalFixtureUnchanged = File.ReadAllBytes(Path.Combine(fixture, "save/business-world.json")).SequenceEqual(bytes),
    privateCopiesRemoved = !Directory.Exists(temp), productionAdmission = false }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine("PASS Quest283 real-store boundary probes " + checks + " checks");
