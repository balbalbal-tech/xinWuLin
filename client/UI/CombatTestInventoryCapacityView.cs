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
    private readonly Button _toggle;
    private readonly CombatTestState _snapshot;
    private readonly CombatTestInventorySummaryDisclosure _disclosure=new();
    internal CombatTestInventoryCapacityView(CombatTestState state,Func<bool> current,Func<bool> blocked)
    {
        _current=current;_blocked=blocked;_snapshot=state;
        Name="CombatTestInventoryCapacity";TopLevel=true;MouseFilter=MouseFilterEnum.Ignore;FocusMode=FocusModeEnum.None;ZIndex=3800;
        AddThemeStyleboxOverride("panel",new StyleBoxFlat{BgColor=new Color(.06f,.06f,.08f,.94f),BorderColor=Ui.Gold,
            BorderWidthLeft=1,BorderWidthRight=1,BorderWidthTop=1,BorderWidthBottom=1,
            ContentMarginLeft=8,ContentMarginRight=8,ContentMarginTop=5,ContentMarginBottom=5});
        _label=new Label{Name="CombatTestCapacityText",Text=CombatTestInventorySummary.Compact(state),MouseFilter=MouseFilterEnum.Ignore,FocusMode=FocusModeEnum.None,
            HorizontalAlignment=HorizontalAlignment.Center,AutowrapMode=TextServer.AutowrapMode.WordSmart,SizeFlagsHorizontal=SizeFlags.ExpandFill};
        _label.AddThemeFontSizeOverride("font_size",18);AddChild(_label);
        _toggle=new Button{Name="CombatTestCapacityToggle",Text="展开",FocusMode=FocusModeEnum.None,
            MouseFilter=MouseFilterEnum.Stop,MouseDefaultCursorShape=CursorShape.PointingHand,
            TooltipText="展开或收起本地背包统计；不整理、不卸装、不使用物品。"};
        _toggle.AddThemeFontSizeOverride("font_size",16);
        _toggle.Pressed+=()=>
        {
            if(!_disclosure.TryToggle(_current()&&IsVisibleInTree(),_blocked()))return;
            _label.Text=_disclosure.Expanded?Summary(_snapshot):CombatTestInventorySummary.Compact(_snapshot);
            _toggle.Text=_disclosure.Expanded?"收起":"展开";
        };
        AddChild(_toggle);
    }
    internal static string Summary(CombatTestState? state)=>CombatTestInventorySummary.Describe(state);
    public override void _Process(double delta)
    {
        if(!_current()){Hide();SetProcess(false);QueueFree();return;}
        var screen=GetViewportRect().Size;float width=Math.Min(600,Math.Max(0,screen.X-16));
        // Manual label bounds avoid hidden Container minimum-size caching.
        float textWidth=Math.Max(1,width-88);_label.Position=new Vector2(8,5);
        _label.Size=new Vector2(textWidth,0);float textHeight=_label.GetMinimumSize().Y;
        // Keep the collapse control reachable after expanding or shrinking the
        // window. If expanded content cannot fit, return to the compact view.
        if(_disclosure.Expanded&&Math.Max(textHeight,28)+10>screen.Y-16)
        {
            _disclosure.Collapse();_label.Text=CombatTestInventorySummary.Compact(_snapshot);_toggle.Text="展开";
            _label.Size=new Vector2(textWidth,0);textHeight=_label.GetMinimumSize().Y;
        }
        _label.Size=new Vector2(textWidth,textHeight);
        _toggle.Position=new Vector2(width-72,5);_toggle.Size=new Vector2(64,28);
        _toggle.Disabled=_blocked();
        // Reserve the published 36px bulk toolbar plus its 8px gap.
        Size=new Vector2(width,Math.Max(textHeight,28)+10);Position=new Vector2((screen.X-Size.X)/2,Math.Max(8,screen.Y-Size.Y-52));
        Visible=width>=112&&!_blocked()&&_label.Text.Length>0&&Size.X<=screen.X-16&&Size.Y<=screen.Y-16;
    }
}
