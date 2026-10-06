using Jianxia2.BusinessHost.Rewards;
using static Jianxia2.BusinessHost.Rewards.KillerDeathRewards;

internal static class ScriptedRewardChecks
{
    public static int Run()
    {
        int assertions = 0;
        void Check(bool value, string label)
        {
            assertions++;
            if (!value) throw new Exception("scripted_reward_assertion_failed:" + label);
        }
        void Throws<T>(Action action, string label) where T : Exception
        {
            assertions++;
            try { action(); } catch (T) { return; }
            throw new Exception("scripted_reward_missing_exception:" + label);
        }
        Context context = new(1, 71, 71, 70, 70, "杀手测试", 3);
        Plan RunPlan(Context c, int[] values, List<(int Min, int Max)> ranges,
            Func<int, long>? tasks = null)
        {
            var queue = new Queue<int>(values);
            Plan plan = PlanGuardedRewardSuffix(c, (min, max) =>
            {
                ranges.Add((min, max));
                return queue.Dequeue();
            }, tasks ?? (_ => 9));
            Check(queue.Count == 0, "exact expected suffix draw consumption");
            return plan;
        }
        foreach (var c in new[] { context with { QuestState = 0 },
            context with { QuestState = 2 }, context with { DeadNpcIndex = 72 } })
        {
            var p = PlanGuardedRewardSuffix(c, (_, _) => throw new Exception("unexpected draw"),
                _ => throw new Exception("unexpected task read"));
            Check(!p.MatchesTaskContext && p.Effects.Count == 0, "wrong state/index cannot award");
        }
        var noStone = RunPlan(context, [31, 11], []);
        Check(noStone.MatchesTaskContext && !noStone.RequiresCompanionSpawn, "31 excludes special event");
        Check(noStone.Effects.Count == 6, "no stone has exact ordered effect count");
        Check(noStone.Effects[0] == new SetTask(1100, 2), "quest state before experience");
        Check(noStone.Effects[1] == new ModifyExperience(58800), "level70 squared times12");
        Check(noStone.Effects[2] == new PlayerMessage("你获得了58800点经验点"), "source experience message");
        Check(noStone.Effects[3] == new TaskTip("恭喜你完成杀手任务并获得奖励!"), "source task tip");
        Check(noStone.Effects[4] == new RemoveTimer(500), "timer removal before branches");
        Check(noStone.Effects[5] is Talk, "no-special source talk");

        // Every legal inner draw selects companions, including100. No item effect
        // exists in this suffix model because the source's token branch is unreachable.
        for (int draw = 1; draw <= 100; draw++)
        {
            List<(int, int)> ranges = [];
            var p = RunPlan(context, [30, draw, 11], ranges);
            Check(p.RequiresCompanionSpawn, "special30 and legal inner draw require real host spawn");
            Check(p.Effects[6] == new CreateCompanions(3, "杀手测试杀手同伴"), "companion count/name preserved");
            Check(ranges.SequenceEqual(new[] { (1, 100), (1, 100), (1, 100) }), "source suffix draw order");
        }

        // Both ends of every level bucket; explicit source task read, never default0.
        foreach (var v in new[] { (1,1,1), (30,1,1), (31,1,2), (40,1,2),
            (41,1,3), (50,1,3), (51,1,4), (60,1,4), (61,1,5), (80,1,5),
            (81,2,5), (100,2,5), (101,0,0), (10000,0,0) })
        {
            foreach (int selected in new[] { v.Item2, v.Item3 }.Distinct())
            {
                List<(int, int)> ranges = [];
                int[] values = v.Item1 <= 30 || v.Item1 > 100 ? [100, 10] : [100, 10, selected];
                int readTask = -1;
                var p = RunPlan(context with { PlayerLevel = v.Item1, PostExperienceLevel = v.Item1 }, values, ranges, task => { readTask = task; return 9; });
                Check(readTask == 2320 + selected, "stone helper task mapping");
                Check(p.Effects[6] == new SetTask(readTask, 10), "stone helper is task increment not item");
                Check(p.Effects.Count == (selected == 0 ? 7 : 8), "level0 source suppresses stone message");
                if (selected != 0)
                    Check(p.Effects[7] == new PlayerMessage($"恭喜你获得了1枚{selected}级灵石, 灵石已放入聚灵鼎中，请自行查看！"), "source stone message");
                if (values.Length == 3) Check(ranges[^1] == (v.Item2, v.Item3), "source stone random bounds");
            }
        }
        var leveled = RunPlan(context with { PlayerLevel = 30, PostExperienceLevel = 31 }, [31,10,2], []);
        Check(leveled.Effects[1] == new ModifyExperience(10800), "experience uses pre-award level");
        Check(leveled.Effects[6] == new SetTask(2322, 10), "stone bucket re-reads post-experience level");
        foreach (int invalid in new[] { 0, 101 })
            Throws<InvalidDataException>(() => PlanGuardedRewardSuffix(context, (_, _) => invalid, _ => 0), "reject invalid random");
        Throws<KeyNotFoundException>(() => RunPlan(context, [31,10,1], [], _ => throw new KeyNotFoundException()), "missing task state is not defaulted");
        Throws<OverflowException>(() => RunPlan(context, [31,10,1], [], _ => long.MaxValue), "task counter overflow is explicit");
        Throws<ArgumentException>(() => PlanGuardedRewardSuffix(context with { PlayerLevel = 0 }, (_, _) => 100, _ => 0), "projection domain lower bound");
        Throws<ArgumentException>(() => PlanGuardedRewardSuffix(context with { PreRolledCompanionCount = 6 }, (_, _) => 100, _ => 0), "source companion count bounds");
        return assertions;
    }
}
