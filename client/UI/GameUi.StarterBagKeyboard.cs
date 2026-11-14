using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    private SourcePrefabView? _starterBagPanel;
    private long _starterBagKeyboardEpoch;
    private readonly StarterBagEscapeGate _starterBagEscape=new();
    private readonly List<Control> _starterBagNavigation=[];
    private Button? _starterBagDetailsReturn;
    private bool StarterBagDetailsOpen => _sourceItemTip is {} tip&&GodotObject.IsInstanceValid(tip)&&!tip.IsQueuedForDeletion();
    private bool CurrentStarterBag(SourcePrefabView? panel,StarterStoryInventoryContext context,long epoch,bool allowDetails=false) =>
        Page=="adventure" && _section=="starter-inventory" && ModalOpen && (allowDetails||!StarterBagDetailsOpen) &&
        ReferenceEquals(panel,_starterBagPanel) && ReferenceEquals(panel,_sourcePanel) &&
        ReferenceEquals(context,_starterInventoryContext) && epoch==_starterBagKeyboardEpoch &&
        panel is not null && GodotObject.IsInstanceValid(panel) && !panel.IsQueuedForDeletion() && panel.IsInsideTree() && panel.IsVisibleInTree();
    private void RegisterStarterBagNavigation(Control button)
    { if(!_starterBagNavigation.Contains(button))_starterBagNavigation.Add(button); }
    private static bool StarterBagCanFocus(Control control)=>control.IsVisibleInTree() && control is not BaseButton{Disabled:true} && control is not LineEdit{Editable:false};
    private void RefreshStarterBagKeyboard()
    {
        var all=_starterBagNavigation.Where(b=>GodotObject.IsInstanceValid(b)&&!b.IsQueuedForDeletion()).ToArray();
        bool details=_sourceItemTip is {} tip&&GodotObject.IsInstanceValid(tip)&&!tip.IsQueuedForDeletion();
        foreach(var input in all.OfType<LineEdit>())
        { input.Editable=!_starterBusy&&!details;if(input.GetParent() is Control row&&row.Name=="StarterBagSearch")row.Visible=!details; }
        var active=!_starterBusy&&!details?all.Where(StarterBagCanFocus).ToArray():[];
        foreach(var b in all)b.FocusMode=active.Contains(b)?FocusModeEnum.All:FocusModeEnum.None;
        for(int i=0;i<active.Length;i++)
        {active[i].FocusNext=active[(i+1)%active.Length].GetPath();active[i].FocusPrevious=active[(i+active.Length-1)%active.Length].GetPath();}
    }
    private void CloseStarterBagDetails(SourcePrefabView tip,StarterStoryInventoryContext context,long epoch,Button? origin)
    {
        if(!CurrentStarterBag(_starterBagPanel,context,epoch,true)||!ReferenceEquals(tip,_sourceItemTip)||!GodotObject.IsInstanceValid(tip)||tip.IsQueuedForDeletion())return;
        _sourceItemTip=null;_starterBagDetailsReturn=null;tip.QueueFree();RefreshStarterBagKeyboard();
        if(origin is not null&&GodotObject.IsInstanceValid(origin)&&!origin.IsQueuedForDeletion()&&!origin.Disabled&&origin.IsVisibleInTree())origin.GrabFocus();
    }
    // Called before the existing story Escape-to-close branch. No numeric bindings.
    public bool StarterBagKeyboardInput(InputEvent input)
    {
        if(input is not InputEventKey key||key.Keycode!=Key.Escape)return false;
        var tip=_sourceItemTip;var context=_starterInventoryContext;
        bool bag=context is not null&&CurrentStarterBag(_starterBagPanel,context,_starterBagKeyboardEpoch,true);
        bool details=bag&&tip is not null&&GodotObject.IsInstanceValid(tip)&&!tip.IsQueuedForDeletion();
        var decision=_starterBagEscape.Observe(key.Pressed,key.Echo,bag,details);
        if(decision==StarterBagEscapeGate.Decision.CloseDetails)
            CloseStarterBagDetails(tip!,context!,_starterBagKeyboardEpoch,_starterBagDetailsReturn);
        return decision!=StarterBagEscapeGate.Decision.Pass;
    }
    private void RetireStarterBagKeyboard()
    { _starterBagKeyboardEpoch++;_starterBagPanel=null;_starterBagNavigation.Clear();_starterBagDetailsReturn=null;_starterBagEscape.Reset();ResetStarterBagSearch(); }
}
