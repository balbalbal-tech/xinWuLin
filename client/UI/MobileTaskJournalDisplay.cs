using Jianxia2.Client.Networking.MobileBootstrap;

namespace Jianxia2.Client.UI;

// NEW read-only display of the existing bounded mobile261 receipt, not a quest producer.
public sealed record MobileTaskJournalDisplay(bool Known, string Name, string Status, string Detail, bool CanRefresh)
{
    public static MobileTaskJournalDisplay Project(MobileStarter261Snapshot snapshot, uint characterId,
        uint mapId, bool currentScope, bool queryAvailable, bool requestRejected = false)
    {
        bool waiting = snapshot.State == MobileStarter261LoadState.Loading || snapshot.PendingOpcode is not null;
        bool refresh = currentScope && characterId != 0 && mapId == 25 && queryAvailable && !waiting;
        MobileTaskJournalDisplay Unknown(string detail) => new(false, "任务记录未知", "尚无当前作用域的已确认记录", detail, refresh);
        if (!currentScope || characterId == 0) return Unknown("当前角色或地图作用域已变更，旧记录不再显示。");
        if (mapId != 25) return Unknown("此地图没有当前261任务记录。现查询仅支持泉州的已协商任务作用域；不会显示旧地图记录。");
        if (!queryAvailable) return Unknown("当前会话未满足261查询资格，或任务NPC作用域尚未就绪。不会据此判断任务未接取。");
        if (waiting) return Unknown("任务请求正在等待服务器确认。确认前不显示旧结果，也不会自动追加或重试请求。");
        if (requestRejected) return Unknown("本次刷新未发出，任务状态未知。请确认连接和当前任务作用域后手动刷新。");
        if (snapshot.State == MobileStarter261LoadState.Error)
            return Unknown("本次任务查询未获确认，当前记录未知。可在原查询资格满足后手动刷新；不会自动接取或交付。");
        if (snapshot.State != MobileStarter261LoadState.Ready ||
            snapshot.Reply is not { Enabled: true, Accepted: true, State: { } state } ||
            state.CharacterId != characterId || state.Generation < 1 || state.Revision < 1 ||
            state.Tasks is not { Count: 1 } || state.Tasks[0].TaskId != 261 ||
            string.IsNullOrWhiteSpace(state.Tasks[0].Name))
            return Unknown("尚未取得当前任务记录。请手动刷新；未知不等同未接取或未完成。");
        var task = state.Tasks[0];
        string status = task.Completed ? "已完成" : task.Accepted ? "已接取，尚未完成" : "未接取";
        string detail = $"服务器确认：接取={(task.Accepted ? "是" : "否")}；完成={(task.Completed ? "是" : "否")}。\n" +
            $"已知目标条件：{(task.ObjectiveMet ? "已满足" : "未满足")}。\n" +
            "当前协议只提供布尔条件，没有数量进度；此处不推测奖励。\n" +
            $"当前角色 {state.CharacterId}，代次 {state.Generation}，记录修订 {state.Revision}。\n" +
            "这是当前作用域最近一次服务器确认，可手动刷新。仅查看261，不会接取、放弃、交付或自动寻路。";
        return new(true, task.Name, status, detail, refresh);
    }
}
