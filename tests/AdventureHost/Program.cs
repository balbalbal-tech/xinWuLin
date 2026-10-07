using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

if (args.Length > 0 && args[0] == "--verify") { await AdventureFreshProcess.Verify(args[1..]); return; }
if (args.Length != 3) throw new ArgumentException("usage: AdventureHost.Tests repository-root verified-maps report-directory");
await new AdventureHostSuite(args).Run();

internal sealed partial class AdventureHostSuite
{
    private readonly string _root, _maps, _report;
    private readonly string _private = Path.Combine(Path.GetTempPath(), "adventure-host-" + Guid.NewGuid().ToString("N"));
    private readonly List<string> _passed = [];
    private readonly List<object> _evidence = [];
    private int _assertions;
    internal AdventureHostSuite(string[] args)
    {
        _root = Path.GetFullPath(args[0]); _maps = Path.GetFullPath(args[1]); _report = Path.GetFullPath(args[2]);
        if (Directory.Exists(_report)) throw new InvalidOperationException("adventure_test_fresh_report_directory_required");
        Directory.CreateDirectory(_report); Directory.CreateDirectory(_private);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(_private, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
    }
    private void Check(bool condition, string label) { _assertions++; if (!condition) throw new InvalidOperationException("adventure_host_assertion:" + label); }
    private async Task Test(string name, Func<Task> run) { await run(); _passed.Add(name); Console.WriteLine("PASS " + name); }
    private AdventureFixture Fixture(string name, bool enabled = true) => new(_root, _maps, Path.Combine(_private, name), enabled);
    private static string Code(Packet p) => p.Opcode switch
    {
        Op.Result => p.Json<ActionResult>().Error,
        AdventureOp.CreateResult => p.Json<AdventureCreateResult>().Code,
        AdventureMovementOp.Reply => p.Json<AdventureMovementReply>().Code,
        _ => throw new InvalidOperationException("adventure_test_unexpected_reply")
    };
    private static bool Denied(Packet p) => p.Opcode switch
    {
        Op.Result => !p.Json<ActionResult>().Success,
        AdventureOp.CreateResult => !p.Json<AdventureCreateResult>().Accepted,
        AdventureMovementOp.Reply => !p.Json<AdventureMovementReply>().Accepted,
        _ => false
    };
    private static AdventurePosition Position(AdventureMovementState state) => new(state.GsMap, state.XQ16, state.YQ16);
    internal async Task Run()
    {
        try
        {
            await Test("registration-create-policy-wire-validation", CreationWire);
            await Test("owned-creation-four-slots-global-name-and-logout-replay", CreationOwnership);
            await Test("creation-save-failure-has-no-half-actor-and-retry-is-durable", CreationFailure);
            await Test("failed-registration-shared-npc-save-recovers-existing-adventure", RegistrationRecovery);
            await Test("mixed-legacy-lifecycle-combat-dirty-checkpoints-recover-adventure", MixedLegacyRecovery);
            await Test("disabled-existing-profile-remains-unmodified", DisabledProfile);
            await Test("movement-wire-context-rate-sequence-and-cancel", MovementBoundaries);
            await Test("actual-original-navigation-obstruction-route-and-server-speed", NavigationRoute);
            await Test("movement-save-fault-freezes-and-checkpoints-exact-prefix", MovementFailure);
            await Test("disconnect-replacement-expiry-and-fresh-os-restart", SessionAndRestart);
            Directory.Delete(_private, true);
            var report = new
            {
                success = true, scenarios = _passed.Count, assertions = _assertions, passed = _passed, evidence = _evidence,
                transport = "Real authenticated production loopback TCP with production 100ms scheduler and actual pinned navigation",
                authority = "Every account is really registered and every normal actor created through production wire; no normal-player imports, seeded normal actors, trusted teleport, injected reply, direct movement tick or worlddb authority. Separate mixed compatibility case imports two explicitly labelled legacy initial profiles only, with no assignment, entity, death or reward.",
                time = "Controlled TimeProvider; all movement advancement still executes in the real production background scheduler",
                faults = "Actual BeforeReplace and NPC BeforeSave faults armed through BeforeHandle during a real Ping under the host serialization gate",
                separateAuthenticatedOsReopen = true, privateStateRemoved = true,
                originalGsExecuted = false, godotRenderingTestedHere = false,
                compatibility = "Disabled legacy profile behavior and mixed legacy dirty-checkpoint recovery are covered; broader imported-actor preservation is covered by AdventureCreation"
            };
            File.WriteAllText(Path.Combine(_report, "report.json"), JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }) + "\n");
            Manifest(); Console.WriteLine(JsonSerializer.Serialize(new { success = true, scenarios = _passed.Count, assertions = _assertions }));
        }
        catch (Exception error)
        {
            File.WriteAllText(Path.Combine(_report, "failure.json"), JsonSerializer.Serialize(new { success = false, passed = _passed,
                assertions = _assertions, errorType = error.GetType().Name, label = error.Message.StartsWith("adventure_") ? error.Message : "unexpected_test_failure" }, new JsonSerializerOptions { WriteIndented = true }));
            throw;
        }
        finally { if (Directory.Exists(_private)) Directory.Delete(_private, true); }
    }
    private void Manifest()
    {
        var sources = new[] { "server-business/Online", "server-business/ModernLua", "shared", "server/GS/Pak" }
            .SelectMany(relative => Directory.EnumerateFiles(Path.Combine(_root, relative), "*", SearchOption.AllDirectories))
            .Where(path => (path.EndsWith(".cs", StringComparison.Ordinal) || path.EndsWith(".csproj", StringComparison.Ordinal)) &&
                !Path.GetRelativePath(_root, path).Split(Path.DirectorySeparatorChar).Any(part => part is "obj" or "bin"))
            .Select(path => Path.GetRelativePath(_root, path));
        var files = sources.Append("tests/WantedCombatHost/FixtureData.cs")
            .Concat(Directory.GetFiles(Path.Combine(_root, "tests/AdventureHost"), "*", SearchOption.TopDirectoryOnly).Select(p => Path.GetRelativePath(_root, p)))
            .Order().Select(p => new { path = p, bytes = new FileInfo(Path.Combine(_root, p)).Length, sha256 = Digest(Path.Combine(_root, p)) }).ToArray();
        var binaries = AppDomain.CurrentDomain.GetAssemblies().Where(a => !a.IsDynamic &&
                (a.GetName().Name!.StartsWith("Jianxia2.", StringComparison.Ordinal) || a.GetName().Name!.StartsWith("Recovered.", StringComparison.Ordinal)))
            .OrderBy(a => a.GetName().Name)
            .Select(a => new { file = Path.GetFileName(a.Location), bytes = new FileInfo(a.Location).Length, sha256 = Digest(a.Location) }).ToArray();
        var native = System.Diagnostics.Process.GetCurrentProcess().Modules.Cast<System.Diagnostics.ProcessModule>()
            .Where(m => Path.GetFileName(m.FileName) == "libbusiness_lua.so").Select(m => m.FileName).Distinct()
            .Select(path => new { file = Path.GetFileName(path), bytes = new FileInfo(path).Length, sha256 = Digest(path) }).ToArray();
        if (native.Length != 1) throw new InvalidOperationException("adventure_test_native_module_manifest");
        File.WriteAllText(Path.Combine(_report, "manifest.json"), JsonSerializer.Serialize(new { sources = files, binaries,
            native, navigationSha256 = AdventureNavigation.NavigationSha256, verifiedMapsSha256 = Digest(_maps) }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
    }
    private static string Digest(string path) { using var input = File.OpenRead(path); return Convert.ToHexString(SHA256.HashData(input)).ToLowerInvariant(); }
}
