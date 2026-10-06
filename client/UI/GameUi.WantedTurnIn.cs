using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? WantedTurnInEnterRequested, WantedTurnInRefreshRequested, WantedTurnInFinishRequested,
        WantedTurnInCloseRequested, WantedTurnInReturnRequested;
    private Label? _wantedTurnInState, _wantedTurnInInventory, _wantedTurnInResult, _wantedTurnInEvents, _wantedTurnInNotice;
    private Button? _wantedTurnInFinish, _wantedTurnInRefresh;
    private bool _wantedTurnInCanFinish;
    private long _wantedTurnInEventSequence;
    private readonly Queue<string> _wantedTurnInEventLines = [];
    // Formatting is inspectable in the explicit presentation-suppressed QA mode;
    // these strings do not imply nodes, fonts or original artwork were rendered.
    public string WantedTurnInStateText { get; private set; } = "";
    public string WantedTurnInInventoryText { get; private set; } = "";
    public string WantedTurnInResultText { get; private set; } = "";
    public string WantedTurnInEventsText { get; private set; } = "";
    public bool WantedTurnInBusy => _wantedBusy;

    public void ShowWantedTurnIn(string actorName)
    {
        ResetWantedUi(); ResetWantedTurnInUi(); Page = "wanted-turnin"; _wantedActorName = actorName;
        if (WantedEnvelopeProbeOnly) return;
        Ui.Clear(_page); _sourceLogin = null; _self = null; _snapshot = null;
        var left = Ui.Column(Ui.Panel(_page, new(20, 20), new(460, 860)), 8);
        left.AddChild(Ui.Label("捕头 · 通缉交付", 25, Ui.Gold));
        left.AddChild(Ui.Wrap("新增逻辑业务入口；复用原NPC对话界面，交谈者明确为捕头。", 18));
        left.AddChild(Ui.Wrap("此入口不表示已生成地图捕头或验证交谈距离。实有物品与奖励由服务器确认；正式战斗、击杀和掉落尚未接通。", 17, Ui.Muted));
        _wantedTurnInFinish = Ui.Button("向捕头交付", ShowWantedTurnInOfficer); _wantedTurnInFinish.Name = "WantedTurnInFinish"; left.AddChild(_wantedTurnInFinish);
        _wantedTurnInRefresh = Ui.Button("刷新实有物品与任务", () => WantedTurnInRefreshRequested?.Invoke()); _wantedTurnInRefresh.Name = "WantedTurnInRefresh"; left.AddChild(_wantedTurnInRefresh);
        left.AddChild(Ui.Button("返回通缉目标", () => WantedTurnInReturnRequested?.Invoke()));
        left.AddChild(Ui.Button("返回原业务场景", () => WantedReturnRequested?.Invoke()));
        left.AddChild(Ui.Button("退出登录", () => Logout?.Invoke()));
        _wantedTurnInNotice = Ui.Wrap("正在读取服务器交付档案；未知值不会按零处理", 17, Ui.Muted); left.AddChild(_wantedTurnInNotice);
        _status = Ui.Wrap("", 17, Ui.Gold); left.AddChild(_status);
        var right = Ui.Column(Ui.Panel(_page, new(500, 20), new(916, 860)), 8);
        var scroll = new ScrollContainer { SizeFlagsVertical = SizeFlags.ExpandFill, HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        right.AddChild(scroll); var content = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill }; scroll.AddChild(content);
        _wantedTurnInState = Ui.Wrap("现金、声望与任务：等待服务器确认", 19); _wantedTurnInState.Name = "WantedTurnInState"; content.AddChild(_wantedTurnInState);
        _wantedTurnInInventory = Ui.Wrap("实有物品：等待服务器确认", 18); _wantedTurnInInventory.Name = "WantedTurnInInventory"; content.AddChild(_wantedTurnInInventory);
        _wantedTurnInResult = Ui.Wrap("尚未交付", 18, Ui.Gold); _wantedTurnInResult.Name = "WantedTurnInResult"; content.AddChild(_wantedTurnInResult);
        content.AddChild(Ui.Label("服务器实际调用事件", 20, Ui.Jade));
        _wantedTurnInEvents = Ui.Wrap("暂无事件", 17, Ui.Muted); _wantedTurnInEvents.Name = "WantedTurnInEvents"; content.AddChild(_wantedTurnInEvents);
        SetWantedTurnInControls(false, true);
    }
    public void SetWantedTurnInControls(bool canFinish, bool busy)
    {
        _wantedTurnInCanFinish = canFinish; _wantedBusy = busy;
        if (Page != "wanted-turnin") return;
        if (_wantedTurnInFinish is not null && GodotObject.IsInstanceValid(_wantedTurnInFinish)) _wantedTurnInFinish.Disabled = busy || !canFinish;
        if (_wantedTurnInRefresh is not null && GodotObject.IsInstanceValid(_wantedTurnInRefresh)) _wantedTurnInRefresh.Disabled = busy;
        SetWantedControls(false, busy);
    }
    private void ShowWantedTurnInOfficer()
    {
        if (Page != "wanted-turnin" || _wantedBusy || !_wantedTurnInCanFinish || WantedEnvelopeProbeOnly) return;
        // This is a NEW local confirmation surface, not a fabricated source menu
        // or server option token. Only the finish request's three revisions/IDs
        // are sent; no client-side reward or item amount is ever supplied.
        ShowWantedDialogue(new("new-logical-officer-presentation", 1,
            "NpcName：PlayerName，请确认向捕头交付。服务器将按当前实有物品与任务执行交付规则，实际结果请看右侧状态。",
            [new("local-finish-presentation-only", "向捕头交付", true, null)]), "捕头");
    }
    public void ShowWantedTurnInReply(WantedTurnInReply reply)
    {
        if (Page != "wanted-turnin") return;
        var state = reply.State;
        if (state is null)
        {
            WantedTurnInStateText = "未取得可信交付档案；现金、声望和任务未知";
            WantedTurnInInventoryText = "实有物品、空格与负重未知";
        }
        else
        {
            WantedTurnInStateText = $"{_wantedActorName} · 现金 {state.Cash} · 声望 {state.Reputation}\n" +
                string.Join(" · ", state.Tasks.OrderBy(task => task.Key).Select(task => $"任务{task.Key}={task.Value}")) +
                $"\n任务版本 {state.AssignmentRevision} · 交付档案版本 {state.Revision}\n导入依据：{state.Provenance}\n" +
                $"可交付：{(state.CanFinish ? "是" : "否")} · {state.AvailabilityCode}\n未完成调用：{(state.PendingEntry.Length == 0 ? "无" : state.PendingEntry)}";
            WantedTurnInInventoryText = $"实有物品（服务器当前值） · 空格 {state.FreeCells} · 负重 {state.CurrentWeight}/{state.MaxWeight}\n" +
                (state.InventoryItems.Count == 0 ? "当前实有物品为空" : string.Join("\n", state.InventoryItems.Select(item =>
                    $"{item.Name} × {item.Quantity} · 标识 {item.Key} · ({item.Genre},{item.Detail},{item.Particular}) · 原始标志 {item.RawStatus} · 单重 {item.UnitWeight}")));
        }
        string operation = reply.RequestOpcode == WantedTurnInOp.Finish ? "交付脚本" : "服务器状态读取";
        WantedTurnInResultText = state is null ? $"交付档案未知 · {reply.Code}\n未确认交付执行、现金或奖励。\n保存：" +
            (reply.Saved ? "仅服务器存档已确认；不代表交付档案已知" : "尚未确认，请刷新确认") :
            $"{operation}：{(reply.ScriptSucceeded ? "已执行" : "未完成")} · {reply.Code}\n" +
            (reply.ScriptSucceeded ? "" : "显示服务器实际执行前缀；已发生的变更未回滚，不能视为全部奖励完成。\n") +
            $"保存：{(reply.Saved ? "服务器已确认" : "尚未确认，请刷新确认")}";
        foreach (var entry in reply.Events.OrderBy(entry => entry.Sequence))
        {
            if (entry.Sequence <= _wantedTurnInEventSequence) continue;
            _wantedTurnInEventSequence = entry.Sequence;
            string detail = SourcePrefabView.PlainSourceText(GsText(entry.Text));
            _wantedTurnInEventLines.Enqueue($"#{entry.Sequence} {entry.Kind}{(entry.TaskId != 0 || entry.Kind == "SetTask" ? " · 任务" + entry.TaskId : "")}：{detail} · 值 {entry.Value}");
            while (_wantedTurnInEventLines.Count > 128) _wantedTurnInEventLines.Dequeue();
        }
        WantedTurnInEventsText = _wantedTurnInEventLines.Count == 0 ? "暂无事件" : string.Join("\n", _wantedTurnInEventLines);
        if (WantedEnvelopeProbeOnly) return;
        _wantedTurnInNotice!.Text = reply.Notice; _wantedTurnInState!.Text = WantedTurnInStateText;
        _wantedTurnInInventory!.Text = WantedTurnInInventoryText; _wantedTurnInResult!.Text = WantedTurnInResultText;
        _wantedTurnInEvents!.Text = WantedTurnInEventsText;
        // Saved=false is an unconfirmed persistence state, not proof of failure.
        SetStatus(state is null ? "未取得交付档案，请刷新服务器状态" :
            reply.ScriptSucceeded ? (reply.Saved ? "已收到服务器结果，保存已确认" : "已收到服务器结果，保存尚未确认") : "交付未完成：" + reply.Code, !reply.ScriptSucceeded);
        if (reply.RequestOpcode == WantedTurnInOp.Finish)
        {
            var says = reply.Events.Where(entry => entry.Kind == "Say").Select(entry => entry.Text).ToArray();
            string receipt = WantedTurnInResultText + (says.Length > 0 ? "\n" + string.Join("\n", says) : "");
            ShowWantedDialogue(new("new-logical-officer-receipt", 1, receipt, []), "捕头");
        }
    }
    public void ResetWantedTurnInEvents()
    {
        _wantedTurnInEventLines.Clear(); _wantedTurnInEventSequence = 0; WantedTurnInEventsText = "";
        if (_wantedTurnInEvents is not null && GodotObject.IsInstanceValid(_wantedTurnInEvents)) _wantedTurnInEvents.Text = "暂无事件";
    }
    public void ResetWantedTurnInUi()
    {
        CloseWantedLocally(); ResetWantedTurnInEvents(); _wantedTurnInCanFinish = false;
        WantedTurnInStateText = WantedTurnInInventoryText = WantedTurnInResultText = "";
        _wantedTurnInState = _wantedTurnInInventory = _wantedTurnInResult = _wantedTurnInEvents = _wantedTurnInNotice = null;
        _wantedTurnInFinish = _wantedTurnInRefresh = null;
    }
}
