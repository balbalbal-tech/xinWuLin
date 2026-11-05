using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

// NEW read-only presentation of the server's admitted test-world description.
// This never predicts a respawn, rewrites the rules, or sends an operation.
public partial class GameUi
{
    private Button? _combatRulesButton;
    private PopupPanel? _combatRulesPopup;
    private RichTextLabel? _combatRulesText;
    private CombatTestState? _combatRulesState;
    private Control? _combatRulesOwner;
    private long _combatRulesEpoch;
    private bool CombatTestRulesCurrent(CombatTestState? state) =>
        Page=="adventure"&&!ModalOpen&&state is {Enabled:true,Map:105,Combat:{Differences.Length:>0 and <=4096}}&&
        ReferenceEquals(state,_combatStatusState)&&state.CharacterId==_combatStatusOwner&&state.Generation==_combatStatusGeneration&&
        state.ActorRevision>=_combatStatusActorRevision&&state.PlayerRevision>=_combatStatusPlayerRevision&&
        _combatTestReturnRoot is{} root&&GodotObject.IsInstanceValid(root)&&root.IsInsideTree()&&!root.IsQueuedForDeletion();

    public void UpdateCombatTestRules(CombatTestState? state,bool snapshotCurrent)
    {
        // The caller supplies the existing full Saved/session/map/recovery gate.
        // UI status identity alone would still allow an old view during recovery.
        if(!snapshotCurrent||!CombatTestRulesCurrent(state)){ResetCombatTestRules();return;}
        var root=_combatTestReturnRoot!;
        if(_combatRulesState is{} old&&(old.CharacterId!=state!.CharacterId||old.Generation!=state.Generation||old.Combat?.Epoch!=state.Combat?.Epoch))ResetCombatTestRules();
        _combatRulesState=state;
        if(_combatRulesButton is null||!GodotObject.IsInstanceValid(_combatRulesButton)||!ReferenceEquals(root,_combatRulesOwner))
        {
            ResetCombatTestRules();_combatRulesState=state;_combatRulesOwner=root;long epoch=++_combatRulesEpoch;
            var button=Ui.Button("测试规则（只读）",()=>
            {
                if(epoch!=_combatRulesEpoch||!ReferenceEquals(root,_combatRulesOwner)||!CombatTestRulesCurrent(_combatRulesState))return;
                if(_combatRulesPopup is{} popup&&GodotObject.IsInstanceValid(popup))
                {if(popup.Visible)popup.Hide();else popup.PopupCenteredClamped(new Vector2I(560,320),.8f);}
            },new Vector2(232,34));
            button.Name="CombatTestRules";button.Position=new(0,50);button.Size=new(232,34);button.FocusMode=FocusModeEnum.None;
            button.TooltipText="查看当前服务器已保存的测试规则与原版差异。";root.AddChild(button);_combatRulesButton=button;
            var popup=new PopupPanel{Name="CombatTestRulesPopup",Title="测试规则（只读）",Size=new(560,320),Theme=Theme};
            root.AddChild(popup);_combatRulesPopup=popup;
            var column=new VBoxContainer();popup.AddChild(column);
            column.AddChild(Ui.Label("服务器已保存的测试规则与原版差异",18,Ui.Gold));
            var text=new RichTextLabel{Name="CombatTestRulesText",BbcodeEnabled=false,FitContent=false,ScrollActive=true,
                SelectionEnabled=true,ContextMenuEnabled=false,SizeFlagsVertical=SizeFlags.ExpandFill,CustomMinimumSize=new(240,120)};
            column.AddChild(text);_combatRulesText=text;
            var close=Ui.Button("关闭说明",()=>
            {if(epoch==_combatRulesEpoch&&ReferenceEquals(popup,_combatRulesPopup)&&GodotObject.IsInstanceValid(popup))popup.Hide();},new Vector2(0,34));
            close.Name="CombatTestRulesClose";close.FocusMode=FocusModeEnum.None;column.AddChild(close);
        }
        string description=state!.Combat!.Differences;
        if(_combatRulesText!.Text!=description){_combatRulesText.Text=description;_combatRulesText.ScrollToLine(0);}
    }
    private void ResetCombatTestRules()
    {
        _combatRulesEpoch++;_combatRulesState=null;_combatRulesOwner=null;
        if(_combatRulesPopup is{} popup&&GodotObject.IsInstanceValid(popup)){popup.Hide();popup.QueueFree();}
        if(_combatRulesButton is{} button&&GodotObject.IsInstanceValid(button)){button.Visible=false;button.Disabled=true;button.QueueFree();}
        _combatRulesPopup=null;_combatRulesButton=null;_combatRulesText=null;
    }
}
