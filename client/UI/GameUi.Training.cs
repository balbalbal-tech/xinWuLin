using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? TrainingEnterRequested, TrainingStartRequested, TrainingStrikeRequested, TrainingReturnRequested;
    private Label? _trainingProfile, _trainingRound, _trainingHp, _trainingExchange, _trainingReplay, _trainingPresentation;
    private Button? _trainingAttack, _trainingStart;
    public string TrainingHpText => _trainingHp?.Text ?? "";
    public string TrainingRoundText => _trainingRound?.Text ?? "";
    public string TrainingExchangeText => _trainingExchange?.Text ?? "";
    public void ShowTraining()
    {
        ResetBusinessUi(); Page = "training"; Ui.Clear(_page); _sourceLogin = null; _self = null; _snapshot = null;
        var panel = Ui.Panel(_page, new(20, 20), new(460, 860)); var left = Ui.Column(panel, 8); left.AddThemeConstantOverride("separation", 8);
        left.AddChild(Ui.Label("NEW · 双人训练回放", 26, Ui.Gold));
        left.AddChild(Ui.Wrap("两者均为NEW测试外观，使用原player_unity_1011素材，不表示账号装备或原NPC。", 17, Ui.Muted));
        var profileScroll = new ScrollContainer { Name = "TrainingProfileScroll", CustomMinimumSize = new(0, 280), SizeFlagsVertical = SizeFlags.ExpandFill, HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled }; left.AddChild(profileScroll);
        _trainingProfile = Ui.Wrap("正在读取服务器固定测试档案…", 16); _trainingProfile.CustomMinimumSize = new(388, 0); _trainingProfile.Name = "TrainingProfile"; profileScroll.AddChild(_trainingProfile);
        left.AddChild(Ui.Wrap("HP归零仅结束训练。无原GS击杀、任务、掉落或移动。", 17, Ui.Gold));
        _trainingStart = Ui.Button("开始 / 重开训练", () => TrainingStartRequested?.Invoke()); _trainingStart.Name = "TrainingRestart"; left.AddChild(_trainingStart);
        _trainingAttack = Ui.Button("攻击 · 双方各出手一次", () => TrainingStrikeRequested?.Invoke()); _trainingAttack.Name = "TrainingAttack"; left.AddChild(_trainingAttack);
        var back = Ui.Button("返回原业务场景", () => TrainingReturnRequested?.Invoke()); back.Name = "TrainingReturn"; left.AddChild(back);
        var logout = Ui.Button("退出登录", () => Logout?.Invoke()); logout.Name = "TrainingLogout"; left.AddChild(logout);
        _status = Ui.Wrap("", 17, Ui.Gold); _status.Name = "TrainingStatus"; left.AddChild(_status);
        var top = Ui.Panel(_page, new(500, 20), new(916, 154)); var summary = Ui.Column(top, 4);
        _trainingRound = Ui.Label("尚未读取训练轮次", 22, Ui.Gold); _trainingRound.Name = "TrainingRound"; summary.AddChild(_trainingRound);
        _trainingHp = Ui.Label("服务器当前HP：等待确认", 22); _trainingHp.Name = "TrainingHp"; summary.AddChild(_trainingHp);
        _trainingPresentation = Ui.Wrap("NEW训练地板与展示位置，不是GS地图或坐标", 16, Ui.Muted); _trainingPresentation.Name = "TrainingPresentation"; summary.AddChild(_trainingPresentation);
        var bottom = Ui.Panel(_page, new(500, 672), new(916, 208)); var feedback = Ui.Column(bottom, 4);
        _trainingReplay = Ui.Wrap("动作仅顺序回放已结算结果；服务器当前HP立即显示，不由动画扣减", 17, Ui.Gold); _trainingReplay.Name = "TrainingReplay"; feedback.AddChild(_trainingReplay);
        _trainingExchange = Ui.Wrap("等待开始训练", 17); _trainingExchange.Name = "TrainingExchange"; feedback.AddChild(_trainingExchange);
        SetTrainingControls(false, false, false);
    }
    public void SetTrainingPresentation(string message)
    { if (Page == "training" && _trainingPresentation is not null) _trainingPresentation.Text = message; }
    public void SetTrainingReplay(string message)
    { if (Page == "training" && _trainingReplay is not null) _trainingReplay.Text = message; }
    public void SetTrainingControls(bool canStart, bool canStrike, bool busy)
    {
        if (Page != "training") return;
        if (_trainingStart is not null) _trainingStart.Disabled = busy || !canStart;
        if (_trainingAttack is not null) _trainingAttack.Disabled = busy || !canStrike;
    }
    public void ShowTrainingReply(TrainingReply reply)
    {
        if (Page != "training") return;
        static string Fighter(string name, TrainingFighterProfile p) => $"{name}：HP {p.MaximumHp} · 攻击 [{p.AttackMinimum},{p.AttackMaximumExclusive})\n命中 {p.Hit} / 闪避 {p.Dodge}\n固定防御 {p.FixedDefense} / 百分比防御 {p.PercentDefense}% / 穿透 {p.PenetrationPercent}%";
        var p = reply.Profile;
        _trainingProfile!.Text = $"固定测试档案：{p.Id}\n{Fighter("本人", p.Player)}\n{Fighter("镜像", p.Mirror)}\n上限 {p.MaximumTurns} 回合\n{p.TurnOrder}\n{p.Randomness}\nNEW固定算式条件：X=100；双方五行索引0→0，系数100%；会心概率0（命中后仍消费draw）；天命1000/1000；caller/group修饰0；无特殊状态。\n{p.Notice}";
        var round = reply.Round;
        if (!reply.Accepted)
            SetTrainingReplay("训练请求未接受；请查看服务器状态与提示");
        else if (reply.RequestOpcode != TrainingOp.Strike)
            SetTrainingReplay(round is null ? "训练尚未开始，请点击开始训练" : round.Status == "active" ? "训练状态已同步，等待下一次出手" : round.Status is "player_won" or "mirror_won" or "turn_limit" ? "训练已结束，可重开训练" : "训练状态已同步，请查看轮次状态");
        string State(string status) => status switch { "active" => "进行中", "player_won" => "本人训练获胜", "mirror_won" => "镜像训练获胜", "turn_limit" => "已达回合上限", _ => "未知状态：" + status };
        _trainingRound!.Text = round is null ? "尚未开始 · 点击开始训练" : $"第 {round.Turn} 回合 · {State(round.Status)} · 版本 {round.Revision}";
        _trainingHp!.Text = round is null ? "服务器当前HP：尚无训练轮次" : $"服务器当前HP    本人 {round.PlayerHp}/{p.Player.MaximumHp}    镜像 {round.MirrorHp}/{p.Mirror.MaximumHp}";
        _trainingExchange!.Text = round?.LastExchange.Count > 0 ? string.Join("\n", round.LastExchange.Select(hit =>
            $"{(hit.Attacker == 1 ? "本人" : "镜像")} → {(hit.Attacker == 1 ? "镜像" : "本人")}：{(hit.Hit ? "命中" : "未命中")} · 伤害 {hit.Damage} · HP {hit.HpBefore}→{hit.HpAfter}\n攻击抽值 {(hit.Hit ? hit.AttackValue.ToString() : "未取样")} · 命中率 {hit.HitChance}% / 抽值 {hit.HitDraw} · 会心 {(hit.CriticalDraw < 0 ? "未计算" : hit.Critical ? "是" : "否")} / 抽值 {(hit.CriticalDraw < 0 ? "未取样" : hit.CriticalDraw.ToString())}")) : "本轮尚无出手；所有数值与随机结果由服务器提供";
        SetStatus(reply.Accepted ? (reply.Saved ? "训练状态已同步并保存" : "训练状态已同步；保存尚未确认") : "训练请求未接受：" + reply.Code, !reply.Accepted || !reply.Saved);
    }
}
