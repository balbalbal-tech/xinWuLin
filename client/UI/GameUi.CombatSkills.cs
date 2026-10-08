using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    public event Action? CombatSkillsOpenRequested,CombatSkillsCloseRequested;
    public event Action<ushort>? CombatSkillCommandRequested;
    private PanelContainer? _combatPanel;
    private Label? _combatText,_combatNotice;
    private readonly Dictionary<ushort,Button> _combatButtons=[];
    private void BindCombatSkillsHud()
    {
        if(WantedEnvelopeProbeOnly)return;
        var button=Ui.Button("1228 · 隔离验证",()=>CombatSkillsOpenRequested?.Invoke(),new Vector2(220,38));
        button.Name="CombatSkillsOpen";_page.AddChild(button);Ui.Anchor(button,LayoutPreset.TopRight,new Vector2(-244,100),new Vector2(220,38));
        button.TooltipText="新增隔离 QA 入口；原教师世界绑定尚未完成";
    }
    public void CloseCombatSkills()
    {
        if(_combatPanel is not null && GodotObject.IsInstanceValid(_combatPanel)){_combatPanel.GetParent()?.RemoveChild(_combatPanel);_combatPanel.QueueFree();}
        _combatPanel=null;_combatText=_combatNotice=null;_combatButtons.Clear();
    }
    public void ShowCombatSkills(CombatSkillState? s,string message,bool busy)
    {
        if(Page!="adventure"||WantedEnvelopeProbeOnly)return;
        if(_combatPanel is null || !GodotObject.IsInstanceValid(_combatPanel))
        {
            _combatPanel=Ui.Panel(_page,new Vector2(710,154),new Vector2(690,520));_combatPanel.Name="CombatSkillsVerification";
            var box=Ui.Column(_combatPanel,8);box.AddChild(Ui.Label("1228 · 隔离技能验证",24,Ui.Gold));
            box.AddChild(Ui.Wrap("新增 QA 入口 · 原教师世界绑定未完成\n原被动技能无施法动作 / 释放特效；不添加替代特效",16,Ui.Muted));
            _combatText=Ui.Label("正在连接…",18);_combatText.Name="CombatSkillState";box.AddChild(_combatText);
            _combatNotice=Ui.Wrap(message,16);_combatNotice.Name="CombatSkillResult";box.AddChild(_combatNotice);
            var row=Ui.Row(box);
            foreach(var (op,label,name) in new[]{(CombatSkillOp.LearnOrUpgrade,"学习 / 升级","CombatSkillLearn"),(CombatSkillOp.Suspend,"暂停效果（QA）","CombatSkillSuspend"),(CombatSkillOp.Resume,"恢复效果（QA）","CombatSkillResume"),(CombatSkillOp.Remove,"移除技能（QA）","CombatSkillRemove")})
            {var button=Ui.Button(label,()=>CombatSkillCommandRequested?.Invoke(op),new Vector2(0,36));button.Name=name;button.AddThemeFontSizeOverride("font_size",15);row.AddChild(button);_combatButtons.Add(op,button);}
            var close=Ui.Button("关闭验证窗口",()=>CombatSkillsCloseRequested?.Invoke(),new Vector2(0,34));close.Name="CombatSkillsClose";box.AddChild(close);
        }
        _combatNotice!.Text=message;
        if(s is null)_combatText!.Text="尚未收到服务器状态";
        else
        {
            var learned=s.Learned.FirstOrDefault(x=>x.Id==1228);var q=s.Quote;
            _combatText!.Text=$"角色 {s.CharacterId} / 代际 {s.Generation} · 版本 {s.Revision}\n"+
                $"生命 {s.Hp} / {s.MaxHp} · 共享帧 {s.SharedFrame}\n"+
                $"1228 基础 / 有效等级：{learned?.BaseLevel??0} / {learned?.EffectiveLevel??0}\n"+
                $"被动记录：{(s.PassiveActive?"激活":"无 / 已暂停")} · 效果开关：{(s.EffectsEnabled?"开":"关")}\n"+
                $"回复贡献：{s.PointContribution} 点 + {s.PercentContribution}%\n"+
                $"最近回复帧 {s.LastHealFrame}：{s.LastHealBefore} → {s.LastHealAfter}\n"+
                $"角色等级 {s.PlayerLevel} · 门派 / 路线 {s.Sect} / {s.Route}\n"+
                $"经验 {s.Experience} · 铜钱 {s.Cash?.ToString()??"未知"}\n"+
                (q is null?"学习报价未开放":$"下级 {q.NextLevel} · 要求等级 {q.RequiredPlayerLevel}\n消耗经验 {q.ExperienceCost} / 铜钱 {q.CashCost}\n声望显示 {q.DisplayReputation}（{(q.ReputationEnforced?"检查":"原版不检查")}） · {q.Code}")+"\n"+
                (s.Enabled?"OracleFixture · 隔离验证存档":"技能验证未启用："+s.Code);
        }
        foreach(var (op,button) in _combatButtons)
            button.Disabled=busy||s is not {Enabled:true,IsolatedQaProfile:true,Saved:true}||op==CombatSkillOp.LearnOrUpgrade&&s.Quote?.CanLearn!=true||op!=CombatSkillOp.LearnOrUpgrade&&s.Learned.All(x=>x.Id!=1228);
    }
}
