using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31Combat;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using G = XinWuLin.GenericNewQuest;
namespace OrdinaryGroundSmallWindow;

internal static class Program
{
    private const string GenericRegistry = "d226981f9b5a5912cae6f5bb69bec307efd666b0c6dd5b8fa23ab0c89fec2eb0";
    public static int Main(string[] args)
    {
        if (args.Length != 3 || args[0] != "--new-private-roots") return RejectArguments(64, "replay_usage");
        string inputs, parent;
        try { (inputs, parent) = ReplayPaths.ValidateArguments(args[1], args[2]); }
        catch (ArgumentException e) { return RejectArguments(64, e.Message); }
        catch (IOException e) { return RejectArguments(65, e.Message); }
        catch (UnauthorizedAccessException e) { return RejectArguments(65, e.Message); }
        var gate = new BudgetGate(parent);
        string primary = Path.Combine(parent, "primary"), foreign = Path.Combine(parent, "foreign");
        try
        {
            ReplayPaths.VerifyInputs(inputs); // All37 exact bytes before any output creation.
            byte[] Read(string path) => File.ReadAllBytes(Path.Combine(inputs, path));
            var policy = PinnedPolicy.Load(Read("config/new-configured-world/quest1201-new-policy.v1.json"));
            var registry = All31Registry.LoadFile(Path.Combine(inputs, "config/new-configured-world/all31-monster-registry.v1.json"));
            var normalInput = NewGuide1206BindingInput.Compile(
                Read("config/new-configured-world/ordinary-guide1206-1209-source-deployment.v2.json"),
                Read("config/new-configured-world/npc-readonly-source.v1.json.gz"),
                Read("config/new-configured-world/talk-family-source-dialogue.v1.json"),
                Read("config/new-configured-world/talk-kill-source-dialogue.v1.json"));
            ReceiptChecks.Check(normalInput.DeploymentIdentity == FreshCombatQuestStore.Default1267OrdinaryDeployment, "normal_canonical_pin");
            var normal = G.Deployment.Load(normalInput.DeploymentJson.ToArray(), FreshCombatQuestStore.Default1267OrdinaryDeployment, GenericRegistry);
            var reviewed = G.Deployment.Load(Read("config/reviewed-task-candidates/guide1267-1269-admission.v1.json"),
                FreshCombatQuestStore.CombinedGuideDeploymentSha256, GenericRegistry);
            var catalog = NewConfiguredWorldCatalog.Load(Path.Combine(inputs, "config/configured-world/maps.v1.json"),
                Path.Combine(inputs, "client/assets/maps"), NewConfiguredWorldNavigationUse.NativeOnly);
            ReceiptChecks.Check(catalog.NativeNavigationCount == 29 && catalog.RequirePlayable(3).ClientMapId == 3, "full_real_native_catalog");
            // Source parsing/normalization/navigation loading has succeeded; still no output exists.
            gate.Start();
            ReceiptChecks.Run(primary, foreign, policy, registry, normal, reviewed, store => new SourceGeometry(catalog, store), gate);
            gate.Result(true, "actual_receipt_unknown_monotonic_lifecycle_and_cold_attempt_rejection"); return 0;
        }
        catch (Exception e)
        {
            try { gate.Result(false, e.ToString()); } catch (Exception) { /* Nonzero exit still reports failure if stdout is unavailable. */ }
            return 1;
        }
    }

    private static int RejectArguments(int code, string reason)
    {
        if (reason.Length > 1000) reason = reason[..1000];
        Console.WriteLine(JsonSerializer.Serialize(new { kind="store23-admission-reject", code, reason }));
        return code;
    }

    // Source-informed small adapter, NOT the Host class or a navigation stub.
    // Mirrors the production combat session's nested Geometry ownership/position checks;
    // uses the real authoritative Store position and the exact loaded native catalog.
    private sealed class SourceGeometry(NewConfiguredWorldCatalog catalog, FreshCombatQuestStore store) : IServerHitGeometry
    {
        public bool Admits(HitSegment segment)
        {
            var p = store.Read().Position;
            if (p.MapId is < 1 or > 65535 || segment.MapId != p.MapId || segment.MapEpoch != p.MapEpoch ||
                segment.OwnerX != p.X || segment.OwnerZ != p.Z) return false;
            var map = catalog.RequirePlayable(checked((uint)p.MapId));
            if (map.RuntimeMapId != 1_000_000 + p.MapId) return false;
            return catalog.ContainsSegment(segment.MapId, segment.OwnerX, segment.OwnerZ, segment.TargetX, segment.TargetZ);
        }
    }
}

