using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? CombatTestReturnRequested;
    private Control? _combatTestReturnRoot;
    private Button? _combatTestReturnButton;
    private long _combatTestReturnUiEpoch;
    public void UpdateCombatTestReturn(CombatTestState? state,bool canReturn,bool commandPending,string reason)
    {
        if(Page!="adventure"||state is not{Enabled:true,Map:105}){ResetCombatTestReturn();return;}
        if(_combatTestReturnRoot is null||!GodotObject.IsInstanceValid(_combatTestReturnRoot)||!_combatTestReturnRoot.IsInsideTree())
        {
            ResetCombatTestReturn();long epoch=++_combatTestReturnUiEpoch;
            var root=new Control{Name="CombatTestReturnRoot",MouseFilter=MouseFilterEnum.Ignore};_page.AddChild(root);
            Ui.Anchor(root,LayoutPreset.TopRight,new Vector2(-244,68),new Vector2(232,44));
            var button=Ui.Button("返回泉州",()=>{
                if(epoch==_combatTestReturnUiEpoch&&ReferenceEquals(root,_combatTestReturnRoot)&&
                    Page=="adventure"&&root.IsInsideTree()&&_combatTestReturnButton is{Disabled:false})
                    CombatTestReturnRequested?.Invoke();
            });button.Name="CombatTestReturn";root.AddChild(button);Ui.Fill(button);
            _combatTestReturnRoot=root;_combatTestReturnButton=button;
        }
        _combatTestReturnButton!.Text=state.Hp==0?"复活并返回泉州（测试）":"返回泉州（测试）";
        _combatTestReturnButton.Disabled=!canReturn||commandPending;
        _combatTestReturnButton.TooltipText=canReturn?"NEW 测试恢复：由服务器确认返城并恢复生命、内力与体力。":reason;
    }
    public void ResetCombatTestReturn()
    {
        ResetCombatTestRules();_combatTestReturnUiEpoch++;
        if(_combatTestReturnRoot is{} root&&GodotObject.IsInstanceValid(root))root.QueueFree();
        _combatTestReturnRoot=null;_combatTestReturnButton=null;
    }
    public void ShowCombatTestMapFailure(string loadBinding)
    {
        string key="combat-test:"+loadBinding;
        if(FactionTravelOpen&&_factionTravelMenu is null&&_factionTravelFailure==(false,key))return;
        _factionTravelMenu=null;_factionTravelFailure=(false,key);
        RenderFactionTravel("地图载入","","测试野外原场景未能载入。可以重试，或请求服务器复活并返回泉州（NEW 测试恢复规则）。",
            [("重新载入地图","FactionTravelRetryLoad",()=>FactionTravelRetryLoad?.Invoke()),
             ("复活并返回泉州（测试）","CombatTestRecoveryReturn",()=>CombatTestReturnRequested?.Invoke()),
             ("返回角色列表","FactionTravelLeave",()=>AdventureLeaveRequested?.Invoke())],exclusiveTextureLifetime:true);
    }
}
