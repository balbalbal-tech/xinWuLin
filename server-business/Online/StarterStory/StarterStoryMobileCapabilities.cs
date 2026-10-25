namespace Jianxia2.BusinessHost.StarterStory;

// NEW transport/persistence compatibility, NOT original-GS task restrictions.
// The complete GS tables/Lua remain authoritative. Only the already verified
// source definitions can reach this adapter, and the stored Mobile growth domain
// remains unchanged. A compatible source action is not permission to add tasks.
internal static class StarterStoryMobileLegacyProfile
{
    // Versioned legacy wire/save boundary, deliberately not inferred from action
    // shape. Changing this requires matching cold-store and client migration.
    internal const int TaskId = 261, FinishExperience = 10;
    internal static bool CanRepresent(int taskId) => taskId == TaskId;
}

internal sealed record StarterStoryMobileCapability(int TaskId, string NpcKey, int FinishExperience)
{
    internal static string Compile(StarterStoryDefinition definition, out StarterStoryMobileCapability? capability)
    {
        capability = null;
        if (definition.SourceRuleIdentity != StarterStoryCatalog.SourceSha256) return "mobile_starter_source_identity";
        if (!StarterStoryMobileLegacyProfile.CanRepresent(definition.Id)) return "mobile_starter_legacy_task_domain";
        if (definition.FromKey != "yesou" || definition.ToKey != "yesou") return "mobile_starter_npc_capability";
        if (definition.Conditions is not { } conditions) return "mobile_starter_condition_missing";
        // The legacy wire/save profile has no expression-tree contract.
        if (conditions.AcceptExpression is not null || conditions.FinishExpression is not null) return "mobile_starter_condition_capability";
        if (conditions.Accept.Any(c => c.Kind is not (StarterStoryConditionKind.MinimumLevel or
                StarterStoryConditionKind.TaskVariableEquals or StarterStoryConditionKind.NoPlayerRoute)) || conditions.Finish.Count != 0)
            return "mobile_starter_condition_capability";
        if (definition.Actions is not { } actions) return "mobile_starter_action_missing";
        if (actions.Accept.Count != 1 || actions.Accept[0] is not { Kind: StarterStoryActionKind.AddTaskVariable, Key: 3359, Amount: 1 })
            return "mobile_starter_accept_action_capability";
        if (actions.Finish.Any(a => a.Kind is not (StarterStoryActionKind.Experience or StarterStoryActionKind.Statistic)))
            return "mobile_starter_finish_action_capability";
        var experience = actions.Finish.Where(a => a.Kind == StarterStoryActionKind.Experience).ToArray();
        var statistic = actions.Finish.Where(a => a.Kind == StarterStoryActionKind.Statistic).ToArray();
        if (experience.Length != 1 || statistic.Length != 1 || statistic[0].Text != "MainTask_New1B" || statistic[0].Amount != 1)
            return "mobile_starter_finish_action_capability";
        // Existing Mobile profile owns only the original earned-ten receipt.
        // Other amounts remain valid source actions for the ordinary service.
        if (experience[0].Amount != StarterStoryMobileLegacyProfile.FinishExperience) return "mobile_starter_reward_capability";
        capability = new(definition.Id, definition.FromKey, experience[0].Amount);
        return "";
    }
}

internal sealed partial class StarterStoryService
{
    internal string MobileTaskCapability(int taskId, out StarterStoryMobileCapability? capability)
    {
        capability = null;
        return catalog.Definitions.TryGetValue(taskId, out var definition)
            ? StarterStoryMobileCapability.Compile(definition, out capability) : "starter_task_unsupported";
    }
    internal IEnumerable<StarterStoryTaskView> ProjectMobileTasks(IEnumerable<StarterStoryTaskView> tasks)
    {
        foreach(var task in tasks)
        {
            if(!catalog.Definitions.TryGetValue(task.TaskId,out var definition) ||
                definition.SourceRuleIdentity!=StarterStoryCatalog.SourceSha256 || !StarterStoryMobileLegacyProfile.CanRepresent(task.TaskId)) continue;
            string code=MobileTaskCapability(task.TaskId,out _);
            // Keep the bounded contact's disabled task visible with its reason.
            // Removing it would produce an invalid empty legacy-client state.
            yield return code==""?task:task with{CanAccept=false,CanFinish=false,AcceptCode=code,FinishCode=code};
        }
    }
}
