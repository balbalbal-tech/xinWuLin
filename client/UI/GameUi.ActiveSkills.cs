using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    public event Action? ActiveSkillsOpenRequested,ActiveSkillsCloseRequested,ActiveSkillCastRequested;
    private PanelContainer? _activeSkillPanel;
    private Label? _activeSkillText,_activeSkillNotice,_activeSkillTitle,_activeSkillScope;
    private Button? _activeSkillCast;
    internal bool ActiveSkillUnsavedWarningVisible=>_activeSkillPanel?.IsVisibleInTree()==true&&_activeSkillText?.Text.Contains("尚未保存")==true&&_activeSkillCast?.Disabled==true;
    private void BindActiveSkillsHud()
    {
        if(WantedEnvelopeProbeOnly)return;
        var button=Ui.Button("罗汉拳 · 主动验证",()=>ActiveSkillsOpenRequested?.Invoke(),new Vector2(220,38));
        button.Name="ActiveSkillsOpen";_page.AddChild(button);Ui.Anchor(button,LayoutPreset.TopRight,new Vector2(-244,144),new Vector2(220,38));
        button.TooltipText="当前仅开放已准备的男性成熟隔离角色；普通学习路线未接入";
    }
    public void CloseActiveSkills()
    {
        if(_activeSkillPanel is not null&&GodotObject.IsInstanceValid(_activeSkillPanel)){_activeSkillPanel.GetParent()?.RemoveChild(_activeSkillPanel);_activeSkillPanel.QueueFree();}
        _activeSkillPanel=null;_activeSkillText=_activeSkillNotice=_activeSkillTitle=_activeSkillScope=null;_activeSkillCast=null;
    }
    // Reuse the existing skill control. Expiry only enables another explicit
    // click; it never repeats the previous input or touches presentation receipts.
    public void UpdateActiveSkillCooldown(long remainingMs,bool canCast)
    {
        if(_activeSkillCast is null||!GodotObject.IsInstanceValid(_activeSkillCast))return;
        string text=remainingMs>0?$"罗汉拳 · 冷却 {Math.Ceiling(remainingMs/100.0)/10:0.0}秒":"施放罗汉拳";
        if(_activeSkillCast.Text!=text)_activeSkillCast.Text=text;
        _activeSkillCast.Disabled=!canCast;
        _activeSkillCast.TooltipText="依据服务器冷却状态显示；到时仍由服务器确认施放";
    }
    public void ShowActiveSkills(ActiveSkillState? state,string notice,bool busy,bool ready)
    {
        if(Page!="adventure"||WantedEnvelopeProbeOnly)return;
        bool compact=OS.GetEnvironment("ACTIVE_SKILL_DEMO_ONLY")=="1";
        if(_activeSkillPanel is null||!GodotObject.IsInstanceValid(_activeSkillPanel))
        {
            _activeSkillPanel=Ui.Panel(_page,compact?new Vector2(26,18):new Vector2(26,225),compact?new Vector2(640,150):new Vector2(420,450));_activeSkillPanel.Name="ActiveSkillVerification";
            var box=Ui.Column(_activeSkillPanel,compact?4:8);_activeSkillTitle=Ui.Label("罗汉拳 · 主动验证",22,Ui.Gold);box.AddChild(_activeSkillTitle);
            _activeSkillScope=Ui.Wrap("正在读取验证范围…",15,Ui.Muted);box.AddChild(_activeSkillScope);
            _activeSkillText=Ui.Label("正在读取服务器状态…",17);_activeSkillText.Name="ActiveSkillState";box.AddChild(_activeSkillText);
            _activeSkillNotice=Ui.Wrap(notice,16);_activeSkillNotice.Name="ActiveSkillResult";box.AddChild(_activeSkillNotice);
            _activeSkillCast=Ui.Button("施放罗汉拳",()=>ActiveSkillCastRequested?.Invoke(),new Vector2(0,40));_activeSkillCast.Name="ActiveSkillCast";_activeSkillCast.Visible=!compact;box.AddChild(_activeSkillCast);
            var close=Ui.Button("关闭",()=>ActiveSkillsCloseRequested?.Invoke(),new Vector2(0,32));close.Name="ActiveSkillsClose";close.Visible=!compact;box.AddChild(close);
        }
        bool whole=state?.CompatibilityPolicy==Jianxia2.Client.SkillVisual.ActiveSkillVisualAdapter.WholeContract;
        _activeSkillTitle!.Text=whole?$"罗汉拳 · {state!.SkillLevel}级整次施放验证":"罗汉拳 · 一级首段验证";
        _activeSkillScope!.Text=whole?"男性成熟隔离角色 · 原角色动作与原怪物\n35 → 177或178 · 新增整次施放规则\nNEW临时：子段派发重播主段动作，命中复用主段效果；无独立绑定\n完整原版主动技能：0 · 普通学习未接入":"男性成熟隔离角色 · 原角色动作与原怪物\nGS35 → Unity11069 为新增兼容映射\n普通学习、177/178后续段尚未开放\n完整原版主动技能：0";
        _activeSkillScope.Text+=ProjectSettings.GetSetting(Jianxia2.Client.SkillVisual.LuohanImpactPlacement.Setting,Jianxia2.Client.SkillVisual.LuohanImpactPlacement.RawId).AsString()==Jianxia2.Client.SkillVisual.LuohanImpactPlacement.FixedId?"\n特效位置：NEW固定补偿":"\n特效位置：原始源坐标";
        _activeSkillNotice!.Text=notice;
        _activeSkillText!.Text=state is null?"尚未收到服务器状态":state.Enabled?$"怒气 {state.Gas} / {state.MaxGas}\n目标气血 {state.Target?.Hp} / {state.Target?.MaxHp}\n{(state.Target?.Lifecycle=="despawned"?"目标已离场":state.Target?.Lifecycle=="dead"?"目标已击倒":state.PendingCastId.Length>0?"施法中…":"目标存活")} · {(state.Target?.FetterCount>0?"定身":"无定身")}\n服务器事件 {state.LastEventId}\n{(state.Saved?"已保存":"尚未保存 · 等待恢复")}":"验证角色未准备\n"+state.Code;
        if(compact&&state is{Enabled:true})
        {
            string placement=ProjectSettings.GetSetting(Jianxia2.Client.SkillVisual.LuohanImpactPlacement.Setting,Jianxia2.Client.SkillVisual.LuohanImpactPlacement.RawId).AsString()==Jianxia2.Client.SkillVisual.LuohanImpactPlacement.FixedId?"NEW固定补偿":"原始源坐标";
            _activeSkillScope.Text=(whole?"NEW临时子段重播主段动作并复用命中特效；原子招绑定未恢复":"NEW首段兼容映射 · 177/178未开放")+"\n"+placement+" · 完整原版主动技能：0";
            _activeSkillText.Text=$"怒气 {state.Gas}/{state.MaxGas} · 目标气血 {state.Target?.Hp}/{state.Target?.MaxHp} · "+(state.Target?.Lifecycle=="dead"?"已击倒":state.Target?.Lifecycle=="despawned"?"已离场":state.PendingCastId.Length>0?"施法中":"待施放")+(state.Saved?"":" · 尚未保存");
            _activeSkillNotice.Visible=false;
        }
        _activeSkillCast!.Disabled=busy||!ready||state is not{Enabled:true,IsolatedQaProfile:true,Saved:true,Target.Lifecycle:"alive"}||state.PendingCastId.Length>0;
    }
}
