using Godot;

namespace Jianxia2.Client.UI;

// NEW current-map coordinate intent. It is neither a portal nor a route-entry request.
public sealed record WorldMapPointWalkSelection(uint MapId,long OwnerEpoch,double X,double Z);

public partial class ConfiguredWorldMapView
{
    public event Action<WorldMapPointWalkSelection>? PointWalkRequested;
    private WorldMapPointWalkSelection? _dispatchingPoint;
    private long _pointLocationGeneration;
    private Action<InputEvent>? _pointPointer;

    // Only the synchronous native UI dispatch owns this request. Saved/forged
    // records and a second invocation after dispatch can never become commands.
    public bool CurrentPointRequest(WorldMapPointWalkSelection request)=>
        request is not null&&ReferenceEquals(request,_dispatchingPoint)&&IsOpen&&_detail&&
        request.MapId==_state.CurrentMapId&&request.MapId==_state.SelectedMapId&&
        request.OwnerEpoch==_state.OwnerEpoch&&ExperimentalMapAllowed(request.MapId);

    private void RetireInvalidPointLocation(uint mapId,double x,double z,long epoch)
    {
        var p=OriginalWorldMapLocalMap.Resolve(mapId);
        ObservePointWalkLocation(mapId,x,z,epoch,p);
        if(mapId!=_state.CurrentMapId||epoch!=_state.OwnerEpoch||p is null||
            !double.IsFinite(x)||!double.IsFinite(z)||x<p.MinX||x>p.MaxX||z<p.MinZ||z>p.MaxZ)
        { _pointLocationGeneration++; _dispatchingPoint=null; if(mapId!=_state.CurrentMapId||epoch!=_state.OwnerEpoch)ResetCoordinateDraft(); }
    }
    public override void _Notification(int what)
    {
        if(what==NotificationApplicationFocusOut||what==NotificationWMWindowFocusOut)
        {
            _pointLocationGeneration++;_dispatchingPoint=null;
            // Deactivation retires holds whose release may never reach this window.
            // Keep the existing focus, popup and generation gates for the rebuild.
            _resizeButtons=0;_resizeTouches.Clear();_resizeKeys.Clear();
            if(_pendingResizeGeneration is long generation)QueuePendingResize(generation);
        }
    }
    private void TrackPointPointer(InputEvent input)=>_pointPointer?.Invoke(input);

    private void ConfigurePointWalk(Control holder,ScrollContainer scroll,OriginalWorldMapLocalMap p,Vector2 size,long generation)
    {
        _pointPointer=null;
        if(p.MapId!=_state.CurrentMapId||!ExperimentalMapAllowed(p.MapId))return;
        holder.MouseFilter=MouseFilterEnum.Stop;
        holder.TooltipText="NEW：在当前地图底图单击目的地，交由服务器寻路步行；不可达会拒绝，不会自动传送。拖动、滚动及其他地图仅浏览。";
        Vector2? pressed=null;Vector2 scrollAt=default;long location=0;
        bool Admitted()=>Current(generation)&&_detail&&p.MapId==_state.CurrentMapId&&
            p.MapId==_state.SelectedMapId&&ExperimentalMapAllowed(p.MapId)&&
            _state.X is double x&&_state.Z is double z&&x>=p.MinX&&x<=p.MaxX&&z>=p.MinZ&&z<=p.MaxZ&&
            GodotObject.IsInstanceValid(holder)&&holder.IsInsideTree()&&holder.IsVisibleInTree();
        bool Inside(Vector2 point)
        {
            if(!holder.GetGlobalRect().HasPoint(point)||!GetViewportRect().HasPoint(point))return false;
            for(Node? node=holder.GetParent();node is not null;node=node.GetParent())
                if(node is Control control&&control.ClipContents&&!control.GetGlobalRect().HasPoint(point))return false;
            return true;
        }
        holder.MouseExited+=()=>pressed=null;
        scroll.GetHScrollBar().ValueChanged+=_=>pressed=null;
        scroll.GetVScrollBar().ValueChanged+=_=>pressed=null;
        _pointPointer=input=>
        {
            if(pressed is not{} start)return;
            if(!Admitted()||location!=_pointLocationGeneration||
                input is InputEventMouseMotion motion&&((motion.ButtonMask&MouseButtonMask.Left)==0||motion.GlobalPosition.DistanceSquaredTo(start)>36)||
                input is InputEventMouseButton button&&button.Pressed&&button.ButtonIndex!=MouseButton.Left)
                pressed=null;
        };
        holder.GuiInput+=input=>
        {
            if(input is not InputEventMouseButton{ButtonIndex:MouseButton.Left} click)return;
            var global=holder.GetGlobalTransformWithCanvas()*click.Position;
            if(click.Pressed)
            {
                pressed=Admitted()&&Inside(global)&&!click.DoubleClick?global:null;
                scrollAt=new(scroll.ScrollHorizontal,scroll.ScrollVertical);location=_pointLocationGeneration;
                return;
            }
            var start=pressed;pressed=null;
            if(start is null||!Admitted()||!Inside(global)||location!=_pointLocationGeneration||
                global.DistanceSquaredTo(start.Value)>36||scrollAt!=new Vector2(scroll.ScrollHorizontal,scroll.ScrollVertical)||
                size.X<=0||size.Y<=0||click.Position.X<0||click.Position.Y<0||click.Position.X>size.X||click.Position.Y>size.Y)return;
            double x=p.MinX+click.Position.X/size.X*(p.MaxX-p.MinX);
            double z=p.MaxZ-click.Position.Y/size.Y*(p.MaxZ-p.MinZ);
            if(!double.IsFinite(x)||!double.IsFinite(z)||Math.Abs(x)>100000||Math.Abs(z)>100000)return;
            var request=new WorldMapPointWalkSelection(p.MapId,_state.OwnerEpoch,x,z);
            _dispatchingPoint=request;
            try{PointWalkRequested?.Invoke(request);}finally{_dispatchingPoint=null;}
            holder.AcceptEvent();
        };
    }
}
