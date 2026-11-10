using Godot;
namespace Jianxia2.Client.UI;
public partial class ConfiguredWorldMapView
{
    private Control? _runtimeSnapshotPoint;
    private HFlowContainer? _runtimeSnapshotActions;
    private Button? _runtimeSnapshotLocate;
    private long _runtimeSnapshotLease;
    private void CreateRuntimeSnapshotPoint(Control holder)
    {
        var point=new Panel{Name="WorldMapRuntimeSnapshotPoint",Size=new(18,18),MouseFilter=MouseFilterEnum.Ignore,Visible=false};
        point.AddThemeStyleboxOverride("panel",new StyleBoxFlat{BgColor=Colors.Transparent,BorderColor=new Color(0,.9f,1),
            BorderWidthLeft=2,BorderWidthTop=2,BorderWidthRight=2,BorderWidthBottom=2});
        var caption=Ui.Label("确认快照",12,new Color(0,.9f,1));caption.Name="WorldMapRuntimeSnapshotCaption";caption.MouseFilter=MouseFilterEnum.Ignore;caption.Position=new(20,-2);point.AddChild(caption);
        holder.AddChild(point);_runtimeSnapshotPoint=point;
    }
    private void RetireRuntimeSnapshot()
    {
        if(_runtimeSnapshotPoint is{} point&&GodotObject.IsInstanceValid(point))point.Visible=false;
        if(_runtimeSnapshotLocate is{} button&&GodotObject.IsInstanceValid(button))
        {button.Disabled=true;button.Visible=false;button.GetParent()?.RemoveChild(button);button.QueueFree();}
        _runtimeSnapshotLocate=null;_runtimeSnapshotLease++;
    }
    private void UpdateRuntimeSnapshot(WorldMapRuntimeMonsterPosition? value,bool valid)
    {
        if(!valid||value is null||_runtimeSnapshotPoint is not{} point||!GodotObject.IsInstanceValid(point)||
            !point.IsInsideTree()||_detailImageMap is not{} map||_runtimeSnapshotActions is not{} actions)
        {RetireRuntimeSnapshot();return;}
        point.Position=new Vector2((float)((value.X-map.MinX)/(map.MaxX-map.MinX)*_detailImageSize.X),
            (float)((1-(value.Z-map.MinZ)/(map.MaxZ-map.MinZ))*_detailImageSize.Y))-point.Size/2;
        // Keep only the explanatory caption within the image; never displace the confirmed point.
        var caption=point.GetNode<Label>("WorldMapRuntimeSnapshotCaption");
        var minimum=caption.GetCombinedMinimumSize();
        var absolute=point.Position+new Vector2(20,-2);
        absolute.X=Mathf.Clamp(absolute.X,0,Mathf.Max(0,_detailImageSize.X-minimum.X));
        absolute.Y=Mathf.Clamp(absolute.Y,0,Mathf.Max(0,_detailImageSize.Y-minimum.Y));
        caption.Position=absolute-point.Position;
        point.Visible=true;
        if(_runtimeSnapshotLocate is not null)return;
        long lease=++_runtimeSnapshotLease;long generation=_runtimeMonsterView,rows=_runtimeMonsterRows;
        var button=Ui.Button("查看确认快照位置",()=>
        {
            if(lease!=_runtimeSnapshotLease||!Current(generation)||rows!=_npcRowsGeneration||!_runtimeMonsterSelected||
                !_detail||_state.SelectedMapId!=_state.CurrentMapId||_runtimeMonsterRead is null)return;
            // Read again at explicit click time. Never use the last drawn point or cached coordinates.
            var fresh=_runtimeMonsterRead();
            if(fresh is null||fresh.PoseRevision<=0||_detailImageMap is not{} projection||_detailImageScroll is not{} scroll||
                !GodotObject.IsInstanceValid(scroll)||!scroll.IsInsideTree()||
                !WorldMapLocalZoom.TryCenter(projection,fresh.X,fresh.Z,_detailImageSize.X,_detailImageSize.Y,
                    scroll.GetHScrollBar().Page,scroll.GetVScrollBar().Page,out var target))
            {RetireRuntimeSnapshot();RefreshRuntimeMonsterPosition();return;}
            scroll.ScrollHorizontal=(int)target.Horizontal;scroll.ScrollVertical=(int)target.Vertical;
            for(Node? parent=scroll.GetParent();parent is not null;parent=parent.GetParent())
                if(parent is ScrollContainer outer)outer.EnsureControlVisible(scroll);
            RefreshRuntimeMonsterPosition();
        });
        button.Name="WorldMapLocateRuntimeSnapshot";
        button.TooltipText="NEW：点击时重新核验选中怪物的服务端快照，只滚动底图；不是追踪、走近、攻击或传送。青色点不同于金色来源出生点。";
        actions.AddChild(button);_runtimeSnapshotLocate=button;
    }
}
