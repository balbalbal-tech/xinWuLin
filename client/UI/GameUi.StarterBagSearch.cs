using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    private StarterStoryInventoryContext? _starterSearchContext;
    private string _starterSearchQuery="",_starterSearchStatus="";
    private long _starterSearchAfter;
    private StarterBagSearch.Scope _starterSearchScope;
    private void ResetStarterBagSearch()
    { _starterSearchContext=null;_starterSearchQuery=_starterSearchStatus="";_starterSearchAfter=0;_starterSearchScope=StarterBagSearch.Scope.Bag; }
    private void BindStarterBagSearch(SourcePrefabView panel,StarterStoryState state,StarterStoryInventoryContext context)
    {
        if(!ReferenceEquals(context,_starterSearchContext))
        {ResetStarterBagSearch();_starterSearchContext=context;}
        if(panel.Object("$MainBagForm?") is not {} anchor)return;
        long epoch=_starterBagKeyboardEpoch;
        var row=new Control{Name="StarterBagSearch",Position=new(-225,-380),Size=new(450,120),MouseFilter=MouseFilterEnum.Ignore,ZAsRelative=false,ZIndex=3500};anchor.AddChild(row);
        var scope=new OptionButton{Name="StarterBagSearchScope",Position=Vector2.Zero,Size=new(450,38)};
        scope.AddItem("搜索范围：行囊",0);scope.AddItem("搜索范围：已装备（武器 / 帽子）",1);scope.Selected=(int)_starterSearchScope;scope.Disabled=_starterBusy;row.AddChild(scope);_starterButtons.Add(scope);
        var input=new LineEdit{Name="StarterBagSearchQuery",PlaceholderText="NEW 名称或 #实例ID",Text=_starterSearchQuery,MaxLength=64,Position=new(0,42),Size=new(270,38)};row.AddChild(input);
        var next=new Button{Name="StarterBagSearchNext",Text="查找下一件",Position=new(276,42),Size=new(110,38)};row.AddChild(next);
        var clear=new Button{Name="StarterBagSearchClear",Text="清除",Position=new(392,42),Size=new(58,38)};row.AddChild(clear);
        var status=new Label{Name="StarterBagSearchStatus",Text=_starterSearchStatus,TooltipText=_starterSearchStatus,ClipText=true,Position=new(0,84),Size=new(450,32),MouseFilter=MouseFilterEnum.Pass};row.AddChild(status);status.AddThemeFontSizeOverride("font_size",18);
        bool Current()=>!_starterBusy&&CurrentStarterBag(panel,context,epoch)&&ReferenceEquals(state,_starterInventory)&&context.Revision==state.Revision&&context.ExpiresUnixMs>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        bool StatusCurrent()=>Current()&&GodotObject.IsInstanceValid(status)&&GodotObject.IsInstanceValid(row)&&ReferenceEquals(status.GetParent(),row)&&ReferenceEquals(row.GetParent(),anchor);
        void SetStatus(string text)
        {
            if(!StatusCurrent())return;
            _starterSearchStatus=text;status.Text=text;
            if(!StatusCurrent()||_starterSearchStatus!=text)return;
            status.TooltipText=text;
        }
        void Find()
        {
            if(!Current())return;
            var matches=StarterBagSearch.Matches(state.Items,_starterSearchQuery,_starterSearchScope);
            if(matches.Length==0){_starterSearchAfter=0;SetStatus(_starterSearchScope==StarterBagSearch.Scope.Bag?"当前行囊未找到匹配物品":"当前已装备位置未找到匹配物品");return;}
            int prior=Array.FindIndex(matches,i=>i.InstanceId==_starterSearchAfter);var item=matches[(prior+1)%matches.Length];_starterSearchAfter=item.InstanceId;
            string location=item.BagCell>=0?$"第{item.BagCell+1}格":item.EquipmentSlot==2?"已装备·武器位置2":"已装备·帽子位置16";
            _starterSearchStatus=$"{(prior+1)%matches.Length+1}/{matches.Length} · {item.Name} · #{item.InstanceId} · {location}";
            ShowStarterInventory(state,context,item.InstanceId);
        }
        scope.ItemSelected+=index=>{if(!Current()||index is <0 or >1)return;_starterSearchScope=(StarterBagSearch.Scope)index;_starterSearchAfter=0;SetStatus("按 Enter 查找；只定位，不移动或使用");};
        input.TextChanged+=text=>{if(!Current())return;_starterSearchQuery=text;_starterSearchAfter=0;SetStatus("按 Enter 查找；只定位，不移动或使用");};
        input.TextSubmitted+=_=>Find();next.Pressed+=Find;
        clear.Pressed+=()=>{if(!Current())return;_starterSearchQuery="";_starterSearchAfter=0;input.Text="";if(!Current())return;SetStatus("");if(Current()&&GodotObject.IsInstanceValid(input))input.GrabFocus();};
        _starterBagNavigation.Insert(0,input);RegisterStarterBagNavigation(scope);RegisterStarterBagNavigation(next);RegisterStarterBagNavigation(clear);
    }
}
