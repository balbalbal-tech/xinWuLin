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
    private OptionButton? _combatTestSlotsDestination;
    private Button? _combatTestTransferButton;
    private Action? _combatTestTransferAction;
    private long _combatTestSlotsView;
    private void AddCombatTestSlotManager(Control parent,SourcePrefabView panel)
    {
        var picker=new OptionButton{Name="CombatTestLocalSlotPicker",TooltipText="NEW会话快捷槽；不保存为原版技能装配"};
        for(int i=0;i<CombatTestSkillBook.SlotCount;i++)picker.AddItem("快捷槽"+(i+1),i);
        var status=new Label{Name="CombatTestLocalSlotStatus",CustomMinimumSize=new Vector2(320,0),AutowrapMode=TextServer.AutowrapMode.WordSmart,MouseFilter=MouseFilterEnum.Ignore};
        var clear=new Button{Name="CombatTestLocalSlotUnbind",Text="解除本地绑定",Disabled=true};
        var destination=new OptionButton{Name="CombatTestLocalSlotDestination",TooltipText="目的快捷槽；空槽移动，占用槽互换"};
        for(int i=0;i<CombatTestSkillBook.SlotCount;i++)destination.AddItem("移至/互换快捷槽"+(i+1),i);
        var transfer=new Button{Name="CombatTestLocalSlotTransfer",Text="移动 / 互换",Disabled=true};
        parent.AddChild(picker);parent.AddChild(destination);parent.AddChild(transfer);parent.AddChild(status);parent.AddChild(clear);
        _combatTestSlotsDestination=destination;_combatTestTransferButton=transfer;destination.Select(1);
        destination.ItemSelected+=_=>{if(ReferenceEquals(_combatTestSlotsPanel,panel)&&CombatTestPanelCurrent(panel))RefreshCombatTestSlotManager();};
        _combatTestSlotsPanel=panel;_combatTestSlotsPicker=picker;_combatTestSlotsStatus=status;_combatTestUnbindButton=clear;
        picker.Select(0);picker.ItemSelected+=_=>{if(ReferenceEquals(_combatTestSlotsPanel,panel)&&CombatTestPanelCurrent(panel))RefreshCombatTestSlotManager();};
        panel.TreeExiting+=()=>
        {
            if(!ReferenceEquals(_combatTestSlotsPanel,panel))return;
            if(_combatTestUnbindAction is{} action)clear.Pressed-=action;
            if(_combatTestTransferAction is{} move)transfer.Pressed-=move;
            _combatTestSlotsView++;_combatTestSlotsDestination=null;_combatTestTransferButton=null;_combatTestTransferAction=null;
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
        long view=++_combatTestSlotsView;
        if(_combatTestTransferButton is{} oldButton&&GodotObject.IsInstanceValid(oldButton)&&_combatTestTransferAction is{} oldMove)oldButton.Pressed-=oldMove;
        _combatTestTransferAction=null;
        if(_combatTestUnbindAction is{} old)button.Pressed-=old;_combatTestUnbindAction=null;
        for(int i=0;i<CombatTestSkillBook.SlotCount;i++)
        {
            var b=_combatTestSkillBook.Bindings[i];var skill=b is null?null:_combatTestSkillBook.Skill(b.SkillId);
            string content=b is null?"未绑定":(skill?.Name??("技能#"+b.SkillId))+" "+b.Level+"级";
            picker.SetItemText(i,"快捷槽"+(i+1)+" · "+content);
            // Show the existing local destination binding before moving/swapping;
            // this label does not query skills or alter the captured Transfer gate.
            if(_combatTestSlotsDestination is{} targetPicker&&GodotObject.IsInstanceValid(targetPicker))
            {
                var elements=new System.Globalization.StringInfo(content);
                string visible=elements.LengthInTextElements>32?elements.SubstringByTextElements(0,32)+"…":content;
                targetPicker.SetItemText(i,"移至/互换快捷槽"+(i+1)+" · "+visible);
                targetPicker.GetPopup().SetItemTooltip(i,content);
            }
        }
        int index=picker.Selected;long epoch=_combatTestSkillBook.Epoch;
        var binding=index>=0&&index<CombatTestSkillBook.SlotCount?_combatTestSkillBook.Bindings[index]:null;
        picker.Disabled=!CombatTestSkillsAvailable;button.Disabled=!CombatTestSkillsAvailable||binding is null;
        status.Text=!CombatTestSkillsAvailable?"等待当前角色技能同步；快捷槽不可更改。":
            "仅修改本会话快捷槽。空目的槽为移动，占用槽为互换；不会取消或重发已发施放。";
        if(_combatTestSlotsDestination is{} destination&&GodotObject.IsInstanceValid(destination)&&
            _combatTestTransferButton is{} transfer&&GodotObject.IsInstanceValid(transfer))
        {
            int to=destination.Selected;long revision=_combatTestSkillBook.BindingRevision;
            var target=to>=0&&to<CombatTestSkillBook.SlotCount?_combatTestSkillBook.Bindings[to]:null;
            destination.Disabled=!CombatTestSkillsAvailable;
            transfer.Disabled=!CombatTestSkillsAvailable||binding is null||to<0||to>=CombatTestSkillBook.SlotCount||to==index;
            transfer.Text=target is null?"移动到空槽":"互换两个快捷槽";
            if(!transfer.Disabled&&binding is not null)
            {
                Action move=()=>
                {
                    if(_combatTestSlotsView!=view||!ReferenceEquals(_combatTestSlotsPanel,panel)||!CombatTestPanelEpoch(panel,epoch)||
                        !ReferenceEquals(_combatTestSlotsDestination,destination)||!ReferenceEquals(_combatTestTransferButton,transfer)||
                        picker.Selected!=index||destination.Selected!=to||!transfer.IsVisibleInTree()||transfer.Disabled||
                        !_combatTestSkillBook.Transfer(index,to,epoch,revision,binding,target))return;
                    RefreshCombatTestSkillsHud();
                };
                _combatTestTransferAction=move;transfer.Pressed+=move;
            }
        }
        if(button.Disabled||binding is null)return;
        Action clear=()=>
        {
            if(_combatTestSlotsView!=view||!ReferenceEquals(_combatTestSlotsPanel,panel)||!CombatTestPanelEpoch(panel,epoch)||
                !ReferenceEquals(_combatTestSlotsPicker,picker)||!ReferenceEquals(_combatTestUnbindButton,button)||
                picker.Selected!=index||!button.IsVisibleInTree()||button.Disabled||
                !_combatTestSkillBook.Unbind(index,epoch,binding))return;
            RefreshCombatTestSkillsHud();
        };
        _combatTestUnbindAction=clear;button.Pressed+=clear;
    }
}
