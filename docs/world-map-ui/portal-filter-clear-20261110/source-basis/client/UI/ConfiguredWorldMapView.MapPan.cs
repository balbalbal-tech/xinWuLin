using Godot;
namespace Jianxia2.Client.UI;

public partial class ConfiguredWorldMapView
{
    private Action<InputEvent>? _mapPanPointer;
    // Desktop-only adaptation of source map scroll dragging; no inertia,
    // no navigation request and no changes to native touch scrolling.
    private void ConfigureMapPan(Control holder,ScrollContainer scroll,OriginalWorldMapLocalMap projection,long generation)
    {
        // Remote maps keep bubbling non-mouse input to the native ScrollContainer.
        // Current-map point walking subsequently restores its existing Stop filter.
        holder.MouseFilter=MouseFilterEnum.Pass;
        Vector2? start=null;Vector2 offset=default;bool dragging=false;
        long location=0,owner=_state.OwnerEpoch;uint currentMap=_state.CurrentMapId;
        bool CurrentPan()=>Current(generation)&&_detail&&_state.SelectedMapId==projection.MapId&&
            _state.OwnerEpoch==owner&&_state.CurrentMapId==currentMap&&ExperimentalMapAllowed(projection.MapId)&&
            GodotObject.IsInstanceValid(holder)&&holder.IsInsideTree()&&holder.IsVisibleInTree()&&
            GodotObject.IsInstanceValid(scroll)&&scroll.IsInsideTree()&&scroll.IsVisibleInTree();
        bool Inside(Vector2 at)
        {
            if(!GetViewportRect().HasPoint(at)||!scroll.GetGlobalRect().HasPoint(at))return false;
            for(Node? node=holder.GetParent();node is not null;node=node.GetParent())
                if(node is Control control&&control.ClipContents&&!control.GetGlobalRect().HasPoint(at))return false;
            return true;
        }
        void Cancel(){start=null;dragging=false;}
        holder.GuiInput+=input=>
        {
            if(input is not InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:true,DoubleClick:false} click)return;
            var at=holder.GetGlobalTransformWithCanvas()*click.Position;
            if(!CurrentPan()||!Inside(at))return;
            start=at;offset=new(scroll.ScrollHorizontal,scroll.ScrollVertical);dragging=false;location=_pointLocationGeneration;
        };
        _mapPanPointer=input=>
        {
            if(start is not{} origin)return;
            if(!CurrentPan()||location!=_pointLocationGeneration){Cancel();return;}
            if(input is InputEventMouseMotion motion)
            {
                if((motion.ButtonMask&MouseButtonMask.Left)==0||!Inside(motion.GlobalPosition)){Cancel();_pointLocationGeneration++;return;}
                var delta=motion.GlobalPosition-origin;
                if(!dragging&&delta.LengthSquared()<=36)return;
                dragging=true; // A drag never becomes a click again, even at an edge or back at origin.
                scroll.ScrollHorizontal=(int)Math.Clamp(offset.X-delta.X,0,Math.Max(0,scroll.GetHScrollBar().MaxValue-scroll.GetHScrollBar().Page));
                scroll.ScrollVertical=(int)Math.Clamp(offset.Y-delta.Y,0,Math.Max(0,scroll.GetVScrollBar().MaxValue-scroll.GetVScrollBar().Page));
                GetViewport().SetInputAsHandled();return;
            }
            if(input is InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:false})
            {bool consumed=dragging;Cancel();if(consumed)GetViewport().SetInputAsHandled();return;}
            // Retire a held desktop gesture on wheel/other buttons/keyboard/touch.
            // Do not consume the new event: native wheel and touch behavior remain available.
            if(input is InputEventMouseButton or InputEventKey or InputEventScreenTouch or InputEventScreenDrag)
            {Cancel();_pointLocationGeneration++;}
        };
    }
}
