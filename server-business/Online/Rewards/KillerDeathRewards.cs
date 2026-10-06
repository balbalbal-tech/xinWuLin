namespace Jianxia2.BusinessHost.Rewards;

// Source-derived, side-effect-free projection of killer_fight.OnDeath lines 28–76.
// This is NOT a death dispatcher, an attribution rule, a loot table, or a native API
// implementation. The host owns the trusted player context and durable death receipt.
// The preceding reads/random calls, lifetime0 and script clearing remain outside this
// suffix; callers must not mistake the random draws here for the whole OnDeath stream.
public static class KillerDeathRewards
{
    public const string SourceCommit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    public const string SourcePath = "script/task/killer/killer_fight.lua";
    public const string SpiritHelperPath = "script/lib/lingshi_head.lua";

    // The source reads GetLevel twice in the multiplication before ModifyExp.
    // This pure model assumes those two reads share PlayerLevel. A live adapter
    // must preserve both calls, including their errors, then read GetLevel again
    // AFTER ModifyExp. Native level-up semantics remain host work.
    public sealed record Context(long QuestState, long QuestNpcIndex, long DeadNpcIndex,
        int PlayerLevel, int PostExperienceLevel, string KillerName, int PreRolledCompanionCount);

    public abstract record Effect;
    public sealed record SetTask(int TaskId, long Value) : Effect;
    public sealed record ModifyExperience(long Amount) : Effect;
    public sealed record PlayerMessage(string Text) : Effect;
    public sealed record TaskTip(string Text) : Effect;
    public sealed record RemoveTimer(int CustomId) : Effect;
    public sealed record Talk(string Text) : Effect;
    // Host must resolve getKillerParMode/getWorldPos and the actual CreateNpc return
    // count/indices. For each returned NPC, set killer_par_fight.lua and lifetime600.
    // An unsupported host cannot treat this effect as successfully applied.
    public sealed record CreateCompanions(int RequestedCount, string Name) : Effect;

    public sealed record Plan(bool MatchesTaskContext, IReadOnlyList<Effect> Effects)
    {
        public bool RequiresCompanionSpawn => Effects.Any(effect => effect is CreateCompanions);
    }

    public static Plan PlanGuardedRewardSuffix(Context context, Func<int, int, int> draw,
        Func<int, long> readExplicitTask)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(draw);
        ArgumentNullException.ThrowIfNull(readExplicitTask);
        if (context.QuestState != 1 || context.QuestNpcIndex != context.DeadNpcIndex)
            return new(false, Array.Empty<Effect>());

        // NEW projection domain: no claim of original level limits/default state.
        // long arithmetic exactly represents this accepted domain's integer results.
        if (context.PlayerLevel is < 1 or > 10000 || context.PostExperienceLevel is < 1 or > 10000 || string.IsNullOrEmpty(context.KillerName)
            || context.KillerName.Length > 256 || context.PreRolledCompanionCount is < 3 or > 5)
            throw new ArgumentException("killer_reward_context_outside_projection_domain");
        int Draw(int minimum, int maximum)
        {
            int value = draw(minimum, maximum);
            if (value < minimum || value > maximum)
                throw new InvalidDataException("killer_reward_random_out_of_range");
            return value;
        }

        long experience = checked((long)context.PlayerLevel * context.PlayerLevel * 12);
        List<Effect> effects = [new SetTask(1100, 2), new ModifyExperience(experience),
            new PlayerMessage($"你获得了{experience}点经验点"),
            new TaskTip("恭喜你完成杀手任务并获得奖励!"), new RemoveTimer(500)];
        if (Draw(1, 100) <= 30)
        {
            // Executable threshold is100, NOT the obsolete "80%" comment.
            // Consume this draw even though all valid values select companions.
            _ = Draw(1, 100);
            effects.Add(new Talk($"<color=green>{context.KillerName}<color>：别以为杀掉我就算完了，我的同伴会为我报仇的！"));
            effects.Add(new CreateCompanions(context.PreRolledCompanionCount,
                context.KillerName + "杀手同伴"));
        }
        else effects.Add(new Talk($"<color=green>{context.KillerName}<color>：算你厉害！"));

        if (Draw(1, 100) <= 10)
        {
            int level = context.PostExperienceLevel switch
            {
                <= 30 => 1,
                <= 40 => Draw(1, 2),
                <= 50 => Draw(1, 3),
                <= 60 => Draw(1, 4),
                <= 80 => Draw(1, 5),
                <= 100 => Draw(2, 5),
                _ => 0
            };
            // Exact helper: SetTask(2321+level-1,GetTask(2321+level-1)+1).
            // For post-experience level>100 the source writes2320 and emits no stone message.
            // Preserve this visible source edge; never turn it into an invented item.
            int taskId = 2320 + level;
            effects.Add(new SetTask(taskId, checked(readExplicitTask(taskId) + 1)));
            if (level != 0)
                effects.Add(new PlayerMessage($"恭喜你获得了1枚{level}级灵石, 灵石已放入聚灵鼎中，请自行查看！"));
        }
        return new(true, effects.AsReadOnly());
    }
}
