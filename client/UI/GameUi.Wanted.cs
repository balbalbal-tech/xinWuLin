using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    internal bool WantedEnvelopeProbeOnly { get; init; }
    internal IReadOnlyList<CharacterSummary> WantedProbeCharacters => WantedEnvelopeProbeOnly ? _sourceActiveCharacters : [];
    public event Action? WantedEnterRequested, WantedRefreshRequested, WantedOpenRequested, WantedCloseRequested, WantedReturnRequested;
    public event Action<BusinessDialogue, BusinessOption>? WantedChoiceRequested;
    private Label? _wantedStateText, _wantedTargetText, _wantedNotice, _wantedResult, _wantedEvents;
    private Button? _wantedOpen, _wantedRefresh;
    private readonly List<Button> _wantedChoices = [];
    private readonly Queue<string> _wantedEventLines = [];
    private long _wantedEventSequence;
    private bool _wantedBusy, _wantedRendering;
    private string _wantedActorName = "";
    private BusinessDialogue? _wantedDialogue;
    public BusinessDialogue? WantedDialogue => _wantedDialogue;
    public string WantedTaskText => _wantedStateText?.Text ?? "";
    public string WantedTargetText => _wantedTargetText?.Text ?? "";
    public string WantedResultText => _wantedResult?.Text ?? "";
    public string WantedEventsText => _wantedEvents?.Text ?? "";
    public string WantedSpeaker { get; private set; } = "";
    public bool WantedBusy => _wantedBusy;

    public void ShowWanted(string actorName)
    {
        if (WantedEnvelopeProbeOnly) { ResetWantedUi(); Page = "wanted"; _wantedActorName = actorName; return; }
        ResetBusinessUi(); ResetWantedUi(); Page = "wanted"; Ui.Clear(_page); _sourceLogin = null; _self = null; _snapshot = null;
        _wantedActorName = actorName;
        var left = Ui.Column(Ui.Panel(_page, new(20, 20), new(460, 860)), 8);
        left.AddChild(Ui.Label("原通缉 · 对话规则验收", 25, Ui.Gold));
        left.AddChild(Ui.Wrap("可信导入目标上下文；使用原NPC对话界面。此入口只验收源脚本对话规则。", 18));
        left.AddChild(Ui.Wrap("尚未接通正式怪物战斗、HP、移动、击杀或掉落奖励；此页不展示替代NPC模型。", 17, Ui.Gold));
        left.AddChild(Ui.Wrap("源随机分支1–90进入战斗前缀后明确停止；91–100才执行投降分支。不能保证投降。", 17, Ui.Muted));
        _wantedOpen = Ui.Button("与服务器指定目标交谈", () => WantedOpenRequested?.Invoke()); _wantedOpen.Name = "WantedOpen"; left.AddChild(_wantedOpen);
        var turnIn = Ui.Button("向捕头交付", () => WantedTurnInEnterRequested?.Invoke()); turnIn.Name = "WantedTurnInEnter"; left.AddChild(turnIn);
        _wantedRefresh = Ui.Button("刷新服务器状态", () => WantedRefreshRequested?.Invoke()); _wantedRefresh.Name = "WantedRefresh"; left.AddChild(_wantedRefresh);
        var back = Ui.Button("返回原业务场景", () => WantedReturnRequested?.Invoke()); back.Name = "WantedReturn"; left.AddChild(back);
        var logout = Ui.Button("退出登录", () => Logout?.Invoke()); logout.Name = "WantedLogout"; left.AddChild(logout);
        _wantedNotice = Ui.Wrap("正在读取已选角色的可信导入任务…", 17, Ui.Muted); _wantedNotice.Name = "WantedNotice"; left.AddChild(_wantedNotice);
        _status = Ui.Wrap("", 17, Ui.Gold); _status.Name = "WantedStatus"; left.AddChild(_status);
        var right = Ui.Column(Ui.Panel(_page, new(500, 20), new(916, 860)), 8);
        var scroll = new ScrollContainer { Name = "WantedStateScroll", SizeFlagsVertical = SizeFlags.ExpandFill, HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        right.AddChild(scroll); var content = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill }; scroll.AddChild(content);
        _wantedStateText = Ui.Wrap("任务1100：等待服务器确认", 19); _wantedStateText.Name = "WantedTasks"; content.AddChild(_wantedStateText);
        _wantedTargetText = Ui.Wrap("目标、脚本绑定、生命周期和定时器：等待服务器确认", 18); _wantedTargetText.Name = "WantedTarget"; content.AddChild(_wantedTargetText);
        _wantedResult = Ui.Wrap("尚未执行源对话", 18, Ui.Gold); _wantedResult.Name = "WantedResult"; content.AddChild(_wantedResult);
        content.AddChild(Ui.Label("服务器源调用事件", 20, Ui.Jade));
        _wantedEvents = Ui.Wrap("暂无事件", 17, Ui.Muted); _wantedEvents.Name = "WantedEvents"; content.AddChild(_wantedEvents);
        SetWantedControls(false, true);
    }
    public void SetWantedControls(bool canOpen, bool busy)
    {
        _wantedBusy = busy;
        if (Page is not ("wanted" or "wanted-turnin" or "wanted-lifecycle" or "wanted-combat" or "wanted-warrant")) return;
        if (_wantedOpen is not null && GodotObject.IsInstanceValid(_wantedOpen)) _wantedOpen.Disabled = busy || !canOpen;
        if (_wantedRefresh is not null && GodotObject.IsInstanceValid(_wantedRefresh)) _wantedRefresh.Disabled = busy;
        for (int i = 0; i < _wantedChoices.Count; i++)
            if (GodotObject.IsInstanceValid(_wantedChoices[i])) _wantedChoices[i].Disabled = busy || _wantedDialogue?.Options[i].Available != true;
    }
    public void ShowWantedReply(WantedReply reply)
    {
        if (Page != "wanted" || WantedEnvelopeProbeOnly) return;
        _wantedNotice!.Text = reply.Notice;
        var state = reply.State;
        if (state is null)
        {
            _wantedStateText!.Text = "未取得可信导入任务；任务1100未知";
            _wantedTargetText!.Text = "目标、脚本绑定、生命周期和定时器未知";
        }
        else
        {
            string task1100 = state.Tasks.TryGetValue(1100, out long progress) ? progress.ToString() : "未知";
            _wantedStateText!.Text = $"{_wantedActorName} · 任务1100 = {task1100} · 服务器版本 {state.Revision}\n" +
                string.Join(" · ", state.Tasks.OrderBy(task => task.Key).Select(task => $"任务{task.Key}={task.Value}")) +
                $"\n导入依据：{state.Provenance}\n可交谈：{(state.CanOpen ? "是" : "否")} · {state.AvailabilityCode}";
            var target = state.Target;
            _wantedTargetText!.Text = $"目标名（可信导入）：{target.Name}\n目标标识 {target.Identity} · 代次 {target.Generation} · {(target.Active ? "有效" : "已撤除")}\n" +
                $"GS地图 {target.Map} · 原始世界坐标 ({target.RawWorldX}, {target.RawWorldY})\n脚本绑定：{(target.ScriptBinding.Length == 0 ? "（空）" : target.ScriptBinding)}\n" +
                $"目标生命周期：{target.LifetimeSeconds} 秒（服务器值）\n定时器500：{(state.Timer500Active ? "启用" : "停止")}";
        }
        string operation = reply.RequestOpcode is WantedOp.Open or WantedOp.Choose ? "源脚本执行" : "状态/会话操作";
        _wantedResult!.Text = $"{operation}：{(reply.ScriptSucceeded ? "成功" : "未完成")} · {reply.Code}\n保存：{(reply.Saved ? "服务器已确认" : "尚未确认")}";
        foreach (var entry in reply.Events.OrderBy(entry => entry.Sequence))
        {
            if (entry.Sequence <= _wantedEventSequence) continue;
            _wantedEventSequence = entry.Sequence;
            string detail = string.IsNullOrEmpty(entry.Text) ? $"值 {entry.Value}" : SourcePrefabView.PlainSourceText(GsText(entry.Text)) + $" · 值 {entry.Value}";
            _wantedEventLines.Enqueue($"#{entry.Sequence} {entry.Kind}{(entry.TaskId > 0 ? " · 任务" + entry.TaskId : "")}：{detail}");
            while (_wantedEventLines.Count > 80) _wantedEventLines.Dequeue();
        }
        _wantedEvents!.Text = _wantedEventLines.Count == 0 ? "暂无事件" : string.Join("\n", _wantedEventLines);
        SetStatus(reply.ScriptSucceeded ? "已收到服务器源对话结果" : "源对话未完成：" + reply.Code, !reply.ScriptSucceeded || !reply.Saved);
        ShowWantedDialogue(reply.Dialogue, state?.Target.Name ?? "");
    }

    // Speaker is an explicit server-owned target name, read by the source host's
    // GetTargetNpcName. It is not the business station's Li Feng Shou identity.
    public void ShowWantedDialogue(BusinessDialogue? dialogue, string speaker)
    {
        if (dialogue is null) { CloseWantedLocally(); return; }
        if (Page is not ("wanted" or "wanted-turnin" or "wanted-lifecycle" or "wanted-combat" or "wanted-warrant") || string.IsNullOrWhiteSpace(speaker) || WantedEnvelopeProbeOnly) return;
        _wantedRendering = true;
        try
        {
            var p = OpenRetainedPanel("LegacyNpcMainWindow", "wanted-npc");
            _wantedDialogue = dialogue; WantedSpeaker = speaker; _wantedChoices.Clear(); p.Bind("$bgBtn", () => { });
            var grid = p.Object("$selectGrid?") ?? throw new InvalidDataException("source_npc_grid_missing");
            var template = p.GridTemplate(grid) ?? throw new InvalidDataException("source_npc_option_missing"); template.Visible = false;
            var rich = p.SetRichText("$connectLbl", GsText(dialogue.Title), speaker, _wantedActorName);
            Rect2? original = p.PanelClip(grid); Rect2 bounds = original ?? default; float row = p.GridCell(grid).Y;
            if (rich is not null && original is Rect2 clip)
            {
                rich.Name = "WantedDialogueText"; var owner = (Control)rich.GetParent();
                var labelRect = SourcePrefabView.BoundsIn(rich, (Control)grid.GetParent());
                float bottom = grid.Position.Y + clip.End.Y, maximum = Math.Max(30, bottom - labelRect.Position.Y - 17 - row), shown = Math.Min(rich.Size.Y, maximum);
                var content = new Control { Name = "WantedDialogueTextContent", Position = rich.Position, MouseFilter = MouseFilterEnum.Ignore };
                owner.AddChild(content); rich.Reparent(content, false); rich.Position = Vector2.Zero;
                var scroll = p.MakeScroll(owner, new Rect2(content.Position, new Vector2(rich.Size.X, shown)), content, "WantedNpcTextScroll");
                scroll.ZIndex = rich.ZIndex; scroll.ZAsRelative = false;
                float top = labelRect.Position.Y + shown + 17 - grid.Position.Y;
                bounds = new Rect2(clip.Position.X, top, clip.Size.X, Math.Max(0, clip.End.Y - top));
            }
            float start = bounds.Position.Y - (original?.Position.Y ?? 0);
            for (int i = 0; i < dialogue.Options.Count; i++)
            {
                var option = dialogue.Options[i]; var slot = p.CloneSubtree(template, grid);
                slot.Position = template.Position + new Vector2(0, start + i * row); TextIn(slot, "$nameLbl", option.Text);
                var button = FirstButton(slot) ?? throw new InvalidDataException("source_npc_button_missing");
                button.Name = "WantedOption_" + i; button.TooltipText = option.UnavailableReason ?? option.Text;
                button.Pressed += () => { if (_wantedBusy || !option.Available || !ReferenceEquals(_wantedDialogue, dialogue)) return;
                    if (Page == "wanted-warrant") WantedWarrantChoiceRequested?.Invoke(dialogue, option);
                    else if (Page == "wanted-combat") WantedCombatChoiceRequested?.Invoke(dialogue, option);
                    else if (Page == "wanted-lifecycle") WantedLifecycleChoiceRequested?.Invoke(dialogue, option);
                    else if (Page == "wanted-turnin") WantedTurnInFinishRequested?.Invoke(); else WantedChoiceRequested?.Invoke(dialogue, option); };
                _wantedChoices.Add(button);
            }
            if (original is not null)
            {
                var content = new Control { Name = "WantedNpcOptions", MouseFilter = MouseFilterEnum.Ignore }; grid.AddChild(content);
                foreach (var child in grid.GetChildren().OfType<Control>().Where(c => c.HasMeta("unity_file_id")).ToArray())
                { var position = child.Position; child.Reparent(content, false); child.Position = position; }
                p.MakeScroll(grid, bounds, content, "WantedNpcOptionsScroll");
            }
            SetWantedControls(false, _wantedBusy);
        }
        finally { _wantedRendering = false; }
    }
    private void WantedModalClosing()
    {
        if (_section != "wanted-npc") return;
        _wantedDialogue = null; WantedSpeaker = ""; _wantedChoices.Clear();
        if (!_wantedRendering) { if (Page == "wanted-warrant") WantedWarrantCloseRequested?.Invoke(); else if (Page == "wanted-combat") WantedCombatCloseRequested?.Invoke(); else if (Page == "wanted-lifecycle") WantedLifecycleCloseRequested?.Invoke(); else if (Page == "wanted-turnin") WantedTurnInCloseRequested?.Invoke(); else WantedCloseRequested?.Invoke(); }
    }
    public void CloseWantedLocally()
    {
        _wantedRendering = true;
        try { if (_section == "wanted-npc") CloseModal(); _wantedDialogue = null; WantedSpeaker = ""; _wantedChoices.Clear(); }
        finally { _wantedRendering = false; }
    }
    public void ResetWantedEvents()
    { _wantedEventLines.Clear(); _wantedEventSequence = 0; if (_wantedEvents is not null && GodotObject.IsInstanceValid(_wantedEvents)) _wantedEvents.Text = "暂无事件"; }
    public void ResetWantedUi()
    {
        CloseWantedLocally(); ResetWantedEvents(); _wantedBusy = false; _wantedActorName = "";
        _wantedStateText = _wantedTargetText = _wantedNotice = _wantedResult = _wantedEvents = null; _wantedOpen = _wantedRefresh = null;
    }
}
