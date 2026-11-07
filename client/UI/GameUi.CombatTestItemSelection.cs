using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private CombatTestItemSelectionView? _combatItemSelection;
    private void ResetCombatTestItemSelection()
    {
        if(_combatItemSelection is{} view&&GodotObject.IsInstanceValid(view)&&!view.IsQueuedForDeletion())
        {view.Hide();view.QueueFree();}
        _combatItemSelection=null;
    }
    private void SelectCombatTestItemCell(SourcePrefabView panel,Control cell,CombatTestItemSnapshot item,long epoch,SourcePrefabView tip)
    {
        ResetCombatTestItemSelection();
        // NEW outline over the authored collider: the original item_select atlas
        // reference is missing. Never present this as recovered original art.
        if(CombatTestSourceEquipmentStats.Describe(item).Length==0||!GodotObject.IsInstanceValid(cell)||cell.IsQueuedForDeletion())return;
        var view=new CombatTestItemSelectionView(cell,()=>CombatItemUiCurrent(panel,epoch)&&
            ReferenceEquals(tip,_sourceItemTip)&&GodotObject.IsInstanceValid(tip)&&!tip.IsQueuedForDeletion()&&tip.IsVisibleInTree()&&
            _combatItemsState is{} current&&current.Items.Contains(item)&&ReferenceEquals(_combatItemsTipItem,item));
        cell.AddChild(view);_combatItemSelection=view;
    }
}

// Read-only presentation. It neither takes input/focus nor owns an inventory action.
internal sealed partial class CombatTestItemSelectionView:Panel
{
    private readonly Control _cell;
    private readonly Func<bool> _current;
    internal CombatTestItemSelectionView(Control cell,Func<bool> current)
    {
        _cell=cell;_current=current;Name="CombatTestSelectedItem";
        MouseFilter=MouseFilterEnum.Ignore;FocusMode=FocusModeEnum.None;
        ZAsRelative=false;ZIndex=1400;
        AddThemeStyleboxOverride("panel",new StyleBoxFlat{DrawCenter=false,BorderColor=new Color(1f,.82f,.25f),
            BorderWidthLeft=3,BorderWidthRight=3,BorderWidthTop=3,BorderWidthBottom=3});
    }
    public override void _Process(double delta)
    {
        if(!_current()||!GodotObject.IsInstanceValid(_cell)||_cell.IsQueuedForDeletion()||!_cell.IsInsideTree())
        {Hide();SetProcess(false);QueueFree();return;}
        Position=Vector2.Zero;Size=_cell.Size;Visible=_cell.IsVisibleInTree()&&Size.X>0&&Size.Y>0;
    }
}
