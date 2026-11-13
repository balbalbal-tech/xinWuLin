using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    public event Action<CombatTestState,CombatTestItemSnapshot,string>? CombatTestItemActionRequested;
    private CombatTestState? _combatItemsState;
    private SourcePrefabView? _combatItemsPanel;
    private readonly List<Button> _combatItemsButtons=[];
    private readonly List<Button> _combatItemsKeyboardButtons=[];
    private readonly List<Button> _combatItemsKeyboardEntryButtons=[];
    private readonly List<Button> _combatItemsTipButtons=[];
    private CombatTestItemSnapshot? _combatItemsTipItem;
    private Button? _combatItemsReturnFocus;
    private SourcePrefabView? _combatItemsReturnPanel;
    private CombatTestItemSnapshot? _combatItemsReturnItem;
    private long _combatItemsReturnEpoch;
    private long _combatItemsEpoch;
    private int _combatItemsPage;
    private bool _combatItemsBusy;
    private Button? _combatItemsNext,_combatItemsPrevious;
    public bool CombatTestItemsOpen=>GodotObject.IsInstanceValid(this)&&!IsQueuedForDeletion()&&Page=="adventure"&&_section=="combat-test-items"&&
        _modal is{} modal&&GodotObject.IsInstanceValid(modal)&&!modal.IsQueuedForDeletion()&&ModalOpen&&
        _combatItemsPanel is{} panel&&GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion()&&ReferenceEquals(panel,_sourcePanel);
    public void CloseCombatTestItemsTop()
    {
        if(!CombatTestItemsOpen)return;
        if(_sourceItemTip is{} tip&&GodotObject.IsInstanceValid(tip)&&!tip.IsQueuedForDeletion())
        {CloseCombatTestItemDetails(tip,restoreFocus:true);return;}
        ResetCombatTestItems();
    }
    private void RetireCombatItemReturnFocus()
    {_combatItemsReturnFocus=null;_combatItemsReturnPanel=null;_combatItemsReturnItem=null;_combatItemsReturnEpoch=0;}
    private void CloseCombatTestItemDetails(SourcePrefabView tip,bool restoreFocus=false)
    {
        if(!ReferenceEquals(tip,_sourceItemTip)||!GodotObject.IsInstanceValid(tip)||tip.IsQueuedForDeletion())return;
        Button? target=null;
        if(restoreFocus&&!_combatItemsBusy&&_combatItemsReturnFocus is{} candidate&&GodotObject.IsInstanceValid(candidate)&&!candidate.IsQueuedForDeletion()&&candidate.IsInsideTree()&&!candidate.Disabled&&
            _combatItemsReturnPanel is{} panel&&CombatItemUiCurrent(panel,_combatItemsReturnEpoch)&&panel.IsAncestorOf(candidate)&&_combatItemsKeyboardButtons.Contains(candidate)&&
            _combatItemsState is{} state&&_combatItemsReturnItem is{} item&&state.Items.Contains(item))target=candidate;
        var focus=GetViewport().GuiGetFocusOwner();
        if(focus is not null)
        {
            if(ReferenceEquals(focus,tip)||tip.IsAncestorOf(focus))focus.ReleaseFocus();
            else target=null; // An unrelated current focus owner must not be displaced.
        }
        ResetCombatTestItemSelection();_sourceItemTip=null;_combatItemsTipButtons.Clear();RetireCombatItemReturnFocus();_combatItemsTipItem=null;tip.QueueFree();
        foreach(var button in _combatItemsKeyboardButtons)if(GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion())button.FocusMode=FocusModeEnum.All;
        foreach(var button in new[]{_combatItemsNext,_combatItemsPrevious})if(button is not null&&GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion())button.FocusMode=button.Disabled?FocusModeEnum.None:FocusModeEnum.All;
        if(target is not null&&GodotObject.IsInstanceValid(target)&&!target.IsQueuedForDeletion()&&target.IsVisibleInTree()&&!target.Disabled&&target.FocusMode==FocusModeEnum.All&&GetViewport().GuiGetFocusOwner() is null)target.GrabFocus();
    }
    public void ResetCombatTestItems()
    {
        bool close=CombatTestItemsOpen;
        ResetCombatTestRoleModel();ResetCombatTestItemSelection();
        _combatItemsEpoch++;_combatItemsState=null;_combatItemsPanel=null;_combatItemsButtons.Clear();_combatItemsKeyboardButtons.Clear();_combatItemsKeyboardEntryButtons.Clear();_combatItemsTipButtons.Clear();RetireCombatItemReturnFocus();_combatItemsTipItem=null;_combatItemsBusy=false;_combatItemsNext=null;_combatItemsPrevious=null;
        if(close)CloseModal();
    }
    public bool FocusCombatTestItemsForKeyboard(CombatTestState shown)
    {
        if(_combatItemsBusy||TextFocused||!ReferenceEquals(shown,_combatItemsState)||
            _combatItemsPanel is not{} panel||!CombatItemUiCurrent(panel,_combatItemsEpoch)||
            _sourceItemTip is{} tip&&GodotObject.IsInstanceValid(tip)&&!tip.IsQueuedForDeletion())return false;
        var target=_combatItemsKeyboardEntryButtons.FirstOrDefault(b=>GodotObject.IsInstanceValid(b)&&!b.IsQueuedForDeletion()&&
            b.IsInsideTree()&&panel.IsAncestorOf(b)&&b.IsVisibleInTree()&&!b.Disabled&&b.FocusMode==FocusModeEnum.All);
        if(target is null)return false;
        target.GrabFocus();return target.HasFocus();
    }
    private bool CombatItemUiCurrent(SourcePrefabView panel,long epoch)=>CombatTestItemsOpen&&ReferenceEquals(panel,_combatItemsPanel)&&epoch==_combatItemsEpoch;
    private void ResetCombatTestItemSelection()
    {
        if(_combatItemSelection is{} view&&GodotObject.IsInstanceValid(view)&&!view.IsQueuedForDeletion())
        {view.Hide();view.QueueFree();}
        _combatItemSelection=null;
    }
    private CombatTestItemSelectionView? _combatItemSelection;
}
