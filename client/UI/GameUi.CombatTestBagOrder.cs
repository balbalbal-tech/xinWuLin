using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action<CombatTestState>? CombatTestBagOrderRequested;
    private void BindCombatTestBagOrder(SourcePrefabView panel,long epoch)
    {
        bool Current()=>CombatItemUiCurrent(panel,epoch);
        bool Visible()=>Current()&&panel.IsVisibleInTree()&&
            !(_sourceItemTip is{} tip&&GodotObject.IsInstanceValid(tip)&&!tip.IsQueuedForDeletion());
        bool Allowed()=>Visible()&&!_combatItemsBusy&&CombatTestBagOrderGate.TryIntent(_combatItemsState,out _);
        void RefreshHint(Button target)=>RefreshMobileCombatLiveHudHint(target,
            CombatTestBagOrderGate.Hint(_combatItemsState,_combatItemsBusy),
            presentationBlocked:()=>!Visible(),showWhenDisabled:true);
        var button=new CombatTestBagOrderButton(Current,Visible,Allowed,RefreshHint,()=>
        {
            if(!Allowed()||_combatItemsState is not{} current)return;
            SetCombatTestItemsBusy(true);
            CombatTestBagOrderRequested?.Invoke(current);
        });
        panel.AddChild(button);
        RefreshHint(button);
    }
}

// A separate NEW control, not an enabled original action or expanded inventory.
internal sealed partial class CombatTestBagOrderButton:Button
{
    private readonly Func<bool> _current,_visible,_allowed;
    private readonly Action<Button> _refreshHint;
    internal CombatTestBagOrderButton(Func<bool> current,Func<bool> visible,Func<bool> allowed,Action<Button> refreshHint,Action send)
    {
        _current=current;_visible=visible;_allowed=allowed;_refreshHint=refreshHint;
        Name="CombatTestBagOrder";Text="整理背包";TopLevel=true;ZIndex=3800;
        TooltipText="NEW：服务端按物品类型和实例编号整理袋格；不合堆、不使用、不改变已装备物品。";
        MouseFilter=MouseFilterEnum.Stop;FocusMode=FocusModeEnum.All;
        AddThemeFontSizeOverride("font_size",18);
        Pressed+=()=>{if(_current()&&_visible()&&_allowed())send();};
    }
    public override void _Process(double delta)
    {
        if(!_current()){Hide();SetProcess(false);QueueFree();return;}
        var screen=GetViewportRect().Size;
        Size=new Vector2(104,36);Position=new Vector2(screen.X/2-160,screen.Y-Size.Y-8);
        Visible=_visible()&&screen.X>=344&&screen.Y>=52;
        Disabled=!_allowed();FocusMode=Visible&&!Disabled?FocusModeEnum.All:FocusModeEnum.None;
        _refreshHint(this);
    }
}
