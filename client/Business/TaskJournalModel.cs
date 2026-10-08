using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// NEW read-only projection of authenticated GS-backed story state. No local
// availability/reward inference, no task mutation, and no worlddb authority.
public static class TaskJournalModel
{
    public static IReadOnlyList<StarterStoryTaskState> Ordered(StarterStoryState state) =>
        state.Tasks.OrderBy(t => t.Completed ? 2 : t.Accepted ? 0 : 1).ThenBy(t => t.TaskId).ToArray();
    public static string Status(StarterStoryTaskState task) => task.Completed ? "已完成" :
        task.Accepted ? task.ObjectiveMet ? "目标已达成 · 待交付" : "进行中" : "未接取";
    public static string ContactKey(StarterStoryTaskState task) => task.Completed ? "" : task.Accepted ? task.ToNpcKey : task.FromNpcKey;
    public static AdventureVisibleNpc? Contact(StarterStoryTaskState task, IReadOnlyList<AdventureVisibleNpc> npcs) =>
        npcs.SingleOrDefault(n => n.Key == ContactKey(task) && n.InteractionImplemented && n.Position.IsFinite);
    public static int Select(StarterStoryState state, int previous) =>
        state.Tasks.Any(t => t.TaskId == previous) ? previous : Ordered(state).FirstOrDefault()?.TaskId ?? 0;
    public static string Detail(StarterStoryTaskState task, IReadOnlyList<AdventureVisibleNpc> npcs)
    {
        string status = Status(task);
        if (task.Completed) return status + "\n完成记录来自服务器；奖励不会再次发放。";
        var contact = Contact(task, npcs);
        return status + "\n" + (task.Accepted ? "交付人物：" : "接取人物：") + (contact?.Name ?? "当前场景未提供") +
            (contact is null ? "" : "\n点击此处前往人物身旁；到达后按 E 交谈。") +
            (task.Accepted && !task.ObjectiveMet ? "\n前往交付人物不会自动完成任务目标。" : "");
    }
}
