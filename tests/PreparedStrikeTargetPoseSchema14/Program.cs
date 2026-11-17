using System.Linq.Expressions;
using System.Reflection;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31Combat;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;

if (args.Length != 1 || !Path.IsPathFullyQualified(args[0]))
    throw new ArgumentException("Usage: PreparedStrikeTargetPoseSchema14 <fresh-absolute-fixture-parent>");

var repo = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../.."));
var fixtureParent = Path.GetFullPath(args[0]);
Directory.CreateDirectory(fixtureParent);
var config = Path.Combine(repo, "config/new-configured-world");
var catalog = NewConfiguredWorldCatalog.Load(
    Path.Combine(repo, "config/configured-world/maps.NEW168-170.v1.json"),
    Path.Combine(repo, "client/assets/maps"),
    NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,
    semanticIdentity: true);
var population = NewConfiguredPopulationCatalog.Load(Path.Combine(config, "population.packed.v1.json"), semanticIdentity: true);
var registryPath = Path.Combine(config, "all31-monster-registry.v1.json");
var registry = All31Registry.LoadFile(registryPath);
var source = registry.Monsters[100013604];
var startup = LoadDefaultStartup(config);
var sessionAssembly = typeof(NewConfiguredManualLevelCombatSession).Assembly;
var frameType = sessionAssembly.GetType("Jianxia2.BusinessHost.ConfiguredWorld.NewPreparedStrikeHostFrame", throwOnError: true)!;
var frameConstructor = frameType.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
    .Single(c => c.GetParameters().Length == 4);
var enable = typeof(NewConfiguredManualLevelCombatSession).GetMethod("EnablePreparedStrike", BindingFlags.Instance | BindingFlags.NonPublic)!;
var scopeProperty = typeof(NewConfiguredManualLevelCombatSession).GetProperty("PreparedStrikeScope", BindingFlags.Instance | BindingFlags.NonPublic)!;
var start = typeof(NewConfiguredManualLevelCombatSession).GetMethod("StartPreparedStrike", BindingFlags.Instance | BindingFlags.NonPublic)!;
var advance = typeof(NewConfiguredManualLevelCombatSession).GetMethod("AdvancePreparedStrike", BindingFlags.Instance | BindingFlags.NonPublic)!;
var cancel = typeof(NewConfiguredManualLevelCombatSession).GetMethod("CancelPreparedStrike", BindingFlags.Instance | BindingFlags.NonPublic)!;
var journalProperty = typeof(NewConfiguredManualLevelCombatSession).GetProperty("TalkFamilyOwnedJournal", BindingFlags.Instance | BindingFlags.NonPublic)!;

RunCase("unrelated", expectPreparing: true, moveOtherTarget: true, revert: false);
Console.WriteLine("PASS schema14 v1 preparation survives an unrelated monster pose commit");
RunCase("target-aba", expectPreparing: false, moveOtherTarget: false, revert: true);
Console.WriteLine("PASS schema14 v1 cancels when the prepared target pose changes and returns (ABA)");
Console.WriteLine("PASS TOTAL 2 schema14 v1 target-pose invariants; current production source and fresh fixture");

void RunCase(string name, bool expectPreparing, bool moveOtherTarget, bool revert)
{
    var root = Path.Combine(fixtureParent, name);
    if (Directory.Exists(root) || File.Exists(root)) throw new IOException("fresh case path required: " + root);
    Directory.CreateDirectory(Path.GetDirectoryName(root)!);

    var saveType = typeof(NewConfiguredManualLevelWorldSave);
    var creation = OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2("Pose" + name.Replace("-", "", StringComparison.Ordinal), 1);
    var ctor = saveType.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
        .Single(c => c.GetParameters().Length == 17 && c.GetParameters()[7].ParameterType == startup.GetType());
    var npcSource = startup.GetType().GetProperty("NpcSource", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(startup)!;
    var npcSha = (string)npcSource.GetType().GetProperty("IdentitySha256", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(npcSource)!;
    var args = new object?[]
    {
        root, catalog, 25u, Path.Combine(config, "quest1201-new-policy.v1.json"), registryPath,
        population.IdentitySha256, npcSha, startup, creation, null, false, true, false, null, false, null, false
    };
    var save = (NewConfiguredManualLevelWorldSave)ctor.Invoke(args);
    NewConfiguredManualLevelCombatSession? session = null;
    try
    {
        var token = File.ReadAllText(Path.Combine(root, NewConfiguredManualLevelWorldSave.TokenFile)).Trim();
        Check(save.Authorize(token), "generated access token binds the actual Store owner");
        Check(save.Aggregate.StorageSchemaVersion == 14, "fresh schema14 owner profile");

        var position = new NewConfiguredWorldPosition(
            3, 1_000_003, save.Position.MapEpoch + 1, save.Position.Revision + 1, source.X, source.Z);
        session = new(new object(), save, catalog, population, () => position, position);
        Check(save.Aggregate.Read().OrdinaryPoses is not null, "map entry creates the schema14 ordinary pose partition");
        var gate = session.GetType().GetField("gate", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(session)!;
        var connection = new object();
        var reader = Expression.Lambda(
            typeof(Func<>).MakeGenericType(frameType),
            Expression.New(frameConstructor,
                Expression.Constant(connection, typeof(object)),
                Expression.Constant(true), Expression.Constant(true), Expression.Constant(false)))
            .Compile();
        var clock = new TestClock();
        Check((bool)enable.Invoke(session, new object?[] { gate, true, NewConfiguredPreparedStrikeProtocol.Mode, reader, clock })!, "explicit v1 test owner enables prepared strike");

        var snapshot = save.Aggregate.Read();
        var target = snapshot.Combat!.Targets.Single(t => t.Identity.EntityId == source.EntityId);
        var scope = scopeProperty.GetValue(session)!;
        var journal = journalProperty.GetValue(session)!;
        var unrelated = snapshot.Combat.Targets.First(t => t.Hp > 0 && t.Identity.EntityId != target.Identity.EntityId);
        NewConfiguredAll31Attack MakeAttack(CombatQuestSnapshot root, TargetState selected) =>
            new(1, 1, 3, position.MapEpoch, position.Revision, selected.Identity.EntityId, selected.Generation, selected.Revision)
            { RuntimePoseRevision = root.OrdinaryPoses!.PoseRevision };
        NewPreparedStrikeStart MakeRequest(NewConfiguredAll31Attack attack) => new(1,
            NewConfiguredPreparedStrikeProtocol.Mode, NewConfiguredPreparedStrikeProtocol.Slot, 1,
            (NewPreparedStrikeScope)scope, attack);

        NewConfiguredAll31Attack attack;
        NewPreparedStrikeReply started;
        if (moveOtherTarget)
        {
            attack = MakeAttack(snapshot, target);
            var staleRequest = MakeRequest(attack);
            var unrelatedPose = save.Aggregate.ReadOrdinaryPose(snapshot, unrelated);
            CommitPose(session, save, journal, unrelated, FindAdmittedStep(unrelatedPose));
            var staleReply = (NewPreparedStrikeReply)start.Invoke(session, new object[] { staleRequest })!;
            Check(!staleReply.Accepted && staleReply.Code == "Rejected:target_pose", "stale global pose revision is still rejected at admission");

            snapshot = save.Aggregate.Read();
            target = snapshot.Combat!.Targets.Single(t => t.Identity.EntityId == source.EntityId);
            attack = MakeAttack(snapshot, target);
            started = (NewPreparedStrikeReply)start.Invoke(session, new object[] { MakeRequest(attack) })!;
            Check(started.Accepted && started.State?.Phase == "Preparing", "fresh global pose revision admits preparation");

            var current = save.Aggregate.Read();
            var currentUnrelated = current.Combat!.Targets.Single(t => t.Identity.EntityId == unrelated.Identity.EntityId);
            var movedPose = save.Aggregate.ReadOrdinaryPose(current, currentUnrelated);
            CommitPose(session, save, journal, currentUnrelated, FindAdmittedStep(movedPose));
        }
        else
        {
            attack = MakeAttack(snapshot, target);
            started = (NewPreparedStrikeReply)start.Invoke(session, new object[] { MakeRequest(attack) })!;
            Check(started.Accepted && started.State?.Phase == "Preparing", "preparation captures the current target and global start revision");
            var pose = save.Aggregate.ReadOrdinaryPose(snapshot, target);
            CommitPose(session, save, journal, target, FindAdmittedStep(pose));
        }
        if (revert)
        {
            var current = save.Aggregate.Read();
            var currentTarget = current.Combat!.Targets.Single(t => t.Identity.EntityId == target.Identity.EntityId);
            var originalPose = save.Aggregate.ReadOrdinaryPose(snapshot, target);
            CommitPose(session, save, journal, currentTarget, originalPose);
        }

        var state = advance.Invoke(session, null);
        var phase = (string)state!.GetType().GetProperty("Phase")!.GetValue(state)!;
        var code = (string)state.GetType().GetProperty("Code")!.GetValue(state)!;
        if (expectPreparing)
        {
            Check(phase == "Preparing", $"post-admission unrelated pose revisions leave target watch current (actual={phase}:{code})");
            Check(((NewConfiguredAll31AttackResult)typeof(NewConfiguredManualLevelCombatSession)
                    .GetMethod("Attack", BindingFlags.Instance | BindingFlags.Public)!
                    .Invoke(session, new object[] { attack })!).Code == "Rejected:prepared_strike_busy",
                "pending preparation continues to block ordinary attack");
            var control = new NewPreparedStrikeControl(1, NewConfiguredPreparedStrikeProtocol.Mode, 1, (NewPreparedStrikeScope)scope);
            var cancelled = (NewPreparedStrikeReply)cancel.Invoke(session, new object[] { control })!;
            Check(cancelled.State?.Code == "Cancelled:explicit", "confirmed cancellation remains available");
        }
        else
        {
            Check(phase == "Cancelled" && code == "Cancelled:target_pose", $"target pose ABA remains invalid (actual={phase}:{code})");
        }
    }
    finally
    {
        session?.Dispose();
        save.Dispose();
    }
}

OrdinaryTargetPose FindAdmittedStep(OrdinaryTargetPose pose)
{
    foreach (var (dx, dz) in new[] { (.2, 0d), (0d, .2), (-.2, 0d), (0d, -.2) })
    {
        var candidate = pose with { X = pose.X + dx, Z = pose.Z + dz, Moving = true };
        if (catalog.ContainsSegment(3, pose.X, pose.Z, candidate.X, candidate.Z)) return candidate;
    }
    throw new InvalidOperationException("no admitted short step for target pose");
}

void CommitPose(NewConfiguredManualLevelCombatSession owner, NewConfiguredManualLevelWorldSave save, object journal, TargetState target, OrdinaryTargetPose next)
{
    var current = save.Aggregate.Read();
    save.Aggregate.CommitOrdinaryPoses(save.OwnerLease!, (MapJournal)journal, current,
        current.OrdinaryPoses!.PoseRevision, new[] { next with { EntityId = target.Identity.EntityId, Generation = target.Generation } });
}

object LoadDefaultStartup(string configDirectory)
{
    var type = typeof(NewConfiguredManualLevelCombatSession).Assembly.GetType(
        "Jianxia2.BusinessHost.ConfiguredWorld.NewDefaultGenericQuestStartup", throwOnError: true)!;
    return type.GetMethod("LoadGuides1206And1209", BindingFlags.Static | BindingFlags.NonPublic)!
        .Invoke(null, new object[] { configDirectory, Path.Combine(configDirectory, "npc-readonly-source.v1.json.gz") })!;
}

void Check(bool condition, string description)
{
    if (!condition) throw new InvalidOperationException("ASSERT: " + description);
    Console.WriteLine("PASS " + description);
}

sealed class TestClock : TimeProvider
{
    public override long TimestampFrequency => TimeSpan.TicksPerSecond;
    public override long GetTimestamp() => 0;
}
