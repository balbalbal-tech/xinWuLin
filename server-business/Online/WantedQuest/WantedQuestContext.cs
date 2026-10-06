namespace Jianxia2.BusinessHost.WantedQuest;

// Server-side contexts only. No protocol deserializer should accept these records.
public sealed record WantedQuestActor(uint Id,long Generation,int Level,IReadOnlyDictionary<int,long> Tasks)
{
    public long ExplicitTask(int id)=>Tasks.TryGetValue(id,out long value)?value:
        throw new InvalidDataException("wanted_task_initialization_unverified:"+id);
}

public sealed record WantedTarget(long Identity,long Generation,uint AssignmentOwner,long OwnerGeneration,
    int Map,IReadOnlyList<long> RawSpawnArguments,string ScriptBinding);

public static class WantedQuestContext
{
    public const string TalkScript="\\script\\task\\killer\\killer_talk.lua";
    public const string FightScript="\\script\\task\\killer\\killer_fight.lua";

    // NEW host authorization fence, separate from original source task/target comparisons.
    // A matching task1105 alone does not establish generation, assignment ownership,
    // proximity, switch enablement, spawn validity, or original kill attribution.
    public static void RequireOwnedTarget(WantedQuestActor actor,WantedTarget target,long expectedTargetGeneration)
    {
        ArgumentNullException.ThrowIfNull(actor);ArgumentNullException.ThrowIfNull(target);
        if(actor.Id==0||actor.Generation<=0||target.Identity<=0||target.Generation<=0||
            target.Generation!=expectedTargetGeneration||target.AssignmentOwner!=actor.Id||
            target.OwnerGeneration!=actor.Generation)
            throw new InvalidDataException("wanted_target_context_stale_or_foreign");
        if(target.ScriptBinding!=TalkScript)throw new InvalidDataException("wanted_target_script_not_dialogue");
    }

    // This is the original guard only; it is not an ownership/admission replacement.
    public static bool SourceDialogueGuard(WantedQuestActor actor,long selectedTarget)=>
        selectedTarget==actor.ExplicitTask(1105)&&actor.ExplicitTask(1100)==1;

    public static bool SourceCheckTime(int hour,int minute)
    {
        if(hour is <0 or >23||minute is <0 or >59)throw new ArgumentOutOfRangeException(nameof(hour));
        return hour*60+minute is >=61 and <=1439;
    }
}
