using Godot;
namespace Jianxia2.Client.World;

/// <summary>Source mouse click intent: starts outside UI; held motion greater than 16 screen pixels drags.
/// Observe receives all input; Begin/TryRelease are called only for unhandled input.</summary>
public sealed class SourceClickGesture
{
    private bool _down,_dragged,_released;
    private MouseButton _button;
    private Vector2 _start;
    private Transform2D _screenMetric=Transform2D.Identity;
    // Undoing float32 viewport stretch can put exact 16px motion a fraction of a pixel
    // above 16. One thousandth of a screen pixel is only numerical boundary tolerance.
    private const float PixelThreshold=16f,PixelBoundaryTolerance=.001f;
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
    public void Observe(InputEvent e)=>Observe(e,Transform2D.Identity);
    public void Observe(InputEvent e,Transform2D screenTransform)
    {
        _released=false;
        if(e is InputEventMouseMotion motion)ObserveMotion(motion.Position,screenTransform);
        if(e is InputEventMouseButton mouse)ObserveButton(mouse.ButtonIndex,mouse.Pressed,screenTransform);
    }
    private bool SameMetric(Transform2D transform)=>_screenMetric.X.IsEqualApprox(transform.X)&&_screenMetric.Y.IsEqualApprox(transform.Y);
    internal static float ScreenDistanceSquared(Vector2 start,Vector2 position,Transform2D transform)
    {
        // Transform a displacement, not an absolute desktop position: window translation
        // must not turn a stationary pointer into a drag. GUI hit-testing stays logical.
        var delta=position-start;return (transform.X*delta.X+transform.Y*delta.Y).LengthSquared();
    }
    internal void ObserveMotion(Vector2 position,Transform2D screenTransform)
    {
        _released=false;if(!_down)return;
        if(!SameMetric(screenTransform)){Cancel();return;}
        float distance=ScreenDistanceSquared(_start,position,screenTransform);
        _dragged|=!float.IsFinite(distance)||distance>(PixelThreshold+PixelBoundaryTolerance)*(PixelThreshold+PixelBoundaryTolerance);
    }
    internal void ObserveButton(MouseButton button,bool pressed,Transform2D screenTransform)
    {
        _released=false;
        if(button is not(MouseButton.Left or MouseButton.Right))return;
        if(_down&&!SameMetric(screenTransform)){Cancel();return;}
        // Original HeroController only checks m_clickMoved on release; no new release
        // distance check is invented here. A held-motion excursion stays a drag.
        if(!pressed){_released=_down&&button==_button&&!_dragged;_down=false;}
        else _down=false;
    }
    public void Begin(InputEventMouseButton mouse)=>Begin(mouse,Transform2D.Identity);
    public void Begin(InputEventMouseButton mouse,Transform2D screenTransform)=>Begin(mouse.ButtonIndex,mouse.Pressed,mouse.Position,screenTransform);
    internal void Begin(MouseButton button,bool pressed,Vector2 position,Transform2D screenTransform)
    {
        if(!pressed||button is not(MouseButton.Left or MouseButton.Right))return;
        if(!position.IsFinite()||!screenTransform.X.IsFinite()||!screenTransform.Y.IsFinite()||Mathf.Abs(screenTransform.Determinant())<.000001f){Cancel();return;}
        _button=button;_start=position;_screenMetric=screenTransform;_screenMetric.Origin=Vector2.Zero;_down=true;_dragged=false;_released=false;
    }
    public bool TryRelease(InputEventMouseButton mouse)=>TryRelease(mouse.ButtonIndex,mouse.Pressed);
    internal bool TryRelease(MouseButton button,bool pressed)
    {
        bool click=!pressed&&button==_button&&_released;_released=false;return click;
    }
}
