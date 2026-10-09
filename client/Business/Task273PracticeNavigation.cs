using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public sealed record TaskJournalPracticeDestination(int TargetId, int Generation, string Name, Vec3 Position);
public sealed record TaskJournalPracticeNavigationResult(string Code, TaskJournalPracticeDestination? Destination)
{
    public bool CanNavigate => Destination is not null;
}

// NEW read-only guidance for original task273's three-target objective. Only
// previously validated server snapshots are inputs. No actor, NPC, damage,
// quest, reward, target lifetime or current-position authority is created here.
public static class TaskJournalPracticeNavigation
{
    public static TaskJournalPracticeNavigationResult Resolve(StarterStoryState story, int taskId,
        AdventureWorldState? world, AdventureMovementState? movement, StarterTrainingState? training)
    {
        var tasks = story.Tasks.Where(t => t.TaskId == taskId).ToArray();
        if (tasks.Length != 1 || !TaskJournalModel.UsesPracticeTargets(tasks[0])) return Deny("not_practice_objective");
        if (story.CharacterId == 0 || story.Generation <= 0 || story.Revision <= 0 ||
            world is not { Saved: true, GsMap: 100, ClientMap: 10025 } ||
            movement is not { Saved: true, Moving: false, GsMap: 100, ClientMap: 10025, Code: "" } ||
            world.CharacterId != story.CharacterId || world.CharacterGeneration != story.Generation ||
            world.Self.CharacterId != story.CharacterId || world.Self.CharacterGeneration != story.Generation ||
            world.Self.Revision != story.Revision || world.Self.Hp <= 0 ||
            movement.CharacterId != story.CharacterId || movement.CharacterGeneration != story.Generation ||
            movement.PositionRevision != story.Revision || !movement.Position.IsFinite ||
            world.PolicyId != AdventureEnvelope.MovementPolicy || world.PolicyVersion != 1 || world.NavigationSha256 != AdventureEnvelope.NavigationHash ||
            movement.PolicyId != world.PolicyId || movement.PolicyVersion != world.PolicyVersion || movement.NavigationSha256 != world.NavigationSha256 ||
            movement.Session.Length != 32 || !movement.Session.All(Uri.IsHexDigit)) return Deny("world_snapshot_stale");
        // A world poll from before/after this exact saved movement cannot certify
        // the origin or target selection for the currently displayed journal.
        if (world.Movement is not { Saved: true, Moving: false, Code: "" } observed ||
            observed.CharacterId != movement.CharacterId || observed.CharacterGeneration != movement.CharacterGeneration ||
            observed.Session != movement.Session || observed.PositionRevision != movement.PositionRevision ||
            observed.LastSequence != movement.LastSequence || observed.Position != movement.Position ||
            observed.GsMap != movement.GsMap || observed.ClientMap != movement.ClientMap) return Deny("world_movement_stale");
        if (training is null || !StarterTrainingEnvelope.StateValid(training) ||
            !training.Adopted || !training.QuestAccepted || training.QuestCompleted ||
            training.CharacterId != story.CharacterId || training.CharacterGeneration != story.Generation ||
            training.Revision != story.Revision || training.PositionRevision != movement.PositionRevision ||
            training.MovementSession != movement.Session) return Deny("training_snapshot_stale");
        if (story.StarterTraining is not { Adopted: true } objective ||
            objective.PolicyId != training.PolicyId || objective.SourceCatalogSha256 != training.SourceCatalogSha256 ||
            objective.KillCount != training.KillCount || objective.RequiredKills != training.RequiredKills ||
            objective.TriggerCompleted != training.TriggerCompleted || training.TriggerCompleted)
            return Deny("objective_snapshot_stale");
        // NEW deterministic convenience: shortest Euclidean distance, then lower
        // server target ID for exact ties. It is not original GS auto-navigation.
        var target = training.Targets.Where(t => t.Hp > 0 && !t.DeathCredited &&
                t.GsMap == movement.GsMap && t.ClientMap == movement.ClientMap && t.Position.IsFinite)
            .OrderBy(t => DistanceSquared(movement.Position, t.Position)).ThenBy(t => t.TargetId).FirstOrDefault();
        return target is null ? Deny("no_live_practice_target") :
            new("", new(target.TargetId, target.Generation, target.Name, target.Position));
    }
    private static double DistanceSquared(Vec3 a, Vec3 b)
    {
        double x = (double)a.X - b.X, y = (double)a.Y - b.Y, z = (double)a.Z - b.Z;
        return x * x + y * y + z * z;
    }
    private static TaskJournalPracticeNavigationResult Deny(string code) => new(code, null);
}
