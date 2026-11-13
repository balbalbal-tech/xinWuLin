// Explicit managed geometry/tree/event doubles. No Godot assembly or native calls.
namespace Godot;
public class GodotObject
{
    public bool Valid {get;set;}=true;
    public static bool IsInstanceValid(GodotObject? value)=>value is {Valid:true};
}
public class Node:GodotObject
{
    private readonly List<Node> children=new();
    private Node? parent;
    public string Name {get;set;}="";
    public Node GetParent()=>parent!;
    public IReadOnlyList<Node> GetChildren()=>children;
    public void AddChild(Node child){if(child.parent is not null)throw new InvalidOperationException("parented");children.Add(child);child.parent=this;}
    public bool IsQueuedForDeletion()=>false;
    public bool IsInsideTree()=>true;
    public IEnumerable<Node> FindChildren(string pattern,string type,bool recursive,bool owned)
    {
        foreach(var c in children){if(c.GetType().Name==type)yield return c;if(recursive)foreach(var n in c.FindChildren(pattern,type,true,owned))yield return n;}
    }
}
public class Control:Node
{
    public enum MouseFilterEnum{Stop,Ignore}
    public enum FocusModeEnum{None}
    public bool Visible {get;set;}=true;
    public MouseFilterEnum MouseFilter {get;set;}
    public FocusModeEnum FocusMode {get;set;}
    public Vector2 Position {get;set;}
    public Vector2 Size {get;set;}=new(100,20);
    public string TooltipText {get;set;}="";
    public Color Modulate {get;set;}=Colors.White;
    public bool IsVisibleInTree()=>Visible&&(GetParent()is not Control p||p.IsVisibleInTree());
    public Transform2D GetGlobalTransform()=>new(Position+(GetParent()is Control c?c.GetGlobalTransform().Origin:new Vector2()));
    public Rect2 GetGlobalRect()=>new(GetGlobalTransform().Origin,Size);
}
public class Button:Control
{
    public bool Disabled {get;set;}
    public bool ButtonPressed {get;set;}
    private Action? pressed;
    public event Action Pressed{add=>pressed+=value;remove=>pressed-=value;}
    public int SubscriberCount=>pressed?.GetInvocationList().Length??0;
    public void EmitPressed(){if(!Disabled)pressed?.Invoke();}
}
public class LineEdit:Control{public bool Editable {get;set;}=true;public string Text {get;set;}="";}
public class Label:Control
{
    public string Text {get;set;}="";
    public TextServer.AutowrapMode AutowrapMode {get;set;}
    public HorizontalAlignment HorizontalAlignment {get;set;}
    public VerticalAlignment VerticalAlignment {get;set;}
}
public static class TextServer{public enum AutowrapMode{Off,Word}}
public enum HorizontalAlignment{Left,Center}
public enum VerticalAlignment{Top,Center}
public readonly record struct Vector2(float X,float Y)
{
    public static Vector2 operator+(Vector2 a,Vector2 b)=>new(a.X+b.X,a.Y+b.Y);
    public static Vector2 operator-(Vector2 a,Vector2 b)=>new(a.X-b.X,a.Y-b.Y);
}
public readonly record struct Transform2D(Vector2 Origin)
{
    public Transform2D AffineInverse()=>new(new(-Origin.X,-Origin.Y));
    public static Vector2 operator*(Transform2D a,Vector2 b)=>a.Origin+b;
}
public readonly record struct Rect2(Vector2 Position,Vector2 Size)
{public Vector2 GetCenter()=>Position+new Vector2(Size.X/2,Size.Y/2);}
public readonly record struct Color(float R,float G,float B,float A);
public static class Colors{public static Color White=>new(1,1,1,1);}
public class Texture2D{}
