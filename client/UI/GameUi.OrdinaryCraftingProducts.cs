using Godot;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    private PopupMenu? _craftProductChoices;
    private Func<bool>? _craftProductChoicesCurrent;
    private long _craftProductChoicesEpoch;
    internal void ObserveCraftProductHistory(int count,bool available)
    {
        if(!available||count is <1 or >10||_craftingPanel is not{} panel||!CurrentCraftingPanel(panel)||
            _craftingProduct is not{} button||!GodotObject.IsInstanceValid(button)||button.IsQueuedForDeletion())return;
        button.Disabled=false;
        if(ReferenceEquals(button,_craftingProduct)&&CurrentCraftingPanel(panel)&&GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion())
            button.TooltipText=$"本轮已有{count}件已确认成品，可选择后重新读取行囊定位；不保证仍持有，不使用或转移";
    }
    internal void RetireInvalidCraftProductChoices()
    { if(_craftProductChoices is not null&&_craftProductChoicesCurrent?.Invoke()!=true)RetireCraftProductChoices(); }
    private void RetireCraftProductChoices()
    {
        ++_craftProductChoicesEpoch;
        var old=_craftProductChoices;_craftProductChoices=null;_craftProductChoicesCurrent=null;
        if(old is not null&&GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())
        {old.Hide();old.QueueFree();}
    }
    internal void ShowCraftProductChoices(IReadOnlyList<(string Label,Action Choose)> choices,Func<bool> businessCurrent)
    {
        if(choices.Count is <1 or >11||_craftingPanel is not{} panel||_craftingProduct is not{} button)return;
        long view=OrdinaryCraftingViewEpoch;
        bool Owner()=>businessCurrent()&&view==OrdinaryCraftingViewEpoch&&CurrentCraftingPanel(panel)&&
            ReferenceEquals(button,_craftingProduct)&&GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion()&&!button.Disabled;
        if(!Owner())return;
        long expected=_craftProductChoicesEpoch+1;RetireCraftProductChoices();
        if(expected!=_craftProductChoicesEpoch||!Owner())return;
        var actions=choices.ToArray();var popup=new PopupMenu{Name="OrdinaryCraftingConfirmedProducts"};
        long epoch=++_craftProductChoicesEpoch;
        bool Current()=>epoch==_craftProductChoicesEpoch&&ReferenceEquals(popup,_craftProductChoices)&&Owner()&&
            GodotObject.IsInstanceValid(popup)&&!popup.IsQueuedForDeletion();
        _craftProductChoices=popup;_craftProductChoicesCurrent=Current;
        for(int i=0;i<actions.Length;i++)popup.AddItem(actions[i].Label,i);
        popup.AddSeparator("只读定位：会重新读取行囊，不使用或转移");
        popup.IdPressed+=id=>
        {
            if(!Current()||id<0||id>=actions.Length)return;
            var action=actions[(int)id].Choose;long retired=_craftProductChoicesEpoch+1;
            RetireCraftProductChoices();
            if(retired==_craftProductChoicesEpoch&&Owner())action();
        };
        popup.TreeExiting+=()=>{if(epoch==_craftProductChoicesEpoch&&ReferenceEquals(popup,_craftProductChoices))RetireCraftProductChoices();};
        panel.AddChild(popup);
        if(!Current()){if(epoch==_craftProductChoicesEpoch)RetireCraftProductChoices();return;}
        popup.PopupCentered();
    }
}
