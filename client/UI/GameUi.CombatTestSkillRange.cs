using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action<int,int>? CombatTestSkillRangeRequested;
    public Func<int,int,(string Text,bool CanQuery)>? CombatTestSkillRangeView { get; set; }
    private Label? _combatTestRangeText;
    private Button? _combatTestRangeButton;
    private SourcePrefabView? _combatTestRangePanel;
    private int _combatTestRangeSkill,_combatTestRangeLevel;
    private void AddCombatTestSkillRangeControls(Control parent,SourcePrefabView panel)
    {
        var text=new Label{Name="CombatTestSkillRangeStatus",CustomMinimumSize=new Vector2(320,0),
            AutowrapMode=TextServer.AutowrapMode.WordSmart,MouseFilter=MouseFilterEnum.Ignore,Visible=false};
        var button=new Button{Name="CombatTestSkillRangeQuery",Text="只读查询技能范围",Disabled=true,Visible=false};
        parent.AddChild(text);parent.AddChild(button);
        _combatTestRangePanel=panel;_combatTestRangeText=text;_combatTestRangeButton=button;
        _combatTestRangeSkill=_combatTestRangeLevel=0;
        button.Pressed+=()=>
        {
            if(!ReferenceEquals(_combatTestRangePanel,panel) || !CombatTestPanelCurrent(panel) ||
                !button.IsVisibleInTree() || button.Disabled || !CombatTestSkillsAvailable)return;
            int skill=_combatTestRangeSkill,level=_combatTestRangeLevel;
            if(CombatTestSkillRangeView?.Invoke(skill,level).CanQuery==true)CombatTestSkillRangeRequested?.Invoke(skill,level);
            RefreshCombatTestSkillRange();
        };
        panel.TreeExiting+=()=>
        {
            if(!ReferenceEquals(_combatTestRangePanel,panel))return;
            _combatTestRangePanel=null;_combatTestRangeText=null;_combatTestRangeButton=null;
            _combatTestRangeSkill=_combatTestRangeLevel=0;
        };
    }
    private void SelectCombatTestSkillRange(CombatTestSkillView? skill,int level=0)
    {
        _combatTestRangeSkill=skill is {Passive:false}?skill.SkillId:0;
        _combatTestRangeLevel=skill is null?0:level>0?level:skill.Level;
        RefreshCombatTestSkillRange();
    }
    public void RefreshCombatTestSkillRange()
    {
        if(_combatTestRangePanel is not {} panel || !CombatTestPanelCurrent(panel) ||
            _combatTestRangeText is not {} text || !GodotObject.IsInstanceValid(text) ||
            _combatTestRangeButton is not {} button || !GodotObject.IsInstanceValid(button))return;
        bool visible=_combatTestRangeSkill>0 && _combatTestRangeLevel>0;
        text.Visible=button.Visible=visible;if(!visible){button.Disabled=true;return;}
        var view=CombatTestSkillsAvailable?CombatTestSkillRangeView?.Invoke(_combatTestRangeSkill,_combatTestRangeLevel):null;
        text.Text=view?.Text??"等待当前角色技能同步；范围未确认。";
        button.Disabled=view?.CanQuery!=true;
    }
}
