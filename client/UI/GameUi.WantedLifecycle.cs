using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? WantedLifecycleEnterRequested, WantedLifecycleRefreshRequested, WantedLifecycleOpenRequested,
        WantedLifecycleCloseRequested, WantedLifecycleReturnRequested;
    public event Action<BusinessDialogue, BusinessOption>? WantedLifecycleChoiceRequested;
    private Label? _wantedLifecycleState, _wantedLifecycleSelection, _wantedLifecycleInventory, _wantedLifecycleResult, _wantedLifecycleEvents, _wantedLifecycleNotice;
    private Button? _wantedLifecycleOpen, _wantedLifecycleRefresh;
    private readonly Queue<string> _wantedLifecycleEventLines = [];
    private long _wantedLifecycleEventSequence;
    private (uint CharacterId, int Generation, long ProfileGeneration)? _wantedLifecycleEventOwner;
    private long _wantedLifecycleEventRevision;
    public string WantedLifecycleStateText { get; private set; } = "";
    public string WantedLifecycleSelectionText { get; private set; } = "";
    public string WantedLifecycleInventoryText { get; private set; } = "";
    public string WantedLifecycleResultText { get; private set; } = "";
    public string WantedLifecycleEventsText { get; private set; } = "";
    public string WantedLifecycleSpeaker => Page == "wanted-lifecycle" ? "捕头" : "";
    public bool WantedLifecycleBusy => _wantedBusy;

    public void ShowWantedLifecycle(string actorName)
    {
        ResetBusinessUi(); ResetWantedUi(); ResetWantedLifecycleUi(); Page = "wanted-lifecycle"; _wantedActorName = actorName;
        if (WantedEnvelopeProbeOnly) return;
        Ui.Clear(_page); _sourceLogin = null; _self = null; _snapshot = null;
        var left = Ui.Column(Ui.Panel(_page, new(20, 20), new(460, 860)), 8);
        left.AddChild(Ui.Label("捕头 · 通缉任务", 25, Ui.Gold));
        left.AddChild(Ui.Wrap("与捕头交谈，按原脚本选项接取或取消任务。", 18));
        left.AddChild(Ui.Wrap("目标由服务器在实际到达地图后创建；返回业务场景可查看当前通缉目标与战斗状态。", 17, Ui.Gold));
        left.AddChild(Ui.Wrap("任务计时由服务器推进。当前使用新增的1800秒墙钟策略；原生GS计时单位未知。", 17, Ui.Muted));
        _wantedLifecycleOpen = Ui.Button("与捕头交谈", () => WantedLifecycleOpenRequested?.Invoke());
        _wantedLifecycleOpen.Name = "WantedLifecycleOpen"; left.AddChild(_wantedLifecycleOpen);
        _wantedLifecycleRefresh = Ui.Button("刷新任务与实有物品", () => WantedLifecycleRefreshRequested?.Invoke());
        _wantedLifecycleRefresh.Name = "WantedLifecycleRefresh"; left.AddChild(_wantedLifecycleRefresh);
        var warrant = Ui.Button("查看并使用实有通缉令", () => WantedWarrantEnterRequested?.Invoke()); warrant.Name = "WantedLifecycleWarrant"; left.AddChild(warrant);
        left.AddChild(Ui.Button("返回原业务场景", () => WantedLifecycleReturnRequested?.Invoke()));
        left.AddChild(Ui.Button("退出登录", () => Logout?.Invoke()));
        _wantedLifecycleNotice = Ui.Wrap("正在读取服务器档案；未知值不会按零处理", 17, Ui.Muted); left.AddChild(_wantedLifecycleNotice);
        _status = Ui.Wrap("", 17, Ui.Gold); left.AddChild(_status);
        var right = Ui.Column(Ui.Panel(_page, new(500, 20), new(916, 860)), 8);
        var scroll = new ScrollContainer { SizeFlagsVertical = SizeFlags.ExpandFill, HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        right.AddChild(scroll); var content = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill }; scroll.AddChild(content);
        var rules = Ui.Wrap("接取规则：角色至少70级；时段01:01–23:59。每日20次按完成计数，接取冷却由服务器按1秒计算。\n" +
            "时段与日界使用服务器档案的固定时差，不按本机时区。当前新增1800秒墙钟计时，离线继续；实际资格与截止以服务器回复为准。\n" +
            "关闭对话不等于取消任务；取消须选择捕头的取消选项并确认。", 17, Ui.Muted);
        rules.Name = "WantedLifecycleRules"; content.AddChild(rules);
        _wantedLifecycleState = Ui.Wrap("角色任务：等待服务器确认", 19); content.AddChild(_wantedLifecycleState);
        _wantedLifecycleSelection = Ui.Wrap("目标选择与计时：等待服务器确认", 18); content.AddChild(_wantedLifecycleSelection);
        _wantedLifecycleInventory = Ui.Wrap("实有物品：等待服务器确认", 18); content.AddChild(_wantedLifecycleInventory);
        _wantedLifecycleResult = Ui.Wrap("尚未执行捕头业务", 18, Ui.Gold); content.AddChild(_wantedLifecycleResult);
        content.AddChild(Ui.Label("服务器实际调用事件", 20, Ui.Jade));
        _wantedLifecycleEvents = Ui.Wrap("暂无事件", 17, Ui.Muted); content.AddChild(_wantedLifecycleEvents);
        SetWantedLifecycleControls(false, true);
    }
    public void SetWantedLifecycleControls(bool canOpen, bool busy)
    {
        _wantedBusy = busy;
        if (Page != "wanted-lifecycle") return;
        if (_wantedLifecycleOpen is not null && GodotObject.IsInstanceValid(_wantedLifecycleOpen)) _wantedLifecycleOpen.Disabled = busy || !canOpen;
        if (_wantedLifecycleRefresh is not null && GodotObject.IsInstanceValid(_wantedLifecycleRefresh)) _wantedLifecycleRefresh.Disabled = busy;
        SetWantedControls(false, busy);
    }
    private static string WantedLifecycleStageText(string? stage)
    {
        string? description = stage switch
        {
            "idle" => "空闲",
            "ready" => "已记录就绪状态，后续操作待确认",
            "accepting" => "接取流程处理中",
            "waiting-arrival" => "等待到达目标地图",
            "spawn-unsupported" => "暂不支持创建目标",
            "cancelled" => "服务器记录为已取消",
            "expired" => "服务器记录为已超时",
            "completed" => "服务器记录为已完成",
            "interrupted" => "调用未完整完成",
            "world-active" => "已记录目标创建",
            _ => null
        };
        return string.IsNullOrEmpty(stage) ? "服务器未提供阶段" :
            (description ?? "未知阶段") + "（" + stage + "）";
    }
    private static string WantedLifecycleAvailabilityText(WantedLifecycleStateView state)
    {
        if (state.CanOpen) return state.AvailabilityCode == "" ?
            "会话状态：服务器当前允许发起交谈请求；打开、接取或提交仍以实际回复为准" :
            "会话状态：服务器可用性信息不一致，当前交谈状态待确认（" + (state.AvailabilityCode ?? "未提供可用性码") + "）";
        string reason = state.AvailabilityCode switch
        {
            "wanted_lifecycle_save_failed" => "服务器尚未确认保存",
            "player_growth_in_progress" => "角色成长处理中",
            "wanted_recovery_in_progress" => "通缉任务恢复处理中",
            "wanted_lifecycle_context_stale" => "角色或档案已变化",
            "wanted_lifecycle_officer_unauthorized" => "服务器未授予捕头交谈权限",
            "wanted_lifecycle_interrupted_call" => "上次任务调用中断，待恢复处理",
            "wanted_lifecycle_revision_budget" => "版本已达到处理上限",
            null or "" => "服务器未提供原因",
            _ => "服务器暂不允许交谈"
        };
        return "会话状态：暂不能打开会话 · " + reason +
            (string.IsNullOrEmpty(state.AvailabilityCode) ? "" : "（" + state.AvailabilityCode + "）");
    }
    private static string WantedLifecycleTriggerText(WantedLifecycleTriggerView? trigger, string name)
    {
        if (trigger is null) return name + "：服务器确认未注册";
        return $"{name}：{trigger.State} · 服务器句柄 {trigger.Handle} · {trigger.Callback}" +
            (trigger.StartedAtUtc is { } started ? $"\n开始 {started.UtcDateTime:yyyy-MM-dd HH:mm:ss 'UTC'}" : "") +
            (trigger.DeadlineUtc is { } deadline ? $" · 截止 {deadline.UtcDateTime:yyyy-MM-dd HH:mm:ss 'UTC'}（服务器时间）" : "");
    }
    public void ShowWantedLifecycleReply(WantedLifecycleReply reply)
    {
        if (Page != "wanted-lifecycle") return;
        var state = reply.State;
        if (state is null)
        {
            WantedLifecycleStateText = "捕头任务档案未知；现金、声望与任务均未知";
            WantedLifecycleSelectionText = "目标选择、定时器与区域监听未知";
            WantedLifecycleInventoryText = "实有物品、空格与负重未知";
            WantedLifecycleResultText = "档案未知 · " + reply.Code + "\n未确认源脚本执行或任务状态";
        }
        else
        {
            WantedLifecycleStateText = $"{_wantedActorName} · 现金 {state.Cash} · 声望 {state.Reputation}\n" +
                $"任务状态：{WantedLifecycleStageText(state.Stage)} · 档案代次 {state.ProfileGeneration} · 版本 {state.Revision}\n" +
                string.Join(" · ", state.Tasks.OrderBy(task => task.Key).Select(task => $"任务{task.Key}={task.Value}")) +
                $"\n{WantedLifecycleAvailabilityText(state)}\n档案依据：{state.Provenance}\n未完成调用：{(state.PendingEntry.Length == 0 ? "无" : state.PendingEntry)}";
            WantedLifecycleSelectionText = state.Selection is { } selected ?
                $"源脚本选中：{selected.TargetName}\n目标模板名：{selected.TemplateName}\nGS地图 {selected.Map} · 原始世界坐标 ({selected.RawWorldX}, {selected.RawWorldY})\n" +
                (state.Stage == "world-active" ? "服务器已完成本次目标创建；实体当前存续、HP与战斗状态请从当前通缉目标读取\n" : state.Stage is "waiting-arrival" or "spawn-unsupported" or "accepting" ? "目标待创建；尚无NPC实体或可战斗目标\n" : "以上为本次已记录的目标选择；不代表存在NPC实体\n") :
                "服务器尚无已记录的目标选择\n";
            WantedLifecycleSelectionText += WantedLifecycleTriggerText(state.Timer500, "定时器500") + "\n" + WantedLifecycleTriggerText(state.Region600, "区域监听600");
            WantedLifecycleInventoryText = $"实有物品 · 空格 {state.FreeCells} · 负重 {state.CurrentWeight}/{state.MaxWeight}\n" +
                (state.InventoryItems.Count == 0 ? "服务器当前实有物品为空" : string.Join("\n", state.InventoryItems.Select(item =>
                    $"{item.Name} × {item.Quantity} · ({item.Genre},{item.Detail},{item.Particular}) · 原始标志 {item.RawStatus}")));
            string saved = $"保存：{(reply.Saved ? "服务器已确认" : "尚未确认，请刷新实际状态")}";
            if (reply.RequestOpcode == WantedLifecycleOp.StateRequest)
                WantedLifecycleResultText = $"服务器状态刷新 · {reply.Code}\n" +
                    $"档案中的脚本完成记录：{(reply.ScriptSucceeded ? "已确认" : "尚未确认")}；刷新不重新执行脚本。\n" + saved;
            else if (reply.RequestOpcode == WantedLifecycleOp.Close)
                WantedLifecycleResultText = $"关闭捕头会话回复：{(reply.ScriptSucceeded ? "已确认" : "尚未确认")} · {reply.Code}\n" +
                    "关闭会话不等于取消任务。\n" + saved;
            else
            {
                string operation = reply.RequestOpcode == WantedLifecycleOp.Changed ? "服务器自动更新" :
                    reply.RequestOpcode is WantedLifecycleOp.Open or WantedLifecycleOp.Choose ? "捕头源脚本" : "服务器状态/会话";
                WantedLifecycleResultText = $"{operation}：{(reply.ScriptSucceeded ? "已确认" : "未完成")} · {reply.Code}\n" +
                    (reply.ScriptSucceeded ? "" : "服务器未确认本次操作完成；已有记录不代表任务已全部完成。\n") + saved;
            }
        }
        var eventOwner = (reply.CharacterId, reply.Generation, reply.ProfileGeneration);
        if (_wantedLifecycleEventOwner != eventOwner)
        {
            ResetWantedLifecycleEvents(); _wantedLifecycleEventOwner = eventOwner;
        }
        // Server sequences restart at one for each profile revision, not each page.
        if (reply.Revision >= _wantedLifecycleEventRevision)
        {
            if (reply.Revision > _wantedLifecycleEventRevision)
            {
                _wantedLifecycleEventRevision = reply.Revision; _wantedLifecycleEventSequence = 0;
            }
            foreach (var entry in reply.Events.OrderBy(entry => entry.Sequence))
            {
                if (entry.Sequence <= _wantedLifecycleEventSequence) continue;
                _wantedLifecycleEventSequence = entry.Sequence;
                _wantedLifecycleEventLines.Enqueue($"版本 {reply.Revision} · #{entry.Sequence} {entry.Kind}：{SourcePrefabView.PlainSourceText(GsText(entry.Text))} · 任务{entry.TaskId} · 值 {entry.Value}");
                while (_wantedLifecycleEventLines.Count > 128) _wantedLifecycleEventLines.Dequeue();
            }
        }
        WantedLifecycleEventsText = _wantedLifecycleEventLines.Count == 0 ? "暂无事件" : string.Join("\n", _wantedLifecycleEventLines);
        if (WantedEnvelopeProbeOnly) return;
        _wantedLifecycleNotice!.Text = reply.Notice; _wantedLifecycleState!.Text = WantedLifecycleStateText;
        _wantedLifecycleSelection!.Text = WantedLifecycleSelectionText; _wantedLifecycleInventory!.Text = WantedLifecycleInventoryText;
        _wantedLifecycleResult!.Text = WantedLifecycleResultText; _wantedLifecycleEvents!.Text = WantedLifecycleEventsText;
        // Only server source text/options enter the original NPC dialogue prefab.
        ShowWantedDialogue(reply.Dialogue, "捕头");
    }
    public void ResetWantedLifecycleEvents()
    {
        _wantedLifecycleEventLines.Clear(); _wantedLifecycleEventSequence = 0; WantedLifecycleEventsText = "";
        _wantedLifecycleEventOwner = null; _wantedLifecycleEventRevision = 0;
    }
    public void ResetWantedLifecycleUi()
    {
        CloseWantedLocally(); ResetWantedLifecycleEvents(); _wantedBusy = false;
        WantedLifecycleStateText = WantedLifecycleSelectionText = WantedLifecycleInventoryText = WantedLifecycleResultText = "";
        _wantedLifecycleState = _wantedLifecycleSelection = _wantedLifecycleInventory = _wantedLifecycleResult = _wantedLifecycleEvents = _wantedLifecycleNotice = null;
        _wantedLifecycleOpen = _wantedLifecycleRefresh = null;
    }
}
