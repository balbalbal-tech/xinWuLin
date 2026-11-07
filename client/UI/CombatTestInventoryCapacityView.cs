using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

// NEW read-only physical inventory summary. Counts slots, never stack quantity,
// equipment slots, unopened authored cells, or additional storage capacity.
internal sealed partial class CombatTestInventoryCapacityView:Panel
{
    private readonly Func<bool> _current,_blocked;
    private readonly Label _label;
    internal CombatTestInventoryCapacityView(CombatTestState state,Func<bool> current,Func<bool> blocked)
    {
        _current=current;_blocked=blocked;
        Name="CombatTestInventoryCapacity";TopLevel=true;MouseFilter=MouseFilterEnum.Ignore;FocusMode=FocusModeEnum.None;ZIndex=3800;
        AddThemeStyleboxOverride("panel",new StyleBoxFlat{BgColor=new Color(.06f,.06f,.08f,.94f),BorderColor=Ui.Gold,
            BorderWidthLeft=1,BorderWidthRight=1,BorderWidthTop=1,BorderWidthBottom=1,
            ContentMarginLeft=8,ContentMarginRight=8,ContentMarginTop=5,ContentMarginBottom=5});
        _label=new Label{Name="CombatTestCapacityText",Text=Summary(state),MouseFilter=MouseFilterEnum.Ignore,FocusMode=FocusModeEnum.None,
            HorizontalAlignment=HorizontalAlignment.Center,AutowrapMode=TextServer.AutowrapMode.WordSmart,SizeFlagsHorizontal=SizeFlags.ExpandFill};
        _label.AddThemeFontSizeOverride("font_size",18);AddChild(_label);
    }
    internal static string Summary(CombatTestState? state)
    {
        if(!CombatTestItemGate.ValidInventory(state))return "";
        var s=state!;
        int main=s.Items.Count(i=>i.BagCell is >=0 and <30),first=s.Items.Count(i=>i.BagCell is >=30 and <60),last=s.Items.Count(i=>i.BagCell is >=60 and <64);
        return $"快照背包：已占 {64-s.InventoryFreeCells}/64 格 · 空余 {s.InventoryFreeCells} 格\n主包 {main}/30 · 扩展1页 {first}/30 · 扩展2页 {last}/4";
    }
    public override void _Process(double delta)
    {
        if(!_current()){Hide();SetProcess(false);QueueFree();return;}
        var screen=GetViewportRect().Size;float width=Math.Min(600,Math.Max(0,screen.X-16));
        // Manual label bounds avoid hidden Container minimum-size caching.
        float textWidth=Math.Max(1,width-16);_label.Position=new Vector2(8,5);
        _label.Size=new Vector2(textWidth,0);float textHeight=_label.GetMinimumSize().Y;
        _label.Size=new Vector2(textWidth,textHeight);
        // Reserve the published 36px bulk toolbar plus its 8px gap.
        Size=new Vector2(width,textHeight+10);Position=new Vector2((screen.X-Size.X)/2,Math.Max(8,screen.Y-Size.Y-52));
        Visible=!_blocked()&&_label.Text.Length>0&&Size.X<=screen.X-16&&Size.Y<=screen.Y-16;
    }
}
