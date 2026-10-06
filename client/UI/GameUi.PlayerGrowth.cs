using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? PlayerGrowthEnterRequested, PlayerGrowthRefreshRequested, PlayerGrowthUpgradeRequested, PlayerGrowthReturnRequested;
    private Label? _playerGrowthState, _playerGrowthActor, _playerGrowthEffects, _playerGrowthResult, _playerGrowthNotice, _playerGrowthFreshness;
    private Button? _playerGrowthUpgrade;
    public string PlayerGrowthStateText { get; private set; } = "";
    public string PlayerGrowthActorText { get; private set; } = "";
    public string PlayerGrowthEffectsText { get; private set; } = "";
    public string PlayerGrowthResultText { get; private set; } = "";
    public bool PlayerGrowthBusy { get; private set; }
    public bool PlayerGrowthCanUpgrade { get; private set; }

    public void ShowPlayerGrowth(string actorName)
    {
        ResetBusinessUi(); ResetWantedUi(); ResetPlayerGrowthUi(); Page = "player-growth"; _wantedActorName = actorName;
        PlayerGrowthStateText = "等待服务器确认手动成长条件；潜能、派生属性与源回调结果未知";
        if (WantedEnvelopeProbeOnly) return;
        Ui.Clear(_page); Background(.55f); _sourceLogin = null; _self = null; _snapshot = null;
        var left = Ui.Column(Ui.Panel(_page, new(20, 20), new(560, 860)), 10);
        left.AddChild(Ui.Label("NEW · 手动角色成长 86→87", 26, Ui.Gold));
        left.AddChild(Ui.Wrap("仅在服务器确认条件齐全后手动升级一次。原表经验成本477764379，潜能增加11；87级下次门槛554206680。当前生命按NEW政策保留，不自动连续升级。", 18));
        left.AddChild(Ui.Wrap("派生属性、状态效果映射、SetByte与计时采用显式NEW规则。下方只显示实际服务器结果；未还原完整originalLevelUp，也不代表原成长界面或原GS公式已补齐。", 16, Ui.Gold));
        _playerGrowthUpgrade = Ui.Button("手动升级一次 · 86→87", () => PlayerGrowthUpgradeRequested?.Invoke());
        _playerGrowthUpgrade.Name = "PlayerGrowthUpgrade"; left.AddChild(_playerGrowthUpgrade);
        var refresh = Ui.Button("重新核对服务器状态", () => PlayerGrowthRefreshRequested?.Invoke());
        refresh.Name = "PlayerGrowthRefresh"; left.AddChild(refresh);
        left.AddChild(Ui.Button("返回业务场景", () => PlayerGrowthReturnRequested?.Invoke()));
        left.AddChild(Ui.Button("退出登录", () => Logout?.Invoke()));
        _playerGrowthFreshness = Ui.Wrap("", 16, Ui.Gold); left.AddChild(_playerGrowthFreshness);
        var stateScroll = new ScrollContainer { SizeFlagsVertical = SizeFlags.ExpandFill, HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        left.AddChild(stateScroll); var stateBox = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill }; stateScroll.AddChild(stateBox);
        _playerGrowthState = Ui.Wrap(PlayerGrowthStateText, 17); _playerGrowthState.Name = "PlayerGrowthState"; stateBox.AddChild(_playerGrowthState);
        var right = Ui.Column(Ui.Panel(_page, new(600, 20), new(816, 860)), 8);
        right.AddChild(Ui.Label("服务器实际角色与回执", 24, Ui.Jade));
        var detailsScroll = new ScrollContainer { SizeFlagsVertical = SizeFlags.ExpandFill, HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        right.AddChild(detailsScroll); var details = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill }; detailsScroll.AddChild(details);
        _playerGrowthActor = Ui.Wrap("等待实际等级、经验、潜能与派生属性", 18); _playerGrowthActor.Name = "PlayerGrowthActor"; details.AddChild(_playerGrowthActor);
        _playerGrowthEffects = Ui.Wrap("状态效果、计时与回调记录未知", 16); _playerGrowthEffects.Name = "PlayerGrowthEffects"; details.AddChild(_playerGrowthEffects);
        _playerGrowthResult = Ui.Wrap("", 17, Ui.Gold); _playerGrowthResult.Name = "PlayerGrowthResult"; details.AddChild(_playerGrowthResult);
        _playerGrowthNotice = Ui.Wrap("", 15, Ui.Muted); details.AddChild(_playerGrowthNotice);
        _status = Ui.Wrap("", 16, Ui.Gold); right.AddChild(_status);
        SetPlayerGrowthControls(false, true, true);
    }
    public void SetPlayerGrowthControls(bool canUpgrade, bool busy, bool needsRefresh)
    {
        PlayerGrowthBusy = busy; PlayerGrowthCanUpgrade = canUpgrade && !busy && !needsRefresh;
        if (_playerGrowthUpgrade is not null && GodotObject.IsInstanceValid(_playerGrowthUpgrade)) _playerGrowthUpgrade.Disabled = !PlayerGrowthCanUpgrade;
        if (_playerGrowthFreshness is not null && GodotObject.IsInstanceValid(_playerGrowthFreshness))
            _playerGrowthFreshness.Text = busy ? "等待对应服务器回复；重复点击不会再次分配潜能。重新核对只读取状态，不重发升级。" :
                needsRefresh ? "状态已有变化或操作结果未确认；请重新核对后再操作。" : "";
    }
    public void ShowPlayerGrowthReply(PlayerGrowthReply reply, BusinessActorState? newestActor)
    {
        if (Page != "player-growth") return;
        var state = reply.State;
        PlayerGrowthStateText = state is null ? "服务器成长档案未知；原有潜能与升级条件未提供，手动成长不可用" :
            $"服务器资格：{(state.CanUpgrade ? "可以手动升级一次" : "当前不可升级")}\n原因：{(state.AvailabilityCode.Length > 0 ? state.AvailabilityCode : "服务器未报告阻止原因")}\n" +
            $"操作阶段：{state.Phase} · {(state.Blocked ? "存在中断，已禁止重复执行" : "无成长阻断记录")}\n" +
            $"升级禁止标志：{(state.UpgradeForbidden is bool forbidden ? forbidden ? "是" : "否" : "未知")}\n" +
            $"政策：{state.PolicyId}\n属性刷新：{state.RefreshPolicy}\n效果映射：{state.EffectPolicy}\nSetByte：{state.SetBytePolicy}\n依据：{state.Provenance}\n" +
            $"档案代次 {state.ProfileGeneration} · 成长版本 {state.Revision}\n任务版本 {state.LifecycleRevision} · 战斗版本 {state.CombatRevision} · 角色版本 {state.ActorRevision}";
        var actor = newestActor ?? reply.Actor;
        string position = actor is null ? "角色与位置未知" : $"{actor.Name} · 角色等级 {actor.Level}\nGS {actor.GsMap} ({actor.X},{actor.Y}) · 角色版本 {actor.Revision}";
        string growth = state is null ? "实际经验、潜能与下一门槛未知" : reply.Combat?.Player is null ?
            $"成长快照实际等级 {state.Level} · 经验与下一门槛未知\n实有潜能 {state.Potential?.ToString() ?? "未知"}" :
            $"成长快照实际等级 {state.Level} · 已存经验 {state.Experience}\n下次经验门槛 {state.NextLevelExperience} · 实有潜能 {state.Potential?.ToString() ?? "未知"}";
        string stats = reply.Combat?.Player is { } player ?
            $"HP {player.Hp}/{player.MaxHp} · {(player.Hp == 0 ? "倒地" : "存活")}\n" +
            $"NEW攻击 {player.Stats.AttackMinimum}–{player.Stats.AttackMaximumExclusive - 1} · 命中 {player.Stats.Hit} · 闪避 {player.Stats.Dodge}\n" +
            $"固定防御 {player.Stats.FixedDefense} · 百分比防御 {player.Stats.PercentDefense}% · 穿透 {player.Stats.PenetrationPercent}%\n" +
            $"实际派生档案 {player.ProfileId} · 版本 {player.ProfileRevision}\n依据：{player.Provenance}" : "HP、最大HP与派生属性未知；不显示为0";
        PlayerGrowthActorText = position + "\n\n" + growth + "\n\n" + stats;
        if (state is not null && actor is not null && actor.Revision > state.ActorRevision)
            PlayerGrowthActorText += "\n角色已有更新；成长与派生属性来自较早快照，请重新核对";
        if (state is null) PlayerGrowthEffectsText = "状态效果、任务、读书速度与计时记录未知";
        else
        {
            string effects = state.Effects.Count == 0 ? "本成长档案没有记录已应用效果" :
                string.Join("\n", state.Effects.Select(effect => $"{effect.Name} = {effect.Amount} · 来源 {effect.SourceId}\n映射政策：{effect.Policy}"));
            string tasks = state.Tasks.Count == 0 ? "源任务值未知" : string.Join(" · ", state.Tasks.OrderBy(task => task.Key).Select(task => $"任务{task.Key}={task.Value}"));
            string timer = state.Timer is { } actual ? $"计时句柄 {actual.Handle} · {actual.Phase}\n到期：{(actual.DueUtc is { } due ? due.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss 'UTC'") : "服务器尚未给出")}\n" +
                $"读书速度步骤：{(actual.ReadSpeedApplied ? "已执行" : "未确认")} · 任务步骤：{(actual.TaskApplied ? "已执行" : "未确认")}\n计时政策：{actual.Policy}" : "计时：无服务器记录；不推断回调已执行";
            string receipts = state.SourceReceipts.Count == 0 ? "尚无来源脚本回执" : string.Join("\n", state.SourceReceipts);
            PlayerGrowthEffectsText = $"\n实际状态效果：\n{effects}\n\n{tasks}\n实际读书速度：{state.ReadSpeed?.ToString() ?? "未知"}\n{timer}\n\n来源脚本回执：\n{receipts}";
        }
        string arithmetic = state?.ArithmeticApplied == true ? "已确认执行；实际等级、经验与潜能以上方快照为准" : "未确认执行";
        string callback = state?.CallbackCompleted == true ? "已核验范围内的来源脚本回调已完成" : "尚未确认完成；中断时已发生的效果仍按实显示";
        string outcome = reply.RequestOpcode != PlayerGrowthOp.Upgrade ? "服务器状态快照" :
            !reply.Accepted || reply.Code.Length > 0 ? "升级未全部完成；请核对实际步骤" : "服务器已处理手动成长请求";
        PlayerGrowthResultText = $"\n请求：{outcome} · {reply.Code}\n等级/经验/潜能步骤：{arithmetic}\n来源回调：{callback}\n" +
            $"保存：{(reply.Saved ? "服务器已确认" : "尚未确认；不把已发生效果显示为回滚")}\n完整原GS originalLevelUp及原生属性公式：仍有未还原部分";
        if (WantedEnvelopeProbeOnly) return;
        _playerGrowthState!.Text = PlayerGrowthStateText; _playerGrowthActor!.Text = PlayerGrowthActorText;
        _playerGrowthEffects!.Text = PlayerGrowthEffectsText; _playerGrowthResult!.Text = PlayerGrowthResultText; _playerGrowthNotice!.Text = reply.Notice;
    }
    public void SetPlayerGrowthFailure(string code)
    {
        PlayerGrowthResultText = "手动成长请求结果尚未确认：" + code + "。请重新核对实际等级、经验、潜能、回调与保存状态。";
        if (_playerGrowthResult is not null && GodotObject.IsInstanceValid(_playerGrowthResult)) _playerGrowthResult.Text = PlayerGrowthResultText;
    }
    public void ResetPlayerGrowthUi()
    {
        PlayerGrowthBusy = PlayerGrowthCanUpgrade = false;
        PlayerGrowthStateText = PlayerGrowthActorText = PlayerGrowthEffectsText = PlayerGrowthResultText = "";
        _playerGrowthState = _playerGrowthActor = _playerGrowthEffects = _playerGrowthResult = _playerGrowthNotice = _playerGrowthFreshness = null;
        _playerGrowthUpgrade = null;
    }
}
