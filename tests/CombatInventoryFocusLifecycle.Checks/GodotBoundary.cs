namespace Godot;
// Controlled managed lifetime/focus model, NOT Godot behavior or scheduling.
public class GodotObject
{
    public bool Valid=true;
    public static bool IsInstanceValid(GodotObject? value)=>value is not null&&value.Valid;
}
public sealed class Viewport
{
    public Control? Focus;
    public readonly List<string> Calls=[];
    public Control? GuiGetFocusOwner()=>Focus;
}
public class Control:GodotObject
{
    public enum FocusModeEnum { None,Click,All }
    public string Name="";
    public bool Queued,Inside=true,Visible=true,GrabEnabled=true;
    public FocusModeEnum FocusMode=FocusModeEnum.All;
    public Control? Parent;
    public readonly List<Control> Children=[];
    public int GrabCalls,ReleaseCalls,QueueCalls,HideCalls;
    public Action? OnQueueFree;
    private readonly Viewport localViewport=new();
    public Viewport GetViewport()=>Parent is{} p?p.GetViewport():localViewport;
    public void AddChild(Control child){child.Parent=this;Children.Add(child);}
    public void Detach(){Parent?.Children.Remove(this);Parent=null;Inside=false;}
    public bool IsQueuedForDeletion()=>Queued;
    public bool IsInsideTree()=>Inside&&(Parent is null||Parent.IsInsideTree());
    public bool IsVisibleInTree()=>Visible&&(Parent is null||Parent.IsVisibleInTree());
    public bool IsAncestorOf(Control child)
    {for(var p=child.Parent;p is not null;p=p.Parent)if(ReferenceEquals(p,this))return true;return false;}
    public bool HasFocus()=>ReferenceEquals(GetViewport().Focus,this);
    public void GrabFocus()
    {
        GrabCalls++;GetViewport().Calls.Add("grab:"+Name);
        if(GrabEnabled&&Valid&&!Queued&&IsInsideTree()&&IsVisibleInTree()&&FocusMode!=FocusModeEnum.None)GetViewport().Focus=this;
    }
    public void ReleaseFocus()
    {ReleaseCalls++;GetViewport().Calls.Add("release:"+Name);if(HasFocus())GetViewport().Focus=null;}
    public void Hide(){HideCalls++;Visible=false;GetViewport().Calls.Add("hide:"+Name);}
    public void QueueFree()
    {QueueCalls++;Queued=true;GetViewport().Calls.Add("queue:"+Name);OnQueueFree?.Invoke();}
}
public sealed class Button:Control { public bool Disabled; }
