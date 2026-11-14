using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _combatTestSlotsPanel;
    private OptionButton? _combatTestSlotsPicker;
    private Button? _combatTestUnbindButton;
    private Label? _combatTestSlotsStatus;
    private Action? _combatTestUnbindAction;
    private void AddCombatTestSlotManager(Control parent,SourcePrefabView panel)
    {
        var picker=new OptionButton{Name="CombatTestLocalSlotPicker",TooltipText="NEW会话快捷槽；不保存为原版技能装配"};
        for(int i=0;i<CombatTestSkillBook.SlotCount;i++)picker.AddItem("快捷槽"+(i+1),i);
        var status=new Label{Name="CombatTestLocalSlotStatus",CustomMinimumSize=new Vector2(320,0),AutowrapMode=TextServer.AutowrapMode.WordSmart,MouseFilter=MouseFilterEnum.Ignore};
        var clear=new Button{Name="CombatTestLocalSlotUnbind",Text="解除本地绑定",Disabled=true};
        parent.AddChild(picker);parent.AddChild(status);parent.AddChild(clear);
        _combatTestSlotsPanel=panel;_combatTestSlotsPicker=picker;_combatTestSlotsStatus=status;_combatTestUnbindButton=clear;
        picker.Select(0);picker.ItemSelected+=_=>{if(ReferenceEquals(_combatTestSlotsPanel,panel)&&CombatTestPanelCurrent(panel))RefreshCombatTestSlotManager();};
        panel.TreeExiting+=()=>
        {
            if(!ReferenceEquals(_combatTestSlotsPanel,panel))return;
            if(_combatTestUnbindAction is{} action)clear.Pressed-=action;
            _combatTestSlotsPanel=null;_combatTestSlotsPicker=null;_combatTestSlotsStatus=null;_combatTestUnbindButton=null;_combatTestUnbindAction=null;
        };
        RefreshCombatTestSlotManager();
    }
    private void RefreshCombatTestSlotManager()
    {
        if(_combatTestSlotsPanel is not{} panel||!CombatTestPanelCurrent(panel)||
            _combatTestSlotsPicker is not{} picker||!GodotObject.IsInstanceValid(picker)||
            _combatTestSlotsStatus is not{} status||!GodotObject.IsInstanceValid(status)||
            _combatTestUnbindButton is not{} button||!GodotObject.IsInstanceValid(button))return;
        if(_combatTestUnbindAction is{} old)button.Pressed-=old;_combatTestUnbindAction=null;
        for(int i=0;i<CombatTestSkillBook.SlotCount;i++)
        {
            var b=_combatTestSkillBook.Bindings[i];var skill=b is null?null:_combatTestSkillBook.Skill(b.SkillId);
            picker.SetItemText(i,"快捷槽"+(i+1)+" · "+(b is null?"未绑定":(skill?.Name??("技能#"+b.SkillId))+" "+b.Level+"级"));
        }
        int index=picker.Selected;long epoch=_combatTestSkillBook.Epoch;
        var binding=index>=0&&index<CombatTestSkillBook.SlotCount?_combatTestSkillBook.Bindings[index]:null;
        picker.Disabled=!CombatTestSkillsAvailable;button.Disabled=!CombatTestSkillsAvailable||binding is null;
        status.Text=!CombatTestSkillsAvailable?"等待当前角色技能同步；快捷槽不可更改。":
            "仅修改本会话快捷槽，不遗忘技能、不取消已发操作。替换：从原技能列表选择技能、等级，再选择此槽。";
        if(button.Disabled||binding is null)return;
        Action clear=()=>
        {
            if(!ReferenceEquals(_combatTestSlotsPanel,panel)||!CombatTestPanelEpoch(panel,epoch)||
                !ReferenceEquals(_combatTestSlotsPicker,picker)||!ReferenceEquals(_combatTestUnbindButton,button)||
                picker.Selected!=index||!button.IsVisibleInTree()||button.Disabled||
                !_combatTestSkillBook.Unbind(index,epoch,binding))return;
            RefreshCombatTestSkillsHud();
        };
        _combatTestUnbindAction=clear;button.Pressed+=clear;
    }
}
