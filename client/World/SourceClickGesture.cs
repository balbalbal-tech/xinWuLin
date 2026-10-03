using Godot;
namespace Jianxia2.Client.World;

/// <summary>Source mouse click intent: starts outside UI; release strictly within 16px.
/// Observe receives all input; Begin/TryRelease are called only for unhandled input.</summary>
public sealed class SourceClickGesture
{
    private bool _down,_dragged,_released;
    private MouseButton _button;
    private Vector2 _start;
    public static bool IsPointerOverGui(Viewport viewport,Vector2 position)
    {
        // Godot retains the press owner during a drag, so GuiGetHoveredControl
        // alone can miss a release over a different UI control. Test the live
        // GUI tree at this event's coordinate, respecting transforms and clips.
        bool Hit(Node node)
        {
            if(node.IsQueuedForDeletion() || node is Node3D || node is Viewport other && other!=viewport)return false;
            if(node is Control control)
            {
                if(!control.IsVisibleInTree())return false;
                var local=control.GetGlobalTransformWithCanvas().AffineInverse()*position;
                bool inside=new Rect2(Vector2.Zero,control.Size).HasPoint(local);
                if(control.ClipContents&&!inside)return false;
                if(inside&&control.MouseFilter!=Control.MouseFilterEnum.Ignore)return true;
            }
            foreach(Node child in node.GetChildren())if(Hit(child))return true;
            return false;
        }
        return Hit(viewport);
    }
    public void Cancel(){_down=false;_dragged=false;_released=false;}
    public void Observe(InputEvent e)
    {
        _released=false;
        if(e is InputEventMouseMotion motion&&_down)_dragged|=motion.Position.DistanceSquaredTo(_start)>=256;
        if(e is InputEventMouseButton mouse&&mouse.ButtonIndex is MouseButton.Left or MouseButton.Right)
        {
            if(!mouse.Pressed){_released=_down&&mouse.ButtonIndex==_button&&!_dragged&&mouse.Position.DistanceSquaredTo(_start)<256;_down=false;}
            else _down=false;
        }
    }
    public void Begin(InputEventMouseButton mouse)
    {
        if(!mouse.Pressed||mouse.ButtonIndex is not(MouseButton.Left or MouseButton.Right))return;
        _button=mouse.ButtonIndex;_start=mouse.Position;_down=true;_dragged=false;
    }
    public bool TryRelease(InputEventMouseButton mouse)
    {
        bool click=!mouse.Pressed&&mouse.ButtonIndex==_button&&_released;_released=false;return click;
    }
}
