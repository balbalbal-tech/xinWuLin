using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action<CombatTestState>? CombatTestFillEmptyRequested;
    private void BindCombatTestFillEmpty(SourcePrefabView panel,long epoch)
    {
        bool Current()=>CombatItemUiCurrent(panel,epoch);
        bool Visible()=>Current()&&panel.IsVisibleInTree()&&
            !(_sourceItemTip is{} tip&&GodotObject.IsInstanceValid(tip)&&!tip.IsQueuedForDeletion());
        bool Allowed()=>Visible()&&!_combatItemsBusy&&CombatTestFillEmptyGate.TryIntent(_combatItemsState,out _);
        var button=new CombatTestFillEmptyButton(Current,Visible,Allowed,()=>
        {
            if(!Allowed()||_combatItemsState is not{} current)return;
            SetCombatTestItemsBusy(true);
            CombatTestFillEmptyRequested?.Invoke(current);
        });
        panel.AddChild(button);
    }
}

// A separate NEW control, not an enabled original action or expanded inventory.
internal sealed partial class CombatTestFillEmptyButton:Button
{
    private readonly Func<bool> _current,_visible,_allowed;
    internal CombatTestFillEmptyButton(Func<bool> current,Func<bool> visible,Func<bool> allowed,Action send)
    {
        _current=current;_visible=visible;_allowed=allowed;
        Name="CombatTestFillEmpty";Text="补齐空装备";TopLevel=true;ZIndex=3800;
        TooltipText="NEW：按背包格顺序，每个空装备槽取首件可装备物品；不替换现有装备，不代表最佳属性。";
        MouseFilter=MouseFilterEnum.Stop;FocusMode=FocusModeEnum.All;
        AddThemeFontSizeOverride("font_size",18);
        Pressed+=()=>{if(_current()&&_visible()&&_allowed())send();};
    }
    public override void _Process(double delta)
    {
        if(!_current()){Hide();SetProcess(false);QueueFree();return;}
        var screen=GetViewportRect().Size;
        Size=new Vector2(104,36);Position=new Vector2(screen.X/2+56,screen.Y-Size.Y-8);
        Visible=_visible()&&screen.X>=344&&screen.Y>=52;
        Disabled=!_allowed();FocusMode=Visible&&!Disabled?FocusModeEnum.All:FocusModeEnum.None;
    }
}
