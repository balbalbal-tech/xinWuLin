using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? WantedRecoveryEnterRequested, WantedRecoveryRefreshRequested, WantedRecoveryRequested, WantedRecoveryReturnRequested;
    private Label? _wantedRecoveryState, _wantedRecoveryActor, _wantedRecoveryResult, _wantedRecoveryNotice, _wantedRecoveryFreshness;
    private Button? _wantedRecoveryAction;
    public string WantedRecoveryStateText { get; private set; } = "";
    public string WantedRecoveryActorText { get; private set; } = "";
    public string WantedRecoveryResultText { get; private set; } = "";
    public bool WantedRecoveryBusy { get; private set; }
    public bool WantedRecoveryCanRecover { get; private set; }

    public void ShowWantedRecovery(string actorName)
    {
        ResetBusinessUi(); ResetWantedUi(); ResetWantedRecoveryUi(); Page = "wanted-recovery"; _wantedActorName = actorName;
        WantedRecoveryStateText = "等待服务器确认恢复条件；可用性、HP与旧档回点未知";
        if (WantedEnvelopeProbeOnly) return;
        Ui.Clear(_page); Background(.55f); _sourceLogin = null; _self = null; _snapshot = null;
        var left = Ui.Column(Ui.Panel(_page, new(20, 20), new(580, 860)), 10);
        left.AddChild(Ui.Label("NEW · 手动倒地恢复 v1", 26, Ui.Gold));
        left.AddChild(Ui.Wrap("仅在服务器确认HP为0、脱战且安全回点可信后手动恢复已知最大HP。取消当前通缉，保留原取消声望惩罚（最多2点），不收银两，不新增或回收既得经验与奖励。", 18));
        left.AddChild(Ui.Wrap("安全点来自本次任务接取记录：GS100 (1607,2970)。旧档没有可信记录时显示未知，不能用画面位置补写。此页是NEW状态界面；原复活规则、原界面与资源尚未补齐。", 16, Ui.Gold));
        _wantedRecoveryAction = Ui.Button("手动满血恢复并回安全点", () => WantedRecoveryRequested?.Invoke());
        _wantedRecoveryAction.Name = "WantedRecoveryAction"; left.AddChild(_wantedRecoveryAction);
        var refresh = Ui.Button("重新核对服务器状态", () => WantedRecoveryRefreshRequested?.Invoke());
        refresh.Name = "WantedRecoveryRefresh"; left.AddChild(refresh);
        left.AddChild(Ui.Button("返回业务场景", () => WantedRecoveryReturnRequested?.Invoke()));
        left.AddChild(Ui.Button("退出登录", () => Logout?.Invoke()));
        _wantedRecoveryFreshness = Ui.Wrap("", 16, Ui.Gold); left.AddChild(_wantedRecoveryFreshness);
        var scroll = new ScrollContainer { SizeFlagsVertical = SizeFlags.ExpandFill, HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        left.AddChild(scroll); var details = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill }; scroll.AddChild(details);
        _wantedRecoveryState = Ui.Wrap(WantedRecoveryStateText, 18); _wantedRecoveryState.Name = "WantedRecoveryState"; details.AddChild(_wantedRecoveryState);
        var right = Ui.Column(Ui.Panel(_page, new(620, 20), new(796, 860)), 10);
        right.AddChild(Ui.Label("服务器实际状态", 24, Ui.Jade));
        _wantedRecoveryActor = Ui.Wrap("等待角色、HP与任务快照", 19); _wantedRecoveryActor.Name = "WantedRecoveryActor"; right.AddChild(_wantedRecoveryActor);
        _wantedRecoveryResult = Ui.Wrap("", 18, Ui.Gold); _wantedRecoveryResult.Name = "WantedRecoveryResult"; right.AddChild(_wantedRecoveryResult);
        _wantedRecoveryNotice = Ui.Wrap("", 16, Ui.Muted); right.AddChild(_wantedRecoveryNotice);
        _status = Ui.Wrap("", 17, Ui.Gold); right.AddChild(_status);
        SetWantedRecoveryControls(false, true, true);
    }
    public void SetWantedRecoveryControls(bool canRecover, bool busy, bool needsRefresh)
    {
        WantedRecoveryBusy = busy; WantedRecoveryCanRecover = canRecover && !busy && !needsRefresh;
        if (_wantedRecoveryAction is not null && GodotObject.IsInstanceValid(_wantedRecoveryAction)) _wantedRecoveryAction.Disabled = !WantedRecoveryCanRecover;
        if (_wantedRecoveryFreshness is not null && GodotObject.IsInstanceValid(_wantedRecoveryFreshness))
            _wantedRecoveryFreshness.Text = busy ? "等待对应服务器回复；重复点击不会重复恢复。重新核对只读取实际状态，不重发恢复操作。" :
                needsRefresh ? "状态已变化或结果尚未核对；请重新核对后再操作。" : "";
    }
    public void ShowWantedRecoveryReply(WantedRecoveryReply reply, BusinessActorState? newestActor)
    {
        if (Page != "wanted-recovery") return;
        var state = reply.State;
        WantedRecoveryStateText = state is null ? "服务器恢复档案未知；安全回点和恢复条件未知，操作不可用" :
            $"服务器可用性：{(state.CanRecover ? "可手动恢复" : "当前不可恢复")}\n原因：{(state.AvailabilityCode.Length > 0 ? state.AvailabilityCode : "服务器未报告阻止原因")}\n" +
            $"状态：{state.Phase} · {(state.RecoveryBlocked ? "操作已禁用，需核对未完成步骤" : "无恢复阻断记录")}\n" +
            (state.TrustedReturnPoint is { } point ? $"可信回点：GS {point.SourceMap} ({point.RawWorldX},{point.RawWorldY})\n依据：{point.Provenance}" : "可信回点：未知；旧档不补造安全点") +
            $"\n政策：{state.PolicyId}\n档案代次 {state.ProfileGeneration} · 恢复版本 {state.Revision}\n任务版本 {state.LifecycleRevision} · 战斗版本 {state.CombatRevision} · 角色版本 {state.ActorRevision}";
        var actor = newestActor ?? reply.Actor;
        string actorText = actor is null ? "角色位置未知" :
            $"{actor.Name} · 当前GS地图 {actor.GsMap} ({actor.X},{actor.Y})\n旅行状态：{(actor.TravelKnown ? actor.FightState == 0 ? "和平0" : "战斗标志1" : "未知")} · 角色版本 {actor.Revision}\n银两：{actor.Cash?.ToString() ?? "未知"}";
        string player = reply.Combat?.Player is { } known ?
            $"HP {known.Hp}/{known.MaxHp} · {(known.Hp == 0 ? "倒地" : "存活")}\n{WantedCombatExperienceText(known)}\nHP快照位置：GS {known.SourceMap} ({known.RawWorldX},{known.RawWorldY})" : "HP与最大HP未知；不显示为0，不推断已复活";
        string lifecycle = reply.Lifecycle is { } task ? $"通缉阶段：{task.Stage} · 任务1100={task.Tasks[1100]}\n声望：{task.Reputation}" : "当前通缉与声望未知";
        WantedRecoveryActorText = actorText + "\n\n" + player + "\n\n" + lifecycle;
        if (state is not null && actor is not null && actor.Revision > state.ActorRevision)
            WantedRecoveryActorText += "\n角色位置已有更新；上述HP与任务来自较早恢复快照，请重新核对";
        string effects = state is null ? "恢复步骤记录未知" :
            $"服务器步骤记录（不替代当前HP）：\n取消通缉：{(state.CancelApplied ? "已执行或已无待取消任务" : "未确认完成")}\n清理旧目标：{(state.CleanupApplied ? "已确认" : "未确认完成")}\n返回安全点：{(state.ReturnApplied ? "已确认发生" : "未确认发生")}\n恢复最大HP：{(state.HpRestored ? "已确认发生" : "未确认发生")}";
        string outcome = reply.RequestOpcode != WantedRecoveryOp.Recover ? "服务器状态快照" :
            !reply.Accepted || reply.Code.Length > 0 ? "未全部完成；请核对实际步骤" : "服务器已处理恢复请求";
        WantedRecoveryResultText = $"请求：{outcome} · {reply.Code}\n保存：{(reply.Saved ? "服务器已确认" : "尚未确认；已发生的步骤不会显示为回滚")}\n\n{effects}";
        if (WantedEnvelopeProbeOnly) return;
        _wantedRecoveryState!.Text = WantedRecoveryStateText; _wantedRecoveryActor!.Text = WantedRecoveryActorText;
        _wantedRecoveryResult!.Text = WantedRecoveryResultText; _wantedRecoveryNotice!.Text = reply.Notice;
    }
    public void SetWantedRecoveryFailure(string code)
    {
        WantedRecoveryResultText = "恢复请求结果尚未确认：" + code + "。请重新核对服务器实际HP、位置、任务与保存状态。";
        if (_wantedRecoveryResult is not null && GodotObject.IsInstanceValid(_wantedRecoveryResult)) _wantedRecoveryResult.Text = WantedRecoveryResultText;
    }
    public void ResetWantedRecoveryUi()
    {
        WantedRecoveryBusy = WantedRecoveryCanRecover = false;
        WantedRecoveryStateText = WantedRecoveryActorText = WantedRecoveryResultText = "";
        _wantedRecoveryState = _wantedRecoveryActor = _wantedRecoveryResult = _wantedRecoveryNotice = _wantedRecoveryFreshness = null;
        _wantedRecoveryAction = null;
    }
}
