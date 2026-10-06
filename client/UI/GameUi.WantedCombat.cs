using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? WantedCombatEnterRequested, WantedCombatRefreshRequested, WantedCombatOpenRequested,
        WantedCombatAttackRequested, WantedCombatCloseRequested, WantedCombatReturnRequested;
    public event Action<BusinessDialogue, BusinessOption>? WantedCombatChoiceRequested;
    public event Action<long, long>? WantedCombatTargetSelected;
    private VBoxContainer? _wantedCombatTargets;
    private Label? _wantedCombatState, _wantedCombatResult, _wantedCombatEvents, _wantedCombatNotice, _wantedCombatPresentation;
    private Button? _wantedCombatOpen, _wantedCombatAttack, _wantedCombatRefresh;
    private readonly Queue<string> _wantedCombatEventLines = [];
    private long _wantedCombatEventSequence;
    public string WantedCombatStateText { get; private set; } = "";
    public string WantedCombatResultText { get; private set; } = "";
    public string WantedCombatEventsText { get; private set; } = "";
    public bool WantedCombatBusy => _wantedBusy;

    internal static string WantedCombatExperienceText(WantedCombatPlayerView player)
    {
        if (player.ExperiencePolicy != "source-ordinary-exp-v1")
            return $"等级 {player.Level} · 经验 {player.Experience}/{player.NextLevelExperience}";
        string actual = $"实际等级 {player.Level} · 已存经验 {player.Experience}";
        if (player.Level == 99)
            return actual + $"\n经验存储上限 {player.NextLevelExperience}（表第100级行，不代表可升至100级）\n手动成长需在成长页核对服务器资格；经验不会自动提升等级";
        string readiness = player.Experience >= player.NextLevelExperience ? "已达经验门槛" : $"还差 {player.NextLevelExperience - player.Experience}";
        return actual + $"\n下级经验门槛 {player.NextLevelExperience} · {readiness}\n手动成长需在成长页核对服务器资格；经验不会自动提升等级";
    }

    public void ShowWantedCombat(string actorName)
    {
        ResetBusinessUi(); ResetWantedUi(); ResetWantedCombatUi(); Page = "wanted-combat"; _wantedActorName = actorName;
        if (WantedEnvelopeProbeOnly) return;
        Ui.Clear(_page); _sourceLogin = null; _self = null; _snapshot = null;
        var left = Ui.Column(Ui.Panel(_page, new(20, 20), new(460, 860)), 8);
        left.AddChild(Ui.Label("NEW · 当前通缉目标", 25, Ui.Gold));
        left.AddChild(Ui.Wrap("角色血量、目标身份与攻击结果由服务器确认。先按源脚本交谈，只有实际进入战斗后才能攻击。", 17));
        left.AddChild(Ui.Wrap("首组战斗数值与归属策略为获准的NEW方案，可后续替换。目标临时使用已核验player1011外观；固定展示位置不对应GS地形或坐标。", 16, Ui.Gold));
        _wantedCombatOpen = Ui.Button("与当前目标交谈", () => WantedCombatOpenRequested?.Invoke());
        _wantedCombatOpen.Name = "WantedCombatOpen"; left.AddChild(_wantedCombatOpen);
        _wantedCombatAttack = Ui.Button("攻击当前目标", () => WantedCombatAttackRequested?.Invoke());
        _wantedCombatAttack.Name = "WantedCombatAttack"; left.AddChild(_wantedCombatAttack);
        _wantedCombatRefresh = Ui.Button("刷新服务器状态", () => WantedCombatRefreshRequested?.Invoke());
        _wantedCombatRefresh.Name = "WantedCombatRefresh"; left.AddChild(_wantedCombatRefresh);
        var recovery = Ui.Button("NEW · 查看倒地恢复条件", () => WantedRecoveryEnterRequested?.Invoke());
        recovery.Name = "WantedCombatRecovery"; left.AddChild(recovery);
        var growth = Ui.Button("NEW · 查看手动成长条件", () => PlayerGrowthEnterRequested?.Invoke());
        growth.Name = "WantedCombatPlayerGrowth"; left.AddChild(growth);
        left.AddChild(Ui.Button("返回业务场景", () => WantedCombatReturnRequested?.Invoke()));
        left.AddChild(Ui.Button("退出登录", () => Logout?.Invoke()));
        _wantedCombatNotice = Ui.Wrap("等待服务器确认，未知HP不会显示为零", 16, Ui.Muted); left.AddChild(_wantedCombatNotice);
        var detailScroll = new ScrollContainer { SizeFlagsVertical = SizeFlags.ExpandFill, HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        left.AddChild(detailScroll); var detail = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill }; detailScroll.AddChild(detail);
        _wantedCombatTargets = new VBoxContainer(); detail.AddChild(_wantedCombatTargets);
        _wantedCombatState = Ui.Wrap("", 17); detail.AddChild(_wantedCombatState);
        _wantedCombatResult = Ui.Wrap("", 16, Ui.Gold); left.AddChild(_wantedCombatResult);
        _wantedCombatPresentation = Ui.Wrap("", 15, Ui.Muted); left.AddChild(_wantedCombatPresentation);
        _status = Ui.Wrap("", 16, Ui.Gold); left.AddChild(_status);
        var bottom = Ui.Column(Ui.Panel(_page, new(500, 650), new(916, 230)), 5);
        bottom.AddChild(Ui.Label("服务器事件 · 动作仅为结果回放", 20, Ui.Jade));
        var scroll = new ScrollContainer { SizeFlagsVertical = SizeFlags.ExpandFill, HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        bottom.AddChild(scroll); _wantedCombatEvents = Ui.Wrap("暂无事件", 16, Ui.Muted); scroll.AddChild(_wantedCombatEvents);
        SetWantedCombatControls(false, false, true);
    }
    public void SetWantedCombatControls(bool canTalk, bool canAttack, bool busy)
    {
        _wantedBusy = busy;
        if (Page != "wanted-combat") return;
        if (_wantedCombatOpen is not null && GodotObject.IsInstanceValid(_wantedCombatOpen)) _wantedCombatOpen.Disabled = busy || !canTalk;
        if (_wantedCombatAttack is not null && GodotObject.IsInstanceValid(_wantedCombatAttack)) _wantedCombatAttack.Disabled = busy || !canAttack;
        if (_wantedCombatRefresh is not null && GodotObject.IsInstanceValid(_wantedCombatRefresh)) _wantedCombatRefresh.Disabled = busy;
        if (_wantedCombatTargets is not null) foreach (var button in _wantedCombatTargets.GetChildren().OfType<Button>()) button.Disabled = busy;
        SetWantedControls(false, busy);
    }
    public void SetWantedCombatPresentation(string message)
    {
        if (_wantedCombatPresentation is not null && GodotObject.IsInstanceValid(_wantedCombatPresentation)) _wantedCombatPresentation.Text = message;
    }
    public void ShowWantedCombatReply(WantedCombatReply reply, long selectedId, long selectedGeneration)
    {
        if (Page != "wanted-combat") return;
        var snapshot = reply.Snapshot;
        if (snapshot is null) WantedCombatStateText = "服务器战斗档案未知；角色HP、当前目标与战斗版本均未知";
        else
        {
            string player = snapshot.Player is { } known ?
                $"{_wantedActorName} · HP {known.Hp}/{known.MaxHp}\n{WantedCombatExperienceText(known)}\nNEW攻击 {known.Stats.AttackMinimum}–{known.Stats.AttackMaximumExclusive - 1} · 固定防御 {known.Stats.FixedDefense} · 百分比防御 {known.Stats.PercentDefense}%\n档案 {known.ProfileId} · {known.Provenance}\nGS地图 {known.SourceMap} · 原坐标 ({known.RawWorldX}, {known.RawWorldY})" :
                "角色战斗档案未知；HP与攻击能力未知";
            string targets = snapshot.Entities.Count == 0 ? "服务器当前未保留本人的通缉目标实体" :
                string.Join("\n", snapshot.Entities.Select(entity =>
                    $"{entity.Name} · HP {entity.Hp}/{entity.MaxHp} · {entity.Status}\n实体 {entity.EntityId} / 代次 {entity.EntityGeneration} · 源模板 {entity.TemplateId}\n" +
                    $"GS地图 {entity.SourceMap} · 原坐标 ({entity.RawWorldX}, {entity.RawWorldY})" +
                    (entity.DeadlineUtc is { } deadline ? $"\n服务器截止 {deadline.UtcDateTime:yyyy-MM-dd HH:mm:ss 'UTC'}" : "")));
            WantedCombatStateText = player + "\n\n" + targets +
                $"\n档案代次 {snapshot.ProfileGeneration} · 档案版本 {snapshot.ProfileRevision} · 战斗版本 {snapshot.CombatRevision}\nNEW配置 {snapshot.ProfileSetId} / {snapshot.ConfigurationRevision}";
        }
        string outcome = !reply.Accepted ? "未完成" : reply.Code.Length > 0 ? "已接受，后续效果未完成" : "已确认";
        WantedCombatResultText = $"服务器操作：{outcome} · {reply.Code}\n保存：{(reply.Saved ? "服务器已确认" : "未确认，请刷新实际状态")}\n{reply.Notice}";
        foreach (var entry in reply.Events.OrderBy(entry => entry.Sequence))
        {
            if (entry.Sequence <= _wantedCombatEventSequence) continue;
            _wantedCombatEventSequence = entry.Sequence;
            string detail = entry.Kind is "attack" or "miss" ? $"{entry.Actor} → {entry.Target} · {(entry.Hit ? "命中" : "未命中")} · 伤害 {entry.Damage} · HP {entry.HpBefore}→{entry.HpAfter}" :
                SourcePrefabView.PlainSourceText(GsText(entry.Text));
            _wantedCombatEventLines.Enqueue($"#{entry.Sequence} {entry.Kind}：{detail}");
            while (_wantedCombatEventLines.Count > 80) _wantedCombatEventLines.Dequeue();
        }
        WantedCombatEventsText = _wantedCombatEventLines.Count == 0 ? "暂无事件" : string.Join("\n", _wantedCombatEventLines);
        if (WantedEnvelopeProbeOnly) return;
        _wantedCombatNotice!.Text = reply.Notice; _wantedCombatState!.Text = WantedCombatStateText;
        _wantedCombatResult!.Text = WantedCombatResultText; _wantedCombatEvents!.Text = WantedCombatEventsText;
        if (_wantedCombatTargets is not null)
        {
            Ui.Clear(_wantedCombatTargets);
            foreach (var entity in snapshot?.Entities ?? [])
            {
                bool selected = entity.EntityId == selectedId && entity.EntityGeneration == selectedGeneration;
                var choice = Ui.Button((selected ? "当前 · " : "选择 · ") + entity.Name + $" ({entity.Hp}/{entity.MaxHp})", () => WantedCombatTargetSelected?.Invoke(entity.EntityId, entity.EntityGeneration));
                choice.Disabled = _wantedBusy || selected; _wantedCombatTargets.AddChild(choice);
            }
        }
        ShowWantedDialogue(reply.Dialogue, snapshot?.Entities.FirstOrDefault(entity => entity.EntityId == selectedId && entity.EntityGeneration == selectedGeneration)?.Name ?? "");
    }
    public void ResetWantedCombatEvents()
    { _wantedCombatEventLines.Clear(); _wantedCombatEventSequence = 0; WantedCombatEventsText = ""; }
    public void ResetWantedCombatUi()
    {
        CloseWantedLocally(); ResetWantedCombatEvents(); _wantedBusy = false;
        WantedCombatStateText = WantedCombatResultText = "";
        _wantedCombatState = _wantedCombatResult = _wantedCombatEvents = _wantedCombatNotice = _wantedCombatPresentation = null;
        _wantedCombatOpen = _wantedCombatAttack = _wantedCombatRefresh = null; _wantedCombatTargets = null;
    }
}
