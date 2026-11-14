using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    private StarterStoryInventoryContext? _starterSearchContext;
    private string _starterSearchQuery="",_starterSearchStatus="";
    private long _starterSearchAfter;
    private void ResetStarterBagSearch()
    { _starterSearchContext=null;_starterSearchQuery=_starterSearchStatus="";_starterSearchAfter=0; }
    private void BindStarterBagSearch(SourcePrefabView panel,StarterStoryState state,StarterStoryInventoryContext context)
    {
        if(!ReferenceEquals(context,_starterSearchContext))
        {ResetStarterBagSearch();_starterSearchContext=context;}
        if(panel.Object("$MainBagForm?") is not {} anchor)return;
        long epoch=_starterBagKeyboardEpoch;
        var row=new Control{Name="StarterBagSearch",Position=new(-225,-340),Size=new(450,78),MouseFilter=MouseFilterEnum.Ignore,ZAsRelative=false,ZIndex=3500};anchor.AddChild(row);
        var input=new LineEdit{Name="StarterBagSearchQuery",PlaceholderText="NEW 名称或 #实例ID",Text=_starterSearchQuery,MaxLength=64,Position=Vector2.Zero,Size=new(270,38)};row.AddChild(input);
        var next=new Button{Name="StarterBagSearchNext",Text="查找下一件",Position=new(276,0),Size=new(110,38)};row.AddChild(next);
        var clear=new Button{Name="StarterBagSearchClear",Text="清除",Position=new(392,0),Size=new(58,38)};row.AddChild(clear);
        var status=new Label{Name="StarterBagSearchStatus",Text=_starterSearchStatus,TooltipText=_starterSearchStatus,ClipText=true,Position=new(0,42),Size=new(450,32),MouseFilter=MouseFilterEnum.Ignore};row.AddChild(status);status.AddThemeFontSizeOverride("font_size",18);
        bool Current()=>!_starterBusy&&CurrentStarterBag(panel,context,epoch)&&ReferenceEquals(state,_starterInventory)&&context.Revision==state.Revision&&context.ExpiresUnixMs>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        void Find()
        {
            if(!Current())return;
            var matches=StarterBagSearch.Matches(state.Items,_starterSearchQuery);
            if(matches.Length==0){_starterSearchAfter=0;status.Text=_starterSearchStatus="当前行囊未找到匹配物品";return;}
            int prior=Array.FindIndex(matches,i=>i.InstanceId==_starterSearchAfter);var item=matches[(prior+1)%matches.Length];_starterSearchAfter=item.InstanceId;
            _starterSearchStatus=$"{(prior+1)%matches.Length+1}/{matches.Length} · {item.Name} · #{item.InstanceId} · 第{item.BagCell+1}格";
            ShowStarterInventory(state,context,item.InstanceId);
        }
        input.TextChanged+=text=>{if(!Current())return;_starterSearchQuery=text;_starterSearchAfter=0;status.Text=_starterSearchStatus="按 Enter 查找；只定位，不移动或使用";};
        input.TextSubmitted+=_=>Find();next.Pressed+=Find;
        clear.Pressed+=()=>{if(!Current())return;_starterSearchQuery="";_starterSearchAfter=0;input.Text="";_starterSearchStatus="";status.Text="";input.GrabFocus();};
        _starterBagNavigation.Insert(0,input);RegisterStarterBagNavigation(next);RegisterStarterBagNavigation(clear);
    }
}
