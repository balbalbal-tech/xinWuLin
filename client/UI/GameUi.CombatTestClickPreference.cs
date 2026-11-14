using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    private readonly CombatTestClickPreference _combatTestClickPreference=new();
    public Func<string>? CombatTestClickPreferenceContext {get;set;}
    public CombatTestSkillBinding? CombatTestClickPreference=>_combatTestClickPreference.Current(_combatTestSkillBook,CombatTestClickPreferenceContext?.Invoke()??"");
    private SourcePrefabView? _clickPreferencePanel;
    private Button? _clickPreferenceSet,_clickPreferenceAuto;
    private Label? _clickPreferenceStatus;
    private Action? _clickPreferenceSetAction,_clickPreferenceAutoAction;
    private void AddCombatTestClickPreference(Control parent,SourcePrefabView panel)
    {
        var label=new Label{Name="CombatTestClickPreferenceStatus",AutowrapMode=TextServer.AutowrapMode.WordSmart};
        var set=new Button{Name="CombatTestClickPreferenceSet",Text="设为点击攻击技能",Disabled=true};
        var auto=new Button{Name="CombatTestClickPreferenceAuto",Text="恢复自动选择",Disabled=true};
        parent.AddChild(label);parent.AddChild(set);parent.AddChild(auto);
        _clickPreferencePanel=panel;_clickPreferenceStatus=label;_clickPreferenceSet=set;_clickPreferenceAuto=auto;
        panel.TreeExiting+=()=>
        {
            if(!ReferenceEquals(_clickPreferencePanel,panel))return;
            if(_clickPreferenceSetAction is{} a)set.Pressed-=a;if(_clickPreferenceAutoAction is{} b)auto.Pressed-=b;
            _clickPreferencePanel=null;_clickPreferenceStatus=null;_clickPreferenceSet=null;_clickPreferenceAuto=null;
            _clickPreferenceSetAction=null;_clickPreferenceAutoAction=null;
        };
    }
    private void RefreshCombatTestClickPreference(SourcePrefabView panel,CombatTestSkillView? skill,int level,long epoch,long view)
    {
        if(!ReferenceEquals(_clickPreferencePanel,panel)||_clickPreferenceSet is not{} set||_clickPreferenceAuto is not{} auto||
            _clickPreferenceStatus is not{} label||!GodotObject.IsInstanceValid(set)||!GodotObject.IsInstanceValid(auto)||!GodotObject.IsInstanceValid(label))return;
        if(_clickPreferenceSetAction is{} a)set.Pressed-=a;if(_clickPreferenceAutoAction is{} b)auto.Pressed-=b;
        _clickPreferenceSetAction=null;_clickPreferenceAutoAction=null;
        var current=CombatTestClickPreference;string context=CombatTestClickPreferenceContext?.Invoke()??"";
        label.Text=current is null?"点击攻击：自动选择相容快捷槽/已学技能。":"点击攻击："+(_combatTestSkillBook.Skill(current.SkillId)?.Name??("GS"+current.SkillId))+" "+current.Level+"级；只影响下次再次点击已选目标，不改变已发施放或快捷槽。";
        set.Disabled=string.IsNullOrEmpty(context)||!CombatTestSkillsAvailable||!CombatTestLearnedDirectory.CanCastAtCurrentTarget(skill,level);
        auto.Disabled=!CombatTestSkillsAvailable||current is null;
        bool Valid(Button button)=>ReferenceEquals(_clickPreferencePanel,panel)&&CombatTestPanelEpoch(panel,epoch)&&
            _combatTestDirectoryView==view&&context==(CombatTestClickPreferenceContext?.Invoke()??"")&&button.IsVisibleInTree()&&!button.Disabled;
        if(!set.Disabled&&skill is not null)
        {
            Action choose=()=>{if(!Valid(set)||!ReferenceEquals(_clickPreferenceSet,set)||!_combatTestClickPreference.Set(_combatTestSkillBook,epoch,skill,level,context))return;RefreshCombatTestLearnedDirectory();};
            _clickPreferenceSetAction=choose;set.Pressed+=choose;
        }
        if(!auto.Disabled)
        {
            Action clear=()=>{if(!Valid(auto)||!ReferenceEquals(_clickPreferenceAuto,auto)||!ReferenceEquals(CombatTestClickPreference,current))return;_combatTestClickPreference.Clear();RefreshCombatTestLearnedDirectory();};
            _clickPreferenceAutoAction=clear;auto.Pressed+=clear;
        }
    }
}
