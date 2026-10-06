using Godot;
using Jianxia2.Shared;
using System.Globalization;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? WantedWarrantEnterRequested, WantedWarrantRefreshRequested, WantedWarrantCloseRequested,
        WantedWarrantReturnRequested, WantedWarrantEncounterRequested;
    public event Action<WantedTurnInItemView>? WantedWarrantUseRequested;
    public event Action<BusinessDialogue, BusinessOption>? WantedWarrantChoiceRequested;
    private Label? _wantedWarrantState, _wantedWarrantActor, _wantedWarrantInventory, _wantedWarrantResult, _wantedWarrantEvents, _wantedWarrantNotice;
    private VBoxContainer? _wantedWarrantItems;
    private Button? _wantedWarrantRefresh, _wantedWarrantEncounter;
    private readonly List<Button> _wantedWarrantUseButtons = [];
    private readonly Queue<string> _wantedWarrantEventLines = [];
    private long _wantedWarrantEventRevision, _wantedWarrantEventSequence;
    public string WantedWarrantStateText { get; private set; } = "";
    public string WantedWarrantActorText { get; private set; } = "";
    public string WantedWarrantInventoryText { get; private set; } = "";
    public string WantedWarrantResultText { get; private set; } = "";
    public string WantedWarrantEventsText { get; private set; } = "";
    public bool WantedWarrantBusy => _wantedBusy;

    public void ShowWantedWarrant(string actorName)
    {
        ResetBusinessUi(); ResetWantedUi(); ResetWantedWarrantUi(); Page = "wanted-warrant"; _wantedActorName = actorName;
        if (WantedEnvelopeProbeOnly) return;
        Ui.Clear(_page); _sourceLogin = null; _self = null; _snapshot = null;
        var left = Ui.Column(Ui.Panel(_page, new(20, 20), new(460, 860)), 8);
        left.AddChild(Ui.Label("通缉令 · 实有物品", 25, Ui.Gold));
        left.AddChild(Ui.Wrap("选择角色实际持有的通缉令，使用原物品脚本菜单。VIP资格与传送步骤由服务器确认。", 18));
        left.AddChild(Ui.Wrap("这是新增的业务物品界面；菜单复用原NPC界面。GS原始坐标仅显示服务器位置，没有开放自由行走。", 16, Ui.Muted));
        _wantedWarrantItems = new VBoxContainer { Name = "WantedWarrantItems" }; left.AddChild(_wantedWarrantItems);
        _wantedWarrantRefresh = Ui.Button("刷新物品与实际位置", () => WantedWarrantRefreshRequested?.Invoke());
        _wantedWarrantRefresh.Name = "WantedWarrantRefresh"; left.AddChild(_wantedWarrantRefresh);
        _wantedWarrantEncounter = Ui.Button("查看当前通缉目标", () => WantedWarrantEncounterRequested?.Invoke());
        _wantedWarrantEncounter.Name = "WantedWarrantEncounter"; left.AddChild(_wantedWarrantEncounter);
        left.AddChild(Ui.Button("返回原业务场景", () => WantedWarrantReturnRequested?.Invoke()));
        left.AddChild(Ui.Button("退出登录", () => Logout?.Invoke()));
        _wantedWarrantNotice = Ui.Wrap("正在确认实际物品、任务与VIP记录；未知不按零处理", 17, Ui.Muted); left.AddChild(_wantedWarrantNotice);
        _status = Ui.Wrap("", 17, Ui.Gold); left.AddChild(_status);
        var right = Ui.Column(Ui.Panel(_page, new(500, 20), new(916, 860)), 8);
        var scroll = new ScrollContainer { SizeFlagsVertical = SizeFlags.ExpandFill, HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        right.AddChild(scroll); var content = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill }; scroll.AddChild(content);
        _wantedWarrantState = Ui.Wrap("任务与VIP：等待服务器确认", 18); content.AddChild(_wantedWarrantState);
        _wantedWarrantInventory = Ui.Wrap("实有通缉令：等待服务器确认", 18); content.AddChild(_wantedWarrantInventory);
        _wantedWarrantActor = Ui.Wrap("实际位置：等待服务器确认", 18); content.AddChild(_wantedWarrantActor);
        _wantedWarrantResult = Ui.Wrap("尚未使用通缉令", 18, Ui.Gold); content.AddChild(_wantedWarrantResult);
        content.AddChild(Ui.Label("服务器实际调用事件", 20, Ui.Jade));
        _wantedWarrantEvents = Ui.Wrap("暂无事件", 17, Ui.Muted); content.AddChild(_wantedWarrantEvents);
        SetWantedWarrantControls(false, true);
    }
    public void SetWantedWarrantControls(bool canUse, bool busy)
    {
        if (Page != "wanted-warrant") return;
        _wantedBusy = busy;
        foreach (var button in _wantedWarrantUseButtons)
            if (GodotObject.IsInstanceValid(button)) button.Disabled = busy || !canUse;
        // Refresh deliberately retires an in-flight menu. Returning and Escape
        // do the same, and a subsequent authoritative read reveals any effect.
        if (_wantedWarrantRefresh is not null && GodotObject.IsInstanceValid(_wantedWarrantRefresh)) _wantedWarrantRefresh.Disabled = false;
        if (_wantedWarrantEncounter is not null && GodotObject.IsInstanceValid(_wantedWarrantEncounter)) _wantedWarrantEncounter.Disabled = busy;
        SetWantedControls(false, busy);
    }
    public void ShowWantedWarrantReply(WantedWarrantReply reply, BusinessActorState? actor)
    {
        if (Page != "wanted-warrant") return;
        var state = reply.State; var lifecycle = reply.Lifecycle;
        WantedWarrantStateText = state is null ? "通缉任务与VIP记录未知；没有已确认的物品使用权限" :
            $"{_wantedActorName} · 档案代次 {state.ProfileGeneration} · 版本 {state.Revision}\nVIP记录：{(state.VipStatus == "active" ? "有效" : state.VipStatus == "expired" ? "已过期/未生效" : "未知")}" +
            $" · 使用权限：{(state.CanUse ? "服务器允许打开实有物品" : "不可用")} · {state.AvailabilityCode}\n" +
            $"步骤：{state.Phase} · {(state.RecoveryBlocked ? "恢复未完成，操作已禁用" : "无恢复阻塞")}\n" +
            (state.ArrivalPending ? "到达回调仍待服务器处理；尚未确认目标创建" : "到达是否创建目标须读取当前通缉目标快照");
        if (lifecycle is not null)
        {
            WantedWarrantStateText += $"\n任务1100：{lifecycle.Tasks[1100]} · 生命周期：{lifecycle.Stage}";
            if (lifecycle.Selection is { } selected)
                WantedWarrantStateText += $"\n源任务选定：{selected.TargetName} · GS地图 {selected.Map} · 任务原坐标 ({selected.RawWorldX},{selected.RawWorldY})（不是实际角色位置）";
        }
        var held = lifecycle?.InventoryItems.Where(item => item.Genre == 2 && item.Detail == 0 && item.Particular == 338).ToArray();
        WantedWarrantInventoryText = held is null ? "实有通缉令：未知" : held.Length == 0 ? "服务器当前未持有通缉令" :
            "实有通缉令（GDP 2,0,338）\n" + string.Join("\n", held.Select(item => $"{item.Name} × {item.Quantity} · 物品标识 {item.Key} · 原始标志 {item.RawStatus}"));
        WantedWarrantActorText = actor is null ? "实际角色位置、旅行标志与保存状态未知" :
            $"实际角色位置：{actor.MapName} [GS {actor.GsMap}] · 原坐标 ({actor.X},{actor.Y})\n" +
            $"旅行标志：{(!actor.TravelKnown ? "未知" : actor.FightState == 0 ? "和平0" : actor.FightState == 1 ? "战斗1" : "未知/未支持")} · 角色版本 {actor.Revision}\n" +
            $"角色快照保存：{(actor.Saved ? "服务器已确认" : "尚未确认")}";
        string operation = reply.RequestOpcode is WantedWarrantOp.Use or WantedWarrantOp.Choose ? "物品源脚本" : "服务器状态/会话";
        WantedWarrantResultText = $"{operation}：{(reply.ScriptSucceeded ? "已完成" : "未完成/未执行")} · {reply.Code}\n" +
            $"NewWorld：{(reply.NewWorldApplied ? "已应用" : "未确认应用")} · SetFightState(1)：{(reply.FightApplied ? "已应用" : "未确认应用")}\n" +
            (reply.NewWorldApplied && !reply.FightApplied ? "已保留实际新位置；后续步骤未完成，不代表已回滚。\n" : "") +
            $"本次结果保存：{(reply.Saved ? "服务器已确认" : "尚未确认，请刷新或重新登录核对")}";
        if (actor is not null && reply.Actor is { } original && actor.Revision > original.Revision)
            WantedWarrantResultText += "\n已收到更新的角色位置；旧菜单已关闭，正在重新同步物品状态。";
        // Warrant events restart at one for each durable operation receipt.
        // Revision identifies that receipt; a state refresh reuses it.
        if (_wantedWarrantEventRevision != reply.Revision)
        { _wantedWarrantEventRevision = reply.Revision; _wantedWarrantEventSequence = 0; }
        foreach (var entry in reply.Events.OrderBy(entry => entry.Sequence))
        {
            if (entry.Sequence <= _wantedWarrantEventSequence) continue;
            _wantedWarrantEventSequence = entry.Sequence;
            _wantedWarrantEventLines.Enqueue($"版本{reply.Revision} #{entry.Sequence} {entry.Kind}：{SourcePrefabView.PlainSourceText(GsText(entry.Text))} · 任务{entry.TaskId} · 值 {entry.Value}");
            while (_wantedWarrantEventLines.Count > 128) _wantedWarrantEventLines.Dequeue();
        }
        WantedWarrantEventsText = _wantedWarrantEventLines.Count == 0 ? "暂无事件" : string.Join("\n", _wantedWarrantEventLines);
        if (WantedEnvelopeProbeOnly) return;
        _wantedWarrantNotice!.Text = reply.Notice; _wantedWarrantState!.Text = WantedWarrantStateText;
        _wantedWarrantInventory!.Text = WantedWarrantInventoryText; _wantedWarrantActor!.Text = WantedWarrantActorText;
        _wantedWarrantResult!.Text = WantedWarrantResultText; _wantedWarrantEvents!.Text = WantedWarrantEventsText;
        Ui.Clear(_wantedWarrantItems!); _wantedWarrantUseButtons.Clear();
        foreach (var item in held ?? [])
        {
            if (!int.TryParse(item.Key, NumberStyles.None, CultureInfo.InvariantCulture, out int index) ||
                index.ToString(CultureInfo.InvariantCulture) != item.Key || state?.HeldItemIndexes.Contains(index) != true) continue;
            var current = item;
            var button = Ui.Button("使用通缉令 · " + item.Key, () => WantedWarrantUseRequested?.Invoke(current));
            button.Name = "WantedWarrantUse_" + item.Key; _wantedWarrantItems!.AddChild(button); _wantedWarrantUseButtons.Add(button);
        }
        ShowWantedDialogue(reply.Dialogue, held?.FirstOrDefault()?.Name ?? "通缉令");
    }
    public void ResetWantedWarrantEvents()
    { _wantedWarrantEventLines.Clear(); _wantedWarrantEventRevision = _wantedWarrantEventSequence = 0; WantedWarrantEventsText = ""; }
    public void ResetWantedWarrantUi()
    {
        CloseWantedLocally(); ResetWantedWarrantEvents(); _wantedBusy = false;
        WantedWarrantStateText = WantedWarrantActorText = WantedWarrantInventoryText = WantedWarrantResultText = "";
        _wantedWarrantState = _wantedWarrantActor = _wantedWarrantInventory = _wantedWarrantResult = _wantedWarrantEvents = _wantedWarrantNotice = null;
        _wantedWarrantItems = null; _wantedWarrantRefresh = _wantedWarrantEncounter = null; _wantedWarrantUseButtons.Clear();
    }
}
