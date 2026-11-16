using Godot;
namespace Jianxia2.Client.UI;

public partial class ConfiguredWorldMapView
{
    // Read-only paging over the already filtered source rows; never selects an entity.
    private void AddEntityPageEdges(Container pages,int pageCount,int pageIndex,Func<bool> currentRows,Action<int,Button> selectPage)
    {
        if(pageCount<3||pageIndex<0||pageIndex>=pageCount)return;
        bool Current(Button button)=>currentRows()&&GodotObject.IsInstanceValid(pages)&&
            !pages.IsQueuedForDeletion()&&pages.IsInsideTree()&&pages.IsVisibleInTree()&&IsAncestorOf(pages)&&
            GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion()&&!button.Disabled&&
            button.IsInsideTree()&&button.IsVisibleInTree()&&ReferenceEquals(button.GetParent(),pages);
        var first=new Button{Name="WorldMapEntityFirstPage",Text="首页",FocusMode=FocusModeEnum.All,Disabled=pageIndex==0};
        first.TooltipText="只翻到当前筛选的第一页实体配置，不定位、移动或交互。";
        first.Pressed+=()=>{if(Current(first))selectPage(0,first);};pages.AddChild(first);
        var last=new Button{Name="WorldMapEntityLastPage",Text="末页",FocusMode=FocusModeEnum.All,Disabled=pageIndex+1>=pageCount};
        last.TooltipText="只翻到当前筛选的最后一页实体配置，不定位、移动或交互。";
        last.Pressed+=()=>{if(Current(last))selectPage(pageCount-1,last);};pages.AddChild(last);
    }
}
